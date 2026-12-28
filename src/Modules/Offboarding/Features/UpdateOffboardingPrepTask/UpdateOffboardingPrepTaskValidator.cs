namespace HRM.Offboarding.Features.UpdateOffboardingPrepTask;

internal sealed class UpdateOffboardingPrepTaskValidator : AbstractValidator<UpdateOffboardingPrepTaskCommand>
{
    public UpdateOffboardingPrepTaskValidator()
    {
        RuleFor(x => x.Body.NotApplicableReason).Must(r => r is null || !string.IsNullOrWhiteSpace(r)).WithMessage("Enter why this does not apply.")
            .MaximumLength(500).WithMessage("The reason can have at most 500 characters.").OverridePropertyName("notApplicableReason");
        RuleFor(x => x.Body.NotApplicableReason).Null().When(x => x.Body.Done == false)
            .WithMessage("Remove the reason to reopen the task.").OverridePropertyName("notApplicableReason");
        RuleFor(x => x.Body.Note).MaximumLength(OffboardingPrepTask.MaxNoteLength).WithMessage("The note can have at most 1000 characters.")
            .OverridePropertyName("note");
    }
}
