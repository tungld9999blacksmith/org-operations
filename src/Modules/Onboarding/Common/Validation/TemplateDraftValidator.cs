using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Common.Validation;

/// <summary>
/// Request-level checks for <c>TemplateWrite</c>. The aggregate repeats the business checks (name, effective date,
/// a responsible department on every step) so they hold whatever the entry point.
/// </summary>
internal sealed class TemplateDraftValidator : AbstractValidator<TemplateDraft>
{
    public TemplateDraftValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nhập tên mẫu.")
            .MaximumLength(OnboardingTemplate.MaxNameLength).WithMessage($"Tên mẫu tối đa {OnboardingTemplate.MaxNameLength} ký tự.");

        RuleFor(x => x.PositionGroup).MaximumLength(OnboardingTemplate.MaxScopeLength)
            .WithMessage($"Nhóm vị trí tối đa {OnboardingTemplate.MaxScopeLength} ký tự.");
        RuleFor(x => x.Location).MaximumLength(OnboardingTemplate.MaxScopeLength)
            .WithMessage($"Địa điểm tối đa {OnboardingTemplate.MaxScopeLength} ký tự.");
        RuleFor(x => x.ContractType).MaximumLength(OnboardingTemplate.MaxScopeLength)
            .WithMessage($"Loại hợp đồng tối đa {OnboardingTemplate.MaxScopeLength} ký tự.");

        RuleFor(x => x.EffectiveFrom).NotEqual(default(DateOnly)).WithMessage("Chọn ngày hiệu lực.");

        RuleFor(x => x.Steps).NotEmpty().WithMessage("Thêm ít nhất một chặng.");

        RuleForEach(x => x.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.Title)
                .NotEmpty().WithMessage("Nhập tên chặng.")
                .MaximumLength(200).WithMessage("Tên chặng tối đa 200 ký tự.");
            step.RuleFor(s => s.Phase).IsInEnum().WithMessage("Chọn giai đoạn: BEFORE, DAY1 hoặc WEEK1.");
            step.RuleFor(s => s.DefaultDepartmentId).NotNull().WithMessage("Chọn phòng ban phụ trách chặng.");
            step.RuleForEach(s => s.Outcomes)
                .NotEmpty().WithMessage("Nhập nội dung kết quả cần đạt.")
                .MaximumLength(500).WithMessage("Kết quả cần đạt tối đa 500 ký tự.");
        });
    }
}
