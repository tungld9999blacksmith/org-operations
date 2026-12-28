namespace HRM.Offboarding.Features.CreateOffboardingOutcome;

internal sealed class CreateOffboardingOutcomeValidator : AbstractValidator<CreateOffboardingOutcomeCommand>
{
    public CreateOffboardingOutcomeValidator()
    {
        RuleFor(x => x.Body.Text).NotEmpty().WithMessage("Enter the outcome.")
            .MaximumLength(OffboardingOutcome.MaxTextLength).WithMessage("The outcome can have at most 300 characters.").OverridePropertyName("text");
        RuleFor(x => x.Body.AssigneeType).IsInEnum().WithMessage("Select who does this.").OverridePropertyName("assigneeType");
    }
}
