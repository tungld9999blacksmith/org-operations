namespace HRM.Onboarding.Features.CompleteOutcome;

internal sealed class CompleteOutcomeValidator : AbstractValidator<CompleteOutcomeCommand>
{
    public CompleteOutcomeValidator() =>
        RuleFor(x => x.Result).MaximumLength(500).WithMessage("The result can have at most 500 characters.");
}
