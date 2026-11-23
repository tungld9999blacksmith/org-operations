using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.UpdateStep;

internal sealed class UpdateStepValidator : AbstractValidator<UpdateStepCommand>
{
    public UpdateStepValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.StepId).GreaterThan(0).WithMessage("Mã chặng không hợp lệ.");
        RuleFor(x => x.Draft).SetValidator(new StepDraftValidator());
    }
}
