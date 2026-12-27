# C2 — Container

> **Purpose:** show the runtime units of HRM · Onboarding and how they communicate.
>
> Design status: TARGET V1 (stack decided 2026-11-22) · Implementation status: PROTOTYPE ONLY (React with sample data; the backend has only a solution skeleton)

Onboarding is a module of the HRM system; the containers below are shared with Offboarding, Ticket (M3), and Inspection (M4). By ADR-015, the SPA, API, and background jobs run in one container `hrm-api` so that one person can operate them; vector DB, observability stack, and the Teams channel follow ADR-019, 020, 022.

```mermaid
flowchart TB
    staff(["HR, HR Admin, manager, buddy, support"])
    nh(["New hire"])
    teamsUser(["Teams users"])

    subgraph platform["HRM [Software System Boundary]"]
        direction TB
        spa["React SPA<br/><i>[React 19, Vite — ADR-001, 018]</i><br/>App shell by role, portals, Teams tab.<br/>Static build, served by hrm-api"]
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

    staff --> spa
    nh --> spa
    teamsUser --> teams
    spa -- "REST / HTTPS, Bearer JWT" --> api
    spa -- "OIDC Auth Code + PKCE" --> idp
    teams -- "Activity (bot, message extension, card action)" --> api
    agents -- "MCP / A2A (HTTPS)" --> api
    api -- "EF Core / Npgsql" --> database
    api -- "RESP" --> cache
    api -- "REST" --> vector
    api -- "HTTPS, signed URL" --> files
    api -- "M.E.AI IChatClient (masked data)" --> llm
    api -- "Graph (outbox)" --> mail
    api -- "Bot Connector (proactive messages)" --> teams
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
| React SPA | React 19, TypeScript, Vite, Tailwind v4, shadcn, React Router 7, TanStack Query (ADR-001, 018) | UI by role, portals, Teams tab; calls the API by `operationId`; does not decide permissions, does not calculate deadlines | `hrm/src/hrm-web` (`app/ config/ shared/ layout/ modules/`) | PROTOTYPE ONLY (sample data, target structure applied) |
| hrm-api | ASP.NET Core .NET 10, Minimal API + MediatR, EF Core, M.E.AI, Semantic Kernel, MCP, M365 Agents SDK (ADR-002, 013, 014, 018, 019, 022) | REST, authentication, authorization, business logic by slice, `dueAt`/`timeStatus`, audit; static SPA; Teams bot; MCP/A2A; background jobs | `hrm/src/Host/HRM.Api` + `Modules/*` + `Platform/*` | Skeleton built (no slices yet) |
| Background jobs (in hrm-api) | `BackgroundService` + Redis lock (ADR-015, 021) | Reminders, escalation, ticket acceptance deadlines, background OCR, email / Teams outbox | `Platform/HRM.Platform.Infrastructure` | NOT STARTED |
| PostgreSQL | 18.7 (ADR-004) | Business data, audit, outbox | `Platform/HRM.Platform.Persistence/Migrations` | Schema design only |
| Redis | 8.10.3 (ADR-021) | Job locks, model/embedding cache, read cache | AppHost, docker-compose | Infrastructure available |
| Vector DB | ChromaDB 1.5.9 (dev, AppHost) · Qdrant 1.19.0 (staging, prod, docker-compose) (ADR-019) | RAG index for policies and procedures | `Platform/HRM.Platform.AI/Knowledge` | Adapter written, no data yet |
| File storage | MinIO (local), AWS S3 (production) through `IFileStorage` (ADR-008) | Personal documents, files | `Platform/HRM.Platform.Infrastructure/Files` | NOT STARTED |
| OTel Collector + LGTM + Aspire dashboard | OpenTelemetry Collector, Loki, Tempo, Prometheus, Grafana, Aspire dashboard (ADR-020) | Collect and store logs, metrics, traces; dashboards, trace ↔ log links | `hrm/src/observability` | Configuration written |
| Langfuse | Langfuse v3 self-hosted (ADR-020) | Observability of AI agents: GenAI spans, tokens, cost, evaluation | `hrm/src/observability/langfuse` (profile `langfuse`) | Configuration written |

## Architecture Rules

- Only `hrm-api` accesses PostgreSQL, Redis, the vector DB, file storage, and AI models; the SPA and Teams hold no business rules.
- Every entry point (REST, Teams bot, MCP, A2A, job) sends the same command through `ISender`; permissions and scope are checked in the pipeline + handler (ADR-014, 016).
- Models are called only through `IChatClient` with masked data (NFR-AI-02); the vector DB contains only approved internal documents.
- All logs, metrics, and traces go through OpenTelemetry; prompt content and personal data are never written to telemetry.
- Background jobs never send a letter that a person has not clicked to send (BR-ONB-10).

## Current State

- `hrm/src/hrm-web`: React runs with sample data and has been moved to the structure `modules/` (22/11/2026).
- `hrm/src/`: skeleton `Host/ Shared/ Platform/ Modules/ Tests/`, the AppHost starts PostgreSQL, Redis, ChromaDB, and Vite; `docker-compose.yml` adds Qdrant and the observability stack. There are no entities, migrations, or slices yet.

**Next:** [C3 — Component](03-component.md).
