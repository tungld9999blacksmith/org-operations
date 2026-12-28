using System.Linq.Expressions;

namespace HRM.Offboarding.Common;

internal static class Paging
{
    public static void AddPagingRules<T>(this AbstractValidator<T> validator, Expression<Func<T, int>> page, Expression<Func<T, int>> pageSize)
    {
        validator.RuleFor(page).InclusiveBetween(1, 100_000).WithMessage("The page number must be at least 1.");
        validator.RuleFor(pageSize).InclusiveBetween(1, 100).WithMessage("The page size must be from 1 to 100.");
    }
}
