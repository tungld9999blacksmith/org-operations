# Technology reference: the EV Care project (P-146)

> Status: **Reference document — no code to implement.** The purpose is to record how the project `ev-care/P-146` builds its infrastructure and writes code, so that HRM can refer to it when deciding ADR-026…030. P-146 is written in Python; its methods are mapped to .NET in section 9.
>
> Sources read: `P-146/ARCHITECTURE.md`, `P-146/docs/architecture.md`, `P-146/docs/technology/*.md`, `P-146/backend/guide/{outbox,redis,data-access,api}.md`.

## 1. Overview of the reference project

EV Care is an electric vehicle care platform for vehicle owners and workshop owners. The architecture is a **modular monolith**: one FastAPI application split into business modules, with a Celery worker and beat for background tasks. It has not been split into microservices.

| Layer | Technology (verified in the repo) |
|---|---|
| Frontend | React 19, Vite 8, Tailwind 4, TypeScript |
| Backend API | FastAPI, SQLModel, Pydantic Settings |
| Data | PostgreSQL (Supabase), Alembic, pgvector, LangGraph checkpoints |
| Cache, lock, rate limit, pub/sub | Redis 7 (own toolkit in `src/infrastructure/redis/`) |
| Background tasks | Celery worker + beat, Redis broker/backend (DB 0/1) |
| AI | LangGraph agent, LLM routing by phase, fallback |
| Observability | OpenTelemetry, OTel Collector, Grafana Cloud, LangSmith |
| File storage | Supabase Storage (signed URL) |
| Vector | Qdrant Cloud (RAG), ChromaDB optional |
| Authentication | Firebase Auth (users), OAuth2 client_credentials + private_key_jwt (OEM) |

## 2. Layers and dependency rules

Source: `backend/guide/api.md`, `docs/architecture.md` section 4.1.

```text
route -> service -> ports
                       ^
                       |
infrastructure --------+
```

| File in the module | Responsibility |
|---|---|
| `domain.py` | Entities, value objects, enums, pure rules. **Does not import** FastAPI, DB sessions, Redis, external SDKs |
| `models.py` (schemas) | Request/response schema, validation, serialization |
| `ports.py` | Interfaces to external systems and repositories |
| `service.py` | Orchestration of one use case; calls the domain and ports; does not create DB clients, Redis clients, or SDKs |
| `route.py` | Declares HTTP, dependencies, status codes; contains no business rules |
| `dependencies.py` | Creates services, injects dependencies |
| `errors.py` | Exceptions of the module |

Notable rules:
- Do not import the repository of one module into another; use a service or a port.
- Do not create a default `utility.py` . A function used in only one module is placed near its use; a shared function is placed in `common/` with a clear scope.
- Agent tools do not access the DB directly: each tool builds the same service that the HTTP endpoint uses, so the rule exists in one place.
- Configuration is centralized in `config.py` (Pydantic Settings, reads `.env`).

**Relation to HRM:** this structure corresponds to ADR-023…028 (a module has Domain, Interfaces, Common, Infrastructure, Features). Difference: P-146 has no SharedKernel concept and no separate mappers.

## 3. Transactional outbox

Source: `backend/guide/outbox.md`, `docs/technology/README.md`, `docs/architecture.md` section 5.10.

### 3.1 Design

- An event is written to the table `outbox_event` **in the same transaction** as the business data (`publish(session, event)` does not commit).
- After the commit, a wakeup starts the `outbox.dispatch`; Celery beat scans every 10 seconds as a safety net.
- The dispatcher claims an event with `FOR UPDATE SKIP LOCKED`, sets `lease`, commits, and then calls the handler registered by `event_type`.
- Result: `succeeded`; ordinary error → `pending` with exponential backoff and jitter; `PermanentError` or attempts exhausted → `dead`; `RetryableError(retry_after)` → `pending` at a specified time.
- Guarantees **at-least-once**. Handlers must be idempotent; the deduplication key is `ctx.event_id` or `dedup_key`.

### 3.2 Rules for names and payloads

- `event_type` is unique and does not change once data exists.
- The payload contains only ids and minimal data; the handler reads the latest data from the DB itself.
- Never put phone numbers, emails, VINs, or chat content in the payload.
- When the payload structure changes, increase `schema_version` and write an `upcast`. An event with a newer version than the current code is retried until a worker with the new version is deployed.

### 3.3 Operations

- `last_error` stores only the error class name, not the message (avoids PII and credentials).
- Event `dead` are kept; there is a command `requeue_dead(event_id)` after the cause is fixed.
- `outbox.purge` at 03:30 deletes events `succeeded` older than `OUTBOX_RETENTION_DAYS` (default 7).
- The log has `outbox.event.succeeded|retry|dead|lease_lost` and `event_id`, `event_type`, `attempt`.
- Span `outbox.handle` mang `outbox.producer_trace_id` to link back to the request that published the event.

### 3.4 Default configuration (reference for HRM)

| Variable | Default | Meaning |
|---|---|---|
| dispatch interval | 10 seconds | Scan interval of beat |
| batch size | 50 | Maximum events per dispatch |
| handler timeout | 30 seconds | Default timeout |
| lease | 120 seconds | Must be longer than the handler timeout |
| max attempts | 10 | Number of attempts |
| backoff | base 5 seconds, max 3600 seconds, jitter 50–100% | Wait `base × 2^(n-1)` |
| retention | 7 days | Keep `succeeded` |

### 3.5 Current state worth noting

The infrastructure, tests, and guide are finished, but the list of handler modules (`OUTBOX_HANDLER_MODULES`) is empty: **no business flow publishes an event yet**. The lesson: infrastructure that is finished first is not necessarily used. HRM should attach the outbox to specific use cases as soon as it is built.

## 4. Redis toolkit

