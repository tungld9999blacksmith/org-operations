using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.UpdateProcess;

internal sealed class UpdateProcessValidator : AbstractValidator<UpdateProcessCommand>
{
    public UpdateProcessValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nhập tên process.")
            .MaximumLength(OnboardingProcess.MaxNameLength).WithMessage("Tên process tối đa 200 ký tự.")
            .When(x => x.Name is not null);

        RuleFor(x => x.Version).GreaterThanOrEqualTo(0).When(x => x.Version is not null);
    }
}
