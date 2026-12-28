# 7. Deployment View

> Design status: TARGET V1 · Implementation status: PARTIAL (compose files, scripts, and deployment workflows are written and checked locally on 26/12/2026; no staging/prod server yet — DEP-Q1)

The source of truth for deployment is the folder [`deployments/`](../../../../deployments/README.md): server compose files, scripts, GitHub Actions workflows, release and rollback process. This section describes the **topology** and **requirements**; operating details are in `deployments/`and are not copied here.

## 7.1 Current state

| Part | Status |
|---|---|
| Frontend | SPA React (`src/hrm-web`) runs with sample data (mock store); not connected to the API |
| Backend | Module `HRM.Offboarding` only has a skeleton (`Features/` empty); no slices, entities, or migrations |
| Local | Aspire `HRM.AppHost` or Docker Compose in `src/` ([deployments/local](../../../../deployments/local/README.md)) |
| Staging, prod | No server yet. Target configuration: [`deployments/compose/docker-compose.server.yml`](../../../../deployments/compose/docker-compose.server.yml) |
| Static HTML prototype | Kept in `offboarding/prototype/` for reference; not deployed |

## 7.2 Target Architecture — Topology (ADR-015)

One Linux machine per environment, running Docker Compose, operated by one person. Only Caddy exposes ports.

