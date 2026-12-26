# Prod

> Design status: TARGET V1 · Implementation status: NOT STARTED (host not chosen: DEP-Q1)

| | |
|---|---|
| Purpose | Real users: HR Onboarding, HR Admin, managers, buddies, support staff, new hires, leaving employees |
| Host | 1 Linux server, `/opt/hrm`; data location must satisfy Luật 91/2025/QH15 (Law on Personal Data Protection) and Q-15 |
| URL | `https://hrm.<company domain>` *(proposed)* |
| Deploy | Tag `vX.Y.Z` on `main` → `deploy` workflow → approval in GitHub environment `production` → `deploy.sh <sha12>` |
| ASP.NET Core environment | `Production` (`HRM_ENVIRONMENT=Production`, `HRM_ENV_NAME=prod`) |
| Data | Real personal data; backups daily and before each deploy, kept 14 days on the host + off-site copy (DEP-Q4) |
| Targets *(proposed, from NFR)* | Availability ≥ 99.5% in working hours (NFR-AVAIL-01); RPO 24 h with daily backup (lower needs WAL archiving: DEP-Q5); RTO 2 h |

## Change rules

1. Every change goes through a pull request and the `deploy` workflow. No manual edits on the server except `/opt/hrm/.env` and incident response; record either in [ops/WORKLOG.md](../ops/WORKLOG.md).
2. Release only in the window (Tuesday–Wednesday 10:00–16:00) and after the checklist in [release-and-rollback §6](../docs/release-and-rollback.md#6-checklist-before-a-prod-deploy).
3. `--skip-backup` is refused by `deploy.sh` on prod.
4. Database access for investigation: read-only role, reason written in the WORKLOG first. Never copy prod data to staging or a workstation.
5. Before the first real user: [server-setup §8](../docs/server-setup.md#8-checklist-before-prod-opens-to-real-users).

## Incident first steps

```bash
/opt/hrm/scripts/deploy.sh status                       # what runs, what ran before
grep -h "level=error" /opt/hrm/logs/*.log | tail -20     # script errors
cd /opt/hrm && docker compose --env-file .env -f docker-compose.server.yml ps
docker compose --env-file .env -f docker-compose.server.yml logs --since 30m hrm.api | tail -200
/opt/hrm/scripts/deploy.sh rollback                     # if the last release is the cause
```

## Open questions

| ID | Question |
|---|---|
| DEP-Q5 | Is RPO 24 h acceptable for V1, or is PostgreSQL WAL archiving (point-in-time recovery) required? |
