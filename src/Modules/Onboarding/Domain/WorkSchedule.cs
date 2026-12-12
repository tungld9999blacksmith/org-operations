using System.Globalization;
using HRM.Onboarding.Interfaces;

namespace HRM.Onboarding.Domain;

/// <summary>
/// Work schedule and time thresholds (ADR-006, BR-ONB-03, BR-ONB-20). Built from <see cref="OnboardingOptions"/>;
/// Domain does not read configuration directly. Currently counts Monday–Friday only; public holidays come from
/// <c>shared_work_calendar</c> when that table exists.
/// </summary>
internal sealed record WorkSchedule(TimeZoneInfo Zone, TimeOnly DefaultDeadline, TimeSpan DueSoonWindow)
{
    public static WorkSchedule From(OnboardingOptions options) =>
        new(
            TimeZoneInfo.FindSystemTimeZoneById(options.TimeZoneId),
            TimeOnly.ParseExact(options.DefaultDeadline, "HH:mm", CultureInfo.InvariantCulture),
            options.DueSoonWindow);

    /// <summary>Date in the local time of the deadline time zone.</summary>
    public DateOnly LocalDate(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Zone).DateTime);
}
