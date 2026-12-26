# deployments/ — how HRM is built, released and run across environments

> Design status: TARGET V1 · Implementation status: PARTIAL (compose file, scripts and GitHub workflows written and validated locally on 2026-12-26; no server has been provisioned and no deploy has run yet)

`src/` holds the code and the local Docker Compose files for development. `deployments/` holds what happens after a merge: building images, putting them on a server, releasing, rolling back, and the record of what was done.

Topology decision: one Linux server per environment running Docker Compose, operated by one person (ADR-015, [arc42 §7](../onboarding/docs/architecture/arc42/07-deployment-view.md)). Images are built once by GitHub Actions and promoted unchanged.

```
deployments/
├── README.md                      this file: environment map, release flow, schedule
├── local/README.md                pointer to the local stack (src/docker-compose*.yml, src/scripts)
├── staging/README.md              purpose, users, configuration, rules per environment
├── prod/README.md
├── compose/
│   ├── docker-compose.server.yml  the stack on a server: caddy, hrm-web, hrm.api, postgres, redis, qdrant, hrm-migrate
│   ├── Caddyfile                  TLS, security headers, /health hidden from the Internet
│   └── .env.example               every variable the server needs (copy to /opt/hrm/.env)
├── scripts/                       run on the server (bash); CI calls them over SSH
│   ├── deploy.sh                  pull → backup → migrate → up → smoke → record; auto-rollback on failed smoke
│   ├── smoke-test.sh              post-deploy checks
│   ├── backup-db.sh               pg_dump + verify + prune
│   ├── restore-db.sh              restore a dump (asks for confirmation)
│   └── _lib.sh                    logging, env loading, deploy history
├── docs/
│   ├── server-setup.md            prepare a new Linux server once
│   ├── ci-cd-github.md            workflows, secrets, environments, branch → environment
│   ├── release-and-rollback.md    release steps, promote, rollback, hotfix, checklist
│   └── logging.md                 where every log goes and how long it is kept
├── ops/                           WORKLOG (what was done), JOURNAL (decisions), plans/ (risky changes)
└── logs/                          output of scripts run by hand on a workstation (git-ignored)
```

Workflows: [`.github/workflows/ci.yml`](../.github/workflows/ci.yml), [`.github/workflows/deploy.yml`](../.github/workflows/deploy.yml).

## 1. Environments

| Env | Purpose | Users | Runs on | Deploy | Data |
|---|---|---|---|---|---|
| **local** | Develop and debug | Developers | Docker Desktop on the workstation | `src/scripts/dev-stack.ps1 up` ([local](local/README.md)) | Fictional, generated |
| **staging** | Integration, QA, demo to HR | Developers, QA, HR product owner | 1 Linux server *(host OPEN)* | Automatic on every push to `main` | Fictional or anonymised |
| **prod** | Real users | HR, managers, support staff, new hires, leaving employees | 1 Linux server *(host OPEN)* | Tag `vX.Y.Z` on `main` + approval | Real personal data |

A separate UAT environment is not planned for V1: HR acceptance happens on staging with a frozen tag ([staging §Rules](staging/README.md#rules)). Add one when HR needs to test while developers keep merging (DEP-Q3).

Details: [staging](staging/README.md) · [prod](prod/README.md) · [local](local/README.md).

## 2. From code to environment

```
feature/* ──PR──► main ──push──► [ci] build + test + docs checks
                                 [deploy] build images :<sha12> → GHCR ──► STAGING (automatic) ──► smoke
                                                                              │
                              tag vX.Y.Z on a main commit ──► [deploy] same images ──► approval ──► PROD ──► smoke
hotfix/* ──PR──► main ──► staging ──► tag vX.Y.Z+1 ──► PROD
```

- **Build once, promote the same image.** The tag is the first 12 characters of the commit SHA. The image on prod is byte-for-byte the image that passed staging.
- **Configuration differs only by environment variables** in `/opt/hrm/.env`. The SPA has no per-environment build arguments (it calls `/api/v1` on the same origin).
- **Migrations run before the new version starts**, as a separate one-off container (`hrm-migrate`, `HRM.Api --migrate-only`). They must be backward compatible so that a rollback can run the previous image on the newer schema ([release-and-rollback §3](docs/release-and-rollback.md#3-database-migrations)).

## 3. What runs on a server

| Container | Image | Exposed | Notes |
|---|---|---|---|
| `caddy` | `caddy:2.10-alpine` | 80, 443 | TLS, headers; returns 404 for `/health`, `/alive` |
| `hrm-web` | `ghcr.io/<owner>/hrm/hrm-web:<sha>` | internal | nginx: SPA + proxy `/api` → `hrm.api` |
| `hrm.api` | `ghcr.io/<owner>/hrm/hrm-api:<sha>` | internal | ASP.NET Core .NET 10; background jobs inside (ADR-027) |
| `hrm-migrate` | same as `hrm.api` | — | Profile `tools`; run once per deploy |
| `postgres` | `postgres:18.7` | internal network only | Backups by `backup-db.sh` |
| `redis` | `redis:8.10.3` | internal network only | No persistence by design ([redis-usage §6](../architecture/redis-usage.md#6-operations)) |
| `qdrant` | `qdrant/qdrant:v1.19.0` | internal network only | Vector store (ADR-019) |

Not on the server: identity provider (company OIDC), object storage (AWS S3 in production, ADR-008), mail and Teams, AI provider. The observability stack (`src/observability`) is optional per environment (DEP-Q2).

## 4. Schedule and routines

| Task | How often | Recorded in |
|---|---|---|
| Release to prod | Per sprint (proposed: every 2 weeks), Tuesday–Wednesday 10:00–16:00 | [ops/WORKLOG.md](ops/WORKLOG.md) |
| Database backup | Daily 02:00 (cron, [server-setup §6](docs/server-setup.md#6-scheduled-jobs)) and before every deploy | Script log on the server |
| Restore drill on staging | Every quarter | [ops/WORKLOG.md](ops/WORKLOG.md) |
| OS and image updates (PostgreSQL minor, Redis, Caddy) | Monthly: staging first, prod one week later | [ops/WORKLOG.md](ops/WORKLOG.md) |
| Review of decisions that span environments | When made | [ops/JOURNAL.md](ops/JOURNAL.md) |

## 5. Open questions

| ID | Question |
|---|---|
| DEP-Q1 | Which host runs staging and prod (company data centre or cloud VM; region must match Q-15 for personal data)? |
| DEP-Q2 | Does prod run the observability stack on the same server, on a separate one, or not at all in V1? |
| DEP-Q3 | Is a separate UAT environment needed for HR acceptance? |
| DEP-Q4 | Off-site copy of backups: where, and who holds the key? |
