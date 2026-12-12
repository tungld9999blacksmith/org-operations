using HRM.Common.Filtering;
using HRM.Common.Repositories;
using HRM.Common.Specifications;
using Microsoft.EntityFrameworkCore;

namespace HRM.Platform.Persistence.Repositories;

/// <summary>
/// EF Core / PostgreSQL implementation of <see cref="IDatabaseRepository{TEntity,TId}"/>. All query logic
/// (filters, sorting, specifications, offset / keyset / cursor pagination) comes from
/// <see cref="GenericRepository{TEntity,TId}"/>; this class only runs the queries and stages writes on the
/// <see cref="DbContext"/>.
/// <para>
/// Bind it to an entity in the module's <c>Infrastructure/Persistence</c> by subclassing:
/// <code>
/// internal sealed class PrepTaskRepository(HrmDbContext db)
///     : SqlRepository&lt;PrepTask, long&gt;(db), IPrepTaskRepository
/// {
///     protected override IReadOnlyList&lt;SortField&gt; DefaultOrderBy =&gt; [SortField.Desc("CreatedAt")];
///
///     // Default scoping for every read (soft delete).
///     protected override IQueryable&lt;PrepTask&gt; Query() =&gt; base.Query().Where(t =&gt; t.DeletedAt == null);
/// }
///
/// await repo.FindInAsync("Status", ["Open", "Overdue"], ct);
/// await repo.PaginateCursorAsync(new CursorPageRequest(Limit: 20, Cursor: token, Filters: [Filter.Eq("processId", 12)]), ct: ct);
/// </code>
/// </para>
/// <para>
/// Transactions: write methods only stage changes on the context and never call <c>SaveChanges</c>. The handler
/// commits once through <c>IUnitOfWork.SaveChangesAsync</c>; database-generated ids are set after that call.
/// </para>
/// Every field name coming from callers (filters, sort, update values, keyset keys) is checked against the
/// mapped properties of the EF Core model, so request parameters can be passed through without exposing
/// arbitrary members.
/// </summary>
public class SqlRepository<TEntity, TId>(DbContext db) : GenericRepository<TEntity, TId>
    where TEntity : class
{
    private IEntityFieldMap? _fields;
    private FilterExpressionBuilder<TEntity>? _filterBuilder;

    protected DbContext Db { get; } = db;

    protected DbSet<TEntity> Set => Db.Set<TEntity>();

    protected override IEntityFieldMap Fields => _fields ??= EfEntityFieldMap.For<TEntity>(Db.Model);

    protected override FilterExpressionBuilder<TEntity> FilterBuilder =>
        _filterBuilder ??= new NpgsqlFilterExpressionBuilder<TEntity>(Fields);

    protected override SpecificationEvaluator Evaluator => EfSpecificationEvaluator.Default;

    /// <summary>Starting query for every read. Override to add scoping (<c>Where</c>), <c>Include</c> or <c>AsNoTracking</c>.</summary>
    protected override IQueryable<TEntity> Query() => Set;

    protected override Task<List<TEntity>> ToListAsync(IQueryable<TEntity> query, CancellationToken cancellationToken) =>
        EntityFrameworkQueryableExtensions.ToListAsync(query, cancellationToken);

    protected override Task<TEntity?> FirstOrDefaultAsync(IQueryable<TEntity> query, CancellationToken cancellationToken) =>
        EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(query, cancellationToken);

    protected override Task<int> CountAsync(IQueryable<TEntity> query, CancellationToken cancellationToken) =>
        EntityFrameworkQueryableExtensions.CountAsync(query, cancellationToken);

    protected override Task<bool> AnyAsync(IQueryable<TEntity> query, CancellationToken cancellationToken) =>
        EntityFrameworkQueryableExtensions.AnyAsync(query, cancellationToken);

    protected override async Task AddCoreAsync(TEntity entity, CancellationToken cancellationToken) =>
        await Set.AddAsync(entity, cancellationToken);

    protected override Task AddRangeCoreAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken) =>
        Set.AddRangeAsync(entities, cancellationToken);

    protected override void RemoveCore(TEntity entity) => Set.Remove(entity);

    /// <summary>Writes through the change tracker, so private setters and backing fields work and the column is marked modified.</summary>
    protected override void SetFieldValue(TEntity entity, EntityField field, object? value)
    {
        if (Db.Entry(entity).State == EntityState.Detached)
        {
            Set.Attach(entity);
        }

        Db.Entry(entity).Property(field.Name).CurrentValue = value;
    }
}
