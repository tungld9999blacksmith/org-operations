using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.CreateProcess;

internal sealed class CreateProcessValidator : AbstractValidator<CreateProcessCommand>
{
    public CreateProcessValidator()
    {
        RuleFor(x => x.Type).IsInEnum().WithMessage("Select the process type: single or batch.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Enter the process name.")
            .MaximumLength(200).WithMessage("Process name can have at most 200 characters.");

        RuleFor(x => x.StartDate)
            .NotEqual(default(DateOnly)).WithMessage("Select the start date (D0).");

        RuleForEach(x => x.People).SetValidator(new PersonDraftValidator());
    }
}
