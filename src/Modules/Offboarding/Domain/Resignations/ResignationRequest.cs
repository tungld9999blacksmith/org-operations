namespace HRM.Offboarding.Domain.Resignations;

internal enum ResignationStatus
{
    Submitted,
    InApproval,
    Approved,
    Rejected,
    Withdrawn,
}

internal enum ApprovalRole
{
    LineManager,
    Approver,
    OfbHr,
}

/// <summary>Resignation request with its approval steps (<c>ofb_resignation</c>, US-OFB-01, 02, 13).</summary>
internal sealed class ResignationRequest : AggregateRoot
{
    public const int MaxNoteLength = 2000;

    private readonly List<ResignationApproval> _approvals = [];

    private ResignationRequest() { }

    internal ResignationRequest(ResignationDraft draft, long actorId, DateTimeOffset now)
    {
        EmployeeId = draft.EmployeeId;
        ReasonCode = draft.Reason;
        ContractType = draft.ContractType;
        ManagerId = draft.ManagerId;
        SubmittedOn = draft.SubmittedOn;
        DesiredLwd = draft.DesiredLwd;
        EarliestLwd = NoticePeriod.Earliest(draft.ContractType, draft.Reason, draft.SubmittedOn);
        AgreedEarlier = draft.AgreedEarlier;
        AgreementFileId = draft.AgreementFileId;
        Note = string.IsNullOrWhiteSpace(draft.Note) ? null : draft.Note.Trim();
        CreatedAt = now;
        CreatedBy = actorId;

        if (draft.ManagerId is { } managerId && managerId != draft.EmployeeId)
        {
            _approvals.Add(new ResignationApproval(1, ApprovalRole.LineManager, managerId));
        }

        if (draft.DepartmentLeadId is { } leadId && leadId != draft.EmployeeId && leadId != draft.ManagerId)
        {
            _approvals.Add(new ResignationApproval(_approvals.Count + 1, ApprovalRole.Approver, leadId));
        }

        // HR always decides last and fixes the last working day.
        _approvals.Add(new ResignationApproval(_approvals.Count + 1, ApprovalRole.OfbHr, null));
    }

    public long EmployeeId { get; private set; }
    public ResignationReason ReasonCode { get; private set; }
    public ContractType ContractType { get; private set; }
    public long? ManagerId { get; private set; }
    public DateOnly SubmittedOn { get; private set; }
    public DateOnly DesiredLwd { get; private set; }
    public DateOnly EarliestLwd { get; private set; }
    public DateOnly? ApprovedLwd { get; private set; }
    public bool AgreedEarlier { get; private set; }
    public long? AgreementFileId { get; private set; }

    /// <summary>The employee's note, or the basis when HR created the request on behalf.</summary>
    public string? Note { get; private set; }
    public ResignationStatus Status { get; private set; }
    public string? WithdrawReason { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public long CreatedBy { get; private set; }

    public IReadOnlyCollection<ResignationApproval> Approvals => _approvals.AsReadOnly();
    public bool IsPending => Status is ResignationStatus.Submitted or ResignationStatus.InApproval;
    public ResignationApproval? CurrentStep => IsPending ? _approvals.Where(a => a.DecidedAt is null).OrderBy(a => a.StepNo).First() : null;

    /// <summary>Whether this person decides the current step. Nobody decides their own request (BR-OFB-03).</summary>
    public bool CanDecide(long userId, Func<string, bool> isInRole) =>
        CurrentStep is { } step && userId != EmployeeId && userId != CreatedBy && step.Role switch
        {
            ApprovalRole.LineManager => step.ApproverId == userId && isInRole(OffboardingRoles.LineManager),
            ApprovalRole.Approver => step.ApproverId == userId && isInRole(OffboardingRoles.Approver),
            _ => isInRole(OffboardingRoles.OfbHr),
        };

    public Result Decide(bool approve, DateOnly? approvedLwd, string? note, DateOnly today, long actorId, DateTimeOffset now)
    {
        if (CurrentStep is not { } step)
        {
            return Conflict("This request is already decided.");
        }

        if (!approve)
        {
            if (string.IsNullOrWhiteSpace(note))
            {
                return Invalid("Enter the reason for the rejection.", "note");
            }

            step.Decide(false, note, actorId, now);
            Status = ResignationStatus.Rejected;
            Version++;
            return Result.Success();
        }

        if (step.Role != ApprovalRole.OfbHr)
        {
            if (approvedLwd is not null)
            {
                return Invalid("Only HR sets the last working day, at the final step.", "approvedLwd");
            }

            step.Decide(true, note, actorId, now);
            Status = ResignationStatus.InApproval;
            Version++;
            return Result.Success();
        }

        var lastWorkingDay = approvedLwd ?? DesiredLwd;
        if (lastWorkingDay < today)
        {
            return Invalid("Select a last working day that is today or later.", "approvedLwd");
        }

        if (!AgreedEarlier && lastWorkingDay < EarliestLwd)
        {
            return Result.Failure(ErrorCodes.NoticePeriodNotMet, NoticePeriod.Violation("approvedLwd", null, EarliestLwd));
        }

        step.Decide(true, note, actorId, now);
        ApprovedLwd = lastWorkingDay;
        Status = ResignationStatus.Approved;
        Version++;
        return Result.Success();
    }

    /// <summary>BR-OFB-04.</summary>
    /// <param name="lastWorkingDay">Of the case when it exists: HR may have changed it after the approval.</param>
    public Result Withdraw(string reason, DateOnly? lastWorkingDay, DateOnly today)
    {
        if (!IsPending && Status != ResignationStatus.Approved)
        {
            return Conflict("This request can no longer be withdrawn.");
        }

        if (Status == ResignationStatus.Approved && today >= (lastWorkingDay ?? ApprovedLwd))
        {
            return Conflict("A request can be withdrawn only before the last working day.");
        }

        Status = ResignationStatus.Withdrawn;
        WithdrawReason = reason.Trim();
        Version++;
        return Result.Success();
    }

    private static Result Conflict(string message) =>
        Result.Failure(ErrorCodes.BusinessConflict, new Error(ErrorCodes.BusinessConflict, message));

    private static Result Invalid(string message, string target) =>
        Result.Failure(ErrorCodes.ValidationFailed, new Error(ErrorCodes.ValidationFailed, message, target));
}

internal sealed class ResignationApproval : Entity
{
    private ResignationApproval() { }

    internal ResignationApproval(int stepNo, ApprovalRole role, long? approverId)
    {
        StepNo = stepNo;
        Role = role;
        ApproverId = approverId;
    }

    public int StepNo { get; private set; }
    public ApprovalRole Role { get; private set; }

    /// <summary>Null for the HR step: any HR user who did not create the request.</summary>
    public long? ApproverId { get; private set; }
    public bool? Approved { get; private set; }
    public string? Note { get; private set; }
    public DateTimeOffset? DecidedAt { get; private set; }
    public long? DecidedBy { get; private set; }

    internal void Decide(bool approved, string? note, long actorId, DateTimeOffset now)
    {
        Approved = approved;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        DecidedBy = actorId;
        DecidedAt = now;
    }
}

internal sealed record ResignationDraft(
    long EmployeeId, ResignationReason Reason, ContractType ContractType, long? ManagerId, long? DepartmentLeadId, DateOnly SubmittedOn,
    DateOnly DesiredLwd, bool AgreedEarlier, long? AgreementFileId, string? Note);
