# Chạy backend HRM trên máy cục bộ

Tài liệu này dành cho người phát triển chạy `HRM.Api` và module Onboarding trên máy Windows. Các lệnh viết cho PowerShell, thư mục làm việc là `hrm\src`.

> Hướng dẫn chi tiết theo từng môi trường (hạ tầng, backend trong Visual Studio 2026, observability, frontend) nằm trong [../technical-notebook/README.md](../technical-notebook/README.md). Tài liệu này giữ các lệnh tổng quát.
>
> Trạng thái: Onboarding có 15 endpoint quản lý process (tạo, sửa, người mới, chặng, việc chuẩn bị, phát hành). Các phần còn lại của Onboarding (ticket, theo dõi, giấy tờ, cổng người mới…) chưa có. Xem mục 8.

---

## 1. Yêu cầu

| Thành phần | Phiên bản | Ghi chú |
|---|---|---|
| .NET SDK | 10.0.x (đã kiểm: 10.0.404) | `dotnet --version` |
| Docker Desktop | bản mới | Phải đang chạy trước khi dùng cách A hoặc B |
| dotnet-ef | 10.0.15 | Chỉ cần khi tạo migration mới: `dotnet tool install --global dotnet-ef --version 10.0.15` |
| Node.js | 22 LTS | Chỉ cần khi chạy frontend `hrm-web` (Vite) |

Tài khoản thử nghiệm không cần IdP. Ở môi trường `Development`, API nhận danh tính giả qua header (mục 5).

---

## 2. Chọn cách chạy

| Cách | Khi nào dùng | Lệnh chính |
|---|---|---|
| **A. Aspire** | Dev hằng ngày: có dashboard, PostgreSQL, Redis, ChromaDB, API và Vite chạy cùng nhau | `dotnet run --project Host\HRM.AppHost` |
| **B. Docker Compose** | Kiểm thử gần môi trường staging: API chạy trong container | `docker compose -f docker-compose.infra.yml up -d` rồi `docker compose up -d --build` |
| **C. Hạ tầng bằng Docker, API bằng Visual Studio 2026 hoặc dotnet** | Debug API (breakpoint) | `docker compose -f docker-compose.infra.yml up -d`, rồi profile `http-infra` |

Cả ba cách đều dùng cùng một schema `hrm` và cùng cấu trúc bảng `onb_*`. Cách C là cách debug chính; xem [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](../technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md).

---

## 3. Cách A: Aspire (khuyến nghị khi dev)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet run --project Host\HRM.AppHost
```

- Lần đầu Docker sẽ kéo image `postgres:18.7`, `redis:8.10.3`, `chromadb/chroma:1.5.9`. Chờ đến khi terminal in đường dẫn của Aspire dashboard.
- Mở dashboard, tìm tài nguyên `hrm-api` để lấy URL (cổng do Aspire cấp, không cố định).
- Tài nguyên `hrm-web` là Vite. Nếu không cần frontend, có thể bỏ qua.
- API tự áp migration khi khởi động (`Database:MigrateOnStartup = true` trong `appsettings.Development.json`).

Đưa telemetry sang Grafana (tuỳ chọn): chạy `docker compose -f observability\docker-compose.yml up -d`, sau đó đặt user-secret cho AppHost:

```powershell
cd Host\HRM.AppHost
dotnet user-secrets set "Observability:CollectorEndpoint" "http://localhost:4317"
```

---

## 4. Cách B: Docker Compose (giống staging)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose -f docker-compose.infra.yml up -d     # hạ tầng trước: tạo network hrm-net
docker compose up -d --build                         # backend (hrm.api)
```

- Lần đầu mất vài phút: build image `hrm.api:dev`. Image chỉ chứa API; SPA là container riêng (`hrm-web/docker-compose.yml`, cổng 5173).
- API: http://localhost:5145 (chỉ mở trên `127.0.0.1`).
- Observability và frontend là project Docker riêng, không bật cùng lúc bằng lệnh này: xem [technical-notebook/README.md](../technical-notebook/README.md).
- `docker-compose.override.yml` tự được nạp, đặt `ASPNETCORE_ENVIRONMENT=Development`. Vì vậy cách B cũng bật header giả lập (mục 5). Muốn chạy đúng cấu hình staging, đặt biến `HRM_ASPNETCORE_ENVIRONMENT=Staging` trước khi chạy compose và khi đó phải có OIDC thật.
- Xem log: `docker compose logs -f hrm.api`
- Dừng: `docker compose down`. Xoá cả dữ liệu: `docker compose down -v` (mất database).

