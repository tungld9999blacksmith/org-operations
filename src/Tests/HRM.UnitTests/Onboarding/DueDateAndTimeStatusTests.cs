using HRM.Onboarding.Domain;
using HRM.Onboarding.Interfaces;
using HRM.ProcessKernel;

namespace HRM.UnitTests.Onboarding;

public class DueDateAndTimeStatusTests
{
    private static readonly WorkSchedule Schedule = WorkSchedule.From(new OnboardingOptions());

    [Fact]
    public void Due_date_without_time_uses_default_deadline_in_ho_chi_minh_time()
    {
        // Thứ Hai 2026-11-23, 17:30 giờ Việt Nam (UTC+7) = 10:30 UTC.
        var due = DueDateCalculator.For(new DateOnly(2026, 11, 23), 0, time: null, Schedule);

        Assert.Equal(new DateTimeOffset(2026, 11, 23, 10, 30, 0, TimeSpan.Zero), due);
    }

    [Fact]
    public void Positive_offset_skips_weekend()
    {
        // Thứ Sáu 2026-11-27 + 1 ngày làm việc = thứ Hai 2026-11-30.
        var date = DueDateCalculator.AddWorkingDays(new DateOnly(2026, 11, 27), 1);

        Assert.Equal(new DateOnly(2026, 11, 30), date);
    }

    [Fact]
    public void Negative_offset_skips_weekend()
    {
        // Thứ Hai 2026-11-30 - 1 ngày làm việc = thứ Sáu 2026-11-27.
        var date = DueDateCalculator.AddWorkingDays(new DateOnly(2026, 11, 30), -1);

        Assert.Equal(new DateOnly(2026, 11, 27), date);
    }

    [Fact]
    public void Step_end_time_overrides_default_deadline()
    {
        var due = DueDateCalculator.For(new DateOnly(2026, 11, 23), 0, new TimeOnly(11, 30), Schedule);

        // 11:30 giờ Việt Nam = 04:30 UTC.
        Assert.Equal(new DateTimeOffset(2026, 11, 23, 4, 30, 0, TimeSpan.Zero), due);
    }

    [Fact]
    public void Time_status_is_overdue_after_due_and_not_done()
    {
        var due = new DateTimeOffset(2026, 12, 1, 4, 30, 0, TimeSpan.Zero);

        var status = TimeStatusCalculator.Calculate(due, null, due.AddMinutes(1), TimeSpan.FromHours(2));

        Assert.Equal(TimeStatus.Overdue, status);
    }

    [Fact]
    public void Time_status_is_due_soon_inside_window()
    {
        var due = new DateTimeOffset(2026, 12, 1, 4, 30, 0, TimeSpan.Zero);

        var status = TimeStatusCalculator.Calculate(due, null, due.AddHours(-1), TimeSpan.FromHours(2));

        Assert.Equal(TimeStatus.DueSoon, status);
    }

    [Fact]
    public void Time_status_reports_done_on_time_or_late()
    {
        var due = new DateTimeOffset(2026, 12, 1, 4, 30, 0, TimeSpan.Zero);
        var window = TimeSpan.FromHours(2);

        Assert.Equal(TimeStatus.DoneOnTime, TimeStatusCalculator.Calculate(due, due.AddHours(-3), due.AddDays(1), window));
        Assert.Equal(TimeStatus.DoneLate, TimeStatusCalculator.Calculate(due, due.AddHours(1), due.AddDays(1), window));
    }
}
