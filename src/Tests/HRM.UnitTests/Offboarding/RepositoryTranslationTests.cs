using System.Data.Common;
using System.Reflection;
using HRM.Offboarding.Domain;
using HRM.Offboarding.Domain.Records;
using HRM.Offboarding.Domain.Repositories;
using HRM.Offboarding.Infrastructure.Persistence;
using HRM.Platform.Persistence;
using HRM.ProcessKernel;
using HRM.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace HRM.UnitTests.Offboarding;

/// <summary>
/// Calls every query of the three repositories against the real model without a database. A query that EF cannot translate fails here
/// instead of in production; a new method is covered without changing this test.
/// </summary>
public sealed class RepositoryTranslationTests
{
    private sealed class SqlCaptured : Exception;

    private sealed class NoConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class Capture : DbCommandInterceptor
    {
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default) =>
            throw new SqlCaptured();
    }

    /// <summary>
    /// EF caches one model per context type. The Onboarding tests build the same context with another assembly, so without a key of
    /// its own this class would get their model whenever they run first.
    /// </summary>
    private sealed class OffboardingModelKey : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime) => (nameof(OffboardingModelKey), context.GetType(), designTime);
    }

    private static HrmDbContext Context()
    {
        var registry = new ModelAssemblyRegistry();
        registry.Add(typeof(OffboardingRepository).Assembly);
        return new HrmDbContext(new DbContextOptionsBuilder<HrmDbContext>().UseNpgsql("Host=localhost;Database=translation_only")
            .AddInterceptors(new NoConnection(), new Capture()).ReplaceService<IModelCacheKeyFactory, OffboardingModelKey>().Options, registry);
    }

    private static readonly Type[] RecordTypes =
        typeof(LeaverRecord).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(LeaverRecord))).ToArray();

    public static TheoryData<string, string> Queries()
    {
        var data = new TheoryData<string, string>();
        foreach (var method in new[] { typeof(IOffboardingRepository), typeof(IResignationRepository), typeof(IRecordRepository) }
                     .SelectMany(t => t.GetMethods()).Where(m => typeof(Task).IsAssignableFrom(m.ReturnType)))
        {
            foreach (var record in method.IsGenericMethod ? RecordTypes.Select(t => t.Name) : [string.Empty])
            {
                data.Add($"{method.DeclaringType!.Name}.{method.Name}", record);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Queries))]
    public async Task Query_is_translated(string name, string record)
    {
        var parts = name.Split('.');
        object repository = parts[0] switch
        {
            nameof(IOffboardingRepository) => new OffboardingRepository(Context()),
            nameof(IResignationRepository) => new ResignationRepository(Context()),
            _ => new RecordRepository(Context()),
        };
        var method = typeof(IOffboardingRepository).Assembly.GetTypes().Single(t => t.Name == parts[0]).GetMethod(parts[1])!;
        method = record.Length == 0 ? method : method.MakeGenericMethod(RecordTypes.Single(t => t.Name == record));

        await Assert.ThrowsAsync<SqlCaptured>(() => (Task)method.Invoke(repository, method.GetParameters().Select(Argument).ToArray())!);
    }

    [Theory]
    [InlineData("OnTrack")]
    [InlineData("DueSoon")]
    [InlineData("Overdue")]
    [InlineData("DoneOnTime")]
    [InlineData("DoneLate")]
    public async Task Search_is_translated_for_every_time_status(string status) =>
        await Assert.ThrowsAsync<SqlCaptured>(() => new OffboardingRepository(Context()).SearchAsync(
            new OffboardingSearch(OffboardingStatus.Running, Enum.Parse<TimeStatus>(status), OffboardingData.Now, TimeSpan.FromHours(2), 1, 20), default));

    private static object? Argument(ParameterInfo parameter)
    {
        var type = parameter.ParameterType;
        return type == typeof(IReadOnlyCollection<long>) ? new long[] { 1, 2 }
            : type == typeof(string) ? "OFB-2026-"
            : type == typeof(DateOnly) ? OffboardingData.Today
            : type == typeof(DateTimeOffset) ? OffboardingData.Now
            : type == typeof(OffboardingSearch) ? new OffboardingSearch(null, null, OffboardingData.Now, TimeSpan.FromHours(2), 1, 20)
            : type == typeof(int) ? 1
            : type == typeof(long) ? 1L
            : Nullable.GetUnderlyingType(type) is not null ? null
            : Activator.CreateInstance(type);
    }
}
