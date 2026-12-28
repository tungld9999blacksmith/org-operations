namespace HRM.Offboarding.Features.UpdateOffboardingStep;

internal sealed class UpdateOffboardingStepValidator : AbstractValidator<UpdateOffboardingStepCommand>
{
    public UpdateOffboardingStepValidator() => RuleFor(x => x.Body).SetValidator(new StepBodyValidator()).OverridePropertyName(string.Empty);
}
