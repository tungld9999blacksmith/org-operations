namespace HRM.TicketManagement.Features.PostTicketProgress;

internal sealed class PostTicketProgressHandler(TicketScope scope, TicketWorkflow workflow, ICurrentUser user, IClock clock)
    : IRequestHandler<PostTicketProgressCommand, Result<ExecutionTicketResponse>>
{
    public async Task<Result<ExecutionTicketResponse>> Handle(PostTicketProgressCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.TicketId, TicketRoles.Support, cancellationToken);
        if (loaded.IsFailure)
        {
            return TicketWorkflow.Fail(loaded);
        }

        var ticket = loaded.Value.Ticket;
        return await workflow.FinishAsync(
            ticket, ticket.Progress(request.Text, user.UserId, clock.UtcNow), TicketChangeKind.Progress, request.Text.Trim(), cancellationToken);
    }
}
