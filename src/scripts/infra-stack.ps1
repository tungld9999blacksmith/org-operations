<#
.SYNOPSIS
    Manages the HRM local infrastructure with Docker: PostgreSQL, Redis, RedisInsight, Qdrant.

.DESCRIPTION
    Uses docker-compose.infra.yml. This stack must run first: the file creates the network
    "hrm-net" that backend, observability and frontend join. Volumes have fixed names, so data
    is kept on down. Only "clean" deletes the volumes.

.PARAMETER Action
    up     : start (default), wait until PostgreSQL and Redis are healthy
    wait   : only wait until PostgreSQL and Redis are healthy, do not start
    down   : stop and remove containers, KEEP volumes
    ps     : container status
    logs   : realtime log (Ctrl+C to exit)
    clean  : down + delete volumes. DATA IS LOST. Asks for confirmation unless -Force is set

.PARAMETER TimeoutSec
    Maximum time to wait for healthy, in seconds. Default 120.

.PARAMETER Force
    Skips the confirmation for clean.

.EXAMPLE
    .\scripts\infra-stack.ps1 up
    .\scripts\infra-stack.ps1 down
    .\scripts\infra-stack.ps1 clean -Force
#>
[CmdletBinding()]
param(
    [ValidateSet("up", "wait", "down", "ps", "logs", "clean")]
    [string]$Action = "up",
    [int]$TimeoutSec = 120,
    [switch]$Force
)

. (Join-Path $PSScriptRoot "_common.ps1")

$SrcRoot = Split-Path -Parent $PSScriptRoot
Set-Location $SrcRoot
$Files = @("docker-compose.infra.yml")

Assert-Docker

switch ($Action) {
    "up" {
        Write-Info "Starting infrastructure (postgres, redis, redisinsight, qdrant)..."
        Test-PortFree 5432
        Test-PortFree 6379
        if ((Invoke-Compose $Files @("up", "-d")) -ne 0) { Write-Err "Startup failed."; exit 1 }

        $pg = Get-ServiceContainer $Files "postgres"
        $rd = Get-ServiceContainer $Files "redis"
        if (-not (Wait-ContainerReady $pg $TimeoutSec)) { Write-Err "PostgreSQL is not healthy after $TimeoutSec seconds. See: .\scripts\infra-stack.ps1 logs"; exit 1 }
        if (-not (Wait-ContainerReady $rd $TimeoutSec)) { Write-Err "Redis is not healthy after $TimeoutSec seconds."; exit 1 }

        Invoke-Compose $Files @("ps") | Out-Null
        Write-Ok "PostgreSQL : localhost:5432  (database hrm, user hrm)"
        Write-Ok "Redis      : localhost:6379"
        Write-Ok "RedisInsight: http://localhost:5540"
        Write-Ok "Qdrant     : http://localhost:6333"
        Write-Info "Next step: run the backend. See technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md"
    }
    "wait" {
        $pg = Get-ServiceContainer $Files "postgres"
        $rd = Get-ServiceContainer $Files "redis"
        if (-not $pg -or -not $rd) { Write-Err "The infrastructure is not running. Run: .\scripts\infra-stack.ps1 up"; exit 1 }
        if (Wait-ContainerReady $pg $TimeoutSec) { Write-Ok "PostgreSQL is ready." } else { Write-Err "PostgreSQL is not ready."; exit 1 }
        if (Wait-ContainerReady $rd $TimeoutSec) { Write-Ok "Redis is ready." } else { Write-Err "Redis is not ready."; exit 1 }
    }
    "down" {
        Write-Info "Stopping and removing infrastructure containers (volumes are kept)..."
        if ((Invoke-Compose $Files @("down")) -ne 0) { exit 1 }
        Write-Ok "Stopped. Data remains in the hrm_* volumes."
    }
    "ps" {
        Invoke-Compose $Files @("ps") | Out-Null
    }
    "logs" {
        Write-Info "Realtime log (Ctrl+C to exit)..."
        Invoke-Compose $Files @("logs", "-f", "--tail=100") | Out-Null
    }
    "clean" {
        Write-Warn "This deletes the volumes hrm_postgres-data, hrm_redis-data, hrm_qdrant-data and the other infrastructure volumes."
        if (-not $Force) {
            $answer = Read-Host "Type YES to confirm"
            if ($answer -ne "YES") { Write-Info "Cancelled."; exit 0 }
        }
        if ((Invoke-Compose $Files @("down", "-v")) -ne 0) { exit 1 }
        Write-Ok "Infrastructure containers and volumes deleted."
    }
}
