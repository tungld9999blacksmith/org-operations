namespace HRM.Offboarding.Features.CreateOffboardingPrepTask;

internal sealed class CreateOffboardingPrepTaskValidator : AbstractValidator<CreateOffboardingPrepTaskCommand>
{
    public CreateOffboardingPrepTaskValidator()
    {
        RuleFor(x => x.Body.Text).NotEmpty().WithMessage("Enter the task.")
            .MaximumLength(OffboardingPrepTask.MaxTextLength).WithMessage("The task can have at most 300 characters.").OverridePropertyName("text");
        RuleFor(x => x.Body.AssigneeType).IsInEnum().WithMessage("Select who does this.").OverridePropertyName("assigneeType");
        RuleFor(x => x.Body.LwdOffset).InclusiveBetween(-250, 250).WithMessage("Enter an offset from -250 to 250 working days.")
            .OverridePropertyName("lwdOffset");
    }
}
