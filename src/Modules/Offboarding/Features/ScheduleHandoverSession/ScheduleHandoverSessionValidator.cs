namespace HRM.Offboarding.Features.ScheduleHandoverSession;

internal sealed class ScheduleHandoverSessionValidator : AbstractValidator<ScheduleHandoverSessionCommand>
{
    public ScheduleHandoverSessionValidator()
    {
        RuleFor(x => x.Body.EndAt).GreaterThan(x => x.Body.StartAt).WithMessage("Select an end time after the start time.")
            .Must((x, end) => end - x.Body.StartAt <= TimeSpan.FromHours(12)).WithMessage("A session can take at most 12 hours.")
            .OverridePropertyName("endAt");
        RuleFor(x => x.Body.Place).MaximumLength(200).WithMessage("The place can have at most 200 characters.").OverridePropertyName("place");
        RuleFor(x => x.Body.Topic).MaximumLength(500).WithMessage("The topic can have at most 500 characters.").OverridePropertyName("topic");
    }
}
