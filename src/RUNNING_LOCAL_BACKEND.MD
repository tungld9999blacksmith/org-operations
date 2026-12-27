# Running the HRM backend on a local machine

This document is for developers running `HRM.Api` and the Onboarding module on Windows. Commands are written for PowerShell; the working directory is `hrm\src`.

> Detailed guides per environment (infrastructure, backend in Visual Studio 2026, observability, frontend) are in [../technical-notebook/README.md](../technical-notebook/README.md). This document keeps the general commands.
>
> Status: Onboarding has 15 process management endpoints (create, edit, new hires, steps, prep tasks, publish). The other parts of Onboarding (tickets, tracking, documents, new hire portal…) do not exist yet. See section 8.

---

## 1. Requirements

| Component | Version | Notes |
|---|---|---|
| .NET SDK | 10.0.x (tested: 10.0.404) | `dotnet --version` |
| Docker Desktop | recent version | Must be running before you use option A or B |
| dotnet-ef | 10.0.15 | Only needed to create a new migration: `dotnet tool install --global dotnet-ef --version 10.0.15` |
| Node.js | 22 LTS | Only needed to run the frontend `hrm-web` (Vite) |

Test accounts do not need an IdP. In the `Development`environment, the API accepts a simulated identity through headers (section 5).

---

## 2. Choose how to run

| Option | When to use | Main command |
|---|---|---|
| **A. Aspire** | Daily development: dashboard, PostgreSQL, Redis, ChromaDB, API and Vite run together | `dotnet run --project Host\HRM.AppHost` |
| **B. Docker Compose** | Testing close to staging: the API runs in a container | `docker compose -f docker-compose.infra.yml up -d` then `docker compose up -d --build` |
| **C. Infrastructure in Docker, API in Visual Studio 2026 or dotnet** | Debugging the API (breakpoints) | `docker compose -f docker-compose.infra.yml up -d`, then profile `http-infra` |

All three options use the same schema `hrm` and the same table structure `onb_*`. Option C is the main way to debug; see [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](../technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md).

---

## 3. Option A: Aspire (recommended for development)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet run --project Host\HRM.AppHost
```

- The first time, Docker pulls the image `postgres:18.7`, `redis:8.10.3`, `chromadb/chroma:1.5.9`. Wait until the terminal prints the Aspire dashboard URL.
- Open the dashboard and find the resource `hrm-api` to get the URL (the port is assigned by Aspire and is not fixed).
- The resource `hrm-web` is Vite. Skip it if you do not need the frontend.
- The API applies migrations at startup (`Database:MigrateOnStartup = true` in `appsettings.Development.json`).

Send telemetry to Grafana (optional): run `docker compose -f observability\docker-compose.yml up -d`, then set the user secret for AppHost:

```powershell
cd Host\HRM.AppHost
dotnet user-secrets set "Observability:CollectorEndpoint" "http://localhost:4317"
```

---

## 4. Option B: Docker Compose (similar to staging)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose -f docker-compose.infra.yml up -d     # infrastructure first: creates the hrm-net network
docker compose up -d --build                         # backend (hrm.api)
```

- The first run takes a few minutes: it builds the image `hrm.api:dev`. The image contains the API only; the SPA is a separate container (`hrm-web/docker-compose.yml`, port 5173).
- API: http://localhost:5145 (open only on `127.0.0.1`).
- Observability and the frontend are separate Docker projects and are not started by this command: see [technical-notebook/README.md](../technical-notebook/README.md).
- `docker-compose.override.yml` is loaded automatically and sets `ASPNETCORE_ENVIRONMENT=Development`. Option B therefore also enables the simulated headers (section 5). To run the real staging configuration, set the variable `HRM_ASPNETCORE_ENVIRONMENT=Staging` before running compose; a real OIDC provider is then required.
- View logs: `docker compose logs -f hrm.api`
- Stop: `docker compose down`. Delete the data as well: `docker compose down -v` (the database is lost).

### Optional environment variables for compose

| Variable | Default | Effect |
|---|---|---|
| `HRM_ASPNETCORE_ENVIRONMENT` | `Staging` (overridden to `Development` by the override file) | ASP.NET environment |
| `HRM_MIGRATE_ON_STARTUP` | `true` | Apply migrations at startup |
| `HRM_OIDC_AUTHORITY` | empty | OIDC IdP address (ADR-016) |
| `HRM_OIDC_AUDIENCE` | `hrm-api` | Token audience |
| `POSTGRES_PASSWORD` | `hrm_dev_password` | PostgreSQL password in compose |

Set them in PowerShell or in the file `.env` next to `docker-compose.yml` (do not commit it).

---

## 5. Option C: infrastructure in Docker, API with dotnet

