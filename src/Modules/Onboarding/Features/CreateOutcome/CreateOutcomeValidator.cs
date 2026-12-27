namespace HRM.Onboarding.Features.CreateOutcome;

internal sealed class CreateOutcomeValidator : AbstractValidator<CreateOutcomeCommand>
{
    public CreateOutcomeValidator()
    {
        RuleFor(x => x.Outcome.Text).NotEmpty().WithMessage("Enter the expected outcome.")
            .MaximumLength(StepOutcome.MaxTextLength).WithMessage("The outcome can have at most 300 characters.").OverridePropertyName("text");
        RuleFor(x => x.Outcome.AssigneeRef)
            .Must(r => long.TryParse(r, out var id) && id > 0).WithMessage("Select who is responsible for the outcome.")
            .When(x => x.Outcome.AssigneeType != OutcomeAssigneeType.NewHire)
            .OverridePropertyName("assigneeRef");
    }
}
