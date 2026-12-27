namespace HRM.TicketManagement.Common;

/// <summary>The end of every ticket action: audit, callback to the source module, one save, then the response.</summary>
internal sealed class TicketWorkflow(
    IExecutionTicketRepository tickets, IEnumerable<IStepTicketCallback> callbacks, TicketViews views, IUnitOfWork unitOfWork,
    IAuditLog audit, ICurrentUser user, IClock clock)
{
    public IStepTicketCallback? CallbackOf(ExecutionTicket ticket) => callbacks.FirstOrDefault(c => c.Handles(ticket.SourceModule));

    public async Task<Result<ExecutionTicketResponse>> FinishAsync(
        ExecutionTicket ticket, Result change, TicketChangeKind kind, string? note, CancellationToken cancellationToken)
    {
        if (change.IsFailure)
        {
            return Fail(change);
        }

        audit.Add($"TICKET_{kind.ToString().ToUpperInvariant()}", "ticket", ticket.Id);
        if (CallbackOf(ticket) is { } callback)
        {
            var open = await tickets.ListOpenBySourceAsync(ticket.SourceModule, ticket.SourceRef, cancellationToken);
            await callback.OnChangedAsync(new TicketChange(
                kind, ticket.SourceModule, ticket.SourceRef, ticket.Code, ticket.AssigneeId, ticket.DepartmentId, user.UserId, note,
                clock.UtcNow, open.Count(t => t.Id != ticket.Id)), cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ExecutionTicketResponse>.Success((await views.ToResponsesAsync([ticket], cancellationToken))[0]);
    }

    public static Result<ExecutionTicketResponse> Fail(Result source) =>
        Result<ExecutionTicketResponse>.Failure(source.ErrorCode!, source.Errors.ToArray());

    public static Result<ExecutionTicketResponse> Denied(string message) =>
        Result<ExecutionTicketResponse>.Failure(ErrorCodes.AccessDenied, TicketRoles.Denied(message));
}
