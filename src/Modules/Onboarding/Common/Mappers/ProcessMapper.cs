using System.Globalization;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common.Mappers;

/// <summary>Domain → response. Pure: names and ticket IDs are passed in.</summary>
internal static class ProcessMapper
{
    public static ProcessSummaryResponse ToSummary(ProcessListItem item) => new(
        item.Id, item.Code, item.Name, item.Type, item.StartDate, item.Status, item.PeopleCount, item.StepCount,
        item.AcceptedTickets, item.TotalTickets, item.OverdueSteps, item.UpdatedAt);

    public static ProcessDetailResponse ToDetail(
        OnboardingProcess process, NameBook names, IReadOnlyDictionary<long, long> ticketIds, WorkSchedule schedule, DateTimeOffset now)
    {
        var steps = process.ActiveSteps.Select(s => ToStep(process, s, names, ticketIds, schedule, now)).ToList();
        return new ProcessDetailResponse(
            process.Id,
            process.Code,
            process.Name,
            process.Type,
            process.StartDate,
            process.Status,
            PeopleCount: process.ActivePeople.Count,
            StepCount: steps.Count,
            AcceptedTickets: steps.Count(s => s.OwnerStatus is StepOwnerStatus.Accepted or StepOwnerStatus.DeptAssigned),
            TotalTickets: steps.Count(s => s.OwnerStatus != StepOwnerStatus.None),
            OverdueSteps: steps.Count(s => s.TimeStatus == TimeStatus.Overdue),
            UpdatedAt: process.UpdatedAt,
            People: process.People.Select(p => ToPerson(process, p, names)).ToList(),
            Steps: steps,
            PrepTasks: process.PrepTasks.Select(t => ToPrepTask(t, names, schedule, now)).ToList(),
            Version: process.Version);
    }

    public static ProcessPersonResponse ToPerson(OnboardingProcess process, ProcessPerson person, NameBook names) => new(
        person.Id,
        person.FullName,
        person.Email,
        person.Phone,
        person.JobTitle,
        person.DepartmentId,
        names.Department(person.DepartmentId),
        person.ManagerId,
        names.Person(person.ManagerId),
        person.Source,
        person.Status,
        person.RemovedReason,
        process.CaseOf(person.Id)?.Id,
        person.IsComplete);

    public static StepResponse ToStep(
        OnboardingProcess process, ProcessStep step, NameBook names, IReadOnlyDictionary<long, long> ticketIds, WorkSchedule schedule,
        DateTimeOffset now) => new(
        step.Id,
        step.Title,
        step.Phase,
        step.DayOffset,
        FormatTime(step.StartTime),
        FormatTime(step.EndTime),
        step.IsDeadlineOnly,
        step.Location,
        step.NewHireAction,
        step.OwnerUserId is not null ? OwnerMode.Person : step.OwnerDepartmentId is not null ? OwnerMode.Dept : null,
        names.PersonOrDepartment(step.OwnerUserId, step.OwnerDepartmentId),
        step.OwnerStatus,
        step.DeclineReason,
        ticketIds.TryGetValue(step.Id, out var ticketId) ? ticketId : null,
        step.HasVariants,
        step.Variants.Select(v => new StepVariantResponse(v.ProcessPersonId, v.Kind, v.Value)).ToList(),
        step.Outcomes.OrderBy(o => o.SortOrder).Select(o => ToOutcome(process, step, o, names, schedule, now)).ToList(),
        step.DocumentIds,
        step.DueAt,
        step.IsTracked
            ? TimeStatusCalculator.Calculate(step.DueAt, step.CompletedAt, now, schedule.DueSoonWindow)
            // Nothing to follow up: an informative step is on time once its moment has passed.
            : now > step.DueAt ? TimeStatus.DoneOnTime : TimeStatus.OnTrack,
        step.CompletedAt);

    public static OutcomeResponse ToOutcome(
        OnboardingProcess process, ProcessStep step, StepOutcome outcome, NameBook names, WorkSchedule schedule, DateTimeOffset now) => new(
        outcome.Id,
        outcome.Text,
        ApiNames.ToApiName(outcome.AssigneeType),
        outcome.AssigneeType switch
        {
            OutcomeAssigneeType.User => names.Person(outcome.AssigneeRef),
            OutcomeAssigneeType.Dept => names.Department(outcome.AssigneeRef),
            _ => "New hire",
        },
        outcome.IsDone,
        names.Actor(outcome.CompletedBy, outcome.CompletedRole),
        outcome.OnBehalf,
        outcome.ResultText,
        outcome.Acknowledgements
            .Select(a => new AcknowledgementResponse(a.ProcessPersonId, process.People.First(p => p.Id == a.ProcessPersonId).FullName, a.AcknowledgedAt))
            .ToList(),
        step.DueAt,
        TimeStatusCalculator.Calculate(step.DueAt, outcome.CompletedAt, now, schedule.DueSoonWindow),
        outcome.CompletedAt);

    public static PrepTaskResponse ToPrepTask(PrepTask task, NameBook names, WorkSchedule schedule, DateTimeOffset now) => new(
        task.Id,
        task.Text,
        task.AssigneeType,
        task.AssigneeRef,
        names.Holder(CaseEvaluator.HolderOf(task, new ItemHolder(CaseEvaluator.RoleNewHire))),
        task.IsDone,
        names.Actor(task.DoneBy),
        task.NotApplicableReason,
        task.StepId,
        task.DueAt,
        task.DueAt is { } due
            ? TimeStatusCalculator.Calculate(due, task.DoneAt, now, schedule.DueSoonWindow)
            : null,
        task.DoneAt,
        Notes: task.Notes.OrderByDescending(n => n.At).ThenByDescending(n => n.Id).Select(n => n.Text).ToList());

    private static string? FormatTime(TimeOnly? time) =>
        time?.ToString("HH:mm", CultureInfo.InvariantCulture);
}
