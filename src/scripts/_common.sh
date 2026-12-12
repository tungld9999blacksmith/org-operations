#!/usr/bin/env bash
# Hàm dùng chung cho các script compose local của HRM.
# Được source từ infra-stack.sh, dev-stack.sh, compose-build.sh.
# Chạy trên Git Bash (Windows) hoặc Linux/macOS.

info() { printf '\033[36m[INFO]\033[0m  %s\n' "$*"; }
ok()   { printf '\033[32m[OK]\033[0m    %s\n' "$*"; }
warn() { printf '\033[33m[WARN]\033[0m  %s\n' "$*"; }
die()  { printf '\033[31m[ERROR]\033[0m %s\n' "$*" >&2; exit 1; }

assert_docker() {
  command -v docker >/dev/null 2>&1 || die "Chưa cài Docker. Xem https://docs.docker.com/get-docker/"
  docker info >/dev/null 2>&1 || die "Docker daemon chưa chạy. Mở Docker Desktop, chờ engine sẵn sàng, rồi thử lại."
}

# Chạy "docker compose" với các file trong mảng COMPOSE_FILES (đặt trước khi gọi).
#   COMPOSE_FILES=(docker-compose.infra.yml)
#   dc up -d
dc() {
  local args=() f
  for f in "${COMPOSE_FILES[@]}"; do args+=(-f "$f"); done
  docker compose "${args[@]}" "$@"
}

# Id container của một service trong COMPOSE_FILES. Chuỗi rỗng nếu chưa chạy.
service_container() {
  dc ps -q "$1" 2>/dev/null | head -n 1
}

# Chờ container healthy (hoặc running nếu không có healthcheck). Trả 0 nếu sẵn sàng.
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

# Chờ một URL trả về 2xx. Trả 0 nếu OK.
wait_http_ok() {
  local url="$1" timeout="${2:-120}" start
  start=$(date +%s)
  while :; do
    if curl -fsS -m 3 -o /dev/null "$url" 2>/dev/null; then return 0; fi
    if (( $(date +%s) - start > timeout )); then return 1; fi
    sleep 2
  done
}

# Cảnh báo nếu cổng đang được tiến trình không phải Docker giữ (Git Bash có netstat).
check_port_free() {
  local port="$1" line pid name
  command -v netstat >/dev/null 2>&1 || return 0
  line=$(netstat -ano 2>/dev/null | grep -E "[:.]${port}[[:space:]].*LISTENING" | head -n 1 || true)
  [[ -n "$line" ]] || return 0
  pid=$(awk '{print $NF}' <<<"$line")
  name=$(tasklist //FI "PID eq ${pid}" //FO CSV //NH 2>/dev/null | head -n 1 | cut -d, -f1 | tr -d '"' || true)
  if [[ ! "$name" =~ [Dd]ocker|vpnkit ]]; then
    warn "Cổng ${port} đang được '${name:-pid ${pid}}' giữ. Container có thể không publish được cổng này."
  fi
}
