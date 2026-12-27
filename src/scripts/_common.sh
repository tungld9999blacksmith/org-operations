#!/usr/bin/env bash
# Shared functions for the HRM local compose scripts.
# Sourced from infra-stack.sh, dev-stack.sh, compose-build.sh.
# Runs on Git Bash (Windows) or Linux/macOS.

info() { printf '\033[36m[INFO]\033[0m  %s\n' "$*"; }
ok()   { printf '\033[32m[OK]\033[0m    %s\n' "$*"; }
warn() { printf '\033[33m[WARN]\033[0m  %s\n' "$*"; }
die()  { printf '\033[31m[ERROR]\033[0m %s\n' "$*" >&2; exit 1; }

assert_docker() {
  command -v docker >/dev/null 2>&1 || die "Docker is not installed. See https://docs.docker.com/get-docker/"
  docker info >/dev/null 2>&1 || die "The Docker daemon is not running. Open Docker Desktop, wait until the engine is ready, then try again."
}

# Runs "docker compose" with the files in the COMPOSE_FILES array (set before calling).
#   COMPOSE_FILES=(docker-compose.infra.yml)
#   dc up -d
dc() {
  local args=() f
  for f in "${COMPOSE_FILES[@]}"; do args+=(-f "$f"); done
  docker compose "${args[@]}" "$@"
}

# Container id of a service in COMPOSE_FILES. Empty string if it is not running.
service_container() {
  dc ps -q "$1" 2>/dev/null | head -n 1
}

# Waits for a container to be healthy (or running if it has no healthcheck). Returns 0 when ready.
wait_container_ready() {
  local id="$1" timeout="${2:-120}" start status
  [[ -n "$id" ]] || return 1
  start=$(date +%s)
  while :; do
    status=$(docker inspect -f '{{if .State.Health}}{{.State.Health.Status}}{{else}}{{.State.Status}}{{end}}' "$id" 2>/dev/null || echo "missing")
    if [[ "$status" == "healthy" || "$status" == "running" ]]; then return 0; fi
    if (( $(date +%s) - start > timeout )); then return 1; fi
    sleep 2
  done
}

# Waits for a URL to return 2xx. Returns 0 if OK.
wait_http_ok() {
  local url="$1" timeout="${2:-120}" start
  start=$(date +%s)
  while :; do
    if curl -fsS -m 3 -o /dev/null "$url" 2>/dev/null; then return 0; fi
    if (( $(date +%s) - start > timeout )); then return 1; fi
    sleep 2
  done
}

# Warns if a port is held by a non-Docker process (Git Bash has netstat).
check_port_free() {
  local port="$1" line pid name
  command -v netstat >/dev/null 2>&1 || return 0
  line=$(netstat -ano 2>/dev/null | grep -E "[:.]${port}[[:space:]].*LISTENING" | head -n 1 || true)
  [[ -n "$line" ]] || return 0
  pid=$(awk '{print $NF}' <<<"$line")
  name=$(tasklist //FI "PID eq ${pid}" //FO CSV //NH 2>/dev/null | head -n 1 | cut -d, -f1 | tr -d '"' || true)
  if [[ ! "$name" =~ [Dd]ocker|vpnkit ]]; then
    warn "Port ${port} is held by '${name:-pid ${pid}}' . The container may not be able to publish this port."
  fi
}
