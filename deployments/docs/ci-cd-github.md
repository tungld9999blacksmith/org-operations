# CI/CD with GitHub Actions

> Design status: TARGET V1 · Implementation status: PARTIAL (workflows written; GitHub environments and secrets not configured; no run yet)

Two workflows in `.github/workflows/` (the repository root is `hrm/`).

## 1. `ci.yml` — every pull request and every push to `main`

| Job | What it checks | Fails when |
|---|---|---|
| `backend` | `dotnet restore`, `build`, `test` on `src/HRM.slnx` (.NET 10); lists vulnerable packages | Build error or a failing test |
| `frontend` | `npm ci`, `npm run lint`, `npm run build` in `src/hrm-web` | Lint error or build error |
| `docs` | `tools/docs/check-links.mjs` on `onboarding`, `offboarding`, `architecture`, `deployments`; `tools/docs/gen-permissions.mjs --check` | A broken relative link or anchor (CLAUDE.md §11.4); permission matrix out of date with `openapi.yaml` |
| `deploy-config` | `bash -n` and `shellcheck --severity=warning` on `deployments/scripts`; `docker compose config` on the server compose file | Script syntax or compose error |

State on 2026-12-26 (run locally): backend 49 unit tests pass; `HRM.IntegrationTests` and `HRM.ArchitectureTests` contain no tests yet; frontend lint and build pass; docs checks pass.

Not in CI yet: `tools/api_sync check` (needs a running backend to read `/openapi/v1.json`; CLAUDE.md §12.1). Proposed: start the API in the job with a PostgreSQL service container and run `check` (CICD-Q1).

## 2. `deploy.yml` — build once, deploy many

| Trigger | Build | Deploy to | Approval |
|---|---|---|---|
| Push to `main` | `hrm-api` and `hrm-web` images tagged `<sha12>` → GHCR | `staging` | None |
| Push of tag `vX.Y.Z` | Skipped when the images for that SHA exist (normal case: the commit was built on `main`) | `production` | Required reviewers on the GitHub environment |
| Manual run (`workflow_dispatch`) | None | `staging` or `production`, input SHA or `rollback` | Same rule as the environment |

Steps of the `deploy` job:

1. Validate the tag (`[0-9a-f]{7,40}` or `rollback`). Inputs reach the shell only through environment variables.
2. Copy `docker-compose.server.yml`, `Caddyfile` and `scripts/*.sh` to `/opt/hrm` on the server.
3. Log the server in to GHCR with a read-only token.
4. Run `deploy.sh <tag>` over SSH ([release-and-rollback §2](release-and-rollback.md#2-what-deploysh-does)).
5. Download the newest deploy log from the server and attach it to the run as an artifact (kept 90 days).

Image names: `ghcr.io/<owner in lower case>/hrm/hrm-api:<sha12>` and `…/hrm-web:<sha12>`.

## 3. Secrets and variables

Configure two GitHub environments: `staging` and `production`. Each holds its own values.

| Name | Kind | Content |
|---|---|---|
| `HRM_SSH_HOST` | Secret | Server host name |
| `HRM_SSH_USER` | Secret | `deploy` |
| `HRM_SSH_KEY` | Secret | Private key created in [server-setup §4](server-setup.md#4-ssh-access-for-ci) |
| `HRM_SSH_KNOWN_HOSTS` | Secret | Output of `ssh-keyscan` for the host |
| `HRM_GHCR_READ_USER` | Secret | GitHub user or bot that owns the read token |
| `HRM_GHCR_READ_TOKEN` | Secret | Fine-grained or classic token with `read:packages` only |
| `HRM_PUBLIC_URL` | Variable | `https://hrm-staging.<domain>` / `https://hrm.<domain>` (shown on the run) |

Application secrets (database, Redis, OIDC, AI) are **not** in GitHub. They live only in `/opt/hrm/.env` on each server.

## 4. Environment protection

| Environment | Rule |
|---|---|
| `staging` | Deployment branches: `main` only |
| `production` | Deployment branches and tags: tags `v*.*.*` only; required reviewers: at least one person who did not create the tag; wait timer 0 |

Repository settings: protect `main` (pull request required, `ci` checks required); only maintainers may push tags `v*`.

## 5. Open questions

| ID | Question |
|---|---|
| CICD-Q1 | Run `api_sync check` in CI with a backend started in the job? |
| CICD-Q2 | Are GitHub-hosted runners allowed to reach the servers over SSH, or is a self-hosted runner inside the company network required? |
| CICD-Q3 | Image scanning (Trivy or GitHub's Dependabot for containers) before push? |
