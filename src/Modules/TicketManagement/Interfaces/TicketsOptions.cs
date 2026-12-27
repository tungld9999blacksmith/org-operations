using System.ComponentModel.DataAnnotations;

namespace HRM.TicketManagement.Interfaces;

/// <summary>Section <c>Tickets</c>. The defaults come from BR-ONB-17 and BR-ONB-20 (configurable).</summary>
public sealed class TicketsOptions
{
    public const string SectionName = "Tickets";

    [Required]
    public string TimeZoneId { get; set; } = "Asia/Ho_Chi_Minh";

    /// <summary>Acceptance deadline: this time on the next working day.</summary>
    [Required]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$")]
    public string AcceptCutoff { get; set; } = "17:00";

    public TimeSpan DueSoonWindow { get; set; } = TimeSpan.FromHours(2);
}
