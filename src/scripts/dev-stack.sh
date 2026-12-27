#!/usr/bin/env bash
# =============================================================================
# dev-stack.sh — Controls the whole HRM local compose stack:
#                infrastructure, backend, and optionally observability and frontend.
#
# Order for "up": infrastructure -> backend (hrm.api, with docker-compose.override.yml for
#              Development) -> observability (with --with-observability)
#              -> frontend (with --with-web).
# The backend applies migrations at startup (Database:MigrateOnStartup = true in Development).
# Order for "down": frontend -> observability -> backend -> infrastructure. Volumes are kept.
#
# Usage (from hrm/src):
#   ./scripts/dev-stack.sh up [--with-observability] [--with-web] [--build]
#   ./scripts/dev-stack.sh down [--with-observability] [--with-web]
#   ./scripts/dev-stack.sh restart        # restart hrm.api
#   ./scripts/dev-stack.sh ps
#   ./scripts/dev-stack.sh logs           # log backend realtime
#   ./scripts/dev-stack.sh clean [-f]     # delete ALL volumes. DATA IS LOST
# =============================================================================
set -Eeuo pipefail

SRC_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$SRC_ROOT"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=_common.sh
source "$SCRIPT_DIR/_common.sh"

ACTION="${1:-up}"
shift || true
WITH_OBS=0
WITH_WEB=0
BUILD=0
FORCE=0
while [[ $# -gt 0 ]]; do
  case "$1" in
    --with-observability) WITH_OBS=1 ;;
    --with-web)          WITH_WEB=1 ;;
    --build)             BUILD=1 ;;
    -f|--force)          FORCE=1 ;;
    *) die "Invalid argument: $1" ;;
  esac
  shift
done

assert_docker

# Runs one stack: stack <name> <file...> -- <compose command...>
stack() {
  local name="$1"; shift
  COMPOSE_FILES=()
  while [[ $# -gt 0 && "$1" != "--" ]]; do COMPOSE_FILES+=("$1"); shift; done
  shift
  dc "$@" || die "Error in stack ${name}."
}

case "$ACTION" in
  up)
    # 1. Infrastructure: creates the hrm-net network before any other stack.
    "$SCRIPT_DIR/infra-stack.sh" up

    # 2. Backend.
    info "Starting backend (hrm.api)..."
    up_args=(up -d)
    [[ "$BUILD" -eq 1 ]] && up_args+=(--build)
    stack backend docker-compose.yml docker-compose.override.yml -- "${up_args[@]}"

    # 3. Observability (optional).
    if [[ "$WITH_OBS" -eq 1 ]]; then
      info "Starting observability (LGTM + collector)..."
      check_port_free 4317
      check_port_free 3000
      stack observability observability/docker-compose.yml -- up -d
    fi

    # 4. Frontend (optional).
    if [[ "$WITH_WEB" -eq 1 ]]; then
      info "Starting frontend (hrm-web)..."
      web_args=(up -d)
      [[ "$BUILD" -eq 1 ]] && web_args+=(--build)
      stack web hrm-web/docker-compose.yml -- "${web_args[@]}"
    fi

    info "Waiting for backend /health..."
    if wait_http_ok "http://127.0.0.1:5145/health" 180; then
      ok "Backend is ready : http://localhost:5145/api/v1"
    else
      die "The backend did not return 200 at /health after 180 seconds. See: ./scripts/dev-stack.sh logs"
    fi
    ok "OpenAPI (dev)  : http://localhost:5145/openapi/v1.json"
    [[ "$WITH_WEB" -eq 1 ]] && ok "Frontend       : http://localhost:5173" || info "Frontend       : not started (npm run dev, or add --with-web)"
    [[ "$WITH_OBS" -eq 1 ]] && ok "Grafana        : http://localhost:3000" || info "Grafana        : not started (add --with-observability)"
    ;;
  down)
    [[ "$WITH_WEB" -eq 1 ]] && stack web hrm-web/docker-compose.yml -- down
    [[ "$WITH_OBS" -eq 1 ]] && stack observability observability/docker-compose.yml -- down
    stack backend docker-compose.yml docker-compose.override.yml -- down
    stack infra docker-compose.infra.yml -- down
    ok "Stacks stopped. Volumes are kept."
    ;;
  restart)
    stack backend docker-compose.yml docker-compose.override.yml -- restart hrm.api
    ok "hrm.api restarted."
    ;;
  ps)
    for s in "infra docker-compose.infra.yml" "backend docker-compose.yml docker-compose.override.yml" \
             "observability observability/docker-compose.yml" "web hrm-web/docker-compose.yml"; do
      read -r -a parts <<<"$s"
      info "${parts[0]}:"
      COMPOSE_FILES=("${parts[@]:1}")
      dc ps || true
    done
    ;;
  logs)
    info "Backend log (Ctrl+C to exit)..."
    stack backend docker-compose.yml docker-compose.override.yml -- logs -f --tail=100 hrm.api
    ;;
  clean)
    warn "This deletes ALL infrastructure and observability volumes (PostgreSQL, Redis, Qdrant, logs, traces)."
    if [[ "$FORCE" -ne 1 ]]; then
      read -r -p "Type YES to confirm: " answer
      [[ "$answer" == "YES" ]] || { info "Cancelled."; exit 0; }
    fi
    [[ "$WITH_WEB" -eq 1 ]] && stack web hrm-web/docker-compose.yml -- down -v
    stack observability observability/docker-compose.yml -- down -v
    stack backend docker-compose.yml docker-compose.override.yml -- down -v
    stack infra docker-compose.infra.yml -- down -v
    ok "Cleaned up."
    ;;
  *) die "Invalid action: $ACTION (up|down|restart|ps|logs|clean)" ;;
esac
