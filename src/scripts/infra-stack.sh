#!/usr/bin/env bash
# =============================================================================
# infra-stack.sh — Quản lý hạ tầng local của HRM bằng Docker:
#                  PostgreSQL, Redis, RedisInsight, Qdrant.
#
# Dùng docker-compose.infra.yml. Đây là stack phải chạy đầu tiên: file này tạo
# network "hrm-net" để backend, observability và frontend nối vào. Volume có tên
# cố định nên dữ liệu được giữ khi down. Chỉ "clean" mới xoá volume.
#
# Cách dùng (từ hrm/src hoặc bất kỳ đâu):
#   ./scripts/infra-stack.sh up          # khởi động, chờ PostgreSQL và Redis healthy (mặc định)
#   ./scripts/infra-stack.sh wait        # chỉ chờ healthy, không khởi động
#   ./scripts/infra-stack.sh down        # dừng và xoá container, GIỮ volume
#   ./scripts/infra-stack.sh ps          # trạng thái
#   ./scripts/infra-stack.sh logs        # log realtime
#   ./scripts/infra-stack.sh clean [-f]  # down + xoá volume. MẤT DỮ LIỆU. -f bỏ qua xác nhận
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
    --timeout)  TIMEOUT="${2:?thiếu giá trị cho --timeout}"; shift ;;
    *) die "Tham số không hợp lệ: $1" ;;
  esac
  shift
done

COMPOSE_FILES=(docker-compose.infra.yml)
assert_docker

case "$ACTION" in
  up)
    info "Khởi động hạ tầng (postgres, redis, redisinsight, qdrant)..."
    check_port_free 5432
    check_port_free 6379
    dc up -d
    pg=$(service_container postgres)
    rd=$(service_container redis)
    wait_container_ready "$pg" "$TIMEOUT" || die "PostgreSQL chưa healthy sau ${TIMEOUT} giây. Xem: ./scripts/infra-stack.sh logs"
    wait_container_ready "$rd" "$TIMEOUT" || die "Redis chưa healthy sau ${TIMEOUT} giây."
    dc ps
    ok "PostgreSQL    : localhost:5432  (database hrm, user hrm)"
    ok "Redis         : localhost:6379"
    ok "RedisInsight  : http://localhost:5540"
    ok "Qdrant        : http://localhost:6333"
    info "Bước tiếp theo: chạy backend. Xem technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md"
    ;;
  wait)
    pg=$(service_container postgres)
    rd=$(service_container redis)
    [[ -n "$pg" && -n "$rd" ]] || die "Hạ tầng chưa chạy. Chạy: ./scripts/infra-stack.sh up"
    wait_container_ready "$pg" "$TIMEOUT" && ok "PostgreSQL sẵn sàng." || die "PostgreSQL chưa sẵn sàng."
    wait_container_ready "$rd" "$TIMEOUT" && ok "Redis sẵn sàng." || die "Redis chưa sẵn sàng."
    ;;
  down)
    info "Dừng và xoá container hạ tầng (giữ volume)..."
    dc down
    ok "Đã dừng. Dữ liệu còn trong volume hrm_*."
    ;;
  ps)   dc ps ;;
  logs)
    info "Log realtime (Ctrl+C để thoát)..."
    dc logs -f --tail=100
    ;;
  clean)
    warn "Thao tác này xoá volume hrm_postgres-data, hrm_redis-data, hrm_qdrant-data, hrm_redisinsight-data."
    if [[ "$FORCE" -ne 1 ]]; then
      read -r -p "Gõ YES để xác nhận: " answer
      [[ "$answer" == "YES" ]] || { info "Đã huỷ."; exit 0; }
    fi
    dc down -v
    ok "Đã xoá container và volume hạ tầng."
    ;;
  *) die "Action không hợp lệ: $ACTION (up|wait|down|ps|logs|clean)" ;;
esac
