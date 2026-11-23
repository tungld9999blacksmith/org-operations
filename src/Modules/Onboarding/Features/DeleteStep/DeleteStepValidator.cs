using FluentValidation;

namespace HRM.Onboarding.Features.DeleteStep;

internal sealed class DeleteStepValidator : AbstractValidator<DeleteStepCommand>
{
    public DeleteStepValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.StepId).GreaterThan(0).WithMessage("Mã chặng không hợp lệ.");
    }
}