### Biến môi trường tuỳ chọn cho compose

| Biến | Mặc định | Tác dụng |
|---|---|---|
| `HRM_ASPNETCORE_ENVIRONMENT` | `Staging` (bị override thành `Development` bởi file override) | Môi trường ASP.NET |
| `HRM_MIGRATE_ON_STARTUP` | `true` | Áp migration khi khởi động |
| `HRM_OIDC_AUTHORITY` | rỗng | Địa chỉ IdP OIDC (ADR-016) |
| `HRM_OIDC_AUDIENCE` | `hrm-api` | Audience của token |
| `POSTGRES_PASSWORD` | `hrm_dev_password` | Mật khẩu PostgreSQL trong compose |

Đặt trong PowerShell hoặc tệp `.env` cạnh `docker-compose.yml` (không commit).

---

## 5. Cách C: hạ tầng bằng Docker, API bằng dotnet

Bước 1 — bật hạ tầng (PostgreSQL, Redis, RedisInsight, Qdrant):

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose -f docker-compose.infra.yml up -d
```

Bước 2 — chạy API. Profile `http-infra` đã khai báo chuỗi kết nối về `localhost`:

```powershell
dotnet run --project Host\HRM.Api --launch-profile http-infra
```

API lắng nghe tại http://localhost:5145. Swagger/OpenAPI dev: http://localhost:5145/openapi/v1.json. Profile `http-infra-otel` thêm gửi telemetry tới collector (`localhost:4317`).

Trong Visual Studio 2026: đặt `HRM.Api` làm startup project, chọn profile `http-infra` và nhấn F5. Chi tiết: [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](../technical-notebook/RUN_LOCAL_DEBUG_BACKEND_VS2026.md).

---

## 6. Xác thực khi phát triển (header giả lập)

Chỉ dùng ở `Development`. Bật bằng `Authentication:DevHeader:Enabled = true` (đã bật trong `appsettings.Development.json`). Nếu cấu hình này bật ở môi trường khác, ứng dụng từ chối khởi động.

| Header | Ý nghĩa | Ví dụ |
|---|---|---|
| `X-Dev-User-Id` | Mã người dùng HRM (số nguyên dương). Bắt buộc. | `1` |
| `X-Dev-Roles` | Vai trò, cách nhau bằng dấu phẩy | `ONB_HR` hoặc `ONB_HR_ADMIN` |

Quy tắc phân quyền Onboarding:

- `ONB_HR`: đọc và ghi (tạo, sửa, phát hành).
- `ONB_HR_ADMIN`: chỉ đọc (danh sách, chi tiết). Gọi thao tác ghi nhận `403 ACCESS_DENIED`.
- Không có header hoặc `X-Dev-User-Id` không hợp lệ: `401`.

Không có header giả lập và không có token OIDC: mọi endpoint `/api/v1/...` trả `401`.

---

## 7. Thử nhanh một luồng

Chạy trong PowerShell, sau khi API đã lên (cách A, B hoặc C). Thay `http://localhost:5145` bằng URL của bạn nếu khác.

Tạo process đợt có một người mới:

```powershell
$base = "http://localhost:5145/api/v1"
$hr = @{ "X-Dev-User-Id" = "1"; "X-Dev-Roles" = "ONB_HR" }
$json = @{
    type = "BATCH"
    name = "Đợt 01/12/2026 · Khối Công nghệ"
    startDate = "2026-12-01"
    people = @(@{ fullName = "Nguyễn Hoàng Nam"; email = "nam.nguyen@example.vn"; jobTitle = "Kỹ sư phần mềm"; departmentId = 31; source = "MANUAL" })
} | ConvertTo-Json -Depth 5
$body = [System.Text.Encoding]::UTF8.GetBytes($json)
$process = Invoke-RestMethod -Method Post -Uri "$base/onboarding/processes" -Headers $hr -ContentType "application/json; charset=utf-8" -Body $body
$process.id
$process.code
```

