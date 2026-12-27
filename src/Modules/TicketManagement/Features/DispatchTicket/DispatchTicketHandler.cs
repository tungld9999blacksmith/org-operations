using HRM.Notifications.Interfaces;
using HRM.Organization.Interfaces;

namespace HRM.TicketManagement.Features.DispatchTicket;

internal sealed class DispatchTicketHandler(
    TicketScope scope, TicketWorkflow workflow, IOrganizationDirectory directory, INotifier notifier, ICurrentUser user, IClock clock)
    : IRequestHandler<DispatchTicketCommand, Result<ExecutionTicketResponse>>
{
    public async Task<Result<ExecutionTicketResponse>> Handle(DispatchTicketCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.TicketId, TicketRoles.Lead, cancellationToken);
        if (loaded.IsFailure)
        {
            return TicketWorkflow.Fail(loaded);
        }

        if (!loaded.Value.IsLead)
        {
            return TicketWorkflow.Denied("Only the lead of the receiving department can dispatch this ticket.");
        }

        var ticket = loaded.Value.Ticket;
        var assignee = await directory.FindEmployeeAsync(request.UserId, cancellationToken);
        if (assignee is null || assignee.DepartmentId != ticket.DepartmentId)
        {
            return Result<ExecutionTicketResponse>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "Select a person of the receiving department.", "userId"));
        }

        var dispatched = ticket.Dispatch(assignee.UserId, assignee.FullName, user.UserId, clock.UtcNow);
        if (dispatched.IsSuccess)
        {
            notifier.ToUser(assignee.UserId, "TICKET_ASSIGNED", $"{ticket.Code}: {ticket.Title}", "/tickets");
        }

        return await workflow.FinishAsync(ticket, dispatched, TicketChangeKind.Dispatched, null, cancellationToken);
    }
}
