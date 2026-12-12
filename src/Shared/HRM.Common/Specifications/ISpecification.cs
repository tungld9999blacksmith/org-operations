using System.Linq.Expressions;

namespace HRM.Common.Specifications;

/// <summary>One ordering key of a specification. <see cref="KeySelector"/> is <c>x => x.Field</c> with the field's own type.</summary>
public sealed record OrderClause(LambdaExpression KeySelector, bool Descending);

/// <summary>
/// A named, reusable query: filter criteria plus optional related data to load, ordering and paging.
/// A repository runs it through a <see cref="SpecificationEvaluator"/>.
/// </summary>
public interface ISpecification<T>
{
    /// <summary>Filter; <c>null</c> means every row.</summary>
    Expression<Func<T, bool>>? Criteria { get; }

    /// <summary>Related data to load, as navigation expressions (<c>x => x.Steps</c>).</summary>
    IReadOnlyList<Expression<Func<T, object>>> Includes { get; }

    /// <summary>Related data to load, as dotted paths (<c>"_steps._variants"</c>); used for private navigations.</summary>
    IReadOnlyList<string> IncludeStrings { get; }

    /// <summary>Ordering keys, first one is the primary order.</summary>
    IReadOnlyList<OrderClause> OrderBy { get; }

    int? Skip { get; }

    int? Take { get; }

    bool IsPagingEnabled { get; }

    /// <summary>Results are for display only: the repository may skip change tracking.</summary>
    bool IsReadOnly { get; }

    /// <summary>Evaluates <see cref="Criteria"/> in memory (domain checks, tests).</summary>
    bool IsSatisfiedBy(T entity);
}
