# Hàm dùng chung cho các script compose local của HRM.
# Được dot-source từ infra-stack.ps1, dev-stack.ps1, compose-build.ps1.
# Chạy trên Windows PowerShell 5.1 và PowerShell 7.

$ErrorActionPreference = "Stop"

function Write-Info($msg) { Write-Host "[INFO]  $msg" -ForegroundColor Cyan }
function Write-Ok($msg)   { Write-Host "[OK]    $msg" -ForegroundColor Green }
function Write-Warn($msg) { Write-Host "[WARN]  $msg" -ForegroundColor Yellow }
function Write-Err($msg)  { Write-Host "[ERROR] $msg" -ForegroundColor Red }

function Assert-Docker {
    if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
        Write-Err "Chưa cài Docker. Xem https://docs.docker.com/get-docker/"
        exit 1
    }
    # `docker info` ghi cảnh báo ra stderr. Windows PowerShell 5.1 coi đó là lỗi khi
    # ErrorActionPreference = Stop, nên tạm hạ mức và chỉ kiểm tra exit code.
    $prev = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    docker info *> $null
    $code = $LASTEXITCODE
    $ErrorActionPreference = $prev
    if ($code -ne 0) {
        Write-Err "Docker daemon chưa chạy. Mở Docker Desktop, chờ engine sẵn sàng, rồi thử lại."
        exit 1
    }
}

function Get-ComposeFileArgs([string[]]$Files) {
    $out = @()
    foreach ($f in $Files) { $out += @("-f", $f) }
    return ,$out
}

# Chạy `docker compose -f <files> <rest...>`. Output in thẳng ra console; hàm chỉ trả về exit code.
function Invoke-Compose([string[]]$Files, [string[]]$Rest) {
    $all = @("compose") + (Get-ComposeFileArgs $Files) + $Rest
    & docker @all | Out-Host
    return $LASTEXITCODE
}

# Lấy id container của một service. Trả về chuỗi rỗng nếu chưa chạy.
function Get-ServiceContainer([string[]]$Files, [string]$Service) {
    $all = @("compose") + (Get-ComposeFileArgs $Files) + @("ps", "-q", $Service)
    $prev = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    $id = (& docker @all 2>$null)
    $ErrorActionPreference = $prev
    return ($id | Select-Object -First 1)
}

# Chờ container healthy (hoặc running nếu không có healthcheck). Trả về $true/$false.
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

# Chờ một URL trả về 2xx. Trả về $true/$false.
function Wait-HttpOk([string]$Url, [int]$TimeoutSec) {
    $deadline = (Get-Date).AddSeconds($TimeoutSec)
    while ((Get-Date) -lt $deadline) {
        try {
            $resp = Invoke-WebRequest -UseBasicParsing -Uri $Url -TimeoutSec 3
            if ($resp.StatusCode -ge 200 -and $resp.StatusCode -lt 300) { return $true }
        } catch {
            # chưa sẵn sàng, thử lại
        }
        Start-Sleep -Seconds 2
    }
    return $false
}

# Cảnh báo nếu một cổng đang được tiến trình không phải Docker giữ.
function Test-PortFree([int]$Port) {
    $listeners = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue
    if (-not $listeners) { return }
    foreach ($l in $listeners) {
        $proc = Get-Process -Id $l.OwningProcess -ErrorAction SilentlyContinue
        $name = if ($proc) { $proc.ProcessName } else { "pid $($l.OwningProcess)" }
        if ($name -notmatch "docker|com\.docker|vpnkit") {
            Write-Warn "Cổng $Port đang được '$name' giữ. Container có thể không publish được cổng này."
        }
    }
}
