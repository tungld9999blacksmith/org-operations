<#
.SYNOPSIS
    Quản lý hạ tầng local của HRM bằng Docker: PostgreSQL, Redis, RedisInsight, Qdrant.

.DESCRIPTION
    Dùng docker-compose.infra.yml. Đây là stack phải chạy đầu tiên: file này tạo network
    "hrm-net" để backend, observability và frontend nối vào. Volume có tên cố định nên dữ liệu
    được giữ khi down. Chỉ "clean" mới xoá volume.

.PARAMETER Action
    up     : khởi động (mặc định), chờ PostgreSQL và Redis healthy
    wait   : chỉ chờ PostgreSQL và Redis healthy, không khởi động
    down   : dừng và xoá container, GIỮ volume
    ps     : trạng thái container
    logs   : log realtime (Ctrl+C để thoát)
    clean  : down + xoá volume. MẤT DỮ LIỆU. Hỏi xác nhận, trừ khi có -Force

.PARAMETER TimeoutSec
    Thời gian tối đa chờ healthy, tính bằng giây. Mặc định 120.

.PARAMETER Force
    Bỏ qua hỏi xác nhận khi clean.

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
        Write-Info "Khởi động hạ tầng (postgres, redis, redisinsight, qdrant)..."
        Test-PortFree 5432
        Test-PortFree 6379
        if ((Invoke-Compose $Files @("up", "-d")) -ne 0) { Write-Err "Khởi động thất bại."; exit 1 }

        $pg = Get-ServiceContainer $Files "postgres"
        $rd = Get-ServiceContainer $Files "redis"
        if (-not (Wait-ContainerReady $pg $TimeoutSec)) { Write-Err "PostgreSQL chưa healthy sau $TimeoutSec giây. Xem: .\scripts\infra-stack.ps1 logs"; exit 1 }
        if (-not (Wait-ContainerReady $rd $TimeoutSec)) { Write-Err "Redis chưa healthy sau $TimeoutSec giây."; exit 1 }

        Invoke-Compose $Files @("ps") | Out-Null
        Write-Ok "PostgreSQL : localhost:5432  (database hrm, user hrm)"
        Write-Ok "Redis      : localhost:6379"
        Write-Ok "RedisInsight: http://localhost:5540"
        Write-Ok "Qdrant     : http://localhost:6333"
        Write-Info "Bước tiếp theo: chạy backend. Xem technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md"
    }
    "wait" {
        $pg = Get-ServiceContainer $Files "postgres"
        $rd = Get-ServiceContainer $Files "redis"
        if (-not $pg -or -not $rd) { Write-Err "Hạ tầng chưa chạy. Chạy: .\scripts\infra-stack.ps1 up"; exit 1 }
        if (Wait-ContainerReady $pg $TimeoutSec) { Write-Ok "PostgreSQL sẵn sàng." } else { Write-Err "PostgreSQL chưa sẵn sàng."; exit 1 }
        if (Wait-ContainerReady $rd $TimeoutSec) { Write-Ok "Redis sẵn sàng." } else { Write-Err "Redis chưa sẵn sàng."; exit 1 }
    }
    "down" {
        Write-Info "Dừng và xoá container hạ tầng (giữ volume)..."
        if ((Invoke-Compose $Files @("down")) -ne 0) { exit 1 }
        Write-Ok "Đã dừng. Dữ liệu còn trong volume hrm_*."
    }
    "ps" {
        Invoke-Compose $Files @("ps") | Out-Null
    }
    "logs" {
        Write-Info "Log realtime (Ctrl+C để thoát)..."
        Invoke-Compose $Files @("logs", "-f", "--tail=100") | Out-Null
    }
    "clean" {
        Write-Warn "Thao tác này xoá volume hrm_postgres-data, hrm_redis-data, hrm_qdrant-data và các volume khác của hạ tầng."
        if (-not $Force) {
            $answer = Read-Host "Gõ YES để xác nhận"
            if ($answer -ne "YES") { Write-Info "Đã huỷ."; exit 0 }
        }
        if ((Invoke-Compose $Files @("down", "-v")) -ne 0) { exit 1 }
        Write-Ok "Đã xoá container và volume hạ tầng."
    }
}
