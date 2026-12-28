using System.Globalization;

namespace HRM.Offboarding.Common;

/// <summary>Creates the ticket of a step (FEAT-OFB-001, AC-UC-OFB-11).</summary>
internal sealed class StepTickets(IExecutionTickets tickets, IRecordRepository records, IOrganizationDirectory directory, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
{
    public const string StepModule = "OFFBOARDING";

    /// <summary>Asks Accounting to decide about a damaged or missing asset. Refers to a return item, not to a step (BR-OFB-14).</summary>
    public const string CompensationModule = "OFB_COMPENSATION";

    public static readonly string[] Modules = [StepModule, CompensationModule];

    /// <summary>The ticket the system writes from the step when HR does not write one.</summary>
    public Task<TicketRef> SendDefaultAsync(OffboardingProcess process, OffboardingStep step, CancellationToken cancellationToken)
    {
        var outcomes = step.Outcomes.OrderBy(o => o.SortOrder).Select(o => $"- {o.Text}").ToList();
        var intro = step.Purpose switch
        {
            StepPurpose.Recovery => "Take back every asset on the list and record its condition.",
            StepPurpose.AccountLock => "Lock every account on the list at the end of the last working day.",
            StepPurpose.Clearance => "Confirm that nothing is outstanding, or record the amount with its basis.",
            _ => step.Title,
        };
        var description = outcomes.Count == 0 ? intro : $"{intro}\n\nExpected outcomes:\n{string.Join('\n', outcomes)}";
        return SendAsync(process, step, step.Title, description, DescriptionSource.Template, null, cancellationToken);
    }

    public async Task<TicketRef> SendAsync(
        OffboardingProcess process, OffboardingStep step, string title, string description, DescriptionSource source, DateTimeOffset? acceptDueAt,
        CancellationToken cancellationToken)
    {
        var leavers = process.CurrentLeavers.ToList();
        var values = await ValuesAsync(step, leavers, cancellationToken);
        var ticket = await tickets.CreateAsync(new TicketRequest(
            StepModule, step.Id, process.Id, process.Name, TicketKind.Task, title, description, source, null, step.OwnerUserId, step.OwnerDepartmentId,
            step.DueAt, acceptDueAt, When(process, step), step.Location,
            leavers.Select(l => new TicketPersonRequest(l.Id, l.FullName, l.JobTitle, values.GetValueOrDefault(l.Id))).ToList()), cancellationToken);
        process.MarkTicketSent(step, user.UserId, clock.UtcNow);
        return ticket;
    }

    /// <summary>Schedule shown on the ticket, for example <c>01/12/2026 11:00–11:30</c>.</summary>
    public string When(OffboardingProcess process, OffboardingStep step)
    {
        var date = TimeParser.Format(WorkingDays.Add(process.LastWorkingDay, step.LwdOffset));
        return step.IsDeadlineOnly || step.StartTime is null
            ? $"Before {step.EndTime ?? schedule.DefaultDeadline:HH\\:mm} {date}"
            : step.EndTime is { } end ? $"{date} {step.StartTime:HH\\:mm}–{end:HH\\:mm}" : $"{date} {step.StartTime:HH\\:mm}";
    }

    /// <returns>True when the person has something else in the time slot of the step. A step with only a deadline has no slot.</returns>
    public async Task<bool> IsBusyAsync(OffboardingProcess process, OffboardingStep step, long userId, CancellationToken cancellationToken)
    {
        if (step.IsDeadlineOnly || step.StartTime is not { } start)
        {
            return false;
        }

        var date = WorkingDays.Add(process.LastWorkingDay, step.LwdOffset);
        return await IsBusyAsync(userId, schedule.At(date, start), schedule.At(date, step.EndTime), cancellationToken);
    }

    public async Task<bool> IsBusyAsync(long userId, DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken) =>
        to > from && (await directory.GetAvailabilityAsync(from, to, null, cancellationToken)).Any(a => a.Employee.UserId == userId && a.IsBusy);

    /// <summary>What the receiving side has to handle for each leaver: asset codes or accounts.</summary>
    private async Task<IReadOnlyDictionary<long, string>> ValuesAsync(
        OffboardingStep step, IReadOnlyList<Leaver> leavers, CancellationToken cancellationToken)
    {
        var ids = leavers.Select(l => l.Id).ToList();
        IEnumerable<(long LeaverId, string Text)> values = [];
        if (step.Purpose == StepPurpose.Recovery)
        {
            var departmentId = step.OwnerDepartmentId
                               ?? (step.OwnerUserId is { } ownerId ? (await directory.FindEmployeeAsync(ownerId, cancellationToken))?.DepartmentId : null);
            values = (await records.ListAsync<ReturnItem>(ids, cancellationToken))
                .Where(i => i.IsPending && i.DepartmentId == departmentId)
                .Select(i => (i.LeaverId, string.Create(CultureInfo.InvariantCulture, $"{i.AssetKind} {i.AssetCode}")));
        }
        else if (step.Purpose == StepPurpose.AccountLock)
        {
            values = (await records.ListAsync<AccessRevocation>(ids, cancellationToken))
                .Where(a => a.DoneAt is null)
                .Select(a => (a.LeaverId, a.System));
        }

        return values.GroupBy(v => v.LeaverId).ToDictionary(g => g.Key, g => Limit(string.Join("; ", g.Select(v => v.Text))));
    }

    private static string Limit(string text) => text.Length > 2000 ? text[..2000] : text;
}
