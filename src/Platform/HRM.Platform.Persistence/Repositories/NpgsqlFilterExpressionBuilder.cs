using System.Linq.Expressions;
using System.Reflection;
using HRM.Common.Expressions;
using HRM.Common.Filtering;
using Microsoft.EntityFrameworkCore;

namespace HRM.Platform.Persistence.Repositories;

/// <summary>
/// Filter builder for PostgreSQL: <see cref="FilterOperator.Like"/> uses SQL <c>LIKE</c> and
/// <see cref="FilterOperator.ILike"/> uses PostgreSQL <c>ILIKE</c>, for any pattern (<c>%</c>, <c>_</c>, <c>\</c> escape).
/// </summary>
public sealed class NpgsqlFilterExpressionBuilder<TEntity>(IEntityFieldMap fields) : FilterExpressionBuilder<TEntity>(fields)
{
    // Overloads with an explicit escape character: without it EF Core emits ESCAPE '' and '\' stops escaping.
    private static readonly MethodInfo LikeMethod = typeof(DbFunctionsExtensions)
        .GetMethod(nameof(DbFunctionsExtensions.Like), [typeof(DbFunctions), typeof(string), typeof(string), typeof(string)])!;

    private static readonly MethodInfo ILikeMethod = typeof(NpgsqlDbFunctionsExtensions)
        .GetMethod(nameof(NpgsqlDbFunctionsExtensions.ILike), [typeof(DbFunctions), typeof(string), typeof(string), typeof(string)])!;

    protected override Expression BuildLike(MemberExpression member, string pattern, bool ignoreCase) =>
        Expression.Call(
            ignoreCase ? ILikeMethod : LikeMethod,
            Expression.Constant(EF.Functions),
            member,
            QueryExpressions.Value(pattern, typeof(string)),
            Expression.Constant(@"\"));
}
