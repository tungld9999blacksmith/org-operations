using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.CreateProcess;

internal sealed class CreateProcessValidator : AbstractValidator<CreateProcessCommand>
{
    public CreateProcessValidator()
    {
        RuleFor(x => x.Type).IsInEnum().WithMessage("Chọn loại process: đơn hoặc đợt.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nhập tên process.")
            .MaximumLength(200).WithMessage("Tên process tối đa 200 ký tự.");

        RuleFor(x => x.StartDate)
            .NotEqual(default(DateOnly)).WithMessage("Chọn ngày đi làm (D0).");

        RuleForEach(x => x.People).SetValidator(new PersonDraftValidator());
    }
}
