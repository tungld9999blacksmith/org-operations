namespace HRM.Offboarding.Features.CreateHandoverItem;

internal sealed class CreateHandoverItemHandler(
    CaseScope scope, IRecordRepository records, HandoverLists lists, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CreateHandoverItemCommand, Result<HandoverItemResponse>>
{
    public async Task<Result<HandoverItemResponse>> Handle(CreateHandoverItemCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(request.LeaverId, HandoverLists.WriterRoles, HandoverLists.CanWrite, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<HandoverItemResponse>(loaded);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (!process.AcceptsWork || leaver.HandoverConfirmedAt is not null)
        {
            return Fail.Conflict<HandoverItemResponse>("The handover is already confirmed or the case is closed.");
        }

        if (await lists.CheckAsync(process, leaver, request.Body, cancellationToken) is { } error)
        {
            return Result<HandoverItemResponse>.Failure(error.Code, error);
        }

        var body = request.Body;
        var item = new HandoverItem(leaver, new HandoverDraft(body.Kind, body.Title, body.ReceiverId, body.Details, body.Link, body.DueDate), schedule,
            process.LastWorkingDay, user.UserId, clock.UtcNow);
        records.Add(item);
        audit.Add("HANDOVER_ITEM_ADDED", "offboarding_leaver", leaver.Id, onBehalf: viewer.Self?.Id != leaver.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.RecordsAsync([item.ReceiverId], cancellationToken)).ToResponse(item));
    }
}
