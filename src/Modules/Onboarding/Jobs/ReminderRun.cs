using HRM.Notifications.Interfaces;
using HRM.Onboarding.Interfaces;
using HRM.Organization.Interfaces;
using HRM.TicketManagement.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Jobs;

/// <summary>
/// One pass of the reminder job (BR-ONB-07, 14, 17). Reminders are in-app only and go to employees: mail needs a click by HR
/// (BR-ONB-10). Each threshold is recorded with the deadline, so a new deadline starts new reminders.
/// </summary>
internal sealed class ReminderRun(
    IProcessRepository processes, IProcessRecordRepository records, ICaseRecordRepository caseRecords, CaseItems caseItems,
    IExecutionTickets tickets, IOrganizationDirectory directory, INotifier notifier, IOptions<OnboardingOptions> options, IUnitOfWork unitOfWork,
    IClock clock, WorkSchedule schedule)
{
    /// <summary>Changes made by the job, not by a person.</summary>
    private const long SystemActor = 0;

    private readonly ReminderOptions _options = options.Value.Reminder;
    private int _created;

    public async Task<IReadOnlyList<long>> RunningProcessIdsAsync(CancellationToken cancellationToken) =>
        (await processes.ListRunningAsync(cancellationToken)).Select(p => p.Id).ToList();

    /// <returns>Number of reminders.</returns>
    public async Task<int> ProcessAsync(long processId, CancellationToken cancellationToken)
    {
        if (await processes.FindAsync(processId, cancellationToken) is not { Status: ProcessStatus.Running } process)
        {
            return 0;
        }

        var now = clock.UtcNow;
        var today = schedule.LocalDate(now);
        await AdvanceCasesAsync(process, today, now, cancellationToken);

        var openTickets = (await tickets.ListByProcessAsync(StepTickets.Modules, process.Id, cancellationToken)).Where(t => t.IsOpen).ToList();
        var link = $"/onboarding/processes/{process.Id}";
        var startIsNear = today < process.StartDate && WorkingDays.Add(today, _options.D1WorkingDays) > process.StartDate;
        foreach (var item in WorkItems.Open(process, openTickets).Where(i => !i.Covered && i.DueAt < now))
        {
            var type = ApiNames.ToApiName(item.Kind);
            var late = now - item.DueAt;
            if (startIsNear)
            {
                await OnceAsync(type, item.Ref, item.DueAt, "HR_BEFORE_D0", () =>
                    notifier.ToRole(OnboardingRoles.OnbHr, "OVERDUE_BEFORE_START", $"Overdue before the start date: {item.Title}", link), cancellationToken);
            }

            if (late >= TimeSpan.FromHours(_options.RemindAfterHours))
            {
                await OnceAsync(type, item.Ref, item.DueAt, "REMIND", () => RemindAsync(item.Holder, $"Overdue: {item.Title}", link, cancellationToken),
                    cancellationToken);
            }

            if (late >= TimeSpan.FromHours(_options.EscalateAfterHours))
            {
                await OnceAsync(type, item.Ref, item.DueAt, "ESCALATE",
                    () => EscalateAsync(item.Holder, $"Still overdue: {item.Title}", link, cancellationToken), cancellationToken);
            }
        }

        foreach (var ticket in openTickets.Where(t => t.Status is TicketStatus.Pending or TicketStatus.Sent && t.AcceptDueAt < now))
        {
            var due = ticket.AcceptDueAt!.Value;
            var holder = new ItemHolder("ASSIGNEE", ticket.AssigneeId, ticket.DepartmentId);
            await OnceAsync("TICKET_ACCEPT", ticket.Id, due, "REMIND",
                () => RemindAsync(holder, $"{ticket.Code} waits for your answer", "/tickets", cancellationToken), cancellationToken);
            if (now - due >= TimeSpan.FromHours(_options.AcceptEscalateAfterHours))
            {
                await OnceAsync("TICKET_ACCEPT", ticket.Id, due, "HR", () =>
                    notifier.ToRole(OnboardingRoles.OnbHr, "TICKET_NOT_ACCEPTED", $"{ticket.Code} has not been accepted", link), cancellationToken);
            }
        }

        await RemindPlansAsync(process, today, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return _created;
    }

    public async Task ProbationReviewsAsync(CancellationToken cancellationToken)
    {
        foreach (var review in await processes.ListProbationReviewsAsync(schedule.LocalDate(clock.UtcNow), cancellationToken))
        {
            var due = WorkingDays.ToUtc(review.ProbationEnd, schedule.DefaultDeadline, schedule.Zone);
            await OnceAsync("PROBATION", review.CaseId, due, "REVIEW", () =>
            {
                var title = $"Review the probation of {review.Name} before {review.ProbationEnd:dd'/'MM'/'yyyy}";
                var link = $"/onboarding/cases/{review.CaseId}";
                notifier.ToRole(OnboardingRoles.OnbHr, "PROBATION_REVIEW", title, link);
                if (review.ManagerId is { } managerId)
                {
                    notifier.ToUser(managerId, "PROBATION_REVIEW", title, link);
                }
            }, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task AdvanceCasesAsync(OnboardingProcess process, DateOnly today, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var cases = process.Cases.Where(c => c.IsActive).ToList();
        var items = await caseItems.ForAsync([process], cases, cancellationToken);
        foreach (var onboardingCase in cases)
        {
            process.AdvanceCase(onboardingCase, CaseEvaluator.IsReady(items[onboardingCase.Id]), today, SystemActor, now);
        }
    }

    /// <summary>AC-UC-ONB-09: no plan one working day before D0 → the manager, then the head of the department.</summary>
    private async Task RemindPlansAsync(OnboardingProcess process, DateOnly today, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (today < WorkingDays.Add(process.StartDate, -1))
        {
            return;
        }

        var cases = process.Cases.Where(c => c.IsActive).ToList();
        var plans = (await caseRecords.ListPlansAsync(cases.Select(c => c.Id).ToList(), cancellationToken)).ToDictionary(p => p.CaseId);
        var due = WorkingDays.ToUtc(WorkingDays.Add(process.StartDate, -1), schedule.DefaultDeadline, schedule.Zone);
        foreach (var onboardingCase in cases.Where(c => plans.GetValueOrDefault(c.Id)?.GoalsSetAt is null))
        {
            var person = process.PersonOf(onboardingCase);
            var holder = new ItemHolder(CaseEvaluator.RoleManager, person.ManagerId);
            var title = $"Write the integration plan of {person.FullName}";
            var link = $"/onboarding/cases/{onboardingCase.Id}";
            await OnceAsync("CASE_PLAN", onboardingCase.Id, due, "REMIND", () => RemindAsync(holder, title, link, cancellationToken), cancellationToken);
            if (now >= due)
            {
                await OnceAsync("CASE_PLAN", onboardingCase.Id, due, "ESCALATE", () => EscalateAsync(holder, title, link, cancellationToken),
                    cancellationToken);
            }
        }
    }

    private async Task RemindAsync(ItemHolder holder, string title, string link, CancellationToken cancellationToken)
    {
        if (holder.UserId is { } userId)
        {
            notifier.ToUser(userId, "REMINDER", title, link);
            return;
        }

        var leads = await LeadsAsync(holder.DepartmentId, cancellationToken);
        if (leads.Count == 0)
        {
            // Held by HR, or by the new hire, whom only HR contacts.
            notifier.ToRole(OnboardingRoles.OnbHr, "REMINDER", title, link);
            return;
        }

        foreach (var leadId in leads)
        {
            notifier.ToUser(leadId, "REMINDER", title, link);
        }
    }

    private async Task EscalateAsync(ItemHolder holder, string title, string link, CancellationToken cancellationToken)
    {
        var departmentId = holder.DepartmentId
                           ?? (holder.UserId is { } userId ? (await directory.FindEmployeeAsync(userId, cancellationToken))?.DepartmentId : null);
        var leads = (await LeadsAsync(departmentId, cancellationToken)).Where(id => id != holder.UserId).ToList();
        if (leads.Count == 0)
        {
            notifier.ToRole(OnboardingRoles.OnbHr, "ESCALATION", title, link);
        }

        foreach (var leadId in leads)
        {
            notifier.ToUser(leadId, "ESCALATION", title, link);
        }
    }

    private async Task<IReadOnlyList<long>> LeadsAsync(long? departmentId, CancellationToken cancellationToken) =>
        departmentId is null
            ? []
            : (await directory.ListDepartmentsAsync(cancellationToken)).FirstOrDefault(d => d.Id == departmentId)?.LeadUserIds ?? [];

    private Task OnceAsync(string type, long id, DateTimeOffset dueAt, string milestone, Action notify, CancellationToken cancellationToken) =>
        OnceAsync(type, id, dueAt, milestone, () =>
        {
            notify();
            return Task.CompletedTask;
        }, cancellationToken);

    private async Task OnceAsync(
        string type, long id, DateTimeOffset dueAt, string milestone, Func<Task> notify, CancellationToken cancellationToken)
    {
        if (await records.WasRemindedAsync(type, id, dueAt, milestone, cancellationToken))
        {
            return;
        }

        await notify();
        records.Add(new ReminderLogEntry(type, id, dueAt, milestone, clock.UtcNow));
        _created++;
    }
}
