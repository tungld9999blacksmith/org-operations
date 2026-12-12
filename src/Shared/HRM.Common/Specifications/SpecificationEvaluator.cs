using HRM.Common.Expressions;

namespace HRM.Common.Specifications;

/// <summary>
/// Applies a specification to an <see cref="IQueryable{T}"/>: criteria, ordering and paging.
/// Loading related data and change tracking depend on the persistence technology, so they are hooks
/// (<see cref="ApplyIncludes{T}"/>, <see cref="ApplyReadOnly{T}"/>) that adapters override; the defaults do nothing.
/// </summary>
public class SpecificationEvaluator
{
    public static SpecificationEvaluator Default { get; } = new();

    /// <param name="forCount">Only apply criteria (no includes, ordering or paging), for <c>Count</c> / <c>Any</c>.</param>
    public virtual IQueryable<T> GetQuery<T>(IQueryable<T> source, ISpecification<T> spec, bool forCount = false)
        where T : class
    {
        var query = source;

        if (spec.Criteria is not null)
        {
            query = query.Where(spec.Criteria);
        }

        if (forCount)
        {
            return query;
        }

        query = ApplyIncludes(query, spec);

        if (spec.IsReadOnly)
        {
            query = ApplyReadOnly(query);
        }

        for (var i = 0; i < spec.OrderBy.Count; i++)
        {
            query = QueryableOrdering.Order(query, spec.OrderBy[i].KeySelector, spec.OrderBy[i].Descending, thenBy: i > 0);
        }

        if (spec.Skip is { } skip)
        {
            query = query.Skip(skip);
        }

        if (spec.Take is { } take)
        {
            query = query.Take(take);
        }

        return query;
    }

    protected virtual IQueryable<T> ApplyIncludes<T>(IQueryable<T> query, ISpecification<T> spec)
        where T : class => query;

    protected virtual IQueryable<T> ApplyReadOnly<T>(IQueryable<T> query)
        where T : class => query;
}
