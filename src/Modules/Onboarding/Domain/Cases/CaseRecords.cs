namespace HRM.Onboarding.Domain.Cases;

/// <summary>The new hire agreed to the processing of personal data, OCR included (BR-DOC-01).</summary>
internal sealed class DataConsent : Entity
{
    private DataConsent() { }

    public DataConsent(long caseId, string policyVersion, long userId, DateTimeOffset now)
    {
        CaseId = caseId;
        PolicyVersion = policyVersion;
        AgreedBy = userId;
        AgreedAt = now;
    }

    public long CaseId { get; private set; }
    public string PolicyVersion { get; private set; } = string.Empty;
    public long AgreedBy { get; private set; }
    public DateTimeOffset AgreedAt { get; private set; }
}

/// <summary>The new hire has read one company policy (NV-06).</summary>
internal sealed class PolicyAcknowledgement : Entity
{
    private PolicyAcknowledgement() { }

    public PolicyAcknowledgement(long caseId, long policyId, DateTimeOffset now)
    {
        CaseId = caseId;
        PolicyId = policyId;
        AcknowledgedAt = now;
    }

    public long CaseId { get; private set; }
    public long PolicyId { get; private set; }
    public DateTimeOffset AcknowledgedAt { get; private set; }
}

internal enum MessageChannel
{
    /// <summary>Visible to everyone on the case, the new hire included.</summary>
    Common,

    /// <summary>Hidden from the new hire.</summary>
    Internal,
}

/// <summary>Message on the tracker of a case. The author name is a snapshot: a new hire is not in the employee directory.</summary>
internal sealed class TrackMessage : Entity
{
    public const int MaxLength = 2000;

    private TrackMessage() { }

    public TrackMessage(
        long caseId, MessageChannel channel, string text, string? itemCode, long authorId, string authorName, string? authorRole, DateTimeOffset now)
    {
        CaseId = caseId;
        Channel = channel;
        Text = text.Trim();
        ItemCode = string.IsNullOrWhiteSpace(itemCode) ? null : itemCode.Trim();
        AuthorId = authorId;
        AuthorName = authorName;
        AuthorRole = authorRole;
        CreatedAt = now;
    }

    public long CaseId { get; private set; }
    public MessageChannel Channel { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public string? ItemCode { get; private set; }
    public long AuthorId { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;
    public string? AuthorRole { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? PinnedAt { get; private set; }

    /// <summary>The contract has one pin operation, so pinning a pinned message removes the pin.</summary>
    public void TogglePin(DateTimeOffset now) => PinnedAt = PinnedAt is null ? now : null;
}

internal enum PlanMilestone
{
    D30,
    D60,
    D90,
}

/// <summary>30-60-90 plan written by the line manager (QL-01, QL-03).</summary>
internal sealed class IntegrationPlan : AggregateRoot
{
    private IntegrationPlan() { }

    public IntegrationPlan(long caseId) => CaseId = caseId;

    public long CaseId { get; private set; }
    public long? BuddyUserId { get; private set; }
    public List<PlanGoal> Goals { get; private set; } = [];
    public List<PlanCheckin> Checkins { get; private set; } = [];
    public DateTimeOffset? BuddySetAt { get; private set; }
    public DateTimeOffset? GoalsSetAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public long UpdatedBy { get; private set; }

    public void Update(
        long? buddyUserId, IEnumerable<PlanGoal> goals, IEnumerable<PlanCheckin> checkins, long actorId, DateTimeOffset now)
    {
        BuddyUserId = buddyUserId;
        BuddySetAt = buddyUserId is null ? null : BuddySetAt ?? now;
        Goals = goals.ToList();
        GoalsSetAt = Goals.Count == 0 ? null : GoalsSetAt ?? now;
        Checkins = checkins.OrderBy(c => c.At).ToList();
        UpdatedAt = now;
        UpdatedBy = actorId;
        Version++;
    }
}

internal sealed class PlanGoal
{
    public PlanMilestone Milestone { get; set; }
    public string Text { get; set; } = string.Empty;
}

internal sealed class PlanCheckin
{
    public DateOnly At { get; set; }
    public string? Note { get; set; }
}
