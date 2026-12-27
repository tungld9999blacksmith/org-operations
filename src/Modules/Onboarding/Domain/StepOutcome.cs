namespace HRM.Onboarding.Domain;

internal enum OutcomeAssigneeType
{
    Dept,
    User,
    NewHire,
}

/// <summary>
/// Expected result of a step (<c>onb_outcome</c>, BR-ONB-15). Its deadline is the deadline of the step.
/// An outcome of the new hires is done when every active new hire has acknowledged it.
/// </summary>
internal sealed class StepOutcome : Entity
{
    public const int MaxTextLength = 300;

    private readonly List<OutcomeAcknowledgement> _acknowledgements = [];

    private StepOutcome() { }

    internal StepOutcome(string text, OutcomeAssigneeType type, long? assigneeRef, int sortOrder)
    {
        Text = text.Trim();
        AssigneeType = type;
        AssigneeRef = assigneeRef;
        SortOrder = sortOrder;
    }

    public string Text { get; private set; } = string.Empty;
    public OutcomeAssigneeType AssigneeType { get; private set; }

    /// <summary>Department or user ID; null for the new hires.</summary>
    public long? AssigneeRef { get; private set; }
    public int SortOrder { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public long? CompletedBy { get; private set; }
    public string? CompletedRole { get; private set; }
    public bool OnBehalf { get; private set; }
    public string? ResultText { get; private set; }

    public IReadOnlyCollection<OutcomeAcknowledgement> Acknowledgements => _acknowledgements.AsReadOnly();
    public bool IsDone => CompletedAt is not null;

    public bool BelongsTo(long? userId, long? departmentId) =>
        (AssigneeType == OutcomeAssigneeType.User && userId is not null && AssigneeRef == userId)
        || (AssigneeType == OutcomeAssigneeType.Dept && departmentId is not null && AssigneeRef == departmentId);

    internal void Complete(string? result, bool onBehalf, long actorId, string? role, DateTimeOffset now)
    {
        CompletedAt = now;
        CompletedBy = actorId;
        CompletedRole = role;
        OnBehalf = onBehalf;
        ResultText = string.IsNullOrWhiteSpace(result) ? null : result.Trim();
    }

    internal void Reopen()
    {
        CompletedAt = null;
        CompletedBy = null;
        CompletedRole = null;
        OnBehalf = false;
        ResultText = null;
        _acknowledgements.Clear();
    }

    internal bool Acknowledge(long personId, DateTimeOffset now)
    {
        if (_acknowledgements.Any(a => a.ProcessPersonId == personId))
        {
            return false;
        }

        _acknowledgements.Add(new OutcomeAcknowledgement(personId, now));
        return true;
    }

    internal bool AcknowledgedByAll(IEnumerable<long> personIds) =>
        personIds.All(id => _acknowledgements.Any(a => a.ProcessPersonId == id));
}

internal sealed class OutcomeAcknowledgement : Entity
{
    private OutcomeAcknowledgement() { }

    internal OutcomeAcknowledgement(long processPersonId, DateTimeOffset at)
    {
        ProcessPersonId = processPersonId;
        AcknowledgedAt = at;
    }

    public long ProcessPersonId { get; private set; }
    public DateTimeOffset AcknowledgedAt { get; private set; }
}
