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
            .Include("_steps._outcomes")
            .Include("_steps._outcomes._acknowledgements")
            .Include("_prepTasks")
            .Include("_prepTasks._notes")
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

    public Task<OnboardingProcess?> FindByStepAsync(long stepId, CancellationToken cancellationToken) =>
        FindByAsync(Db.Set<ProcessStep>().Where(s => s.Id == stepId).Select(s => (long?)s.ProcessId), cancellationToken);

    public Task<OnboardingProcess?> FindByOutcomeAsync(long outcomeId, CancellationToken cancellationToken) =>
        FindByAsync(Db.Set<ProcessStep>()
            .Where(s => EF.Property<List<StepOutcome>>(s, "_outcomes").Any(o => o.Id == outcomeId))
            .Select(s => (long?)s.ProcessId), cancellationToken);

    public Task<OnboardingProcess?> FindByCaseAsync(long caseId, CancellationToken cancellationToken) =>
        FindByAsync(Db.Set<OnboardingCase>().Where(c => c.Id == caseId).Select(c => (long?)c.ProcessId), cancellationToken);

    public Task<OnboardingProcess?> FindByPortalUserAsync(long portalUserId, CancellationToken cancellationToken) =>
        FindByAsync(Db.Set<OnboardingCase>().Where(c => c.PortalUserId == portalUserId).Select(c => (long?)c.ProcessId), cancellationToken);

    public async Task<IReadOnlyList<OnboardingProcess>> ListByStepsAsync(IReadOnlyCollection<long> stepIds, CancellationToken cancellationToken)
    {
        var ids = Db.Set<ProcessStep>().Where(s => stepIds.Contains(s.Id)).Select(s => s.ProcessId);
        return await Query().Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OnboardingProcess>> ListByCasesAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken)
    {
        var ids = Db.Set<OnboardingCase>().Where(c => caseIds.Contains(c.Id)).Select(c => c.ProcessId);
        return await Query().Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OnboardingProcess>> ListRunningAsync(CancellationToken cancellationToken) =>
        await Query().Where(p => p.Status == ProcessStatus.Running).OrderBy(p => p.StartDate).ThenBy(p => p.Id).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProbationReview>> ListProbationReviewsAsync(DateOnly today, CancellationToken cancellationToken) =>
        await (
                from c in Db.Set<OnboardingCase>().AsNoTracking()
                join person in Db.Set<ProcessPerson>().AsNoTracking() on c.ProcessPersonId equals person.Id
                where c.Status == CaseStatus.Closed && c.ProbationReviewDate <= today && c.ProbationEndDate >= today
                select new ProbationReview(c.Id, person.FullName, person.ManagerId, c.ProbationEndDate!.Value))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<long>> NextPortalUserIdsAsync(int count, CancellationToken cancellationToken) =>
        await Db.Database
            .SqlQueryRaw<long>(
                $"SELECT nextval('{HrmDbContext.Schema}.{OnboardingCaseConfiguration.PortalUserSequence}') AS \"Value\" FROM generate_series(1, {{0}})", count)
            .ToListAsync(cancellationToken);

    private async Task<OnboardingProcess?> FindByAsync(IQueryable<long?> processId, CancellationToken cancellationToken) =>
        await processId.FirstOrDefaultAsync(cancellationToken) is { } id ? await GetByIdAsync(id, cancellationToken) : null;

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
                .Where(s => s.DeletedAt == null && s.IsTracked && s.CompletedAt == null && s.DueAt < now)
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
                Db.Set<ProcessStep>().Count(x => x.ProcessId == p.Id && x.DeletedAt == null && x.IsTracked && x.CompletedAt == null && x.DueAt < now),
                Db.Set<ProcessStep>().Count(x => x.ProcessId == p.Id && x.DeletedAt == null
                    && (x.OwnerStatus == StepOwnerStatus.Accepted || x.OwnerStatus == StepOwnerStatus.DeptAssigned)),
                Db.Set<ProcessStep>().Count(x => x.ProcessId == p.Id && x.DeletedAt == null && x.OwnerStatus != StepOwnerStatus.None),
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
                      && c.Status != CaseStatus.Closed && c.Status != CaseStatus.Cancelled
                      && person.Email != null
                      && normalized.Contains(person.Email)
                select new OpenCaseConflict(person.Email!, process.Code))
            .ToListAsync(cancellationToken);
    }
}
