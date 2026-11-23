using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.UpdateProcessPerson;

internal sealed class UpdateProcessPersonValidator : AbstractValidator<UpdateProcessPersonCommand>
{
    public UpdateProcessPersonValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("Mã process không hợp lệ.");
        RuleFor(x => x.PersonId).GreaterThan(0).WithMessage("Mã người mới không hợp lệ.");

        RuleFor(x => x.Patch.FullName)
            .NotEmpty().WithMessage("Họ tên không được để trống.")
            .MaximumLength(150).WithMessage("Họ tên tối đa 150 ký tự.")
            .When(x => x.Patch.FullName is not null);

        RuleFor(x => x.Patch.Email)
            .EmailAddress().WithMessage("Email không đúng định dạng.")
            .MaximumLength(254).WithMessage("Email tối đa 254 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Patch.Email));

        RuleFor(x => x.Patch.JobTitle)
            .MaximumLength(150).WithMessage("Chức danh tối đa 150 ký tự.");
    }
}
