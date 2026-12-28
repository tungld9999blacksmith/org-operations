using HRM.Organization.Interfaces;

namespace HRM.TicketManagement.Common;

internal static class TicketRoles
{
    public const string SupportStaff = "SUPPORT_STAFF";
    public const string SupportLead = "SUPPORT_LEAD";
    public const string LineManager = "LINE_MANAGER";

    public const string CbStaff = "CB_STAFF";

    public static readonly string[] Handlers = [SupportStaff, SupportLead, LineManager, CbStaff];
    public static readonly string[] Support = [SupportStaff, SupportLead, CbStaff];
    public static readonly string[] Lead = [SupportLead];

    public static Error Denied(string message) => new(ErrorCodes.AccessDenied, message);
}

internal sealed record ScopedTicket(ExecutionTicket Ticket, bool IsAssignee, bool IsLead);

/// <summary>
/// Loads a ticket for the caller. Wrong role, or a ticket of someone else → 403 (AC-UC-ONB-03, AC-UC-ONB-14).
/// </summary>
internal sealed class TicketScope(IExecutionTicketRepository tickets, IOrganizationDirectory directory, ICurrentUser user)
{
    public async Task<Result<ScopedTicket>> LoadAsync(long ticketId, string[] roles, CancellationToken cancellationToken)
    {
        if (!roles.Any(user.IsInRole))
        {
            return Result<ScopedTicket>.Failure(ErrorCodes.AccessDenied, TicketRoles.Denied("Your role cannot do this on a ticket."));
        }

        var ticket = await tickets.FindAsync(ticketId, cancellationToken);
        var isAssignee = ticket is not null && ticket.AssigneeId == user.UserId;
        var isLead = ticket?.DepartmentId is { } departmentId && await LedDepartmentAsync(cancellationToken) == departmentId;
        if (ticket is null)
        {
            return Result<ScopedTicket>.Failure(ErrorCodes.ResourceNotFound, new Error(ErrorCodes.ResourceNotFound, $"Ticket not found: {ticketId}."));
        }

        return isAssignee || isLead
            ? Result<ScopedTicket>.Success(new ScopedTicket(ticket, isAssignee, isLead))
            : Result<ScopedTicket>.Failure(ErrorCodes.AccessDenied, TicketRoles.Denied("This ticket belongs to someone else."));
    }

    /// <summary>The department the caller leads, or null.</summary>
    public async Task<long?> LedDepartmentAsync(CancellationToken cancellationToken) =>
        user.IsInRole(TicketRoles.SupportLead) && await directory.FindEmployeeAsync(user.UserId, cancellationToken) is { IsLead: true } me
            ? me.DepartmentId
            : null;
}
