namespace HRM.Offboarding.Features.CreateOffboardingDocumentDraft;

internal sealed class CreateOffboardingDocumentDraftValidator : AbstractValidator<CreateOffboardingDocumentDraftCommand>
{
    public CreateOffboardingDocumentDraftValidator() =>
        RuleFor(x => x.Body.DocType).IsInEnum().WithMessage("Select the document type.").OverridePropertyName("docType");
}
