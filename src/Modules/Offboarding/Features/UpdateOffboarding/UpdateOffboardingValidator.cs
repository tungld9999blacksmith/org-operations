namespace HRM.Offboarding.Features.UpdateOffboarding;

internal sealed class UpdateOffboardingValidator : AbstractValidator<UpdateOffboardingCommand>
{
    public UpdateOffboardingValidator()
    {
        RuleFor(x => x.Body.Name).Must(n => n is null || !string.IsNullOrWhiteSpace(n)).WithMessage("Enter the name.")
            .MaximumLength(OffboardingProcess.MaxNameLength).WithMessage("The name can have at most 200 characters.").OverridePropertyName("name");
        RuleFor(x => x.Body.Notes).MaximumLength(OffboardingProcess.MaxNotesLength).WithMessage("The notes can have at most 4000 characters.")
            .OverridePropertyName("notes");
    }
}
