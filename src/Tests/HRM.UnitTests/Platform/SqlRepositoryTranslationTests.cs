using HRM.Common.Filtering;
using HRM.Common.Pagination;
using HRM.Common.Sorting;
using HRM.Common.Specifications;
using HRM.Platform.Persistence.Repositories;
using HRM.UnitTests.Common;
using Microsoft.EntityFrameworkCore;

namespace HRM.UnitTests.Platform;

/// <summary>
/// Checks that <see cref="SqlRepository{TEntity,TId}"/> builds queries Npgsql can translate. The repository renders
/// SQL with <c>ToQueryString()</c> instead of executing it, so no database is needed.
/// </summary>
public sealed class SqlRepositoryTranslationTests
{
    private sealed class TicketDbContext(DbContextOptions<TicketDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TestTicket>(b =>
            {
                b.ToTable("test_ticket");
                b.HasKey(t => t.Id);
                b.Property(t => t.Title).IsRequired();
            });
        }
    }

    /// <summary>Captures the SQL of the last list / count query and returns no rows.</summary>
    private sealed class CapturingRepository(DbContext db) : SqlRepository<TestTicket, long>(db)
    {
        public string LastSql { get; private set; } = string.Empty;

        protected override Task<List<TestTicket>> ToListAsync(IQueryable<TestTicket> query, CancellationToken cancellationToken)
        {
            LastSql = query.ToQueryString();
            return Task.FromResult(new List<TestTicket>());
        }

        protected override Task<int> CountAsync(IQueryable<TestTicket> query, CancellationToken cancellationToken)
        {
            LastSql = query.Select(_ => 1).ToQueryString();
            return Task.FromResult(0);
        }
    }

    private sealed class RecentSpec : Specification<TestTicket>
    {
        public RecentSpec()
        {
            Where(t => t.CreatedAt >= TestTickets.Base);
            OrderByFields("-createdAt");
            ApplyPage(2, 10);
            AsReadOnly();
        }
    }

    private static CapturingRepository CreateRepository()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseNpgsql("Host=localhost;Database=translation_only")
            .Options;
        return new CapturingRepository(new TicketDbContext(options));
    }

    [Fact]
    public async Task Filters_translate_to_parameterized_sql_with_like_and_ilike()
    {
        var repo = CreateRepository();

        await repo.SearchAsync(
        [
            Filter.In("status", new[] { "Pending", "Approved" }),
            Filter.ILike("title", "%nghỉ_phép%"),
            Filter.Like("note", "OT%"),
            Filter.Gt("externalId", "00000000-0000-0000-0000-000000000010"),
            Filter.Le("title", "Z"),
            Filter.IsNotNull("note"),
        ]);

        // ToQueryString() lists parameter values in "-- @p=..." header lines; check only the statement.
        var statement = repo.LastSql[repo.LastSql.IndexOf("SELECT", StringComparison.Ordinal)..];

        Assert.Contains("t.\"Title\" ILIKE @", statement);
        Assert.Contains("t.\"Note\" LIKE @", statement);
        Assert.Contains(@"ESCAPE '\'", statement);
        Assert.Contains("t.\"Status\" = ANY (@", statement);
        Assert.Contains("t.\"ExternalId\" > @", statement);
        Assert.Contains("ORDER BY t.\"Id\"", statement);
        Assert.DoesNotContain("'Z'", statement); // values are parameters, not literals
    }

    [Fact]
    public async Task Cursor_seek_predicate_translates()
    {
        var repo = CreateRepository();
        var cursor = CursorCodec.Encode(new Cursor(
            new Dictionary<string, string?> { ["Title"] = "Đăng ký OT 05", ["ExternalId"] = Guid.Empty.ToString(), ["Id"] = "5" },
            CursorDirection.Prev,
            "-Title,ExternalId,Id"));

        await repo.PaginateCursorAsync(new CursorPageRequest(
            Limit: 10,
            Cursor: cursor,
            OrderBy: [SortField.Desc("title"), SortField.Asc("externalId")]));

        Assert.Contains("t.\"Title\" >", repo.LastSql);
        Assert.Contains("t.\"ExternalId\" <", repo.LastSql);
        Assert.Contains("LIMIT", repo.LastSql);
    }

    [Fact]
    public async Task Specification_and_offset_paging_translate()
    {
        var repo = CreateRepository();

        await repo.ListAsync(new RecentSpec());
        Assert.Contains("ORDER BY t.\"CreatedAt\" DESC", repo.LastSql);
        Assert.Contains("OFFSET", repo.LastSql);

        await repo.PaginateOffsetAsync(new OffsetPageRequest(Page: 2, PageSize: 10, Filters: [Filter.Eq("priority", 2)]));
        Assert.Contains("t.\"Priority\" =", repo.LastSql);
    }

    [Fact]
    public void Field_map_comes_from_the_ef_model()
    {
        var map = EfEntityFieldMap.For<TestTicket>(CreateRepositoryModel());

        Assert.True(map.TryGetField("note", out var note));
        Assert.True(note.IsNullable);
        Assert.True(map.TryGetField("TITLE", out var title));
        Assert.False(title.IsNullable);
        Assert.Equal("Id", Assert.Single(map.KeyFields).Name);
    }

    private static Microsoft.EntityFrameworkCore.Metadata.IModel CreateRepositoryModel()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseNpgsql("Host=localhost;Database=translation_only")
            .Options;
        return new TicketDbContext(options).Model;
    }
}
