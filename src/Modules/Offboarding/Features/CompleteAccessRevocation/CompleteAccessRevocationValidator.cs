namespace HRM.Offboarding.Features.CompleteAccessRevocation;

internal sealed class CompleteAccessRevocationValidator : AbstractValidator<CompleteAccessRevocationCommand>
{
    public CompleteAccessRevocationValidator() =>
        RuleFor(x => x.Body.Note).MaximumLength(1000).WithMessage("The note can have at most 1000 characters.").OverridePropertyName("note");
}
