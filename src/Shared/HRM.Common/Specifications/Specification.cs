using System.Linq.Expressions;
using HRM.Common.Expressions;
using HRM.Common.Sorting;

namespace HRM.Common.Specifications;

/// <summary>
/// Base class for specifications. Subclass and configure in the constructor:
/// <code>
/// internal sealed class ActiveProcessesSpec : Specification&lt;OnboardingProcess&gt;
/// {
///     public ActiveProcessesSpec(int page, int pageSize)
///     {
///         Where(p => p.Status == ProcessStatus.Published);
///         OrderByDescending(p => p.UpdatedAt);
///         ThenByDescending(p => p.Id);
///         ApplyPage(page, pageSize);
///         AsReadOnly();
///     }
/// }
/// </code>
/// Or build ad hoc: <c>Specification&lt;T&gt;.Create(x => x.Status == s)</c>. Combine with <c>&amp;</c>, <c>|</c>, <c>!</c>.
/// </summary>
public class Specification<T> : ISpecification<T>
{
    private readonly List<Expression<Func<T, object>>> _includes = [];
    private readonly List<string> _includeStrings = [];
    private readonly List<OrderClause> _orderBy = [];
    private Func<T, bool>? _compiled;

    public Expression<Func<T, bool>>? Criteria { get; private set; }

    public IReadOnlyList<Expression<Func<T, object>>> Includes => _includes;

    public IReadOnlyList<string> IncludeStrings => _includeStrings;

    public IReadOnlyList<OrderClause> OrderBy => _orderBy;

    public int? Skip { get; private set; }

    public int? Take { get; private set; }

    public bool IsPagingEnabled => Skip is not null || Take is not null;

    public bool IsReadOnly { get; private set; }

    /// <summary>A specification matching every row.</summary>
    public static Specification<T> All() => new();

    public static Specification<T> Create(Expression<Func<T, bool>> criteria)
    {
        var spec = new Specification<T>();
        spec.Where(criteria);
        return spec;
    }

    public bool IsSatisfiedBy(T entity) =>
        (_compiled ??= (Criteria ?? PredicateCombiner.True<T>()).Compile())(entity);

    /// <summary>Adds a filter; several calls are AND-ed.</summary>
    protected Specification<T> Where(Expression<Func<T, bool>> criteria)
    {
        Criteria = Criteria is null ? criteria : Criteria.And(criteria);
        _compiled = null;
        return this;
    }

    protected Specification<T> Include(Expression<Func<T, object>> navigation)
    {
        _includes.Add(navigation);
        return this;
    }

    protected Specification<T> Include(string navigationPath)
    {
        _includeStrings.Add(navigationPath);
        return this;
    }

    /// <summary>Replaces the ordering with this key, ascending.</summary>
    protected Specification<T> OrderByAsc<TKey>(Expression<Func<T, TKey>> key) => SetOrder(key, descending: false);

    /// <summary>Replaces the ordering with this key, descending.</summary>
    protected Specification<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> key) => SetOrder(key, descending: true);

    protected Specification<T> ThenBy<TKey>(Expression<Func<T, TKey>> key) => AddOrder(key, descending: false);

    protected Specification<T> ThenByDescending<TKey>(Expression<Func<T, TKey>> key) => AddOrder(key, descending: true);

    /// <summary>
    /// Replaces the ordering from sort specs such as <c>"-createdAt,name"</c>. Property names are matched
    /// case-insensitively on public properties of <typeparamref name="T"/>; an unknown name throws
    /// <see cref="Errors.UnknownFieldException"/>.
    /// </summary>
    protected Specification<T> OrderByFields(IEnumerable<SortField> sort)
    {
        _orderBy.Clear();
        foreach (var field in sort)
        {
            var property = typeof(T).GetProperties()
                .FirstOrDefault(p => string.Equals(p.Name, field.Field, StringComparison.OrdinalIgnoreCase))
                ?? throw new Errors.UnknownFieldException(typeof(T).Name, field.Field);
            _orderBy.Add(new OrderClause(QueryExpressions.PropertySelector(typeof(T), property.Name), field.Descending));
        }

        return this;
    }

    protected Specification<T> OrderByFields(string? sort) => OrderByFields(SortField.ParseList(sort));

    protected Specification<T> ApplyPaging(int skip, int take)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(skip);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);
        Skip = skip;
        Take = take;
        return this;
    }

    /// <summary>Page-number paging; <paramref name="page"/> starts at 1.</summary>
    protected Specification<T> ApplyPage(int page, int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        return ApplyPaging((page - 1) * pageSize, pageSize);
    }

    protected Specification<T> AsReadOnly()
    {
        IsReadOnly = true;
        return this;
    }

    /// <summary>Copies includes, ordering, paging and read-only flag from <paramref name="source"/> (criteria not copied).</summary>
    protected void CopyShapeFrom(ISpecification<T> source)
    {
        _includes.AddRange(source.Includes);
        _includeStrings.AddRange(source.IncludeStrings);
        _orderBy.AddRange(source.OrderBy);
        Skip = source.Skip;
        Take = source.Take;
        IsReadOnly = source.IsReadOnly;
    }

    public static Specification<T> operator &(Specification<T> left, ISpecification<T> right) => new AndSpecification<T>(left, right);

    public static Specification<T> operator |(Specification<T> left, ISpecification<T> right) => new OrSpecification<T>(left, right);

    public static Specification<T> operator !(Specification<T> spec) => new NotSpecification<T>(spec);

    private Specification<T> SetOrder<TKey>(Expression<Func<T, TKey>> key, bool descending)
    {
        _orderBy.Clear();
        return AddOrder(key, descending);
    }

    private Specification<T> AddOrder<TKey>(Expression<Func<T, TKey>> key, bool descending)
    {
        _orderBy.Add(new OrderClause(key, descending));
        return this;
    }
}
