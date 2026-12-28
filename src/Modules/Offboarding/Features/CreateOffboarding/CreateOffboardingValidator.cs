namespace HRM.Offboarding.Features.CreateOffboarding;

internal sealed class CreateOffboardingValidator : AbstractValidator<CreateOffboardingCommand>
{
    public CreateOffboardingValidator()
    {
        RuleFor(x => x.Body.Type).IsInEnum().WithMessage("Select a single or a batch case.").OverridePropertyName("type");
        RuleFor(x => x.Body.ReasonCode).IsInEnum().WithMessage("Select the reason.").OverridePropertyName("reasonCode");
        RuleFor(x => x.Body.Name).MaximumLength(OffboardingProcess.MaxNameLength).WithMessage("The name can have at most 200 characters.")
            .OverridePropertyName("name");
        RuleForEach(x => x.Body.Leavers).NotNull().WithMessage("Enter the leaver.").OverridePropertyName("leavers");
        RuleFor(x => x.Body.Leavers).Must(l => l is null || l.Count <= 100).WithMessage("Add at most 100 leavers at a time.")
            .OverridePropertyName("leavers");
        RuleFor(x => x.Body.ResignationIds).Must(l => l is null || l.Count <= 100).WithMessage("Add at most 100 requests at a time.")
            .OverridePropertyName("resignationIds");
    }
}
