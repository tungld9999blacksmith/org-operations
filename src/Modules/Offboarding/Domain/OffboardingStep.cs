namespace HRM.Offboarding.Domain;

/// <summary>A step of the case (<c>ofb_step</c>). The deadline is calculated from the last working day, never taken from the client.</summary>
internal sealed class OffboardingStep : Entity
{
    public const int MaxTitleLength = 200;

    private readonly List<OffboardingOutcome> _outcomes = [];

    private OffboardingStep() { }

    internal OffboardingStep(int sortOrder, StepDraft draft, OffboardingSchedule schedule, DateOnly lastWorkingDay)
    {
        SortOrder = sortOrder;
        Purpose = draft.Purpose;
        OwnerDepartmentId = draft.OwnerDepartmentId;
        Apply(draft, schedule, lastWorkingDay);
        foreach (var outcome in draft.Outcomes ?? [])
        {
            _outcomes.Add(new OffboardingOutcome(outcome.Text, outcome.AssigneeType, outcome.AssigneeRef, _outcomes.Count + 1));
        }

        Refresh(null);
    }

    public long ProcessId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public OffboardingPhase Phase { get; private set; }
    public StepPurpose Purpose { get; private set; }

    /// <summary>Working days from the last working day; negative means before.</summary>
    public int LwdOffset { get; private set; }
    public TimeOnly? StartTime { get; private set; }
    public TimeOnly? EndTime { get; private set; }
    public bool IsDeadlineOnly { get; private set; }
    public string? Location { get; private set; }
    public string? LeaverAction { get; private set; }
    public int SortOrder { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }

    /// <summary>One person or one department, never both. Without an owner HR does the step.</summary>
    public long? OwnerUserId { get; private set; }
    public long? OwnerDepartmentId { get; private set; }
    public StepOwnerStatus OwnerStatus { get; private set; }
    public string? DeclineReason { get; private set; }
    public DateTimeOffset? TicketDoneAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    /// <summary>The step has work to follow up. Purely informative steps are never overdue.</summary>
    public bool IsTracked { get; private set; }

    public IReadOnlyCollection<OffboardingOutcome> Outcomes => _outcomes.AsReadOnly();
    public bool IsActive => DeletedAt is null;
    public bool HasOwner => OwnerUserId is not null || OwnerDepartmentId is not null;
    public bool HasOpenTicket => TicketDoneAt is null && OwnerStatus is not (StepOwnerStatus.None or StepOwnerStatus.Declined);

    internal void Apply(StepDraft draft, OffboardingSchedule schedule, DateOnly lastWorkingDay)
    {
        Title = draft.Title.Trim();
        Phase = draft.Phase;
        LwdOffset = draft.LwdOffset;
        StartTime = draft.StartTime;
        EndTime = draft.EndTime;
        IsDeadlineOnly = draft.IsDeadlineOnly;
        Location = Trim(draft.Location);
        LeaverAction = Trim(draft.LeaverAction);
        Reschedule(schedule, lastWorkingDay);
    }

    internal void Reschedule(OffboardingSchedule schedule, DateOnly lastWorkingDay)
    {
        if (CompletedAt is null)
        {
            DueAt = schedule.Due(lastWorkingDay, LwdOffset, IsDeadlineOnly ? null : EndTime);
        }
    }

    internal void SetPurpose(StepPurpose purpose) => Purpose = purpose;

    internal void SetOwner(long? userId, long? departmentId)
    {
        OwnerUserId = userId;
        OwnerDepartmentId = departmentId;
        OwnerStatus = StepOwnerStatus.None;
        DeclineReason = null;
    }

    internal void TicketSent()
    {
        OwnerStatus = OwnerUserId is null ? StepOwnerStatus.Sent : StepOwnerStatus.Pending;
        DeclineReason = null;
        TicketDoneAt = null;
        Refresh(null);
    }

    internal void TicketAnswered(StepOwnerStatus status, string? declineReason, DateTimeOffset now)
    {
        OwnerStatus = status;
        DeclineReason = declineReason;
        Refresh(now);
    }

    internal void TicketDone(DateTimeOffset now)
    {
        TicketDoneAt = now;
        Refresh(now);
    }

    internal OffboardingOutcome AddOutcome(string text, OutcomeAssigneeType type, long? assigneeRef)
    {
        var outcome = new OffboardingOutcome(text, type, assigneeRef, _outcomes.Count + 1);
        _outcomes.Add(outcome);
        Refresh(null);
        return outcome;
    }

    internal void Delete(DateTimeOffset now) => DeletedAt = now;

    /// <summary>Done when every outcome is done and no ticket is open or declined.</summary>
    internal void Refresh(DateTimeOffset? now)
    {
        IsTracked = _outcomes.Count > 0 || HasOwner || TicketDoneAt is not null;
        var hasResult = _outcomes.Count > 0 || TicketDoneAt is not null;
        var done = hasResult && _outcomes.All(o => o.IsDone) && !HasOpenTicket && OwnerStatus != StepOwnerStatus.Declined;
        CompletedAt = done ? CompletedAt ?? now : null;
    }

    private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

internal sealed record StepDraft(
    string Title,
    OffboardingPhase Phase,
    int LwdOffset,
    TimeOnly? StartTime = null,
    TimeOnly? EndTime = null,
    bool IsDeadlineOnly = false,
    string? Location = null,
    string? LeaverAction = null,
    StepPurpose Purpose = StepPurpose.General,
    long? OwnerDepartmentId = null,
    IReadOnlyList<OutcomeDraft>? Outcomes = null);

internal sealed record OutcomeDraft(string Text, OutcomeAssigneeType AssigneeType, long? AssigneeRef);
