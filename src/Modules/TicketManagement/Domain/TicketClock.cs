using System.Globalization;

namespace HRM.TicketManagement.Domain;

/// <summary>Validated time settings of tickets.</summary>
internal sealed record TicketClock(TimeZoneInfo Zone, TimeOnly AcceptCutoff, TimeSpan DueSoonWindow)
{
    public static TicketClock From(TicketsOptions options) => new(
        TimeZoneInfo.FindSystemTimeZoneById(options.TimeZoneId),
        TimeOnly.ParseExact(options.AcceptCutoff, "HH:mm", CultureInfo.InvariantCulture),
        options.DueSoonWindow);

    public DateOnly LocalDate(DateTimeOffset instant) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Zone).DateTime);

    /// <summary>BR-ONB-17: the cutoff time on the next working day.</summary>
    public DateTimeOffset DefaultAcceptDue(DateTimeOffset now) =>
        WorkingDays.ToUtc(WorkingDays.Add(LocalDate(now), 1), AcceptCutoff, Zone);
}
