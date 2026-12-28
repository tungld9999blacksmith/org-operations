# Technical notebook — HRM

This folder collects the technical guides for HRM backend and infrastructure developers. Start from [DEV_GUIDE.md](DEV_GUIDE.md): the index and common tasks.

## 1. Four local environments

| Environment | Runs with | Compose / how to run | Guide |
|---|---|---|---|
| **Infrastructure** | Docker | `hrm/src/docker-compose.infra.yml`: PostgreSQL 18.7, Redis 8.10.3, RedisInsight, Qdrant | [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) |
| **Backend (API)** | Visual Studio 2026 (debug) or Docker | Debug: profile `http-infra` of `HRM.Api`. Docker: `hrm/src/docker-compose.yml` | [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) |
| **Observability (LGTM)** | Docker | `hrm/src/observability/docker-compose.yml`: OTel Collector, Tempo, Loki, Prometheus, Grafana, Aspire dashboard | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| **Frontend (SPA)** | `npm run dev` (Vite, HMR) or Docker | Docker: `hrm/src/hrm-web/docker-compose.yml` | [RUN_LOCAL_DEBUG_FRONTEND.md](RUN_LOCAL_DEBUG_FRONTEND.md) |

The three compose files are three independent Docker projects, connected by the fixed network `hrm-net`. No file `include` another file.

## 2. Startup order

1. **Infrastructure**: always first. This file creates the network `hrm-net`.
2. **Backend**: Visual Studio 2026 (debug) or container.
3. **Observability**: optional, when you need traces, logs, and metrics.
4. **Frontend**: optional, when you need the UI.

## 3. Documents

| Group | Document |
|---|---|
| Starting point | [DEV_GUIDE.md](DEV_GUIDE.md) (backend) · [frontend/DEV_GUIDE.md](frontend/DEV_GUIDE.md) (frontend) |
| Frontend | [frontend/guide/](frontend/guide/): [setup-and-commands](frontend/guide/setup-and-commands.md), [project-structure](frontend/guide/project-structure.md), [packages](frontend/guide/packages.md), [coding-conventions](frontend/guide/coding-conventions.md), [api-integration](frontend/guide/api-integration.md), [testing-and-quality](frontend/guide/testing-and-quality.md) |
| Script | [local-scripts.md](local-scripts.md): `infra-stack`, `dev-stack`, `compose-build` |
| Backend | [backend/guide/](backend/guide/): [api](backend/guide/api.md), [database](backend/guide/database.md), [testing](backend/guide/testing.md), [testing-onboarding-api](backend/guide/testing-onboarding-api.md), [background-jobs](backend/guide/background-jobs.md), [outbox](backend/guide/outbox.md), [redis](backend/guide/redis.md), [vector-store](backend/guide/vector-store.md), [ai-platform](backend/guide/ai-platform.md), [security-pii](backend/guide/security-pii.md), [ocr-integration](backend/guide/ocr-integration.md), [swagger](backend/guide/swagger.md), [reference](backend/guide/reference.md) |
| Observability | [observability/observability-usage.md](observability/observability-usage.md) |
| Operations | [operations/deployment.md](operations/deployment.md), [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) |

## 4. Passwords and default values

The values below are for development machines only. They are in the repo and are not secrets:

| Variable | Default | Where it is set |
|---|---|---|
| `POSTGRES_PASSWORD` | `hrm_dev_password` | compose infra, profile `http-infra` |
| `QDRANT_API_KEY` | `hrm_dev_qdrant_key` | compose infra |

To change them: set the environment variables before running compose. Do not commit a file `.env` that contains real values.

## 5. Port table

| Service | Address on the machine | Notes |
|---|---|---|
| hrm-api (VS 2026 or container) | http://localhost:5145 | OpenAPI: `/openapi/v1.json` in Development |
| hrm-web (Vite or container) | http://localhost:5173 | Run only one of them |
| PostgreSQL | localhost:5432 | user `hrm`, database `hrm` |
| Redis | localhost:6379 | |
| RedisInsight | http://localhost:5540 | |
| Qdrant | http://localhost:6333 | |
| OTel Collector | localhost:4317 (gRPC), 4318 (HTTP) | |
| Grafana | http://localhost:3000 | |
| Aspire dashboard (observability) | http://localhost:18888 | |

All the ports above are open only for `127.0.0.1`.

## 6. General troubleshooting

- Docker Desktop is not running: `docker info` reports the error `dockerDesktopLinuxEngine`. Open Docker Desktop and wait until the engine is ready.
- A port is already in use: `Get-NetTCPConnection -LocalPort <port> -State Listen` to see the process, or stop the PostgreSQL/Redis installed on the machine.
- Error `network hrm-net not found`: you have not run `docker-compose.infra.yml`.
- After changing compose: `docker compose -f <file> up -d --build <service>`.
