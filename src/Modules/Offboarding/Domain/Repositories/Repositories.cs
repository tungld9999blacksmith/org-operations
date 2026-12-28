namespace HRM.Offboarding.Domain.Repositories;

internal interface IOffboardingRepository
{
    Task<OffboardingProcess?> FindAsync(long processId, CancellationToken cancellationToken);
    Task<OffboardingProcess?> FindByLeaverAsync(long leaverId, CancellationToken cancellationToken);
    Task<OffboardingProcess?> FindByStepAsync(long stepId, CancellationToken cancellationToken);
    Task<OffboardingProcess?> FindByOutcomeAsync(long outcomeId, CancellationToken cancellationToken);
    Task<OffboardingProcess?> FindByPrepTaskAsync(long prepTaskId, CancellationToken cancellationToken);

    /// <summary>The case that was created from an approved resignation request.</summary>
    Task<OffboardingProcess?> FindByResignationAsync(long resignationId, CancellationToken cancellationToken);

    /// <summary>The newest published case of an employee, also after it was closed.</summary>
    Task<OffboardingProcess?> FindPublishedByEmployeeAsync(long employeeId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OffboardingProcess>> ListByStepsAsync(IReadOnlyCollection<long> stepIds, CancellationToken cancellationToken);
    Task<IReadOnlyList<OffboardingProcess>> ListByLeaversAsync(IReadOnlyCollection<long> leaverIds, CancellationToken cancellationToken);

    /// <summary>
    /// Cases the background job looks at: running, awaiting settlement, closed with outstanding items, or closed while mail forwarding
    /// ends around <paramref name="today"/> or later.
    /// </summary>
    Task<IReadOnlyList<long>> ListWorkIdsAsync(DateOnly today, CancellationToken cancellationToken);
    Task<(IReadOnlyList<OffboardingProcess> Items, int Total)> SearchAsync(OffboardingSearch search, CancellationToken cancellationToken);

    /// <summary>Employees with an open case, and the code of that case.</summary>
    Task<IReadOnlyDictionary<long, string>> FindOpenCasesAsync(IReadOnlyCollection<long> employeeIds, CancellationToken cancellationToken);
    Task<int> CountByCodePrefixAsync(string prefix, CancellationToken cancellationToken);
    Task<IReadOnlyList<OffboardingTemplate>> ListTemplatesAsync(CancellationToken cancellationToken);
    void Add(OffboardingProcess process);
}

internal sealed record OffboardingSearch(
    OffboardingStatus? Status, TimeStatus? TimeStatus, DateTimeOffset Now, TimeSpan DueSoonWindow, int Page, int PageSize);

internal interface IResignationRepository
{
    Task<ResignationRequest?> FindAsync(long id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ResignationRequest>> ListAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken);

    /// <summary>A request that is pending, or approved and not withdrawn.</summary>
    Task<bool> HasOpenAsync(long employeeId, CancellationToken cancellationToken);
    void Add(ResignationRequest request);
}

/// <summary>Records of one leaver or one case, outside the aggregate.</summary>
internal interface IRecordRepository
{
    Task<T?> FindAsync<T>(long id, CancellationToken cancellationToken) where T : LeaverRecord;

    /// <summary>Records of the leavers, ordered by ID.</summary>
    Task<IReadOnlyList<T>> ListAsync<T>(IReadOnlyCollection<long> leaverIds, CancellationToken cancellationToken) where T : LeaverRecord;
    Task<IReadOnlyList<HandoverItem>> ListInboxAsync(long receiverId, CancellationToken cancellationToken);
    Task<IReadOnlyList<HandoverSession>> ListReceiverSessionsAsync(long receiverId, CancellationToken cancellationToken);
    Task<bool> AllFilesExistAsync(IReadOnlyCollection<long> fileIds, CancellationToken cancellationToken);
    Task<IReadOnlyList<ExitInterview>> ListExitInterviewsAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken);
    Task<(IReadOnlyList<CaseMessage> Items, int Total)> ListMessagesAsync(
        long processId, MessageChannel? channel, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>The newest progress of each task.</summary>
    Task<IReadOnlyDictionary<string, TaskProgressEntry>> LatestProgressAsync(long processId, CancellationToken cancellationToken);
    Task<IReadOnlyList<LibraryItem>> ListLibraryAsync(long processId, LibraryKind kind, CancellationToken cancellationToken);
    Task<bool> WasRemindedAsync(string itemType, long itemId, DateTimeOffset dueAt, string milestone, CancellationToken cancellationToken);
    void Add(Entity record);
}