Thêm chặng có địa điểm (bắt buộc để phát hành, BR-ONB-16):

```powershell
$step = @{ title = "Nhận máy tính, đổi mật khẩu lần đầu"; phase = "DAY1"; dayOffset = 0; startTime = "11:00"; endTime = "11:30"; location = "Tầng 5 · Quầy IT" } | ConvertTo-Json
$stepBody = [System.Text.Encoding]::UTF8.GetBytes($step)
Invoke-RestMethod -Method Post -Uri "$base/onboarding/processes/$($process.id)/steps" -Headers $hr -ContentType "application/json; charset=utf-8" -Body $stepBody
```

Phát hành (DRAFT → RUNNING, mở hồ sơ cho từng người mới):

```powershell
Invoke-RestMethod -Method Post -Uri "$base/onboarding/processes/$($process.id)/publish" -Headers $hr
```

Nếu thiếu điều kiện, API trả `422 PUBLISH_VALIDATION_FAILED` kèm `violations[]` liệt kê đủ mọi lỗi. Đọc lại process:

```powershell
Invoke-RestMethod -Method Get -Uri "$base/onboarding/processes?status=RUNNING&timeStatus=OVERDUE&page=1&pageSize=20" -Headers $hr
```

Bảng giá trị theo người (BR-ONB-18), đổi ngày đi làm (BR-ONB-03) và các thao tác khác: xem [openapi.yaml](../onboarding/docs/api/openapi.yaml).

---

## 8. Phạm vi đã triển khai và giới hạn

Đã có (Onboarding, sprint 2 — FEAT-ONB-001):

| operationId | HTTP | Ghi chú |
|---|---|---|
| `createProcess` | POST `/onboarding/processes` | 201. Trường `templateId` chưa dùng: bị bỏ qua |
| `listProcesses` | GET `/onboarding/processes` | `status`, `timeStatus=OVERDUE`, `page`, `pageSize` |
| `getProcess` | GET `/onboarding/processes/{processId}` | |
| `updateProcess` | PATCH `/onboarding/processes/{processId}` | Chỉ đổi tên. `notes` bị bỏ qua |
| `changeProcessStartDate` | POST `/onboarding/processes/{processId}/start-date` | Tính lại mọi hạn chưa xong. `busyAssignees` luôn rỗng |
| `addProcessPeople` | POST `/onboarding/processes/{processId}/people` | Chỉ khi process còn Nháp |
| `updateProcessPerson` | PATCH `/onboarding/processes/{processId}/people/{personId}` | Chỉ khi Nháp |
| `removeProcessPerson` | POST `/onboarding/processes/{processId}/people/{personId}/remove` | Chỉ khi Nháp (sau phát hành cần BR-ONB-12) |
| `createStep` | POST `/onboarding/processes/{processId}/steps` | Chỉ khi Nháp |
| `updateStep` | PUT `/onboarding/processes/{processId}/steps/{stepId}` | Chỉ khi Nháp |
| `deleteStep` | DELETE `/onboarding/processes/{processId}/steps/{stepId}` | Xoá mềm, chỉ khi Nháp |
| `setStepVariants` | PUT `/onboarding/processes/{processId}/steps/{stepId}/variants` | Chỉ khi Nháp. Thay toàn bộ một nhóm |
| `createPrepTask` | POST `/onboarding/processes/{processId}/prep-tasks` | Chỉ khi Nháp |
| `updatePrepTask` | PATCH `/onboarding/prep-tasks/{prepTaskId}` | Được sau phát hành. Chỉ HR; người được giao tự cập nhật chưa có |
| `publishProcess` | POST `/onboarding/processes/{processId}/publish` | Kiểm BR-ONB-16 và BR-ONB-01, mở hồ sơ, tính hạn |

Chưa có (cần sprint sau):

- Ticket thực hiện, chỉ định người phụ trách, kết quả cần đạt (`outcomes`), lịch rảnh: `assignStep`, `createStepTicket`, `listAssigneeAvailability`, các thao tác ticket (`TicketManagement`).
- Mẫu onboarding (`templates`), nhập người từ Excel/giấy tờ (`importProcessPeople`), thư và nhắc việc, bảng theo dõi, hồ sơ người mới, cổng người mới, thư viện, buổi định hướng, kế hoạch hội nhập, AI.
- Ghi audit log, outbox, job nền, ngày nghỉ lễ trong lịch làm việc (hạn hiện chỉ tính thứ Hai–thứ Sáu).
- Quyền theo phạm vi dữ liệu (team, mentee) và vai trò lấy từ CSDL HRM (ADR-016). Hiện vai trò đọc từ claim.

