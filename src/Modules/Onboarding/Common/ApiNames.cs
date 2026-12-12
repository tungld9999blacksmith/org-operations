using System.Text;

namespace HRM.Onboarding.Common;

/// <summary>
/// Converts between C# enum names (PascalCase) and API names (SNAKE_UPPER, for example <c>NewHire</c> ↔ <c>NEW_HIRE</c>).
/// Used for string query parameters; the JSON body is handled by <c>JsonStringEnumConverter</c>.
/// </summary>
internal static class ApiNames
{
    public static bool TryParse<T>(string? apiName, out T value) where T : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<T>())
        {
            if (string.Equals(ToApiName(candidate), apiName, StringComparison.OrdinalIgnoreCase))
            {
                value = candidate;
                return true;
            }
        }

        value = default;
        return false;
    }

    public static string ToApiName<T>(T value) where T : Enum
    {
        var name = value.ToString();
        var builder = new StringBuilder(name.Length + 4);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (i > 0 && char.IsUpper(c))
            {
                builder.Append('_');
            }

            builder.Append(char.ToUpperInvariant(c));
        }

        return builder.ToString();
    }
}
