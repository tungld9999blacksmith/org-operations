using FluentValidation;
using HRM.Onboarding.Common;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Features.ListProcesses;

internal sealed class ListProcessesValidator : AbstractValidator<ListProcessesQuery>
{
    public ListProcessesValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("page must be 1 or greater.");

        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("pageSize must be from 1 to 100.");

        RuleFor(x => x.Status)
            .Must(s => s is null || ApiNames.TryParse<ProcessStatus>(s, out _))
            .WithMessage("status must be DRAFT, RUNNING or DONE.");

        RuleFor(x => x.TimeStatus)
            .Must(s => s is null || s == "OVERDUE")
            .WithMessage("Only the filter timeStatus=OVERDUE is currently supported.");
    }
}
