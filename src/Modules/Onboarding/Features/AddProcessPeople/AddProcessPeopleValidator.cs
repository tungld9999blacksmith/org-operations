using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.AddProcessPeople;

internal sealed class AddProcessPeopleValidator : AbstractValidator<AddProcessPeopleCommand>
{
    public AddProcessPeopleValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
        RuleFor(x => x.People).NotEmpty().WithMessage("Add at least one new hire.");
        RuleForEach(x => x.People).SetValidator(new PersonDraftValidator());
    }
}
