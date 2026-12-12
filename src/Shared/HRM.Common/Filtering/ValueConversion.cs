using System.Collections;
using System.Globalization;
using HRM.Common.Errors;

namespace HRM.Common.Filtering;

/// <summary>Converts loosely typed values (request strings, numbers, cursor text) to a field's CLR type, and back.</summary>
public static class ValueConversion
{
    /// <summary>True for types that map to one column: numbers, text, bool, enums, Guid, dates and times (and nullable forms).</summary>
    public static bool IsScalar(Type type)
    {
        var t = Nullable.GetUnderlyingType(type) ?? type;
        return t.IsPrimitive
            || t.IsEnum
            || t == typeof(string)
            || t == typeof(decimal)
            || t == typeof(Guid)
            || t == typeof(DateTime)
            || t == typeof(DateTimeOffset)
            || t == typeof(DateOnly)
            || t == typeof(TimeOnly)
            || t == typeof(TimeSpan);
    }

    /// <summary>
    /// Converts <paramref name="value"/> to <paramref name="targetType"/> using the invariant culture.
    /// Throws <see cref="InvalidFilterValueException"/> when it cannot.
    /// </summary>
    public static object? Convert(object? value, Type targetType, string fieldName)
    {
        var underlying = Nullable.GetUnderlyingType(targetType);
        var canBeNull = !targetType.IsValueType || underlying is not null;
        var type = underlying ?? targetType;

        if (value is null)
        {
            return canBeNull
                ? null
                : throw new InvalidFilterValueException($"Field '{fieldName}' cannot be null.");
        }

        if (type.IsInstanceOfType(value))
        {
            return value;
        }

        try
        {
            return value switch
            {
                string s => FromString(s, type),
                _ when type.IsEnum => Enum.ToObject(type, value),
                DateTime dt when type == typeof(DateTimeOffset) => new DateTimeOffset(dt),
                DateTime dt when type == typeof(DateOnly) => DateOnly.FromDateTime(dt),
                IConvertible => System.Convert.ChangeType(value, type, CultureInfo.InvariantCulture),
                _ => throw new InvalidCastException(),
            };
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            throw new InvalidFilterValueException(
                $"Value '{value}' is not a valid {type.Name} for field '{fieldName}'.", ex);
        }
    }

    /// <summary>Converts every item of a sequence (for <c>In</c> / <c>NotIn</c>). A single string or scalar becomes a one-item list.</summary>
    public static IReadOnlyList<object?> ConvertMany(object? values, Type targetType, string fieldName)
    {
        IEnumerable items = values switch
        {
            null => Array.Empty<object?>(),
            string s => new[] { s },
            IEnumerable e => e,
            _ => new[] { values },
        };

        var result = new List<object?>();
        foreach (var item in items)
        {
            result.Add(Convert(item, targetType, fieldName));
        }

        return result;
    }

    /// <summary>Invariant, round-trippable text for a scalar value (used by cursors).</summary>
    public static string? ToInvariantString(object? value) => value switch
    {
        null => null,
        string s => s,
        DateTimeOffset dto => dto.ToString("O", CultureInfo.InvariantCulture),
        DateTime dt => dt.ToString("O", CultureInfo.InvariantCulture),
        DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        TimeOnly t => t.ToString("HH:mm:ss.fffffff", CultureInfo.InvariantCulture),
        TimeSpan ts => ts.ToString("c", CultureInfo.InvariantCulture),
        Enum e => e.ToString(),
        bool b => b ? "true" : "false",
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString(),
    };

    private static object FromString(string s, Type type)
    {
        if (type == typeof(string))
        {
            return s;
        }

        if (type.IsEnum)
        {
            return Enum.Parse(type, s, ignoreCase: true);
        }

        var inv = CultureInfo.InvariantCulture;
        return type switch
        {
            _ when type == typeof(Guid) => Guid.Parse(s),
            _ when type == typeof(DateTimeOffset) => DateTimeOffset.Parse(s, inv, DateTimeStyles.RoundtripKind),
            _ when type == typeof(DateTime) => DateTime.Parse(s, inv, DateTimeStyles.RoundtripKind),
            _ when type == typeof(DateOnly) => DateOnly.Parse(s, inv),
            _ when type == typeof(TimeOnly) => TimeOnly.Parse(s, inv),
            _ when type == typeof(TimeSpan) => TimeSpan.Parse(s, inv),
            _ when type == typeof(bool) => bool.Parse(s),
            _ => System.Convert.ChangeType(s, type, inv),
        };
    }
}
