using System.Globalization;
using HRM.Offboarding.Interfaces;

namespace HRM.Offboarding.Domain;

/// <summary>
/// Every deadline of a case, calculated from the last working day (BR-OFB-10, BR-OFB-17). Monday to Friday only; public holidays
/// follow when <c>shared_work_calendar</c> exists.
/// </summary>
internal sealed record OffboardingSchedule(
    TimeZoneInfo Zone, TimeOnly DefaultDeadline, TimeOnly LockTime, TimeSpan DueSoonWindow, int PaymentDueDays, int HandoverDueDays, int ClearanceDueDays)
{
    public static OffboardingSchedule From(OffboardingOptions options) => new(
        TimeZoneInfo.FindSystemTimeZoneById(options.TimeZoneId),
        TimeOnly.ParseExact(options.DefaultDeadline, "HH:mm", CultureInfo.InvariantCulture),
        TimeOnly.ParseExact(options.AccessLockTime, "HH:mm", CultureInfo.InvariantCulture),
        options.DueSoonWindow, options.PaymentDueWorkingDays, options.HandoverDueWorkingDays, options.ClearanceDueWorkingDays);

    public DateOnly LocalDate(DateTimeOffset instant) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Zone).DateTime);

    public DateTimeOffset At(DateOnly date, TimeOnly? time = null) => WorkingDays.ToUtc(date, time ?? DefaultDeadline, Zone);

    public DateTimeOffset Due(DateOnly lastWorkingDay, int offset, TimeOnly? time = null) => At(WorkingDays.Add(lastWorkingDay, offset), time);

    public DateTimeOffset LockAt(DateOnly lastWorkingDay) => At(lastWorkingDay, LockTime);

    public DateOnly PaymentDue(DateOnly lastWorkingDay) => WorkingDays.Add(lastWorkingDay, PaymentDueDays);

    public DateOnly HandoverDue(DateOnly lastWorkingDay) => WorkingDays.Add(lastWorkingDay, -HandoverDueDays);

    public DateTimeOffset ClearanceDue(DateOnly lastWorkingDay) => Due(lastWorkingDay, -ClearanceDueDays);

    public TimeStatus StatusOf(DateTimeOffset dueAt, DateTimeOffset? completedAt, DateTimeOffset now) =>
        TimeStatusCalculator.Calculate(dueAt, completedAt, now, DueSoonWindow);

    /// <summary>Working days from <paramref name="from"/> to <paramref name="to"/>; negative when the date has passed.</summary>
    public static int WorkingDaysBetween(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            return -WorkingDaysBetween(to, from);
        }

        var count = 0;
        for (var day = from.AddDays(1); day <= to; day = day.AddDays(1))
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                count++;
            }
        }

        return count;
    }
}
