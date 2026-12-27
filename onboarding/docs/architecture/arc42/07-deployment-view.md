# 7. Deployment View

> Design status: TARGET V1 · Implementation status: PARTIAL (compose files, scripts, and the deployment workflow were written and checked locally on 2026-12-26; no staging/prod server yet — DEP-Q1)

The source of truth for deployment is the folder [`deployments/`](../../../../deployments/README.md): server compose files, scripts, GitHub Actions workflow, release and rollback procedures. This section describes the **topology** and the **requirements**; operating details are in `deployments/`and are not repeated here.

## 7.1 Current state

| Part | Status |
|---|---|
| Frontend | SPA React (`src/hrm-web`) runs with sample data (mock store); not connected to the API |
| Backend | FEAT-ONB-001 has a backend (15 slices, migration `InitialOnboarding`); the other features do not |
| Local | Aspire `HRM.AppHost` or Docker Compose in `src/` ([deployments/local](../../../../deployments/local/README.md)) |
| Staging, prod | No server yet. Target configuration: [`deployments/compose/docker-compose.server.yml`](../../../../deployments/compose/docker-compose.server.yml) |
| Static HTML prototype | Kept in `onboarding/prototype/` for reference; not deployed |

## 7.2 Target Architecture — Topology (ADR-015)

One Linux machine per environment running Docker Compose, operated by one person. Only Caddy opens ports to the outside.

```mermaid
flowchart LR
    device["Client device<br/><i>Desktop and phone browsers</i>"]
    subgraph host["Linux server [Docker Compose] — /opt/hrm"]
        subgraph edge["network edge"]
            caddy["caddy<br/><i>Caddy 2.10, TLS</i><br/>the only ports 80/443"]
            web["hrm-web<br/><i>nginx</i><br/>static SPA + proxy /api"]
        end
        api["hrm.api<br/><i>ASP.NET Core .NET 10</i><br/>REST /api/v1 + background jobs + Teams bot + MCP"]
        subgraph app["network app (internal, no Internet)"]
            db[("postgres<br/><i>PostgreSQL 18.7</i>")]
            redis[("redis<br/><i>Redis 8.10.3, not persistent</i>")]
            qdrant[("qdrant<br/><i>Qdrant v1.19.0</i>")]
        end
        migrate["hrm-migrate<br/><i>runs once per deploy</i><br/>HRM.Api --migrate-only"]
    end
    idp["Company IdP<br/><i>OIDC</i>"]
    s3[("File storage<br/><i>AWS S3 (prod), encrypted</i>")]
    mail["Email / Teams"]
    ai["OCR / AI"]
    ghcr["GHCR<br/><i>image by commit SHA</i>"]

    device -->|"HTTPS"| caddy
    caddy -->|"HTTP"| web
    web -->|"/api/*"| api
    device -->|"OIDC"| idp
    api -->|"TCP 5432"| db
    api -->|"TCP 6379"| redis
    api -->|"HTTP 6333"| qdrant
    migrate -->|"TCP 5432"| db
    api -->|"HTTPS, short-lived signed URLs"| s3
    api -->|"SMTP / Graph"| mail
    api -->|"HTTPS through AI Gateway"| ai
    host -.->|"docker pull"| ghcr
```

`hrm.api` joins both networks: `app` to reach the data, `edge` to call the IdP, S3, mail, and AI.

## 7.3 Container-to-Node Mapping

