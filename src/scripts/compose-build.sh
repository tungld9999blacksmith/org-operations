#!/usr/bin/env bash
# =============================================================================
# compose-build.sh — Checks the configuration and builds images for the local compose stacks.
#
# Dry run by default: validates the syntax and prints the services to build. Add --build to
# really build. The build log is saved to src/logs/compose-build-<time>.log.
#
# Usage (from hrm/src):
#   ./scripts/compose-build.sh                         # dry-run target backend
#   ./scripts/compose-build.sh --target all --build    # build backend and web
#   ./scripts/compose-build.sh --target backend --build --no-cache
#   ./scripts/compose-build.sh --target backend --build --pull
#
# Target: backend (default) | web | all | infra | observability
#   infra and observability have no build step; they are only validated.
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
    -t|--target)  TARGET="${2:?missing value for --target}"; shift ;;
    -b|--build)   BUILD=1 ;;
    -n|--no-cache) NO_CACHE=1 ;;
    -p|--pull)    PULL=1 ;;
    -h|--help)    awk 'NR>1 && /^#/ && !/^# ===/ {print} /^set /{exit}' "$0" | sed 's/^# \{0,1\}//'; exit 0 ;;
    *) die "Invalid argument: $1 (see --help)" ;;
  esac
  shift
done

# List of compose files per target.
stack_files() {
  case "$1" in
    infra)         echo "docker-compose.infra.yml" ;;
    backend)       echo "docker-compose.yml" ;;
    web)           echo "hrm-web/docker-compose.yml" ;;
    observability) echo "observability/docker-compose.yml" ;;
    *)             die "Invalid target: $1 (backend|web|all|infra|observability)" ;;
  esac
}

case "$TARGET" in
  all)     VALIDATE=(backend web); BUILD_TARGETS=(backend web) ;;
  backend) VALIDATE=(backend);     BUILD_TARGETS=(backend) ;;
  web)     VALIDATE=(web);         BUILD_TARGETS=(web) ;;
  infra)   VALIDATE=(infra);       BUILD_TARGETS=() ;;
  observability) VALIDATE=(observability); BUILD_TARGETS=() ;;
  *) die "Invalid target: $TARGET (backend|web|all|infra|observability)" ;;
esac

assert_docker

# 1. Validate the configuration.
for t in "${VALIDATE[@]}"; do
  COMPOSE_FILES=($(stack_files "$t"))
  info "Validate configuration: $t (${COMPOSE_FILES[*]})"
  if dc config --quiet; then
    ok "Configuration $t is valid."
  else
    die "Configuration $t is not valid. Check ${COMPOSE_FILES[*]}."
  fi
done

if [[ ${#BUILD_TARGETS[@]} -eq 0 ]]; then
  info "Target $TARGET has no build step (uses ready-made images). Done."
  exit 0
fi

extra=()
[[ "$NO_CACHE" -eq 1 ]] && extra+=(--no-cache)
[[ "$PULL" -eq 1 ]] && extra+=(--pull)

# 2. Dry run: print the plan and stop.
if [[ "$BUILD" -ne 1 ]]; then
  for t in "${BUILD_TARGETS[@]}"; do
    COMPOSE_FILES=($(stack_files "$t"))
    info "Services to build ($t):"
    dc config --services | sed 's/^/    - /'
    printf '    command: docker compose -f %s build' "${COMPOSE_FILES[0]}"
    [[ ${#extra[@]} -gt 0 ]] && printf ' %s' "${extra[@]}"
    echo
  done
  ok "DRY RUN complete, no image was built. Add --build to really build."
  exit 0
fi

# 3. Real build, log written to a file.
LOG_DIR="logs"
mkdir -p "$LOG_DIR"
LOG_FILE="${LOG_DIR}/compose-build-$(date +%Y%m%d-%H%M%S).log"

for t in "${BUILD_TARGETS[@]}"; do
  COMPOSE_FILES=($(stack_files "$t"))
  info "Build $t (log: $LOG_FILE)..."
  start=$(date +%s)
  if dc build ${extra[@]+"${extra[@]}"} >>"$LOG_FILE" 2>&1; then
    ok "BUILD $t succeeded after $(( $(date +%s) - start ))s."
  else
    rc=$?
    printf '\033[31m[ERROR]\033[0m BUILD %s FAILED (exit %s). Last 50 log lines:\n' "$t" "$rc" >&2
    tail -n 50 "$LOG_FILE" >&2
    die "Full log: $SRC_ROOT/$LOG_FILE"
  fi
done

ok "Log: $SRC_ROOT/$LOG_FILE"
