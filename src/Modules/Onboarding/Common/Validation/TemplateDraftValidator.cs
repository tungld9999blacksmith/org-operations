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
            .NotEmpty().WithMessage("Enter the template name.")
            .MaximumLength(OnboardingTemplate.MaxNameLength).WithMessage($"The template name can have at most {OnboardingTemplate.MaxNameLength} characters.");

        RuleFor(x => x.PositionGroup).MaximumLength(OnboardingTemplate.MaxScopeLength)
            .WithMessage($"The position group can have at most {OnboardingTemplate.MaxScopeLength} characters.");
        RuleFor(x => x.Location).MaximumLength(OnboardingTemplate.MaxScopeLength)
            .WithMessage($"The location can have at most {OnboardingTemplate.MaxScopeLength} characters.");
        RuleFor(x => x.ContractType).MaximumLength(OnboardingTemplate.MaxScopeLength)
            .WithMessage($"The contract type can have at most {OnboardingTemplate.MaxScopeLength} characters.");

        RuleFor(x => x.EffectiveFrom).NotEqual(default(DateOnly)).WithMessage("Select the effective date.");

        RuleFor(x => x.Steps).NotEmpty().WithMessage("Add at least one step.");

        RuleForEach(x => x.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.Title)
                .NotEmpty().WithMessage("Enter the step name.")
                .MaximumLength(200).WithMessage("Step name can have at most 200 characters.");
            step.RuleFor(s => s.Phase).IsInEnum().WithMessage("Select a phase: BEFORE, DAY1 or WEEK1.");
            step.RuleFor(s => s.DefaultDepartmentId).NotNull().WithMessage("Select the department responsible for the step.");
            step.RuleForEach(s => s.Outcomes)
                .NotEmpty().WithMessage("Enter the expected result.")
                .MaximumLength(500).WithMessage("The expected result can have at most 500 characters.");
        });
    }
}
