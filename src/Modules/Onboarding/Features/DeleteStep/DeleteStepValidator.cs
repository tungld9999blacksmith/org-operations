using FluentValidation;

namespace HRM.Onboarding.Features.DeleteStep;

internal sealed class DeleteStepValidator : AbstractValidator<DeleteStepCommand>
{
    public DeleteStepValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.StepId).GreaterThan(0).WithMessage("The step ID is not valid.");
    }
}
