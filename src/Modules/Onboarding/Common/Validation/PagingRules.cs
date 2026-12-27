namespace HRM.Onboarding.Common.Validation;

internal static class PagingRules
{
    public static void Paging<T>(this AbstractValidator<T> validator, System.Linq.Expressions.Expression<Func<T, int>> page,
        System.Linq.Expressions.Expression<Func<T, int>> pageSize)
    {
        validator.RuleFor(page).InclusiveBetween(1, 100_000).WithMessage("The page number must be at least 1.");
        validator.RuleFor(pageSize).InclusiveBetween(1, 100).WithMessage("The page size must be from 1 to 100.");
    }
}
