namespace HRM.Offboarding.Features.AssignOffboardingStep;

internal sealed class AssignOffboardingStepValidator : AbstractValidator<AssignOffboardingStepCommand>
{
    public AssignOffboardingStepValidator() =>
        RuleFor(x => x.Body.Mode).IsInEnum().WithMessage("Select a department or a person.").OverridePropertyName("mode");
}
