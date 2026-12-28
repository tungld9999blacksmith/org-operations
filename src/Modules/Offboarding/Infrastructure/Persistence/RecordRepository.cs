using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Offboarding.Infrastructure.Persistence;

internal sealed class RecordRepository(HrmDbContext db) : IRecordRepository
{
    public Task<T?> FindAsync<T>(long id, CancellationToken cancellationToken) where T : LeaverRecord =>
        Records<T>().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<T>> ListAsync<T>(IReadOnlyCollection<long> leaverIds, CancellationToken cancellationToken) where T : LeaverRecord =>
        await Records<T>().Where(r => leaverIds.Contains(r.LeaverId)).OrderBy(r => r.Id).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<HandoverItem>> ListInboxAsync(long receiverId, CancellationToken cancellationToken) =>
        await db.Set<HandoverItem>().AsNoTracking()
            .Where(i => i.ReceiverId == receiverId && i.Status != HandoverStatus.Draft)
            .OrderBy(i => i.DueAt).ThenBy(i => i.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<HandoverSession>> ListReceiverSessionsAsync(long receiverId, CancellationToken cancellationToken) =>
        await db.Set<HandoverSession>().AsNoTracking()
            .Where(s => s.ReceiverId == receiverId)
            .OrderBy(s => s.StartAt)
            .ToListAsync(cancellationToken);

    public async Task<bool> AllFilesExistAsync(IReadOnlyCollection<long> fileIds, CancellationToken cancellationToken)
    {
        var ids = fileIds.Distinct().ToList();
        return ids.Count == 0 || await db.Set<StoredFileRecord>().CountAsync(f => ids.Contains(f.Id), cancellationToken) == ids.Count;
    }

    public async Task<IReadOnlyList<ExitInterview>> ListExitInterviewsAsync(
        DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken) =>
        await db.Set<ExitInterview>().AsNoTracking()
            .Where(e => e.Result == ExitInterviewResult.Done && e.RecordedAt >= from && e.RecordedAt < to)
            .ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<CaseMessage> Items, int Total)> ListMessagesAsync(
        long processId, MessageChannel? channel, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Set<CaseMessage>().AsNoTracking().Where(m => m.ProcessId == processId && (channel == null || m.Channel == channel));
        return (
            await query.OrderByDescending(m => m.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken),
            await query.CountAsync(cancellationToken));
    }

    public async Task<IReadOnlyDictionary<string, TaskProgressEntry>> LatestProgressAsync(long processId, CancellationToken cancellationToken)
    {
        var latest = db.Set<TaskProgressEntry>().Where(p => p.ProcessId == processId).GroupBy(p => p.TaskCode).Select(g => g.Max(p => p.Id));
        return await db.Set<TaskProgressEntry>().AsNoTracking()
            .Where(p => latest.Contains(p.Id))
            .ToDictionaryAsync(p => p.TaskCode, cancellationToken);
    }

    public async Task<IReadOnlyList<LibraryItem>> ListLibraryAsync(long processId, LibraryKind kind, CancellationToken cancellationToken) =>
        await db.Set<LibraryItem>().AsNoTracking()
            .Where(i => i.ProcessId == processId && i.Kind == kind)
            .OrderByDescending(i => i.Id)
            .ToListAsync(cancellationToken);

    public Task<bool> WasRemindedAsync(
        string itemType, long itemId, DateTimeOffset dueAt, string milestone, CancellationToken cancellationToken) =>
        db.Set<ReminderEntry>().AnyAsync(
            r => r.ItemType == itemType && r.ItemId == itemId && r.DueAt == dueAt && r.Milestone == milestone, cancellationToken);

    public void Add(Entity record) => db.Add(record);

    /// <summary>Tracked: handlers change the records they load.</summary>
    private IQueryable<T> Records<T>() where T : LeaverRecord
    {
        IQueryable<T> query = db.Set<T>();
        return typeof(T) == typeof(HandoverItem) ? query.Include("_events")
            : typeof(T) == typeof(SettlementInput) ? query.Include("_lines")
            : query;
    }
}
