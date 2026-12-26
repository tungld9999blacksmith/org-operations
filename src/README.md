# HRM — source code

ASP.NET Core (.NET 10) backend and React (Vite) frontend of HRM. The architecture follows [ADR-018](../onboarding/docs/architecture/arc42/09-architecture-decisions.md) and is organized the same way as Strata (ADR-04): **modular monolith + clean architecture inside each module + vertical slices for use cases + shared kernel**.

| Level | Style | Where |
|---|---|---|
| System | Modular monolith | One class library per business module in `Modules/`; one process `HRM.Api` |
| Module | Clean architecture | Five folders `Domain`, `Interfaces`, `Common`, `Infrastructure`, `Features` |
| Use case | Vertical slice | `Features/<UseCase>/`: command/query, validator, handler, response, endpoint |
| Shared concepts | DDD shared kernel | `Shared/HRM.SharedKernel`, `Shared/HRM.ProcessKernel`, `Shared/HRM.Platform.Abstractions` |

## 1. Directory tree

```text
hrm/src/
├── HRM.slnx                         # solution, grouped into Host / Shared / Platform / Modules / Tests folders
├── Directory.Build.props            # net10.0, nullable, InternalsVisibleTo for test projects
├── docker-compose.yml               # same as staging/prod: hrm-api (with SPA), postgres, redis, qdrant + include observability
├── Host/
│   ├── HRM.Api/                     # the ONLY production executable: Program.cs, middleware, auth, background jobs, serves the SPA (wwwroot)
│   ├── HRM.AppHost/                 # development only (Aspire): PostgreSQL, Redis, hrm-api, Vite dev server
│   └── HRM.ServiceDefaults/         # Aspire: OpenTelemetry, health check, resilience
├── Shared/
│   ├── HRM.SharedKernel/            # Entity, AggregateRoot, IDomainEvent, Result, Error, ErrorCodes — no business logic
│   ├── HRM.Common/                  # pure technical code, technology-independent: Specification, FilterCondition, SortField,
│   │                                # offset/keyset/cursor paging, IDatabaseRepository, abstract GenericRepository
│   ├── HRM.ProcessKernel/           # process engine shared by Onboarding/Offboarding (ADR-009): milestones, offsets, steps, TimeStatus
│   └── HRM.Platform.Abstractions/   # infrastructure ports: IClock, IOutbox, IUnitOfWork, ICurrentUser, IFileStorage, IEmailSender,
│                                    # IDistributedLock; ICommand/IQuery; IEndpoint
├── Platform/
│   ├── HRM.Platform.Persistence/    # the single HrmDbContext (ADR-013), schema hrm, applies EF configuration from module assemblies
│   │                                # Repositories/: SqlRepository<TEntity,TId> (EF Core + PostgreSQL ILIKE/LIKE)
│   ├── HRM.Platform.Infrastructure/ # adapters: clock, Redis lock, email (Graph), file storage, MediatR pipeline, OutboxDispatcher
│   └── HRM.Platform.AI/             # M.E.AI (IChatClient + middleware), Semantic Kernel, Chroma/Qdrant, MCP server, A2A
├── Modules/                         # each module = 1 class library HRM.<Module>
│   ├── IdentityAccess/              # users, roles, data scope, OIDC, temporary accounts (OTP)
│   ├── Organization/                # employees, departments, managers, working calendar, busy calendar
│   ├── Assets/                      # Asset register (IAssetLedger)
│   ├── TicketManagement/            # M3 tickets (execution; approval later)
│   ├── Onboarding/
│   ├── Offboarding/
│   ├── Notifications/               # email, in-app notifications; consumes integration events
│   ├── Assistant/                   # AI suggestions (HITL), Semantic Kernel agents, RAG, A2A agent publishing
│   ├── TeamsIntegration/            # Teams channel for tickets: Chat Bot, Adaptive Card, Message Extension (Tab in hrm-web)
│   └── ComplianceInspection/        # inspection, timesheet explanations (later phase)
├── Tests/
│   ├── HRM.UnitTests/               # domain + handlers with fake ports
│   ├── HRM.IntegrationTests/        # endpoints + real PostgreSQL (Testcontainers)
│   └── HRM.ArchitectureTests/       # dependency rules for modules, folders, slices (NetArchTest)
├── observability/                   # OTel Collector, Loki, Tempo, Prometheus, Grafana, Aspire dashboard, Langfuse (docker)
├── teams-app/                       # Teams app package (manifest, icon)
└── hrm-web/                         # React frontend — see hrm-web/README.md
```

Every module has the same layout:

```text
Modules/Onboarding/                  # class library HRM.Onboarding
├── HRM.Onboarding.csproj
├── Domain/                          # aggregate, value object, domain event, domain service; Repositories/ (interface repository, internal, ADR-023)
├── Interfaces/                      # the ONLY public part: API interfaces for other modules and integration events (infrastructure ports live in HRM.Platform.Abstractions, ADR-024)
├── Common/                          # shared by several features in the module; Mappers/ (Request ↔ Command ↔ Response, ADR-028)
├── Infrastructure/                  # EF Core configuration, repositories, adapters implementing ports
├── Jobs/                            # BackgroundService sends commands to handlers through ISender (ADR-027)
├── Features/<UseCase>/              # one slice per use case
└── OnboardingModule.cs              # AddOnboardingModule() and MapOnboardingEndpoints()
```

