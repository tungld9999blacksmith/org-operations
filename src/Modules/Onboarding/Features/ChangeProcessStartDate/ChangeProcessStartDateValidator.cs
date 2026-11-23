using FluentValidation;

namespace HRM.Onboarding.Features.ChangeProcessStartDate;

internal sealed class ChangeProcessStartDateValidator : AbstractValidator<ChangeProcessStartDateCommand>
{
    public ChangeProcessStartDateValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.StartDate).NotEqual(default(DateOnly)).WithMessage("Chọn ngày đi làm (D0) mới.");
        RuleFor(x => x.Version).GreaterThanOrEqualTo(0).When(x => x.Version is not null);
    }
}
