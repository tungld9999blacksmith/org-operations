namespace HRM.Onboarding.Features.ListAssigneeAvailability;

internal sealed class ListAssigneeAvailabilityValidator : AbstractValidator<ListAssigneeAvailabilityQuery>
{
    public ListAssigneeAvailabilityValidator() =>
        RuleFor(x => x.To).GreaterThan(x => x.From).WithMessage("Select an end time after the start time.");
}
