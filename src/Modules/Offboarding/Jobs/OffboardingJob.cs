using HRM.Offboarding.Interfaces;
using HRM.Platform.Abstractions.Locking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HRM.Offboarding.Jobs;

/// <summary>Runs <see cref="OffboardingRun"/> on a schedule, on one instance at a time (ADR-015).</summary>
internal sealed partial class OffboardingJob(
    IServiceScopeFactory scopes, IDistributedLock locks, IOptions<OffboardingOptions> options, ILogger<OffboardingJob> logger) : BackgroundService
{
    private static readonly TimeSpan LockTime = TimeSpan.FromMinutes(10);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Reminder.Enabled)
        {
            return;
        }

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(options.Value.Reminder.IntervalMinutes));
        do
        {
            try
            {
                await using var held = await locks.TryAcquireAsync("offboarding-reminders", LockTime, stoppingToken);
                if (held is not null)
                {
                    await RunAsync(stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                LogFailed(logger, ex.GetType().Name);
            }
        }
        while (await WaitAsync(timer, stoppingToken));
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<long> ids;
        await using (var scope = scopes.CreateAsyncScope())
        {
            ids = await scope.ServiceProvider.GetRequiredService<OffboardingRun>().WorkIdsAsync(cancellationToken);
        }

        var created = 0;
        foreach (var id in ids)
        {
            // One scope and one transaction for each case: a failure does not stop the others.
            await using var scope = scopes.CreateAsyncScope();
            try
            {
                created += await scope.ServiceProvider.GetRequiredService<OffboardingRun>().ProcessAsync(id, cancellationToken);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                LogCaseFailed(logger, id, ex.GetType().Name);
            }
        }

        LogFinished(logger, ids.Count, created);
    }

    private static async Task<bool> WaitAsync(PeriodicTimer timer, CancellationToken stoppingToken)
    {
        try
        {
            return await timer.WaitForNextTickAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Offboarding job: {Cases} cases, {Created} reminders")]
    private static partial void LogFinished(ILogger logger, int cases, int created);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Offboarding job failed ({ErrorType}); it runs again at the next interval")]
    private static partial void LogFailed(ILogger logger, string errorType);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Offboarding job: case {CaseId} failed ({ErrorType})")]
    private static partial void LogCaseFailed(ILogger logger, long caseId, string errorType);
}
