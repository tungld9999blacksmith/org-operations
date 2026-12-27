namespace HRM.Onboarding.Features.ListSessions;

internal sealed class ListSessionsValidator : AbstractValidator<ListSessionsQuery>
{
    public ListSessionsValidator()
    {
        RuleFor(x => x.To).GreaterThan(x => x.From).WithMessage("Select an end after the start.");
        RuleFor(x => x.To).Must((x, to) => to - x.From <= TimeSpan.FromDays(92)).WithMessage("Select a period of at most 92 days.");
    }
}
