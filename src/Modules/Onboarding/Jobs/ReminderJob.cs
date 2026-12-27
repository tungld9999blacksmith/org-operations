using HRM.Onboarding.Interfaces;
using HRM.Platform.Abstractions.Locking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Jobs;

/// <summary>Runs <see cref="ReminderRun"/> on a schedule, on one instance at a time (ADR-015).</summary>
internal sealed partial class ReminderJob(
    IServiceScopeFactory scopes, IDistributedLock locks, IOptions<OnboardingOptions> options, ILogger<ReminderJob> logger) : BackgroundService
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
                await using var held = await locks.TryAcquireAsync("onboarding-reminders", LockTime, stoppingToken);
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
        IReadOnlyList<long> processIds;
        await using (var scope = scopes.CreateAsyncScope())
        {
            var run = scope.ServiceProvider.GetRequiredService<ReminderRun>();
            await run.ProbationReviewsAsync(cancellationToken);
            processIds = await run.RunningProcessIdsAsync(cancellationToken);
        }

        var created = 0;
        foreach (var processId in processIds)
        {
            // One scope and one transaction for each process: a failure does not stop the others.
            await using var scope = scopes.CreateAsyncScope();
            try
            {
                created += await scope.ServiceProvider.GetRequiredService<ReminderRun>().ProcessAsync(processId, cancellationToken);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                LogProcessFailed(logger, processId, ex.GetType().Name);
            }
        }

        LogFinished(logger, processIds.Count, created);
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

    [LoggerMessage(Level = LogLevel.Information, Message = "Reminder job: {Processes} processes, {Created} reminders")]
    private static partial void LogFinished(ILogger logger, int processes, int created);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reminder job failed ({ErrorType}); it runs again at the next interval")]
    private static partial void LogFailed(ILogger logger, string errorType);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reminder job: process {ProcessId} failed ({ErrorType})")]
    private static partial void LogProcessFailed(ILogger logger, long processId, string errorType);
}
