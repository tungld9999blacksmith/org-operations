using System.Linq.Expressions;

namespace HRM.Common.Expressions;

/// <summary>
/// Combines predicates by rebinding parameters, not with <see cref="Expression.Invoke(Expression, Expression[])"/>,
/// so the result stays translatable by LINQ providers (EF Core cannot translate <c>Invoke</c>).
/// </summary>
public static class PredicateCombiner
{
    public static Expression<Func<T, bool>> True<T>() => _ => true;

    public static Expression<Func<T, bool>> False<T>() => _ => false;

    public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
        Combine(left, right, Expression.AndAlso);

    public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
        Combine(left, right, Expression.OrElse);

    public static Expression<Func<T, bool>> Not<T>(this Expression<Func<T, bool>> predicate) =>
        Expression.Lambda<Func<T, bool>>(Expression.Not(predicate.Body), predicate.Parameters);

    /// <summary>AND of every predicate; <c>x => true</c> when there are none.</summary>
    public static Expression<Func<T, bool>> AndAll<T>(IEnumerable<Expression<Func<T, bool>>> predicates) =>
        predicates.Aggregate(True<T>(), (acc, next) => IsConstantTrue(acc) ? next : acc.And(next));

    private static Expression<Func<T, bool>> Combine<T>(
        Expression<Func<T, bool>> left,
        Expression<Func<T, bool>> right,
        Func<Expression, Expression, BinaryExpression> merge)
    {
        var parameter = left.Parameters[0];
        var rightBody = new ParameterReplacer(right.Parameters[0], parameter).Visit(right.Body);
        return Expression.Lambda<Func<T, bool>>(merge(left.Body, rightBody), parameter);
    }

    private static bool IsConstantTrue<T>(Expression<Func<T, bool>> e) =>
        e.Body is ConstantExpression { Value: true };

    private sealed class ParameterReplacer(ParameterExpression from, Expression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
    }
}
