namespace HRM.Offboarding.Domain;

/// <summary>
/// Offboarding case (<c>ofb_process</c>, FEAT-OFB-001): one or more leavers with the same last working day, its steps and preparation tasks.
/// Records of one leaver (handover, returns, clearance, settlement) are separate aggregates.
/// </summary>
internal sealed class OffboardingProcess : AggregateRoot
{
    public const int MaxNameLength = 200;
    public const int MaxNotesLength = 4000;

    private readonly List<Leaver> _leavers = [];
    private readonly List<OffboardingStep> _steps = [];
    private readonly List<OffboardingPrepTask> _prepTasks = [];

    private OffboardingProcess() { }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public OffboardingType Type { get; private set; }
    public ResignationReason Reason { get; private set; }
    public DateOnly LastWorkingDay { get; private set; }
    public DateOnly PaymentDueDate { get; private set; }
    public OffboardingStatus Status { get; private set; }
    public long? TemplateId { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }
    public long? ClosedBy { get; private set; }

    /// <summary>Who follows up what was still open when the case was closed (BR-OFB-15).</summary>
    public long? OutstandingOwnerId { get; private set; }
    public string? CloseNote { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public long CreatedBy { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public long UpdatedBy { get; private set; }

    public IReadOnlyCollection<Leaver> Leavers => _leavers.AsReadOnly();
    public IReadOnlyCollection<OffboardingStep> Steps => _steps.AsReadOnly();
    public IReadOnlyCollection<OffboardingPrepTask> PrepTasks => _prepTasks.AsReadOnly();

    /// <summary>Leavers of the case, also after it was closed.</summary>
    public IEnumerable<Leaver> CurrentLeavers => _leavers.Where(l => l.Status != LeaverStatus.Removed);
    public IEnumerable<OffboardingStep> ActiveSteps => _steps.Where(s => s.IsActive).OrderBy(s => s.LwdOffset).ThenBy(s => s.StartTime).ThenBy(s => s.SortOrder);

    public bool IsPublished => PublishedAt is not null && Status != OffboardingStatus.Cancelled;

    /// <summary>HR can still change the plan.</summary>
    public bool IsOpen => Status is OffboardingStatus.Draft or OffboardingStatus.Running or OffboardingStatus.AwaitingSettlement;

    /// <summary>The parties can still record work; outstanding items are finished after closing.</summary>
    public bool AcceptsWork => Status is OffboardingStatus.Running or OffboardingStatus.AwaitingSettlement or OffboardingStatus.ClosedWithOutstanding;

    /// <summary>The employee leaves at once: accounts are locked when the case is published (BR-OFB-06).</summary>
    public bool LocksAtOnce => Reason is ResignationReason.Abandonment or ResignationReason.CompanyTermination;

    public static OffboardingProcess Create(
        string code, string name, OffboardingType type, ResignationReason reason, DateOnly lastWorkingDay, long? templateId,
        OffboardingSchedule schedule, long actorId, DateTimeOffset now) => new()
        {
            Code = code,
            Name = name.Trim(),
            Type = type,
            Reason = reason,
            LastWorkingDay = lastWorkingDay,
            PaymentDueDate = schedule.PaymentDue(lastWorkingDay),
            TemplateId = templateId,
            CreatedAt = now,
            CreatedBy = actorId,
            UpdatedAt = now,
            UpdatedBy = actorId,
        };

    public Leaver? FindLeaver(long leaverId) => _leavers.FirstOrDefault(l => l.Id == leaverId && l.Status != LeaverStatus.Removed);

    public OffboardingStep? FindStep(long stepId) => _steps.FirstOrDefault(s => s.Id == stepId && s.IsActive);

    public (OffboardingStep Step, OffboardingOutcome Outcome)? FindOutcome(long outcomeId)
    {
        var step = _steps.FirstOrDefault(s => s.IsActive && s.Outcomes.Any(o => o.Id == outcomeId));
        return step is null ? null : (step, step.Outcomes.First(o => o.Id == outcomeId));
    }

    public OffboardingPrepTask? FindPrepTask(long id) => _prepTasks.FirstOrDefault(t => t.Id == id);

    public Result AddLeavers(IReadOnlyList<LeaverDraft> drafts, long actorId, DateTimeOffset now)
    {
        if (Status != OffboardingStatus.Draft)
        {
            return Conflict("Leavers can be added to a draft case only.");
        }

        if (Type == OffboardingType.Single && CurrentLeavers.Count() + drafts.Count > 1)
        {
            return Conflict("A single case has one leaver. Create a batch case for several people.");
        }

        var duplicate = drafts.FirstOrDefault(d =>
            drafts.Count(x => x.Employee.UserId == d.Employee.UserId) > 1 || CurrentLeavers.Any(l => l.EmployeeId == d.Employee.UserId));
        if (duplicate is not null)
        {
            return Conflict($"{duplicate.Employee.FullName} is already in this case.", $"employee:{duplicate.Employee.UserId}");
        }

        _leavers.AddRange(drafts.Select(d => new Leaver(d, Reason)));
        return Changed(actorId, now);
    }

    public Result UpdateLeaver(
        Leaver leaver, ContractType? contractType, long? managerId, bool? agreedEarlier, long? agreementFileId, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return AlreadyClosed();
        }

        leaver.Update(contractType, managerId, agreedEarlier, agreementFileId, Reason);
        return Changed(actorId, now);
    }

    /// <summary>BR-OFB-04: the employee stays. The case is cancelled when nobody is left.</summary>
    public Result RemoveLeaver(Leaver leaver, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return AlreadyClosed();
        }

        leaver.Remove();
        if (!CurrentLeavers.Any())
        {
            Status = OffboardingStatus.Cancelled;
            ClosedAt = now;
            ClosedBy = actorId;
        }
        else
        {
            // The leavers who stay may all have completed their part already.
            foreach (var step in ActiveSteps)
            {
                CompleteLeaverOutcomes(step, actorId, now);
            }
        }

        return Changed(actorId, now);
    }

