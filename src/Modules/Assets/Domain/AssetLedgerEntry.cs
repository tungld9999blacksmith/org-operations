using HRM.Assets.Interfaces;
using HRM.SharedKernel;

namespace HRM.Assets.Domain;

/// <summary>One issue of an asset to a person (<c>shared_asset_ledger</c>). Returning it closes the row; rows are never deleted.</summary>
internal sealed class AssetLedgerEntry : Entity
{
    private AssetLedgerEntry() { }

    internal AssetLedgerEntry(AssetIssue issue)
    {
        HolderRef = issue.HolderRef;
        AssetKind = issue.AssetKind;
        AssetCode = issue.AssetCode;
        SourceTicketId = issue.SourceTicketId;
        IssuedBy = issue.IssuedBy;
        IssuedAt = issue.IssuedAt;
    }

    public string HolderRef { get; private set; } = string.Empty;
    public string AssetKind { get; private set; } = string.Empty;
    public string AssetCode { get; private set; } = string.Empty;
    public long SourceTicketId { get; private set; }
    public DateTimeOffset IssuedAt { get; private set; }
    public long IssuedBy { get; private set; }
    public DateTimeOffset? ReturnedAt { get; private set; }
    public long? ReturnedBy { get; private set; }

    /// <summary>Set by offboarding. Null: returned without an inspection (a cancelled onboarding).</summary>
    public string? ReturnCondition { get; private set; }

    internal void MarkReturned(long actorId, DateTimeOffset now, string? condition)
    {
        ReturnCondition = condition;
        ReturnedAt = now;
        ReturnedBy = actorId;
    }
}
