using System.Linq.Expressions;
using System.Reflection;
using HRM.Common.Errors;
using HRM.Common.Expressions;
using HRM.Common.Filtering;
using HRM.Common.Pagination;
using HRM.Common.Sorting;
using HRM.Common.Specifications;

namespace HRM.Common.Repositories;

/// <summary>
/// Technology-neutral implementation of <see cref="IDatabaseRepository{TEntity,TId}"/> on top of
/// <see cref="IQueryable{T}"/>. All query logic lives here (filters, sorting, specifications, offset / keyset /
/// cursor pagination); a subclass only supplies the data source and how to run a query and stage a write.
/// <list type="bullet">
/// <item>Database adapter: <c>HRM.Platform.Persistence.Repositories.SqlRepository</c> (EF Core).</item>
/// <item>Tests: subclass over an in-memory list.</item>
/// </list>
/// Keyset / cursor pagination:
/// <list type="bullet">
/// <item>The primary key is always appended to the sort order as a tie-breaker, so the order is total and no row is skipped or repeated.</item>
/// <item>Sort fields must be NOT NULL (<c>NULL</c> breaks the row comparison).</item>
/// <item><c>HasPrevious</c> on a forward page (and <c>HasNext</c> on a backward page) is inferred from the cursor, not re-queried.</item>
/// </list>
/// </summary>
public abstract class GenericRepository<TEntity, TId> : IDatabaseRepository<TEntity, TId>
    where TEntity : class
{
    private FilterExpressionBuilder<TEntity>? _filterBuilder;

    /// <summary>Fields callers may reference by name, and the primary key.</summary>
    protected abstract IEntityFieldMap Fields { get; }

    /// <summary>Sort applied when a caller passes none (the primary key is always appended). Empty by default.</summary>
    protected virtual IReadOnlyList<SortField> DefaultOrderBy => [];

    /// <summary>Largest page size / limit accepted by the pagination methods.</summary>
    protected virtual int MaxPageSize => 100;

    protected virtual FilterExpressionBuilder<TEntity> FilterBuilder => _filterBuilder ??= new FilterExpressionBuilder<TEntity>(Fields);

    protected virtual SpecificationEvaluator Evaluator => SpecificationEvaluator.Default;

    // ── Extension points ───────────────────────────────────────────────

    /// <summary>Starting query for every read; override to add default scoping (soft delete, tenant) or includes.</summary>
    protected abstract IQueryable<TEntity> Query();

    protected abstract Task<List<TEntity>> ToListAsync(IQueryable<TEntity> query, CancellationToken cancellationToken);

    protected abstract Task<TEntity?> FirstOrDefaultAsync(IQueryable<TEntity> query, CancellationToken cancellationToken);

    protected abstract Task<int> CountAsync(IQueryable<TEntity> query, CancellationToken cancellationToken);

    protected abstract Task<bool> AnyAsync(IQueryable<TEntity> query, CancellationToken cancellationToken);

    /// <summary>Stages an insert.</summary>
    protected abstract Task AddCoreAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>Stages several inserts. Default: one <see cref="AddCoreAsync"/> per entity.</summary>
    protected virtual async Task AddRangeCoreAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken)
    {
        foreach (var entity in entities)
        {
            await AddCoreAsync(entity, cancellationToken);
        }
    }

    /// <summary>Stages a delete.</summary>
    protected abstract void RemoveCore(TEntity entity);

    /// <summary>Writes one field value. Default: the property setter, public or not.</summary>
    protected virtual void SetFieldValue(TEntity entity, EntityField field, object? value)
    {
        var property = typeof(TEntity).GetProperty(field.Name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        var setter = property?.GetSetMethod(nonPublic: true)
            ?? throw new InvalidFilterValueException($"Field '{field.Name}' of {Fields.EntityName} cannot be written.");
        setter.Invoke(entity, [value]);
    }

    /// <summary>Reads one field value. Default: the property getter.</summary>
    protected virtual object? GetFieldValue(TEntity entity, EntityField field) =>
        typeof(TEntity).GetProperty(field.Name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(entity);

    // ── Create ─────────────────────────────────────────────────────────

    public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await AddCoreAsync(entity, cancellationToken);
        return entity;
    }

    public virtual async Task<IReadOnlyList<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        var list = entities.ToList();
        if (list.Count > 0)
        {
            await AddRangeCoreAsync(list, cancellationToken);
        }

        return list;
    }

    // ── Read ───────────────────────────────────────────────────────────

    public virtual Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default) =>
        FirstOrDefaultAsync(Query().Where(KeyEquals(id)), cancellationToken);

    public async Task<TEntity> GetByIdOrThrowAsync(TId id, CancellationToken cancellationToken = default) =>
        await GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(Fields.EntityName, id);

    public Task<bool> ExistsAsync(IEnumerable<FilterCondition>? filters = null, CancellationToken cancellationToken = default) =>
        AnyAsync(ApplyFilters(Query(), filters), cancellationToken);

    public Task<int> CountAsync(IEnumerable<FilterCondition>? filters = null, CancellationToken cancellationToken = default) =>
        CountAsync(ApplyFilters(Query(), filters), cancellationToken);

    // ── Search ─────────────────────────────────────────────────────────

    public Task<IReadOnlyList<TEntity>> FindByAsync(
        string field, object? value, IEnumerable<SortField>? orderBy = null, CancellationToken cancellationToken = default) =>
        SearchAsync([Filter.Eq(field, value)], orderBy, cancellationToken: cancellationToken);

    public Task<TEntity?> FindOneByAsync(string field, object? value, CancellationToken cancellationToken = default) =>
        FindOneAsync([Filter.Eq(field, value)], cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<TEntity>> FindInAsync<TValue>(
        string field, IEnumerable<TValue> values, IEnumerable<SortField>? orderBy = null, CancellationToken cancellationToken = default)
    {
        var items = values.Cast<object?>().ToArray();
        if (items.Length == 0)
        {
            Fields.GetField(field); // still reject unknown fields
            return [];
        }

        return await SearchAsync([new FilterCondition(field, FilterOperator.In, items)], orderBy, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> SearchAsync(
        IEnumerable<FilterCondition>? filters = null,
        IEnumerable<SortField>? orderBy = null,
        int? limit = null,
        int? offset = null,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyOrder(ApplyFilters(Query(), filters), ResolveSort(orderBy), reverse: false);
        if (offset is { } skip)
        {
            query = query.Skip(skip);
        }

        if (limit is { } take)
        {
            query = query.Take(take);
        }

        return await ToListAsync(query, cancellationToken);
    }

    public Task<TEntity?> FindOneAsync(
        IEnumerable<FilterCondition>? filters = null, IEnumerable<SortField>? orderBy = null, CancellationToken cancellationToken = default) =>
        FirstOrDefaultAsync(ApplyOrder(ApplyFilters(Query(), filters), ResolveSort(orderBy), reverse: false).Take(1), cancellationToken);

    // ── Specification ──────────────────────────────────────────────────

    public async Task<IReadOnlyList<TEntity>> ListAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default) =>
        await ToListAsync(Evaluator.GetQuery(Query(), specification), cancellationToken);

    public Task<TEntity?> FirstOrDefaultAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default) =>
        FirstOrDefaultAsync(Evaluator.GetQuery(Query(), specification), cancellationToken);

    public Task<int> CountAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default) =>
        CountAsync(Evaluator.GetQuery(Query(), specification, forCount: true), cancellationToken);

    public Task<bool> AnyAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default) =>
        AnyAsync(Evaluator.GetQuery(Query(), specification, forCount: true), cancellationToken);

    // ── Update ─────────────────────────────────────────────────────────

    public virtual Task<TEntity> UpdateAsync(
        TEntity entity, IReadOnlyDictionary<string, object?> values, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Validate everything before writing anything, so a bad value leaves the entity unchanged.
        var resolved = values
            .Select(pair =>
            {
                var field = Fields.GetField(pair.Key);
                if (field.IsKey)
                {
                    throw new InvalidFilterValueException($"Primary key '{field.Name}' of {Fields.EntityName} cannot be updated.");
                }

                return (Field: field, Value: ValueConversion.Convert(pair.Value, field.ClrType, field.Name));
            })
            .ToList();

        foreach (var (field, value) in resolved)
        {
            SetFieldValue(entity, field, value);
        }

        return Task.FromResult(entity);
    }

    public async Task<TEntity> UpdateByIdAsync(TId id, IReadOnlyDictionary<string, object?> values, CancellationToken cancellationToken = default) =>
        await UpdateAsync(await GetByIdOrThrowAsync(id, cancellationToken), values, cancellationToken);

    // ── Delete ─────────────────────────────────────────────────────────

    public virtual Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        RemoveCore(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> DeleteByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        await DeleteAsync(entity, cancellationToken);
        return true;
    }

    // ── Pagination ─────────────────────────────────────────────────────

    public async Task<OffsetPage<TEntity>> PaginateOffsetAsync(
        OffsetPageRequest request, Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
    {
        if (request.Page < 1)
        {
            throw new InvalidPageRequestException("page must be >= 1");
        }

        CheckLimit(request.PageSize);

        var filtered = ApplyFilters(Query(), request.Filters, where);
        var items = await ToListAsync(
            ApplyOrder(filtered, ResolveSort(request.OrderBy), reverse: false)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize),
            cancellationToken);

        int? total = request.WithTotal ? await CountAsync(filtered, cancellationToken) : null;
        return new OffsetPage<TEntity>(items, request.Page, request.PageSize, total);
    }

    public async Task<KeysetPage<TEntity>> PaginateKeysetAsync(
        KeysetPageRequest request, Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
    {
        CheckLimit(request.Limit);
        var sort = ResolveKeysetSort(request.OrderBy);

        IReadOnlyDictionary<string, object?>? after = null;
        if (request.After is not null)
        {
            after = ConvertKeyValues(sort, request.After, message => new InvalidPageRequestException(message));
        }

        var (rows, hasMore) = await FetchKeysetAsync(sort, after, reverse: false, request.Limit, request.Filters, where, cancellationToken);
        var nextKey = hasMore ? KeyOf(rows[^1], sort) : null;
        return new KeysetPage<TEntity>(rows, request.Limit, hasMore, nextKey);
    }

    public async Task<CursorPage<TEntity>> PaginateCursorAsync(
        CursorPageRequest request, Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
    {
        CheckLimit(request.Limit);
        var sort = ResolveKeysetSort(request.OrderBy);
        var fingerprint = SortField.Fingerprint(sort.Select(s => new SortField(s.Field.Name, s.Descending)));

        Cursor? decoded = null;
        IReadOnlyDictionary<string, object?>? anchor = null;
        if (!string.IsNullOrEmpty(request.Cursor))
        {
            decoded = CursorCodec.Decode(request.Cursor);
            if (decoded.SortKey != fingerprint)
            {
                throw new InvalidCursorException("Cursor was issued for a different sort order");
            }

            anchor = ConvertKeyValues(
                sort,
                decoded.Values.ToDictionary(p => p.Key, p => (object?)p.Value),
                message => new InvalidCursorException(message));
        }

        var backward = decoded?.Direction == CursorDirection.Prev;
        var (rows, hasMore) = await FetchKeysetAsync(sort, anchor, backward, request.Limit, request.Filters, where, cancellationToken);
        if (backward)
        {
            rows.Reverse();
        }

        var (hasNext, hasPrevious) = (decoded, backward) switch
        {
            (null, _) => (hasMore, false),
            (_, true) => (true, hasMore),
            _ => (hasMore, true),
        };

        string Make(TEntity? anchorRow, CursorDirection direction)
        {
            // An empty page (rows removed since the cursor was issued) anchors on the incoming cursor
            // position so the client can turn back.
            var values = anchorRow is not null
                ? KeyOf(anchorRow, sort).ToDictionary(p => p.Key, p => ValueConversion.ToInvariantString(p.Value))
                : decoded!.Values.ToDictionary(p => p.Key, p => p.Value);
            return CursorCodec.Encode(new Cursor(values, direction, fingerprint));
        }

        var nextCursor = hasNext ? Make(rows.Count > 0 ? rows[^1] : null, CursorDirection.Next) : null;
        var prevCursor = hasPrevious ? Make(rows.Count > 0 ? rows[0] : null, CursorDirection.Prev) : null;
        return new CursorPage<TEntity>(rows, request.Limit, hasNext, hasPrevious, nextCursor, prevCursor);
    }

    // ── Internals ──────────────────────────────────────────────────────

    /// <summary>A resolved sort key: canonical field plus direction.</summary>
    protected sealed record ResolvedSort(EntityField Field, bool Descending);

    protected IQueryable<TEntity> ApplyFilters(
        IQueryable<TEntity> query, IEnumerable<FilterCondition>? filters, Expression<Func<TEntity, bool>>? where = null)
    {
        if (where is not null)
        {
            query = query.Where(where);
        }

        var list = filters?.ToList();
        return list is { Count: > 0 } ? query.Where(FilterBuilder.Build(list)) : query;
    }

    /// <summary>Requested (or default) sort, validated, with the primary key appended as tie-breaker.</summary>
    protected IReadOnlyList<ResolvedSort> ResolveSort(IEnumerable<SortField>? orderBy)
    {
        var requested = orderBy?.ToList();
        var sort = new List<ResolvedSort>();
        foreach (var item in requested is { Count: > 0 } ? requested : DefaultOrderBy)
        {
            var field = Fields.GetField(item.Field);
            if (sort.All(s => s.Field.Name != field.Name))
            {
                sort.Add(new ResolvedSort(field, item.Descending));
            }
        }

        foreach (var key in Fields.KeyFields)
        {
            if (sort.All(s => s.Field.Name != key.Name))
            {
                sort.Add(new ResolvedSort(key, Descending: false));
            }
        }

        return sort;
    }

    protected IReadOnlyList<ResolvedSort> ResolveKeysetSort(IEnumerable<SortField>? orderBy)
    {
        var sort = ResolveSort(orderBy);
        var nullable = sort.FirstOrDefault(s => s.Field.IsNullable);
        if (nullable is not null)
        {
            throw new InvalidPageRequestException(
                $"Field '{nullable.Field.Name}' is nullable and cannot be used for keyset/cursor pagination");
        }

        return sort;
    }

    protected static IQueryable<TEntity> ApplyOrder(IQueryable<TEntity> query, IReadOnlyList<ResolvedSort> sort, bool reverse)
    {
        for (var i = 0; i < sort.Count; i++)
        {
            var selector = QueryExpressions.PropertySelector(typeof(TEntity), sort[i].Field.Name);
            query = QueryableOrdering.Order(query, selector, sort[i].Descending != reverse, thenBy: i > 0);
        }

        return query;
    }

    /// <summary>
    /// Rows strictly after <paramref name="values"/> in <paramref name="sort"/> order (before, when <paramref name="reverse"/>).
    /// Expanded as <c>(a &gt; x) OR (a = x AND b &gt; y) OR ...</c> so each field may have its own direction.
    /// </summary>
    protected static Expression<Func<TEntity, bool>> SeekPredicate(
        IReadOnlyList<ResolvedSort> sort, IReadOnlyDictionary<string, object?> values, bool reverse)
    {
        var parameter = Expression.Parameter(typeof(TEntity), "x");
        Expression? body = null;

        for (var i = 0; i < sort.Count; i++)
        {
            Expression branch = Compare(sort[i], reverse ? (sort[i].Descending ? ExpressionType.GreaterThan : ExpressionType.LessThan)
                                                         : (sort[i].Descending ? ExpressionType.LessThan : ExpressionType.GreaterThan));
            for (var j = i - 1; j >= 0; j--)
            {
                branch = Expression.AndAlso(Compare(sort[j], ExpressionType.Equal), branch);
            }

            body = body is null ? branch : Expression.OrElse(body, branch);
        }

        return Expression.Lambda<Func<TEntity, bool>>(body ?? Expression.Constant(true), parameter);

        Expression Compare(ResolvedSort item, ExpressionType op)
        {
            var member = Expression.Property(parameter, item.Field.Name);
            var value = QueryExpressions.Value(values[item.Field.Name], member.Type);
            return QueryExpressions.Compare(op, member, value);
        }
    }

    private async Task<(List<TEntity> Rows, bool HasMore)> FetchKeysetAsync(
        IReadOnlyList<ResolvedSort> sort,
        IReadOnlyDictionary<string, object?>? after,
        bool reverse,
        int limit,
        IEnumerable<FilterCondition>? filters,
        Expression<Func<TEntity, bool>>? where,
        CancellationToken cancellationToken)
    {
        var query = ApplyFilters(Query(), filters, where);
        if (after is not null)
        {
            query = query.Where(SeekPredicate(sort, after, reverse));
        }

        var rows = await ToListAsync(ApplyOrder(query, sort, reverse).Take(limit + 1), cancellationToken);
        var hasMore = rows.Count > limit;
        if (hasMore)
        {
            rows.RemoveRange(limit, rows.Count - limit);
        }

        return (rows, hasMore);
    }

    private Dictionary<string, object?> KeyOf(TEntity entity, IReadOnlyList<ResolvedSort> sort) =>
        sort.ToDictionary(s => s.Field.Name, s => GetFieldValue(entity, s.Field));

    /// <summary>Checks the key set matches the sort exactly (case-insensitive names) and converts each value to its field type.</summary>
    private static Dictionary<string, object?> ConvertKeyValues(
        IReadOnlyList<ResolvedSort> sort, IReadOnlyDictionary<string, object?> values, Func<string, Exception> error)
    {
        var expected = sort.Select(s => s.Field.Name).ToList();
        var given = values.ToDictionary(p => p.Key, p => p.Value, StringComparer.OrdinalIgnoreCase);
        if (given.Count != values.Count || given.Count != expected.Count || expected.Any(name => !given.ContainsKey(name)))
        {
            throw error($"Key values must contain exactly: {string.Join(", ", expected)}");
        }

        var result = new Dictionary<string, object?>();
        foreach (var item in sort)
        {
            var raw = given[item.Field.Name];
            if (raw is null)
            {
                throw error("Key values cannot be null");
            }

            try
            {
                result[item.Field.Name] = ValueConversion.Convert(raw, item.Field.ClrType, item.Field.Name);
            }
            catch (InvalidFilterValueException ex)
            {
                throw error(ex.Message);
            }
        }

        return result;
    }

    private Expression<Func<TEntity, bool>> KeyEquals(TId id)
    {
        if (Fields.KeyFields.Count != 1)
        {
            throw new NotSupportedException($"{Fields.EntityName} has a composite key; override {nameof(GetByIdAsync)}.");
        }

        var key = Fields.KeyFields[0];
        var parameter = Expression.Parameter(typeof(TEntity), "x");
        var member = Expression.Property(parameter, key.Name);
        var value = QueryExpressions.Value(ValueConversion.Convert(id, member.Type, key.Name), member.Type);
        return Expression.Lambda<Func<TEntity, bool>>(Expression.Equal(member, value), parameter);
    }

    private void CheckLimit(int limit)
    {
        if (limit < 1 || limit > MaxPageSize)
        {
            throw new InvalidPageRequestException($"page size must be between 1 and {MaxPageSize}");
        }
    }
}
