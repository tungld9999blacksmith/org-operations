using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.SetStepVariants;

internal sealed class SetStepVariantsValidator : AbstractValidator<SetStepVariantsCommand>
{
    public SetStepVariantsValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.StepId).GreaterThan(0).WithMessage("Mã chặng không hợp lệ.");
        RuleFor(x => x.Kind).IsInEnum().WithMessage("Nhóm giá trị không hợp lệ.");

        RuleForEach(x => x.Values).ChildRules(v =>
        {
            v.RuleFor(x => x.PersonId).GreaterThan(0).WithMessage("Mã người mới không hợp lệ.");
            v.RuleFor(x => x.Value)
                .NotEmpty().WithMessage("Nhập giá trị cho từng người.")
                .MaximumLength(500).WithMessage("Giá trị tối đa 500 ký tự.");
        });
    }
}
