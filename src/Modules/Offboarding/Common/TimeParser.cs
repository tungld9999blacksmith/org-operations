using System.Globalization;

namespace HRM.Offboarding.Common;

internal static class TimeParser
{
    /// <summary>Reads "HH:mm", or returns null when there is no value. A wrong format answers 400.</summary>
    public static TimeOnly? Parse(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
            ? time
            : throw new BadHttpRequestException($"{field} must use the HH:mm format, for example 11:30.");
    }

    public static string? Format(TimeOnly? time) => time?.ToString("HH:mm", CultureInfo.InvariantCulture);

    public static string Format(DateOnly date) => date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
