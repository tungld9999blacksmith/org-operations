using HRM.Notifications.Interfaces;
using HRM.Organization.Interfaces;

namespace HRM.TicketManagement.Features.DeclineTicket;

internal sealed class DeclineTicketHandler(
    TicketScope scope, TicketWorkflow workflow, IOrganizationDirectory directory, INotifier notifier, ICurrentUser user, IClock clock)
    : IRequestHandler<DeclineTicketCommand, Result<ExecutionTicketResponse>>
{
    public async Task<Result<ExecutionTicketResponse>> Handle(DeclineTicketCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.TicketId, TicketRoles.Handlers, cancellationToken);
        if (loaded.IsFailure)
        {
            return TicketWorkflow.Fail(loaded);
        }

        if (!loaded.Value.IsAssignee)
        {
            return TicketWorkflow.Denied("Only the assignee can decline this ticket.");
        }

        var reason = request.Reason.Trim();
        if (request.SuggestedUserId is { } suggestedId)
        {
            var suggested = await directory.FindEmployeeAsync(suggestedId, cancellationToken);
            if (suggested is null)
            {
                return Result<ExecutionTicketResponse>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "Select an existing employee as the suggested assignee.", "suggestedUserId"));
            }

            reason += $" Suggested: {suggested.FullName}.";
        }

        var ticket = loaded.Value.Ticket;
        var declined = ticket.Decline(reason, user.UserId, clock.UtcNow);
        if (declined.IsSuccess && workflow.CallbackOf(ticket) is { } callback)
        {
            notifier.ToRole(callback.HrRole, "TICKET_DECLINED", $"{ticket.Code} was declined: {ticket.Title}", callback.ProcessLink(ticket.ProcessId));
        }

        return await workflow.FinishAsync(ticket, declined, TicketChangeKind.Declined, reason, cancellationToken);
    }
}
