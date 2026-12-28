# Transactional outbox

> Status: **designed, not implemented.** `IOutbox` exists in `HRM.Platform.Abstractions`, but there is no implementation, no table `shared_outbox_message`, and no dispatcher. Sprint 1 will add them (see [src/README.md](../../../src/README.md) section 7). This document describes the settled design so that the code follows it.

Use it when a business change needs side work (sending email, notifications, calling an external service, syncing to another module) and:

- the side work **must not be lost** when the process dies or the external service fails;
- the request **must not wait** for the side work to finish.

Decision: [ADR-026](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md). Table: `shared_outbox_message` in the [data model](../../../onboarding/docs/05-data-model.md).

## 1. Flow

```text
Request ──┬─ writes business data (same DbContext)
          └─ IOutbox.Add(event)                     ← written in the same transaction
             IUnitOfWork.SaveChangesAsync()          ← data and outbox are saved or rolled back together

Dispatcher (BackgroundService, section 3 of background-jobs.md)
   loop:
     claims 1 due PENDING record: SELECT … FOR UPDATE SKIP LOCKED, sets lease_until
     finds the handler by event_type → calls handler(event)
     success → SUCCEEDED
     error → PENDING, attempts + 1, next_attempt_at by backoff
     too many attempts → DEAD
```

Two dispatchers running in parallel are safe thanks to `SKIP LOCKED`. Events are processed in claim order within each run.

## 2. Table `shared_outbox_message`

From the data model:

| Column | Meaning |
|---|---|
| `id` | key |
| `event_type` | unique event name, for example `process.published` |
| `aggregate_type`, `aggregate_id` | origin (for lookup) |
| `payload` | `jsonb`, contains only ids and minimal data |
| `dedup_key` | unique, prevents writing the same event twice |
| `status` | `PENDING`, `SUCCEEDED`, `DEAD` |
| `attempts`, `next_attempt_at`, `lease_until` | control retries |
| `last_error_type` | type of the last error; sensitive content is not recorded |
| `created_at`, `processed_at`, `trace_id` | time and trace link |

Note: the list of `status` here is upper case as in the data model. When you write the EF configuration, keep the same convention as the other enums in the DB (C# names, see [database.md](database.md)) if you use a C# enum; otherwise state this convention in the migration.

## 3. Write an event

An event is a record with only ids and minimal data. The handler reads the latest data from the DB.

```csharp
public sealed record ProcessPublished(long ProcessId, int PeopleCount) : IIntegrationEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;   // in practice taken from IClock
}
```

Payload rules:

- Do **not** put emails, phone numbers, Citizen IDs, new hire names, or document content in the payload (see [security-pii.md](security-pii.md)).
- When the payload structure changes, add `schema_version`. A worker that meets an event with a newer version than its code must keep retrying until it is updated.
- Events connect modules; they are not used for callbacks. Other modules still go through `Interfaces` when they need an immediate result (ADR-025).

## 4. Publish in a handler

```csharp
// Features/PublishProcess/PublishProcessHandler.cs (design)
var result = process.Publish(schedule, currentUser.UserId, now);
if (result.IsFailure) return OnboardingErrors.Forward<ProcessDetailResponse>(result);

outbox.Add(new ProcessPublished(process.Id, process.ActivePeople.Count));
await unitOfWork.SaveChangesAsync(cancellationToken);   // data and event are saved together
```

`IOutbox.Add` only adds a record to `DbContext` (no network call). If `SaveChangesAsync` fails, neither is written.

## 5. Handler

Each event has exactly one handler. When one fact needs several reactions, publish several events, or let one handler call idempotent steps in turn.

Rules:

- **Idempotent.** The outbox guarantees *at-least-once*: if the worker dies after sending but before marking the record as done, the event runs again. Use `event.Id` as the idempotency key when calling an external service, or check the state in the DB first.
- **Separate temporary and permanent errors.** Temporary error (network, rate limit): throw so that the dispatcher retries with backoff. Permanent error (the aggregate no longer exists): mark as `DEAD` ngay.
- **Do not open a large transaction.** The handler reads, calls the external service, then writes the result in a short transaction.

## 6. Retry and dead-letter

| Scenario | Outcome |
|---|---|
| The handler completes | `SUCCEEDED` |
| Temporary error | `PENDING`, next attempt after exponential backoff |
| Permanent error | `DEAD` immediately |
| Maximum attempts exceeded | `DEAD` |

Records `DEAD` do not run again by themselves. Review and handle them by hand: fix the source data, then set them back to `PENDING` after confirming that the handler is idempotent.

## 7. Ordering and limits

- There is no global ordering guarantee. If two events of one aggregate must run in order, the handler checks the aggregate version before applying.
- Lease: a claimed record has `lease_until`. When it expires, the record is claimed again. The lease must be longer than the maximum processing time.

## 8. When debugging locally

- There is no dispatcher yet, so events stay in `PENDING`. This is correct, not an error.
- When the dispatcher exists, connect the trace: `trace_id` in the table lets you open the trace in Grafana from an outbox record ([observability](../../observability/observability-usage.md)).
- Test a handler as a unit: call it directly with a prepared event, no outbox needed. See [testing.md](testing.md).
