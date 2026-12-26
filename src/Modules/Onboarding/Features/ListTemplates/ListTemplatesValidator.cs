using FluentValidation;

namespace HRM.Onboarding.Features.ListTemplates;

internal sealed class ListTemplatesValidator : AbstractValidator<ListTemplatesQuery>
{
    public ListTemplatesValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("page phải từ 1 trở lên.");

        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("pageSize phải từ 1 đến 100.");
    }
}
