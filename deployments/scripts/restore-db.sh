#!/usr/bin/env bash
# Restore PostgreSQL from a pg_dump file made by backup-db.sh. DESTRUCTIVE: replaces the current database.
# Stops the API and web first, restores, then starts them again. Asks for confirmation unless --yes.
#
# Usage: restore-db.sh <backup-file-name> [--yes]
#   backup-file-name: a file in $HRM_BACKUP_DIR, e.g. hrm-staging-20261226T020000Z-daily.dump

source "$(dirname "$0")/_lib.sh"

FILE="${1:-}"; shift || true
YES=0
[[ "${1:-}" == "--yes" ]] && YES=1
[[ -n "$FILE" ]] || { sed -n '2,7p' "$0"; exit 2; }

load_env
log_start restore
require_docker

BACKUP_DIR="${HRM_BACKUP_DIR:-$HRM_HOME/backups}"
[[ -f "$BACKUP_DIR/$FILE" ]] || die "backup not found: $BACKUP_DIR/$FILE"

if [[ "$HRM_ENV_NAME" == "prod" && $YES -eq 0 ]]; then
  read -r -p "Restore PROD database from $FILE? Current data will be replaced. Type the env name to confirm: " answer
  [[ "$answer" == "prod" ]] || die "not confirmed"
elif [[ $YES -eq 0 ]]; then
  read -r -p "Restore $HRM_ENV_NAME database from $FILE? Type YES: " answer
  [[ "$answer" == "YES" ]] || die "not confirmed"
fi

# Safety copy of the current state before replacing it.
HRM_BACKUP_NO_LOG=1 "$(dirname "$0")/backup-db.sh" --label pre-restore

log info "restore stop services=hrm-web,hrm.api"
compose stop hrm-web hrm.api

log info "restore start file=$FILE"
compose exec -T postgres pg_restore -U hrm -d hrm --clean --if-exists --no-owner --single-transaction < "$BACKUP_DIR/$FILE"
log info "restore done"

compose up -d hrm.api hrm-web
HRM_SMOKE_NO_LOG=1 "$(dirname "$0")/smoke-test.sh"
log info "restore result=success file=$FILE"
