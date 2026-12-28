namespace HRM.Offboarding.Domain;

/// <summary>Preparation task (<c>ofb_prep_task</c>). "Not applicable" needs a reason and also closes the task.</summary>
internal sealed class OffboardingPrepTask : Entity
{
    public const int MaxTextLength = 300;
    public const int MaxNoteLength = 1000;

    private OffboardingPrepTask() { }

    internal OffboardingPrepTask(PrepTaskDraft draft, OffboardingSchedule schedule, DateOnly lastWorkingDay)
    {
        Text = draft.Text.Trim();
        AssigneeType = draft.AssigneeType;
        AssigneeRef = draft.AssigneeRef;
        LwdOffset = draft.LwdOffset;
        StepId = draft.StepId;
        Reschedule(schedule, lastWorkingDay);
    }

    public long ProcessId { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public PrepAssigneeType AssigneeType { get; private set; }
    public long? AssigneeRef { get; private set; }
    public int LwdOffset { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public long? StepId { get; private set; }
    public DateTimeOffset? DoneAt { get; private set; }
    public long? DoneBy { get; private set; }
    public string? NotApplicableReason { get; private set; }
    public string? Note { get; private set; }

    public bool IsDone => DoneAt is not null;

    internal void Reschedule(OffboardingSchedule schedule, DateOnly lastWorkingDay)
    {
        if (!IsDone)
        {
            DueAt = schedule.Due(lastWorkingDay, LwdOffset);
        }
    }

    internal void Finish(string? notApplicableReason, long actorId, DateTimeOffset now)
    {
        DoneAt = now;
        DoneBy = actorId;
        NotApplicableReason = string.IsNullOrWhiteSpace(notApplicableReason) ? null : notApplicableReason.Trim();
    }

    internal void Reopen()
    {
        DoneAt = null;
        DoneBy = null;
        NotApplicableReason = null;
    }

    internal void Assign(PrepAssigneeType type, long? reference)
    {
        AssigneeType = type;
        AssigneeRef = reference;
    }

    internal void SetNote(string note) => Note = note.Trim();
}

internal sealed record PrepTaskDraft(string Text, PrepAssigneeType AssigneeType, long? AssigneeRef, int LwdOffset, long? StepId);
