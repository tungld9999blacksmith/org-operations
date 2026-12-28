namespace HRM.Offboarding.Features.CreateOffboardingStep;

internal sealed class CreateOffboardingStepValidator : AbstractValidator<CreateOffboardingStepCommand>
{
    public CreateOffboardingStepValidator() => RuleFor(x => x.Body).SetValidator(new StepBodyValidator()).OverridePropertyName(string.Empty);
}
