# 9. Architecture Decisions

Shared ADRs for the HRM group (Onboarding, Offboarding). The Offboarding set refers to the same numbers. ADR-009…012 are defined in [offboarding arc42 section 9](../../../../offboarding/docs/architecture/arc42/09-architecture-decisions.md) (same number space); ADR-023…030 are decisions on module boundaries, communication, outbox, background jobs, transactions, and domain. Stack decided on 2026-11-22: ASP.NET Core API + React, one developer (ADR-001, 002, 004, 013–017). Code structure by the Strata architecture, AI, observability, Redis, Teams: ADR-018–022.

## ADR-001 Frontend React SPA

| | |
|---|---|
| **Context** | A frontend is needed for the app shell by role, the new hire portal, and the leaver portal. Prototype ver-2 was moved to React in `hrm/src/hrm-web` (2026-11-22). One person develops everything. |
| **Decision** | React 19 + TypeScript + Vite, SPA in `hrm/src/hrm-web`. UI: Tailwind v4, shadcn (base-nova, `@base-ui/react`), `lucide-react`. Routing: React Router 7. Server data: TanStack Query; request/response types generated from `openapi.yaml`. The static build is served by HRM.Api (ADR-015). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | `HRM.Web` (Blazor) was removed from the solution (ADR-018). SPA structure: `app/ config/ styles/ layout/ shared/ modules/` matches the backend modules. Business rules, permissions, and deadlines stay in the backend; the SPA only shows/hides. The current mock store (`src/lib/store.ts`) is replaced by queries/mutations by `operationId`. |
| **Alternatives** | Blazor: one language (C#), but the whole prototype would have to be rebuilt. Angular: a large ecosystem, but no advantage when a React version already exists. |

## ADR-002 Backend ASP.NET Core, modular monolith

| | |
|---|---|
| **Context** | The stack is decided: ASP.NET Core API + React (2026-11-22). Onboarding, Offboarding, Ticket M3, and Inspection M4 share users, tickets, the Asset ledger, and audit. |
| **Decision** | One ASP.NET Core backend (.NET 10) in `hrm/src/HRM.slnx`, each business module a class library in `Modules/` (`Onboarding`, `Offboarding`, `TicketManagement`, `Assets`, `Organization`, `IdentityAccess`, `Notifications`, `Assistant`, `TeamsIntegration`, `ComplianceInspection`); shared parts in `Shared/` and `Platform/`; `Host/HRM.Api` is the only host. One shared database schema `hrm`. Organization inside a module: ADR-018. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Cross-module transactions are simple (publish + tickets); module boundaries need discipline. |
| **Alternatives** | One microservice per module — complex operations, distributed transactions, not needed in V1. |

## ADR-003 REST + OpenAPI contract-first, Problem Details

| | |
|---|---|
| **Context** | The frontend is not decided; a stable contract is needed. |
| **Decision** | REST/JSON, OpenAPI 3.0 is the source of truth; RFC 7807 errors; `operationId` are stable; `x-roles` for authorization. |
| **Status** | Accepted |
| **Consequences** | TypeScript types for React (`openapi-typescript`) are generated from `openapi.yaml`; OpenAPI lint in CI; contract tests compare responses with the schema. |
| **Alternatives** | GraphQL — not needed yet. |

## ADR-004 PostgreSQL

| | |
|---|---|
| **Context** | Strongly relational data (process → step → result → person); transactions and unique constraints are needed. The project infrastructure already runs PostgreSQL 18.7 in `HRM.AppHost` and `docker-compose.yml`. |
| **Decision** | PostgreSQL 18.7, database `hrm`, schema `hrm`. Access through EF Core (ADR-013). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Use the type `timestamptz` for every point in time (UTC), `date` for D0/LWD, `jsonb` for audit payloads and AI suggestions; enums are stored as `text` with `CHECK`. A partial index `WHERE completed_at IS NULL` for overdue queries. |
| **Alternatives** | SQL Server — fits .NET but differs from the existing infrastructure and needs a licence. |

## ADR-005 Execution tickets use the M3 ticket platform

| | |
|---|---|
| **Context** | Approval tickets and execution tickets share the same mechanism for receiving, forwarding, deadlines, notifications, and Teams. |
| **Decision** | Onboarding/Offboarding create execution tickets on M3; the module keeps only the step ↔ ticket link and the expected results. |
| **Status** | Accepted |
| **Consequences** | Depends on the M3 development schedule; needs a ticket type "execution" (not in the M3 prototype yet). |
| **Alternatives** | Separate tickets for onboarding — duplicate functionality. |

## ADR-006 Deadlines and time status calculated in the backend

| | |
|---|---|
| **Context** | Request of 18/11: the system checks the time itself and shows what is overdue at each step. AI-2: figures are calculated by code. |
| **Decision** | Store `dueAt` (UTC) for steps, results, preparation tasks, and tickets; calculate `timeStatus` on read; the Worker scans for reminders; thresholds and the working calendar are configurable. |
| **Status** | Accepted (threshold OPEN) |
| **Consequences** | No status column that drifts; the query for "overdue" is based on `dueAt` with an index. |
| **Alternatives** | Store a status column updated by a job — drifts easily when the job is late. |

## ADR-007 AI Gateway

| | |
|---|---|
| **Context** | AI-1…AI-5, NFR-AI-01, 02, 05, 06. |
| **Decision** | Every OCR/AI call goes through one component: masks data, logs, stores suggestions waiting for Apply, timeout with fallback. Implementation: `Platform/HRM.Platform.AI` (pipeline `IChatClient`) + module `Assistant` — details in ADR-019. |
| **Status** | Accepted |
| **Consequences** | Changing the AI provider does not affect the modules; where data is processed waits for Q-15. |
| **Alternatives** | Direct calls from each module — hard to control. |

## ADR-008 Files stored on encrypted object storage

| | |
|---|---|
| **Context** | Document photos and large files; NFR-SEC-01, 03. |
| **Decision** | Encrypted object storage; the database keeps only metadata (`shared_file_object`); downloads through short-lived signed URLs issued by the backend. Access through `IFileStorage` with a single S3 API: local (dev) uses **MinIO**; production uses **AWS S3**. |
| **Status** | Accepted — 2026-11-23 (MinIO local, AWS S3 production). The AWS region waits for Q-15. |
| **Consequences** | The same code runs on MinIO and AWS S3; only the endpoint and credentials differ per environment. The AWS S3 region and the requirement to keep data inside the country need confirmation by Legal (Q-15). |
| **Alternatives** | Store BLOBs in the database — heavy backups. |

## ADR-013 EF Core 10 + Npgsql, one DbContext

| | |
|---|---|
| **Context** | One developer; versioned migrations, parameter-safe LINQ, and little repeated code are needed. `HRM.Api` already references `Aspire.Npgsql`. |
| **Decision** | EF Core 10 with the Npgsql provider. One `HrmDbContext` in `Platform/HRM.Platform.Persistence`; each module registers its entity configuration (`IEntityTypeConfiguration`) through an assembly scan. Migrations are in `Platform/HRM.Platform.Persistence/Migrations`and run as a separate job before the app starts. Table and column names are `snake_case` (`UseSnakeCaseNamingConvention`). Primary key `bigint` identity (matches `int64` of the API). Optimistic concurrency with the column `version` (`[ConcurrencyCheck]`, incremented in `SaveChanges`). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | A module does not access the `DbSet` of another module; cross reads go through application interfaces. Read queries use `AsNoTracking` and project straight to DTOs. |
| **Alternatives** | Dapper — fast, but mapping and migrations must be written by hand. One DbContext per module — cleaner separation, but the publish + ticket transaction would have to coordinate two contexts. |

## ADR-014 Application pattern: MediatR + FluentValidation by operationId

| | |
|---|---|
| **Context** | The API has 61 operations (Onboarding) and 53 (Offboarding). The solution already references MediatR 15 and FluentValidation 12. |
| **Decision** | Each `operationId` is one MediatR request (`Command` for writes, `Query` for reads) with one handler. Shared pipeline in this order: Logging → Authorization (role + scope, ADR-016) → Validation (FluentValidation) → Transaction + Outbox (Commands only). The Minimal API endpoint of the slice (ADR-018) only maps HTTP ↔ request and returns `ProblemDetails`. The pipeline is in `HRM.Platform.Infrastructure`. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Class names match the contract (`PublishProcessCommand` ↔ `publishProcess`) and are easy to trace. Business rules live in entities and policies, not in endpoints. MediatR 13+ uses a commercial licence (free for small companies) — check the terms, or replace it with an own dispatcher with the same interface. |
| **Alternatives** | One large service per module — fewer files, but long handlers that are hard to test alone. |

## ADR-015 One deployment package for one operator

| | |
|---|---|
| **Context** | One person develops and operates. NFR-AVAIL-01 requires only 99.5% during working hours. `HRM.AppHost` (Aspire) already has Postgres and Redis. |
| **Decision** | One container `hrm-api` holds: the REST API, the static build of the SPA (served at `/`, fallback to `index.html`), and the background jobs that run as `BackgroundService` (reminders, escalation, background OCR, email outbox, warnings after the LWD). Redis 8.10.3 is used for the cache and the distributed locks of the jobs (ADR-021). Development runs with Aspire (`HRM.AppHost`: Postgres, Redis, API, Vite dev server with a proxy for `/api`). Production: Docker Compose on one Linux server behind a TLS reverse proxy. |
| **Status** | Accepted — 2026-11-22 (server location: OPEN) |
| **Consequences** | Same origin, so CORS is not needed. Jobs run in the same process: the reminder state is stored in `shared_reminder_log` so that it is not lost on restart (NFR-AVAIL-02); the Redis lock prevents duplicate runs when there are several instances later. When load grows, split the jobs into a container `hrm-worker` that uses the same code (add a thin host) without changing the architecture. |
| **Alternatives** | Split Web, API, and Worker into three containers from the start — more by the book, but more operating work for one person. |

## ADR-016 OIDC authentication, authorization inside HRM

| | |
|---|---|
| **Context** | The API declares `bearerAuth` (JWT). Employees sign in with the company SSO; new hires do not have a company account yet and need a temporary account (NFR-SEC-04); leavers may need the portal after the LWD (NFR-SEC-06). |
| **Decision** | The SPA signs in with OIDC Authorization Code + PKCE at the company IdP and sends `Authorization: Bearer` to the API. New hires and leavers after the LWD use a temporary account issued by HRM (sign-in with a one-time code sent to the personal email); the token has the same format, scope `Own`. Roles and scope (Own / Team / Dept / All) are read from the HRM permission table by `sub`, not from IdP groups. |
| **Status** | Proposed — the specific IdP is OPEN (Microsoft Entra ID is proposed because the company uses Teams/Outlook) |
| **Consequences** | Authorization is checked in the Authorization pipeline (ADR-014) for every operation by `x-roles`, `x-scope` in `openapi.yaml`. Development uses a mock IdP (tokens signed with a development key) so that work does not need the company network. |
| **Alternatives** | Cookie BFF — safer for tokens in the browser but adds a proxy layer; it is possible to move to it later because the SPA and the API share an origin. |

## ADR-017 Test strategy for one person

| | |
|---|---|
| **Context** | There is no separate tester; confidence is needed when changing the shared engine (ADR-009). |
| **Decision** | Backend: xUnit; unit tests for entities, policies, and deadline calculation, `timeStatus`; integration test through `WebApplicationFactory` + Testcontainers PostgreSQL for each P1 operation (success, 400, 403, 404, 409/422); architecture tests (NetArchTest) enforce the direction of dependencies. Frontend: Vitest + Testing Library for hooks and components with logic; Playwright for 3 smoke flows (edit and publish a process, back office receives a ticket, leaver portal). CI runs `dotnet test`, `npm run build`, `npm run lint` on every push. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Test code is in `Tests/*` (folders by module) and `hrm-web/src/**/*.test.tsx`. Test codes in the traceability are `PLANNED` until there is evidence of a run. |
| **Alternatives** | Manual tests only — high regression risk when one person changes the shared engine. |

## ADR-018 Code organization: modular monolith + clean architecture + vertical slice (from Strata ADR-04)

| | |
|---|---|
| **Context** | The old solution skeleton was split into horizontal layers (`HRM.Domain`, `HRM.Application`, `HRM.Infrastructure`) plus empty module projects and a Blazor `HRM.Web`. The Strata project settled on a hybrid organization (ADR-04) that suits one person: clear module boundaries, easy to change each use case. |
| **Decision** | `hrm/src/`: `Host/` (HRM.Api is the only executable, HRM.AppHost is for development only, HRM.ServiceDefaults), `Shared/` (SharedKernel, ProcessKernel, Platform.Abstractions), `Platform/` (Persistence, Infrastructure, AI), `Modules/` (one class library per module, five folders `Domain`, `Interfaces`, `Common`, `Infrastructure`, `Features`), `Tests/` (Unit, Integration, Architecture). Each `operationId` is one slice `Features/<OperationId>/` (Command/Query, Validator, Handler, Response, Minimal API endpoint; optional MCP tool). Only `Interfaces` is public. The React frontend mirrors it: `modules/<module>/features/<feature>/presentation`, `shared/`, `layout/`, `config/`, `app/`. Details: [src/README](../../../../src/README.md), [hrm-web/README](../../../../src/hrm-web/README.md). |
| **Status** | Accepted — 2026-11-22. Replaces the part "Controller" of ADR-014. |
| **Consequences** | Differs from Strata in two points: keeps one `HrmDbContext` (ADR-013), so the `Infrastructure` of a module may reference `HRM.Platform.Persistence`; adds `HRM.ProcessKernel` as the shared kernel for the process engine (ADR-009). Folder boundaries are not enforced by the compiler → `HRM.ArchitectureTests` and ESLint `no-restricted-imports` are mandatory in CI. The old code (Blazor, horizontal layers) was moved to `_to_delete/src-legacy-2026-11-22`. |
| **Alternatives** | Keep horizontal layers — handlers and services grow with each module; several projects per module — more maintenance without more isolation. |

## ADR-019 AI platform: Microsoft.Extensions.AI, Semantic Kernel, ChromaDB/Qdrant, MCP, A2A

| | |
|---|---|
| **Context** | Checklist agent (AGT-ONB-001), ticket creation assistant in Teams (ADR-022), RAG over policies/procedures. Constraints NFR-AI-01, 02, 05, 06; the model provider is not decided (Q-15, AGT-ONB-001-Q1). |
| **Decision** | (1) **Microsoft.Extensions.AI** is the abstraction layer: `IChatClient`, `IEmbeddingGenerator` with middleware in the order mask data → Redis cache → tool calls → OpenTelemetry (GenAI) → log; the provider is reached through an OpenAI-compatible API (OpenAI, Azure OpenAI, Ollama…) and chosen by configuration `Ai:*`. (2) **Semantic Kernel** orchestrates prompts, plugins, and agents on that `IChatClient` and is used only in `Modules/Assistant/Infrastructure`. (3) **Vector store** behind the port `IKnowledgeIndex`: **ChromaDB** for dev (AppHost), **Qdrant** for staging and production (`Ai:VectorStore:Provider`). Only approved internal documents are stored, no personal data. (4) **MCP server** `/mcp` (ModelContextProtocol.AspNetCore): each slice may add a `<UseCase>Tool.cs` that sends the same command through `ISender` — permissions are checked in the handler, as for HTTP. Enabled once authentication exists (`Ai:Mcp:Enabled`). (5) **A2A**: publish the HRM agent (Agent Card) and call external agents with A2A.AspNetCore (in preview). The package is in `Platform/HRM.Platform.AI`. |
| **Status** | Accepted — 2026-11-22 (model provider and place of data processing: OPEN) |
| **Consequences** | Changing the model or vector DB changes only configuration/adapter. When AI is off (`Ai:Enabled=false`), the system does not register `IChatClient`; every flow can be done by hand (NFR-AI-05). The successor of Semantic Kernel is Microsoft Agent Framework; keep SK behind a port so that it can be replaced. The A2A SDK is in preview — enable it only when there is a specific partner agent. |
| **Alternatives** | Call the provider SDK directly — hard to change, no shared middleware. pgvector instead of Chroma/Qdrant — fewer components, an adapter can be added later. |

## ADR-020 Observability: OpenTelemetry for every signal; Aspire dashboard + LGTM + Langfuse

| | |
|---|---|
| **Context** | One operator needs to find errors quickly in development and have history in production; AI agents need tracking of prompts, tokens, and cost. |
| **Decision** | All logs, metrics, and traces go through **OpenTelemetry (OTLP)** from `HRM.ServiceDefaults` (sources `HRM.*`, M.E.AI, Semantic Kernel, MCP). Destinations: (1) **Aspire dashboard** — the AppHost in development, a container with docker; (2) **OTel Collector** → **Tempo** (traces), **Loki** (logs, native OTLP), **Prometheus** (metrics, OTLP receiver; Tempo metrics-generator remote write) → **Grafana**, run with Docker (`hrm/src/observability`); (3) **Langfuse** (self-hosted, profile `langfuse`) receives only the GenAI spans filtered by the collector, to observe AI agents. Infrastructure metrics (PostgreSQL, Redis, Qdrant) are collected by collector receivers. In development with the AppHost, set `Observability:CollectorEndpoint` to export to the dashboard and the collector in parallel. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | No separate log sink; logs carry `trace_id` so that Grafana links trace ↔ log, and exemplars link metric → trace. AI spans do not contain prompt content (`EnableSensitiveData=false`); turn content on only in the development Langfuse when needed, after masking. The LGTM + Langfuse stack uses many resources (Langfuse needs ClickHouse and MinIO) — switch Langfuse off when not working on AI. |
| **Alternatives** | Aspire dashboard only — no long retention, no alerts. Elastic/Seq — another proprietary format, not aligned with OTLP. |

## ADR-021 Redis

| | |
|---|---|
| **Context** | Redis 8.10.3 already exists in the AppHost and docker-compose. |
| **Decision** | Registered through Aspire `AddRedisDistributedCache("redis")` (IConnectionMultiplexer + IDistributedCache). Used for: distributed locks of background jobs (`IDistributedLock`, ADR-015); cache of model responses and embeddings (M.E.AI `UseDistributedCache`); short-lived read cache (working calendar, template configuration); later the SignalR backplane for several instances. Redis never holds the only copy of business data — losing Redis only makes the system slower, no data is lost. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Locks expire; jobs must tolerate being run again. Redis metrics are collected through the collector (ADR-020). |
| **Alternatives** | Locks with PostgreSQL advisory locks — enough for one instance, but Redis is already there and is also used for the cache. |

## ADR-022 Microsoft Teams channel for tickets: Chat Bot, Tab, Adaptive Card, Message Extension

| | |
|---|---|
| **Context** | Users create and process tickets (the ticket module — separate from Onboarding and Offboarding) inside Teams. |
| **Decision** | Module `Modules/TeamsIntegration` is a channel adapter that uses the **Microsoft 365 Agents SDK** in the same process as `hrm-api`, endpoint `/api/messages` , registered through Azure Bot Service. It includes: **Chat Bot** (conversation → agent `Assistant` extracts fields → prefilled Adaptive Card → the user confirms, HITL); **Adaptive Card** Universal Actions (`Action.Execute`) to create, accept, and decline tickets on the card and refresh the card for everyone; **Message Extension** (find a ticket, create a ticket from a message, unfurl HRM links); a personal **Tab** that is a React page in `hrm-web` (`/teams/tickets`) with Teams SSO. Every action calls `TicketManagement` through `Interfaces`; the app package is in `hrm/src/teams-app`. |
| **Status** | Accepted — 2026-11-22 (app registration, tenant: wait for the IdP, ADR-016) |
| **Consequences** | Ticket rules exist only in TicketManagement; Teams has no shortcut. Proactive messages need a stored ConversationReference. Development needs Dev Tunnels. Bot telemetry goes through OpenTelemetry like everything else. |
| **Alternatives** | Teams SDK (Teams AI library v2) — compact for Teams but only one channel; Power Automate — permissions and data are not controlled as in the backend. |

## ADR-023 Module boundaries and entity ownership

| | |
|---|---|
| **Context** | Onboarding, Offboarding, and TicketManagement share assignees, departments, tickets, and the Asset ledger. When a module reads or writes the tables of another module, hidden coupling grows and changing one module breaks another. |
| **Decision** | (1) Each module (`Modules/<X>`) **owns** its entities, aggregates, repositories, and tables; table names have the module prefix (`onb_`, `ofb_`, `tkt_`). Only the owner module may write to such a table. (2) Another module that needs the data injects a **public interface** in `Modules/<X>/Interfaces/`; the owner module implements this interface. The interface returns DTOs or contracts, never entities or aggregates. (3) **Shared** entities (assignees, departments, Asset ledger `shared_asset_ledger`) are placed in `Shared/HRM.SharedKernel`, with the model, entity, and repository interface. The EF implementation is in `HRM.Platform.Persistence`. Each shared table has **one owner module**, recorded in the ownership table of `05-data-model`; other modules only read. (4) The repository of an internal aggregate is in `Domain/Repositories`, of kind `internal`, not public. |
| **Status** | Accepted — decided by the project owner, 2026-11-23. |
| **Consequences** | Module boundaries are kept by rules (public interfaces, internal repositories). The compiler only blocks access between assemblies; cross-table access needs `HRM.ArchitectureTests` (xem `discussions/architecture-enforcement.md`). The role of "owner" of a shared table must be recorded in `05-data-model`. |
| **Alternatives** | Shared entities reachable only through the API of the owner module, without a SharedKernel: a stricter boundary, but every reader depends on the owner module and the number of calls grows. A better fit if services are split later. |

## ADR-024 Shared infrastructure, abstracted by interfaces

| | |
|---|---|
| **Context** | Redis, object storage (MinIO local, AWS S3 production — ADR-008), email, OpenTelemetry, and the system clock are used by several modules. If a module calls an SDK directly, changing the provider means changes in many places. |
| **Decision** | Technical infrastructure is shared by the whole project and lives in `HRM.Platform.*` (implementing adapters) and `HRM.Platform.Abstractions` (interfaces). The application layer of a module (`Domain`, `Common`, `Features`) depends only on interfaces: `IClock`, `IFileStorage`, `IEmailSender`, `IDistributedLock`, `IOutbox`, `IUnitOfWork`, `ICurrentUser`. Only `HRM.Platform.*` may reference SDKs (AWS SDK, StackExchange.Redis, Microsoft Graph). The implementation is chosen by configuration per environment. |
| **Status** | Accepted — requested by the project owner, 2026-11-23. |
| **Consequences** | Moving from MinIO to AWS S3 does not change module code. Every new technical component needs an interface before it is used. The check "no SDK reference outside Platform" goes into `HRM.ArchitectureTests`. |
| **Alternatives** | Call SDKs directly in the modules to remove a layer: faster at first but hard to replace and hard to test. |

## ADR-025 Communication between modules: synchronous calls through interfaces (V1)

| | |
|---|---|
| **Context** | V1 needs the simplest way to communicate (one developer, one process). Asynchronous communication is needed for notifications and files, but not for every call. |
| **Decision** | (1) When module A needs a function of module B, it **injects the public interface** of B (B registers it in DI) and calls it directly. (2) The implementation of the interface calls the **Handler** of B through `ISender` (MediatR), so that business rules and permission checks exist in one place only. (3) A does not call a repository, entity, or table of B. (4) Asynchronous side effects (email, notifications, files) go through the outbox (ADR-026), not a synchronous call. (5) Cross-module calls run in the same transaction (ADR-029). |
| **Status** | Accepted — requested by the project owner, 2026-11-23. Point (2) is an assumption that needs confirmation: see the section "To be confirmed" in `discussions/architecture-enforcement.md`. |
| **Consequences** | Simple, easy to debug, one transaction. Coupling between callers (A → B) remains; the dependency graph must stay free of cycles. When processes are split later, these interfaces are the points that change to HTTP or messages. |
| **Alternatives** | In-process domain events (MediatR notifications) for every interaction: looser coupling, but the business flow is fragmented and hard to follow. Message broker: one more component to operate, not needed in V1. |

## ADR-026 Transactional outbox

| | |
|---|---|
| **Context** | Publishing a process writes data and creates tickets; emails, notifications, and files must be sent. If they are sent directly after the commit, a process that dies midway loses side work, or work is sent that was never committed. |
| **Decision** | (1) The table `shared_outbox_message` (unified name; earlier specs used `outbox_message` and `shared_outbox`) is written **in the same transaction** as the business data and contains: `id`, `event_type`, `schema_version`, `aggregate_type`, `aggregate_id`, `payload` (jsonb, only ids and minimal data), `dedup_key` (unique, nullable), `status` (`PENDING`, `SUCCEEDED`, `DEAD`), `attempts`, `next_attempt_at`, `lease_until`, `last_error_type` (error class name only), `created_at`, `processed_at`, `trace_id`. (2) Interface `IOutbox.Publish(...)` only adds a row and does not commit. (3) `OutboxDispatcher` is a `BackgroundService` (ADR-027): it claims with `SELECT … FOR UPDATE SKIP LOCKED` and `lease_until`; calls the handler by `event_type`; success → `SUCCEEDED`; error → `PENDING` with backoff `base × 2^(n-1)`, jitter, at most `max`; attempts exhausted → `DEAD`. (4) Each `event_type` has exactly one handler, and **handlers must be idempotent** (at-least-once). (5) Cleanup: delete `SUCCEEDED` older than 7 days; `DEAD` are kept for investigation and can be requeued. (6) The dispatcher is woken after a commit by an in-process signal and still scans periodically as a safety net. |
| **Status** | Accepted — requested by the project owner, 2026-11-23. Based on the design of project P-146 (`backend/guide/outbox.md`), moved to .NET. |
| **Consequences** | Side work is never lost; in exchange, delivery is at-least-once with a delay of a few seconds. Every handler needs a deduplication key (`event_id` or `dedup_key`). One more table and one more worker must be monitored. Events in `DEAD` need an operating procedure. |
| **Alternatives** | Direct call after commit: simple, but work is lost on errors. Redis Streams or pub/sub as the source: no guarantee of writing in the same transaction as the data (see ADR-030). Hangfire enqueue in the same transaction: possible, but adds its own schema. |

## ADR-027 Background job

| | |
|---|---|
| **Context** | There are many scheduled and background jobs: reminders and escalation, warnings after the LWD, payment warnings, the outbox dispatcher, data cleanup, OCR processing. ADR-015 settled on one process `hrm-api`, without a separate worker. |
| **Decision** | (1) Each job is a `BackgroundService` registered in `hrm-api`. Jobs are in `Modules/<X>/Jobs/` and have a class `IJob` (name, schedule, function `RunAsync`). (2) **The job body only sends one command through `ISender`** to the handler of the owner module; a job contains no business logic. (3) Only one copy runs at a time: a distributed lock `IDistributedLock` (Redis, ADR-021) with a TTL longer than the maximum run time, renewed automatically. (4) Jobs are **idempotent**: a business key (for example `shared_reminder_log` with `(item, threshold)`) prevents repeated work. (5) Errors are retried with backoff; the log has `traceId`and no personal data. (6) List of jobs and schedules: arc42 section 8.15. |
| **Status** | Accepted — requested by the project owner, 2026-11-23. |
| **Consequences** | No additional component to operate. Jobs depend on Redis for the lock; when Redis fails, the job does not run and must raise an alert, it never runs in parallel. Jobs must be tested with a fake clock (`IClock`) and with a restart midway. |
| **Alternatives** | Hangfire: has a dashboard and retries, but adds a schema and operating work. Quartz.NET: powerful schedules, heavy configuration. Celery (P-146): Python only. BackgroundService is chosen for V1; review it if a dashboard or complex schedules are needed. |

## ADR-028 Pure Domain, EF Core configured with the Fluent API, Mappers in Common

| | |
|---|---|
| **Context** | If the Domain depends on EF Core (data annotations, EF types), business rules depend on infrastructure and are hard to test. A clear way to convert between request, domain, and response is needed. |
| **Decision** | (1) `Domain` does not reference EF Core, ASP.NET, MediatR, Redis, or SDKs; no data annotations. (2) Aggregates keep their invariants with methods and setters that are `private`. (3) Tables are mapped with `IEntityTypeConfiguration<T>` (Fluent API) in `Modules/<X>/Infrastructure/Persistence/Configurations/`. (4) **Mappers** are in `Modules/<X>/Common/Mappers/`and convert in two directions: Request → Command, Domain → Response. A mapper is module code, written explicitly (no reflection-based mapper). (5) Flow: the Endpoint receives the Request → Mapper → Command → Handler → Domain → Repository → Mapper → Response. |
| **Status** | Accepted — requested by the project owner, 2026-11-23. The choice of code generation tool for mappers (handwritten or source generator) is open in `discussions/architecture-enforcement.md`. |
| **Consequences** | The Domain can be tested without a database. A mapper must be written for each response; in exchange the code is explicit and easy to trace. |
| **Alternatives** | EF entities as the domain (anemic): fast, but violates DDD and depends on EF. AutoMapper: reflection, errors that are hard to trace. |

## ADR-029 Transaction boundaries

| | |
|---|---|
| **Context** | One operation may change several aggregates, sometimes in several modules (publishing a process creates cases and M3 tickets; completing an equipment ticket writes the Asset ledger and updates the step). A clear rule is needed for where a transaction opens and commits. |
| **Decision** | (A) **One use case = one transaction**, opened by the pipeline (`TransactionBehavior`), at Read Committed level, `SaveChangesAsync` once per use case. (B) An aggregate may be changed **only by the module that owns it**; every change goes through a handler of that module. (C) Cross-module operations: the handler of the module that starts the operation calls the interface of the other module **in the same transaction** (same `IUnitOfWork` and `HrmDbContext`); the called module does not commit. (D) Effects outside the database (email, S3, Teams, Payroll file) are not part of the transaction; they go through the outbox written in the same transaction (ADR-026). (E) Concurrency: `version` (optimistic) by default; a pessimistic lock `SELECT … FOR UPDATE` for operations that must not run at the same time (publishing, scheduling). |
| **Status** | Accepted — requested by the project owner, 2026-11-23. |
| **Consequences** | Cross-module operations are atomic. Every module must go through handlers to take part in the transaction. If the database is split later, rule (C) must change to a saga with the outbox; ADR-002 then needs a review. |
| **Alternatives** | One transaction per module with compensation on errors: flexible, but complex and not needed in V1 on one database. Distributed transactions (2PC): do not fit the current infrastructure. |

## ADR-030 Redis and pub/sub: role and limits

| | |
|---|---|
| **Context** | Notifications must be pushed in real time to open clients and to Teams (ADR-022). P-146 uses Redis pub/sub for real time and Redis Streams for queues, and defines Postgres as the source of truth. |
| **Decision** | (1) Redis is used for: cache (with TTL, never the source of truth), distributed locks (jobs, publishing), rate limits, and **pub/sub**. (2) Pub/sub is used only to **push in real time** after the outbox dispatcher has processed and committed the event. Pub/sub does not guarantee delivery, so it is not used for anything that must happen. (3) An offline client synchronizes through REST when it opens again. (4) When Redis fails, the cache falls back to the DB, an operation whose lock cannot be acquired is refused safely (no parallel run), and real time is lost for a while; no data is lost. |
| **Status** | Proposed — considered at the request of the project owner; needs confirmation. |
| **Consequences** | Real-time notifications may arrive late or not at all when Redis fails; the UI must reload data when an event arrives. No additional message broker is needed in V1. |
| **Alternatives** | Redis Streams as the main channel: stronger guarantees, but adds consumers and reprocessing. Message broker (RabbitMQ, Kafka): not needed in V1. SignalR: can be the channel to the client, decided later. |


## Decisions deferred

| Topic | Why deferred | Needed before |
|---|---|---|
| IdP for SSO | ADR-016 | Sprint 1 (Foundation) |
| AI model provider, place of data processing | ADR-019, Q-15 | Sprint 4 (agent) |
| App registration Teams, Azure Bot | ADR-022 | Sprint Teams |
| Where Langfuse and Grafana run in production | ADR-020 | Before go-live |
| AWS S3 production region | Q-15, Legal | Before Sprint 7 (documents) |
| Hosting, data residency | Q-15, company policy | Step 7, deployment |
| Source of availability | Q-28 | US-ONB-21 part (b) |
| Assistant chat | Q-27 | Release P2 |
