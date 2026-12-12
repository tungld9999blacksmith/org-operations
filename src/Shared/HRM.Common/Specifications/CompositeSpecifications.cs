using HRM.Common.Expressions;

namespace HRM.Common.Specifications;

// Composites combine only the criteria. Includes, ordering, paging and the read-only flag come from the left
// operand (the inner one for Not), so "baseSpec & extraFilter" keeps the shape of baseSpec.

/// <summary>Rows matching both specifications.</summary>
public sealed class AndSpecification<T> : Specification<T>
{
    public AndSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        CopyShapeFrom(left);
        Where((left.Criteria ?? PredicateCombiner.True<T>()).And(right.Criteria ?? PredicateCombiner.True<T>()));
    }
}

/// <summary>Rows matching either specification.</summary>
public sealed class OrSpecification<T> : Specification<T>
{
    public OrSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        CopyShapeFrom(left);
        Where((left.Criteria ?? PredicateCombiner.True<T>()).Or(right.Criteria ?? PredicateCombiner.True<T>()));
    }
}

/// <summary>Rows not matching the inner specification.</summary>
public sealed class NotSpecification<T> : Specification<T>
{
    public NotSpecification(ISpecification<T> inner)
    {
        CopyShapeFrom(inner);
        Where((inner.Criteria ?? PredicateCombiner.True<T>()).Not());
    }
}

public static class SpecificationExtensions
{
    public static ISpecification<T> And<T>(this ISpecification<T> left, ISpecification<T> right) => new AndSpecification<T>(left, right);

    public static ISpecification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right) => new OrSpecification<T>(left, right);

    public static ISpecification<T> Not<T>(this ISpecification<T> inner) => new NotSpecification<T>(inner);
}
