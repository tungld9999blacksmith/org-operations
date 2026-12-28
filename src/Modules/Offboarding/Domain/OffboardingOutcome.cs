namespace HRM.Offboarding.Domain;

/// <summary>
/// Expected result of a step (<c>ofb_outcome</c>, BR-OFB-18). Its deadline is the deadline of the step.
/// An outcome of the leavers is done when every active leaver has completed it.
/// </summary>
internal sealed class OffboardingOutcome : Entity
{
    public const int MaxTextLength = 300;
    public const int MaxResultLength = 1000;

    private OffboardingOutcome() { }

    internal OffboardingOutcome(string text, OutcomeAssigneeType type, long? assigneeRef, int sortOrder)
    {
        Text = text.Trim();
        AssigneeType = type;
        AssigneeRef = type == OutcomeAssigneeType.Leaver ? null : assigneeRef;
        SortOrder = sortOrder;
    }

    public string Text { get; private set; } = string.Empty;
    public OutcomeAssigneeType AssigneeType { get; private set; }

    /// <summary>Department or user ID; null for the leavers.</summary>
    public long? AssigneeRef { get; private set; }
    public int SortOrder { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public long? CompletedBy { get; private set; }
    public string? CompletedRole { get; private set; }
    public bool OnBehalf { get; private set; }
    public string? ResultText { get; private set; }

    /// <summary>Leavers who completed their part (outcomes of the leavers in a batch).</summary>
    public List<long> DoneByLeaverIds { get; private set; } = [];

    public bool IsDone => CompletedAt is not null;

    public bool BelongsTo(long? userId, long? departmentId) =>
        (AssigneeType == OutcomeAssigneeType.User && userId is not null && AssigneeRef == userId)
        || (AssigneeType == OutcomeAssigneeType.Dept && departmentId is not null && AssigneeRef == departmentId);

    internal void Complete(string? result, bool onBehalf, long actorId, string role, DateTimeOffset now)
    {
        CompletedAt = now;
        CompletedBy = actorId;
        CompletedRole = role;
        OnBehalf = onBehalf;
        ResultText = string.IsNullOrWhiteSpace(result) ? null : result.Trim();
    }

    /// <summary>A new list, so EF Core sees the change.</summary>
    internal void MarkLeaver(long leaverId) => DoneByLeaverIds = [.. DoneByLeaverIds, leaverId];

    internal void Reopen()
    {
        CompletedAt = null;
        CompletedBy = null;
        CompletedRole = null;
        OnBehalf = false;
        ResultText = null;
        DoneByLeaverIds = [];
    }
}
