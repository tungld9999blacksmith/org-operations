<#
.SYNOPSIS
    Kiểm tra cấu hình và build image cho các stack compose local của HRM.

.DESCRIPTION
    Mặc định chỉ kiểm tra (dry-run): validate cú pháp và in danh sách service sẽ build.
    Thêm -Build để build thật. Log build được lưu vào src/logs/compose-build-<thời gian>.log.
    Chỉ hạ tầng và observability không có bước build (chỉ pull image); các target đó vẫn được validate.

.PARAMETER Target
    backend  : hrm.api (mặc định)
    web      : hrm-web (SPA + nginx)
    all      : backend và web
    infra    : chỉ validate docker-compose.infra.yml
    observability : chỉ validate observability/docker-compose.yml

.PARAMETER Build
    Build thật. Không có tham số này thì chỉ dry-run.

.PARAMETER NoCache
    Build không dùng cache (--no-cache).

.PARAMETER Pull
    Kéo lại image nền mới nhất trước khi build (--pull).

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

# Các target cần build (có khối "build:" trong compose).
$BuildTargets = switch ($Target) {
    "backend" { @("backend") }
    "web"     { @("web") }
    "all"     { @("backend", "web") }
    default   { @() }
}

Assert-Docker

# 1. Validate cấu hình mọi target được chọn.
$ValidateTargets = switch ($Target) {
    "all"  { @("backend", "web") }
    default { @($Target) }
}
foreach ($t in $ValidateTargets) {
    Write-Info "Validate cấu hình: $t ($($Stacks[$t] -join ', '))"
    if ((Invoke-Compose $Stacks[$t] @("config", "--quiet")) -ne 0) {
        Write-Err "Cấu hình $t không hợp lệ. Kiểm tra $($Stacks[$t] -join ', ')."
        exit 1
    }
    Write-Ok "Cấu hình $t hợp lệ."
}

if ($BuildTargets.Count -eq 0) {
    Write-Info "Target $Target không có bước build (dùng image có sẵn). Xong."
    exit 0
}

# 2. Dry-run: in kế hoạch và dừng.
if (-not $Build) {
    foreach ($t in $BuildTargets) {
        Write-Info "Service sẽ build ($t):"
        $services = & docker compose -f $Stacks[$t][0] config --services 2>$null
        $services | ForEach-Object { Write-Host "    - $_" }
        $cmd = "docker compose -f $($Stacks[$t][0]) build" + $(if ($NoCache) { " --no-cache" } else { "" }) + $(if ($Pull) { " --pull" } else { "" })
        Write-Host "    lệnh: $cmd"
    }
    Write-Ok "DRY-RUN hoàn tất, chưa build image nào. Thêm -Build để build thật."
    exit 0
}

# 3. Build thật, ghi log ra file.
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
        Write-Err "BUILD $t THẤT BẠI (exit $code) sau $secs giây. 50 dòng log cuối:"
        Get-Content $LogFile -Tail 50 | ForEach-Object { Write-Host $_ }
        Write-Info "Log đầy đủ: $(Resolve-Path $LogFile)"
        exit $code
    }
    Write-Ok "BUILD $t thành công sau $secs giây."
}

Write-Info "Log: $(Resolve-Path $LogFile)"
