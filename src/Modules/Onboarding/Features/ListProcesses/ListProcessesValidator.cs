using FluentValidation;
using HRM.Onboarding.Common;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.ListProcesses;

internal sealed class ListProcessesValidator : AbstractValidator<ListProcessesQuery>
{
    public ListProcessesValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("page phải từ 1 trở lên.");

        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("pageSize phải từ 1 đến 100.");

        RuleFor(x => x.Status)
            .Must(s => s is null || ApiNames.TryParse<ProcessStatus>(s, out _))
            .WithMessage("status phải là DRAFT, RUNNING hoặc DONE.");

        RuleFor(x => x.TimeStatus)
            .Must(s => s is null || s == "OVERDUE")
            .WithMessage("Hiện chỉ lọc timeStatus=OVERDUE.");
    }
}
