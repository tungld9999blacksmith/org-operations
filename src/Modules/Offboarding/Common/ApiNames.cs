using System.Text.Json;

namespace HRM.Offboarding.Common;

/// <summary>API names (SNAKE_UPPER) of enums used in query strings and text fields. The JSON body is handled by the host converter.</summary>
internal static class ApiNames
{
    public static bool TryParse<T>(string? apiName, out T value) where T : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<T>())
        {
            if (Of(candidate) == apiName)
            {
                value = candidate;
                return true;
            }
        }

        value = default;
        return false;
    }

    public static string Of<T>(T value) where T : struct, Enum => JsonNamingPolicy.SnakeCaseUpper.ConvertName(value.ToString());
}
