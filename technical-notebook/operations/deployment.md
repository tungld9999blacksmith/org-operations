# Deploy HRM

This document replaces the EV Care articles about Railway and Vercel. HRM has no real deployment environment yet. The repo has Dockerfiles, a compose setup close to staging, and configuration per environment. This is a base for deployment; there is no cloud infrastructure and no CI/CD pipeline (the repo has no folder `.github`).

> Status: the deployment goal is **one package for one operator** (ADR-015): one API process, one PostgreSQL, one Redis, one Qdrant, and two containers for the SPA and API. There is no separate worker.

## 1. Components

| Component | Image or source | Notes |
|---|---|---|
| API | `hrm.api` from `hrm/src/Host/HRM.Api/Dockerfile` | Three-stage build (build, publish, final). The image contains only the API; no SPA |
| SPA | `hrm-web` from `hrm/src/hrm-web/Dockerfile` | Node build, nginx-unprivileged 1.27-alpine, proxy `/api` to `hrm.api` |
| PostgreSQL | `postgres:18.7` | Schema `hrm`; migrations are applied when the API starts (see section 4) |
| Redis | `redis:8.10.3` | AOF on; distributed locks and cache |
| Qdrant | `qdrant/qdrant:v1.19.0` | Only when AI is on (`Ai:VectorStore:Provider = Qdrant`) |
| Observability | `hrm/src/observability/docker-compose.yml` | Optional; the collector joins `hrm-net` |

Compose files:

| File | Project | Role |
|---|---|---|
| `hrm/src/docker-compose.infra.yml` | `hrm-infra` | Infrastructure; creates the `hrm-net` network |
| `hrm/src/docker-compose.yml` | `hrm-backend` | `hrm.api` |
| `hrm/src/docker-compose.override.yml` | (merged into the backend) | Development variables; use only during development |
| `hrm/src/observability/docker-compose.yml` | `hrm-observability` | LGTM and collector |
| `hrm/src/hrm-web/docker-compose.yml` | `hrm-web` | SPA |

Startup order: infrastructure → backend → observability and SPA. Compose has no `depends_on` between projects; the API restarts by itself (`restart: on-failure`) if PostgreSQL is not ready.

## 2. Environment variables

Put it in a `.env` file next to compose (not committed) or in the platform's secret store.

| Variable | Environment | Notes |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | Staging, Production | Do not set `Development` here. Development enables the simulated headers |
| `ConnectionStrings__hrm` | all | PostgreSQL connection string. Required |
| `ConnectionStrings__redis` | all | Redis connection string. Required |
| `Database__MigrateOnStartup` | | `true` in Staging; **`false` in Production** (see section 4) |
| `Authentication__Authority`, `Authentication__Audience` | Staging, Production | OIDC (ADR-016). If missing, every token is rejected |
| `Ai__Enabled`, `Ai__ApiKey`, `Ai__Endpoint` | when AI is enabled | API keys go only in the secret store |
| `Ai__VectorStore__Qdrant__ApiKey` | Staging, Production | Qdrant key |
| `OTEL_EXPORTER_OTLP_ENDPOINT`, `OTEL_SERVICE_NAME` | when a collector exists | `hrm-api` is the service name |
| `Observability:CollectorEndpoint` | AppHost only | Not used in deployment |

Override in compose: `${VAR:-default}`. Do not keep the dev machine defaults (`hrm_dev_password`, `hrm_dev_qdrant_key`) in a real environment.

Constraints already in the code:

- `Authentication:DevHeader:Enabled = true` is rejected at startup outside Development (`HrmAuthenticationExtensions`).
- The behavior with a missing connection string in a real environment is not verified. Set all of `ConnectionStrings__hrm` and `ConnectionStrings__redis` before deploying.

## 3. Build image

From `hrm/src`:

```powershell
docker compose -f docker-compose.infra.yml up -d
docker compose up -d --build                 # API (uses the Development override when running locally)
cd hrm-web
docker compose up -d --build                 # SPA
```

To build the image without the Development override (as in a real deployment), use the direct command:

```powershell
docker build -f Host/HRM.Api/Dockerfile -t hrm.api:<version> .
docker build -t hrm-web:<version> hrm-web
```

Use clear version tags, never `latest` , when deploying. Keep the tag for rollback (see [runbook-backup-rollback.md](runbook-backup-rollback.md)).

API Dockerfile: the build context is `hrm/src`; `.dockerignore` excludes `Tests/`, `observability/`, `hrm-web/`, `AppHost`, documents `.md`.

## 4. Migration

| Mode | When | How |
|---|---|---|
| Automatic at startup | Staging, internal test environment | `Database__MigrateOnStartup=true`. Several API instances starting together can race to migrate; deploy only one instance |
| Manual | Production | `MigrateOnStartup=false`; run migrations as a separate step before replacing the API |

Run migrations by hand from a machine with the source code and the right connection string:

```powershell
cd hrm\src
dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
```

Or create a SQL file for the DBA to review first:

```powershell
dotnet ef migrations script --idempotent --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api -o migrate.sql
```

Rule: do not run a new migration without a backup (see the runbook).

## 5. Check after deployment

| Check | Command or address | Expected |
|---|---|---|
| Liveness | `/alive` | Mapped only in Development (see section 6) |
| Readiness | `/health` | Mapped only in Development |
| One API with data | `GET /api/v1/onboarding/processes` with authentication | `200` or `401` without a token |
| SPA | `GET /` | `200`, returns `index.html` |
| SPA proxy | `GET /api/v1/...` through the SPA port | The same result as calling the API directly |
| Migration | `__ef_migrations_history` | Has a record for the latest migration |

## 6. Health check limits

`MapDefaultEndpoints()` maps `/health` and `/alive` when `IsDevelopment()` (see `HRM.ServiceDefaults/Extensions.cs`). Reason: `/health` exposes the status of dependencies. Consequences:

- Staging and production have no HTTP endpoint for the load balancer or Docker `HEALTHCHECK` to check.
- Proposed fix: map `/alive` (independent of the infrastructure) in every environment, and keep `/health` in Development. Not done; a security decision is needed first.

## 7. Security when deploying

- Published ports: local compose opens only `127.0.0.1`. On a server, put a reverse proxy (with TLS) in front of the API and SPA; do not publish PostgreSQL, Redis, or Qdrant directly.
- TLS: `UseHttpsRedirection` is on; the proxy needs a certificate.
- Personal data: see [security-pii.md](../backend/guide/security-pii.md). Do not copy real data to a dev machine.
- Database permissions: the user `hrm` must not use superuser rights for the application; the right to create extensions (if any) is granted only for the migration step.

## 8. Not available yet

- CI/CD pipeline (build, test, scan, push images).
- Image publishing to a registry.
- TLS and domain configuration.
- Automatic backups (see the runbook).
- SPA deployment to a CDN; the SPA is currently an nginx container.
- A comparison of `openapi.yaml` and the runtime in CI.
