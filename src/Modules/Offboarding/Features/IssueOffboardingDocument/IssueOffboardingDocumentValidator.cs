namespace HRM.Offboarding.Features.IssueOffboardingDocument;

internal sealed class IssueOffboardingDocumentValidator : AbstractValidator<IssueOffboardingDocumentCommand>
{
    public IssueOffboardingDocumentValidator() =>
        RuleFor(x => x.Body.Body).Must(b => b is null || !string.IsNullOrWhiteSpace(b)).WithMessage("Enter the document text.")
            .MaximumLength(OffboardingDocument.MaxBodyLength).WithMessage("The document can have at most 20000 characters.").OverridePropertyName("body");
}
