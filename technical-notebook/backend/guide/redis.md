# Redis in HRM

This document replaces the EV Care Redis utilities (cache strategies, write-back, bloom filter, geo). HRM uses only a small, deliberate part: **response cache, distributed locks, pub/sub after commit**. Redis is never the source of truth (ADR-030).

> Status: the connection is registered (`AddRedisDistributedCache("redis")`) and there is `RedisDistributedLock`. No caller uses the lock or cache yet.

## 1. Role

| Task | How | Decision |
|---|---|---|
| Cache for AI model responses and embeddings | `IDistributedCache` (through `UseDistributedCache` of M.E.AI) | ADR-019, ADR-021 |
| Lock for background jobs so that only one API instance runs them | `IDistributedLock` | ADR-015, ADR-021 |
| Push realtime events to clients | Pub/sub, published **only after** the outbox has committed | ADR-030 |
| Short-lived read cache | `IDistributedCache` | ADR-021 |

Do not use Redis to store business state, as a durable work queue, to store user sessions, or to prevent double publishing (use optimistic locking in PostgreSQL).

## 2. Configuration

| Where | Value |
|---|---|
| `Program.cs` | `builder.AddRedisDistributedCache("redis")` (Aspire component; key `ConnectionStrings:redis`) |
| Docker compose infra | `redis:8.10.3`, AOF on, port `127.0.0.1:6379` |
| Run the API with dotnet | `ConnectionStrings__redis=localhost:6379` (profile `http-infra`) |
| AppHost (Aspire) | `builder.AddRedis("redis").WithImageTag("8.10.3").WithRedisInsight()` |
| UI | RedisInsight: http://localhost:5540, add a connection with host `redis`, port `6379` (in compose) |

Name `redis` is the key shared by AppHost, compose, and code. If you rename it in one place, rename it everywhere.

## 3. Distributed lock

`IDistributedLock` (`Shared/HRM.Platform.Abstractions/Locking/`):

```csharp
await using var lease = await locks.TryAcquireAsync("onb:status-transition", TimeSpan.FromMinutes(4), ct);
if (lease is null)
{
    return;                  // another instance holds the lock
}
// ... work that needs exclusivity
```

The implementation `RedisDistributedLock` (`Platform/HRM.Platform.Infrastructure/Locking/RedisDistributedLock.cs`):

- The key is `hrm:lock:<key>`, the value is a random GUID.
- `LockTakeAsync(key, token, expiry)` sets a TTL, so the lock expires by itself if the process dies.
- It is released with `LockReleaseAsync` only when the value still matches the token, so one instance never deletes another instance’s lock.

Rules:

- The lock duration is longer than the maximum run time of the work. If the work runs longer, the lock expires and another instance can run in parallel.
- A lock is a coordination mechanism, not a data constraint. Data constraints live in PostgreSQL (unique, optimistic locking).

## 4. Cache

There is no business cache yet. When needed, use `IDistributedCache` with:

- keys with a module prefix and an identifier: `onb:process:{id}`;
- a clear TTL, never unlimited;
- delete the key in the same flow that writes the data, or use a short TTL; do not cache time status (it must be calculated from the server clock, ADR-006);
- do not cache personal data unless necessary; if you do, record it in [security-pii.md](security-pii.md).

## 5. Pub/sub

Not implemented. Rules when adding it:

- Publish the realtime event **after** the outbox has committed (ADR-030). Do not publish before the data is saved, because the receiver could read a state that does not exist yet.
- The payload has only ids and minimal data, like the outbox ([outbox.md](outbox.md)).
- Redis loses messages when nobody is listening. Do not rely on pub/sub for work that must not be lost; that is the job of the outbox.

## 6. Check

```powershell
docker exec hrm-infra-redis-1 redis-cli ping                 # PONG
docker exec hrm-infra-redis-1 redis-cli --scan --pattern "hrm:lock:*"
```

There are no locks when no job is running. A lock left after the process stops expires by its TTL.

## 7. Related

- [database.md](database.md): the source of truth.
- [background-jobs.md](background-jobs.md): how to use locks in jobs.
- [../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md): start Redis locally.
