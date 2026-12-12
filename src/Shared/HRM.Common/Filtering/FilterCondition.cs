namespace HRM.Common.Filtering;

/// <summary>Comparison operators a <see cref="FilterCondition"/> can use.</summary>
public enum FilterOperator
{
    Eq,
    Ne,
    Lt,
    Le,
    Gt,
    Ge,
    In,
    NotIn,

    /// <summary>SQL <c>LIKE</c> pattern (<c>%</c> any run, <c>_</c> one character), case-sensitive.</summary>
    Like,

    /// <summary>Like <see cref="Like"/>, case-insensitive.</summary>
    ILike,
    IsNull,
    IsNotNull,
}

/// <summary>
/// One field filter, as plain data. The repository checks <see cref="Field"/> against the entity's
/// queryable fields before turning it into an expression, so filters can be built from request parameters.
/// Field names are matched case-insensitively (<c>createdAt</c> and <c>CreatedAt</c> are the same field).
/// </summary>
/// <param name="Value">
/// The value to compare with. It may already have the field's type, or be a string / number that converts to it.
/// For <see cref="FilterOperator.In"/> and <see cref="FilterOperator.NotIn"/> it is a sequence.
/// </param>
public sealed record FilterCondition(string Field, FilterOperator Operator = FilterOperator.Eq, object? Value = null);

/// <summary>Short factory methods: <c>Filter.Eq("status", "Active")</c>, <c>Filter.In("region", ["HN", "HCM"])</c>.</summary>
public static class Filter
{
    public static FilterCondition Eq(string field, object? value) => new(field, FilterOperator.Eq, value);
    public static FilterCondition Ne(string field, object? value) => new(field, FilterOperator.Ne, value);
    public static FilterCondition Lt(string field, object value) => new(field, FilterOperator.Lt, value);
    public static FilterCondition Le(string field, object value) => new(field, FilterOperator.Le, value);
    public static FilterCondition Gt(string field, object value) => new(field, FilterOperator.Gt, value);
    public static FilterCondition Ge(string field, object value) => new(field, FilterOperator.Ge, value);

    public static FilterCondition In<TValue>(string field, IEnumerable<TValue> values) =>
        new(field, FilterOperator.In, values.Cast<object?>().ToArray());

    public static FilterCondition NotIn<TValue>(string field, IEnumerable<TValue> values) =>
        new(field, FilterOperator.NotIn, values.Cast<object?>().ToArray());

    public static FilterCondition Like(string field, string pattern) => new(field, FilterOperator.Like, pattern);
    public static FilterCondition ILike(string field, string pattern) => new(field, FilterOperator.ILike, pattern);
    public static FilterCondition IsNull(string field) => new(field, FilterOperator.IsNull);
    public static FilterCondition IsNotNull(string field) => new(field, FilterOperator.IsNotNull);

    /// <summary><c>{ "status": "Active" }</c> shorthand: one <see cref="FilterOperator.Eq"/> per entry.</summary>
    public static IReadOnlyList<FilterCondition> FromDictionary(IReadOnlyDictionary<string, object?> values) =>
        values.Select(pair => Eq(pair.Key, pair.Value)).ToList();

    /// <summary>
    /// Parses a request-style operator: <c>eq ne lt le gt ge in not_in like ilike is_null is_not_null</c>
    /// and the symbols <c>== != &lt; &lt;= &gt; &gt;=</c>. Case-insensitive.
    /// </summary>
    public static FilterOperator ParseOperator(string op) => op.Trim().ToLowerInvariant() switch
    {
        "eq" or "==" or "=" => FilterOperator.Eq,
        "ne" or "!=" or "<>" => FilterOperator.Ne,
        "lt" or "<" => FilterOperator.Lt,
        "le" or "<=" => FilterOperator.Le,
        "gt" or ">" => FilterOperator.Gt,
        "ge" or ">=" => FilterOperator.Ge,
        "in" => FilterOperator.In,
        "not_in" or "notin" => FilterOperator.NotIn,
        "like" => FilterOperator.Like,
        "ilike" => FilterOperator.ILike,
        "is_null" or "isnull" => FilterOperator.IsNull,
        "is_not_null" or "isnotnull" => FilterOperator.IsNotNull,
        _ => throw new NotSupportedException($"Unknown filter operator '{op}'."),
    };
}
