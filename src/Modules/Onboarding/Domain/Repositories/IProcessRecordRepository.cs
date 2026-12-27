namespace HRM.Onboarding.Domain.Repositories;

/// <summary>Records of a process saved on their own: library, AI suggestions, reminders.</summary>
internal interface IProcessRecordRepository
{
    void Add(Entity record);

    Task<IReadOnlyList<LibraryItem>> ListLibraryAsync(long processId, LibraryKind? kind, CancellationToken cancellationToken);
    Task<LibraryItem?> FindLibraryItemAsync(long processId, long itemId, CancellationToken cancellationToken);
    Task<bool> AreLibraryItemsAsync(long processId, IReadOnlyCollection<long> itemIds, CancellationToken cancellationToken);
    Task<AiSuggestion?> FindSuggestionAsync(long suggestionId, CancellationToken cancellationToken);
    Task<bool> WasRemindedAsync(string itemType, long itemId, DateTimeOffset dueAt, string milestone, CancellationToken cancellationToken);
}
