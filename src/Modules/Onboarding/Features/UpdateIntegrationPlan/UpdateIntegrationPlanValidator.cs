namespace HRM.Onboarding.Features.UpdateIntegrationPlan;

internal sealed class UpdateIntegrationPlanValidator : AbstractValidator<UpdateIntegrationPlanCommand>
{
    public UpdateIntegrationPlanValidator()
    {
        RuleFor(x => x.Plan.Goals).Must(g => g is null || g.Count <= 30).WithMessage("Enter at most 30 goals.").OverridePropertyName("goals");
        RuleForEach(x => x.Plan.Goals).ChildRules(goal => goal.RuleFor(g => g.Text)
            .NotEmpty().WithMessage("Enter the goal.")
            .MaximumLength(500).WithMessage("A goal can have at most 500 characters.")).OverridePropertyName("goals");
        RuleFor(x => x.Plan.Checkins).Must(c => c is null || c.Count <= 30).WithMessage("Enter at most 30 check-ins.").OverridePropertyName("checkins");
        RuleForEach(x => x.Plan.Checkins).ChildRules(checkin => checkin.RuleFor(c => c.Note)
            .MaximumLength(1000).WithMessage("A note can have at most 1000 characters.")).OverridePropertyName("checkins");
    }
}
