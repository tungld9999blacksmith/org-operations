# Background jobs in the API process (BackgroundService)

HRM has no separate worker. A background job is a `BackgroundService` in the same process `HRM.Api` (ADR-015, ADR-027). This document replaces the EV Care Celery article. HRM does not use Celery.

> Status: no jobs yet. `Modules/*/Jobs/` does not exist yet. The distributed lock exists (`IDistributedLock`). The outbox dispatcher is the first job to be written (see [outbox.md](outbox.md)).

## 1. Why in the same process

- One deployment package for one operator (ADR-015). Adding a worker adds one more thing to operate.
- A job calls the business logic through `ISender`, with the same pipeline and transaction as an endpoint. There is no shortcut into the Domain.
- When several API instances run in parallel (scale-out), the Redis lock ensures that only one instance runs each job.

## 2. Structure of a job

Jobs are in `Modules/<M>/Jobs/` and only send commands. The example below is a design sample (`RecomputeTimeStatusCommand` does not exist yet):

```csharp
internal sealed class StatusTransitionJob(IServiceScopeFactory scopes, IDistributedLock locks, ILogger<StatusTransitionJob> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await using var lease = await locks.TryAcquireAsync("onb:status-transition", TimeSpan.FromMinutes(4), stoppingToken);
            if (lease is null) continue;                     // another instance holds the lock

            using var scope = scopes.CreateScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            var result = await sender.Send(new RecomputeTimeStatusCommand(), stoppingToken);
            if (result.IsFailure)
                logger.LogWarning("RecomputeTimeStatus failed: {ErrorCode}", result.ErrorCode);
        }
    }
}
```

Register in `OnboardingModule.AddOnboardingModule` with `services.AddHostedService<StatusTransitionJob>()`.

Rules:

- **A job contains no business logic.** Every decision is in the handler of a command. The job only decides when to run.
- **Each run creates a new scope.** `DbContext` and `ISender` is scoped; sharing a scope between iterations causes leaks and connection errors.
- **The lock has a time limit.** `TryAcquireAsync(key, expiry)` sets a TTL on the lock, so a process that dies midway does not hold the lock forever. The time limit must be longer than the maximum duration of one run.
- **Idempotent.** A job can run again after failing midway. The command must be correct when repeated.
- **Stops cleanly.** Pass `stoppingToken` to every call `await` so that `docker stop` and Visual Studio stop quickly.

## 3. Distributed lock

`RedisDistributedLock` (`Platform/HRM.Platform.Infrastructure/Locking/`) uses `SET NX` with a TTL. Keys in Redis have the prefix `hrm:lock:`. The lock returns `null` when someone else holds it. It does not return an error.

Do not use the lock in place of a DB constraint. Example: preventing two people from publishing the same process relies on the column `version` and optimistic locking, not on the Redis lock.

## 4. Planned jobs

| Job | Task | Requirement source | Status |
|---|---|---|---|
| Outbox dispatcher | Reads `shared_outbox_message` and calls the handler | ADR-026, [outbox.md](outbox.md) | Not written |
| Recalculate time status | Mark overdue, due soon (if stored) | BR-ONB-07, BR-ONB-20 | Status is calculated on read (`TimeStatusCalculator`); no job needed |
| Task reminders | Remind the holder after 24 hours, notify the department lead after 48 hours; notify HR when fewer than 2 working days remain before D0 | BR-ONB-07 (configurable) | No detailed requirement in the spec yet |
| Status change after the last working day | Close the offboarding case | ADR-015 | Later sprint |
| Clean up data past its retention period | Anonymize documents of candidates who do not take the job | BR-DOC-12, Q-07 | Waiting for a decision |

Design document: [Data model, due dates and time status](../../../onboarding/docs/05-data-model.md).

## 5. Observability

- Each run is an `Activity` , so it appears in the trace. Name the source after `HRM.<Module>` (for example `HRM.Onboarding.Jobs`).
- Run logs: time, number of records, duration, error code. Do not log emails, full names, or Citizen IDs.
- When a job fails repeatedly, the alert needs a threshold. There are no alerts in Grafana yet (see [../../observability/observability-usage.md](../../observability/observability-usage.md)).

## 6. Running locally

- Jobs run with the API, so breakpoints in a job still work when debugging in Visual Studio 2026.
- To keep jobs from interfering while debugging a handler, add a condition in `AddOnboardingModule` based on configuration (for example `Jobs:Enabled = false`). This configuration does not exist yet.
- For the Redis lock, run two API instances at the same time to check that only one holds the lock.
