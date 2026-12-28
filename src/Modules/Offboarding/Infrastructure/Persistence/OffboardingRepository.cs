using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Offboarding.Infrastructure.Persistence;

internal sealed class OffboardingRepository(HrmDbContext db) : IOffboardingRepository
{
    /// <summary>Always the whole aggregate, in separate queries to avoid a Cartesian explosion.</summary>
    private IQueryable<OffboardingProcess> Processes => db.Set<OffboardingProcess>()
        .AsSplitQuery()
        .Include("_leavers")
        .Include("_steps")
        .Include("_steps._outcomes")
        .Include("_prepTasks");

    public Task<OffboardingProcess?> FindAsync(long processId, CancellationToken cancellationToken) =>
        Processes.FirstOrDefaultAsync(p => p.Id == processId, cancellationToken);

    public Task<OffboardingProcess?> FindByLeaverAsync(long leaverId, CancellationToken cancellationToken) =>
        FindByAsync(db.Set<Leaver>().Where(l => l.Id == leaverId).Select(l => l.ProcessId), cancellationToken);

    public Task<OffboardingProcess?> FindByStepAsync(long stepId, CancellationToken cancellationToken) =>
        FindByAsync(db.Set<OffboardingStep>().Where(s => s.Id == stepId).Select(s => s.ProcessId), cancellationToken);

    public Task<OffboardingProcess?> FindByOutcomeAsync(long outcomeId, CancellationToken cancellationToken) =>
        FindByAsync(db.Set<OffboardingStep>()
            .Where(s => EF.Property<List<OffboardingOutcome>>(s, "_outcomes").Any(o => o.Id == outcomeId))
            .Select(s => s.ProcessId), cancellationToken);

    public Task<OffboardingProcess?> FindByPrepTaskAsync(long prepTaskId, CancellationToken cancellationToken) =>
        FindByAsync(db.Set<OffboardingPrepTask>().Where(t => t.Id == prepTaskId).Select(t => t.ProcessId), cancellationToken);

    public Task<OffboardingProcess?> FindByResignationAsync(long resignationId, CancellationToken cancellationToken) =>
        FindByAsync(db.Set<Leaver>()
            .Where(l => l.ResignationId == resignationId && l.Status != LeaverStatus.Removed)
            .Select(l => l.ProcessId), cancellationToken);

    public Task<OffboardingProcess?> FindPublishedByEmployeeAsync(long employeeId, CancellationToken cancellationToken) =>
        FindByAsync(
            from leaver in db.Set<Leaver>()
            join process in db.Set<OffboardingProcess>() on leaver.ProcessId equals process.Id
            where leaver.EmployeeId == employeeId && leaver.Status != LeaverStatus.Removed && process.PublishedAt != null
            orderby process.Id descending
            select process.Id, cancellationToken);

