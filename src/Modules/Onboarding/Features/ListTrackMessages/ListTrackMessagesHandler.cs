namespace HRM.Onboarding.Features.ListTrackMessages;

internal sealed class ListTrackMessagesHandler(CaseAccess access, ICaseRecordRepository records)
    : IRequestHandler<ListTrackMessagesQuery, Result<MessagePageResponse>>
{
    public async Task<Result<MessagePageResponse>> Handle(ListTrackMessagesQuery request, CancellationToken cancellationToken)
    {
        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<MessagePageResponse>(context);
        }

        var channels = context.Value.VisibleChannels;
        if (ApiNames.TryParse<MessageChannel>(request.Channel, out var channel))
        {
            if (!channels.Contains(channel))
            {
                return Fail.Denied<MessagePageResponse>("You cannot read this channel.");
            }

            channels = [channel];
        }

        var (items, total) = await records.ListMessagesAsync(request.CaseId, channels, request.Page, request.PageSize, cancellationToken);
        return Result<MessagePageResponse>.Success(new MessagePageResponse(
            items.Select(TrackMessageResponse.From).ToList(), PageMeta.Of(request.Page, request.PageSize, total)));
    }
}
