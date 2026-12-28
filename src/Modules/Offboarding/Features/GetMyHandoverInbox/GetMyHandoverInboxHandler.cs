namespace HRM.Offboarding.Features.GetMyHandoverInbox;

internal sealed class GetMyHandoverInboxHandler(
    IOffboardingRepository processes, IRecordRepository records, ResponseBuilder responses, ICurrentUser user, OffboardingSchedule schedule)
    : IRequestHandler<GetMyHandoverInboxQuery, Result<ReceiverHomeResponse>>
{
    public async Task<Result<ReceiverHomeResponse>> Handle(GetMyHandoverInboxQuery request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OffboardingRoles.HandoverReceiver))
        {
            return Fail.Denied<ReceiverHomeResponse>("This page is for employees who take over work.");
        }

        var items = await records.ListInboxAsync(user.UserId, cancellationToken);
        var sessions = await records.ListReceiverSessionsAsync(user.UserId, cancellationToken);
        var leaverIds = items.Select(i => i.LeaverId).Concat(sessions.Select(s => s.LeaverId)).Distinct().ToList();
        var byLeaver = (await processes.ListByLeaversAsync(leaverIds, cancellationToken)).Where(p => p.IsPublished)
            .SelectMany(p => p.CurrentLeavers.Select(l => (l.Id, Process: p))).ToDictionary(x => x.Id, x => x.Process);
        items = items.Where(i => byLeaver.ContainsKey(i.LeaverId)).ToList();
        var mapper = await responses.RecordsAsync([user.UserId], cancellationToken);
        return Result.Success(new ReceiverHomeResponse(
            items.Select(mapper.ToResponse).ToList(),
            sessions.Where(s => byLeaver.ContainsKey(s.LeaverId)).Select(mapper.ToResponse).ToList(),
            items.Where(i => i is { Kind: HandoverKind.AdminRight, Status: not HandoverStatus.Returned })
                .Select(i => new RightTransferResponse(i.Title, i.Details ?? "Administrator right", schedule.LockAt(byLeaver[i.LeaverId].LastWorkingDay)))
                .ToList()));
    }
}
