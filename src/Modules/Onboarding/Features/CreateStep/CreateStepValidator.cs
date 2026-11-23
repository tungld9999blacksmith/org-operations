using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.CreateStep;

internal sealed class CreateStepValidator : AbstractValidator<CreateStepCommand>
{
    public CreateStepValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.Draft).SetValidator(new StepDraftValidator());
    }
}
