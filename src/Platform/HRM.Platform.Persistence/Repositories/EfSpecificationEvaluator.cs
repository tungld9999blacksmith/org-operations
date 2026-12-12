using HRM.Common.Specifications;
using Microsoft.EntityFrameworkCore;

namespace HRM.Platform.Persistence.Repositories;

/// <summary>Specification evaluator for EF Core: adds <c>Include</c> for related data and <c>AsNoTracking</c> for read-only specifications.</summary>
public sealed class EfSpecificationEvaluator : SpecificationEvaluator
{
    public static new EfSpecificationEvaluator Default { get; } = new();

    protected override IQueryable<T> ApplyIncludes<T>(IQueryable<T> query, ISpecification<T> spec)
    {
        query = spec.Includes.Aggregate(query, (q, include) => q.Include(include));
        query = spec.IncludeStrings.Aggregate(query, (q, include) => q.Include(include));

        // Several collection includes multiply rows (cartesian explosion); load them with separate queries.
        return spec.Includes.Count + spec.IncludeStrings.Count > 1 ? query.AsSplitQuery() : query;
    }

    protected override IQueryable<T> ApplyReadOnly<T>(IQueryable<T> query) => query.AsNoTracking();
}
