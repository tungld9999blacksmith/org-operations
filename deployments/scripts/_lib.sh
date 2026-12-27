#!/usr/bin/env bash
# Shared helpers for the server scripts. Sourced, not run.
# Every script writes a log file to $HRM_LOG_DIR (default: <hrm home>/logs) and to the terminal.

set -Eeuo pipefail

HRM_HOME="${HRM_HOME:-/opt/hrm}"
HRM_LOG_DIR="${HRM_LOG_DIR:-$HRM_HOME/logs}"
HRM_STATE_DIR="${HRM_STATE_DIR:-$HRM_HOME/state}"
HRM_COMPOSE_FILE="${HRM_COMPOSE_FILE:-$HRM_HOME/docker-compose.server.yml}"
HRM_ENV_FILE="${HRM_ENV_FILE:-$HRM_HOME/.env}"

# Start logging: everything printed after this goes to the terminal and to the log file.
# $1 = action name (deploy, smoke, backup, restore, rollback).
log_start() {
  local action="$1" env_name="${HRM_ENV_NAME:-unknown}"
  mkdir -p "$HRM_LOG_DIR"
  HRM_LOG_FILE="$HRM_LOG_DIR/$(date -u +%Y%m%dT%H%M%SZ)-${env_name}-${action}.log"
  exec > >(tee -a "$HRM_LOG_FILE") 2>&1
  log info "start action=$action env=$env_name host=$(hostname) user=$(id -un) log=$HRM_LOG_FILE"
}

# log <level> <message>: one line, UTC timestamp, greppable key=value where possible.
log() {
  local level="$1"; shift
  printf '%s level=%s %s\n' "$(date -u +%Y-%m-%dT%H:%M:%SZ)" "$level" "$*"
}

die() { log error "$*"; exit 1; }

on_error() {
  local code=$? line=${BASH_LINENO[0]:-?}
  log error "failed exit=$code line=$line command=\"${BASH_COMMAND}\""
}
trap on_error ERR

# Load the environment file so scripts know HRM_ENV_NAME, HRM_REGISTRY, passwords, etc.
load_env() {
  [[ -f "$HRM_ENV_FILE" ]] || die "env file not found: $HRM_ENV_FILE (copy deployments/compose/.env.example)"
  local perms
  perms=$(stat -c '%a' "$HRM_ENV_FILE" 2>/dev/null || echo "?")
  [[ "$perms" == "600" || "$perms" == "?" ]] || log warn "env file permissions are $perms; expected 600"
  set -a
  # shellcheck disable=SC1090
  source "$HRM_ENV_FILE"
  set +a
}

compose() {
  docker compose --env-file "$HRM_ENV_FILE" -f "$HRM_COMPOSE_FILE" "$@"
}

require_docker() {
  command -v docker >/dev/null || die "docker is not installed"
  docker info >/dev/null 2>&1 || die "docker daemon is not reachable"
  docker compose version >/dev/null 2>&1 || die "docker compose v2 plugin is missing"
}

# Deploy history: one line per deploy, newest last. Format: <utc time> <env> <tag> <result> <actor>
history_file() { echo "$HRM_STATE_DIR/deploy-history.log"; }

record_history() {
  mkdir -p "$HRM_STATE_DIR"
  printf '%s %s %s %s %s\n' "$(date -u +%Y-%m-%dT%H:%M:%SZ)" "${HRM_ENV_NAME:-unknown}" "$1" "$2" "${HRM_ACTOR:-$(id -un)}" >> "$(history_file)"
}

current_tag() {
  local f; f=$(history_file)
  [[ -f "$f" ]] || return 0
  awk '$4=="success"{t=$3} END{print t}' "$f"
}

previous_tag() {
  local f; f=$(history_file)
  [[ -f "$f" ]] || return 0
  awk '$4=="success"{p=c; c=$3} END{print p}' "$f"
}
