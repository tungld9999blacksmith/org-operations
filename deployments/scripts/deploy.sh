#!/usr/bin/env bash
# Deploy one image tag (commit SHA) to this server, or roll back to the previous successful tag.
# Runs on the server; CI calls it over SSH (.github/workflows/deploy.yml). People may run it by hand.
#
# Usage:
#   deploy.sh <tag>                 deploy images <registry>/hrm-api:<tag> and hrm-web:<tag>
#   deploy.sh <tag> --skip-backup   only for staging when the DB is disposable
#   deploy.sh rollback              redeploy the previous successful tag (images only; see release-and-rollback.md §4)
#   deploy.sh status                print current and previous tag and container state
#
# Steps: preflight → pull → backup → migrate → up → smoke → record. If smoke fails after `up`,
# the script redeploys the previous tag automatically (no DB restore; migrations must be backward compatible).

source "$(dirname "$0")/_lib.sh"
SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"

ARG="${1:-}"
SKIP_BACKUP=0
[[ "${2:-}" == "--skip-backup" ]] && SKIP_BACKUP=1
[[ -n "$ARG" ]] || { sed -n '2,13p' "$0"; exit 2; }

load_env

if [[ "$ARG" == "status" ]]; then
  echo "env=$HRM_ENV_NAME current=$(current_tag) previous=$(previous_tag)"
  compose ps
  exit 0
fi

ACTION=deploy
TAG="$ARG"
if [[ "$ARG" == "rollback" ]]; then
  ACTION=rollback
  TAG="$(previous_tag)"
  [[ -n "$TAG" ]] || die "no previous successful deploy recorded in $(history_file)"
fi
[[ "$TAG" =~ ^[0-9a-f]{7,40}$|^v[0-9]+\.[0-9]+\.[0-9]+(-rc[0-9]+)?$ ]] || die "tag must be a commit SHA or vX.Y.Z[-rcN]: $TAG"
[[ "$HRM_ENV_NAME" != "prod" || $SKIP_BACKUP -eq 0 ]] || die "--skip-backup is not allowed on prod"

log_start "$ACTION"
require_docker
FROM_TAG="$(current_tag)"
log info "deploy plan env=$HRM_ENV_NAME from=${FROM_TAG:-none} to=$TAG registry=$HRM_REGISTRY actor=${HRM_ACTOR:-$(id -un)}"

# --- preflight -----------------------------------------------------------------------------
free_gb=$(df -BG --output=avail "$HRM_HOME" | tail -1 | tr -dc '0-9')
[[ "$free_gb" -ge 5 ]] || die "less than 5 GB free on $HRM_HOME (free=${free_gb}G)"
log info "preflight disk_free_gb=$free_gb"

export HRM_IMAGE_TAG="$TAG"

# --- pull ----------------------------------------------------------------------------------
log info "step=pull"
compose pull hrm.api hrm-web hrm-migrate postgres redis qdrant caddy

# --- backup --------------------------------------------------------------------------------
if [[ $SKIP_BACKUP -eq 1 ]]; then
  log warn "step=backup skipped (--skip-backup)"
elif compose ps --status running --services | grep -qx postgres; then
  log info "step=backup"
  HRM_BACKUP_NO_LOG=1 "$SCRIPT_DIR/backup-db.sh" --label "pre-${ACTION}-${TAG:0:12}"
else
  log info "step=backup skipped (postgres not running yet: first deploy)"
fi

# --- migrate -------------------------------------------------------------------------------
if [[ "$ACTION" == "rollback" ]]; then
  log warn "step=migrate skipped for rollback: the schema stays at the newer version (expand/contract rule)"
else
  log info "step=migrate"
  compose up -d postgres redis qdrant
  compose run --rm hrm-migrate
fi

# --- up ------------------------------------------------------------------------------------
log info "step=up"
compose up -d --remove-orphans

# --- smoke ---------------------------------------------------------------------------------
log info "step=smoke"
if HRM_SMOKE_NO_LOG=1 "$SCRIPT_DIR/smoke-test.sh"; then
  record_history "$TAG" success
  log info "deploy result=success env=$HRM_ENV_NAME tag=$TAG"
  docker image prune -f --filter "until=168h" >/dev/null && log info "pruned images older than 7 days"
  exit 0
fi

record_history "$TAG" failed
log error "deploy result=fail env=$HRM_ENV_NAME tag=$TAG"

if [[ "$ACTION" == "deploy" && -n "$FROM_TAG" && "$FROM_TAG" != "$TAG" ]]; then
  log warn "auto-rollback to=$FROM_TAG"
  export HRM_IMAGE_TAG="$FROM_TAG"
  compose up -d --remove-orphans
  if HRM_SMOKE_NO_LOG=1 "$SCRIPT_DIR/smoke-test.sh"; then
    record_history "$FROM_TAG" success
    log warn "auto-rollback result=success running=$FROM_TAG"
  else
    log error "auto-rollback result=fail: manual action needed (release-and-rollback.md §5)"
  fi
fi
exit 1
