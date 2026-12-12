using HRM.Common.Filtering;
using HRM.Common.Sorting;
using HRM.Common.Specifications;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Persistence;
using HRM.Platform.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>
/// Implements <see cref="IProcessRepository"/> on <see cref="SqlRepository{TEntity,TId}"/> and the shared <see cref="HrmDbContext"/> (ADR-013).
/// Reads by id, counts and inserts use the shared base; the list with counts and the duplicate case check are custom queries.
/// </summary>
internal sealed class ProcessRepository(HrmDbContext db) : SqlRepository<OnboardingProcess, long>(db), IProcessRepository
{
    private static readonly IReadOnlyList<SortField> ListOrder = [SortField.Desc("UpdatedAt"), SortField.Desc("Id")];

    /// <summary>Every aggregate read loads the full aggregate (people, steps, values, preparation tasks, cases), split into separate queries to avoid a Cartesian explosion.</summary>
    protected override IQueryable<OnboardingProcess> Query() =>
        Set
            .AsSplitQuery()
            .Include("_people")
            .Include("_steps")
            .Include("_steps._variants")
            .Include("_prepTasks")
            .Include("_cases");

    public Task<OnboardingProcess?> FindAsync(long processId, CancellationToken cancellationToken) =>
        GetByIdAsync(processId, cancellationToken);

    public async Task<OnboardingProcess?> FindByPrepTaskAsync(long prepTaskId, CancellationToken cancellationToken)
    {
        var processId = await Db.Set<PrepTask>()
            .Where(t => t.Id == prepTaskId)
            .Select(t => (long?)t.ProcessId)
            .FirstOrDefaultAsync(cancellationToken);

        return processId is null ? null : await GetByIdAsync(processId.Value, cancellationToken);
    }

    Task IProcessRepository.AddAsync(OnboardingProcess process, CancellationToken cancellationToken) =>
        AddAsync(process, cancellationToken);

    public async Task<ProcessListPage> ListAsync(ProcessListQuery query, DateTimeOffset now, CancellationToken cancellationToken)
    {
        // The list projects columns and counts only, without loading aggregates: it starts from Set, not Query().
        IReadOnlyList<FilterCondition> filters = query.Status is { } status ? [Filter.Eq(nameof(OnboardingProcess.Status), status)] : [];
        var processes = ApplyFilters(Set.AsNoTracking(), filters);

        if (query.OverdueOnly)
        {
            var withOverdueSteps = Db.Set<ProcessStep>()
                .Where(s => s.DeletedAt == null && s.DueAt < now)
                .Select(s => s.ProcessId);
            processes = processes.Where(p => withOverdueSteps.Contains(p.Id));
        }

        var total = await processes.CountAsync(cancellationToken);

        var items = await ApplyOrder(processes, ResolveSort(ListOrder), reverse: false)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new ProcessListItem(
                p.Id,
                p.Code,
                p.Name,
                p.Type,
                p.StartDate,
                p.Status,
                Db.Set<ProcessPerson>().Count(x => x.ProcessId == p.Id && x.Status == PersonStatus.Active),
                Db.Set<ProcessStep>().Count(x => x.ProcessId == p.Id && x.DeletedAt == null),
                Db.Set<ProcessStep>().Count(x => x.ProcessId == p.Id && x.DeletedAt == null && x.DueAt < now),
                p.UpdatedAt))
            .ToListAsync(cancellationToken);

        return new ProcessListPage(items, total);
    }

    public Task<int> CountByCodePrefixAsync(string prefix, CancellationToken cancellationToken) =>
        CountAsync(Specification<OnboardingProcess>.Create(p => p.Code.StartsWith(prefix)), cancellationToken);

    public async Task<IReadOnlyList<OpenCaseConflict>> FindOpenCaseConflictsAsync(
        IReadOnlyCollection<string> emails, long excludeProcessId, CancellationToken cancellationToken)
    {
        if (emails.Count == 0)
        {
            return [];
        }

        var normalized = emails.Select(e => e.Trim().ToLowerInvariant()).Distinct().ToList();

        return await (
                from c in Db.Set<OnboardingCase>().AsNoTracking()
                join person in Db.Set<ProcessPerson>().AsNoTracking() on c.ProcessPersonId equals person.Id
                join process in Set.AsNoTracking() on c.ProcessId equals process.Id
                where c.ProcessId != excludeProcessId
                      && c.Status == CaseStatus.Preparing
                      && person.Email != null
                      && normalized.Contains(person.Email)
                select new OpenCaseConflict(person.Email!, process.Code))
            .ToListAsync(cancellationToken);
    }
}
