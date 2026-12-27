using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.SetStepVariants;

internal sealed class SetStepVariantsValidator : AbstractValidator<SetStepVariantsCommand>
{
    public SetStepVariantsValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.StepId).GreaterThan(0).WithMessage("The step ID is not valid.");
        RuleFor(x => x.Kind).IsInEnum().WithMessage("The value group is not valid.");

        RuleForEach(x => x.Values).ChildRules(v =>
        {
            v.RuleFor(x => x.PersonId).GreaterThan(0).WithMessage("The new hire ID is not valid.");
            v.RuleFor(x => x.Value)
                .NotEmpty().WithMessage("Enter a value for each person.")
                .MaximumLength(500).WithMessage("A value can have at most 500 characters.");
        });
    }
}
