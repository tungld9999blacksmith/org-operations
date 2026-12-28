namespace HRM.Offboarding.Features.ReopenOffboardingOutcome;

internal sealed class ReopenOffboardingOutcomeValidator : AbstractValidator<ReopenOffboardingOutcomeCommand>
{
    public ReopenOffboardingOutcomeValidator() =>
        RuleFor(x => x.Body.Reason).NotEmpty().WithMessage("Enter the reason.").MinimumLength(3).WithMessage("Enter at least 3 characters.")
            .MaximumLength(500).WithMessage("The reason can have at most 500 characters.").OverridePropertyName("reason");
}
