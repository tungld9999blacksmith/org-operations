using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// Preparation task (<c>onb_prep_task</c>). Both completing and "Not applicable" record <see cref="DoneAt"/>.
/// "Not applicable" requires a reason (BR-ONB-04).
/// </summary>
internal sealed class PrepTask : Entity
{
    private readonly List<PrepTaskNote> _notes = [];

    private PrepTask() { }

    internal PrepTask(long processId, PrepTaskDraft draft, WorkSchedule schedule, DateOnly startDate)
    {
        ProcessId = processId;
        Text = draft.Text.Trim();
        AssigneeType = draft.AssigneeType;
        AssigneeRef = Trim(draft.AssigneeRef);
        DayOffset = draft.DayOffset;
        StepId = draft.StepId;
        Reschedule(schedule, startDate);
    }

    public long ProcessId { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public PrepAssigneeType AssigneeType { get; private set; }
    public string? AssigneeRef { get; private set; }
    public int? DayOffset { get; private set; }
    public DateTimeOffset? DueAt { get; private set; }
    public DateTimeOffset? DoneAt { get; private set; }
    public long? DoneBy { get; private set; }
    public long? StepId { get; private set; }
    public string? NotApplicableReason { get; private set; }

    public IReadOnlyCollection<PrepTaskNote> Notes => _notes.AsReadOnly();
    public bool IsDone => DoneAt is not null;

    internal void Reschedule(WorkSchedule schedule, DateOnly startDate)
    {
        if (DayOffset is not { } offset || IsDone)
        {
            return;
        }

        DueAt = DueDateCalculator.For(startDate, offset, null, schedule);
    }

    internal void MarkDone(long actorId, DateTimeOffset now)
    {
        DoneAt = now;
        DoneBy = actorId;
        NotApplicableReason = null;
    }

    internal void MarkNotApplicable(string reason, long actorId, DateTimeOffset now)
    {
        DoneAt = now;
        DoneBy = actorId;
        NotApplicableReason = reason.Trim();
    }

    internal void AddNote(string text, long actorId, DateTimeOffset now) => _notes.Add(new PrepTaskNote(text, actorId, now));

    internal void Reopen()
    {
        DoneAt = null;
        DoneBy = null;
        NotApplicableReason = null;
    }

    internal void Reassign(PrepAssigneeType type, string? reference, long? stepId)
    {
        AssigneeType = type;
        AssigneeRef = Trim(reference);
        StepId = stepId;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

/// <summary>Preparation task data for create.</summary>
internal sealed record PrepTaskDraft(
    string Text,
    PrepAssigneeType AssigneeType,
    string? AssigneeRef,
    int? DayOffset,
    long? StepId);

/// <summary>Updates a preparation task: <c>null</c> means keep the current value; <see cref="Done"/> = false reopens it.</summary>
internal sealed record PrepTaskPatch(
    bool? Done,
    PrepAssigneeType? AssigneeType,
    string? AssigneeRef,
    string? NotApplicableReason,
    long? StepId,
    bool StepIdProvided,
    string? Note = null);
