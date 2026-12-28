# DEV GUIDE — HRM

Starting point for backend and infrastructure developers: the index of all guides in the repo and common daily tasks. Paths in this file are relative to `hrm/technical-notebook/`.

## Table of contents

1. [Developer guide index](#1-developer-guide-index)
2. [Simulated sign-in for development](#2-simulated-sign-in-for-development)
3. [Run the local environment](#3-run-the-local-environment)
4. [Write a new use case](#4-write-a-new-use-case)
5. [Migration database](#5-migration-database)
6. [Test the Onboarding API over HTTP](#6-test-the-onboarding-api-over-http)
7. [Sync TypeScript models and sample data (`api_sync`)](#7-sync-typescript-models-and-sample-data-api_sync)
8. [Documents that do not apply to HRM](#8-documents-that-do-not-apply-to-hrm)

---

## 1. Developer guide index

### Getting started and running locally

| Document | Content |
|---|---|
| [README.md](README.md) | Four local environments and the startup order |
| [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) | Docker infrastructure: PostgreSQL, Redis, RedisInsight, Qdrant |
| [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) | Debug `HRM.Api` in Visual Studio 2026 |
| [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) | LGTM stack and OpenTelemetry Collector |
| [RUN_LOCAL_DEBUG_FRONTEND.md](RUN_LOCAL_DEBUG_FRONTEND.md) | `hrm-web`: Vite or an nginx container |
| [local-scripts.md](local-scripts.md) | Script `infra-stack`, `dev-stack`, `compose-build` (PowerShell and sh) |
| [../src/RUNNING_LOCAL_BACKEND.MD](../src/RUNNING_LOCAL_BACKEND.MD) | Running the backend, quick test flow, current scope |
| [../CLAUDE.md](../CLAUDE.md) · [../src/README.md](../src/README.md) | UI design rules; backend structure and rules |

### Backend (`backend/guide/`)

| Document | Content |
|---|---|
| [backend/guide/api.md](backend/guide/api.md) | Module structure, vertical slices, request flow, errors, authorization |
| [backend/guide/database.md](backend/guide/database.md) | PostgreSQL, EF Core, `HrmDbContext`, mapping conventions, constraints |
| [backend/guide/migrations.md](backend/guide/migrations.md) | EF Core tools: create, apply, verify migrations; commands; incidents |
| [backend/guide/background-jobs.md](backend/guide/background-jobs.md) | `BackgroundService` in the same process, distributed locks |
| [backend/guide/outbox.md](backend/guide/outbox.md) | Transactional outbox (design, not yet implemented) |
| [backend/guide/redis.md](backend/guide/redis.md) | Redis: cache, locks, pub/sub |
| [backend/guide/vector-store.md](backend/guide/vector-store.md) | `IKnowledgeIndex`, Chroma and Qdrant |
| [backend/guide/ai-platform.md](backend/guide/ai-platform.md) | AI platform: M.E.AI, Semantic Kernel, MCP, RAG; status |
| [backend/guide/security-pii.md](backend/guide/security-pii.md) | Personal data in logs, telemetry, AI; secrets |
| [backend/guide/swagger.md](backend/guide/swagger.md) | OpenAPI JSON, the `HRM.Api.http` file, error format |
| [backend/guide/testing.md](backend/guide/testing.md) | xUnit: unit, integration, architecture; status |
| [backend/guide/testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) | Manual testing of the Onboarding API: a 24-step flow |
| [backend/guide/reference.md](backend/guide/reference.md) | ADR table, library versions, official links |

### Observability

| Document | Content |
|---|---|
| [observability/observability-usage.md](observability/observability-usage.md) | Finding traces, logs, metrics; TraceQL, LogQL, PromQL; handling when no data is found |

### Operations

| Document | Content |
|---|---|
| [operations/deployment.md](operations/deployment.md) | Images, compose, environment variables, migrations, post-deployment checks |
| [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) | Backup, restore, rollback of migrations and images |

### Business rules, specifications, and contracts

| Document | Content |
|---|---|
| [../00-overview.md](../00-overview.md) · [../01-prd.md](../01-prd.md) | Overview and PRD |
| [../onboarding/docs/api/openapi.yaml](../onboarding/docs/api/openapi.yaml) | Onboarding API contract (source of truth for paths, bodies, errors) |
| [../onboarding/docs/api/README.md](../onboarding/docs/api/README.md) | API description: errors, paging, roles, AI policy |
| [../onboarding/docs/requirements/business-rules.md](../onboarding/docs/requirements/business-rules.md) | Business rules `BR-ONB-*` |
| [../onboarding/docs/specs/README.md](../onboarding/docs/specs/README.md) | Feature specifications (ff, entity, api, fe) |
| [../onboarding/docs/architecture/arc42/09-architecture-decisions.md](../onboarding/docs/architecture/arc42/09-architecture-decisions.md) | ADR-001 to ADR-030 |

### Tools and frontend

| Document | Content |
|---|---|
| [../tools/api_sync/README.md](../tools/api_sync/README.md) | Syncs TypeScript models from OpenAPI, generates sample data |
| [../src/hrm-web/CLAUDE.md](../src/hrm-web/CLAUDE.md) | Frontend commands and architecture |

### Frontend (`frontend/`)

Separate guides for `hrm-web`, starting from [frontend/DEV_GUIDE.md](frontend/DEV_GUIDE.md): commands, structure, packages, coding conventions, API calls, testing.

> Adding a new guide? Add a row to the right table above, and a link from [README.md](README.md) if it is a new environment.

---

## 2. Simulated sign-in for development

In `Development`, the API receives identity through headers (no signature, never use outside a dev machine):

```text
X-Dev-User-Id: 1
X-Dev-Roles: ONB_HR
```

- `ONB_HR`: read and write. `ONB_HR_ADMIN`: read only.
- A missing `X-Dev-User-Id` or an invalid value: `401`.
- Turned on with `Authentication:DevHeader:Enabled = true` (already on in `appsettings.Development.json`). In any other environment the application does not start.

Details and PowerShell examples: [backend/guide/testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) sections 2–3.

---

## 3. Run the local environment

Order (from `hrm\src`):

```powershell
docker compose -f docker-compose.infra.yml up -d          # 1. infrastructure
dotnet run --project Host\HRM.Api --launch-profile http-infra   # 2a. API with dotnet
# or: F5 in Visual Studio 2026 with the http-infra profile
# or: docker compose up -d --build                      # 2b. API in a container
docker compose -f observability/docker-compose.yml up -d  # 3. (optional) observability
cd hrm-web; npm run dev                                   # 4. (optional) frontend
```

Quick check: `curl http://localhost:5145/health` returns `200` when PostgreSQL and Redis are running.

Details of each environment: [README.md](README.md).

---

## 4. Write a new use case

Full process and rules: [backend/guide/api.md](backend/guide/api.md) section "How to add a use case". Summary:

1. Read the `operationId`, path, body, and error codes in [openapi.yaml](../onboarding/docs/api/openapi.yaml).
2. Put the business rule in the aggregate (returns `Result`).
3. Add a port to `Domain/Repositories` if a new query is needed; implement it in `Infrastructure/Persistence`.
4. Create `Features/<UseCase>/` with command, validator, handler, endpoint.
5. Write unit tests for the aggregate ([testing.md](backend/guide/testing.md) section 3).
6. Try it over HTTP ([testing-onboarding-api.md](backend/guide/testing-onboarding-api.md)).
7. Update the implementation status in `onboarding/docs/api/README.md` and [RUNNING_LOCAL_BACKEND.MD](../src/RUNNING_LOCAL_BACKEND.MD).

---

## 5. Migration database

After changing an entity or EF Core configuration (run from `hrm\src`, requires `dotnet-ef` 10.0.15):

```powershell
$env:ConnectionStrings__hrm = "Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password"
$env:ConnectionStrings__redis = "localhost:6379"
dotnet ef migrations add <TenMigration> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --output-dir Migrations --context HrmDbContext
```

Review the generated file before committing, then apply and verify it following [backend/guide/migrations.md](backend/guide/migrations.md). When the API starts in Development, migrations are applied automatically.

---

## 6. Test the Onboarding API over HTTP

The 24-step flow with the expected result of each step, sample bodies, and how to check the DB: [backend/guide/testing-onboarding-api.md](backend/guide/testing-onboarding-api.md).

Automated tests (unit): `dotnet test Tests\HRM.UnitTests` from `hrm\src`. Currently 16 tests. See [backend/guide/testing.md](backend/guide/testing.md).

---

## 7. Sync TypeScript models and sample data (`api_sync`)

The tool `tools/api_sync` reads `/openapi/v1.json` of the running API (in Development) and generates models for `hrm-web`. Process and rules: [CLAUDE.md](../CLAUDE.md) section 12. Detailed guide: [tools/api_sync/README.md](../tools/api_sync/README.md).

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm
python tools\api_sync\api_sync.py config     # Backend: UP?
python tools\api_sync\api_sync.py check      # which DTOs changed (exit 1 if any)
python tools\api_sync\api_sync.py sync       # generate TypeScript into hrm-web
```

Do not edit generated files by hand. Sample data for backend tests is written to `src/Tests/HRM.IntegrationTests/TestData/`, not to the frontend mock folder.

---

## 8. Documents that do not apply to HRM

The EV Care document set (`P-146/DEV_GUIDE.md`) was reviewed when this set was created. The items below were **not carried over**, for these reasons:

| Documents of EV Care | Reason | Replaced by |
|---|---|---|
| `backend/guide/SUPABASE.MD` | HRM uses PostgreSQL in Docker, not Supabase | [database.md](backend/guide/database.md) |
| `backend/guide/alembic.md`, `backend/guide/data-access.md` | Other tools (Alembic, SQLModel repository); HRM uses EF Core | [database.md](backend/guide/database.md) |
| `backend/guide/agent.md`, `backend/guide/agent-memory.md` | Agent conventions and memory specific to EV Care | [backend/guide/ai-platform.md](backend/guide/ai-platform.md) |
| `backend/guide/swagger.md` (Swagger UI section) | HRM does not install Swagger UI | [backend/guide/swagger.md](backend/guide/swagger.md) |
| `docs/technology/celery-background-jobs.md` | HRM does not use Celery | [backend/guide/background-jobs.md](backend/guide/background-jobs.md) |
| `docs/technology/llm-routing-and-fallback.md`, `docs/technology/prompt-management.md` | Not needed yet; recorded in the "not yet" section | [backend/guide/ai-platform.md](backend/guide/ai-platform.md) section 8 |
| `docs/technology/oem-m2m-auth.md` | No vehicle-manufacturer system | — |
| `docs/technology/observability.md` | Duplicates the observability setup guide | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| `docs/observability/OBSERVABILITY_SETUP.md`, `LOCAL_TESTING_GUIDE.md` | Duplicates `RUN_LOCAL_DEBUG_OBSERVABILITY.md` | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| `docs/observability/GRAFANA_ALERTING.md`, `AGENT_COST_LATENCY.md` | No alerts or agents to measure yet | Recorded in [observability-usage.md](observability/observability-usage.md) section 7 |
| `docs/deployments/RAILWAY_*`, `VERCEL_*` | HRM does not use Railway or Vercel | [operations/deployment.md](operations/deployment.md) |
| `docs/RUN_LOCAL_BACKEND*.md`, `RUN_FIREBASE_REAL.md` | Firebase and Railway are not used | [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) |
| `docs/runbooks/LOAD_SLO_ROLLBACK_BACKUP.md` | Rewritten for PostgreSQL and Docker | [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) |
| `backend/guide/qdrant.md` | Rewritten for `IKnowledgeIndex` | [backend/guide/vector-store.md](backend/guide/vector-store.md) |
| `backend/guide/outbox.md`, `redis.md`, `api.md`, `reference.md`, `testing.md` | Exists, rewritten for HRM | Same names in `backend/guide/` |
| `docs/guide/`, `docs/specs/`, `docs/architecture/` | Skipped as requested | — |
| `docs/product/`, `docs/designs/`, `docs/plans/`, `docs/reports/`, `docs/WORKSHOP_*.md` | Business, reports and plans specific to EV Care | HRM business: [../01-prd.md](../01-prd.md), [../onboarding/](../onboarding/) |
| `DEV_GUIDE.md` sections 2–6 (vehicle-maker mock, `find`, Gmail onboarding, RAG sources) | Tied to a vehicle-maker mock and VinFast data | [testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) |
