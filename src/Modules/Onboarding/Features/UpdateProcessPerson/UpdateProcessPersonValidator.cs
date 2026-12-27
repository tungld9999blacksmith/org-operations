using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.UpdateProcessPerson;

internal sealed class UpdateProcessPersonValidator : AbstractValidator<UpdateProcessPersonCommand>
{
    public UpdateProcessPersonValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.PersonId).GreaterThan(0).WithMessage("The new hire ID is not valid.");

        RuleFor(x => x.Patch.FullName)
            .NotEmpty().WithMessage("Full name cannot be empty.")
            .MaximumLength(150).WithMessage("Full name can have at most 150 characters.")
            .When(x => x.Patch.FullName is not null);

        RuleFor(x => x.Patch.Email)
            .EmailAddress().WithMessage("The email format is not valid.")
            .MaximumLength(254).WithMessage("Email can have at most 254 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Patch.Email));

        RuleFor(x => x.Patch.JobTitle)
            .MaximumLength(150).WithMessage("Job title can have at most 150 characters.");
    }
}
