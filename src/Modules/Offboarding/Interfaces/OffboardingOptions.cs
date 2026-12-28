using System.ComponentModel.DataAnnotations;

namespace HRM.Offboarding.Interfaces;

/// <summary>
/// Business parameters that can change, read from the <c>Offboarding</c> section in appsettings.
/// Values marked "proposed" are not confirmed by HR yet.
/// </summary>
public sealed class OffboardingOptions
{
    public const string SectionName = "Offboarding";

    /// <summary>Time zone for display and deadline calculation.</summary>
    [Required]
    public string TimeZoneId { get; set; } = "Asia/Ho_Chi_Minh";

    /// <summary>Deadline time of work without an end time.</summary>
    [Required]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$")]
    public string DefaultDeadline { get; set; } = "17:30";

    /// <summary>Accounts are locked at this time on the last working day (BR-OFB-06: end of the day).</summary>
    [Required]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$")]
    public string AccessLockTime { get; set; } = "23:59";

    /// <summary>The "due soon" window (BR-OFB-17). Proposed.</summary>
    public TimeSpan DueSoonWindow { get; set; } = TimeSpan.FromHours(2);

    /// <summary>Working days after the last working day in which the final payment is due (BR-OFB-10).</summary>
    [Range(1, 60)]
    public int PaymentDueWorkingDays { get; set; } = 14;

    /// <summary>HR is warned when this many working days or fewer are left and the settlement was not sent (AC-UC-OFB-14).</summary>
    [Range(0, 30)]
    public int PaymentWarningWorkingDays { get; set; } = 3;

    /// <summary>Longest mail forwarding after the last working day (AC-UC-OFB-05).</summary>
    [Range(1, 365)]
    public int ForwardingMaxDays { get; set; } = 30;

    /// <summary>Handover items are due this many working days before the last working day.</summary>
    [Range(0, 30)]
    public int HandoverDueWorkingDays { get; set; } = 2;

    /// <summary>Clearances are due this many working days before the last working day.</summary>
    [Range(0, 30)]
    public int ClearanceDueWorkingDays { get; set; } = 3;

    /// <summary>False when D-OFB-04 decides that handover details and links must not be stored.</summary>
    public bool AllowHandoverDetails { get; set; } = true;

    /// <summary>Codes of the departments that answer the clearance (AC-UC-OFB-06). Empty: the default list.</summary>
    public List<string> ClearanceDepartments { get; set; } = [];

    /// <summary>Department code that takes back each asset kind. A kind that is not listed goes to Administration.</summary>
    public Dictionary<string, string> ReturnDepartments { get; set; } = [];

    /// <summary>Exit-interview groups smaller than this are merged (BR-OFB-16). The contract does not allow less than 5.</summary>
    [Range(5, 100)]
    public int ExitReportMinimumGroup { get; set; } = 5;

    /// <summary>Base64 key of 32 bytes that encrypts exit-interview answers. A secret: set it in the environment, never in a file in Git.</summary>
    public string ExitInterviewKey { get; set; } = string.Empty;

    [Required]
    public OffboardingReminderOptions Reminder { get; set; } = new();
}

/// <summary>Background job (AC-UC-OFB-05, AC-UC-OFB-14, BR-OFB-20).</summary>
public sealed class OffboardingReminderOptions
{
    public bool Enabled { get; set; } = true;

    /// <summary>At most 5: an account that is still open must be reported within 5 minutes (AC-UC-OFB-05).</summary>
    [Range(1, 5)]
    public int IntervalMinutes { get; set; } = 5;

    [Range(1, 720)]
    public int RemindAfterHours { get; set; } = 24;

    [Range(1, 720)]
    public int EscalateAfterHours { get; set; } = 48;

    /// <summary>Proposed.</summary>
    [Range(1, 720)]
    public int AcceptEscalateAfterHours { get; set; } = 24;
}
