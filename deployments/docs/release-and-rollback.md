# Release and Rollback

> Design status: TARGET V1 · Implementation status: PARTIAL (scripts written and checked for syntax; not yet run on a server)

## 1. Release to prod

| # | Step | Who | Check |
|---|---|---|---|
| 1 | Staging runs the commit to release; QA and the HR product owner accept it | QA, HR PO | Acceptance criteria of the sprint pass on staging |
| 2 | Fill the checklist in §6 | Release owner | All boxes ticked |
| 3 | Create the tag on that commit: `git tag -a v1.3.0 <sha> -m "Release 1.3.0" && git push origin v1.3.0` | Release owner | `deploy` workflow starts and waits for approval |
| 4 | Approve the `production` deployment in GitHub | A second person | — |
| 5 | Watch the run; read the deploy log artifact | Release owner | `deploy result=success`, smoke checks `pass` |
| 6 | Open the site, sign in, open one onboarding and one offboarding case | Release owner | Pages load; no error toast |
| 7 | Write one line in [ops/WORKLOG.md](../ops/WORKLOG.md) | Release owner | Version, SHA, time, approver, run id |

Release window: Tuesday–Wednesday 10:00–16:00. No release on Friday afternoon or the day before a holiday.

## 2. What `deploy.sh` does

```
preflight (≥ 5 GB free, docker ok, tag valid)
  → pull images for <tag>
  → backup database (pg_dump, verified with pg_restore --list)        skipped on first deploy
  → migrate (docker compose run --rm hrm-migrate → HRM.Api --migrate-only)
  → up -d (caddy, hrm-web, hrm.api, postgres, redis, qdrant)
  → smoke-test.sh
  → success: record "<time> <env> <tag> success <actor>" in /opt/hrm/state/deploy-history.log
  → failure: record "failed", start the previous successful tag again, smoke it, exit 1
```

Every run writes `/opt/hrm/logs/<UTC time>-<env>-deploy.log` ([logging.md](logging.md)).

## 3. Database migrations

The previous image must keep working on the new schema, because a rollback does not undo migrations. Use **expand → migrate → contract** across two releases:

| Change | Release N (expand) | Release N+1 (contract) |
|---|---|---|
| Add a column | Add it nullable or with a default; code writes it | Make it `NOT NULL` if needed |
| Rename a column | Add the new column; write both; read the new one | Drop the old column |
| Drop a column or table | Stop reading and writing it | Drop it |
| Change an enum value | Add the new value; map the old one | Remove the old value |

A migration that cannot follow this rule needs a plan in [ops/plans/](../ops/plans/_TEMPLATE.md) with a restore step and a maintenance window.

## 4. Rollback

| Situation | Action | Data |
|---|---|---|
| Smoke test fails during deploy | Automatic: `deploy.sh` starts the previous tag | Schema stays at the new version (expand rule makes this safe) |
| Problem found after a successful deploy | GitHub → `deploy` workflow → Run → environment, tag `rollback`; or on the server `/opt/hrm/scripts/deploy.sh rollback` | Same as above |
| Rollback to a specific older SHA | Run the workflow with that SHA | Check that the SHA is not older than the last contract migration |
| Data corrupted by the new version | Stop `hrm.api`, then `restore-db.sh <pre-deploy dump>` ([§5](#5-restore-the-database)) | Data written since the backup is lost; announce it |

`deploy.sh rollback` uses the second-newest successful entry in the history. Running it twice in a row switches back and forth between the two newest versions.

## 5. Restore the database

```bash
ls -t /opt/hrm/backups | head            # find the pre-deploy dump: hrm-<env>-<time>-pre-deploy-<sha>.dump
/opt/hrm/scripts/restore-db.sh hrm-prod-20270112T030455Z-pre-deploy-3f2a1bc04d9e.dump
```

The script makes a safety dump first, stops `hrm-web` and `hrm.api`, restores in one transaction, starts them again and runs the smoke test. On prod it asks you to type `prod`.

## 6. Checklist before a prod deploy

- [ ] The same SHA has run on staging for at least one working day without a new error in the logs.
- [ ] Migrations in this release follow the expand rule (§3), or a plan exists.
- [ ] A backup from the last 24 hours exists on prod (`ls -t /opt/hrm/backups | head -3`).
- [ ] New environment variables are already in `/opt/hrm/.env` on prod.
- [ ] Release notes list user-visible changes in Vietnamese for HR.
- [ ] The approver is available during the window.

## 7. Hotfix

1. Branch `hotfix/<short-name>` from `main`; fix; pull request; merge.
2. The merge deploys to staging automatically; verify there.
3. Tag `vX.Y.Z+1` on that commit; approve; deploy.
4. Record in [ops/WORKLOG.md](../ops/WORKLOG.md) with the incident reference.

## 8. Restore drill (quarterly, staging)

1. `backup-db.sh --label drill`.
2. Change some data through the UI.
3. `restore-db.sh <drill dump> --yes`.
4. Check that the change is gone and the smoke test passes.
5. Record time taken and problems in [ops/WORKLOG.md](../ops/WORKLOG.md).
