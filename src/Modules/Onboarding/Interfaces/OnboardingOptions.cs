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

    /// <summary>OCR values below this confidence are not filled in (BR-DOC-02). Proposed; Q-06 is open.</summary>
    [Range(0, 1)]
    public decimal OcrThreshold { get; set; } = 0.85m;

    /// <summary>After this time the upload answers with ocrPending = true and OCR continues in the background.</summary>
    public TimeSpan OcrInlineTimeout { get; set; } = TimeSpan.FromSeconds(15);

    /// <summary>Longest time a document may be supplied later (BR-DOC-07: proposed 30 days).</summary>
    [Range(1, 365)]
    public int DeferMaxDays { get; set; } = 30;

    /// <summary>
    /// Probation length used for the review reminder and the plan. Proposed: BR-ONB-09 sets a maximum for each kind of position,
    /// but the process does not store the kind yet.
    /// </summary>
    [Range(1, 180)]
    public int ProbationDays { get; set; } = 60;

    /// <summary>Proposed.</summary>
    [Range(0, 60)]
    public int ProbationReviewDaysBefore { get; set; } = 10;

    /// <summary>Pass mark out of 100 (US-ONB-14 uses 80% as its example; BR-ONB-13 leaves it configurable).</summary>
    [Range(0, 100)]
    public decimal PassScore { get; set; } = 80;

    /// <summary>Tests a new hire may take before HR and the manager are told (BR-ONB-13). Proposed.</summary>
    [Range(1, 10)]
    public int MaxTestAttempts { get; set; } = 2;

    /// <summary>Version of the data-processing notice the new hire agrees to (BR-DOC-01). A new version asks for consent again.</summary>
    [Required]
    public string ConsentPolicyVersion { get; set; } = "2026-01";

    /// <summary>Address of the portal in mails. Empty: the mail says "the onboarding portal".</summary>
    public string PortalUrl { get; set; } = string.Empty;

    /// <summary>Policies every new hire confirms (NV-06). Empty: the item is not on the checklist.</summary>
    public List<PolicyOptions> Policies { get; set; } = [];

    [Required]
    public ReminderOptions Reminder { get; set; } = new();
}

public sealed class PolicyOptions
{
    public long Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
}

/// <summary>Reminder job (BR-ONB-07, BR-ONB-17).</summary>
public sealed class ReminderOptions
{
    public bool Enabled { get; set; } = true;

    /// <summary>Proposed.</summary>
    [Range(1, 1440)]
    public int IntervalMinutes { get; set; } = 15;

    [Range(1, 720)]
    public int RemindAfterHours { get; set; } = 24;

    [Range(1, 720)]
    public int EscalateAfterHours { get; set; } = 48;

    /// <summary>HR is told about overdue work at once when fewer working days than this are left before D0.</summary>
    [Range(0, 30)]
    public int D1WorkingDays { get; set; } = 2;

    /// <summary>HR is told when a ticket is still not accepted this long after its acceptance deadline. Proposed.</summary>
    [Range(1, 720)]
    public int AcceptEscalateAfterHours { get; set; } = 24;
}