---

## 9. Cấu hình liên quan

`Host/HRM.Api/appsettings.json`, section `Onboarding` (tham số nghiệp vụ, đề xuất, chưa được HR xác nhận):

| Khoá | Mặc định | Ý nghĩa |
|---|---|---|
| `Onboarding:TimeZoneId` | `Asia/Ho_Chi_Minh` | Múi giờ tính hạn và tính ngày D0 |
| `Onboarding:DefaultDeadline` | `17:30` | Giờ hạn khi chặng không có giờ kết thúc (BR-ONB-20) |
| `Onboarding:DueSoonWindow` | `02:00:00` | Khoảng "Sắp đến hạn" (BR-ONB-20 còn mở) |

Các khoá khác:

| Khoá | Ghi chú |
|---|---|
| `Database:MigrateOnStartup` | `true` ở Development và Staging; `false` ở Production (chạy migration bằng quy trình riêng) |
| `Authentication:Authority`, `Authentication:Audience` | OIDC. Để trống khi chưa có IdP |
| `Authentication:DevHeader:Enabled` | Chỉ `true` ở Development |

---

## 10. Migration và cơ sở dữ liệu

Migration hiện có: `Platform/HRM.Platform.Persistence/Migrations/*_InitialOnboarding.cs`.

Tạo migration mới sau khi đổi mô hình EF:

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet ef migrations add <TenMigration> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --output-dir Migrations --context HrmDbContext
```

Lệnh này cần biến `ConnectionStrings__hrm` và `ConnectionStrings__redis` đặt trong môi trường (giá trị tuỳ ý, không cần kết nối thật). Khi chạy API, migration được áp tự động nếu `Database:MigrateOnStartup` là `true`.

Áp migration thủ công (ví dụ trên Production):

```powershell
dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
```

Mọi bảng nằm trong schema `hrm`. Bảng của Onboarding có tiền tố `onb_`.

---

## 11. Kiểm thử

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
dotnet test Tests\HRM.UnitTests
```

Bộ test đơn vị hiện gồm quy tắc hạn, trạng thái thời gian và aggregate Onboarding (16 test). Kiểm thử tích hợp với PostgreSQL thật (Testcontainers) và kiểm tra luật phụ thuộc (NetArchTest) chưa có.

---

## 12. Xử lý sự cố

| Triệu chứng | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| API thoát ngay khi khởi động, log nhắc `Npgsql` hoặc migration | PostgreSQL chưa chạy hoặc chuỗi kết nối sai | Chạy `docker compose up -d postgres`, kiểm tra `ConnectionStrings__hrm` |
| `/health` trả `503` | Một health check phụ thuộc (PostgreSQL, Redis) không kết nối được | Kiểm tra hai container, xem log |
| Mọi API trả `401` | Thiếu `X-Dev-User-Id` hoặc chưa bật header giả lập | Xem mục 6 |
| `403 ACCESS_DENIED` | Vai trò không đủ | Dùng `ONB_HR` cho thao tác ghi |
| `500 INTERNAL_SERVER_ERROR` | Lỗi nội bộ hoặc DB ngừng | Lấy `traceId` trong response, tìm trong log của API |
| `port is already allocated` khi compose | Cổng 5432, 6379 đã bị PostgreSQL/Redis cài sẵn chiếm | Dừng dịch vụ trùng hoặc đổi cổng trong `docker-compose.yml` |
| Build Docker thất bại ở bước `npm ci` | `package-lock.json` của `hrm-web` lệch `package.json` | Chạy `npm install` trong `hrm-web` rồi commit lock |
| `NU1605` khi restore | Phiên bản gói không khớp | Đã ghim `Microsoft.Extensions.AI.Abstractions` 10.11.0 trong `HRM.Platform.Abstractions` |

Log cục bộ của API hiển thị trong terminal (cách C) hoặc trong dashboard Aspire (cách A). Trong Docker: `docker compose logs -f hrm.api`.
