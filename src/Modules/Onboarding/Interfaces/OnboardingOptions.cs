using System.ComponentModel.DataAnnotations;

namespace HRM.Onboarding.Interfaces;

/// <summary>
/// Business parameters that can change, read from the <c>Onboarding</c> section in appsettings (no secrets).
/// Default values are proposals not yet confirmed by HR (see BR-ONB-03, BR-ONB-20).
/// </summary>
public sealed class OnboardingOptions
{
    public const string SectionName = "Onboarding";

    /// <summary>Time zone for display and deadline calculation (HH:mm in local time).</summary>
    [Required]
    public string TimeZoneId { get; set; } = "Asia/Ho_Chi_Minh";

    /// <summary>Default deadline time when a step has no end time (BR-ONB-20: 17:30).</summary>
    [Required]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$")]
    public string DefaultDeadline { get; set; } = "17:30";

    /// <summary>
    /// The "due soon" window (BR-ONB-20 still open; proposed 2 hours for tasks with a specific time).
    /// </summary>
    public TimeSpan DueSoonWindow { get; set; } = TimeSpan.FromHours(2);
}
