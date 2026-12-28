using System.Globalization;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common;

/// <summary>Creates the ticket of a step (FEAT-ONB-002).</summary>
internal sealed class StepTickets(IExecutionTickets tickets, ICurrentUser user, IClock clock, WorkSchedule schedule)
{
    public const string StepModule = "ONBOARDING";

    /// <summary>Recovery tickets refer to the case, not to a step (BR-ONB-12).</summary>
    public const string RecoveryModule = "ONB_RECOVERY";

    public static readonly string[] Modules = [StepModule, RecoveryModule];

    /// <summary>The ticket the system writes from the step when HR does not write one.</summary>
    public async Task SendDefaultAsync(OnboardingProcess process, ProcessStep step, CancellationToken cancellationToken)
    {
        var outcomes = step.Outcomes.OrderBy(o => o.SortOrder).Select(o => $"- {o.Text}").ToList();
        var description = outcomes.Count == 0 ? step.Title : $"{step.Title}\n\nExpected outcomes:\n{string.Join('\n', outcomes)}";
        await SendAsync(process, step, step.Title, description, DescriptionSource.Template, null, null, cancellationToken);
    }

    public async Task<TicketRef> SendAsync(
        OnboardingProcess process, ProcessStep step, string title, string description, DescriptionSource source, long? suggestionId,
        DateTimeOffset? acceptDueAt, CancellationToken cancellationToken)
    {
        var provisions = step.Variants.Any(v => v.Kind == VariantKind.Device);
        var people = process.ActivePeople.Select(p => new TicketPersonRequest(p.Id, p.FullName, p.JobTitle, ValueOf(step, p.Id))).ToList();
        var ticket = await tickets.CreateAsync(new TicketRequest(
            StepModule, step.Id, process.Id, process.Name, provisions ? TicketKind.Provision : TicketKind.Task, title, description, source,
            suggestionId, step.OwnerUserId, step.OwnerDepartmentId, step.DueAt, acceptDueAt, When(process, step), step.Location, people), cancellationToken);
        process.MarkTicketSent(step, user.UserId, clock.UtcNow);
        return ticket;
    }

    /// <summary>Schedule shown on the ticket, for example <c>01/12/2026 11:00–11:30</c>.</summary>
    public string When(OnboardingProcess process, ProcessStep step)
    {
        var date = DueDateCalculator.AddWorkingDays(process.StartDate, step.DayOffset).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        return step.IsDeadlineOnly || step.StartTime is null
            ? $"Before {schedule.DefaultDeadline:HH\\:mm} {date}"
            : step.EndTime is { } end ? $"{date} {step.StartTime:HH\\:mm}–{end:HH\\:mm}" : $"{date} {step.StartTime:HH\\:mm}";
    }

    /// <summary>The time slot of the step, or null when it only has a deadline.</summary>
    public (DateTimeOffset From, DateTimeOffset To)? Slot(OnboardingProcess process, ProcessStep step)
    {
        if (step.IsDeadlineOnly || step.StartTime is not { } start)
        {
            return null;
        }

        var date = DueDateCalculator.AddWorkingDays(process.StartDate, step.DayOffset);
        return (WorkingDays.ToUtc(date, start, schedule.Zone), WorkingDays.ToUtc(date, step.EndTime ?? schedule.DefaultDeadline, schedule.Zone));
    }

    /// <summary>BR-ONB-18: the values HR entered for this person, always sent with the ticket.</summary>
    private static string? ValueOf(ProcessStep step, long personId)
    {
        var values = step.Variants.Where(v => v.ProcessPersonId == personId).OrderBy(v => v.Kind).Select(v => v.Value).ToList();
        return values.Count == 0 ? null : string.Join("; ", values);
    }
}
