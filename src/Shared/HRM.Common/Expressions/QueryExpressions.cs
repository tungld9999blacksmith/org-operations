using System.Linq.Expressions;
using System.Reflection;

namespace HRM.Common.Expressions;

/// <summary>Low-level expression helpers shared by filters, specifications and keyset pagination.</summary>
public static class QueryExpressions
{
    private static readonly MethodInfo StringCompare =
        typeof(string).GetMethod(nameof(string.Compare), [typeof(string), typeof(string)])!;

    private static readonly MethodInfo EnumerableContains =
        typeof(Enumerable).GetMethods()
            .Single(m => m.Name == nameof(Enumerable.Contains) && m.GetParameters().Length == 2);

    /// <summary>
    /// A typed value that LINQ providers send as a query parameter instead of inlining it as a literal
    /// (keeps the provider's query-plan cache small and avoids literal injection).
    /// </summary>
    public static Expression Value(object? value, Type type)
    {
        var holderType = typeof(ValueHolder<>).MakeGenericType(type);
        var holder = Activator.CreateInstance(holderType, value)!;
        return Expression.Property(Expression.Constant(holder), nameof(ValueHolder<object>.Value));
    }

    /// <summary>A typed <c>List&lt;T&gt;</c> parameter, for <c>list.Contains(member)</c>.</summary>
    public static Expression ListValue(IReadOnlyList<object?> values, Type itemType)
    {
        var listType = typeof(List<>).MakeGenericType(itemType);
        var list = (System.Collections.IList)Activator.CreateInstance(listType)!;
        foreach (var v in values)
        {
            list.Add(v);
        }

        return Value(list, listType);
    }

    /// <summary><c>list.Contains(member)</c> through <see cref="Enumerable.Contains{TSource}(IEnumerable{TSource}, TSource)"/>.</summary>
    public static Expression Contains(Expression list, Expression member) =>
        Expression.Call(EnumerableContains.MakeGenericMethod(member.Type), list, member);

    /// <summary>
    /// <c>left (op) right</c> for any orderable type. Uses the type's operator when it has one, the underlying
    /// number for enums, <c>string.Compare(a, b) (op) 0</c> for text and <c>a.CompareTo(b) (op) 0</c> otherwise
    /// (for example <see cref="Guid"/>). EF Core translates all of these to plain SQL comparisons.
    /// </summary>
    public static Expression Compare(ExpressionType op, Expression left, Expression right)
    {
        if (op is ExpressionType.Equal or ExpressionType.NotEqual)
        {
            return Expression.MakeBinary(op, left, right);
        }

        var type = Nullable.GetUnderlyingType(left.Type) ?? left.Type;

        if (type.IsEnum)
        {
            var target = Nullable.GetUnderlyingType(left.Type) is null
                ? Enum.GetUnderlyingType(type)
                : typeof(Nullable<>).MakeGenericType(Enum.GetUnderlyingType(type));
            return Expression.MakeBinary(op, Expression.Convert(left, target), Expression.Convert(right, target));
        }

        if (type == typeof(string))
        {
            return Expression.MakeBinary(op, Expression.Call(StringCompare, left, right), Expression.Constant(0));
        }

        if (type.IsPrimitive || HasOperator(type, op))
        {
            return Expression.MakeBinary(op, left, right);
        }

        var compareTo = type.GetMethod(nameof(IComparable.CompareTo), [type])
            ?? throw new NotSupportedException($"Type {type.Name} cannot be compared with '{op}'.");
        var l = left.Type == type ? left : Expression.Convert(left, type);
        var r = right.Type == type ? right : Expression.Convert(right, type);
        return Expression.MakeBinary(op, Expression.Call(l, compareTo, r), Expression.Constant(0));
    }

    /// <summary><c>x => x.Field</c> with the field's own type (not boxed), for ordering.</summary>
    public static LambdaExpression PropertySelector(Type entityType, string propertyName)
    {
        var parameter = Expression.Parameter(entityType, "x");
        return Expression.Lambda(Expression.Property(parameter, propertyName), parameter);
    }

    private static bool HasOperator(Type type, ExpressionType op)
    {
        var name = op switch
        {
            ExpressionType.GreaterThan => "op_GreaterThan",
            ExpressionType.GreaterThanOrEqual => "op_GreaterThanOrEqual",
            ExpressionType.LessThan => "op_LessThan",
            ExpressionType.LessThanOrEqual => "op_LessThanOrEqual",
            _ => null,
        };
        return name is not null && type.GetMethod(name, BindingFlags.Public | BindingFlags.Static, [type, type]) is not null;
    }

    private sealed class ValueHolder<T>(T value)
    {
        public T Value { get; } = value;
    }
}
