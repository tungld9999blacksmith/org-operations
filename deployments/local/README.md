# Local

> Design status: TARGET V1 · Implementation status: IMPLEMENTED (local stack and scripts exist in `src/`)

The local stack is not part of `deployments/compose`; it lives next to the code so developers can run it without a server.

| What | Where | Guide |
|---|---|---|
| Infrastructure (PostgreSQL, Redis, RedisInsight, Qdrant) | `src/docker-compose.infra.yml` | [RUN_LOCAL_DEBUG_INFRA](../../technical-notebook/RUN_LOCAL_DEBUG_INFRA.md) |
| Backend in a container | `src/docker-compose.yml` + `docker-compose.override.yml` | [RUN_LOCAL_DEBUG_BACKEND_VS2026](../../technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md) |
| Frontend | `src/hrm-web` (`npm run dev` or `docker-compose.yml`) | [RUN_LOCAL_DEBUG_FRONTEND](../../technical-notebook/RUN_LOCAL_DEBUG_FRONTEND.md) |
| Observability (LGTM + OTel Collector) | `src/observability/docker-compose.yml` | [RUN_LOCAL_DEBUG_OBSERVABILITY](../../technical-notebook/RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| Scripts `infra-stack`, `dev-stack`, `compose-build` | `src/scripts/*.ps1`, `*.sh` | [local-scripts](../../technical-notebook/local-scripts.md) |
| Aspire (`HRM.AppHost`) | `src/Host/HRM.AppHost` | [DEV_GUIDE](../../technical-notebook/DEV_GUIDE.md) |

## Trying the server stack locally

To test `deployments/compose` before touching a server (for example after changing the Caddyfile):

```bash
cd hrm
docker build -t local/hrm/hrm-api:0000000 -f src/Host/HRM.Api/Dockerfile src
docker build -t local/hrm/hrm-web:0000000 src/hrm-web
cp deployments/compose/.env.example deployments/compose/.env.local    # git-ignored by .env rule
# edit: HRM_REGISTRY=local/hrm  HRM_IMAGE_TAG=0000000  HRM_DOMAIN=localhost  HRM_ENVIRONMENT=Staging, real random passwords
docker compose --env-file deployments/compose/.env.local -f deployments/compose/docker-compose.server.yml --profile tools run --rm hrm-migrate
docker compose --env-file deployments/compose/.env.local -f deployments/compose/docker-compose.server.yml up -d
```

Caddy serves `https://localhost` with its internal certificate authority. Stop the local dev stack first if ports 80/443 are in use. `HRM_OIDC_AUTHORITY` must point to a reachable IdP, or API calls return 401.
