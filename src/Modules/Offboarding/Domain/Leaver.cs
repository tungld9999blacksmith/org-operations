namespace HRM.Offboarding.Domain;

/// <summary>A person who leaves (<c>ofb_leaver</c>). Name, job title and department are snapshots.</summary>
internal sealed class Leaver : Entity
{
    private Leaver() { }

    internal Leaver(LeaverDraft draft, ResignationReason reason)
    {
        EmployeeId = draft.Employee.UserId;
        FullName = draft.Employee.FullName;
        Email = draft.Employee.Email;
        JobTitle = draft.Employee.JobTitle;
        DepartmentId = draft.Employee.DepartmentId;
        DepartmentName = draft.Employee.DepartmentName;
        ContractType = draft.ContractType;
        ManagerId = draft.ManagerId;
        SubmittedAt = draft.SubmittedAt;
        Source = draft.Source;
        ResignationId = draft.ResignationId;
        AgreedEarlier = draft.AgreedEarlier;
        AgreementFileId = draft.AgreementFileId;
        EarliestLwd = NoticePeriod.Earliest(ContractType, reason, SubmittedAt);
    }

    public long ProcessId { get; private set; }
    public long EmployeeId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? JobTitle { get; private set; }
    public long? DepartmentId { get; private set; }
    public string? DepartmentName { get; private set; }
    public ContractType ContractType { get; private set; }
    public long? ManagerId { get; private set; }
    public DateOnly SubmittedAt { get; private set; }
    public LeaverSource Source { get; private set; }
    public long? ResignationId { get; private set; }
    public DateOnly EarliestLwd { get; private set; }

    /// <summary>The company and the employee agreed on an earlier last working day.</summary>
    public bool AgreedEarlier { get; private set; }
    public long? AgreementFileId { get; private set; }
    public LeaverStatus Status { get; private set; }

    /// <summary>The line manager confirmed that the handover is complete.</summary>
    public DateTimeOffset? HandoverConfirmedAt { get; private set; }
    public long? HandoverConfirmedBy { get; private set; }

    public bool IsActive => Status == LeaverStatus.Active;
    public bool MeetsNotice(DateOnly lastWorkingDay) => AgreedEarlier || lastWorkingDay >= EarliestLwd;

    internal void Update(ContractType? contractType, long? managerId, bool? agreedEarlier, long? agreementFileId, ResignationReason reason)
    {
        ContractType = contractType ?? ContractType;
        ManagerId = managerId ?? ManagerId;
        AgreedEarlier = agreedEarlier ?? AgreedEarlier;
        AgreementFileId = agreementFileId ?? AgreementFileId;
        EarliestLwd = NoticePeriod.Earliest(ContractType, reason, SubmittedAt);
    }

    internal void Agree() => AgreedEarlier = true;

    internal void Remove() => Status = LeaverStatus.Removed;

    internal void Leave() => Status = LeaverStatus.Left;

    internal void ConfirmHandover(long actorId, DateTimeOffset now)
    {
        HandoverConfirmedAt = now;
        HandoverConfirmedBy = actorId;
    }
}

internal sealed record LeaverDraft(
    EmployeeInfo Employee,
    ContractType ContractType,
    long? ManagerId,
    DateOnly SubmittedAt,
    LeaverSource Source,
    long? ResignationId = null,
    bool AgreedEarlier = false,
    long? AgreementFileId = null);
