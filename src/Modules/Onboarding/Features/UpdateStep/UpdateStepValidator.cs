using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.UpdateStep;

internal sealed class UpdateStepValidator : AbstractValidator<UpdateStepCommand>
{
    public UpdateStepValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.StepId).GreaterThan(0).WithMessage("The step ID is not valid.");
        RuleFor(x => x.Draft).SetValidator(new StepDraftValidator());
    }
}
