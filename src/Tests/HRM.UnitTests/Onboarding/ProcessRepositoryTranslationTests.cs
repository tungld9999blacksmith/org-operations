using System.Data.Common;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Onboarding.Infrastructure.Persistence;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HRM.UnitTests.Onboarding;

/// <summary>
/// Runs <see cref="ProcessRepository"/> against the real <see cref="HrmDbContext"/> model without a database:
/// interceptors skip opening the connection, record the SQL of the first command, then stop it.
/// </summary>
public sealed class ProcessRepositoryTranslationTests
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

    private static ProcessRepository CreateRepository()
    {
        var registry = new ModelAssemblyRegistry();
        registry.Add(typeof(ProcessRepository).Assembly);

        var options = new DbContextOptionsBuilder<HrmDbContext>()
            .UseNpgsql("Host=localhost;Database=translation_only")
            .AddInterceptors(new NoConnection(), new CaptureCommand())
            .Options;

        return new ProcessRepository(new HrmDbContext(options, registry));
    }

    private static async Task<string> CaptureAsync(Func<Task> action) =>
        (await Assert.ThrowsAsync<SqlCaptured>(action)).Sql;

    [Fact]
    public async Task FindAsync_loads_the_aggregate_by_id()
    {
        var sql = await CaptureAsync(() => CreateRepository().FindAsync(42, CancellationToken.None));

        Assert.Contains("FROM hrm.onb_process AS o", sql);
        Assert.Contains("WHERE o.id = @", sql);
        Assert.Contains("LIMIT 1", sql);
    }

    [Fact]
    public async Task ListAsync_count_query_filters_status()
    {
        IProcessRepository repo = CreateRepository();
        var query = new ProcessListQuery(ProcessStatus.Running, OverdueOnly: false, Page: 1, PageSize: 20);

        var sql = await CaptureAsync(() => repo.ListAsync(query, DateTimeOffset.UnixEpoch, CancellationToken.None));

        // First command is the COUNT; it carries the status filter.
        Assert.Contains("count(*)", sql);
        Assert.Contains("o.status = @", sql);
    }

    [Fact]
    public async Task CountByCodePrefixAsync_uses_a_prefix_match()
    {
        var sql = await CaptureAsync(() => CreateRepository().CountByCodePrefixAsync("PRC-2611-", CancellationToken.None));

        Assert.Contains("count(*)", sql);
        Assert.Contains("o.code LIKE @", sql);
    }
}
