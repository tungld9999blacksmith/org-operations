using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HRM.Common.Errors;
using HRM.Common.Expressions;

namespace HRM.Common.Filtering;

/// <summary>
/// Turns <see cref="FilterCondition"/> values into a LINQ predicate, after checking each field against an
/// <see cref="IEntityFieldMap"/> and converting each value to the field's type. Conditions are AND-ed.
/// </summary>
/// <remarks>
/// <see cref="FilterOperator.Like"/> / <see cref="FilterOperator.ILike"/> default to
/// <c>Contains / StartsWith / EndsWith / ==</c> (with <c>ToLower()</c> for ILike) for the simple patterns
/// <c>%x%</c>, <c>x%</c>, <c>%x</c>, <c>x</c>, which every LINQ provider translates. Other patterns fall back to a
/// regular expression that only works in memory. Database adapters override <see cref="BuildLike"/> to use the
/// provider's native <c>LIKE</c>.
/// </remarks>
public class FilterExpressionBuilder<TEntity>(IEntityFieldMap fields)
{
    private static readonly MethodInfo StringContains = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
    private static readonly MethodInfo StringStartsWith = typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;
    private static readonly MethodInfo StringEndsWith = typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;
    private static readonly MethodInfo StringToLower = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
    private static readonly MethodInfo RegexIsMatch =
        typeof(Regex).GetMethod(nameof(Regex.IsMatch), [typeof(string), typeof(string), typeof(RegexOptions)])!;

    protected IEntityFieldMap Fields { get; } = fields;

    /// <summary>AND of every condition; <c>x => true</c> when there are none.</summary>
    public Expression<Func<TEntity, bool>> Build(IEnumerable<FilterCondition>? conditions)
    {
        var parameter = Expression.Parameter(typeof(TEntity), "x");
        Expression? body = null;

        foreach (var condition in conditions ?? [])
        {
            var clause = BuildCondition(parameter, condition);
            body = body is null ? clause : Expression.AndAlso(body, clause);
        }

        return Expression.Lambda<Func<TEntity, bool>>(body ?? Expression.Constant(true), parameter);
    }

    /// <summary>The expression for one condition. Override to add operators.</summary>
    protected virtual Expression BuildCondition(ParameterExpression parameter, FilterCondition condition)
    {
        var field = Fields.GetField(condition.Field);
        var member = Expression.Property(parameter, field.Name);
        var memberCanBeNull = !member.Type.IsValueType || Nullable.GetUnderlyingType(member.Type) is not null;

        switch (condition.Operator)
        {
            case FilterOperator.IsNull:
                return memberCanBeNull ? Expression.Equal(member, Expression.Constant(null, member.Type)) : Expression.Constant(false);

            case FilterOperator.IsNotNull:
                return memberCanBeNull ? Expression.NotEqual(member, Expression.Constant(null, member.Type)) : Expression.Constant(true);

            case FilterOperator.Eq or FilterOperator.Ne when condition.Value is null:
                return condition.Operator == FilterOperator.Eq
                    ? BuildCondition(parameter, condition with { Operator = FilterOperator.IsNull })
                    : BuildCondition(parameter, condition with { Operator = FilterOperator.IsNotNull });

            case FilterOperator.In or FilterOperator.NotIn:
            {
                var values = ValueConversion.ConvertMany(condition.Value, member.Type, field.Name);
                if (values.Count == 0)
                {
                    return Expression.Constant(condition.Operator == FilterOperator.NotIn);
                }

                var contains = QueryExpressions.Contains(QueryExpressions.ListValue(values, member.Type), member);
                return condition.Operator == FilterOperator.In ? contains : Expression.Not(contains);
            }

            case FilterOperator.Like or FilterOperator.ILike:
            {
                if (member.Type != typeof(string))
                {
                    throw new InvalidFilterValueException($"'{condition.Operator}' needs a text field; '{field.Name}' is {member.Type.Name}.");
                }

                if (condition.Value is not string pattern)
                {
                    throw new InvalidFilterValueException($"'{condition.Operator}' on '{field.Name}' needs a text pattern.");
                }

                return BuildLike(member, pattern, ignoreCase: condition.Operator == FilterOperator.ILike);
            }
        }

        var value = QueryExpressions.Value(ValueConversion.Convert(condition.Value, member.Type, field.Name), member.Type);
        var op = condition.Operator switch
        {
            FilterOperator.Eq => ExpressionType.Equal,
            FilterOperator.Ne => ExpressionType.NotEqual,
            FilterOperator.Lt => ExpressionType.LessThan,
            FilterOperator.Le => ExpressionType.LessThanOrEqual,
            FilterOperator.Gt => ExpressionType.GreaterThan,
            FilterOperator.Ge => ExpressionType.GreaterThanOrEqual,
            _ => throw new NotSupportedException($"Unsupported filter operator '{condition.Operator}'."),
        };
        return QueryExpressions.Compare(op, member, value);
    }

    /// <summary>SQL <c>LIKE</c> semantics on a text member. See the class remarks for the default behaviour.</summary>
    protected virtual Expression BuildLike(MemberExpression member, string pattern, bool ignoreCase)
    {
        Expression target = member;
        if (ignoreCase)
        {
            target = Expression.Call(member, StringToLower);
            pattern = pattern.ToLowerInvariant();
        }

        // member != null && <match>, so rows with a null value do not match (as in SQL).
        Expression Guard(Expression match) =>
            Expression.AndAlso(Expression.NotEqual(member, Expression.Constant(null, typeof(string))), match);

        var core = pattern.Trim('%');
        var isSimple = !core.Contains('%') && !core.Contains('_') && !core.Contains('\\');
        if (isSimple)
        {
            var starts = pattern.StartsWith('%');
            var ends = pattern.EndsWith('%') && pattern.Length > 1;
            var literal = QueryExpressions.Value(core, typeof(string));
            return Guard((starts, ends) switch
            {
                (true, true) => Expression.Call(target, StringContains, literal),
                (false, true) => Expression.Call(target, StringStartsWith, literal),
                (true, false) => Expression.Call(target, StringEndsWith, literal),
                _ => Expression.Equal(target, literal),
            });
        }

        // In-memory fallback; not translatable by database providers.
        return Guard(Expression.Call(
            RegexIsMatch,
            target,
            Expression.Constant(LikeToRegex(pattern)),
            Expression.Constant(RegexOptions.Singleline | RegexOptions.CultureInvariant)));
    }

    /// <summary>Converts a SQL <c>LIKE</c> pattern (<c>%</c>, <c>_</c>, <c>\</c> escape) to an anchored regular expression.</summary>
    public static string LikeToRegex(string pattern)
    {
        var sb = new StringBuilder("^");
        for (var i = 0; i < pattern.Length; i++)
        {
            var c = pattern[i];
            switch (c)
            {
                case '\\' when i + 1 < pattern.Length:
                    sb.Append(Regex.Escape(pattern[++i].ToString()));
                    break;
                case '%':
                    sb.Append(".*");
                    break;
                case '_':
                    sb.Append('.');
                    break;
                default:
                    sb.Append(Regex.Escape(c.ToString()));
                    break;
            }
        }

        return sb.Append('$').ToString();
    }
}
