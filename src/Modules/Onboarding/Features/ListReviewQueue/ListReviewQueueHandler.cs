namespace HRM.Onboarding.Features.ListReviewQueue;

internal sealed class ListReviewQueueHandler(ICaseRecordRepository records, ICurrentUser user)
    : IRequestHandler<ListReviewQueueQuery, Result<ReviewQueuePageResponse>>
{
    public async Task<Result<ReviewQueuePageResponse>> Handle(ListReviewQueueQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user))
        {
            return Fail.Denied<ReviewQueuePageResponse>("Only HR can view the review queue.");
        }

        var page = await records.ListReviewQueueAsync(request.Page, request.PageSize, cancellationToken);
        return Result<ReviewQueuePageResponse>.Success(new ReviewQueuePageResponse(
            page.Items.Select(i => new ReviewQueueItemResponse(i.CaseId, i.Name, i.StartDate, i.Pending, i.Flags)).ToList(),
            PageMeta.Of(request.Page, request.PageSize, page.Total)));
    }
}
