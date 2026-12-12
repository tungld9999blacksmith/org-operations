#!/usr/bin/env bash
# =============================================================================
# compose-build.sh — Kiểm tra cấu hình và build image cho các stack compose local.
#
# Mặc định chỉ dry-run: validate cú pháp và in service sẽ build. Thêm --build để
# build thật. Log build lưu vào src/logs/compose-build-<thời gian>.log.
#
# Cách dùng (từ hrm/src):
#   ./scripts/compose-build.sh                         # dry-run target backend
#   ./scripts/compose-build.sh --target all --build    # build backend và web
#   ./scripts/compose-build.sh --target backend --build --no-cache
#   ./scripts/compose-build.sh --target backend --build --pull
#
# Target: backend (mặc định) | web | all | infra | observability
#   infra và observability không có bước build; chỉ được validate.
# =============================================================================
set -Eeuo pipefail

SRC_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$SRC_ROOT"
# shellcheck source=_common.sh
source "$(dirname "${BASH_SOURCE[0]}")/_common.sh"

TARGET="backend"
BUILD=0
NO_CACHE=0
PULL=0
while [[ $# -gt 0 ]]; do
  case "$1" in
    -t|--target)  TARGET="${2:?thiếu giá trị cho --target}"; shift ;;
    -b|--build)   BUILD=1 ;;
    -n|--no-cache) NO_CACHE=1 ;;
    -p|--pull)    PULL=1 ;;
    -h|--help)    awk 'NR>1 && /^#/ && !/^# ===/ {print} /^set /{exit}' "$0" | sed 's/^# \{0,1\}//'; exit 0 ;;
    *) die "Tham số không hợp lệ: $1 (xem --help)" ;;
  esac
  shift
done

# Danh sách file compose theo target.
stack_files() {
  case "$1" in
    infra)         echo "docker-compose.infra.yml" ;;
    backend)       echo "docker-compose.yml" ;;
    web)           echo "hrm-web/docker-compose.yml" ;;
    observability) echo "observability/docker-compose.yml" ;;
    *)             die "Target không hợp lệ: $1 (backend|web|all|infra|observability)" ;;
  esac
}

case "$TARGET" in
  all)     VALIDATE=(backend web); BUILD_TARGETS=(backend web) ;;
  backend) VALIDATE=(backend);     BUILD_TARGETS=(backend) ;;
  web)     VALIDATE=(web);         BUILD_TARGETS=(web) ;;
  infra)   VALIDATE=(infra);       BUILD_TARGETS=() ;;
  observability) VALIDATE=(observability); BUILD_TARGETS=() ;;
  *) die "Target không hợp lệ: $TARGET (backend|web|all|infra|observability)" ;;
esac

assert_docker

# 1. Validate cấu hình.
for t in "${VALIDATE[@]}"; do
  COMPOSE_FILES=($(stack_files "$t"))
  info "Validate cấu hình: $t (${COMPOSE_FILES[*]})"
  if dc config --quiet; then
    ok "Cấu hình $t hợp lệ."
  else
    die "Cấu hình $t không hợp lệ. Kiểm tra ${COMPOSE_FILES[*]}."
  fi
done

if [[ ${#BUILD_TARGETS[@]} -eq 0 ]]; then
  info "Target $TARGET không có bước build (dùng image có sẵn). Xong."
  exit 0
fi

extra=()
[[ "$NO_CACHE" -eq 1 ]] && extra+=(--no-cache)
[[ "$PULL" -eq 1 ]] && extra+=(--pull)

# 2. Dry-run: in kế hoạch và dừng.
if [[ "$BUILD" -ne 1 ]]; then
  for t in "${BUILD_TARGETS[@]}"; do
    COMPOSE_FILES=($(stack_files "$t"))
    info "Service sẽ build ($t):"
    dc config --services | sed 's/^/    - /'
    printf '    lệnh: docker compose -f %s build' "${COMPOSE_FILES[0]}"
    [[ ${#extra[@]} -gt 0 ]] && printf ' %s' "${extra[@]}"
    echo
  done
  ok "DRY-RUN hoàn tất, chưa build image nào. Thêm --build để build thật."
  exit 0
fi

# 3. Build thật, ghi log ra file.
LOG_DIR="logs"
mkdir -p "$LOG_DIR"
LOG_FILE="${LOG_DIR}/compose-build-$(date +%Y%m%d-%H%M%S).log"

for t in "${BUILD_TARGETS[@]}"; do
  COMPOSE_FILES=($(stack_files "$t"))
  info "Build $t (log: $LOG_FILE)..."
  start=$(date +%s)
  if dc build ${extra[@]+"${extra[@]}"} >>"$LOG_FILE" 2>&1; then
    ok "BUILD $t thành công sau $(( $(date +%s) - start ))s."
  else
    rc=$?
    printf '\033[31m[ERROR]\033[0m BUILD %s THẤT BẠI (exit %s). 50 dòng log cuối:\n' "$t" "$rc" >&2
    tail -n 50 "$LOG_FILE" >&2
    die "Log đầy đủ: $SRC_ROOT/$LOG_FILE"
  fi
done

ok "Log: $SRC_ROOT/$LOG_FILE"
