using HRM.Assets.Domain;
using HRM.Assets.Interfaces;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assets.Infrastructure;

internal sealed class AssetLedger(HrmDbContext db) : IAssetLedger
{
    private IQueryable<AssetLedgerEntry> Open => db.Set<AssetLedgerEntry>().Where(a => a.ReturnedAt == null);

    public async Task<IReadOnlySet<string>> FindInUseAsync(IReadOnlyCollection<string> assetCodes, CancellationToken cancellationToken) =>
        await Open.Where(a => assetCodes.Contains(a.AssetCode)).Select(a => a.AssetCode).ToHashSetAsync(cancellationToken);

    public void Record(AssetIssue issue) => db.Set<AssetLedgerEntry>().Add(new AssetLedgerEntry(issue));

    public async Task<IReadOnlyList<IssuedAsset>> GetOpenAsync(string holderRef, CancellationToken cancellationToken) =>
        await Open.Where(a => a.HolderRef == holderRef)
            .OrderBy(a => a.Id)
            .Select(a => new IssuedAsset(a.AssetKind, a.AssetCode, a.SourceTicketId))
            .ToListAsync(cancellationToken);

    public async Task<bool> MarkReturnedAsync(
        string assetCode, long actorId, DateTimeOffset now, CancellationToken cancellationToken, string? condition = null)
    {
        var entry = await Open.FirstOrDefaultAsync(a => a.AssetCode == assetCode, cancellationToken);
        entry?.MarkReturned(actorId, now, condition);
        return entry is not null;
    }
}
