# Redis Usage — HRM (all modules)

> Design status: TARGET V1 · Implementation status: PARTIAL (toolkit in `HRM.Platform.Infrastructure/Redis` and `Locking/` is built; no module uses it yet except job locks planned in arc42 §8.15)

Redis 8.10.3 runs in the local stack (Aspire `HRM.AppHost`, `src/docker-compose.infra.yml`) and in production next to `hrm-api` ([Onboarding arc42 §7](../onboarding/docs/architecture/arc42/07-deployment-view.md)). Decisions: ADR-015 (topology), ADR-021 (Redis role), ADR-030 (toolkit) — see each module's [arc42 §9](../onboarding/docs/architecture/arc42/09-architecture-decisions.md).

This file is the single owner of Redis rules for HRM. Module documents link here and do not restate them.

## 1. Principle

**PostgreSQL is the system of record. Redis holds only what can be lost or rebuilt.**

Every business fact — case and ticket status, reminders already sent (`shared_reminder_log`), outbox messages (`shared_outbox_message`), AI suggestions, audit — is written to PostgreSQL. Redis carries locks, counters, caches and real-time signals. If Redis is flushed or down, the system keeps working with degraded speed; no business data is lost.

## 2. Toolkit (code that exists)

| Abstraction (`HRM.Platform.Abstractions`) | Redis implementation | File | Failure behavior (as coded) |
|---|---|---|---|
| `IDistributedLock` | `SET NX PX` with a token; release checks the token | `Locking/RedisDistributedLock.cs` | Returns `null` when the lock is not acquired; caller skips the run |
| `ICache` | JSON string values with TTL | `Redis/RedisCache.cs` | Redis error → treated as a cache miss and logged; stale JSON that no longer matches the type → miss |
| `IRateLimiter` | Fixed window counter in a Lua script (`INCRBY` + `PEXPIRE`) | `Redis/RedisRateLimiter.cs` | **Fail-open**: Redis error → request allowed and logged |
| `IRealtimePublisher` | Pub/Sub `PUBLISH` | `Redis/RedisRealtimePublisher.cs` | Message dropped and logged; clients fall back to polling |
| `IMessageQueue` | Redis Streams with consumer groups (`XADD`, `XREADGROUP`, `XACK`) | `Redis/RedisStreamQueue.cs` | Caller receives the exception; use only for work that can be re-created from PostgreSQL |

Registration: `services.AddHrmRedis()` (`Redis/RedisServiceCollectionExtensions.cs`); the connection comes from Aspire (`AddRedisDistributedCache("redis")`).

## 3. Key naming

All keys go through `RedisKeys` so they share one prefix and can be scanned or deleted per environment.

| Kind | Builder | Pattern | Example |
|---|---|---|---|
| Lock | `keys.Lock(name)` | `hrm:lock:{name}` | `hrm:lock:job:onb-reminders` |
| Cache | `keys.Cache(name)` | `hrm:cache:{name}` | `hrm:cache:work-calendar:2027` |
| Rate limit | `keys.RateLimit(policy, id)` | `hrm:ratelimit:{policy}:{id}` | `hrm:ratelimit:portal-upload:user-123` |
| Channel | `keys.Channel(name)` | `hrm:pubsub:{name}` | `hrm:pubsub:user:123` |
| Stream | `keys.Stream(name)` | `hrm:queue:{name}` | `hrm:queue:ocr` |

Rules: never put personal data (names, ID numbers, emails) in a key or in a cached value that is not already scope-filtered; use internal ids. Use a different prefix per environment when environments share one Redis (`new RedisKeys("hrm-staging")`).

## 4. Uses by module

Values marked *proposed* are design targets taken from the specs; they are configurable.

| § | Use | Module | Key / channel | TTL | If Redis is down |
|---|---|---|---|---|---|
| 4.1 | Single-run lock for each background job (one replica runs each round) | Platform, all modules ([arc42 §8.15](../onboarding/docs/architecture/arc42/08-crosscutting-concepts.md#815-background-jobs)) | `hrm:lock:job:{job-name}` | Job period + margin, *proposed* 2× period | Round skipped; next round runs. Business idempotency stays in PostgreSQL (`shared_reminder_log`, `dedup_key`) |
| 4.2 | Single-flight on publish and close (one `publishProcess` per process, one `closeCase` per case at a time) | Onboarding, Offboarding | `hrm:lock:onb-process:{id}`, `hrm:lock:ofb-case:{id}` | 30 s | Optimistic concurrency (`version` → `409`) still prevents a double write |
| 4.3 | Rate limits: portal sign-in, document upload, AI suggestion requests | Onboarding, Offboarding, Assistant | `hrm:ratelimit:{policy}:{user or ip}` | Window | Fail-open (coded). Sign-in protection then relies on the IdP |
| 4.4 | Cache of slow, shared reference data: working calendar, department tree, ticket type definitions | Organization, TicketManagement | `hrm:cache:work-calendar:{year}`, `hrm:cache:org-tree`, `hrm:cache:ticket-type:{id}:{version}` | 1 h, or until the version changes | Read from PostgreSQL |
| 4.5 | Live updates: new ticket in the inbox, tracker message, OCR finished | Notifications, Onboarding, Offboarding | `hrm:pubsub:user:{id}`, `hrm:pubsub:case:{id}` | — | Browser polls the list endpoint (*proposed* every 30 s) |
| 4.6 | OCR work queue (background OCR after 15 s, NFR-PERF-01) | Onboarding | `hrm:queue:ocr` | Until acknowledged | The outbox event `DocumentUploaded` is the source; the dispatcher re-enqueues pending documents |
| 4.7 | AI concurrency cap per provider | Platform.AI | `hrm:ratelimit:ai:{provider}` | 1 min window | Fail-open; provider limits apply |

## 5. What never goes into Redis

- Status of cases, steps, outcomes, tickets, documents, clearances.
- Reminders already sent and escalation marks (`shared_reminder_log`).
- Outbox messages and their delivery state (`shared_outbox_message`, ADR-026).
- AI suggestions and their `APPLIED` / `DISMISSED` state.
- Audit log rows.
- Session or token state that decides authorization (the API validates the OIDC token on every request).

## 6. Operations

- **Persistence:** append-only file (AOF) is not required because Redis holds no business facts; a restart with an empty Redis is a supported state.
- **Memory policy:** `maxmemory-policy allkeys-lru` *proposed*; locks are short-lived and safe to evict because the business guard is in PostgreSQL.
- **Monitoring:** RedisInsight in development (Aspire); in production, alert on connection errors in the logs (`RedisException` is logged by every adapter).
- **Tests:** integration tests use a Redis container and a per-test prefix; unit tests use in-memory fakes of the abstractions.

## 7. Open questions

| ID | Question |
|---|---|
| REDIS-Q1 | Is fail-open acceptable for the portal sign-in rate limit, or must that one policy fail closed? |
| REDIS-Q2 | One Redis per environment, or one shared Redis with per-environment prefixes? |
