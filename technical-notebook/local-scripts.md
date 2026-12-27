# Scripts for the local compose stacks

The folder `hrm/src/scripts/` has three scripts, each in two versions: PowerShell (`.ps1`, runs on Windows PowerShell 5.1 and PowerShell 7) and shell (`.sh`, runs in Git Bash). Both versions have the same parameters and behavior. The scripts are based on `infra-stack` and `dev-stack` of EV Care, without the Railway, git hook, and AI logging parts.

| Script | What it does | Details |
|---|---|---|
| `infra-stack` | Infrastructure: PostgreSQL, Redis, RedisInsight, Qdrant | Section 2 |
| `dev-stack` | Whole stack: infrastructure, backend, optional observability and frontend | Section 3 |
| `compose-build` | Validates configuration and builds images (backend, web) | Section 4 |
| `_common` | Shared functions (not run directly) | — |

## 1. Preparation

- Docker Desktop is running. The scripts check this first and report an error if the daemon is not ready.
- Run from `hrm\src` (PowerShell) or `hrm/src` (Git Bash). The scripts change to their own folder, so relative paths are always correct.
- PowerShell: if the script is blocked, use `powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\dev-stack.ps1 up` or set the policy for the user: `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`.
- Git Bash: grant execute permission if needed: `chmod +x scripts/*.sh`.

Syntax:

| | PowerShell | Git Bash |
|---|---|---|
| Action | `.\scripts\dev-stack.ps1 up` | `./scripts/dev-stack.sh up` |
| Named parameters | `-WithObservability -WithWeb -Build` | `--with-observability --with-web --build` |
| Skip confirmation | `-Force` | `-f` or `--force` |
| Help | `Get-Help .\scripts\dev-stack.ps1 -Full` | `./scripts/compose-build.sh --help` |

## 2. infra-stack: infrastructure

The infrastructure must run first: the file `docker-compose.infra.yml` creates the network `hrm-net` that the other stacks join.

| Action | What to do |
|---|---|
| `up` (default) | Starts, warns if port 5432 or 6379 is held by another process, waits for PostgreSQL and Redis to be healthy |
| `wait` | Only waits for healthy, does not start |
| `down` | Stops and removes containers, keeps volumes |
| `ps` | Status |
| `logs` | Log realtime |
| `clean` | Deletes volumes as well. Asks for confirmation: type `YES`. Without confirmation nothing is deleted |

Extra parameters: `-TimeoutSec` (PowerShell) or `--timeout` (sh), default 120 seconds.

```powershell
.\scripts\infra-stack.ps1 up
.\scripts\infra-stack.ps1 down
```

```bash
./scripts/infra-stack.sh up
./scripts/infra-stack.sh clean --force   # DATA LOSS
```

## 3. dev-stack: the whole stack

Order for `up`: infrastructure, backend (`docker-compose.yml` plus `docker-compose.override.yml`), observability (with the flag), frontend (with the flag). Finally the script waits until `http://127.0.0.1:5145/health` returns 200, at most 180 seconds.

| Action | What to do |
|---|---|
| `up` | Starts the stacks. `-Build` rebuilds the backend image (and the frontend if `-WithWeb` is set) |
| `down` | Stops in reverse order, keeps volumes. Stops observability and frontend only if the matching flag is set |
| `restart` | Restart `hrm.api` |
| `ps` | Status of each stack |
| `logs` | Log `hrm.api` realtime |
| `clean` | Deletes volumes of every stack, asks for confirmation |

```powershell
.\scripts\dev-stack.ps1 up                              # infrastructure + backend
.\scripts\dev-stack.ps1 up -WithObservability -WithWeb -Build
.\scripts\dev-stack.ps1 down -WithObservability -WithWeb
```

```bash
./scripts/dev-stack.sh up --with-observability --with-web
./scripts/dev-stack.sh restart
```

Note:

- The frontend container and `npm run dev` use the same port 5173. Turn on only one of them.
- The backend applies migrations at startup in Development. See [backend/guide/migrations.md](backend/guide/migrations.md).
- If the backend starts before PostgreSQL is ready, the container restarts by itself (`restart: on-failure`). The script waits for `/health` , so you do not need to do anything else.

## 4. compose-build: check and build

By default it only checks (dry-run): validates the compose syntax and prints the services that would be built. Add `-Build` (or `--build`) to really build. The build log is always written to `src/logs/compose-build-<time>.log` (this folder is already in `.gitignore`).

| Target | Validate | Build |
|---|---|---|
| `backend` (default) | `docker-compose.yml` | `hrm.api` |
| `web` | `hrm-web/docker-compose.yml` | `hrm-web` |
| `all` | backend and web | backend and web |
| `infra` | `docker-compose.infra.yml` | none (validation only) |
| `observability` | `observability/docker-compose.yml` | none (validation only) |

```powershell
.\scripts\compose-build.ps1                              # dry-run backend
.\scripts\compose-build.ps1 -Target all -Build
.\scripts\compose-build.ps1 -Target backend -Build -NoCache
```

```bash
./scripts/compose-build.sh                               # dry-run backend
./scripts/compose-build.sh --target all --build
./scripts/compose-build.sh --target backend --build --no-cache --pull
```

When a build fails, the script prints the last 50 log lines and exits with the docker error code. The full log is in the printed log file.

Cache: `.dockerignore` of `hrm/src` excludes `scripts/`, `logs/`, `hrm-web/`, `Tests/` , so editing a script does not invalidate the backend cache. A backend build without code changes takes a few seconds.

## 5. Common sequences

```text
First time / after changing a Dockerfile:
  compose-build -Target all -Build
  infra-stack up
  dev-stack up -WithObservability -WithWeb

Every day:
  infra-stack up          (if not running)
  dev-stack up
  ... debug in Visual Studio 2026 (http-infra profile) or use the container ...
  dev-stack down

Clean up (DATA LOSS):
  dev-stack clean
```

## 6. Incidents

| Symptom | Cause | How to handle |
|---|---|---|
| `Docker daemon is not running` | Docker Desktop is not open or the engine is not ready | Open Docker Desktop, wait for the engine, try again |
| `Port 5432 is held by 'postgres'` | PostgreSQL installed on Windows is running | Stop that service in `services.msc` |
| `Backend does not return 200 at /health after 180 seconds` | PostgreSQL or Redis is not healthy, or a migration failed | `dev-stack logs`; check `infra-stack ps` |
| Warning `volume ... was created for project "hrm"` | The volume was created when there was only one project `hrm`. Compose still uses the right volume | Can be ignored |
| The PowerShell script reports `running scripts is disabled` | Execution policy | See section 1 |
| Build `FAILED` | Error in the Dockerfile or code | Read the last 50 lines, or open the log file |
| `Invalid target` (PowerShell) | `ValidateSet` rejects the value | Use one of the targets in section 4 |

## 7. Related

- [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md): infrastructure and connections.
- [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md): debug backend.
- [README.md](README.md): the four environments and the startup order.
