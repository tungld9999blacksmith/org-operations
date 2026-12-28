namespace HRM.Offboarding.Features.ListOffboardingMessages;

internal sealed class ListOffboardingMessagesValidator : AbstractValidator<ListOffboardingMessagesQuery>
{
    public ListOffboardingMessagesValidator()
    {
        this.AddPagingRules(x => x.Page, x => x.PageSize);
        RuleFor(x => x.Channel).Must(c => c is null || ApiNames.TryParse<MessageChannel>(c, out _)).WithMessage("Use COMMON or INTERNAL.");
    }
}
