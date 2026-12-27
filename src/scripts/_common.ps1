# Shared functions for the HRM local compose scripts.
# Dot-sourced from infra-stack.ps1, dev-stack.ps1, compose-build.ps1.
# Runs on Windows PowerShell 5.1 and PowerShell 7.

$ErrorActionPreference = "Stop"

function Write-Info($msg) { Write-Host "[INFO]  $msg" -ForegroundColor Cyan }
function Write-Ok($msg)   { Write-Host "[OK]    $msg" -ForegroundColor Green }
function Write-Warn($msg) { Write-Host "[WARN]  $msg" -ForegroundColor Yellow }
function Write-Err($msg)  { Write-Host "[ERROR] $msg" -ForegroundColor Red }

function Assert-Docker {
    if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
        Write-Err "Docker is not installed. See https://docs.docker.com/get-docker/"
        exit 1
    }
    # `docker info` writes warnings to stderr. Windows PowerShell 5.1 treats that as an error when
    # ErrorActionPreference = Stop, so lower the level temporarily and only check the exit code.
    $prev = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    docker info *> $null
    $code = $LASTEXITCODE
    $ErrorActionPreference = $prev
    if ($code -ne 0) {
        Write-Err "The Docker daemon is not running. Open Docker Desktop, wait until the engine is ready, then try again."
        exit 1
    }
}

function Get-ComposeFileArgs([string[]]$Files) {
    $out = @()
    foreach ($f in $Files) { $out += @("-f", $f) }
    return ,$out
}

# Runs `docker compose -f <files> <rest...>`. Output goes straight to the console; the function only returns the exit code.
function Invoke-Compose([string[]]$Files, [string[]]$Rest) {
    $all = @("compose") + (Get-ComposeFileArgs $Files) + $Rest
    & docker @all | Out-Host
    return $LASTEXITCODE
}

# Gets the container id of a service. Returns an empty string if it is not running.
function Get-ServiceContainer([string[]]$Files, [string]$Service) {
    $all = @("compose") + (Get-ComposeFileArgs $Files) + @("ps", "-q", $Service)
    $prev = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    $id = (& docker @all 2>$null)
    $ErrorActionPreference = $prev
    return ($id | Select-Object -First 1)
}

# Waits for a container to be healthy (or running if it has no healthcheck). Returns $true/$false.
function Wait-ContainerReady([string]$Id, [int]$TimeoutSec) {
    $deadline = (Get-Date).AddSeconds($TimeoutSec)
    while ((Get-Date) -lt $deadline) {
        if ($Id) {
            $prev = $ErrorActionPreference
            $ErrorActionPreference = "Continue"
            $status = (docker inspect -f '{{if .State.Health}}{{.State.Health.Status}}{{else}}{{.State.Status}}{{end}}' $Id 2>$null)
            $ErrorActionPreference = $prev
            if ($status -eq "healthy" -or $status -eq "running") { return $true }
        }
        Start-Sleep -Seconds 2
    }
    return $false
}

# Waits for a URL to return 2xx. Returns $true/$false.
function Wait-HttpOk([string]$Url, [int]$TimeoutSec) {
    $deadline = (Get-Date).AddSeconds($TimeoutSec)
    while ((Get-Date) -lt $deadline) {
        try {
            $resp = Invoke-WebRequest -UseBasicParsing -Uri $Url -TimeoutSec 3
            if ($resp.StatusCode -ge 200 -and $resp.StatusCode -lt 300) { return $true }
        } catch {
            # not ready yet, try again
        }
        Start-Sleep -Seconds 2
    }
    return $false
}

# Warns if a port is held by a non-Docker process.
function Test-PortFree([int]$Port) {
    $listeners = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue
    if (-not $listeners) { return }
    foreach ($l in $listeners) {
        $proc = Get-Process -Id $l.OwningProcess -ErrorAction SilentlyContinue
        $name = if ($proc) { $proc.ProcessName } else { "pid $($l.OwningProcess)" }
        if ($name -notmatch "docker|com\.docker|vpnkit") {
            Write-Warn "Port $Port is held by '$name' . The container may not be able to publish this port."
        }
    }
}
