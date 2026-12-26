# PLAN-YYYYMMDD-<slug>: <plan name>

Use for any change that is risky or touches several environments: a migration that breaks the expand rule, a server move, a PostgreSQL major upgrade, a restore on prod. Copy this file to `PLAN-YYYYMMDD-<slug>.md`.

| Field | Value |
|---|---|
| Owner | |
| Environments | staging / prod |
| Planned time | YYYY-MM-DD HH:MM–HH:MM (maintenance window?) |
| User impact | None / read-only / outage of about N minutes |
| Status | Draft / Approved / In progress / Done / Cancelled |
| Approved by | |

## 1. Goal

## 2. Scope (in / out)

## 3. Steps

| # | Step | Command or pull request | Check after the step | Undo this step |
|---|---|---|---|---|
| 1 | Backup | `/opt/hrm/scripts/backup-db.sh --label plan-<slug>` | File listed, `backup done` in the log | — |
| 2 | | | | |

## 4. Risks and mitigation

## 5. Full rollback plan

## 6. Communication (who needs to know, when; Vietnamese notice for HR users)

## 7. Result (fill in afterwards) and link to the WORKLOG line
