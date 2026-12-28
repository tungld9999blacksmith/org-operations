using HRM.Assets.Interfaces;
using HRM.Onboarding.Interfaces;

namespace HRM.Offboarding.Common;

/// <summary>
/// Turns every asset the leaver still holds into a return item, and every account into a lock (BR-OFB-05, BR-OFB-06). Assets issued
/// during onboarding are held under the onboarding person, so both holders are read.
/// </summary>
internal sealed class RecoveryPlanner(
    IAssetLedger ledger, IOnboardingPeople onboarding, Departments departments, IRecordRepository records, OffboardingSchedule schedule)
{
    public async Task<IReadOnlyList<IssuedAsset>> OpenAssetsAsync(long employeeId, string? email, CancellationToken cancellationToken)
    {
        var holders = new List<string> { AssetHolder.Employee(employeeId) };
        if (email is not null)
        {
            var people = await onboarding.FindIdsByEmailAsync([email], cancellationToken);
            holders.AddRange(people.SelectMany(p => p).Select(AssetHolder.OnboardingPerson));
        }

        var assets = new List<IssuedAsset>();
        foreach (var holder in holders)
        {
            assets.AddRange(await ledger.GetOpenAsync(holder, cancellationToken));
        }

        return assets;
    }

    /// <summary>Adds the records of new leavers. They are saved with the case.</summary>
    /// <returns>Null, or the department that is missing.</returns>
    public async Task<Error?> AddAsync(OffboardingProcess process, IReadOnlyList<Leaver> leavers, CancellationToken cancellationToken)
    {
        var due = schedule.Due(process.LastWorkingDay, 0);
        var lockAt = schedule.LockAt(process.LastWorkingDay);
        foreach (var leaver in leavers)
        {
            records.Add(new AccessRevocation(leaver, AccessRevocation.CompanyAccount, null, null, lockAt));
            records.Add(new AccessRevocation(leaver, AccessRevocation.EmailSystem, leaver.Email, null, lockAt));
            foreach (var asset in await OpenAssetsAsync(leaver.EmployeeId, leaver.Email, cancellationToken))
            {
                if (asset.AssetKind == AssetKinds.Account)
                {
                    var parts = asset.AssetCode.Split(':', 2);
                    records.Add(new AccessRevocation(leaver, parts[0], parts.Length > 1 ? parts[1] : null, asset.AssetCode, lockAt));
                    continue;
                }

                var code = departments.ReturnCode(asset.AssetKind);
                if (await departments.FindAsync(code, cancellationToken) is not { } department)
                {
                    return Departments.Missing(code);
                }

                records.Add(new ReturnItem(leaver, asset.AssetKind, asset.AssetCode, department.Id, due));
            }
        }

        return null;
    }
}
