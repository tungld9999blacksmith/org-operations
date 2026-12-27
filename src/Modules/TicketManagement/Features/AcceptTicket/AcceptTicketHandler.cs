namespace HRM.TicketManagement.Features.AcceptTicket;

internal sealed class AcceptTicketHandler(TicketScope scope, TicketWorkflow workflow, ICurrentUser user, IClock clock)
    : IRequestHandler<AcceptTicketCommand, Result<ExecutionTicketResponse>>
{
    public async Task<Result<ExecutionTicketResponse>> Handle(AcceptTicketCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.TicketId, TicketRoles.Handlers, cancellationToken);
        if (loaded.IsFailure)
        {
            return TicketWorkflow.Fail(loaded);
        }

        var ticket = loaded.Value.Ticket;
        return loaded.Value.IsAssignee
            ? await workflow.FinishAsync(ticket, ticket.Accept(user.UserId, clock.UtcNow), TicketChangeKind.Accepted, null, cancellationToken)
            : TicketWorkflow.Denied("Only the assignee can accept this ticket.");
    }
}