    public Result Update(string? name, string? notes, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return AlreadyClosed();
        }

        Name = string.IsNullOrWhiteSpace(name) ? Name : name.Trim();
        Notes = notes is null ? Notes : string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        return Changed(actorId, now);
    }

    public Result<OffboardingStep> AddStep(StepDraft draft, OffboardingSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return Forward<OffboardingStep>(AlreadyClosed());
        }

        var step = new OffboardingStep(_steps.Count + 1, draft, schedule, LastWorkingDay);
        _steps.Add(step);
        Changed(actorId, now);
        return Result.Success(step);
    }

    public Result UpdateStep(OffboardingStep step, StepDraft draft, OffboardingSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return AlreadyClosed();
        }

        if (step.CompletedAt is not null)
        {
            return Conflict("The step is done. Reopen an outcome before you change it.", $"step:{step.Id}");
        }

        step.Apply(draft, schedule, LastWorkingDay);
        return Changed(actorId, now);
    }

    public Result DeleteStep(OffboardingStep step, long actorId, DateTimeOffset now)
    {
        if (Status != OffboardingStatus.Draft)
        {
            return Conflict("Steps can be deleted from a draft case only.", $"step:{step.Id}");
        }

        step.Delete(now);
        return Changed(actorId, now);
    }

    public Result AssignStep(OffboardingStep step, long? userId, long? departmentId, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return AlreadyClosed();
        }

        if (step.TicketDoneAt is not null || step.CompletedAt is not null)
        {
            return Conflict("The step is done. Reopen an outcome before you change the owner.", $"step:{step.Id}");
        }

        step.SetOwner(userId, departmentId);
        step.Refresh(now);
        return Changed(actorId, now);
    }

    public Result<OffboardingOutcome> AddOutcome(
        OffboardingStep step, string text, OutcomeAssigneeType type, long? assigneeRef, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return Forward<OffboardingOutcome>(AlreadyClosed());
        }

        var outcome = step.AddOutcome(text, type, assigneeRef);
        Changed(actorId, now);
        return Result.Success(outcome);
    }

    /// <param name="leaver">Set when a leaver completes their own part.</param>
    public Result CompleteOutcome(
        OffboardingStep step, OffboardingOutcome outcome, Leaver? leaver, string? result, bool onBehalf, long actorId, string role, DateTimeOffset now)
    {
        if (!AcceptsWork)
        {
            return Conflict("The case is not running.");
        }

        if (outcome.IsDone || (leaver is not null && outcome.DoneByLeaverIds.Contains(leaver.Id)))
        {
            return Conflict("This outcome is already done.", $"outcome:{outcome.Id}");
        }

        if (leaver is not null)
        {
            outcome.MarkLeaver(leaver.Id);
            if (CurrentLeavers.Any(l => !outcome.DoneByLeaverIds.Contains(l.Id)))
            {
                return Changed(actorId, now);
            }
        }

        outcome.Complete(result, onBehalf, actorId, role, now);
        step.Refresh(now);
        return Changed(actorId, now);
    }

    public Result ReopenOutcome(OffboardingStep step, OffboardingOutcome outcome, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return AlreadyClosed();
        }

        if (!outcome.IsDone && outcome.DoneByLeaverIds.Count == 0)
        {
            return Conflict("This outcome is not done.", $"outcome:{outcome.Id}");
        }

        outcome.Reopen();
        step.Refresh(now);
        return Changed(actorId, now);
    }

    public Result<OffboardingPrepTask> AddPrepTask(PrepTaskDraft draft, OffboardingSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return Forward<OffboardingPrepTask>(AlreadyClosed());
        }

        var task = new OffboardingPrepTask(draft, schedule, LastWorkingDay);
        _prepTasks.Add(task);
        Changed(actorId, now);
        return Result.Success(task);
    }

    public Result UpdatePrepTask(OffboardingPrepTask task, PrepTaskPatch patch, long actorId, DateTimeOffset now)
    {
        if (!IsOpen && Status != OffboardingStatus.ClosedWithOutstanding)
        {
            return AlreadyClosed();
        }

        if (patch.AssigneeType is { } type)
        {
            task.Assign(type, patch.AssigneeRef);
        }

        if (patch.Note is not null)
        {
            task.SetNote(patch.Note);
        }

        if (patch.NotApplicableReason is not null || patch.Done == true)
        {
            task.Finish(patch.NotApplicableReason, actorId, now);
        }
        else if (patch.Done == false)
        {
            task.Reopen();
        }

        return Changed(actorId, now);
    }

    /// <summary>BR-OFB-19. The caller sends the tickets after this succeeded.</summary>
    public Result Publish(long actorId, DateTimeOffset now)
    {
        if (Status != OffboardingStatus.Draft)
        {
            return Conflict("Only a draft case can be published.");
        }

        var errors = new List<Error>();
        if (!CurrentLeavers.Any())
        {
            errors.Add(Rule("Add at least one leaver.", $"case:{Id}"));
        }

        if (!ActiveSteps.Any())
        {
            errors.Add(Rule("Add at least one step.", $"case:{Id}"));
        }

        foreach (var leaver in CurrentLeavers)
        {
            if (leaver.ManagerId is null)
            {
                errors.Add(Rule($"Select the line manager of {leaver.FullName}.", $"leaver:{leaver.Id}"));
            }

            if (!leaver.MeetsNotice(LastWorkingDay))
            {
                errors.Add(NoticePeriod.Violation($"leaver:{leaver.Id}", leaver.FullName, leaver.EarliestLwd));
            }
        }

        foreach (var step in ActiveSteps)
        {
            if (string.IsNullOrWhiteSpace(step.Location))
            {
                errors.Add(Rule($"Enter the location of \"{step.Title}\".", $"step:{step.Id}"));
            }

            if (step.OwnerStatus == StepOwnerStatus.Declined)
            {
                errors.Add(Rule($"Choose another owner for \"{step.Title}\"; the ticket was declined.", $"step:{step.Id}"));
            }
        }

        if (errors.Count > 0)
        {
            return Result.Failure(ErrorCodes.PublishValidationFailed, errors.ToArray());
        }

        Status = OffboardingStatus.Running;
        PublishedAt = now;
        return Changed(actorId, now);
    }

    /// <summary>AC-UC-OFB-15. Returns false in <paramref name="moved"/> when the date did not change.</summary>
    public Result ChangeLastWorkingDay(
        DateOnly lastWorkingDay, bool agreedEarlier, DateOnly today, OffboardingSchedule schedule, long actorId, DateTimeOffset now, out bool moved)
    {
        moved = false;
        // The date counts, not only the status: the job that changes the status runs a few minutes later.
        if (Status is not (OffboardingStatus.Draft or OffboardingStatus.Running) || (IsPublished && today > LastWorkingDay))
        {
            return Conflict(IsOpen ? "The last working day has passed and can no longer change." : "The case is closed.");
        }

        if (lastWorkingDay == LastWorkingDay)
        {
            return Result.Success();
        }

        if (lastWorkingDay < today)
        {
            return Result.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "Select today or a later date.", "lastWorkingDay"));
        }

        var early = CurrentLeavers.Where(l => !l.MeetsNotice(lastWorkingDay)).ToList();
        if (early.Count > 0 && !agreedEarlier)
        {
            return Result.Failure(ErrorCodes.NoticePeriodNotMet,
                early.Select(l => NoticePeriod.Violation($"leaver:{l.Id}", l.FullName, l.EarliestLwd)).ToArray());
        }

        early.ForEach(l => l.Agree());
        LastWorkingDay = lastWorkingDay;
        PaymentDueDate = schedule.PaymentDue(lastWorkingDay);
        foreach (var step in _steps.Where(s => s.IsActive))
        {
            step.Reschedule(schedule, lastWorkingDay);
        }

        foreach (var task in _prepTasks)
        {
            task.Reschedule(schedule, lastWorkingDay);
        }

        moved = true;
        return Changed(actorId, now);
    }

    /// <summary>The day after the last working day (background job).</summary>
    public bool AwaitSettlement(DateOnly today, long actorId, DateTimeOffset now)
    {
        if (Status != OffboardingStatus.Running || today <= LastWorkingDay)
        {
            return false;
        }

        Status = OffboardingStatus.AwaitingSettlement;
        Changed(actorId, now);
        return true;
    }

    /// <summary>BR-OFB-15.</summary>
    /// <param name="missing">Conditions that are not met, found by the caller in the records of the leavers.</param>
    public Result Close(
        IReadOnlyList<Error> missing, bool withOutstanding, long? outstandingOwnerId, string? note, DateOnly today, long actorId, DateTimeOffset now)
    {
        if (Status is not (OffboardingStatus.Running or OffboardingStatus.AwaitingSettlement))
        {
            return Conflict(Status == OffboardingStatus.Draft ? "Publish the case before you close it." : "The case is already closed.");
        }

        if (today < LastWorkingDay)
        {
            return Conflict("The case can be closed from the last working day.");
        }

        if (missing.Count > 0 && !withOutstanding)
        {
            return Result.Failure(ErrorCodes.CloseConditionsNotMet, missing.ToArray());
        }

        if (missing.Count > 0 && outstandingOwnerId is null)
        {
            return Result.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "Select who follows up the outstanding items.", "outstandingOwnerId"));
        }

        Status = missing.Count > 0 ? OffboardingStatus.ClosedWithOutstanding : OffboardingStatus.Closed;
        OutstandingOwnerId = missing.Count > 0 ? outstandingOwnerId : null;
        CloseNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        ClosedAt = now;
        ClosedBy = actorId;
        foreach (var leaver in CurrentLeavers.ToList())
        {
            leaver.Leave();
        }

        return Changed(actorId, now);
    }

    public Result ConfirmHandover(Leaver leaver, long actorId, DateTimeOffset now)
    {
        leaver.ConfirmHandover(actorId, now);
        return Changed(actorId, now);
    }

    public void MarkTicketSent(OffboardingStep step, long actorId, DateTimeOffset now)
    {
        step.TicketSent();
        Changed(actorId, now);
    }

    public void MarkTicketAnswered(long stepId, StepOwnerStatus status, string? declineReason, long actorId, DateTimeOffset now)
    {
        FindStep(stepId)?.TicketAnswered(status, declineReason, now);
        Changed(actorId, now);
    }

    public void MarkTicketDone(long stepId, long actorId, DateTimeOffset now)
    {
        FindStep(stepId)?.TicketDone(now);
        Changed(actorId, now);
    }

    private void CompleteLeaverOutcomes(OffboardingStep step, long actorId, DateTimeOffset now)
    {
        foreach (var outcome in step.Outcomes.Where(o => !o.IsDone && o.DoneByLeaverIds.Count > 0
                                                         && CurrentLeavers.All(l => o.DoneByLeaverIds.Contains(l.Id))))
        {
            outcome.Complete(null, false, actorId, OffboardingRoles.Leaver, now);
        }

        step.Refresh(now);
    }

    private Result Changed(long actorId, DateTimeOffset now)
    {
        UpdatedAt = now;
        UpdatedBy = actorId;
        Version++;
        return Result.Success();
    }

    private static Error Rule(string message, string target) => new("BR-OFB-19", message, target);

    private static Result AlreadyClosed() => Conflict("The case is closed.");

    private static Result Conflict(string message, string? target = null) =>
        Result.Failure(ErrorCodes.BusinessConflict, new Error(ErrorCodes.BusinessConflict, message, target));

    private static Result<T> Forward<T>(Result source) => Result<T>.Failure(source.ErrorCode!, source.Errors.ToArray());
}

/// <summary><c>null</c> keeps the current value; <see cref="Done"/> = false reopens the task.</summary>
internal sealed record PrepTaskPatch(bool? Done, PrepAssigneeType? AssigneeType, long? AssigneeRef, string? NotApplicableReason, string? Note);
