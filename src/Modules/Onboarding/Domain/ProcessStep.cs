using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// A step of the process (<c>onb_step</c>). The <see cref="DueAt"/> deadline is calculated by the aggregate, not taken from the client.
/// Soft-deleted via <see cref="DeletedAt"/> (only while the process is Draft).
/// </summary>
internal sealed class ProcessStep : Entity
{
    private readonly List<StepVariant> _variants = [];

    private ProcessStep() { }

    internal ProcessStep(long processId, int sortOrder, StepDraft draft, WorkSchedule schedule, DateOnly startDate)
    {
        ProcessId = processId;
        SortOrder = sortOrder;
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
        Reschedule(schedule, startDate);
    }

    internal void Reschedule(WorkSchedule schedule, DateOnly startDate)
    {
        var time = IsDeadlineOnly ? null : EndTime;
        DueAt = DueDateCalculator.For(startDate, DayOffset, time, schedule);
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
    string? NewHireAction);
