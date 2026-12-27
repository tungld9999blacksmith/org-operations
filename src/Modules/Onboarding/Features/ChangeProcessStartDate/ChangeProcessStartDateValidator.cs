using FluentValidation;

namespace HRM.Onboarding.Features.ChangeProcessStartDate;

internal sealed class ChangeProcessStartDateValidator : AbstractValidator<ChangeProcessStartDateCommand>
{
    public ChangeProcessStartDateValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.StartDate).NotEqual(default(DateOnly)).WithMessage("Select the new start date (D0).");
        RuleFor(x => x.Version).GreaterThanOrEqualTo(0).When(x => x.Version is not null);
    }
}
