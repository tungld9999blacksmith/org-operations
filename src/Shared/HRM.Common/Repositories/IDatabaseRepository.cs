using System.Linq.Expressions;
using HRM.Common.Filtering;
using HRM.Common.Pagination;
using HRM.Common.Sorting;
using HRM.Common.Specifications;

namespace HRM.Common.Repositories;

/// <summary>
/// Read operations every entity shares. Field names in filters and sorts are checked against the entity's
/// queryable fields (<see cref="IEntityFieldMap"/>), so request parameters can be passed through.
/// The primary key is always appended to the sort order as a tie-breaker, so results are deterministic.
/// </summary>
public interface IReadRepository<TEntity, in TId>
    where TEntity : class
{
    // ── Read ───────────────────────────────────────────────────────────

    /// <summary>The entity with this primary key, or <c>null</c>.</summary>
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>Like <see cref="GetByIdAsync"/> but throws <see cref="Errors.EntityNotFoundException"/> when missing.</summary>
    Task<TEntity> GetByIdOrThrowAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>True when at least one row matches every filter.</summary>
    Task<bool> ExistsAsync(IEnumerable<FilterCondition>? filters = null, CancellationToken cancellationToken = default);

    /// <summary>Number of rows matching every filter.</summary>
    Task<int> CountAsync(IEnumerable<FilterCondition>? filters = null, CancellationToken cancellationToken = default);

    // ── Search ─────────────────────────────────────────────────────────

    /// <summary>All rows where <paramref name="field"/> equals <paramref name="value"/>.</summary>
    Task<IReadOnlyList<TEntity>> FindByAsync(
        string field, object? value, IEnumerable<SortField>? orderBy = null, CancellationToken cancellationToken = default);

    /// <summary>First row where <paramref name="field"/> equals <paramref name="value"/>, or <c>null</c>.</summary>
    Task<TEntity?> FindOneByAsync(string field, object? value, CancellationToken cancellationToken = default);

    /// <summary>All rows where <paramref name="field"/> is one of <paramref name="values"/> (empty values → empty list).</summary>
    Task<IReadOnlyList<TEntity>> FindInAsync<TValue>(
        string field, IEnumerable<TValue> values, IEnumerable<SortField>? orderBy = null, CancellationToken cancellationToken = default);

    /// <summary>All rows matching every filter (filters are AND-ed).</summary>
    Task<IReadOnlyList<TEntity>> SearchAsync(
        IEnumerable<FilterCondition>? filters = null,
        IEnumerable<SortField>? orderBy = null,
        int? limit = null,
        int? offset = null,
        CancellationToken cancellationToken = default);

    /// <summary>First row matching every filter, or <c>null</c>.</summary>
    Task<TEntity?> FindOneAsync(
        IEnumerable<FilterCondition>? filters = null, IEnumerable<SortField>? orderBy = null, CancellationToken cancellationToken = default);

    // ── Specification ──────────────────────────────────────────────────

    Task<IReadOnlyList<TEntity>> ListAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

    Task<TEntity?> FirstOrDefaultAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

    /// <summary>Counts rows matching the criteria (ignores ordering and paging of the specification).</summary>
    Task<int> CountAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

    // ── Pagination ─────────────────────────────────────────────────────
    // `where` is an extra fixed predicate (scope, permissions) AND-ed with the request filters.

    /// <summary>Page-number pagination.</summary>
    Task<OffsetPage<TEntity>> PaginateOffsetAsync(
        OffsetPageRequest request, Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);

    /// <summary>Rows strictly after the sort-key values in <see cref="KeysetPageRequest.After"/>. Sort fields must be NOT NULL.</summary>
    Task<KeysetPage<TEntity>> PaginateKeysetAsync(
        KeysetPageRequest request, Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);

    /// <summary>Bidirectional pagination with opaque next / previous cursors. Sort fields must be NOT NULL.</summary>
    Task<CursorPage<TEntity>> PaginateCursorAsync(
        CursorPageRequest request, Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);
}

/// <summary>
/// Read and write operations every entity shares.
/// <para>
/// Transactions: write methods only stage changes and never commit. The caller owns the unit of work and commits
/// once per request (in HRM: <c>IUnitOfWork.SaveChangesAsync</c>). Database-generated ids are available after that commit.
/// </para>
/// </summary>
public interface IDatabaseRepository<TEntity, in TId> : IReadRepository<TEntity, TId>
    where TEntity : class
{
    // ── Create ─────────────────────────────────────────────────────────

    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    // ── Update ─────────────────────────────────────────────────────────

    /// <summary>
    /// Sets field values on a loaded entity. Primary keys cannot change. Intended for simple records; for aggregates,
    /// change state through the aggregate's own methods so its invariants hold.
    /// </summary>
    Task<TEntity> UpdateAsync(TEntity entity, IReadOnlyDictionary<string, object?> values, CancellationToken cancellationToken = default);

    /// <summary>Loads by id then <see cref="UpdateAsync"/>; throws <see cref="Errors.EntityNotFoundException"/> when missing.</summary>
    Task<TEntity> UpdateByIdAsync(TId id, IReadOnlyDictionary<string, object?> values, CancellationToken cancellationToken = default);

    // ── Delete ─────────────────────────────────────────────────────────

    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Deletes by id; <c>false</c> when nothing matched.</summary>
    Task<bool> DeleteByIdAsync(TId id, CancellationToken cancellationToken = default);
}
