#!/usr/bin/env bash
# =============================================================================
# infra-stack.sh — Manages the HRM local infrastructure with Docker:
#                  PostgreSQL, Redis, RedisInsight, Qdrant.
#
# Uses docker-compose.infra.yml. This stack must run first: the file creates
# network "hrm-net" that backend, observability and frontend join. Volumes have
# fixed names, so data is kept on down. Only "clean" deletes the volumes.
#
# Usage (from hrm/src or anywhere):
#   ./scripts/infra-stack.sh up          # start, wait until PostgreSQL and Redis are healthy (default)
#   ./scripts/infra-stack.sh wait        # only wait until healthy, do not start
#   ./scripts/infra-stack.sh down        # stop and remove containers, KEEP volumes
#   ./scripts/infra-stack.sh ps          # status
#   ./scripts/infra-stack.sh logs        # log realtime
#   ./scripts/infra-stack.sh clean [-f]  # down + delete volumes. DATA IS LOST. -f skips the confirmation
# =============================================================================
set -Eeuo pipefail

SRC_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$SRC_ROOT"
# shellcheck source=_common.sh
source "$(dirname "${BASH_SOURCE[0]}")/_common.sh"

ACTION="${1:-up}"
TIMEOUT=120
FORCE=0
shift || true
while [[ $# -gt 0 ]]; do
  case "$1" in
    -f|--force) FORCE=1 ;;
    --timeout)  TIMEOUT="${2:?missing value for --timeout}"; shift ;;
    *) die "Invalid argument: $1" ;;
  esac
  shift
done

COMPOSE_FILES=(docker-compose.infra.yml)
assert_docker

case "$ACTION" in
  up)
    info "Starting infrastructure (postgres, redis, redisinsight, qdrant)..."
    check_port_free 5432
    check_port_free 6379
    dc up -d
    pg=$(service_container postgres)
    rd=$(service_container redis)
    wait_container_ready "$pg" "$TIMEOUT" || die "PostgreSQL is not healthy after ${TIMEOUT} seconds. See: ./scripts/infra-stack.sh logs"
    wait_container_ready "$rd" "$TIMEOUT" || die "Redis is not healthy after ${TIMEOUT} seconds."
    dc ps
    ok "PostgreSQL    : localhost:5432  (database hrm, user hrm)"
    ok "Redis         : localhost:6379"
    ok "RedisInsight  : http://localhost:5540"
    ok "Qdrant        : http://localhost:6333"
    info "Next step: run the backend. See technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md"
    ;;
  wait)
    pg=$(service_container postgres)
    rd=$(service_container redis)
    [[ -n "$pg" && -n "$rd" ]] || die "The infrastructure is not running. Run: ./scripts/infra-stack.sh up"
    wait_container_ready "$pg" "$TIMEOUT" && ok "PostgreSQL is ready." || die "PostgreSQL is not ready."
    wait_container_ready "$rd" "$TIMEOUT" && ok "Redis is ready." || die "Redis is not ready."
    ;;
  down)
    info "Stopping and removing infrastructure containers (volumes are kept)..."
    dc down
    ok "Stopped. Data remains in the hrm_* volumes."
    ;;
  ps)   dc ps ;;
  logs)
    info "Realtime log (Ctrl+C to exit)..."
    dc logs -f --tail=100
    ;;
  clean)
    warn "This deletes the volumes hrm_postgres-data, hrm_redis-data, hrm_qdrant-data, hrm_redisinsight-data."
    if [[ "$FORCE" -ne 1 ]]; then
      read -r -p "Type YES to confirm: " answer
      [[ "$answer" == "YES" ]] || { info "Cancelled."; exit 0; }
    fi
    dc down -v
    ok "Infrastructure containers and volumes deleted."
    ;;
  *) die "Invalid action: $ACTION (up|wait|down|ps|logs|clean)" ;;
esac