Source: `backend/guide/redis.md`. The toolkit is one overall facade, fully async; only one package may import the library `redis`.

| Element | Content |
|---|---|
| Cache | Five strategies: `cache_aside`, `read_through`, `write_through`, `write_around`, `write_back` (buffer in Redis). Decorators for repositories with `ttl_jitter` (against avalanche), `cache_none` (against penetration), `stampede_lock` (against breakdown) |
| Distributed lock | Acquires several keys in one Lua script (all-or-nothing, no deadlock caused by order); random token; increasing **fencing token** to block late writes in the DB; `auto_renew` renews the TTL; not re-entrant |
| Pub/Sub | Typed topics; fire-and-forget: an offline subscriber loses messages. The document states: use a queue when processing must be guaranteed |
| Queue | Redis Streams + consumer group; at-least-once; reclaim when a worker dies; retry/nack with delay; dead-letter after `max_attempts` |
| Other | Bloom filter, sorted set, GEO (find workshops near a position) |

**Principle** (`docs/architecture.md`): PostgreSQL is the source of truth; Redis is only an aid. Failures of pub/sub, cache, or GEO lose no data; search falls back to a DB scan; the client synchronizes through REST.

**Relation to HRM:** corresponds to ADR-021 (Redis) and ADR-030 (pub/sub). Points to learn: fencing tokens for locks, and the rule that pub/sub is not a channel with guaranteed delivery.

## 5. Data access

Source: `backend/guide/data-access.md`.

- A shared repository `SQLModelRepository[Model, Id]` with CRUD, search by filter, and three kinds of paging (offset, keyset, cursor).
- A filter is a value object; column names are checked against the model before SQL is generated.
- **A repository never commits.** The service owns the transaction and commits once per unit of work.
- The primary key is always appended to the sort as a tie-breaker.

**Relation to HRM:** corresponds to ADR-029 (one use case, one transaction, opened and committed in the pipeline). Difference: HRM has a `TransactionBehavior` in MediatR; P-146 lets the service manage it.

## 6. Background jobs

Source: `docs/technology/celery-background-jobs.md`.

| Group | Examples |
|---|---|
| OEM | Synchronize all vehicles and single vehicles, retry 30 → 120 → 600 seconds |
| Maintenance reminders | Send at 08:00, dispatch due items, retry emails |
| Appointments | Cancel unconfirmed appointments, send appointment reminders |
| CRM | Send due follow-ups, close expired follow-ups |
| Outbox | `outbox.dispatch`, `outbox.purge` |

Rules stated in the document:
- Tasks with side effects use a finite `acks_late=True` and `max_retries` .
- Tasks must be **idempotent**; run only **one** beat to avoid duplicate sending.
- Side work that belongs to a business change and must not be lost uses the outbox, not a direct enqueue after commit.
- `FAIL_FAST_PUBLISH`: forces a short retry when enqueuing from a request, so that a dead Redis does not make the request hang.

**Relation to HRM:** corresponds to ADR-027. HRM chooses `BackgroundService` instead of Celery because it has only .NET and one process.

## 7. Observability and AI (reference, no effect on HRM V1)

- **OpenTelemetry**: the API and worker export OTLP to the OTel Collector; the collector filters, masks, and forwards to Grafana Cloud (Tempo, Prometheus, Loki). Full LLM traces go to LangSmith. In HRM: ADR-020.
- **PII masking**: logs, traces, and agent output pass a PII masker before export. In HRM: ADR-007 (mask data before AI).
- **LLM routing**: chooses a model by phase (coordination, question rewriting, RAG, tool approval); fallback only before the first token.
- **Versioned prompts**: a prompt is a file `.txt` in the code, with a generated lock and a test that catches a forgotten version increase.
- **OEM authentication**: OAuth2 client_credentials with private_key_jwt; webhooks are signed with a JWT bound to the body, with replay protection.

## 8. Lessons and current state

1. Finished infrastructure is not necessarily used (the outbox has no handler). HRM must attach the outbox to its first use case at once.
2. Documents per technology (`docs/technology/`) help newcomers start quickly. HRM can do the same but must record the real status (connected, not connected).
3. A repository that does not commit and a service that owns the transaction form a clear pattern; HRM chose the same direction in ADR-029.
4. Folder boundaries (`domain`, `ports`, `service`, `route`) are written down as rules but have no automatic check in the repo. HRM has put `HRM.ArchitectureTests` in its plan (see `discussions/architecture-enforcement.md`).

## 9. Mapping to HRM (.NET)

| P-146 element | HRM equivalent | Notes |
|---|---|---|
| `outbox_event` + dispatcher | `shared_outbox_message` + `OutboxDispatcher` (BackgroundService) | ADR-026 |
| `SKIP LOCKED` + lease | Same method with PostgreSQL and EF Core (`FromSqlRaw`) | Unchanged |
| `OutboxHandler`, registry | `IOutboxHandler<TEvent>` with DI | One handler for each `event_type` |
| Celery beat | `BackgroundService` + `IJob` | ADR-027 |
| Redis lock fencing | `IDistributedLock` (StackExchange.Redis) | Consider a fencing token for DB writes |
| Redis pub/sub | Real-time channel after the outbox | ADR-030 |
| Repository does not commit | `IUnitOfWork` opened in the pipeline | ADR-029 |
| `domain.py` pure | `Domain/` does not reference EF Core | ADR-028 |
| `models.py` (schema) | Request and Response DTOs | Mapper in `Common/Mappers/` (ADR-028) |
| `ports.py` | `Interfaces/` (cross-module) and `HRM.Platform.Abstractions` (infrastructure) | ADR-023, ADR-024 |
| Versioned prompts | Not in HRM V1 | Apply when AI is implemented (ADR-019) |
