namespace HRM.Onboarding.Domain.Repositories;

/// <summary>
/// Access port for the <see cref="OnboardingProcess"/> aggregate (ADR-023: the interface lives in Domain, the implementation in Infrastructure).
/// Handlers use only this port, never EF Core.
/// </summary>
internal interface IProcessRepository
{
    /// <summary>Loads the full aggregate (people, steps, values, preparation tasks, cases) for editing. <c>null</c> if not found.</summary>
    Task<OnboardingProcess?> FindAsync(long processId, CancellationToken cancellationToken);

    /// <summary>Loads the process that contains a preparation task, used by <c>updatePrepTask</c> (which only has <c>prepTaskId</c>).</summary>
    Task<OnboardingProcess?> FindByPrepTaskAsync(long prepTaskId, CancellationToken cancellationToken);

    Task AddAsync(OnboardingProcess process, CancellationToken cancellationToken);

    /// <summary>List of processes with counts (aggregates are not loaded). Paged by <see cref="ProcessListQuery"/>.</summary>
    Task<ProcessListPage> ListAsync(ProcessListQuery query, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Number of processes whose code starts with <paramref name="prefix"/>, used to generate <c>PRC-yymm-nnn</c> codes.</summary>
    Task<int> CountByCodePrefixAsync(string prefix, CancellationToken cancellationToken);

    /// <summary>Emails (case-insensitive) that have an open case in another process (BR-ONB-01).</summary>
    Task<IReadOnlyList<OpenCaseConflict>> FindOpenCaseConflictsAsync(
        IReadOnlyCollection<string> emails, long excludeProcessId, CancellationToken cancellationToken);
}

internal sealed record ProcessListQuery(
    ProcessStatus? Status,
    bool OverdueOnly,
    int Page,
    int PageSize);

internal sealed record ProcessListItem(
    long Id,
    string Code,
    string Name,
    ProcessType Type,
    DateOnly StartDate,
    ProcessStatus Status,
    int PeopleCount,
    int StepCount,
    int OverdueSteps,
    DateTimeOffset UpdatedAt);

internal sealed record ProcessListPage(IReadOnlyList<ProcessListItem> Items, int TotalItems);

internal sealed record OpenCaseConflict(string Email, string ProcessCode);
