<#
.SYNOPSIS
    Controls the whole HRM local compose stack: infrastructure, backend, and optionally observability and frontend.

.DESCRIPTION
    Order for "up": infrastructure -> backend (hrm.api, with docker-compose.override.yml for Development)
    -> observability (with -WithObservability) -> frontend (with -WithWeb).
    The backend applies migrations at startup (Database:MigrateOnStartup = true in Development).
    Order for "down": frontend -> observability -> backend -> infrastructure. Volumes are kept.

.PARAMETER Action
    up      : start (default) and wait until backend /health returns 200
    down    : stop the stacks, keep volumes
    restart : restart the backend
    ps      : status of the stacks
    logs    : log backend realtime
    clean   : down + delete the volumes of all stacks. DATA IS LOST. Asks for confirmation unless -Force is set

.PARAMETER WithObservability
    Starts the LGTM stack and OpenTelemetry Collector (observability/docker-compose.yml).

.PARAMETER WithWeb
    Starts the frontend in an nginx container (hrm-web/docker-compose.yml). Do not use together with npm run dev (port 5173).

.PARAMETER Build
    Rebuilds the backend image (and the frontend with -WithWeb) before running.

.PARAMETER Force
    Skips the confirmation for clean.

.EXAMPLE
    .\scripts\dev-stack.ps1 up
    .\scripts\dev-stack.ps1 up -WithObservability -Build
    .\scripts\dev-stack.ps1 down
#>
[CmdletBinding()]
param(
    [ValidateSet("up", "down", "restart", "ps", "logs", "clean")]
    [string]$Action = "up",
    [switch]$WithObservability,
    [switch]$WithWeb,
    [switch]$Build,
    [switch]$Force
)

. (Join-Path $PSScriptRoot "_common.ps1")

$SrcRoot = Split-Path -Parent $PSScriptRoot
Set-Location $SrcRoot

$InfraFiles   = @("docker-compose.infra.yml")
$BackendFiles = @("docker-compose.yml", "docker-compose.override.yml")
$ObsFiles     = @("observability/docker-compose.yml")
$WebFiles     = @("hrm-web/docker-compose.yml")

Assert-Docker

function Start-Stack([string]$Name, [string[]]$Files, [string[]]$Rest) {
    Write-Info "Starting $Name..."
    if ((Invoke-Compose $Files $Rest) -ne 0) { Write-Err "$Name failed to start."; exit 1 }
}

switch ($Action) {
    "up" {
        # 1. Infrastructure: creates the hrm-net network before any other stack.
        & (Join-Path $PSScriptRoot "infra-stack.ps1") -Action up
        if ($LASTEXITCODE -ne 0) { exit 1 }

        # 2. Backend.
        $backendRest = @("up", "-d")
        if ($Build) { $backendRest += "--build" }
        Start-Stack "backend (hrm.api)" $BackendFiles $backendRest

        # 3. Observability (optional). Only the collector joins hrm-net.
        if ($WithObservability) {
            Test-PortFree 4317
            Test-PortFree 3000
            Start-Stack "observability (LGTM + collector)" $ObsFiles @("up", "-d")
        }

        # 4. Frontend (optional).
        if ($WithWeb) {
            $webRest = @("up", "-d")
            if ($Build) { $webRest += "--build" }
            Start-Stack "frontend (hrm-web)" $WebFiles $webRest
        }

        Write-Info "Waiting for backend /health..."
        if (Wait-HttpOk "http://127.0.0.1:5145/health" 180) {
            Write-Ok "Backend is ready: http://localhost:5145/api/v1"
        } else {
            Write-Err "The backend did not return 200 at /health after 180 seconds. See: .\scripts\dev-stack.ps1 logs"
            exit 1
        }
        Write-Ok "Frontend      : $(if ($WithWeb) { 'http://localhost:5173' } else { 'not started (use npm run dev or add -WithWeb)' })"
        Write-Ok "Grafana       : $(if ($WithObservability) { 'http://localhost:3000' } else { 'not started (add -WithObservability)' })"
        Write-Ok "OpenAPI (dev) : http://localhost:5145/openapi/v1.json"
    }
    "down" {
        if ($WithWeb) { Invoke-Compose $WebFiles @("down") | Out-Null }
        if ($WithObservability) { Invoke-Compose $ObsFiles @("down") | Out-Null }
        Invoke-Compose $BackendFiles @("down") | Out-Null
        Invoke-Compose $InfraFiles @("down") | Out-Null
        Write-Ok "Stacks stopped. Volumes are kept."
    }
    "restart" {
        Invoke-Compose $BackendFiles @("restart", "hrm.api") | Out-Null
        Write-Ok "hrm.api restarted."
    }
    "ps" {
        Write-Info "Infrastructure:";   Invoke-Compose $InfraFiles @("ps") | Out-Null
        Write-Info "Backend:";   Invoke-Compose $BackendFiles @("ps") | Out-Null
        Write-Info "Observability:"; Invoke-Compose $ObsFiles @("ps") | Out-Null
        Write-Info "Frontend:";  Invoke-Compose $WebFiles @("ps") | Out-Null
    }
    "logs" {
        Write-Info "Backend log (Ctrl+C to exit)..."
        Invoke-Compose $BackendFiles @("logs", "-f", "--tail=100", "hrm.api") | Out-Null
    }
    "clean" {
        Write-Warn "This deletes ALL infrastructure and observability volumes (PostgreSQL, Redis, Qdrant, log and trace data)."
        if (-not $Force) {
            $answer = Read-Host "Type YES to confirm"
            if ($answer -ne "YES") { Write-Info "Cancelled."; exit 0 }
        }
        if ($WithWeb) { Invoke-Compose $WebFiles @("down", "-v") | Out-Null }
        Invoke-Compose $ObsFiles @("down", "-v") | Out-Null
        Invoke-Compose $BackendFiles @("down", "-v") | Out-Null
        Invoke-Compose $InfraFiles @("down", "-v") | Out-Null
        Write-Ok "Cleaned up."
    }
}
