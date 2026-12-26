# JOURNAL — deployment decisions

Decisions that affect several components or environments: context → options → decision → consequences. Architecture decisions of the product stay in arc42 §9 of each module; this file records how those decisions are operated. Decisions marked *(proposed)* need confirmation by the team lead.

---

## 2026-12-26 — One Linux server per environment with Docker Compose

- **Context:** ADR-015 chose one deployment package for one operator. The reference project (LMS Studio `ai-operations/deployments`) runs on AWS ECS with Terraform and GitLab, which needs more people and skills than HRM has.
- **Options:** Docker Compose on one host · Kubernetes · managed container service (ECS, Azure Container Apps).
- **Decision:** Docker Compose on one Linux host per environment, PostgreSQL and Redis in containers on the same host; object storage stays external (S3, ADR-008).
- **Consequences:** Simple to run and debug; no high availability (one host is a single point of failure, accepted for V1 against NFR-AVAIL-01 in working hours). Moving to a managed platform later changes only `deployments/`, not the images.

## 2026-12-26 — GitHub Actions and GHCR *(proposed)*

- **Context:** The repository is on GitHub. The reference used GitLab CI and ECR.
- **Decision:** GitHub Actions for CI and deploy; images in GitHub Container Registry; deploy over SSH with a key per environment; GitHub environments hold server access and approval rules.
- **Consequences:** No cloud account needed for the pipeline. GitHub-hosted runners must reach the servers on port 22 (CICD-Q2); if the company network forbids it, use a self-hosted runner inside the network.

## 2026-12-26 — Build once, promote the same image

- **Decision:** Image tag = first 12 characters of the commit SHA. Staging and prod run the same image; only `/opt/hrm/.env` differs. Tags `vX.Y.Z` select which SHA goes to prod.
- **Consequences:** The SPA must not need per-environment build arguments (it calls `/api/v1` on the same origin, which holds today).

## 2026-12-26 — Migrations as a separate step, backward compatible

- **Context:** arc42 §7.4 asks to migrate before starting the new version; the code only had `Database:MigrateOnStartup`.
- **Decision:** `HRM.Api --migrate-only` applies EF Core migrations and exits; `deploy.sh` runs it in a one-off container before `up`. `MigrateOnStartup=false` on servers. Schema changes follow expand → contract ([release-and-rollback §3](../docs/release-and-rollback.md#3-database-migrations)).
- **Consequences:** Rollback = previous image on the newer schema, without restoring the database.

## 2026-12-26 — Health endpoints outside Development

- **Context:** Aspire maps `/health` and `/alive` only in Development; deploys need them on staging and prod.
- **Decision:** `HealthChecks:Enabled=true` on servers maps them; the default response has no check details; Caddy returns 404 for them from the Internet. Smoke tests call them from inside the host.
