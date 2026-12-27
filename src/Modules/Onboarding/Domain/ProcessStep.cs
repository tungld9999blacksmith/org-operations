using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// A step of the process (<c>onb_step</c>). The <see cref="DueAt"/> deadline is calculated by the aggregate, not taken from the client.
/// Soft-deleted via <see cref="DeletedAt"/> (only while the process is Draft).
/// </summary>
internal sealed class ProcessStep : Entity
{
    private readonly List<StepVariant> _variants = [];
    private readonly List<StepOutcome> _outcomes = [];

    private ProcessStep() { }

    internal ProcessStep(long processId, int sortOrder, StepDraft draft, WorkSchedule schedule, DateOnly startDate)
    {
        ProcessId = processId;
        SortOrder = sortOrder;
        CreatesTicket = draft.CreatesTicket;
        OwnerDepartmentId = draft.DefaultDepartmentId;
        foreach (var text in draft.Outcomes ?? [])
        {
            _outcomes.Add(new StepOutcome(text, OutcomeAssigneeType.Dept, draft.DefaultDepartmentId, _outcomes.Count + 1));
        }

        Apply(draft, schedule, startDate);
    }

    public long ProcessId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public StepPhase Phase { get; private set; }
    public int DayOffset { get; private set; }
    public TimeOnly? StartTime { get; private set; }
    public TimeOnly? EndTime { get; private set; }
    public bool IsDeadlineOnly { get; private set; }
    public string? Location { get; private set; }
    public string? NewHireAction { get; private set; }
    public int SortOrder { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public bool HasVariants { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }

    /// <summary>False only for template steps that need no ticket (F-ONB-01).</summary>
    public bool CreatesTicket { get; private set; }

    /// <summary>The owner is one person or one department, never both.</summary>
    public long? OwnerUserId { get; private set; }
    public long? OwnerDepartmentId { get; private set; }
    public StepOwnerStatus OwnerStatus { get; private set; }
    public string? DeclineReason { get; private set; }
    public DateTimeOffset? TicketDoneAt { get; private set; }

    /// <summary>All outcomes are done, or the ticket is done when the step has no outcome.</summary>
    public DateTimeOffset? CompletedAt { get; private set; }

    /// <summary>The step has work to follow up. Purely informative steps are never overdue.</summary>
    public bool IsTracked { get; private set; }

    /// <summary>Library documents attached to the step.</summary>
    public List<long> DocumentIds { get; private set; } = [];

    public IReadOnlyCollection<StepOutcome> Outcomes => _outcomes.AsReadOnly();
    public bool HasOwner => OwnerUserId is not null || OwnerDepartmentId is not null;
    public bool HasOpenTicket => TicketDoneAt is null && OwnerStatus is not (StepOwnerStatus.None or StepOwnerStatus.Declined);

    public IReadOnlyCollection<StepVariant> Variants => _variants.AsReadOnly();

    public bool IsActive => DeletedAt is null;

    internal void Apply(StepDraft draft, WorkSchedule schedule, DateOnly startDate)
    {
        Title = draft.Title.Trim();
        Phase = draft.Phase;
        DayOffset = draft.DayOffset;
        StartTime = draft.StartTime;
        EndTime = draft.EndTime;
        IsDeadlineOnly = draft.IsDeadlineOnly;
        Location = Trim(draft.Location);
        NewHireAction = Trim(draft.NewHireAction);
        if (draft.DocumentIds is not null)
        {
            DocumentIds = draft.DocumentIds.Distinct().ToList();
        }

        Reschedule(schedule, startDate);
        Refresh(null);
    }

    internal void Reschedule(WorkSchedule schedule, DateOnly startDate)
    {
        var time = IsDeadlineOnly ? null : EndTime;
        DueAt = DueDateCalculator.For(startDate, DayOffset, time, schedule);
    }

    internal void AttachDocuments(IReadOnlyCollection<long> documentIds) => DocumentIds = DocumentIds.Union(documentIds).ToList();

    internal void SetOwner(long? userId, long? departmentId)
    {
        OwnerUserId = userId;
        OwnerDepartmentId = departmentId;
        OwnerStatus = StepOwnerStatus.None;
        DeclineReason = null;
    }

    internal void TicketSent(DateTimeOffset now)
    {
        OwnerStatus = OwnerUserId is null ? StepOwnerStatus.Sent : StepOwnerStatus.Pending;
        DeclineReason = null;
        TicketDoneAt = null;
        Refresh(now);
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

    internal StepOutcome AddOutcome(string text, OutcomeAssigneeType type, long? assigneeRef, DateTimeOffset now)
    {
        var outcome = new StepOutcome(text, type, assigneeRef, _outcomes.Count == 0 ? 1 : _outcomes.Max(o => o.SortOrder) + 1);
        _outcomes.Add(outcome);
        Refresh(now);
        return outcome;
    }

    /// <summary>Recalculates completion after an outcome or the ticket changed.</summary>
    internal void Refresh(DateTimeOffset? now)
    {
        IsTracked = CreatesTicket || OwnerStatus != StepOwnerStatus.None || _outcomes.Count > 0;
        var done = _outcomes.Count > 0 ? _outcomes.All(o => o.IsDone) : TicketDoneAt is not null;
        CompletedAt = done ? CompletedAt ?? now : null;
    }

    internal void SoftDelete(DateTimeOffset now) => DeletedAt = now;

    /// <summary>Replaces all values of one group (<paramref name="kind"/>) for this step.</summary>
    internal void ReplaceVariants(VariantKind kind, IReadOnlyList<(long PersonId, string Value)> values)
    {
        _variants.RemoveAll(v => v.Kind == kind);
        _variants.AddRange(values.Select(v => new StepVariant(v.PersonId, kind, v.Value.Trim())));
        HasVariants = _variants.Count > 0;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

/// <summary>Step data for create or update.</summary>
internal sealed record StepDraft(
    string Title,
    StepPhase Phase,
    int DayOffset,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    bool IsDeadlineOnly,
    string? Location,
    string? NewHireAction,
    long? DefaultDepartmentId = null,
    bool CreatesTicket = true,
    IReadOnlyList<string>? Outcomes = null,
    IReadOnlyList<long>? DocumentIds = null);
