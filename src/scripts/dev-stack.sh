#!/usr/bin/env bash
# =============================================================================
# dev-stack.sh — Điều khiển toàn bộ stack compose local của HRM:
#                hạ tầng, backend, và tuỳ chọn observability, frontend.
#
# Thứ tự "up": hạ tầng -> backend (hrm.api, kèm docker-compose.override.yml cho
#              Development) -> observability (nếu có --with-observability)
#              -> frontend (nếu có --with-web).
# Backend tự áp migration khi khởi động (Database:MigrateOnStartup = true ở Development).
# Thứ tự "down": frontend -> observability -> backend -> hạ tầng. Volume được giữ.
#
# Cách dùng (từ hrm/src):
#   ./scripts/dev-stack.sh up [--with-observability] [--with-web] [--build]
#   ./scripts/dev-stack.sh down [--with-observability] [--with-web]
#   ./scripts/dev-stack.sh restart        # khởi động lại hrm.api
#   ./scripts/dev-stack.sh ps
#   ./scripts/dev-stack.sh logs           # log backend realtime
#   ./scripts/dev-stack.sh clean [-f]     # xoá MỌI volume. MẤT DỮ LIỆU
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
    *) die "Tham số không hợp lệ: $1" ;;
  esac
  shift
done

assert_docker

# Chạy một stack: stack <tên> <file...> -- <lệnh compose...>
stack() {
  local name="$1"; shift
  COMPOSE_FILES=()
  while [[ $# -gt 0 && "$1" != "--" ]]; do COMPOSE_FILES+=("$1"); shift; done
  shift
  dc "$@" || die "Lỗi ở stack ${name}."
}

case "$ACTION" in
  up)
    # 1. Hạ tầng: tạo network hrm-net trước mọi stack khác.
    "$SCRIPT_DIR/infra-stack.sh" up

    # 2. Backend.
    info "Khởi động backend (hrm.api)..."
    up_args=(up -d)
    [[ "$BUILD" -eq 1 ]] && up_args+=(--build)
    stack backend docker-compose.yml docker-compose.override.yml -- "${up_args[@]}"

    # 3. Observability (tuỳ chọn).
    if [[ "$WITH_OBS" -eq 1 ]]; then
      info "Khởi động observability (LGTM + collector)..."
      check_port_free 4317
      check_port_free 3000
      stack observability observability/docker-compose.yml -- up -d
    fi

    # 4. Frontend (tuỳ chọn).
    if [[ "$WITH_WEB" -eq 1 ]]; then
      info "Khởi động frontend (hrm-web)..."
      web_args=(up -d)
      [[ "$BUILD" -eq 1 ]] && web_args+=(--build)
      stack web hrm-web/docker-compose.yml -- "${web_args[@]}"
    fi

    info "Chờ backend /health..."
    if wait_http_ok "http://127.0.0.1:5145/health" 180; then
      ok "Backend sẵn sàng : http://localhost:5145/api/v1"
    else
      die "Backend chưa trả 200 tại /health sau 180 giây. Xem: ./scripts/dev-stack.sh logs"
    fi
    ok "OpenAPI (dev)  : http://localhost:5145/openapi/v1.json"
    [[ "$WITH_WEB" -eq 1 ]] && ok "Frontend       : http://localhost:5173" || info "Frontend       : chưa bật (npm run dev, hoặc thêm --with-web)"
    [[ "$WITH_OBS" -eq 1 ]] && ok "Grafana        : http://localhost:3000" || info "Grafana        : chưa bật (thêm --with-observability)"
    ;;
  down)
    [[ "$WITH_WEB" -eq 1 ]] && stack web hrm-web/docker-compose.yml -- down
    [[ "$WITH_OBS" -eq 1 ]] && stack observability observability/docker-compose.yml -- down
    stack backend docker-compose.yml docker-compose.override.yml -- down
    stack infra docker-compose.infra.yml -- down
    ok "Đã dừng các stack. Volume được giữ."
    ;;
  restart)
    stack backend docker-compose.yml docker-compose.override.yml -- restart hrm.api
    ok "Đã khởi động lại hrm.api."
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
    info "Log backend (Ctrl+C để thoát)..."
    stack backend docker-compose.yml docker-compose.override.yml -- logs -f --tail=100 hrm.api
    ;;
  clean)
    warn "Thao tác này xoá MỌI volume của hạ tầng và observability (PostgreSQL, Redis, Qdrant, log, trace)."
    if [[ "$FORCE" -ne 1 ]]; then
      read -r -p "Gõ YES để xác nhận: " answer
      [[ "$answer" == "YES" ]] || { info "Đã huỷ."; exit 0; }
    fi
    [[ "$WITH_WEB" -eq 1 ]] && stack web hrm-web/docker-compose.yml -- down -v
    stack observability observability/docker-compose.yml -- down -v
    stack backend docker-compose.yml docker-compose.override.yml -- down -v
    stack infra docker-compose.infra.yml -- down -v
    ok "Đã dọn sạch."
    ;;
  *) die "Action không hợp lệ: $ACTION (up|down|restart|ps|logs|clean)" ;;
esac
