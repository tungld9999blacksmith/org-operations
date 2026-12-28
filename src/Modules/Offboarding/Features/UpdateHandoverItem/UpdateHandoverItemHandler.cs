namespace HRM.Offboarding.Features.UpdateHandoverItem;

internal sealed class UpdateHandoverItemHandler(
    CaseScope scope, IRecordRepository records, HandoverLists lists, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<UpdateHandoverItemCommand, Result<HandoverItemResponse>>
{
    public async Task<Result<HandoverItemResponse>> Handle(UpdateHandoverItemCommand request, CancellationToken cancellationToken)
    {
        if (!HandoverLists.WriterRoles.Any(user.IsInRole))
        {
            return Fail.Denied<HandoverItemResponse>("Your role cannot change handover items.");
        }

        var item = await records.FindAsync<HandoverItem>(request.ItemId, cancellationToken);
        var loaded = item is null
            ? null
            : await scope.LoadLeaverAsync(item.LeaverId, HandoverLists.WriterRoles, HandoverLists.CanWrite, cancellationToken);
        if (item is null || loaded!.IsFailure)
        {
            return Fail.NotFound<HandoverItemResponse>("Handover item", request.ItemId);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (!process.AcceptsWork)
        {
            return Fail.Conflict<HandoverItemResponse>("The case is closed.");
        }

        if (await lists.CheckAsync(process, leaver, request.Body, cancellationToken) is { } error)
        {
            return Result<HandoverItemResponse>.Failure(error.Code, error);
        }

        var body = request.Body;
        var updated = item.Update(new HandoverDraft(body.Kind, body.Title, body.ReceiverId, body.Details, body.Link, body.DueDate), schedule,
            process.LastWorkingDay, user.UserId, clock.UtcNow);
        if (updated.IsFailure)
        {
            return Fail.Forward<HandoverItemResponse>(updated);
        }

        audit.Add("HANDOVER_ITEM_UPDATED", "handover_item", item.Id, onBehalf: viewer.Self?.Id != leaver.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.RecordsAsync([item.ReceiverId], cancellationToken)).ToResponse(item));
    }
}
