namespace HRM.Offboarding.Features.PostOffboardingTaskProgress;

internal sealed class PostOffboardingTaskProgressValidator : AbstractValidator<PostOffboardingTaskProgressCommand>
{
    public PostOffboardingTaskProgressValidator()
    {
        RuleFor(x => x.Body.TaskCode).NotEmpty().WithMessage("Select the task.").MaximumLength(40).WithMessage("Select an existing task.")
            .OverridePropertyName("taskCode");
        RuleFor(x => x.Body.Percent).InclusiveBetween(0, 100).WithMessage("Enter a percentage from 0 to 100.")
            .Must((x, percent) => percent is not null || x.Body.Complete == true).WithMessage("Enter the progress, or mark the task as done.")
            .OverridePropertyName("percent");
        RuleFor(x => x.Body.Result).NotEmpty().When(x => x.Body.Complete == true).WithMessage("Enter the result.").OverridePropertyName("result");
        RuleFor(x => x.Body.Result).MaximumLength(1000).WithMessage("The result can have at most 1000 characters.").OverridePropertyName("result");
        RuleFor(x => x.Body.Note).MaximumLength(1000).WithMessage("The note can have at most 1000 characters.").OverridePropertyName("note");
    }
}
