namespace HRM.Onboarding.Domain.Repositories;

/// <summary>
/// Access port for the <see cref="OnboardingProcess"/> aggregate (ADR-023: the interface lives in Domain, the implementation in Infrastructure).
/// Handlers use only this port, never EF Core.
/// </summary>
internal interface IProcessRepository
{
    Task<OnboardingProcess?> FindByStepAsync(long stepId, CancellationToken cancellationToken);

    Task<OnboardingProcess?> FindByOutcomeAsync(long outcomeId, CancellationToken cancellationToken);

    Task<OnboardingProcess?> FindByCaseAsync(long caseId, CancellationToken cancellationToken);

    Task<OnboardingProcess?> FindByPortalUserAsync(long portalUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<OnboardingProcess>> ListByStepsAsync(IReadOnlyCollection<long> stepIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<OnboardingProcess>> ListByCasesAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<OnboardingProcess>> ListRunningAsync(CancellationToken cancellationToken);

    /// <summary>Closed cases whose probation review is due and whose probation has not ended yet.</summary>
    Task<IReadOnlyList<ProbationReview>> ListProbationReviewsAsync(DateOnly today, CancellationToken cancellationToken);

    /// <summary>Allocates temporary portal user IDs (see <see cref="OnboardingCase.PortalUserId"/>).</summary>
    Task<IReadOnlyList<long>> NextPortalUserIdsAsync(int count, CancellationToken cancellationToken);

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
    int AcceptedTickets,
    int TotalTickets,
    DateTimeOffset UpdatedAt);

internal sealed record ProcessListPage(IReadOnlyList<ProcessListItem> Items, int TotalItems);

internal sealed record OpenCaseConflict(string Email, string ProcessCode);

internal sealed record ProbationReview(long CaseId, string Name, long? ManagerId, DateOnly ProbationEnd);
