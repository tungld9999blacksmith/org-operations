using System.Globalization;

namespace HRM.Onboarding.Domain.Mail;

/// <summary>Built-in mail texts. The data comes from the process, never from AI (BR-ONB-10).</summary>
internal static class MailTemplates
{
    public const long Welcome = 1;
    public const long DayOneReminder = 2;
    public const long Supplement = 3;

    public static bool Exists(long templateId) => templateId is Welcome or DayOneReminder or Supplement;

    /// <summary>Templates that tell the new hire where to come: they need the location and the host of day 1.</summary>
    public static bool NeedsFirstDayInfo(long templateId) => templateId is Welcome or DayOneReminder;

    public static (string Subject, string Body) Render(long templateId, MailFacts facts)
    {
        var date = facts.StartDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var time = facts.StartTime?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? "the start of the working day";
        var portal = string.IsNullOrWhiteSpace(facts.PortalUrl) ? "the onboarding portal" : facts.PortalUrl;
        var firstDay = $"Date: {date}\nTime: {time}\nPlace: {facts.Location ?? "to be confirmed"}\nYour contact: {facts.Host ?? "to be confirmed"}";
        var documents = string.Join("\n", facts.MissingDocuments.Select(d => $"- {d}"));

        return templateId switch
        {
            Welcome => ($"Welcome to the company, {facts.Name}",
                $"Dear {facts.Name},\n\nWelcome. We look forward to your first day as {facts.JobTitle ?? "our new colleague"}.\n\n{firstDay}\n\n"
                + $"Before that day, please submit these documents on {portal}:\n{documents}\n\nHuman Resources"),
            DayOneReminder => ($"Your first day on {date}",
                $"Dear {facts.Name},\n\nThis is a reminder of your first day.\n\n{firstDay}\n\nPlease bring the originals of your documents.\n\nHuman Resources"),
            _ => ("Documents to complete",
                $"Dear {facts.Name},\n\nYour file still needs these documents:\n{documents}\n\nPlease submit them on {portal}.\n\nHuman Resources"),
        };
    }
}

internal sealed record MailFacts(
    string Name, string? JobTitle, DateOnly StartDate, TimeOnly? StartTime, string? Location, string? Host, string? PortalUrl,
    IReadOnlyList<string> MissingDocuments);
