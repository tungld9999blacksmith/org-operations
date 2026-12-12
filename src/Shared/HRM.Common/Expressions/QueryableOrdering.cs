using System.Linq.Expressions;
using System.Reflection;

namespace HRM.Common.Expressions;

/// <summary>Applies an untyped key selector (<see cref="LambdaExpression"/>) with OrderBy / ThenBy, keeping the key's own type.</summary>
public static class QueryableOrdering
{
    private static readonly MethodInfo OrderByMethod = GetQueryableMethod(nameof(Queryable.OrderBy));
    private static readonly MethodInfo OrderByDescendingMethod = GetQueryableMethod(nameof(Queryable.OrderByDescending));
    private static readonly MethodInfo ThenByMethod = GetQueryableMethod(nameof(Queryable.ThenBy));
    private static readonly MethodInfo ThenByDescendingMethod = GetQueryableMethod(nameof(Queryable.ThenByDescending));

    /// <summary>Orders by <paramref name="keySelector"/>; <paramref name="thenBy"/> appends to an existing order.</summary>
    public static IQueryable<T> Order<T>(IQueryable<T> source, LambdaExpression keySelector, bool descending, bool thenBy)
    {
        var method = (thenBy, descending) switch
        {
            (false, false) => OrderByMethod,
            (false, true) => OrderByDescendingMethod,
            (true, false) => ThenByMethod,
            (true, true) => ThenByDescendingMethod,
        };

        var call = Expression.Call(
            method.MakeGenericMethod(typeof(T), keySelector.ReturnType),
            source.Expression,
            Expression.Quote(keySelector));

        return source.Provider.CreateQuery<T>(call);
    }

    private static MethodInfo GetQueryableMethod(string name) =>
        typeof(Queryable).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m => m.Name == name && m.GetParameters().Length == 2);
}