```mermaid
flowchart LR
    device["Client device<br/><i>Desktop and phone browsers</i>"]
    subgraph host["Linux server [Docker Compose] — /opt/hrm"]
        subgraph edge["network edge"]
            caddy["caddy<br/><i>Caddy 2.10, TLS</i><br/>only ports 80/443"]
            web["hrm-web<br/><i>nginx</i><br/>Static SPA + proxy /api"]
        end
        api["hrm.api<br/><i>ASP.NET Core .NET 10</i><br/>REST /api/v1 + background jobs + Teams bot + MCP"]
        subgraph app["network app (internal, no Internet access)"]
            db[("postgres<br/><i>PostgreSQL 18.7</i>")]
            redis[("redis<br/><i>Redis 8.10.3, not persisted</i>")]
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

`hrm.api` is attached to both networks: `app` to reach data, `edge` to call the IdP, S3, mail, and AI.

## 7.3 Container-to-Node Mapping

| Container | Dev (Aspire `HRM.AppHost`) | Staging / Production V1 |
|---|---|---|
| SPA (`hrm-web`) | Vite dev server, proxy `/api` → `hrm-api` | Image `hrm-web:<sha>` is separate (nginx, `src/hrm-web/Dockerfile`); it is **not** copied into `wwwroot` of the API (changed from commit `1435c93`) |
| `hrm.api` | `AddProject<HRM_Api>` | Image `hrm-api:<sha>`, `restart: always`; `/health`, `/alive` is enabled with `HealthChecks:Enabled=true` and can be called only from the host |
| Migration | `Database:MigrateOnStartup=true` | Container `hrm-migrate` (`--migrate-only`) in advance `up`; `MigrateOnStartup=false` |
| Background jobs | In `hrm-api` | In `hrm.api`; Redis locks prevent duplicate runs ([redis-usage §4.1](../../../../architecture/redis-usage.md#4-uses-by-module)) |
| `postgres` | `AddPostgres("postgres").WithImageTag("18.7")` + pgAdmin | Container + volume; `backup-db.sh` daily and before each deploy |
| `redis` | `AddRedis("redis").WithImageTag("8.10.3")` + RedisInsight | Container, with a password, no AOF, `allkeys-lru` (holds only data that may be lost) |
| Vector DB | ChromaDB 1.5.9 | `qdrant` v1.19.0, with an API key |
| File storage | MinIO or local disk through `IFileStorage` | `Storage:Provider=S3` required on servers (AWS S3 in prod; region waits for Q-15) — ADR-008 |
| Reverse proxy | None | `caddy`: automatic TLS, security headers, returns 404 for `/health`, `/alive` |
| Server | Dev machine | 1 Linux machine per environment — OPEN (DEP-Q1) |

## 7.4 Deployment requirements

- The new hire portal (and leavers after the LWD) is accessed from the Internet; the internal part can be limited to the company network — OPEN (THR-ONB-Q2).
- Secrets (connection string, Redis password, S3 keys, OCR/AI, SMTP, OIDC) are only in `/opt/hrm/.env` on the server (mode 600), template in [`.env.example`](../../../../deployments/compose/.env.example). Not in GitHub, never committed.
- EF Core migrations run with `HRM.Api --migrate-only` in the container `hrm-migrate` before the new version starts. Schema changes follow expand → contract so that a rollback only needs another image ([release-and-rollback §3](../../../../deployments/docs/release-and-rollback.md#3-database-migrations)).
- Release: GitHub Actions builds two images **once** `hrm-api` and `hrm-web`, tagged with the first 12 characters of the commit SHA, and pushes them to GHCR; `deploy.sh` on the server: pull → backup → migrate → up → smoke test, with an automatic return to the previous version if the smoke test fails ([ci-cd-github](../../../../deployments/docs/ci-cd-github.md)).
- Health check `/health` (ready), `/alive` (live) are used by Docker and the smoke test; background jobs write a heartbeat to the log, an alert is raised when it is more than 5 minutes late.
- JSON logs have a `traceId` matching `ProblemDetails.traceId` (OpenTelemetry through `HRM.ServiceDefaults`); logs of the deployment scripts are in `/opt/hrm/logs` ([logging](../../../../deployments/docs/logging.md)).
- The database is backed up daily and before each deploy, kept for 14 days on the host with one copy off the host (DEP-Q4); S3 file storage has versioning on. Proposed RPO 24 hours, RTO 2 hours — to be confirmed (DEP-Q5).

## 7.5 Environments and release flow

| Environment | Deployment | Details |
|---|---|---|
| local | `src/scripts/dev-stack.ps1 up` or Aspire | [deployments/local](../../../../deployments/local/README.md) |
| staging | Automatic on push to `main` | [deployments/staging](../../../../deployments/staging/README.md) |
| prod | Tag `vX.Y.Z` on `main` + an approver in the GitHub environment `production` | [deployments/prod](../../../../deployments/prod/README.md) |

There is no separate UAT yet; HR accepts on staging with a frozen version (DEP-Q3).

## 7.6 Specific to Offboarding

- The settlement file export to Payroll (SFTP / shared folder) runs in a background job of `hrm.api` — the exact channel waits for D-OFB-05 (ADR-011). With internal SFTP, `hrm.api` needs an outbound route from the network `edge` to the Payroll machine.
- The jobs that alert after the LWD and about the payment deadline have heartbeat monitoring.
- After the LWD, leavers access the portal with a temporary account (ADR-016, NFR-SEC-06).

## Addition 22/11/2026 — environments, vector DB, observability, Teams (ADR-019–022)

Update 26/12/2026: the SPA is no longer part of the API image; staging/prod use `deployments/compose/docker-compose.server.yml` with images from GHCR, without `--build` on the server.

| Component | Dev (Aspire AppHost) | Staging / Production (Docker Compose) |
|---|---|---|
| hrm.api (job, bot Teams, MCP) | `dotnet run --project Host/HRM.AppHost` | `deploy.sh <sha>` (`ASPNETCORE_ENVIRONMENT=Staging/Production`) |
| hrm-web (SPA) | `npm run dev` (Vite, port 5173) | Image `hrm-web:<sha>` behind Caddy |
| PostgreSQL, Redis | Containers managed by AppHost | Service `postgres`, `redis` in the internal network |
| Vector DB | ChromaDB 1.5.9 (AppHost) | Qdrant v1.19.0, with an API key |
| Observability | Aspire dashboard of AppHost; optional collector + LGTM (`observability/docker-compose.yml`) | Collector → Loki, Tempo, Prometheus, Grafana; same host or separate — OPEN (DEP-Q2) |
| Langfuse | Optional, profile `langfuse` | Enabled when the AI agent is in operation; needs its own ClickHouse and MinIO |
| Teams | Dev Tunnels → `/api/messages` | Azure Bot Service → `https://<host>/api/messages` (Caddy → nginx → `hrm.api`) |

Default ports for local runs: API 5145, SPA 5173, Grafana 3000, Langfuse 3001, Prometheus 9090, Aspire dashboard (docker) 18888, collector 4317/4318, Qdrant 6333. Servers open only 80/443. Details: [hrm/src/README](../../../../src/README.md), [observability/README](../../../../src/observability/README.md).
