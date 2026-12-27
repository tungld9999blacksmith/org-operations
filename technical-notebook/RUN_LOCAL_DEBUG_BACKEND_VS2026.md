# Debug the HRM.Api backend with Visual Studio 2026

How to run and debug the API (`HRM.Api`) in Visual Studio 2026, with the infrastructure running in Docker. Breakpoints, hot reload, and Edit and Continue work as in any .NET application. There is also a part on running the API in a container for checks close to staging.

Before you start: [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) is running (`postgres` and `redis` healthy).

## 1. Option A — debug in Visual Studio (recommended)

### 1.1. Open the solution

Open `hrm\src\HRM.slnx` with Visual Studio 2026. Set `HRM.Api` as the startup project (right-click → **Set as Startup Project**).

### 1.2. Choose a profile

On the toolbar, choose the profile in the list next to the Start button:

| Profile | When | Main environment variables |
|---|---|---|
| `http-infra` | Normal debugging, no telemetry sent | `ConnectionStrings__hrm`, `ConnectionStrings__redis`, `ASPNETCORE_ENVIRONMENT=Development` |
| `http-infra-otel` | Debugging and viewing traces in Grafana (needs [observability](RUN_LOCAL_DEBUG_OBSERVABILITY.md)) | same as above, plus `OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317` |
| `http` | Runs without infrastructure (checks `/health` or connection errors) | only `ASPNETCORE_ENVIRONMENT` |
| `https` | Requires local HTTPS | same as `http` |

Profile `http-infra` and `http-infra-otel` already declares the connection strings pointing to `localhost` (xem `Properties/launchSettings.json`). No user-secrets are needed.

### 1.3. Run and set breakpoints

Press **F5** (or **Ctrl+F5** without debugging). On the first run in Development, the API applies EF Core migrations to the database `hrm` (`Database:MigrateOnStartup = true`). If the log shows the statements `CREATE TABLE` / `INSERT INTO hrm.__ef_migrations_history` when migrations are applied, and no error `Npgsql` , it is correct.

Open a browser or PowerShell:

```powershell
curl http://localhost:5145/health
```

`/health` returns `200` when PostgreSQL and Redis are reachable. If `503`, check the infrastructure.

Set a breakpoint in `Modules\Onboarding\Features\...\Handler.cs`. Call the API (see section 3), and the breakpoint will stop.

### 1.4. Data and migrations

- Migrations are in `Platform\HRM.Platform.Persistence\Migrations`.
- Create a new migration after changing an entity:

  ```powershell
  cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
  $env:ConnectionStrings__hrm = "Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password"
  $env:ConnectionStrings__redis = "localhost:6379"
  dotnet ef migrations add <TenMigration> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --output-dir Migrations --context HrmDbContext
  ```

  Requires `dotnet-ef` 10.0.15 (`dotnet tool install --global dotnet-ef --version 10.0.15`).

## 2. Option B — run with the dotnet CLI (no Visual Studio needed)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet run --project Host\HRM.Api --launch-profile http-infra
```

Suitable when you debug with VS Code or only need a quick check.

## 3. Try the API

Simulated sign-in headers (only when `ASPNETCORE_ENVIRONMENT=Development`):

| Header | Example | Meaning |
|---|---|---|
| `X-Dev-User-Id` | `1` | User id (required) |
| `X-Dev-Roles` | `ONB_HR` | `ONB_HR` writes and reads; `ONB_HR_ADMIN` reads only |

```powershell
$hr = @{ "X-Dev-User-Id" = "1"; "X-Dev-Roles" = "ONB_HR" }
Invoke-RestMethod -Uri "http://localhost:5145/api/v1/onboarding/processes?page=1&pageSize=20" -Headers $hr
```

Creating a process and the full flow: see `hrm/src/RUNNING_LOCAL_BACKEND.MD` section 7.

## 4. Option C — debug the API in a container (check close to staging)

When you need to run the exact image that will be deployed, use `hrm/src/docker-compose.yml` (same `docker-compose.override.yml`, Development environment):

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose up -d --build
```

- API: http://localhost:5145.
- The container calls the infrastructure through `postgres`, `redis`, `qdrant`, and sends telemetry to `otel-collector` if the observability stack is running.
- View logs: `docker compose logs -f hrm.api`.
- Restart after code changes: `docker compose up -d --build hrm.api`.

Note: the debugger is not attached to the container. For breakpoints, use option A or B. Visual Studio can debug a container (profile **Docker**) when `docker-compose.dcproj` is the startup project, but still needs `docker-compose.infra.yml` to run first.

## 5. Stop

- Visual Studio: **Shift+F5** or the Stop button.
- Container: `docker compose down` (in `hrm\src`).
- Infrastructure: see [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) section 6.

## 6. Incidents

| Symptom | Cause | How to handle |
|---|---|---|
| `/health` returns `503` | PostgreSQL or Redis cannot be reached | `docker compose -f docker-compose.infra.yml ps`; check the connection string in the profile |
| Startup error `Npgsql` or `password authentication failed` | The connection string does not match the container | Compare `Password` with `POSTGRES_PASSWORD` (default `hrm_dev_password`) |
| Every API returns `401` | Missing `X-Dev-User-Id`, or not in Development | See section 3; `ASPNETCORE_ENVIRONMENT` must be `Development` |
| `403 ACCESS_DENIED` | The role is not enough | Use `X-Dev-Roles: ONB_HR` for write operations |
| Traces do not appear in Grafana | Running the profile `http-infra` (without OTel) | Use `http-infra-otel` and turn on observability |
| The log warns `Failed to export` | The collector is not running | Normal when observability is off; turn on the stack or remove `OTEL_EXPORTER_OTLP_ENDPOINT` |
| Editing `Program.cs` has no effect | An old build is running | Stop and run again, or use Hot Reload |