## 2. Dependency rules

| Folder / project | May depend on |
|---|---|
| `Domain` | `HRM.SharedKernel`; `HRM.ProcessKernel` (Onboarding, Offboarding only) |
| `Interfaces` | `Domain`, `HRM.SharedKernel`, `HRM.Platform.Abstractions` |
| `Common` | `Domain`, `Interfaces` |
| `Infrastructure` | `Domain`, `Interfaces`, `Common`, `HRM.Platform.Abstractions`, `HRM.Platform.Persistence` |
| `Features` | `Domain`, `Interfaces`, `Common`, `HRM.Platform.Abstractions` — **never** `Infrastructure` or `HRM.Platform.Persistence` |
| `Jobs` | `Features` (only sends commands through `ISender`; contains no business logic, does not call `Domain` or `Infrastructure` directly) |
| Other modules | Only the `Interfaces` of this module |
| `HRM.Platform.*` | References no module |
| `HRM.Api` | Every module (only calls `Add<Module>Module()`, `Map<Module>Endpoints()`), `HRM.Platform.Infrastructure` |

- **Visibility:** each module is one assembly, so the compiler does not separate the folders. Types in `Domain`, `Common`, `Infrastructure`, `Features` are `internal`; only `Interfaces` are `public`. `HRM.ArchitectureTests` checks the table above in CI.
- **Communication between modules (ADR-025):** synchronous calls go through a public interface in `Interfaces` (for example `IStepTicketCallback`, `IAssetLedger`, `IBusinessCalendar`); the interface implementation calls the owning module's Handler through `ISender`. They share the `HrmDbContext` and therefore the same transaction (ADR-029). Asynchronous calls go through the outbox (ADR-026), not through direct integration events.
- **One HrmDbContext:** unlike Strata (each module owns its persistence), HRM keeps one context (ADR-013) so that cross-module operations such as completing a ticket + writing the asset ledger + updating a step run in one transaction. Each module only declares `IEntityTypeConfiguration` trong `Infrastructure/Persistence/` of its own; tables have a prefix per module (`onb_`, `ofb_`, `tkt_`, `shared_`).
- **`HRM.ProcessKernel`** is the shared kernel agreed between Onboarding and Offboarding. It contains shared building blocks only; specific rules (notice periods, new hire documents) stay in the module.

## 3. Vertical slice

Example `completeTicket` (module TicketManagement):

```text
Modules/TicketManagement/
├── Domain/ExecutionTicket.cs                    # aggregate: Accept, Decline, Dispatch, Complete
├── Interfaces/
│   ├── Ports/ITicketRepository.cs
│   ├── IStepTicketCallback.cs                   # implemented by the source module (Onboarding/Offboarding)
│   └── Events/TicketCompletedIntegrationEvent.cs
├── Infrastructure/Persistence/
│   ├── ExecutionTicketConfiguration.cs          # tkt_ticket table, version column
│   └── TicketRepository.cs
└── Features/CompleteTicket/
    ├── CompleteTicketCommand.cs                 # ICommand<ExecutionTicketResponse>; name = operationId + Command
    ├── CompleteTicketValidator.cs               # FluentValidation: asset code format, duplicate codes
    ├── CompleteTicketHandler.cs                 # caller scope, ticket.Complete(), IAssetLedger, callback, outbox
    ├── ExecutionTicketResponse.cs
    └── CompleteTicketEndpoint.cs                # MapPost("/tickets/execution/{ticketId}/complete")
```

```csharp
// Features/CompleteTicket/CompleteTicketEndpoint.cs (illustration)
internal sealed class CompleteTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/tickets/execution/{ticketId:long}/complete",
                async (long ticketId, CompleteTicketBody body, ISender sender, CancellationToken ct) =>
                    (await sender.Send(new CompleteTicketCommand(ticketId, body.AssetCodes, body.Note), ct)).ToHttpResult())
            .WithName("completeTicket")
            .WithTags("Tickets")
            .RequireAuthorization();
}
```

Slice rules:

- One command/query, one handler, one response, one endpoint file; every command has a validator.
- Request name = `operationId` in OpenAPI + `Command`/`Query`; `.WithName(operationId)` so that the generated OpenAPI matches the contract.
- Endpoints contain no business logic: map HTTP → request, `Result` → HTTP (`ToHttpResult()` in `Common/`, ProblemDetails + `errorCode` + `violations[]`).
- Handlers do not use EF Core, `DbContext`, or HTTP types. Data scope is checked in the handler through `ICurrentUser` and the module's ports.
- A slice does not call another slice. Logic shared by ≥ 2 slices moves to `Domain`, `Common` or behind a port.
- Side effects (email, notifications) go through the outbox in the same transaction.
- Mappers that convert Request ↔ Command ↔ Response live in `Common/Mappers/` (ADR-028). The Domain does not know the DTOs.