Step 1 — start the infrastructure (PostgreSQL, Redis, RedisInsight, Qdrant):

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose -f docker-compose.infra.yml up -d
```

Step 2 — run the API. Profile `http-infra` already declares the connection strings to `localhost`:

```powershell
dotnet run --project Host\HRM.Api --launch-profile http-infra
```

The API listens on http://localhost:5145. Development Swagger/OpenAPI: http://localhost:5145/openapi/v1.json. Profile `http-infra-otel` also sends telemetry to the collector (`localhost:4317`).

In Visual Studio 2026: set `HRM.Api` as the startup project, select profile `http-infra` and press F5. Details: [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](../technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md).

---

## 6. Authentication during development (simulated headers)

Only used in `Development`. Enable it with `Authentication:DevHeader:Enabled = true` (already enabled in `appsettings.Development.json`). If this setting is on in any other environment, the application refuses to start.

| Header | Meaning | Example |
|---|---|---|
| `X-Dev-User-Id` | HRM user ID (positive integer). Required. | `1` |
| `X-Dev-Roles` | Roles, separated by commas | `ONB_HR` or `ONB_HR_ADMIN` |

Onboarding permission rules:

- `ONB_HR`: read and write (create, edit, publish).
- `ONB_HR_ADMIN`: read only (list, detail). Calling a write operation returns `403 ACCESS_DENIED`.
- Missing header or an invalid `X-Dev-User-Id` value: `401`.

With neither simulated headers nor an OIDC token, every endpoint `/api/v1/...` returns `401`.

---

## 7. Quick walkthrough

Run in PowerShell once the API is up (option A, B or C). Replace `http://localhost:5145` with your URL if it is different.

Create a batch process with one new hire:

```powershell
$base = "http://localhost:5145/api/v1"
$hr = @{ "X-Dev-User-Id" = "1"; "X-Dev-Roles" = "ONB_HR" }
$json = @{
    type = "BATCH"
    name = "Batch 01/12/2026 · Technology Division"
    startDate = "2026-12-01"
    people = @(@{ fullName = "Nguyễn Hoàng Nam"; email = "nam.nguyen@example.vn"; jobTitle = "Software Engineer"; departmentId = 31; source = "MANUAL" })
} | ConvertTo-Json -Depth 5
$body = [System.Text.Encoding]::UTF8.GetBytes($json)
$process = Invoke-RestMethod -Method Post -Uri "$base/onboarding/processes" -Headers $hr -ContentType "application/json; charset=utf-8" -Body $body
$process.id
$process.code
```

Add a step with a location (required to publish, BR-ONB-16):

```powershell
$step = @{ title = "Receive laptop, change the first-time password"; phase = "DAY1"; dayOffset = 0; startTime = "11:00"; endTime = "11:30"; location = "Floor 5 · IT desk" } | ConvertTo-Json
$stepBody = [System.Text.Encoding]::UTF8.GetBytes($step)
Invoke-RestMethod -Method Post -Uri "$base/onboarding/processes/$($process.id)/steps" -Headers $hr -ContentType "application/json; charset=utf-8" -Body $stepBody
```

Publish (DRAFT → RUNNING, opens a case for each new hire):

```powershell
Invoke-RestMethod -Method Post -Uri "$base/onboarding/processes/$($process.id)/publish" -Headers $hr
```

If a condition is missing, the API returns `422 PUBLISH_VALIDATION_FAILED` with `violations[]` listing every error. Read the process again:

```powershell
Invoke-RestMethod -Method Get -Uri "$base/onboarding/processes?status=RUNNING&timeStatus=OVERDUE&page=1&pageSize=20" -Headers $hr
```

Per-person value table (BR-ONB-18), changing the start date (BR-ONB-03) and other operations: see [openapi.yaml](../onboarding/docs/api/openapi.yaml).

---

## 8. Implemented scope and limits

All operations of [openapi.yaml](../onboarding/docs/api/openapi.yaml) exist: templates, processes, steps, owners and tickets, expected results, preparation tasks, cases, documents, portal, mail, library, sessions, integration plan, AI suggestions, and notifications. The roles of each operation are in [permissions.md](../onboarding/docs/permissions.md).

Development replaces the systems that are not chosen yet:

| Part | In Development | Replace later |
|---|---|---|
| OCR | `Ocr:Provider = Fake`: fixed sample values; the file is never read | [ocr-integration.md](../technical-notebook/backend/guide/ocr-integration.md) |
| Email | `Email:Provider = Log`: nothing is sent; the log only says that a letter would be sent | `Email:Provider = Smtp` and its settings (not tested against a real server yet) |
| Departments and employees | `Organization:SeedDemoData = true`: fictional data | The organization source, not decided yet |
| New hire accounts | Publishing gives each case a portal user ID; sign in with `X-Dev-User-Id` and the role `NEW_HIRE` | Temporary accounts (NFR-SEC-04) |
| AI | `Ai:Enabled = false`: AI operations return `500` | Section `Ai` |

To act as the new hire, read `portal_user_id` in table `hrm.onb_case`, then:

