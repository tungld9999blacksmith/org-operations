# Logging — where every log goes

> Design status: TARGET V1 · Implementation status: PARTIAL (script logs and container log rotation are configured in the files; nothing runs on a server yet)

Three kinds of log, each with one place and one retention period.

| Log | Written by | Where | Format | Kept |
|---|---|---|---|---|
| **Deploy and operations log** | `deployments/scripts/*.sh` | Server: `/opt/hrm/logs/<UTC time>-<env>-<action>.log`; CI: artifact `deploy-log-<run id>` | One line per event: `<UTC ISO time> level=<info\|warn\|error> key=value …` | Server 90 days (cron); CI artifact 90 days |
| **Deploy history** | `deploy.sh` | Server: `/opt/hrm/state/deploy-history.log` | `<time> <env> <tag> <success\|failed> <actor>` | Forever (small); never edit by hand — `deploy.sh rollback` reads it |
| **Application log** | `hrm.api` (OpenTelemetry, ADR-020), `hrm-web` (nginx), `caddy` (JSON access log) | `docker compose logs`; with the observability stack: Loki via the OTel Collector | JSON; `traceId` matches `ProblemDetails.traceId` | Docker json-file: 5 × 20 MB per container; Loki: per observability config |
| **Release record** | People | [ops/WORKLOG.md](../ops/WORKLOG.md) | One line per release, rollback, restore | In git |
| **Workstation script output** | Scripts run by hand from a workstation | [deployments/logs/](../logs/README.md) | Same as the deploy log | Git-ignored; delete freely |

## 1. Deploy log example

```
2027-01-12T03:04:55Z level=info start action=deploy env=prod host=hrm-prod-01 user=deploy log=/opt/hrm/logs/20270112T030455Z-prod-deploy.log
2027-01-12T03:04:55Z level=info deploy plan env=prod from=9f8e7d6c5b4a to=3f2a1bc04d9e registry=ghcr.io/<owner>/hrm actor=<github user> run 123456
2027-01-12T03:04:55Z level=info preflight disk_free_gb=61
2027-01-12T03:04:56Z level=info step=pull
2027-01-12T03:05:40Z level=info step=backup
2027-01-12T03:05:52Z level=info backup done file=hrm-prod-20270112T030540Z-pre-deploy-3f2a1bc04d9e.dump bytes=48213377
2027-01-12T03:05:52Z level=info step=migrate
2027-01-12T03:06:05Z level=info step=up
2027-01-12T03:06:12Z level=info step=smoke
2027-01-12T03:06:30Z level=info check=api_alive result=pass
…
2027-01-12T03:06:41Z level=info smoke result=pass
2027-01-12T03:06:41Z level=info deploy result=success env=prod tag=3f2a1bc04d9e
```

Search on the server: `grep -h "level=error" /opt/hrm/logs/*.log | tail`.

## 2. Rules

- Never log secrets or personal data. The scripts print tags, file names and sizes only; `.env` is sourced, never echoed.
- Application logs follow the masking rule of the modules (`SEC-ONB-006`, [Onboarding data model](../../onboarding/docs/05-data-model.md#audit-payload-security)): no ID numbers, bank accounts or document images.
- Audit records are not logs. They live in `shared_audit_log` in PostgreSQL (insert only, NFR-AUD-01) and are backed up with the database.

## 3. Reading application logs on the server

```bash
cd /opt/hrm
docker compose --env-file .env -f docker-compose.server.yml logs --since 30m hrm.api
docker compose --env-file .env -f docker-compose.server.yml logs -f caddy | grep '"status":5'
```
