<#
.SYNOPSIS
    Điều khiển toàn bộ stack compose local của HRM: hạ tầng, backend, và tuỳ chọn observability, frontend.

.DESCRIPTION
    Thứ tự khi "up": hạ tầng -> backend (hrm.api, có docker-compose.override.yml cho Development)
    -> observability (nếu có -WithObservability) -> frontend (nếu có -WithWeb).
    Backend tự áp migration khi khởi động (Database:MigrateOnStartup = true ở Development).
    Thứ tự khi "down": frontend -> observability -> backend -> hạ tầng. Volume được giữ.

.PARAMETER Action
    up      : khởi động (mặc định) và chờ backend /health trả 200
    down    : dừng các stack, giữ volume
    restart : khởi động lại backend
    ps      : trạng thái các stack
    logs    : log backend realtime
    clean   : down + xoá volume của tất cả stack. MẤT DỮ LIỆU. Hỏi xác nhận, trừ khi có -Force

.PARAMETER WithObservability
    Bật stack LGTM và OpenTelemetry Collector (observability/docker-compose.yml).

.PARAMETER WithWeb
    Bật frontend trong container nginx (hrm-web/docker-compose.yml). Không dùng cùng lúc với npm run dev (cổng 5173).

.PARAMETER Build
    Build lại image backend (và frontend nếu có -WithWeb) trước khi chạy.

.PARAMETER Force
    Bỏ qua hỏi xác nhận khi clean.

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
    Write-Info "Khởi động $Name..."
    if ((Invoke-Compose $Files $Rest) -ne 0) { Write-Err "$Name khởi động thất bại."; exit 1 }
}

switch ($Action) {
    "up" {
        # 1. Hạ tầng: tạo network hrm-net trước mọi stack khác.
        & (Join-Path $PSScriptRoot "infra-stack.ps1") -Action up
        if ($LASTEXITCODE -ne 0) { exit 1 }

        # 2. Backend.
        $backendRest = @("up", "-d")
        if ($Build) { $backendRest += "--build" }
        Start-Stack "backend (hrm.api)" $BackendFiles $backendRest

        # 3. Observability (tuỳ chọn). Chỉ collector nối vào hrm-net.
        if ($WithObservability) {
            Test-PortFree 4317
            Test-PortFree 3000
            Start-Stack "observability (LGTM + collector)" $ObsFiles @("up", "-d")
        }

        # 4. Frontend (tuỳ chọn).
        if ($WithWeb) {
            $webRest = @("up", "-d")
            if ($Build) { $webRest += "--build" }
            Start-Stack "frontend (hrm-web)" $WebFiles $webRest
        }

        Write-Info "Chờ backend /health..."
        if (Wait-HttpOk "http://127.0.0.1:5145/health" 180) {
            Write-Ok "Backend sẵn sàng: http://localhost:5145/api/v1"
        } else {
            Write-Err "Backend chưa trả 200 tại /health sau 180 giây. Xem: .\scripts\dev-stack.ps1 logs"
            exit 1
        }
        Write-Ok "Frontend      : $(if ($WithWeb) { 'http://localhost:5173' } else { 'chưa bật (dùng npm run dev hoặc thêm -WithWeb)' })"
        Write-Ok "Grafana       : $(if ($WithObservability) { 'http://localhost:3000' } else { 'chưa bật (thêm -WithObservability)' })"
        Write-Ok "OpenAPI (dev) : http://localhost:5145/openapi/v1.json"
    }
    "down" {
        if ($WithWeb) { Invoke-Compose $WebFiles @("down") | Out-Null }
        if ($WithObservability) { Invoke-Compose $ObsFiles @("down") | Out-Null }
        Invoke-Compose $BackendFiles @("down") | Out-Null
        Invoke-Compose $InfraFiles @("down") | Out-Null
        Write-Ok "Đã dừng các stack. Volume được giữ."
    }
    "restart" {
        Invoke-Compose $BackendFiles @("restart", "hrm.api") | Out-Null
        Write-Ok "Đã khởi động lại hrm.api."
    }
    "ps" {
        Write-Info "Hạ tầng:";   Invoke-Compose $InfraFiles @("ps") | Out-Null
        Write-Info "Backend:";   Invoke-Compose $BackendFiles @("ps") | Out-Null
        Write-Info "Observability:"; Invoke-Compose $ObsFiles @("ps") | Out-Null
        Write-Info "Frontend:";  Invoke-Compose $WebFiles @("ps") | Out-Null
    }
    "logs" {
        Write-Info "Log backend (Ctrl+C để thoát)..."
        Invoke-Compose $BackendFiles @("logs", "-f", "--tail=100", "hrm.api") | Out-Null
    }
    "clean" {
        Write-Warn "Thao tác này xoá MỌI volume của hạ tầng và observability (dữ liệu PostgreSQL, Redis, Qdrant, log, trace)."
        if (-not $Force) {
            $answer = Read-Host "Gõ YES để xác nhận"
            if ($answer -ne "YES") { Write-Info "Đã huỷ."; exit 0 }
        }
        if ($WithWeb) { Invoke-Compose $WebFiles @("down", "-v") | Out-Null }
        Invoke-Compose $ObsFiles @("down", "-v") | Out-Null
        Invoke-Compose $BackendFiles @("down", "-v") | Out-Null
        Invoke-Compose $InfraFiles @("down", "-v") | Out-Null
        Write-Ok "Đã dọn sạch."
    }
}
