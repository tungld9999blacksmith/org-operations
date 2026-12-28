namespace HRM.Offboarding.Features.PostOffboardingMessage;

internal sealed class PostOffboardingMessageHandler(
    CaseScope scope, IRecordRepository records, TrackerBuilder tracker, IOrganizationDirectory directory, CaseNotices notices, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<PostOffboardingMessageCommand, Result<CaseMessageResponse>>
{
    public async Task<Result<CaseMessageResponse>> Handle(PostOffboardingMessageCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.CaseId, TrackerAccess.Roles, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<CaseMessageResponse>(loaded);
        }

        var (process, viewer) = loaded.Value;
        var body = request.Body;
        if (body.Channel == MessageChannel.Internal && !viewer.SeesInternal)
        {
            return Fail.Denied<CaseMessageResponse>("You cannot post internal messages.");
        }

        if (!process.IsOpen && !process.AcceptsWork)
        {
            return Fail.Conflict<CaseMessageResponse>("The case is closed.");
        }

        if (body.TaskCode is { } taskCode
            && (await tracker.BuildAsync(process, cancellationToken)).FirstOrDefault(i => i.Code == taskCode) is var task
            && (task is null || !TrackerPrivacy.CanSee(viewer, task)))
        {
            return Fail.Invalid<CaseMessageResponse>("Select a task of this case.", "taskCode");
        }

        var name = (await directory.FindEmployeeAsync(user.UserId, cancellationToken))?.FullName ?? $"User {user.UserId}";
        var message = new CaseMessage(process.Id, body.Channel, body.Text, body.TaskCode, user.UserId, name, viewer.RoleName, clock.UtcNow);
        records.Add(message);
        if (!viewer.IsHr)
        {
            notices.ToHr("CASE_MESSAGE", $"New message in {process.Name}", Links.Case(process.Id));
        }

        if (body.Channel == MessageChannel.Common && viewer.Self is null && process.IsPublished)
        {
            notices.ToLeavers(process, "CASE_MESSAGE", $"New message in {process.Name}");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(RecordMapper.ToResponse(message));
    }
}
