using FluentValidation;

namespace HRM.Onboarding.Features.RemoveProcessPerson;

internal sealed class RemoveProcessPersonValidator : AbstractValidator<RemoveProcessPersonCommand>
{
    public RemoveProcessPersonValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.PersonId).GreaterThan(0).WithMessage("The new hire ID is not valid.");
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Enter the reason for removing the new hire.")
            .MinimumLength(3).WithMessage("The removal reason must have at least 3 characters.")
            .MaximumLength(1000).WithMessage("The removal reason can have at most 1000 characters.");
    }
}
