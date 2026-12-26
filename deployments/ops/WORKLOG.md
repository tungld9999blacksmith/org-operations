# WORKLOG — deployments

One line per release, rollback, restore, server change or manual action on a shared environment. Newest day first. The detailed log of each script run is on the server and attached to the GitHub run ([logging.md](../docs/logging.md)); this file is the short, permanent record.

Format:

```
## YYYY-MM-DD
- [prod] Release v1.3.0 (sha 3f2a1bc04d9e) — deploy 10:05, smoke pass 10:07, approver: <name>, run <id>.
- [staging] Rollback to 9f8e7d6c5b4a after failed migration check (incident <ref>).
- [prod] .env: rotated REDIS_PASSWORD; redeployed same sha.
```

Do not write secrets, personal data or customer names here.

---

## 2026-12-26

- [repo] Added `deployments/`: server compose (`caddy`, `hrm-web`, `hrm.api`, `postgres`, `redis`, `qdrant`, `hrm-migrate`), `Caddyfile`, `.env.example`, scripts `deploy`, `smoke-test`, `backup-db`, `restore-db`; docs for server setup, CI/CD, release and rollback, logging.
- [repo] Added `.github/workflows/ci.yml` (backend, frontend, docs, deploy-config) and `deploy.yml` (GHCR images by SHA, staging on `main`, prod on tag with approval).
- [code] `HRM.Api --migrate-only` for one-off migrations; `HealthChecks:Enabled` to expose `/health`, `/alive` outside Development (hidden from the Internet by Caddy).
- [check] Local: `bash -n` on all scripts, `docker compose config` on the server compose, backend 49 unit tests pass, frontend lint and build pass, docs link check 0 broken.
- [fix] Server compose now passes `Storage:*` (S3 required); before, files would have been written inside the container and lost on redeploy.
- [docs] arc42 §7 of Onboarding and Offboarding rewritten to match the code and `deployments/` (separate `hrm-web` image, `--migrate-only`, Caddy, networks, S3).
- [env] No staging or prod server exists yet. Next: choose the host (DEP-Q1), follow [server-setup](../docs/server-setup.md), configure GitHub environments ([ci-cd-github §3](../docs/ci-cd-github.md#3-secrets-and-variables)).
