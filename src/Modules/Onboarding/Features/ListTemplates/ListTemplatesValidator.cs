using FluentValidation;

namespace HRM.Onboarding.Features.ListTemplates;

internal sealed class ListTemplatesValidator : AbstractValidator<ListTemplatesQuery>
{
    public ListTemplatesValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("page must be 1 or greater.");

        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("pageSize must be from 1 to 100.");
    }
}
