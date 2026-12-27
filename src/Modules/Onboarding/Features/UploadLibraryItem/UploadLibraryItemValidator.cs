namespace HRM.Onboarding.Features.UploadLibraryItem;

internal sealed class UploadLibraryItemValidator : AbstractValidator<UploadLibraryItemCommand>
{
    public UploadLibraryItemValidator() => RuleFor(x => x.Note).MaximumLength(500).WithMessage("The note can have at most 500 characters.");
}
