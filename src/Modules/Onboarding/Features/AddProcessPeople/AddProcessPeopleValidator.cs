using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.AddProcessPeople;

internal sealed class AddProcessPeopleValidator : AbstractValidator<AddProcessPeopleCommand>
{
    public AddProcessPeopleValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.People).NotEmpty().WithMessage("Thêm ít nhất một người mới.");
        RuleForEach(x => x.People).SetValidator(new PersonDraftValidator());
    }
}
