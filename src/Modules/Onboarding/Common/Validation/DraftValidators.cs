using FluentValidation;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Common.Validation;

/// <summary>Kiểm định dạng người mới khi tạo hoặc thêm (BR-DOC-02 chỉ áp dụng khi nhập từ giấy tờ).</summary>
internal sealed class PersonDraftValidator : AbstractValidator<PersonDraft>
{
    public PersonDraftValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Nhập họ tên người mới.")
            .MaximumLength(150).WithMessage("Họ tên tối đa 150 ký tự.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email không đúng định dạng.")
            .MaximumLength(254).WithMessage("Email tối đa 254 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.JobTitle)
            .MaximumLength(150).WithMessage("Chức danh tối đa 150 ký tự.");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("Mã phòng ban không hợp lệ.")
            .When(x => x.DepartmentId is not null);

        RuleFor(x => x.ManagerId)
            .GreaterThan(0).WithMessage("Mã quản lý không hợp lệ.")
            .When(x => x.ManagerId is not null);

        RuleFor(x => x.Source).IsInEnum().WithMessage("Nguồn nhập không hợp lệ.");
    }
}

/// <summary>Kiểm định chặng khi tạo hoặc sửa. Khoảng ngày lệch D0 là đề xuất, có thể đổi (cấu hình sau).</summary>
internal sealed class StepDraftValidator : AbstractValidator<StepDraft>
{
    public StepDraftValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Nhập tên chặng.")
            .MaximumLength(200).WithMessage("Tên chặng tối đa 200 ký tự.");

        RuleFor(x => x.Phase).IsInEnum().WithMessage("Giai đoạn chặng không hợp lệ.");

        RuleFor(x => x.DayOffset)
            .InclusiveBetween(-365, 365).WithMessage("Số ngày lệch D0 phải từ -365 đến 365.");

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("Địa điểm tối đa 200 ký tự.");

        RuleFor(x => x.NewHireAction)
            .MaximumLength(1000).WithMessage("Hành động của người mới tối đa 1000 ký tự.");
    }
}

/// <summary>Kiểm định việc chuẩn bị khi tạo.</summary>
internal sealed class PrepTaskDraftValidator : AbstractValidator<PrepTaskDraft>
{
    public PrepTaskDraftValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Nhập nội dung việc chuẩn bị.")
            .MaximumLength(300).WithMessage("Nội dung tối đa 300 ký tự.");

        RuleFor(x => x.AssigneeType).IsInEnum().WithMessage("Bên thực hiện không hợp lệ.");

        RuleFor(x => x.AssigneeRef)
            .MaximumLength(100).WithMessage("Mã bên thực hiện tối đa 100 ký tự.");

        RuleFor(x => x.DayOffset)
            .InclusiveBetween(-365, 365).WithMessage("Số ngày lệch D0 phải từ -365 đến 365.")
            .When(x => x.DayOffset is not null);
    }
}
