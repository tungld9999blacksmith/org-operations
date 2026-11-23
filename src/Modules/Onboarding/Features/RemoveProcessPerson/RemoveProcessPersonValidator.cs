using FluentValidation;

namespace HRM.Onboarding.Features.RemoveProcessPerson;

internal sealed class RemoveProcessPersonValidator : AbstractValidator<RemoveProcessPersonCommand>
{
    public RemoveProcessPersonValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.PersonId).GreaterThan(0).WithMessage("Mã người mới không hợp lệ.");
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Nhập lý do gỡ người mới.")
            .MinimumLength(3).WithMessage("Lý do gỡ tối thiểu 3 ký tự.")
            .MaximumLength(1000).WithMessage("Lý do gỡ tối đa 1000 ký tự.");
    }
}
