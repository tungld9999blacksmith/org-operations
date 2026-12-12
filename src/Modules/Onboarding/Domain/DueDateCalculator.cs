namespace HRM.Onboarding.Domain;

/// <summary>
/// Calculates the deadline (<c>due_at</c>, UTC) from D0 and the working-day offset from D0 (BR-ONB-03, BR-ONB-20).
/// A step with an end time uses that time; a step with only a date (or no time) uses <see cref="WorkSchedule.DefaultDeadline"/>.
/// </summary>
internal static class DueDateCalculator
{
    public static DateTimeOffset For(DateOnly startDate, int workingDayOffset, TimeOnly? time, WorkSchedule schedule)
    {
        var date = AddWorkingDays(startDate, workingDayOffset);
        var local = date.ToDateTime(time ?? schedule.DefaultDeadline);
        var utc = TimeZoneInfo.ConvertTimeToUtc(local, schedule.Zone);
        return new DateTimeOffset(utc, TimeSpan.Zero);
    }

    /// <summary>Adds (or subtracts, if negative) Monday–Friday working days. The start date is unchanged if offset = 0.</summary>
    public static DateOnly AddWorkingDays(DateOnly start, int days)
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
}
