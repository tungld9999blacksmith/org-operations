using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.ListTrackMessages;

internal sealed class ListTrackMessagesValidator : AbstractValidator<ListTrackMessagesQuery>
{
    public ListTrackMessagesValidator()
    {
        RuleFor(x => x.Channel).Must(c => c is null || ApiNames.TryParse<MessageChannel>(c, out _)).WithMessage("The channel is not valid.");
        this.Paging(x => x.Page, x => x.PageSize);
    }
}
