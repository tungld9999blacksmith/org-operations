namespace HRM.Offboarding.Domain.Records;

internal enum ReturnStatus
{
    Pending,
    Received,
}

internal enum ReturnCondition
{
    Good,
    Damaged,
    Missing,
}

/// <summary>An asset to take back (<c>ofb_return_item</c>), loaded from the asset ledger (BR-OFB-05, BR-OFB-14).</summary>
internal sealed class ReturnItem : LeaverRecord
{
    public const int MaxNoteLength = 1000;

    private ReturnItem() { }

    internal ReturnItem(Leaver leaver, string assetKind, string assetCode, long departmentId, DateTimeOffset dueAt) : base(leaver)
    {
        AssetKind = assetKind;
        AssetCode = assetCode;
        DepartmentId = departmentId;
        DueAt = dueAt;
    }

    public string AssetKind { get; private set; } = string.Empty;
    public string? AssetCode { get; private set; }

    /// <summary>The department that takes the asset back.</summary>
    public long DepartmentId { get; private set; }

    /// <summary>Set for items added by hand; null for items from the asset ledger (BR-OFB-05).</summary>
    public long? AddedManuallyBy { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public ReturnStatus Status { get; private set; }
    public ReturnCondition? Condition { get; private set; }
    public string? Note { get; private set; }
    public List<long> EvidenceFileIds { get; private set; } = [];
    public long? ReceivedBy { get; private set; }
    public DateTimeOffset? ReceivedAt { get; private set; }

    public bool IsPending => Status == ReturnStatus.Pending;

    /// <summary>The system records the condition only. Accounting decides about compensation (BR-OFB-14).</summary>
    public Result Record(ReturnCondition condition, string? note, IReadOnlyCollection<long> evidenceFileIds, long actorId, DateTimeOffset now)
    {
        if (!IsPending)
        {
            return Conflict("This item is already recorded.");
        }

        Status = ReturnStatus.Received;
        Condition = condition;
        Note = Trim(note);
        EvidenceFileIds = [.. evidenceFileIds.Distinct()];
        ReceivedBy = actorId;
        ReceivedAt = now;
        return Changed();
    }

    public void Reschedule(DateTimeOffset dueAt)
    {
        if (IsPending)
        {
            DueAt = dueAt;
            Version++;
        }
    }
}
