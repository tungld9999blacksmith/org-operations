using System.Globalization;
using System.Text.RegularExpressions;

namespace HRM.Offboarding.Common;

/// <summary>A report period: <c>2026</c>, <c>2026-Q4</c> or <c>2026-12</c>.</summary>
/// <param name="End">First day after the period.</param>
internal sealed partial record ReportPeriod(string Text, DateOnly Start, DateOnly End)
{
    public static ReportPeriod? Parse(string? text, DateOnly today)
    {
        text = string.IsNullOrWhiteSpace(text) ? today.Year.ToString(CultureInfo.InvariantCulture) : text;
        var match = Format().Match(text);
        if (!match.Success)
        {
            return null;
        }

        var year = int.Parse(match.Groups["year"].ValueSpan, CultureInfo.InvariantCulture);
        if (match.Groups["quarter"] is { Success: true } quarter)
        {
            var start = new DateOnly(year, (3 * (quarter.ValueSpan[0] - '1')) + 1, 1);
            return new ReportPeriod(text, start, start.AddMonths(3));
        }

        if (match.Groups["month"] is { Success: true } month)
        {
            var start = new DateOnly(year, int.Parse(month.ValueSpan, CultureInfo.InvariantCulture), 1);
            return new ReportPeriod(text, start, start.AddMonths(1));
        }

        return new ReportPeriod(text, new DateOnly(year, 1, 1), new DateOnly(year + 1, 1, 1));
    }

    [GeneratedRegex(@"\A(?<year>20[0-9]{2})(-(Q(?<quarter>[1-4])|(?<month>0[1-9]|1[0-2])))?\z")]
    private static partial Regex Format();
}
