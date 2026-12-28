using HRM.Notifications.Interfaces;
using HRM.Organization.Interfaces;

namespace HRM.TicketManagement.Common;

/// <summary>Implements <see cref="IExecutionTickets"/>. Never saves: the calling handler owns the transaction.</summary>
internal sealed class TicketService(
    IExecutionTicketRepository tickets, IOrganizationDirectory directory, INotifier notifier, IAuditLog audit,
    ICurrentUser user, IClock clock, TicketClock ticketClock) : IExecutionTickets
{
    public async Task<TicketRef> CreateAsync(TicketRequest request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var code = $"TKT-{ticketClock.LocalDate(now).Year}-{await tickets.NextNumberAsync(cancellationToken):0000}";
        var ticket = new ExecutionTicket(code, request, ticketClock.DefaultAcceptDue(now), user.UserId, now);
        tickets.Add(ticket);
        audit.Add("TICKET_CREATED", "ticket", null, code);

        var title = $"{code}: {ticket.Title}";
        if (request.AssigneeId is { } assigneeId)
        {
            notifier.ToUser(assigneeId, "TICKET_ASSIGNED", title, "/tickets");
        }
        else
        {
            var departments = await directory.ListDepartmentsAsync(cancellationToken);
            foreach (var leadId in departments.FirstOrDefault(d => d.Id == request.DepartmentId)?.LeadUserIds ?? [])
            {
                notifier.ToUser(leadId, "TICKET_SENT_TO_DEPARTMENT", title, "/tickets");
            }
        }

        return new TicketRef(code, () => ticket.Id);
    }

    public Task<IReadOnlyList<TicketSummary>> ListByProcessAsync(
        IReadOnlyCollection<string> sourceModules, long processId, CancellationToken cancellationToken) =>
        tickets.ListSummariesAsync(sourceModules, processId, openOnly: false, cancellationToken);

    public Task<IReadOnlyList<TicketSummary>> ListOpenAsync(IReadOnlyCollection<string>? sourceModules, CancellationToken cancellationToken) =>
        tickets.ListSummariesAsync(sourceModules, null, openOnly: true, cancellationToken);

    public async Task CancelOpenAsync(string sourceModule, long sourceRef, string reason, CancellationToken cancellationToken)
    {
        foreach (var ticket in await tickets.ListOpenBySourceAsync(sourceModule, sourceRef, cancellationToken))
        {
            ticket.Cancel(reason, user.UserId, clock.UtcNow);
            NotifyAssignee(ticket, "TICKET_CANCELLED", $"{ticket.Code} was cancelled: {reason}");
        }
    }

    public async Task RemovePersonAsync(
        IReadOnlyCollection<string> sourceModules, long processId, long personId, string reason, CancellationToken cancellationToken)
    {
        foreach (var ticket in await tickets.ListOpenByPersonAsync(sourceModules, processId, personId, cancellationToken))
        {
            ticket.RemovePerson(personId, reason, user.UserId, clock.UtcNow);
            NotifyAssignee(ticket, "TICKET_CHANGED", $"{ticket.Code}: one person was removed");
        }
    }

    public async Task RescheduleAsync(
        string sourceModule, long sourceRef, DateTimeOffset dueAt, string? when, CancellationToken cancellationToken)
    {
        foreach (var ticket in await tickets.ListOpenBySourceAsync(sourceModule, sourceRef, cancellationToken))
        {
            ticket.Reschedule(dueAt, when, user.UserId, clock.UtcNow);
            NotifyAssignee(ticket, "TICKET_RESCHEDULED", $"{ticket.Code} has a new schedule: {when}");
        }
    }

    private void NotifyAssignee(ExecutionTicket ticket, string kind, string title)
    {
        if (ticket.AssigneeId is { } assigneeId)
        {
            notifier.ToUser(assigneeId, kind, title, "/tickets");
        }
    }
}
