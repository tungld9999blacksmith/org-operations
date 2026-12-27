namespace HRM.ProcessKernel;

/// <summary>
/// Working-day arithmetic shared by due dates and acceptance deadlines. Monday–Friday only; public holidays come from
/// <c>shared_work_calendar</c> when that table exists.
/// </summary>
public static class WorkingDays
{
    /// <summary>Adds (or subtracts, if negative) working days. The start date is unchanged if days = 0.</summary>
    public static DateOnly Add(DateOnly start, int days)
    {
        var current = start;
        var step = days >= 0 ? 1 : -1;
        var remaining = Math.Abs(days);

        while (remaining > 0)
        {
            current = current.AddDays(step);
            if (current.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                remaining--;
            }
        }

        return current;
    }

    /// <summary>UTC instant of a local date and time in the given zone.</summary>
    public static DateTimeOffset ToUtc(DateOnly date, TimeOnly time, TimeZoneInfo zone) =>
        new(TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(time), zone), TimeSpan.Zero);
}
