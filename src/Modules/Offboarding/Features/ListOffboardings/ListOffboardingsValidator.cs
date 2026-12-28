namespace HRM.Offboarding.Features.ListOffboardings;

internal sealed class ListOffboardingsValidator : AbstractValidator<ListOffboardingsQuery>
{
    public ListOffboardingsValidator()
    {
        this.AddPagingRules(x => x.Page, x => x.PageSize);
        RuleFor(x => x.Status).Must(s => s is null || ApiNames.TryParse<OffboardingStatus>(s, out _))
            .WithMessage($"Use one of these statuses: {string.Join(", ", Enum.GetValues<OffboardingStatus>().Select(ApiNames.Of))}.");
        RuleFor(x => x.TimeStatus).Must(s => s is null || ApiNames.TryParse<TimeStatus>(s, out _))
            .WithMessage($"Use one of these time statuses: {string.Join(", ", Enum.GetValues<TimeStatus>().Select(ApiNames.Of))}.");
    }
}