    public async Task<IReadOnlyList<OffboardingProcess>> ListByStepsAsync(IReadOnlyCollection<long> stepIds, CancellationToken cancellationToken)
    {
        var ids = db.Set<OffboardingStep>().Where(s => stepIds.Contains(s.Id)).Select(s => s.ProcessId);
        return await Processes.Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OffboardingProcess>> ListByLeaversAsync(IReadOnlyCollection<long> leaverIds, CancellationToken cancellationToken)
    {
        var ids = db.Set<Leaver>().Where(l => leaverIds.Contains(l.Id)).Select(l => l.ProcessId);
        return await Processes.Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<long>> ListWorkIdsAsync(DateOnly today, CancellationToken cancellationToken)
    {
        // A week of margin, so that a stopped server still reports the end of forwarding.
        var since = today.AddDays(-7);
        var forwarding =
            from access in db.Set<AccessRevocation>()
            join leaver in db.Set<Leaver>() on access.LeaverId equals leaver.Id
            where access.ForwardingUntil >= since
            select leaver.ProcessId;
        return await db.Set<OffboardingProcess>()
            .Where(p => p.Status == OffboardingStatus.Running || p.Status == OffboardingStatus.AwaitingSettlement
                        || p.Status == OffboardingStatus.ClosedWithOutstanding
                        || (p.Status == OffboardingStatus.Closed && forwarding.Contains(p.Id)))
            .OrderBy(p => p.Id)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<OffboardingProcess> Items, int Total)> SearchAsync(
        OffboardingSearch search, CancellationToken cancellationToken)
    {
        var now = search.Now;
        var soon = now + search.DueSoonWindow;
        var query = db.Set<OffboardingProcess>().AsNoTracking();
        if (search.Status is { } status)
        {
            query = query.Where(p => p.Status == status);
        }

        // Same boundaries as TimeStatusCalculator. A case is as late as its latest step.
        var tracked = db.Set<OffboardingStep>().Where(s => s.DeletedAt == null && s.IsTracked);
        var open = tracked.Where(s => s.CompletedAt == null);
        query = search.TimeStatus switch
        {
            TimeStatus.Overdue => query.Where(p => open.Any(s => s.ProcessId == p.Id && s.DueAt < now)),
            TimeStatus.DueSoon => query.Where(p => open.Any(s => s.ProcessId == p.Id && s.DueAt >= now && s.DueAt <= soon)
                                                   && !open.Any(s => s.ProcessId == p.Id && s.DueAt < now)),
            TimeStatus.OnTrack => query.Where(p => open.Any(s => s.ProcessId == p.Id) && !open.Any(s => s.ProcessId == p.Id && s.DueAt <= soon)),
            TimeStatus.DoneOnTime => query.Where(p => tracked.Any(s => s.ProcessId == p.Id) && !open.Any(s => s.ProcessId == p.Id)
                                                      && !tracked.Any(s => s.ProcessId == p.Id && s.CompletedAt > s.DueAt)),
            TimeStatus.DoneLate => query.Where(p => !open.Any(s => s.ProcessId == p.Id)
                                                    && tracked.Any(s => s.ProcessId == p.Id && s.CompletedAt > s.DueAt)),
            _ => query,
        };

        var total = await query.CountAsync(cancellationToken);
        var ids = await query
            .OrderBy(p => p.LastWorkingDay)
            .ThenBy(p => p.Id)
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);
        var items = await Processes.AsNoTracking().Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);
        return (items.OrderBy(p => ids.IndexOf(p.Id)).ToList(), total);
    }

    public async Task<IReadOnlyDictionary<long, string>> FindOpenCasesAsync(
        IReadOnlyCollection<long> employeeIds, CancellationToken cancellationToken) =>
        await (
                from leaver in db.Set<Leaver>()
                join process in db.Set<OffboardingProcess>() on leaver.ProcessId equals process.Id
                where leaver.Status == LeaverStatus.Active && employeeIds.Contains(leaver.EmployeeId)
                select new { leaver.EmployeeId, process.Code })
            .ToDictionaryAsync(x => x.EmployeeId, x => x.Code, cancellationToken);

    public Task<int> CountByCodePrefixAsync(string prefix, CancellationToken cancellationToken) =>
        db.Set<OffboardingProcess>().CountAsync(p => p.Code.StartsWith(prefix), cancellationToken);

    public async Task<IReadOnlyList<OffboardingTemplate>> ListTemplatesAsync(CancellationToken cancellationToken) =>
        await db.Set<OffboardingTemplate>().AsNoTracking().Include("_steps").OrderBy(t => t.Id).ToListAsync(cancellationToken);

    public void Add(OffboardingProcess process) => db.Set<OffboardingProcess>().Add(process);

    private async Task<OffboardingProcess?> FindByAsync(IQueryable<long> processIds, CancellationToken cancellationToken)
    {
        var ids = await processIds.Take(1).ToListAsync(cancellationToken);
        return ids.Count == 0 ? null : await FindAsync(ids[0], cancellationToken);
    }
}
