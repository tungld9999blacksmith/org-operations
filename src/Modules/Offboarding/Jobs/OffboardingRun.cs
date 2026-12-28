using HRM.Notifications.Interfaces;
using HRM.Offboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Offboarding.Jobs;

/// <summary>
/// One pass of the background job over one case (AC-UC-OFB-05, 06, 14, BR-OFB-08, 10, 20). Reminders are in-app only. Each one is
/// recorded with the deadline, so a new deadline starts new reminders and a restart does not repeat old ones.
/// </summary>
internal sealed class OffboardingRun(
    IOffboardingRepository processes, IRecordRepository records, TrackerBuilder tracker, IExecutionTickets tickets, IOrganizationDirectory directory,
    INotifier notifier, CaseNotices notices, IOptions<OffboardingOptions> options, IUnitOfWork unitOfWork, IClock clock, OffboardingSchedule schedule)
{
    /// <summary>Changes made by the job, not by a person.</summary>
    private const long SystemActor = 0;

    private readonly OffboardingReminderOptions _reminder = options.Value.Reminder;
    private int _created;

    public Task<IReadOnlyList<long>> WorkIdsAsync(CancellationToken cancellationToken) =>
        processes.ListWorkIdsAsync(schedule.LocalDate(clock.UtcNow), cancellationToken);

    /// <returns>Number of reminders.</returns>
    public async Task<int> ProcessAsync(long processId, CancellationToken cancellationToken)
    {
        if (await processes.FindAsync(processId, cancellationToken) is not { IsPublished: true } process)
        {
            return 0;
        }

        var now = clock.UtcNow;
        var today = schedule.LocalDate(now);
        if (process.AwaitSettlement(today, SystemActor, now))
        {
            notifier.ToRole(OffboardingRoles.CbStaff, "SETTLEMENT_NEEDED",
                $"{process.Name}: send the settlement input before {TimeParser.Format(process.PaymentDueDate)}", Links.Case(process.Id));
        }

        await CheckAccessAsync(process, today, now, cancellationToken);
        if (process.IsOpen)
        {
            await CheckClearancesAsync(process, now, cancellationToken);
            await WarnAboutPaymentAsync(process, today, cancellationToken);
            await RemindAboutTasksAsync(process, now, cancellationToken);
            await RemindAboutTicketsAsync(process, now, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return _created;
    }

    private async Task CheckAccessAsync(OffboardingProcess process, DateOnly today, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var link = Links.Case(process.Id);
        foreach (var leaver in process.CurrentLeavers)
        {
            foreach (var access in await records.ListAsync<AccessRevocation>([leaver.Id], cancellationToken))
            {
                if (access.DoneAt is null && access.ScheduledAt < now)
                {
                    await OnceAsync("ACCESS", access.Id, access.ScheduledAt, "STILL_OPEN", async () =>
                    {
                        var title = $"Still open after the last working day: {access.System} of {leaver.FullName}";
                        notices.ToHr("ACCESS_STILL_OPEN", title, link);
                        await notices.ToDepartmentAsync(DepartmentCodes.InformationTechnology, "ACCESS_STILL_OPEN", title, link, cancellationToken);
                    }, cancellationToken);
                }

                if (access.ForwardingUntil is { } until && until < today)
                {
                    await OnceAsync("ACCESS", access.Id, schedule.At(until), "FORWARDING_END", async () =>
                    {
                        var title = $"Stop forwarding the mailbox of {leaver.FullName}";
                        if (!await notices.ToDepartmentAsync(DepartmentCodes.InformationTechnology, "FORWARDING_END", title, link, cancellationToken))
                        {
                            notices.ToHr("FORWARDING_END", title, link);
                        }
                    }, cancellationToken);
                }
            }
        }
    }

    /// <summary>BR-OFB-08: no answer stays "no response"; it never becomes "none outstanding".</summary>
    private async Task CheckClearancesAsync(OffboardingProcess process, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var names = process.CurrentLeavers.ToDictionary(l => l.Id, l => l.FullName);
        foreach (var clearance in await records.ListAsync<Clearance>(names.Keys.ToList(), cancellationToken))
        {
            clearance.MarkNoResponse(now);
            if (clearance.Status == ClearanceStatus.NoResponse)
            {
                await OnceAsync("CLEARANCE", clearance.Id, clearance.DueAt, "NO_RESPONSE", async () =>
                {
                    var title = $"No answer to the clearance of {names[clearance.LeaverId]}";
                    notices.ToHr("CLEARANCE_NO_RESPONSE", title, Links.Case(process.Id));
                    await notices.ToDepartmentAsync(clearance.DepartmentId, "ESCALATION", title, Links.Case(process.Id), cancellationToken);
                }, cancellationToken);
            }
        }
    }

    private async Task WarnAboutPaymentAsync(OffboardingProcess process, DateOnly today, CancellationToken cancellationToken)
    {
        if (today <= process.LastWorkingDay
            || OffboardingSchedule.WorkingDaysBetween(today, process.PaymentDueDate) > options.Value.PaymentWarningWorkingDays)
        {
            return;
        }

        var sent = (await records.ListAsync<SettlementInput>(process.CurrentLeavers.Select(l => l.Id).ToList(), cancellationToken))
            .Select(s => s.LeaverId).ToHashSet();
        foreach (var leaver in process.CurrentLeavers.Where(l => !sent.Contains(l.Id)))
        {
            await OnceAsync("PAYMENT", leaver.Id, schedule.At(process.PaymentDueDate), "WARNING", () =>
            {
                var title = $"The final payment of {leaver.FullName} is due on {TimeParser.Format(process.PaymentDueDate)} and nothing was sent to Payroll";
                notices.ToHr("PAYMENT_AT_RISK", title, Links.Case(process.Id));
                notifier.ToRole(OffboardingRoles.CbStaff, "PAYMENT_AT_RISK", title, Links.Case(process.Id));
                return Task.CompletedTask;
            }, cancellationToken);
        }
    }

    /// <summary>BR-OFB-20: the holder after 24 hours, the head of the department after 48 hours.</summary>
    private async Task RemindAboutTasksAsync(OffboardingProcess process, DateTimeOffset now, CancellationToken cancellationToken)
    {
        // Accounts, clearances and the settlement have their own warnings; closing the case is not a reminder.
        var late = (await tracker.BuildAsync(process, cancellationToken)).Where(i =>
            i.Kind is not (TrackerKind.Access or TrackerKind.Clearance or TrackerKind.Settlement or TrackerKind.Close)
            && i.CompletedAt is null && i.Status is not (TrackerStatus.Done or TrackerStatus.Na)
            && now - i.DueAt >= TimeSpan.FromHours(_reminder.RemindAfterHours));
        foreach (var item in late)
        {
            var (type, id) = KeyOf(item);
            await OnceAsync(type, id, item.DueAt, "REMIND", () => RemindAsync(process, item, cancellationToken), cancellationToken);
            if (now - item.DueAt >= TimeSpan.FromHours(_reminder.EscalateAfterHours))
            {
                await OnceAsync(type, id, item.DueAt, "ESCALATE", () => EscalateAsync(process, item, cancellationToken), cancellationToken);
            }
        }
    }

    private async Task RemindAboutTicketsAsync(OffboardingProcess process, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var waiting = (await tickets.ListByProcessAsync(StepTickets.Modules, process.Id, cancellationToken))
            .Where(t => t.Status is TicketStatus.Pending or TicketStatus.Sent && t.AcceptDueAt < now);
        foreach (var ticket in waiting)
        {
            var due = ticket.AcceptDueAt!.Value;
            await OnceAsync("TICKET_ACCEPT", ticket.Id, due, "REMIND", async () =>
            {
                var title = $"{ticket.Code} waits for your answer";
                if (ticket.AssigneeId is { } assigneeId)
                {
                    notifier.ToUser(assigneeId, "REMINDER", title, "/tickets");
                }
                else if (ticket.DepartmentId is { } departmentId)
                {
                    await notices.ToDepartmentAsync(departmentId, "REMINDER", title, "/tickets", cancellationToken);
                }
            }, cancellationToken);
            if (now - due >= TimeSpan.FromHours(_reminder.AcceptEscalateAfterHours))
            {
                await OnceAsync("TICKET_ACCEPT", ticket.Id, due, "HR", () =>
                {
                    notices.ToHr("TICKET_NOT_ACCEPTED", $"{ticket.Code} has not been accepted", Links.Case(process.Id));
                    return Task.CompletedTask;
                }, cancellationToken);
            }
        }
    }

    private async Task RemindAsync(OffboardingProcess process, TrackerItem item, CancellationToken cancellationToken)
    {
        var link = Links.Case(process.Id);
        var title = $"Overdue: {item.Title}";
        if (item.OwnerUserId is { } userId)
        {
            var isLeaver = process.CurrentLeavers.Any(l => l.EmployeeId == userId);
            notifier.ToUser(userId, "REMINDER", title, isLeaver ? Links.LeaverHome : item.Kind == TrackerKind.Handover ? Links.HandoverInbox : link);
        }
        else if (item.OwnerDepartmentId is { } departmentId)
        {
            if (!await notices.ToDepartmentAsync(departmentId, "REMINDER", title, link, cancellationToken))
            {
                notices.ToHr("REMINDER", title, link);
            }
        }
        else if (item.OwnerRole == OffboardingRoles.Leaver)
        {
            notices.ToLeavers(process, "REMINDER", title);
        }
        else if (item.OwnerRole == OffboardingRoles.LineManager && ManagersOf(process, item) is { Count: > 0 } managers)
        {
            managers.ForEach(id => notifier.ToUser(id, "REMINDER", title, link));
        }
        else
        {
            notices.ToHr("REMINDER", title, link);
        }
    }

    private async Task EscalateAsync(OffboardingProcess process, TrackerItem item, CancellationToken cancellationToken)
    {
        var title = $"Still overdue: {item.Title}";
        var holderId = item.OwnerUserId ?? (item.OwnerRole == OffboardingRoles.LineManager ? ManagersOf(process, item).Cast<long?>().FirstOrDefault() : null);
        var departmentId = item.OwnerDepartmentId
                           ?? (holderId is { } id ? (await directory.FindEmployeeAsync(id, cancellationToken))?.DepartmentId : null);
        var leads = departmentId is null
            ? []
            : (await directory.ListDepartmentsAsync(cancellationToken)).FirstOrDefault(d => d.Id == departmentId)?.LeadUserIds
              .Where(l => l != holderId).ToList() ?? [];
        leads.ForEach(l => notifier.ToUser(l, "ESCALATION", title, Links.Case(process.Id)));
        if (leads.Count == 0)
        {
            notices.ToHr("ESCALATION", title, Links.Case(process.Id));
        }
    }

    private static List<long> ManagersOf(OffboardingProcess process, TrackerItem item) =>
        process.CurrentLeavers.Where(l => item.LeaverId is null || l.Id == item.LeaverId).Select(l => l.ManagerId).OfType<long>().Distinct().ToList();

    /// <summary><c>STEP-12</c> → (STEP, 12); <c>DOC-5-1</c> → (DOC-5, 1).</summary>
    private static (string Type, long Id) KeyOf(TrackerItem item)
    {
        var split = item.Code.LastIndexOf('-');
        return (item.Code[..split], long.Parse(item.Code.AsSpan(split + 1), System.Globalization.CultureInfo.InvariantCulture));
    }

    private async Task OnceAsync(string type, long id, DateTimeOffset dueAt, string milestone, Func<Task> notify, CancellationToken cancellationToken)
    {
        if (await records.WasRemindedAsync(type, id, dueAt, milestone, cancellationToken))
        {
            return;
        }

        await notify();
        records.Add(new ReminderEntry(type, id, dueAt, milestone, clock.UtcNow));
        _created++;
    }
}
