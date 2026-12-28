# C2 — Container

> **Purpose:** show the runtime units of HRM · Offboarding and how they communicate.
>
> Design status: TARGET V1 (stack fixed on 22/11/2026) · Implementation status: PROTOTYPE ONLY (React with sample data; the backend only has a solution skeleton)

Shares the containers with Onboarding ([C2 Onboarding](../../../../onboarding/docs/architecture/c4/02-container.md)); adds the settlement file export channel to Payroll.

```mermaid
flowchart TB
    staff(["HR, managers, C&B, Accounting, IT, Administration"])
    leaver(["Leavers, handover recipients"])
    teamsUser(["Teams users"])

    subgraph platform["HRM [Software System Boundary]"]
        direction TB
        spa["React SPA<br/><i>[React 19, Vite — ADR-001, 018]</i><br/>App shell by role, portals, Teams Tab.<br/>Static build, served by hrm-api"]
        api["hrm-api<br/><i>[ASP.NET Core .NET 10 — ADR-002, 015, 018]</i><br/>REST /api/v1, /api/messages (Teams bot),<br/>/mcp, A2A; background jobs; OpenTelemetry"]
        database[("PostgreSQL 18.7<br/><i>schema hrm — ADR-004</i>")]
        cache[("Redis 8.10.3<br/><i>job locks, cache — ADR-021</i>")]
        vector[("Vector DB<br/><i>ChromaDB (dev) · Qdrant (staging, prod) — ADR-019</i>")]
        files[("File storage<br/><i>MinIO (local) · AWS S3 (prod) — ADR-008</i>")]
    end

    subgraph obs["Observability [Docker — ADR-020]"]
        direction TB
        collector["OTel Collector"]
        lgtm["Loki · Tempo · Prometheus → Grafana"]
        aspire["Aspire dashboard"]
        langfuse["Langfuse<br/><i>AI agent</i>"]
    end

    idp["Company IdP (OIDC)"]
    teams["Microsoft Teams + Azure Bot Service"]
    llm["Model AI<br/><i>OpenAI-compatible API</i>"]
    mail["Email (Graph / SMTP)"]
    agents["External AI client / agent<br/><i>MCP, A2A</i>"]
    payroll["Payroll (settlement file)"]

    staff --> spa
    leaver --> spa
    teamsUser --> teams
    spa -- "REST / HTTPS, Bearer JWT" --> api
    spa -- "OIDC Auth Code + PKCE" --> idp
    teams -- "Activity (bot, message extension, card action)" --> api
    agents -- "MCP / A2A (HTTPS)" --> api
    api -- "EF Core / Npgsql" --> database
    api -- "RESP" --> cache
    api -- "REST" --> vector
    api -- "HTTPS, signed URLs" --> files
    api -- "M.E.AI IChatClient (masked data)" --> llm
    api -- "Graph (outbox)" --> mail
    api -- "Bot Connector (proactive messages)" --> teams
    api -- "Export file (D-OFB-05)" --> payroll
    api -- "OTLP: log, metric, trace" --> collector
    collector --> lgtm
    collector --> aspire
    collector -- "span GenAI" --> langfuse

    style spa fill:#1168bd,color:#fff
    style api fill:#1168bd,color:#fff
    style database fill:#1168bd,color:#fff
    style cache fill:#1168bd,color:#fff
    style vector fill:#1168bd,color:#fff
    style files fill:#1168bd,color:#fff
    style collector fill:#438dd5,color:#fff
    style lgtm fill:#438dd5,color:#fff
    style aspire fill:#438dd5,color:#fff
    style langfuse fill:#438dd5,color:#fff
```

## Responsibilities

| Container | Technology | Responsibility | Code | Status |
|---|---|---|---|---|
| React SPA | React 19, TypeScript, Vite, Tailwind v4, shadcn, React Router 7, TanStack Query (ADR-001, 018) | UI by role, portals, Teams Tab; calls the API according to `operationId`; does not decide permissions, does not calculate due dates | `hrm/src/hrm-web` (`app/ config/ shared/ layout/ modules/`) | PROTOTYPE ONLY (sample data, target structure applied) |
| hrm-api | ASP.NET Core .NET 10, Minimal API + MediatR, EF Core, M.E.AI, Semantic Kernel, MCP, M365 Agents SDK (ADR-002, 013, 014, 018, 019, 022) | REST, authentication, authorization, business logic by slice, `dueAt`/`timeStatus`, audit; static SPA; Teams bot; MCP/A2A; background jobs | `hrm/src/Host/HRM.Api` + `Modules/*` + `Platform/*` | Skeleton built (no slices yet) |
| Background jobs (in hrm-api) | `BackgroundService` + Redis locks (ADR-015, 021) | Reminders, escalation, ticket acceptance deadline, background OCR, email / Teams outbox | `Platform/HRM.Platform.Infrastructure` | NOT STARTED |
| PostgreSQL | 18.7 (ADR-004) | Business data, audit, outbox | `Platform/HRM.Platform.Persistence/Migrations` | Schema design only |
| Redis | 8.10.3 (ADR-021) | Job locks, model/embedding cache, read cache | AppHost, docker-compose | Infrastructure available |
| Vector DB | ChromaDB 1.5.9 (dev, AppHost) · Qdrant 1.19.0 (staging, prod, docker-compose) (ADR-019) | RAG index for policies and procedures | `Platform/HRM.Platform.AI/Knowledge` | Adapter written, no data yet |
| File storage | MinIO (local), AWS S3 (production) through `IFileStorage` (ADR-008) | Personal documents, files | `Platform/HRM.Platform.Infrastructure/Files` | NOT STARTED |
| OTel Collector + LGTM + Aspire dashboard | OpenTelemetry Collector, Loki, Tempo, Prometheus, Grafana, Aspire dashboard (ADR-020) | Collects and stores logs, metrics, traces; dashboards, trace ↔ log links | `hrm/src/observability` | Configuration written |
| Langfuse | Self-hosted Langfuse v3 (ADR-020) | AI agent observability: GenAI spans, tokens, cost, evaluation | `hrm/src/observability/langfuse` (profile `langfuse`) | Configuration written |

## Architecture Rules

- Only `hrm-api` access PostgreSQL, Redis, the vector DB, file storage, and AI models; the SPA and Teams hold no business rules.
- Every entry point (REST, Teams bot, MCP, A2A, job) sends the same command through `ISender`; permissions and scope are checked in the pipeline + handler (ADR-014, 016).
- Models are called only through `IChatClient` with masked data (NFR-AI-02); the vector DB contains only approved internal documents.
- All logs, metrics, and traces go through OpenTelemetry; prompt content and personal data are not written to telemetry.
- Background jobs never send letters that a person has not sent (BR-ONB-10).

## Current State

- `hrm/src/hrm-web`: React runs with sample data and has moved to the structure `modules/` (22/11/2026).
- `hrm/src/`: skeleton `Host/ Shared/ Platform/ Modules/ Tests/`, AppHost starts PostgreSQL, Redis, ChromaDB, Vite; `docker-compose.yml` adds Qdrant and the observability stack. There are no entities, migrations, or slices yet.

**Next:** [C3 — Component](03-component.md).
