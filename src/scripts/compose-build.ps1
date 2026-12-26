<#
.SYNOPSIS
    Checks the configuration and builds images for the HRM local compose stacks.

.DESCRIPTION
    Checks only by default (dry run): validates the syntax and prints the services that would be built.
    Add -Build to really build. The build log is saved to src/logs/compose-build-<time>.log.
    Infrastructure and observability have no build step (images are only pulled); those targets are still validated.

.PARAMETER Target
    backend  : hrm.api (default)
    web      : hrm-web (SPA + nginx)
    all      : backend and web
    infra    : only validates docker-compose.infra.yml
    observability : only validates observability/docker-compose.yml

.PARAMETER Build
    Really build. Without this parameter it is a dry run.

.PARAMETER NoCache
    Build without cache (--no-cache).

.PARAMETER Pull
    Pull the latest base images before building (--pull).

.EXAMPLE
    .\scripts\compose-build.ps1                          # dry-run backend
    .\scripts\compose-build.ps1 -Target all -Build
    .\scripts\compose-build.ps1 -Target backend -Build -NoCache
#>
[CmdletBinding()]
param(
    [ValidateSet("backend", "web", "all", "infra", "observability")]
    [string]$Target = "backend",
    [switch]$Build,
    [switch]$NoCache,
    [switch]$Pull
)

. (Join-Path $PSScriptRoot "_common.ps1")

$SrcRoot = Split-Path -Parent $PSScriptRoot
Set-Location $SrcRoot

$Stacks = @{
    infra         = @("docker-compose.infra.yml")
    backend       = @("docker-compose.yml")
    web           = @("hrm-web/docker-compose.yml")
    observability = @("observability/docker-compose.yml")
}

# Targets that need a build (have a block "build:" in compose).
$BuildTargets = switch ($Target) {
    "backend" { @("backend") }
    "web"     { @("web") }
    "all"     { @("backend", "web") }
    default   { @() }
}

Assert-Docker

# 1. Validate the configuration of every selected target.
$ValidateTargets = switch ($Target) {
    "all"  { @("backend", "web") }
    default { @($Target) }
}
foreach ($t in $ValidateTargets) {
    Write-Info "Validate configuration: $t ($($Stacks[$t] -join ', '))"
    if ((Invoke-Compose $Stacks[$t] @("config", "--quiet")) -ne 0) {
        Write-Err "Configuration $t is not valid. Check $($Stacks[$t] -join ', ')."
        exit 1
    }
    Write-Ok "Configuration $t is valid."
}

if ($BuildTargets.Count -eq 0) {
    Write-Info "Target $Target has no build step (uses ready-made images). Done."
    exit 0
}

# 2. Dry run: print the plan and stop.
if (-not $Build) {
    foreach ($t in $BuildTargets) {
        Write-Info "Services to build ($t):"
        $services = & docker compose -f $Stacks[$t][0] config --services 2>$null
        $services | ForEach-Object { Write-Host "    - $_" }
        $cmd = "docker compose -f $($Stacks[$t][0]) build" + $(if ($NoCache) { " --no-cache" } else { "" }) + $(if ($Pull) { " --pull" } else { "" })
        Write-Host "    command: $cmd"
    }
    Write-Ok "DRY RUN complete, no image was built. Add -Build to really build."
    exit 0
}

# 3. Real build, log written to a file.
$LogDir = "logs"
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null
$LogFile = Join-Path $LogDir ("compose-build-" + (Get-Date -Format "yyyyMMdd-HHmmss") + ".log")

foreach ($t in $BuildTargets) {
    $rest = @("build")
    if ($NoCache) { $rest += "--no-cache" }
    if ($Pull)    { $rest += "--pull" }

    Write-Info "Build $t (log: $LogFile)..."
    $started = Get-Date
    $prev = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    & docker @(@("compose") + (@("-f", $Stacks[$t][0])) + $rest) *>> $LogFile
    $code = $LASTEXITCODE
    $ErrorActionPreference = $prev
    $secs = [int]((Get-Date) - $started).TotalSeconds

    if ($code -ne 0) {
        Write-Err "BUILD $t FAILED (exit $code) after $secs seconds. Last 50 log lines:"
        Get-Content $LogFile -Tail 50 | ForEach-Object { Write-Host $_ }
        Write-Info "Full log: $(Resolve-Path $LogFile)"
        exit $code
    }
    Write-Ok "BUILD $t succeeded after $secs seconds."
}

Write-Info "Log: $(Resolve-Path $LogFile)"
