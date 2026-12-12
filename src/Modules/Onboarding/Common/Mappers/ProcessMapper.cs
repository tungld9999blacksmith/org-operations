using System.Globalization;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.ProcessKernel;

namespace HRM.Onboarding.Common.Mappers;

/// <summary>Domain ↔ response (ADR-028). Time status is calculated here, from the server clock (ADR-006).</summary>
internal static class ProcessMapper
{
    public static ProcessSummaryResponse ToSummary(ProcessListItem item) => new(
        item.Id,
        item.Code,
        item.Name,
        item.Type,
        item.StartDate,
        item.Status,
        item.PeopleCount,
        item.StepCount,
        AcceptedTickets: 0,
        TotalTickets: 0,
        item.OverdueSteps,
        item.UpdatedAt);

    public static ProcessDetailResponse ToDetail(OnboardingProcess process, WorkSchedule schedule, DateTimeOffset now)
    {
        var steps = process.ActiveSteps.Select(s => ToStep(s, schedule, now)).ToList();
        var people = process.People.Select(ToPerson).ToList();
        var prepTasks = process.PrepTasks.Select(t => ToPrepTask(t, schedule, now)).ToList();

        return new ProcessDetailResponse(
            process.Id,
            process.Code,
            process.Name,
            process.Type,
            process.StartDate,
            process.Status,
            PeopleCount: process.ActivePeople.Count,
            StepCount: steps.Count,
            AcceptedTickets: 0,
            TotalTickets: 0,
            OverdueSteps: steps.Count(s => s.TimeStatus == TimeStatus.Overdue),
            UpdatedAt: process.UpdatedAt,
            People: people,
            Steps: steps,
            PrepTasks: prepTasks,
            Version: process.Version);
    }

    public static ProcessPersonResponse ToPerson(ProcessPerson person) => new(
        person.Id,
        person.FullName,
        person.Email,
        person.JobTitle,
        person.DepartmentId,
        person.ManagerId,
        person.Source,
        person.Status,
        person.RemovedReason,
        person.IsComplete);

    public static StepResponse ToStep(ProcessStep step, WorkSchedule schedule, DateTimeOffset now) => new(
        step.Id,
        step.Title,
        step.Phase,
        step.DayOffset,
        FormatTime(step.StartTime),
        FormatTime(step.EndTime),
        step.IsDeadlineOnly,
        step.Location,
        step.NewHireAction,
        step.HasVariants,
        step.Variants.Select(v => new StepVariantResponse(v.ProcessPersonId, v.Kind, v.Value)).ToList(),
        step.DueAt,
        TimeStatusCalculator.Calculate(step.DueAt, completedAt: null, now, schedule.DueSoonWindow));

    public static PrepTaskResponse ToPrepTask(PrepTask task, WorkSchedule schedule, DateTimeOffset now) => new(
        task.Id,
        task.Text,
        task.AssigneeType,
        task.AssigneeRef,
        task.IsDone,
        task.DoneBy,
        task.NotApplicableReason,
        task.StepId,
        task.DueAt,
        task.DueAt is { } due
            ? TimeStatusCalculator.Calculate(due, task.DoneAt, now, schedule.DueSoonWindow)
            : null,
        Notes: []);

    public static PageMeta ToPageMeta(int page, int pageSize, int totalItems) =>
        new(page, pageSize, totalItems, pageSize == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize));

    private static string? FormatTime(TimeOnly? time) =>
        time?.ToString("HH:mm", CultureInfo.InvariantCulture);
}
