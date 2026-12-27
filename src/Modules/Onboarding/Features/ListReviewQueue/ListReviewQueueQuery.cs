namespace HRM.Onboarding.Features.ListReviewQueue;

/// <summary>Cases with submitted documents to review. Operation <c>listReviewQueue</c>.</summary>
internal sealed record ListReviewQueueQuery(int Page, int PageSize) : IQuery<ReviewQueuePageResponse>;
