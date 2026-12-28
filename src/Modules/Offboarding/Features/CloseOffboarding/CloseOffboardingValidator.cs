namespace HRM.Offboarding.Features.CloseOffboarding;

internal sealed class CloseOffboardingValidator : AbstractValidator<CloseOffboardingCommand>
{
    public CloseOffboardingValidator() =>
        RuleFor(x => x.Body.Note).MaximumLength(2000).WithMessage("The note can have at most 2000 characters.").OverridePropertyName("note");
}
