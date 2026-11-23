using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>Cài đặt <see cref="IProcessRepository"/> bằng EF Core trên <see cref="HrmDbContext"/> dùng chung (ADR-013).</summary>
internal sealed class ProcessRepository(HrmDbContext db) : IProcessRepository
{
    public Task<OnboardingProcess?> FindAsync(long processId, CancellationToken cancellationToken) =>
        LoadAggregate()
            .FirstOrDefaultAsync(p => p.Id == processId, cancellationToken);

    public async Task<OnboardingProcess?> FindByPrepTaskAsync(long prepTaskId, CancellationToken cancellationToken)
    {
        var processId = await db.Set<PrepTask>()
            .Where(t => t.Id == prepTaskId)
            .Select(t => (long?)t.ProcessId)
            .FirstOrDefaultAsync(cancellationToken);

        return processId is null ? null : await FindAsync(processId.Value, cancellationToken);
    }

    public async Task AddAsync(OnboardingProcess process, CancellationToken cancellationToken) =>
        await db.Set<OnboardingProcess>().AddAsync(process, cancellationToken);

    public async Task<ProcessListPage> ListAsync(ProcessListQuery query, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var processes = db.Set<OnboardingProcess>().AsNoTracking();

        if (query.Status is { } status)
        {
            processes = processes.Where(p => p.Status == status);
        }

        if (query.OverdueOnly)
        {
            var withOverdueSteps = db.Set<ProcessStep>()
                .Where(s => s.DeletedAt == null && s.DueAt < now)
                .Select(s => s.ProcessId);
            processes = processes.Where(p => withOverdueSteps.Contains(p.Id));
        }

        var total = await processes.CountAsync(cancellationToken);

        var items = await processes
            .OrderByDescending(p => p.UpdatedAt)
            .ThenByDescending(p => p.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new ProcessListItem(
                p.Id,
                p.Code,
                p.Name,
                p.Type,
                p.StartDate,
                p.Status,
                db.Set<ProcessPerson>().Count(x => x.ProcessId == p.Id && x.Status == PersonStatus.Active),
                db.Set<ProcessStep>().Count(x => x.ProcessId == p.Id && x.DeletedAt == null),
                db.Set<ProcessStep>().Count(x => x.ProcessId == p.Id && x.DeletedAt == null && x.DueAt < now),
                p.UpdatedAt))
            .ToListAsync(cancellationToken);

        return new ProcessListPage(items, total);
    }

    public Task<int> CountByCodePrefixAsync(string prefix, CancellationToken cancellationToken) =>
        db.Set<OnboardingProcess>().CountAsync(p => p.Code.StartsWith(prefix), cancellationToken);

    public async Task<IReadOnlyList<OpenCaseConflict>> FindOpenCaseConflictsAsync(
        IReadOnlyCollection<string> emails, long excludeProcessId, CancellationToken cancellationToken)
    {
        if (emails.Count == 0)
        {
            return [];
        }

        var normalized = emails.Select(e => e.Trim().ToLowerInvariant()).Distinct().ToList();

        return await (
                from c in db.Set<OnboardingCase>().AsNoTracking()
                join person in db.Set<ProcessPerson>().AsNoTracking() on c.ProcessPersonId equals person.Id
                join process in db.Set<OnboardingProcess>().AsNoTracking() on c.ProcessId equals process.Id
                where c.ProcessId != excludeProcessId
                      && c.Status == CaseStatus.Preparing
                      && person.Email != null
                      && normalized.Contains(person.Email)
                select new OpenCaseConflict(person.Email!, process.Code))
            .ToListAsync(cancellationToken);
    }

    /// <summary>Tải aggregate đầy đủ bằng tách truy vấn (AsSplitQuery) để tránh bùng nổ tích Đề các.</summary>
    private IQueryable<OnboardingProcess> LoadAggregate() =>
        db.Set<OnboardingProcess>()
            .AsSplitQuery()
            .Include("_people")
            .Include("_steps")
            .Include("_steps._variants")
            .Include("_prepTasks")
            .Include("_cases");
}
