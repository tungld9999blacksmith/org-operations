using HRM.Common.Filtering;
using HRM.Common.Repositories;

namespace HRM.UnitTests.Common;

internal enum TestTicketStatus
{
    Draft,
    Pending,
    Approved,
    Rejected,
}

/// <summary>Plain test entity for the generic data-access tests (leave / OT tickets).</summary>
internal sealed class TestTicket
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }
    public TestTicketStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Guid ExternalId { get; set; }
    public int Priority { get; set; }
}

/// <summary><see cref="GenericRepository{TEntity,TId}"/> over an in-memory list, to test the query logic without a database.</summary>
internal sealed class InMemoryTicketRepository(List<TestTicket> rows) : GenericRepository<TestTicket, long>
{
    private static readonly IEntityFieldMap FieldMap = new ReflectionEntityFieldMap<TestTicket>("Id");

    protected override IEntityFieldMap Fields => FieldMap;

    protected override int MaxPageSize => 50;

    protected override IQueryable<TestTicket> Query() => rows.AsQueryable();

    protected override Task<List<TestTicket>> ToListAsync(IQueryable<TestTicket> query, CancellationToken cancellationToken) =>
        Task.FromResult(query.ToList());

    protected override Task<TestTicket?> FirstOrDefaultAsync(IQueryable<TestTicket> query, CancellationToken cancellationToken) =>
        Task.FromResult(query.FirstOrDefault());

    protected override Task<int> CountAsync(IQueryable<TestTicket> query, CancellationToken cancellationToken) =>
        Task.FromResult(query.Count());

    protected override Task<bool> AnyAsync(IQueryable<TestTicket> query, CancellationToken cancellationToken) =>
        Task.FromResult(query.Any());

    protected override Task AddCoreAsync(TestTicket entity, CancellationToken cancellationToken)
    {
        rows.Add(entity);
        return Task.CompletedTask;
    }

    protected override void RemoveCore(TestTicket entity) => rows.Remove(entity);
}

internal static class TestTickets
{
    public static readonly DateTimeOffset Base = new(2026, 11, 2, 8, 0, 0, TimeSpan.FromHours(7));

    /// <summary>25 tickets; CreatedAt repeats every 5 rows so sort ties must be broken by Id.</summary>
    public static List<TestTicket> Create() =>
        Enumerable.Range(1, 25)
            .Select(i => new TestTicket
            {
                Id = i,
                Title = i % 3 == 0 ? $"Nghỉ phép năm {i:00}" : $"Đăng ký OT {i:00}",
                Note = i % 4 == 0 ? null : $"Ghi chú {i}",
                Status = (TestTicketStatus)(i % 4),
                CreatedAt = Base.AddDays(i % 5),
                ExternalId = new Guid($"00000000-0000-0000-0000-{(26 - i) * 7919 % 1000:000000000000}"),
                Priority = i % 3,
            })
            .ToList();
}