MediatR pipeline (ADR-014): Logging → Authorization (roles) → Validation → Transaction + Outbox. Located in `HRM.Platform.Infrastructure`, registered by `AddPlatform()`.

## 4. Single entry point

`Host/HRM.Api/Program.cs` is the single entry point: `AddPlatform()` → `Add<Module>Module()` for each module → `MapGroup("/api/v1")` → `Map<Module>Endpoints()` → `MapFallbackToFile("index.html")` for the SPA. Background jobs (outbox, reminders, status changes after LWD) are `BackgroundService` registered in the same process, with a Redis lock (ADR-015, ADR-027). There is no separate Worker project.

## 5. Redis, AI, observability, Teams

| Topic | Approach | ADR |
|---|---|---|
| **Outbox** | Table `shared_outbox_message` is written in the same transaction; `OutboxDispatcher` (BackgroundService) claims with `SKIP LOCKED`, handler idempotent. | 026 |
| **Redis** | `AddRedisDistributedCache("redis")`: job lock (`IDistributedLock`), model/embedding response cache, short-lived read cache. Pub/sub only pushes realtime messages after the outbox has committed. It never holds the only copy of data. | 021, 030 |
| **Microsoft.Extensions.AI** | `IChatClient`/`IEmbeddingGenerator`, middleware: data masking → Redis cache → tool calls → OpenTelemetry → log. OpenAI-compatible provider, configuration `Ai:*`. | 019 |
| **Semantic Kernel** | `AddKernel()` on `IChatClient`; plugins and agents only in `Modules/Assistant/Infrastructure`. | 019 |
| **Vector DB** | Port `IKnowledgeIndex`: ChromaDB in development (AppHost), **Qdrant** in staging and production (`Ai:VectorStore:Provider`, `appsettings.{Staging,Production}.json`). | 019 |
| **MCP** | `/mcp` (Streamable HTTP). Slices add `<UseCase>Tool.cs` (`[McpServerToolType]`) that send the same command — permissions are checked in the handler. Enable with `Ai:Mcp:Enabled` once authentication is in place. | 019 |
| **A2A** | Agent Card + task endpoint for the agents of `Assistant` (A2A.AspNetCore, preview). | 019 |
| **OpenTelemetry** | `HRM.ServiceDefaults` collects logs, metrics and traces (sources `HRM.*`, M.E.AI, SK, MCP) → OTLP. AppHost: Aspire dashboard; add `Observability:CollectorEndpoint` to export to the collector in parallel. Docker: collector → Loki/Tempo/Prometheus/Grafana + Aspire dashboard + Langfuse. | 020 |
| **Langfuse** | AI agent observability: the collector filters GenAI spans and sends them to `/api/public/otel`. `observability/langfuse`, profile `langfuse`. | 020 |
| **Teams** | `Modules/TeamsIntegration` (Microsoft 365 Agents SDK), `/api/messages`; Tab = trang React `/teams/tickets`; package `teams-app/`. | 022 |

Custom telemetry names: `ActivitySource`/`Meter` `HRM.<Module>`; never write prompts or personal data to spans or logs.

## 6. Running

| Mode | Command |
|---|---|
| Full development (Aspire) | `dotnet run --project Host/HRM.AppHost` — opens the dashboard, runs PostgreSQL, Redis, hrm-api, Vite |
| Infrastructure only | `docker compose up postgres redis` then `dotnet run --project Host/HRM.Api` and `npm run dev` in `hrm-web` |
| Dev + Grafana | `docker compose -f observability/docker-compose.yml up -d`, set the AppHost user secret `Observability:CollectorEndpoint=http://localhost:4317` |
| Development + Langfuse | add `--profile langfuse` and `OTELCOL_EXTRA_CONFIG=/etc/otelcol/langfuse.yaml` (see `observability/.env.example`) |
| Similar to staging / production | `docker compose up -d --build` — the Dockerfile builds the SPA into `wwwroot`; Qdrant, the collector and LGTM run alongside |

## 7. Still to add in Sprint 1

Packages not declared yet because the version has to be chosen with network access: `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.EntityFrameworkCore.Design` (migration), `EFCore.NamingConventions` (snake_case) or a custom convention, `FluentValidation.DependencyInjectionExtensions`, `Testcontainers.PostgreSql`, `Microsoft.AspNetCore.Mvc.Testing`, `NetArchTest.Rules`; Teams: `Microsoft.Agents.Hosting.AspNetCore`, `Microsoft.Agents.Extensions.Teams` (same version). Docker image tags are pinned — check them again before upgrading (Aspire dashboard, Langfuse, ChromaDB). MediatR 13+ uses a commercial license (free for individuals and small businesses) — configure `LicenseKey` or consider a custom dispatcher.