| Container | Dev (Aspire `HRM.AppHost`) | Staging / Production V1 |
|---|---|---|
| SPA (`hrm-web`) | Vite dev server, proxy `/api` → `hrm-api` | Image `hrm-web:<sha>` separate (nginx, `src/hrm-web/Dockerfile`); **not** copied into `wwwroot` of the API (changed in commit `1435c93`) |
| `hrm.api` | `AddProject<HRM_Api>` | Image `hrm-api:<sha>`, `restart: always`; `/health`, `/alive` enabled with `HealthChecks:Enabled=true` and reachable only from inside the host |
| Migration | `Database:MigrateOnStartup=true` | Container `hrm-migrate` (`--migrate-only`) first `up`; `MigrateOnStartup=false` |
| Background jobs | In `hrm-api` | In `hrm.api`; a Redis lock prevents duplicate runs ([redis-usage §4.1](../../../../architecture/redis-usage.md#4-uses-by-module)) |
| `postgres` | `AddPostgres("postgres").WithImageTag("18.7")` + pgAdmin | Container + volume; `backup-db.sh` daily and before each deploy |
| `redis` | `AddRedis("redis").WithImageTag("8.10.3")` + RedisInsight | Container, with password, no AOF, `allkeys-lru` (holds only data that can be lost) |
| Vector DB | ChromaDB 1.5.9 | `qdrant` v1.19.0, with API key |
| File storage | MinIO or a local disk through `IFileStorage` | `Storage:Provider=S3` required on the server (AWS S3 in prod; the region waits for Q-15) — ADR-008 |
| Reverse proxy | None | `caddy`: automatic TLS, security headers, returns 404 for `/health`, `/alive` |
| Server | Development machine | 1 Linux machine per environment — OPEN (DEP-Q1) |

## 7.4 Deployment requirements

- The new hire portal (and leavers after the LWD) is reached from the Internet; the internal part may be limited to the company network — OPEN (THR-ONB-Q2).
- Secrets (connection strings, Redis password, S3 keys, OCR/AI, SMTP, OIDC) exist only in `/opt/hrm/.env` on the server (mode 600), template in [`.env.example`](../../../../deployments/compose/.env.example). Do not put them in GitHub and do not commit them.
- EF Core migrations run with `HRM.Api --migrate-only` in the container `hrm-migrate` before the new version starts. Schema changes follow the expand → contract principle, so a rollback only needs to change the image ([release-and-rollback §3](../../../../deployments/docs/release-and-rollback.md#3-database-migrations)).
- Release: GitHub Actions builds **once** two images `hrm-api` and `hrm-web`, tagged with the first 12 characters of the commit SHA, and pushes them to GHCR; `deploy.sh` on the server pull → backup → migrate → up → smoke test, and returns to the previous version if the smoke test fails ([ci-cd-github](../../../../deployments/docs/ci-cd-github.md)).
- Health check `/health` (readiness), `/alive` (liveness) are used by Docker and the smoke test; background jobs write a heartbeat to the log, and a heartbeat more than 5 minutes late raises an alert.
- JSON logs have `traceId` matching `ProblemDetails.traceId` (OpenTelemetry through `HRM.ServiceDefaults`); logs of the deployment script are in `/opt/hrm/logs` ([logging](../../../../deployments/docs/logging.md)).
- The database is backed up daily and before each deploy, kept 14 days on the host with one copy off the host (DEP-Q4); the S3 file storage has versioning on. Proposed RPO 24 hours, RTO 2 hours — waiting for a decision (DEP-Q5).

## 7.5 Environments and release flow

| Environment | Deployment | Details |
|---|---|---|
| local | `src/scripts/dev-stack.ps1 up` or Aspire | [deployments/local](../../../../deployments/local/README.md) |
| staging | Automatic on a push to `main` | [deployments/staging](../../../../deployments/staging/README.md) |
| prod | Tag `vX.Y.Z` on `main` + a reviewer in the GitHub environment `production` | [deployments/prod](../../../../deployments/prod/README.md) |

There is no separate UAT; HR accepts on staging with a frozen version (DEP-Q3).

## 7.6 Onboarding only

- The new hire portal (`/portal`) uses temporary accounts (NFR-SEC-04); same host as the internal part.
- Background OCR: a job in `hrm.api`, triggered by an outbox event; uploads are rate-limited per user with Redis ([redis-usage §4.3, §4.6](../../../../architecture/redis-usage.md#4-uses-by-module)).
- Document photos exist only on S3 and are read with short-lived signed URLs after a scope check ([threat model T-08](../../security/threat-model.md)).

## Addition 2026-11-22 — environments, vector DB, observability, Teams (ADR-019–022)

Update 2026-12-26: the SPA is no longer inside the API image; staging/prod use `deployments/compose/docker-compose.server.yml` with images from GHCR, no `--build` on the server.

| Element | Dev (Aspire AppHost) | Staging / Production (Docker Compose) |
|---|---|---|
| hrm.api (job, bot Teams, MCP) | `dotnet run --project Host/HRM.AppHost` | `deploy.sh <sha>` (`ASPNETCORE_ENVIRONMENT=Staging/Production`) |
| hrm-web (SPA) | `npm run dev` (Vite, port 5173) | Image `hrm-web:<sha>` behind Caddy |
| PostgreSQL, Redis | Containers managed by the AppHost | Service `postgres`, `redis` in the internal network |
| Vector DB | ChromaDB 1.5.9 (AppHost) | Qdrant v1.19.0, with API key |
| Observability | Aspire dashboard of the AppHost; optionally add collector + LGTM (`observability/docker-compose.yml`) | Collector → Loki, Tempo, Prometheus, Grafana; same host or separate — OPEN (DEP-Q2) |
| Langfuse | Optional, profile `langfuse` | Enabled when the AI agent is in operation; needs its own ClickHouse and MinIO |
| Teams | Dev Tunnels → `/api/messages` | Azure Bot Service → `https://<host>/api/messages` (Caddy → nginx → `hrm.api`) |

Default ports for a local run: API 5145, SPA 5173, Grafana 3000, Langfuse 3001, Prometheus 9090, Aspire dashboard (docker) 18888, collector 4317/4318, Qdrant 6333. On the server only 80/443 are open. Details: [hrm/src/README](../../../../src/README.md), [observability/README](../../../../src/observability/README.md).
