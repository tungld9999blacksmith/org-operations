namespace HRM.Offboarding.Domain.Records;

internal enum ClearanceStatus
{
    Pending,

    /// <summary>Overdue without an answer. Never turned into "none outstanding" (BR-OFB-08).</summary>
    NoResponse,
    NoneOutstanding,
    Outstanding,
}

/// <summary>The answer of one department about one leaver (<c>ofb_clearance</c>).</summary>
internal sealed class Clearance : LeaverRecord
{
    public const int MaxBasisLength = 1000;

    private Clearance() { }

    internal Clearance(Leaver leaver, long departmentId, DateTimeOffset dueAt) : base(leaver)
    {
        DepartmentId = departmentId;
        DueAt = dueAt;
    }

    public long DepartmentId { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public ClearanceStatus Status { get; private set; }

    /// <summary>VND.</summary>
    public long? Amount { get; private set; }
    public string? Basis { get; private set; }
    public long? EvidenceFileId { get; private set; }
    public bool Disputed { get; private set; }
    public long? RespondedBy { get; private set; }
    public DateTimeOffset? RespondedAt { get; private set; }

    public bool IsAnswered => Status is ClearanceStatus.NoneOutstanding or ClearanceStatus.Outstanding;

    public Result Submit(ClearanceStatus result, long? amount, string? basis, long? evidenceFileId, bool disputed, long actorId, DateTimeOffset now)
    {
        if (IsAnswered)
        {
            return Conflict("This clearance is already answered.");
        }

        var outstanding = result == ClearanceStatus.Outstanding;
        var errors = new List<Error>();
        if (outstanding && amount is null or <= 0)
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, "Enter an amount in VND greater than 0.", "amount"));
        }

        if (outstanding && string.IsNullOrWhiteSpace(basis))
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, "Enter the basis: a document, a policy or a signed commitment.", "basis"));
        }

        if (!outstanding && (amount is > 0 || disputed))
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, "Remove the amount, or select that something is outstanding.", "amount"));
        }

        if (errors.Count > 0)
        {
            return Result.Failure(ErrorCodes.ValidationFailed, errors.ToArray());
        }

        Status = result;
        Amount = outstanding ? amount : null;
        Basis = Trim(basis);
        EvidenceFileId = evidenceFileId;
        Disputed = outstanding && disputed;
        RespondedBy = actorId;
        RespondedAt = now;
        return Changed();
    }

    /// <returns>True when the clearance became overdue now.</returns>
    public bool MarkNoResponse(DateTimeOffset now)
    {
        if (Status != ClearanceStatus.Pending || now <= DueAt)
        {
            return false;
        }

        Status = ClearanceStatus.NoResponse;
        Version++;
        return true;
    }

    public void Reschedule(DateTimeOffset dueAt, DateTimeOffset now)
    {
        if (IsAnswered)
        {
            return;
        }

        DueAt = dueAt;
        Status = now > dueAt ? Status : ClearanceStatus.Pending;
        Version++;
    }
}
