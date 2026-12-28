namespace HRM.Offboarding.Features.CompleteOffboardingOutcome;

internal sealed class CompleteOffboardingOutcomeValidator : AbstractValidator<CompleteOffboardingOutcomeCommand>
{
    public CompleteOffboardingOutcomeValidator() =>
        RuleFor(x => x.Body.Result).MaximumLength(OffboardingOutcome.MaxResultLength).WithMessage("The result can have at most 1000 characters.")
            .OverridePropertyName("result");
}
