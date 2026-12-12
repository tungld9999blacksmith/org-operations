# Debug backend HRM.Api bằng Visual Studio 2026

Hướng dẫn chạy và debug API (`HRM.Api`) trong Visual Studio 2026, với hạ tầng chạy bằng Docker. Breakpoint, hot reload và Edit and Continue hoạt động như mọi ứng dụng .NET. Cũng có phần chạy API bằng container để kiểm tra gần môi trường staging.

Trước khi làm: [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) đã chạy (`postgres` và `redis` healthy).

## 1. Cách A — debug trong Visual Studio (khuyến nghị)

### 1.1. Mở solution

Mở `hrm\src\HRM.slnx` bằng Visual Studio 2026. Đặt `HRM.Api` làm startup project (chuột phải → **Set as Startup Project**).

### 1.2. Chọn profile

Trên thanh công cụ, chọn profile trong ô danh sách cạnh nút Start:

| Profile | Khi nào | Biến môi trường chính |
|---|---|---|
| `http-infra` | Normal debugging, no telemetry sent | `ConnectionStrings__hrm`, `ConnectionStrings__redis`, `ASPNETCORE_ENVIRONMENT=Development` |
| `http-infra-otel` | Debugging and viewing traces in Grafana (needs [observability](RUN_LOCAL_DEBUG_OBSERVABILITY.md)) | same as above, plus `OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317` |
| `http` | Runs without infrastructure (checks `/health` or connection errors) | only `ASPNETCORE_ENVIRONMENT` |
| `https` | Requires local HTTPS | same as `http` |

Profile `http-infra` và `http-infra-otel` đã khai báo chuỗi kết nối trỏ về `localhost` (xem `Properties/launchSettings.json`). Không cần user-secrets.

### 1.3. Chạy và đặt breakpoint

Nhấn **F5** (hoặc **Ctrl+F5** để không debug). Lần đầu chạy ở Development, API tự áp migration EF Core lên database `hrm` (`Database:MigrateOnStartup = true`). Log có các lệnh `CREATE TABLE` / `INSERT INTO hrm.__ef_migrations_history` khi migration được áp, và không có lỗi `Npgsql` là đúng.

Mở trình duyệt hoặc PowerShell:

```powershell
curl http://localhost:5145/health
```

`/health` trả `200` khi PostgreSQL và Redis kết nối được. Nếu `503`, kiểm tra hạ tầng.

Set a breakpoint in `Modules\Onboarding\Features\...\Handler.cs`. Call the API (see section 3), and the breakpoint will stop.

### 1.4. Dữ liệu và migration

- Migration nằm trong `Platform\HRM.Platform.Persistence\Migrations`.
- Tạo migration mới sau khi đổi entity:

  ```powershell
  cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
  $env:ConnectionStrings__hrm = "Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password"
  $env:ConnectionStrings__redis = "localhost:6379"
  dotnet ef migrations add <TenMigration> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --output-dir Migrations --context HrmDbContext
  ```

  Cần `dotnet-ef` 10.0.15 (`dotnet tool install --global dotnet-ef --version 10.0.15`).

## 2. Cách B — chạy bằng dotnet CLI (không cần Visual Studio)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet run --project Host\HRM.Api --launch-profile http-infra
```

Phù hợp khi debug bằng VS Code hoặc khi chỉ cần kiểm tra nhanh.

## 3. Thử API

Header giả lập đăng nhập (chỉ có khi `ASPNETCORE_ENVIRONMENT=Development`):

| Header | Ví dụ | Ý nghĩa |
|---|---|---|
| `X-Dev-User-Id` | `1` | User id (required) |
| `X-Dev-Roles` | `ONB_HR` | `ONB_HR` writes and reads; `ONB_HR_ADMIN` reads only |

```powershell
$hr = @{ "X-Dev-User-Id" = "1"; "X-Dev-Roles" = "ONB_HR" }
Invoke-RestMethod -Uri "http://localhost:5145/api/v1/onboarding/processes?page=1&pageSize=20" -Headers $hr
```

Tạo process và luồng đầy đủ: xem `hrm/src/RUNNING_LOCAL_BACKEND.MD` mục 7.

## 4. Cách C — debug API trong container (kiểm tra gần staging)

Khi cần chạy đúng image sẽ triển khai, dùng `hrm/src/docker-compose.yml` (cùng `docker-compose.override.yml`, môi trường Development):

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose up -d --build
```

- API: http://localhost:5145.
- Container gọi hạ tầng qua `postgres`, `redis`, `qdrant`, và gửi telemetry tới `otel-collector` nếu stack observability đang chạy.
- Xem log: `docker compose logs -f hrm.api`.
- Restart sau khi sửa code: `docker compose up -d --build hrm.api`.

Lưu ý: container không attach debugger. Muốn breakpoint, dùng cách A hoặc B. Visual Studio có thể debug container (profile **Docker**) khi `docker-compose.dcproj` là startup project, nhưng vẫn cần `docker-compose.infra.yml` chạy trước.

## 5. Dừng

- Visual Studio: **Shift+F5** hoặc nút Stop.
- Container: `docker compose down` (trong `hrm\src`).
- Hạ tầng: xem [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) mục 6.

## 6. Incidents

| Symptom | Cause | How to handle |
|---|---|---|
| `/health` returns `503` | PostgreSQL or Redis cannot be reached | `docker compose -f docker-compose.infra.yml ps`; check the connection string in the profile |
| Khởi động lỗi `Npgsql` hoặc `password authentication failed` | Chuỗi kết nối không khớp với container | So `Password` với `POSTGRES_PASSWORD` (mặc định `hrm_dev_password`) |
| Mọi API trả `401` | Thiếu `X-Dev-User-Id`, hoặc không ở Development | Xem mục 3; `ASPNETCORE_ENVIRONMENT` phải là `Development` |
| `403 ACCESS_DENIED` | The role is not enough | Use `X-Dev-Roles: ONB_HR` for write operations |
| Trace không hiện trên Grafana | Chạy profile `http-infra` (không có OTel) | Dùng `http-infra-otel` và bật observability |
| Log cảnh báo `Failed to export` | Collector không chạy | Bình thường khi không bật observability; bật stack hoặc bỏ `OTEL_EXPORTER_OTLP_ENDPOINT` |
| Sửa `Program.cs` không có tác dụng | Chạy bản cũ | Dừng và chạy lại, hoặc dùng Hot Reload |
