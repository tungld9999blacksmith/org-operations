using System.Data.Common;
using HRM.Onboarding.Infrastructure.Persistence;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HRM.UnitTests.Onboarding;

/// <summary>
/// Runs <see cref="TemplateRepository"/> against the real <see cref="HrmDbContext"/> model without a database,
/// as in <see cref="ProcessRepositoryTranslationTests"/>: the SQL of the first command is captured and the command stopped.
/// </summary>
public sealed class TemplateRepositoryTranslationTests
{
    private sealed class SqlCaptured(string sql) : Exception("SQL captured")
    {
        public string Sql { get; } = sql;
    }

    private sealed class NoConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class CaptureCommand : DbCommandInterceptor
    {
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default) =>
            throw new SqlCaptured(command.CommandText);

        public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default) =>
            throw new SqlCaptured(command.CommandText);
    }

    private static TemplateRepository CreateRepository()
    {
        var registry = new ModelAssemblyRegistry();
        registry.Add(typeof(TemplateRepository).Assembly);

        var options = new DbContextOptionsBuilder<HrmDbContext>()
            .UseNpgsql("Host=localhost;Database=translation_only")
            .AddInterceptors(new NoConnection(), new CaptureCommand())
            .Options;

        return new TemplateRepository(new HrmDbContext(options, registry));
    }

    private static async Task<string> CaptureAsync(Func<Task> action) =>
        (await Assert.ThrowsAsync<SqlCaptured>(action)).Sql;

    [Fact]
    public async Task FindAsync_loads_the_template_by_id()
    {
        var sql = await CaptureAsync(() => CreateRepository().FindAsync(42, CancellationToken.None));

        Assert.Contains("FROM hrm.onb_template AS o", sql);
        Assert.Contains("WHERE o.id = @", sql);
    }

    [Fact]
    public async Task DuplicateExistsAsync_compares_name_group_and_date_case_insensitively()
    {
        var sql = await CaptureAsync(() => CreateRepository().DuplicateExistsAsync(
            "Technology Division · Hanoi", "Engineering", new DateOnly(2026, 12, 1), 5, CancellationToken.None));

        Assert.Contains("FROM hrm.onb_template_version AS o", sql);
        Assert.Contains("o.template_id <> @", sql);
        Assert.Contains("o.effective_from = @", sql);
        Assert.Contains("lower(o.name) = @", sql);
        Assert.Contains("lower(o.position_group) = @", sql);
    }

    [Fact]
    public async Task ListAsync_count_query_reads_the_header_table()
    {
        var sql = await CaptureAsync(() => CreateRepository().ListAsync(1, 20, CancellationToken.None));

        Assert.Contains("count(*)", sql);
        Assert.Contains("FROM hrm.onb_template AS o", sql);
    }
}
