using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.ListReviewQueue;

internal sealed class ListReviewQueueValidator : AbstractValidator<ListReviewQueueQuery>
{
    public ListReviewQueueValidator() => this.Paging(x => x.Page, x => x.PageSize);
}
