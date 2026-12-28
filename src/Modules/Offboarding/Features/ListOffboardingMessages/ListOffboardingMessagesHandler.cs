namespace HRM.Offboarding.Features.ListOffboardingMessages;

internal sealed class ListOffboardingMessagesHandler(CaseScope scope, IRecordRepository records, TrackerBuilder tracker)
    : IRequestHandler<ListOffboardingMessagesQuery, Result<CaseMessagePageResponse>>
{
    public async Task<Result<CaseMessagePageResponse>> Handle(ListOffboardingMessagesQuery request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.CaseId, TrackerAccess.Roles, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<CaseMessagePageResponse>(loaded);
        }

        var (process, viewer) = loaded.Value;
        MessageChannel? channel = ApiNames.TryParse<MessageChannel>(request.Channel, out var parsed) ? parsed : null;
        if (!viewer.SeesInternal)
        {
            if (channel == MessageChannel.Internal)
            {
                return Fail.Denied<CaseMessagePageResponse>("You cannot read internal messages.");
            }

            channel = MessageChannel.Common;
        }

        var (items, total) = await records.ListMessagesAsync(process.Id, channel, request.Page, request.PageSize, cancellationToken);
        var visible = items.Any(m => m.TaskCode is not null)
            ? (await tracker.BuildAsync(process, cancellationToken)).Where(i => TrackerPrivacy.CanSee(viewer, i)).Select(i => i.Code).ToHashSet()
            : [];

        // The tag of a task the caller may not see is left out; the message stays.
        return Result.Success(new CaseMessagePageResponse(
            items.Select(RecordMapper.ToResponse).Select(m => m.TaskCode is { } code && !visible.Contains(code) ? m with { TaskCode = null } : m).ToList(),
            PageMeta.Of(request.Page, request.PageSize, total)));
    }
}
