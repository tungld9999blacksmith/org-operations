namespace HRM.Offboarding.Features.AddLeavers;

internal sealed class AddLeaversValidator : AbstractValidator<AddLeaversCommand>
{
    public AddLeaversValidator()
    {
        RuleFor(x => x.Body.Leavers).NotEmpty().WithMessage("Add at least one leaver.")
            .Must(l => l is null || l.Count <= 100).WithMessage("Add at most 100 leavers at a time.").OverridePropertyName("leavers");
        RuleForEach(x => x.Body.Leavers).NotNull().WithMessage("Enter the leaver.").OverridePropertyName("leavers");
    }
}
