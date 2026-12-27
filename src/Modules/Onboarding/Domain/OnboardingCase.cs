namespace HRM.Onboarding.Domain;

/// <summary>
/// The onboarding case of one new hire (<c>onb_case</c>), opened when the process is published (BR-ONB-01).
/// Preparing ↔ ReadyDay1 → Integrating (from D0) → Closed; Cancelled when the new hire is removed (BR-ONB-12).
/// </summary>
internal sealed class OnboardingCase : Entity
{
    private OnboardingCase() { }

    internal OnboardingCase(long processId, long processPersonId, long? portalUserId, DateTimeOffset openedAt)
    {
        ProcessId = processId;
        ProcessPersonId = processPersonId;
        PortalUserId = portalUserId;
        Status = CaseStatus.Preparing;
        OpenedAt = openedAt;
    }

    public long ProcessId { get; private set; }
    public long ProcessPersonId { get; private set; }
    public CaseStatus Status { get; private set; }
    public DateTimeOffset OpenedAt { get; private set; }

    /// <summary>
    /// User ID of the new hire on the portal. Allocated here until IdentityAccess issues temporary accounts (ADR-016).
    /// </summary>
    public long? PortalUserId { get; private set; }
    public DateTimeOffset? ReadyDay1At { get; private set; }
    public DateOnly? ProbationEndDate { get; private set; }
    public DateOnly? ProbationReviewDate { get; private set; }
    public DateTimeOffset? CancelRequestedAt { get; private set; }

    /// <summary>Set when the case reaches Closed or Cancelled.</summary>
    public DateTimeOffset? ClosedAt { get; private set; }

    public bool IsOpen => Status is not (CaseStatus.Closed or CaseStatus.Cancelled);

    /// <summary>Open and not waiting for asset recovery: the new hire can still use the portal.</summary>
    public bool IsActive => IsOpen && CancelRequestedAt is null;

    /// <summary>Status by date and D-1 conditions (BR-ONB-06). The reminder job stores it; reads use it to be up to date before that.</summary>
    public CaseStatus StatusAt(bool conditionsMet, bool startDateReached) =>
        !IsActive ? Status
        : Status is CaseStatus.Integrating || startDateReached ? CaseStatus.Integrating
        : conditionsMet ? CaseStatus.ReadyDay1
        : CaseStatus.Preparing;

    /// <summary>Stores the status of <see cref="StatusAt"/>. Returns true when it changed.</summary>
    internal bool Advance(bool conditionsMet, bool startDateReached, DateTimeOffset now)
    {
        var next = StatusAt(conditionsMet, startDateReached);
        if (next == Status)
        {
            return false;
        }

        Status = next;
        ReadyDay1At = next == CaseStatus.Preparing ? null : ReadyDay1At ?? (conditionsMet ? now : null);
        return true;
    }

    internal void Close(DateOnly probationEnd, DateOnly probationReview, DateTimeOffset now)
    {
        Status = CaseStatus.Closed;
        ProbationEndDate = probationEnd;
        ProbationReviewDate = probationReview;
        ClosedAt = now;
    }

    internal void RequestCancel(DateTimeOffset now) => CancelRequestedAt = now;

    internal void Cancel(DateTimeOffset now)
    {
        Status = CaseStatus.Cancelled;
        CancelRequestedAt ??= now;
        ClosedAt = now;
    }
}
