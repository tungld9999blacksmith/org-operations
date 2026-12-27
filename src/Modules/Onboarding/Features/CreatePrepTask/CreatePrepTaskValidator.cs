using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.CreatePrepTask;

internal sealed class CreatePrepTaskValidator : AbstractValidator<CreatePrepTaskCommand>
{
    public CreatePrepTaskValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.Draft).SetValidator(new PrepTaskDraftValidator());
    }
}
