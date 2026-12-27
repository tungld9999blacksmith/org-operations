using FluentValidation;

namespace HRM.Onboarding.Features.UpdatePrepTask;

internal sealed class UpdatePrepTaskValidator : AbstractValidator<UpdatePrepTaskCommand>
{
    public UpdatePrepTaskValidator()
    {
        RuleFor(x => x.PrepTaskId).GreaterThan(0).WithMessage("The prep task ID is not valid.");
        RuleFor(x => x.Patch.AssigneeRef)
            .MaximumLength(100).WithMessage("The performing party ID can have at most 100 characters.");
        RuleFor(x => x.Patch.NotApplicableReason)
            .MaximumLength(1000).WithMessage("The not-applicable reason can have at most 1000 characters.");
        RuleFor(x => x.Patch.AssigneeType)
            .IsInEnum().WithMessage("The performing party is not valid.")
            .When(x => x.Patch.AssigneeType is not null);
    }
}
