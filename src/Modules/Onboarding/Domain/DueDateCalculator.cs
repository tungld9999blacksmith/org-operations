namespace HRM.Onboarding.Domain;

/// <summary>
/// Tính hạn (<c>due_at</c>, UTC) từ D0 và số ngày làm việc lệch so với D0 (BR-ONB-03, BR-ONB-20).
/// Chặng có giờ kết thúc dùng giờ đó; chặng chỉ có hạn (hoặc không có giờ) dùng <see cref="WorkSchedule.DefaultDeadline"/>.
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

    /// <summary>Cộng (hoặc trừ, nếu âm) số ngày làm việc thứ Hai–thứ Sáu. Ngày gốc không đổi nếu offset = 0.</summary>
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
