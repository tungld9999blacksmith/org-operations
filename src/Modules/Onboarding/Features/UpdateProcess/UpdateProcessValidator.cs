using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.UpdateProcess;

internal sealed class UpdateProcessValidator : AbstractValidator<UpdateProcessCommand>
{
    public UpdateProcessValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Enter the process name.")
            .MaximumLength(OnboardingProcess.MaxNameLength).WithMessage("Process name can have at most 200 characters.")
            .When(x => x.Name is not null);

        RuleFor(x => x.Version).GreaterThanOrEqualTo(0).When(x => x.Version is not null);
    }
}
