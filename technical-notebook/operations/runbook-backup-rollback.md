# Runbook: backup, restore, and rollback

This document replaces the runbook "load, SLO, rollback, backup" of EV Care. The load and SLO parts are kept as targets; there are no measurements yet.

> Scope: one API process, one PostgreSQL, one Redis, one Qdrant. The commands below run on a machine with Docker (local or a single server). In a cloud environment, use the equivalent services.

## 1. Service level objectives (SLO)

The targets come from the specifications and are not measured in a real environment yet:

| Indicator | Target | Source |
|---|---|---|
| Publish a process (10 people, 12 steps) | at most 5 seconds; practical target under 1 second | NFR-PERF-03, [us-001.api.md](../../onboarding/docs/specs/process-setup-and-publish/us-001.api.md) section 17 |
| Request timeout | 30 seconds (Kestrel); database command 15 seconds | us-001.api.md section 18 |
| 5xx error rate | not yet settled | — |
| Availability | not settled | — |

How to measure: traces in Tempo (`duration`), the metric `http_server_request_duration_seconds` in Prometheus ([observability](../observability/observability-usage.md)).

## 2. Back up PostgreSQL

PostgreSQL holds the most important data. Back up daily at a minimum; before each migration that changes data, make a manual backup.

### 2.1 Logical backup

```powershell
$stamp = Get-Date -Format "yyyyMMdd-HHmm"
docker exec hrm-infra-postgres-1 pg_dump -U hrm -d hrm -Fc -f /tmp/hrm.dump
docker cp hrm-infra-postgres-1:/tmp/hrm.dump ".\backup-hrm-$stamp.dump"
```

- `-Fc`: the compressed format of `pg_dump`, which can be restored with `pg_restore`.
- Backup files contain personal data. Store them where access is restricted, encrypt them at rest, and do not upload them to a shared sync folder.

### 2.2 Check the backup

A backup that has not been tested cannot be trusted. Restore it regularly into a temporary database:

```powershell
docker exec hrm-infra-postgres-1 psql -U hrm -d postgres -c "CREATE DATABASE hrm_restore_test;"
docker cp ".\backup-hrm-<stamp>.dump" hrm-infra-postgres-1:/tmp/restore.dump
docker exec hrm-infra-postgres-1 pg_restore -U hrm -d hrm_restore_test /tmp/restore.dump
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm_restore_test -c "select count(*) from hrm.onb_process;"
docker exec hrm-infra-postgres-1 psql -U hrm -d postgres -c "DROP DATABASE hrm_restore_test;"
```

The row counts must match the original database at the time of the backup.

## 3. Restore PostgreSQL

Restore only after you know the cause and have backed up the current state (even a broken one).

```powershell
# 1. stop the API so that nothing else is written
docker compose -f docker-compose.yml stop hrm.api    # from hrm/src

# 2. restore into the target database (overwrites)
docker cp ".\backup-hrm-<stamp>.dump" hrm-infra-postgres-1:/tmp/restore.dump
docker exec hrm-infra-postgres-1 pg_restore -U hrm -d hrm --clean --if-exists /tmp/restore.dump

# 3. start the API again
docker compose -f docker-compose.yml start hrm.api
```

After restoring, run `dotnet ef migrations list` (or look at `__ef_migrations_history`) to make sure that the schema version matches the running source code.

If the backup is older than the latest migration, roll the source code back to the matching version before starting the API.

## 4. Rollback migration

EF Core has no safe automatic rollback command. Do this:

1. Find the target migration (the one right before the faulty migration):

   ```powershell
   dotnet ef migrations list --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
   ```

2. Write a tested `Down()` for the faulty migration. A generated migration usually has a correct `Down()` , but not when data was changed.
3. Apply it downwards:

   ```powershell
   dotnet ef database update <TargetMigrationName> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
   ```

4. Roll the source code back to the matching commit, then build and deploy the API again.

Note:

- Do not edit a migration that is applied on a shared environment (see [database.md](../backend/guide/database.md)). Create a new corrective migration.
- This deletes columns or tables if `Down()` does so; check the data first.
- In production, prefer "roll forward": fix with a new migration instead of going back.

## 5. Rollback image

Images have version tags (see [deployment.md](deployment.md) section 3).

```powershell
# run the previous image again
docker tag hrm.api:<previous-version> hrm.api:dev
docker compose -f docker-compose.yml up -d --no-build hrm.api
```

Before rolling back an image, check the migrations: if the old version does not understand the new schema, roll the migration back first (section 4). Otherwise, the old version can fail when it reads new columns.

## 6. Redis

Redis only holds temporary data (ADR-030). When Redis loses data:

- Active job locks expire by their TTL; the job runs again on the next turn.
- The cache is read again from the source on a miss.

Redis needs no backup for business purposes. The volume `hrm_redis-data` has AOF on, only for easier debugging.

## 7. Qdrant (when AI is on)

Qdrant only contains the index of approved documents, which can be loaded again from the source. A backup is optional. To keep a collection quickly, use Qdrant snapshots ([Qdrant documentation](https://qdrant.tech/documentation/concepts/snapshots/)).

When the embedding model changes, the whole collection must be loaded again (see [vector-store.md](../backend/guide/vector-store.md)).

## 8. Common incidents

| Symptom | Cause | What to do |
|---|---|---|
| The API does not start after a migration | The migration failed midway | Read the log; check `__ef_migrations_history`; if a table is half done, restore the backup (section 3) |
| `password authentication failed` after changing the password | Old connection string | Update the secret and restart the API |
| Duplicate data after a retry | The command is not idempotent | Record it; fix the command or add an idempotency key |
| The outbox has records in `DEAD` | Permanent handler error | Fix the source data; set them back to `PENDING` after checking |

## 9. Record after an incident

Record: the time, symptoms, cause, actions taken, recovery time, and what must be fixed to prevent it from happening again. Store it in the folder `technical-notebook/operations/` (one file per incident, named by date).