```powershell
$newHire = @{ "X-Dev-User-Id" = "<portal_user_id>"; "X-Dev-Roles" = "NEW_HIRE" }
Invoke-RestMethod -Method Get -Uri "$base/portal/me" -Headers $newHire
```

Not available yet:

- Tracking of contract signatures (BR-ONB-08): the contract has no operation for it.
- Public holidays in the working calendar (deadlines count Monday–Friday).
- Roles from the HRM database (ADR-016). Roles are read from claims.
- Malware scan of uploaded files, and encryption of the identity number (Q-14).

---

## 9. Related configuration

`Host/HRM.Api/appsettings.json`, section `Onboarding` (business parameters, proposed, not yet confirmed by HR):

| Key | Default | Meaning |
|---|---|---|
| `Onboarding:TimeZoneId` | `Asia/Ho_Chi_Minh` | Time zone for deadlines and the D0 date |
| `Onboarding:DefaultDeadline` | `17:30` | Deadline time when a step has no end time (BR-ONB-20) |
| `Onboarding:DueSoonWindow` | `02:00:00` | Range for "Due soon" (BR-ONB-20 still open) |
| `Onboarding:OcrThreshold` | `0.85` | OCR values below this confidence are not filled in (Q-06) |
| `Onboarding:OcrInlineTimeout` | `00:00:15` | Longer OCR continues in the background |
| `Onboarding:DeferMaxDays` | `30` | Latest date for a deferred document (BR-DOC-07) |
| `Onboarding:ProbationDays`, `ProbationReviewDaysBefore` | `60`, `10` | Probation length and review reminder |
| `Onboarding:PassScore`, `MaxTestAttempts` | `80`, `2` | Training test (BR-ONB-13) |
| `Onboarding:ConsentPolicyVersion` | `2026-01` | A new version asks every new hire for consent again |
| `Onboarding:Policies` | empty | Policies the new hire confirms |
| `Onboarding:Reminder:*` | every 15 min; 24 h, 48 h | Reminder job (BR-ONB-07, BR-ONB-17) |
| `Tickets:AcceptCutoff` | `17:00` | Acceptance deadline on the next working day (BR-ONB-17) |

Other keys:

| Key | Notes |
|---|---|
| `Database:MigrateOnStartup` | `true` in Development and Staging; `false` in Production (run migrations through a separate procedure) |
| `Authentication:Authority`, `Authentication:Audience` | OIDC. Leave empty while there is no IdP |
| `Authentication:DevHeader:Enabled` | Only `true` in Development |

---

## 10. Migrations and database

Existing migrations are in `Platform/HRM.Platform.Persistence/Migrations/`.

Create a new migration after changing the EF model:

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet ef migrations add <TenMigration> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --output-dir Migrations --context HrmDbContext
```

This command needs the variable `ConnectionStrings__hrm` and `ConnectionStrings__redis` set in the environment (any value; no real connection is needed). When the API runs, migrations are applied automatically if `Database:MigrateOnStartup` are `true`.

Apply migrations manually (for example in Production):

```powershell
dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
```

All tables are in schema `hrm`. Onboarding tables have the prefix `onb_`.

---

## 11. Testing

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet test Tests\HRM.UnitTests
```

The unit tests cover the domain rules (deadlines, processes, templates, documents, cases, tickets), file reading, and the background OCR handler. Integration tests with a real PostgreSQL (Testcontainers) and dependency rule checks (NetArchTest) do not exist yet.

---

## 12. Troubleshooting

| Symptom | Common cause | Fix |
|---|---|---|
| The API exits right after startup and the log mentions `Npgsql` or migration | PostgreSQL is not running or the connection string is wrong | Run `docker compose up -d postgres`, check `ConnectionStrings__hrm` |
| `/health` returns `503` | A dependent health check (PostgreSQL, Redis) cannot connect | Check both containers and read the log |
| Every API returns `401` | Missing `X-Dev-User-Id` or simulated headers are not enabled | See section 6 |
| `403 ACCESS_DENIED` | The role is not sufficient | Use `ONB_HR` for write operations |
| `500 INTERNAL_SERVER_ERROR` | Internal error or the database is down | Take the `traceId` from the response and search for it in the API log |
| `port is already allocated` from compose | Ports 5432 or 6379 are used by an installed PostgreSQL/Redis | Stop the conflicting service or change the port in `docker-compose.yml` |
| The Docker build fails at step `npm ci` | `package-lock.json` of `hrm-web` is out of sync with `package.json` | Run `npm install` in `hrm-web` then commit the lock file |
| `NU1605` during restore | Package versions do not match | Pinned `Microsoft.Extensions.AI.Abstractions` 10.11.0 in `HRM.Platform.Abstractions` |

The local API log appears in the terminal (option C) or in the Aspire dashboard (option A). In Docker: `docker compose logs -f hrm.api`.
