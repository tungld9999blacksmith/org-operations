namespace HRM.Onboarding.Features.ConfirmDocumentField;

internal sealed class ConfirmDocumentFieldValidator : AbstractValidator<ConfirmDocumentFieldCommand>
{
    public ConfirmDocumentFieldValidator()
    {
        RuleFor(x => x.FinalValue).NotEmpty().WithMessage("Enter the value.")
            .MaximumLength(OnboardingDocument.MaxValueLength).WithMessage("The value can have at most 500 characters.");
        RuleFor(x => x.Resolution).MaximumLength(500).WithMessage("The resolution can have at most 500 characters.");
    }
}
