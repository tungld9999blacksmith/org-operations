namespace HRM.Offboarding.Common;

/// <summary>Validation shared by the create and the update of a step.</summary>
internal sealed class StepBodyValidator : AbstractValidator<StepWriteBody>
{
    public StepBodyValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Enter the title.")
            .MaximumLength(OffboardingStep.MaxTitleLength).WithMessage("The title can have at most 200 characters.").OverridePropertyName("title");
        RuleFor(x => x.Phase).IsInEnum().WithMessage("Select the phase.").OverridePropertyName("phase");
        RuleFor(x => x.LwdOffset).InclusiveBetween(-250, 250).WithMessage("Enter an offset from -250 to 250 working days.")
            .Must((body, offset) => body.Phase switch
            {
                OffboardingPhase.BeforeLwd => offset < 0,
                OffboardingPhase.Lwd => offset == 0,
                _ => offset > 0,
            }).WithMessage("Use a negative offset before the last working day, 0 on that day and a positive offset after it.")
            .OverridePropertyName("lwdOffset");
        RuleFor(x => x.Location).MaximumLength(200).WithMessage("The location can have at most 200 characters.").OverridePropertyName("location");
        RuleFor(x => x.LeaverAction).MaximumLength(500).WithMessage("The leaver action can have at most 500 characters.")
            .OverridePropertyName("leaverAction");
        RuleFor(x => x.EndTime)
            .Must((body, end) => string.IsNullOrEmpty(body.StartTime) || string.IsNullOrEmpty(end) || string.CompareOrdinal(end, body.StartTime) > 0)
            .WithMessage("Select an end time after the start time.").OverridePropertyName("endTime");
    }
}
