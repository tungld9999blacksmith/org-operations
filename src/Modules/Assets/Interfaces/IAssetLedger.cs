namespace HRM.Assets.Interfaces;

/// <summary>
/// Asset register used when a provisioning ticket is completed and when assets are returned (BR-ONB-05, BR-ONB-12).
/// Writes are staged on the caller's transaction.
/// </summary>
public interface IAssetLedger
{
    /// <summary>Codes that are issued and not returned yet.</summary>
    Task<IReadOnlySet<string>> FindInUseAsync(IReadOnlyCollection<string> assetCodes, CancellationToken cancellationToken);

    void Record(AssetIssue issue);

    Task<IReadOnlyList<IssuedAsset>> GetOpenAsync(string holderRef, CancellationToken cancellationToken);

    /// <param name="condition">Condition recorded on receipt, for example GOOD, DAMAGED or MISSING (offboarding).</param>
    /// <returns>False when the code is not currently issued.</returns>
    Task<bool> MarkReturnedAsync(
        string assetCode, long actorId, DateTimeOffset now, CancellationToken cancellationToken, string? condition = null);
}

/// <summary>Kinds stored in <c>shared_asset_ledger.asset_kind</c> that other modules rely on.</summary>
public static class AssetKinds
{
    public const string Equipment = "EQUIPMENT";

    /// <summary>A system account; the asset code is <c>SYSTEM:account</c>. Offboarding locks it instead of collecting it.</summary>
    public const string Account = "ACCOUNT";
}

/// <param name="HolderRef">Who holds the asset, for example <c>ONB_PERSON:501</c> until the new hire has an employee id.</param>
public sealed record AssetIssue(string HolderRef, string AssetKind, string AssetCode, long SourceTicketId, long IssuedBy, DateTimeOffset IssuedAt);

public sealed record IssuedAsset(string AssetKind, string AssetCode, long SourceTicketId);
