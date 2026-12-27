namespace HRM.Onboarding.Features.VerifyOriginalDocument;

internal sealed class VerifyOriginalDocumentValidator : AbstractValidator<VerifyOriginalDocumentCommand>
{
    public VerifyOriginalDocumentValidator() =>
        RuleFor(x => x.Differences).MaximumLength(1000).WithMessage("The differences can have at most 1000 characters.");
}
