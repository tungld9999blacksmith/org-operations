using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.TicketManagement.Infrastructure.Persistence;

internal sealed class ExecutionTicketRepository(HrmDbContext db) : IExecutionTicketRepository
{
    private IQueryable<ExecutionTicket> Tickets => db.Set<ExecutionTicket>().AsSplitQuery().Include("_people").Include("_history");

    private static readonly TicketStatus[] Closed = [TicketStatus.Declined, TicketStatus.Done];

    public Task<ExecutionTicket?> FindAsync(long ticketId, CancellationToken cancellationToken) =>
        Tickets.FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);

    public async Task<IReadOnlyList<ExecutionTicket>> ListOpenBySourceAsync(
        string sourceModule, long sourceRef, CancellationToken cancellationToken) =>
        await Tickets
            .Where(t => t.SourceModule == sourceModule && t.SourceRef == sourceRef && !Closed.Contains(t.Status))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ExecutionTicket>> ListOpenByPersonAsync(
        IReadOnlyCollection<string> sourceModules, long processId, long personId, CancellationToken cancellationToken) =>
        await Tickets
            .Where(t => sourceModules.Contains(t.SourceModule) && t.ProcessId == processId && !Closed.Contains(t.Status)
                        && EF.Property<List<TicketPerson>>(t, "_people").Any(p => p.PersonId == personId))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TicketSummary>> ListSummariesAsync(
        IReadOnlyCollection<string>? sourceModules, long? processId, bool openOnly, CancellationToken cancellationToken) =>
        await (sourceModules is null
                ? db.Set<ExecutionTicket>()
                : db.Set<ExecutionTicket>().Where(t => sourceModules.Contains(t.SourceModule)))
            .AsNoTracking()
            .Where(t => (processId == null || t.ProcessId == processId) && (!openOnly || !Closed.Contains(t.Status)))
            .OrderBy(t => t.Id)
            .Select(t => new TicketSummary(
                t.Id, t.Code, t.Title, t.Status, t.Kind, t.SourceModule, t.SourceRef, t.ProcessId, t.ProcessName,
                t.AssigneeId, t.DepartmentId, t.AcceptDueAt, t.DueAt,
                t.Status == TicketStatus.Done ? t.ClosedAt : null,
                EF.Property<List<TicketPerson>>(t, "_people").Select(p => p.PersonId).ToList()))
            .ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<ExecutionTicket> Items, int Total)> SearchAsync(TicketSearch search, CancellationToken cancellationToken)
    {
        var now = search.Now;
        var soon = now + search.DueSoonWindow;
        var query = db.Set<ExecutionTicket>().Where(t =>
            search.AssigneeId != null ? t.AssigneeId == search.AssigneeId : t.DepartmentId == search.DepartmentId);

        // Same boundaries as TimeStatusCalculator.
        query = search.TimeStatus switch
        {
            TimeStatus.Overdue => query.Where(t => t.ClosedAt == null && t.DueAt < now),
            TimeStatus.DueSoon => query.Where(t => t.ClosedAt == null && t.DueAt >= now && t.DueAt <= soon),
            TimeStatus.OnTrack => query.Where(t => t.ClosedAt == null && t.DueAt > soon),
            TimeStatus.DoneOnTime => query.Where(t => t.ClosedAt != null && t.ClosedAt <= t.DueAt),
            TimeStatus.DoneLate => query.Where(t => t.ClosedAt != null && t.ClosedAt > t.DueAt),
            _ => query,
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .AsNoTracking()
            .AsSplitQuery()
            .Include("_people")
            .Include("_history")
            .OrderBy(t => t.ClosedAt != null)
            .ThenBy(t => t.DueAt)
            .ThenBy(t => t.Id)
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }

    public void Add(ExecutionTicket ticket) => db.Set<ExecutionTicket>().Add(ticket);

    public async Task<long> NextNumberAsync(CancellationToken cancellationToken) =>
        (await db.Database
            .SqlQueryRaw<long>($"SELECT nextval('{HrmDbContext.Schema}.{ExecutionTicketConfiguration.CodeSequence}') AS \"Value\"")
            .ToListAsync(cancellationToken))[0];
}
