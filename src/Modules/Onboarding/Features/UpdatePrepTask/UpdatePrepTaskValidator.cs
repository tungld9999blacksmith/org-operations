using FluentValidation;

namespace HRM.Onboarding.Features.UpdatePrepTask;

internal sealed class UpdatePrepTaskValidator : AbstractValidator<UpdatePrepTaskCommand>
{
    public UpdatePrepTaskValidator()
    {
        RuleFor(x => x.PrepTaskId).GreaterThan(0).WithMessage("Mã việc chuẩn bị không hợp lệ.");
        RuleFor(x => x.Patch.AssigneeRef)
            .MaximumLength(100).WithMessage("Mã bên thực hiện tối đa 100 ký tự.");
        RuleFor(x => x.Patch.NotApplicableReason)
            .MaximumLength(1000).WithMessage("Lý do không áp dụng tối đa 1000 ký tự.");
        RuleFor(x => x.Patch.AssigneeType)
            .IsInEnum().WithMessage("Bên thực hiện không hợp lệ.")
            .When(x => x.Patch.AssigneeType is not null);
    }
}
