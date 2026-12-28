using HRM.Onboarding.Interfaces;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal sealed class OnboardingPeople(HrmDbContext db) : IOnboardingPeople
{
    public async Task<ILookup<string, long>> FindIdsByEmailAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken)
    {
        var wanted = emails.Select(e => e.Trim().ToLowerInvariant()).Distinct().ToList();
        var found = await db.Set<ProcessPerson>().AsNoTracking()
            .Where(p => p.Email != null && wanted.Contains(p.Email))
            .Select(p => new { p.Email, p.Id })
            .ToListAsync(cancellationToken);
        return found.ToLookup(p => p.Email!, p => p.Id);
    }
}
