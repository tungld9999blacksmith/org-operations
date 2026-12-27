namespace HRM.Onboarding.Features.UpdateDocumentFields;

internal sealed class UpdateDocumentFieldsValidator : AbstractValidator<UpdateDocumentFieldsCommand>
{
    public UpdateDocumentFieldsValidator() => RuleFor(x => x.Fields).NotEmpty().WithMessage("Enter at least one value.");
}
