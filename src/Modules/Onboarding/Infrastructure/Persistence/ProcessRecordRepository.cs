using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal sealed class ProcessRecordRepository(HrmDbContext db) : IProcessRecordRepository
{
    public void Add(Entity record) => db.Add(record);

    public async Task<IReadOnlyList<LibraryItem>> ListLibraryAsync(long processId, LibraryKind? kind, CancellationToken cancellationToken) =>
        await db.Set<LibraryItem>().AsNoTracking()
            .Where(i => i.ProcessId == processId && (kind == null || i.Kind == kind))
            .OrderByDescending(i => i.Id)
            .ToListAsync(cancellationToken);

    public Task<LibraryItem?> FindLibraryItemAsync(long processId, long itemId, CancellationToken cancellationToken) =>
        db.Set<LibraryItem>().AsNoTracking().FirstOrDefaultAsync(i => i.Id == itemId && i.ProcessId == processId, cancellationToken);

    public async Task<bool> AreLibraryItemsAsync(long processId, IReadOnlyCollection<long> itemIds, CancellationToken cancellationToken) =>
        itemIds.Count == 0
        || await db.Set<LibraryItem>().CountAsync(i => i.ProcessId == processId && itemIds.Contains(i.Id), cancellationToken) == itemIds.Distinct().Count();

    public Task<AiSuggestion?> FindSuggestionAsync(long suggestionId, CancellationToken cancellationToken) =>
        db.Set<AiSuggestion>().FirstOrDefaultAsync(s => s.Id == suggestionId, cancellationToken);

    public Task<bool> WasRemindedAsync(string itemType, long itemId, DateTimeOffset dueAt, string milestone, CancellationToken cancellationToken) =>
        db.Set<ReminderLogEntry>().AnyAsync(
            r => r.ItemType == itemType && r.ItemId == itemId && r.DueAt == dueAt && r.Milestone == milestone, cancellationToken);
}
