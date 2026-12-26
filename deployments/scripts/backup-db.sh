#!/usr/bin/env bash
# PostgreSQL backup with pg_dump (custom format) into $HRM_BACKUP_DIR, then prune old files.
# Called by deploy.sh before migrations, and by cron once a day (see deployments/docs/server-setup.md).
#
# Usage: backup-db.sh [--label <text>]       e.g. --label pre-deploy-3f2a1bc

source "$(dirname "$0")/_lib.sh"

LABEL="daily"
while [[ $# -gt 0 ]]; do
  case "$1" in
    --label) LABEL="$2"; shift 2 ;;
    -h|--help) sed -n '2,6p' "$0"; exit 0 ;;
    *) die "unknown argument: $1" ;;
  esac
done

load_env
[[ "${HRM_BACKUP_NO_LOG:-0}" == "1" ]] || log_start backup
require_docker

BACKUP_DIR="${HRM_BACKUP_DIR:-$HRM_HOME/backups}"
KEEP_DAYS="${HRM_BACKUP_KEEP_DAYS:-14}"
mkdir -p "$BACKUP_DIR"

name="hrm-${HRM_ENV_NAME}-$(date -u +%Y%m%dT%H%M%SZ)-${LABEL}.dump"
log info "backup start file=$name"

# Stream the dump to the host so the file belongs to the host user (no shared volume, no uid mismatch).
umask 077
compose exec -T postgres pg_dump -U hrm -d hrm --format=custom --no-owner > "$BACKUP_DIR/$name"

size=$(stat -c '%s' "$BACKUP_DIR/$name")
[[ "$size" -gt 0 ]] || die "backup file is empty: $name"
# Verify the archive can be read (table of contents only, no restore).
compose exec -T postgres pg_restore --list < "$BACKUP_DIR/$name" >/dev/null
log info "backup done file=$name bytes=$size"

pruned=$(find "$BACKUP_DIR" -name "hrm-${HRM_ENV_NAME}-*.dump" -mtime "+$KEEP_DAYS" -print -delete | wc -l)
log info "backup prune keep_days=$KEEP_DAYS removed=$pruned"
echo "$BACKUP_DIR/$name"
