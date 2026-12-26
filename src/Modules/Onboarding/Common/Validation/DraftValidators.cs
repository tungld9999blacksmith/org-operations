using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Common.Validation;

/// <summary>Validates the format of new hires on create or add (BR-DOC-02 applies only to imports from documents).</summary>
internal sealed class PersonDraftValidator : AbstractValidator<PersonDraft>
{
    public PersonDraftValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Enter the new hire’s full name.")
            .MaximumLength(150).WithMessage("Full name can have at most 150 characters.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("The email format is not valid.")
            .MaximumLength(254).WithMessage("Email can have at most 254 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.JobTitle)
            .MaximumLength(150).WithMessage("Job title can have at most 150 characters.");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("The department ID is not valid.")
            .When(x => x.DepartmentId is not null);

        RuleFor(x => x.ManagerId)
            .GreaterThan(0).WithMessage("The manager ID is not valid.")
            .When(x => x.ManagerId is not null);

        RuleFor(x => x.Source).IsInEnum().WithMessage("The input source is not valid.");
    }
}

/// <summary>Validates a step on create or update. The allowed day offset from D0 is a proposal and may change (configurable later).</summary>
internal sealed class StepDraftValidator : AbstractValidator<StepDraft>
{
    public StepDraftValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Enter the step name.")
            .MaximumLength(200).WithMessage("Step name can have at most 200 characters.");

        RuleFor(x => x.Phase).IsInEnum().WithMessage("The step phase is not valid.");

        RuleFor(x => x.DayOffset)
            .InclusiveBetween(-365, 365).WithMessage("The D0 offset must be from -365 to 365 days.");

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("Location can have at most 200 characters.");

        RuleFor(x => x.NewHireAction)
            .MaximumLength(1000).WithMessage("The new hire action can have at most 1000 characters.");
    }
}

/// <summary>Validates a preparation task on create.</summary>
internal sealed class PrepTaskDraftValidator : AbstractValidator<PrepTaskDraft>
{
    public PrepTaskDraftValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Enter the prep task text.")
            .MaximumLength(300).WithMessage("The text can have at most 300 characters.");

        RuleFor(x => x.AssigneeType).IsInEnum().WithMessage("The performing party is not valid.");

        RuleFor(x => x.AssigneeRef)
            .MaximumLength(100).WithMessage("The performing party ID can have at most 100 characters.");

        RuleFor(x => x.DayOffset)
            .InclusiveBetween(-365, 365).WithMessage("The D0 offset must be from -365 to 365 days.")
            .When(x => x.DayOffset is not null);
    }
}
