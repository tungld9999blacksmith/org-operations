using System.Globalization;
using HRM.Onboarding.Interfaces;

namespace HRM.Onboarding.Domain;

/// <summary>
/// Lịch làm việc và ngưỡng thời gian (ADR-006, BR-ONB-03, BR-ONB-20). Dựng từ <see cref="OnboardingOptions"/>;
/// Domain không đọc cấu hình trực tiếp. Hiện chỉ tính theo thứ Hai–thứ Sáu; ngày nghỉ lễ lấy từ
/// <c>shared_work_calendar</c> khi bảng đó có.
/// </summary>
internal sealed record WorkSchedule(TimeZoneInfo Zone, TimeOnly DefaultDeadline, TimeSpan DueSoonWindow)
{
    public static WorkSchedule From(OnboardingOptions options) =>
        new(
            TimeZoneInfo.FindSystemTimeZoneById(options.TimeZoneId),
            TimeOnly.ParseExact(options.DefaultDeadline, "HH:mm", CultureInfo.InvariantCulture),
            options.DueSoonWindow);

    /// <summary>Ngày theo giờ địa phương của múi giờ tính hạn.</summary>
    public DateOnly LocalDate(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Zone).DateTime);
}
