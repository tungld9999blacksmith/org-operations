namespace HRM.Onboarding.Features.CreateSession;

internal sealed class CreateSessionValidator : AbstractValidator<CreateSessionCommand>
{
    public CreateSessionValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Enter the session title.")
            .MaximumLength(OnboardingSession.MaxTitleLength).WithMessage("The title can have at most 200 characters.");
        RuleFor(x => x.EndAt).GreaterThan(x => x.StartAt).WithMessage("Select an end time after the start time.");
        RuleFor(x => x.Room).MaximumLength(100).WithMessage("The room can have at most 100 characters.");
        RuleFor(x => x.CaseIds).Must(ids => ids.Count <= 500).WithMessage("A session can have at most 500 new hires.");
    }
}
