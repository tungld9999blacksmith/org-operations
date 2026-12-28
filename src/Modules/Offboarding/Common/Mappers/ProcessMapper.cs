namespace HRM.Offboarding.Common.Mappers;

/// <summary>Aggregate → response. Time statuses are calculated here, from the server clock (BR-OFB-17).</summary>
internal sealed class ProcessMapper(OffboardingProcess process, NameBook book, OffboardingSchedule schedule, DateTimeOffset now)
{
    public CaseSummaryResponse Summary()
    {
        var steps = process.ActiveSteps.ToList();
        var outcomes = steps.SelectMany(s => s.Outcomes).ToList();
        return new CaseSummaryResponse(
            process.Id, process.Code, process.Name, process.Type, process.Reason, process.LastWorkingDay,
            OffboardingSchedule.WorkingDaysBetween(schedule.LocalDate(now), process.LastWorkingDay),
            process.CurrentLeavers.Count(), outcomes.Count(o => o.IsDone), outcomes.Count,
            steps.Count(s => s.OwnerStatus is StepOwnerStatus.Accepted or StepOwnerStatus.DeptAssigned),
            steps.Count(s => s.OwnerStatus != StepOwnerStatus.None),
            steps.Count(s => s is { IsTracked: true, CompletedAt: null } && s.DueAt < now),
            process.PaymentDueDate, process.Status);
    }

    /// <param name="ticketIds">Newest ticket of each step.</param>
    public CaseDetailResponse Detail(IReadOnlyDictionary<long, long> ticketIds)
    {
        var s = Summary();
        return new CaseDetailResponse(
            s.Id, s.Code, s.Name, s.Type, s.ReasonCode, s.LastWorkingDay, s.WorkingDaysToLwd, s.LeaverCount, s.OutcomesDone, s.OutcomesTotal,
            s.AcceptedTickets, s.TotalTickets, s.OverdueSteps, s.PaymentDueDate, s.Status,
            process.CurrentLeavers.OrderBy(l => l.Id).Select(ToLeaver).ToList(),
            process.ActiveSteps.Select(step => ToStep(step, ticketIds.TryGetValue(step.Id, out var ticketId) ? ticketId : null)).ToList(),
            process.PrepTasks.OrderBy(t => t.DueAt).ThenBy(t => t.Id).Select(ToPrepTask).ToList(),
            process.Version);
    }

    public LeaverResponse ToLeaver(Leaver leaver) => new(
        leaver.Id, leaver.FullName, leaver.JobTitle, leaver.DepartmentName, book.Person(leaver.ManagerId), leaver.ContractType, leaver.EarliestLwd,
        NoticeText(leaver), leaver.Source, leaver.ManagerId is not null && leaver.MeetsNotice(process.LastWorkingDay));

    public OffboardingStepResponse ToStep(OffboardingStep step, long? ticketId) => new(
        step.Id, step.Title, step.Phase, step.LwdOffset, TimeParser.Format(step.StartTime), TimeParser.Format(step.EndTime), step.Location,
        book.PersonOrDepartment(step.OwnerUserId, step.OwnerDepartmentId), step.OwnerStatus, ticketId,
        step.Outcomes.OrderBy(o => o.SortOrder).Select(o => ToOutcome(step, o)).ToList(),
        step.DueAt, schedule.StatusOf(step.DueAt, step.CompletedAt, now), step.CompletedAt);

    public OffboardingOutcomeResponse ToOutcome(OffboardingStep step, OffboardingOutcome outcome) => new(
        outcome.Id, outcome.Text, Assignee(outcome), outcome.IsDone, book.Actor(outcome.CompletedBy, outcome.CompletedRole), outcome.OnBehalf,
        step.DueAt, schedule.StatusOf(step.DueAt, outcome.CompletedAt, now), outcome.CompletedAt);

    public OffboardingPrepTaskResponse ToPrepTask(OffboardingPrepTask task) => new(
        task.Id, task.Text, Assignee(task), task.IsDone, task.DueAt, schedule.StatusOf(task.DueAt, task.DoneAt, now), task.DoneAt);

    /// <summary>The shape of the shared ticket API, which shows the outcomes of the step on the ticket.</summary>
    public OutcomeResponse ToTicketOutcome(OffboardingStep step, OffboardingOutcome outcome) => new(
        outcome.Id, outcome.Text, ApiNames.Of(outcome.AssigneeType), Assignee(outcome), outcome.IsDone,
        book.Actor(outcome.CompletedBy, outcome.CompletedRole), outcome.OnBehalf, outcome.ResultText, [], step.DueAt,
        schedule.StatusOf(step.DueAt, outcome.CompletedAt, now), outcome.CompletedAt);

    public string? Assignee(OffboardingPrepTask task) => task.AssigneeType switch
    {
        PrepAssigneeType.Hr => "HR",
        PrepAssigneeType.Manager => "Line manager",
        PrepAssigneeType.Leaver => "Leaver",
        PrepAssigneeType.Dept => book.Department(task.AssigneeRef),
        _ => book.Person(task.AssigneeRef),
    };

    private string? Assignee(OffboardingOutcome outcome) => outcome.AssigneeType switch
    {
        OutcomeAssigneeType.Leaver => "Leaver",
        OutcomeAssigneeType.Dept => book.Department(outcome.AssigneeRef),
        _ => book.Person(outcome.AssigneeRef),
    };

    private string NoticeText(Leaver leaver)
    {
        if (!NoticePeriod.AppliesTo(process.Reason))
        {
            return "No notice period for this reason";
        }

        var notice = NoticePeriod.For(leaver.ContractType);
        var text = notice.Days == 0
            ? "No notice needed during probation"
            : $"{notice.Days} {(notice.Unit == NoticeUnit.WorkingDays ? "working days" : "days")} from {TimeParser.Format(leaver.SubmittedAt)}";
        return leaver.AgreedEarlier ? $"{text}; an earlier date is agreed" : text;
    }
}
