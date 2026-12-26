#!/usr/bin/env bash
# Smoke test after a deploy. Runs on the server; exits 1 if any check fails.
#
# Usage: smoke-test.sh [--public-url https://hrm-staging.example.vn]
#
# Checks:
#   1. API liveness and readiness from inside the host (/alive, /health through the hrm-web container)
#   2. SPA index served through nginx
#   3. API answers on /api/v1 (401 or 200 is fine: the route exists and auth runs)
#   4. Public URL: TLS works, SPA served, /health is NOT reachable from outside
#   5. No container in a restart loop

source "$(dirname "$0")/_lib.sh"

PUBLIC_URL=""
while [[ $# -gt 0 ]]; do
  case "$1" in
    --public-url) PUBLIC_URL="$2"; shift 2 ;;
    -h|--help) sed -n '2,12p' "$0"; exit 0 ;;
    *) die "unknown argument: $1" ;;
  esac
done

load_env
[[ "${HRM_SMOKE_NO_LOG:-0}" == "1" ]] || log_start smoke
PUBLIC_URL="${PUBLIC_URL:-https://$HRM_DOMAIN}"

failures=0
check() {
  local name="$1"; shift
  if "$@"; then log info "check=$name result=pass"; else log error "check=$name result=fail"; failures=$((failures + 1)); fi
}

in_web() { compose exec -T hrm-web "$@"; }

retry() { local n=0; until "$@"; do n=$((n + 1)); [[ $n -ge 12 ]] && return 1; sleep 5; done; }

check api_alive   retry in_web wget -qO- http://hrm.api:8080/alive
check api_health  retry in_web wget -qO- http://hrm.api:8080/health
check spa_index   in_web sh -c 'wget -qO- http://127.0.0.1:8080/ | grep -qi "<div id=\"root\""'
check api_route   in_web sh -c 'code=$(wget -S -qO- http://127.0.0.1:8080/api/v1/onboarding/processes 2>&1 | awk "/HTTP\//{c=\$2} END{print c}"); [ "$code" = 401 ] || [ "$code" = 200 ] || [ "$code" = 403 ]'

if command -v curl >/dev/null; then
  check public_tls     curl -fsS -o /dev/null --max-time 15 "$PUBLIC_URL/"
  check health_hidden  sh -c "[ \"\$(curl -s -o /dev/null -w '%{http_code}' --max-time 15 '$PUBLIC_URL/health')\" = 404 ]"
else
  log warn "curl not installed on the host; public checks skipped"
fi

restarting=$(compose ps --format '{{.Service}} {{.State}}' | awk '$2=="restarting"{print $1}')
check no_restart_loop test -z "$restarting"
[[ -z "$restarting" ]] || log error "restarting services: $restarting"

if [[ $failures -gt 0 ]]; then
  log error "smoke result=fail failures=$failures"
  exit 1
fi
log info "smoke result=pass"
