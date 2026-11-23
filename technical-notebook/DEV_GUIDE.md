# DEV GUIDE — HRM

Điểm bắt đầu cho dev backend và hạ tầng: mục lục mọi hướng dẫn trong repo và các việc thường làm hằng ngày. Đường dẫn trong file này tính từ `hrm/technical-notebook/`.

## Mục lục

1. [Mục lục hướng dẫn dev](#1-mục-lục-hướng-dẫn-dev)
2. [Đăng nhập giả lập khi phát triển](#2-đăng-nhập-giả-lập-khi-phát-triển)
3. [Chạy môi trường local](#3-chạy-môi-trường-local)
4. [Viết một use case mới](#4-viết-một-use-case-mới)
5. [Migration database](#5-migration-database)
6. [Test API Onboarding bằng HTTP](#6-test-api-onboarding-bằng-http)
7. [Đồng bộ model TypeScript và dữ liệu mẫu (`api_sync`)](#7-đồng-bộ-model-typescript-và-dữ-liệu-mẫu-api_sync)
8. [Tài liệu không áp dụng cho HRM](#8-tài-liệu-không-áp-dụng-cho-hrm)

---

## 1. Mục lục hướng dẫn dev

### Bắt đầu và chạy local

| Tài liệu | Nội dung |
|---|---|
| [README.md](README.md) | Bốn môi trường local và thứ tự khởi động |
| [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) | Hạ tầng Docker: PostgreSQL, Redis, RedisInsight, Qdrant |
| [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) | Debug `HRM.Api` trong Visual Studio 2026 |
| [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) | Stack LGTM và OpenTelemetry Collector |
| [RUN_LOCAL_DEBUG_FRONTEND.md](RUN_LOCAL_DEBUG_FRONTEND.md) | `hrm-web`: Vite hoặc container nginx |
| [../src/RUNNING_LOCAL_BACKEND.MD](../src/RUNNING_LOCAL_BACKEND.MD) | Chạy backend, luồng thử nhanh, phạm vi đã có |
| [../CLAUDE.md](../CLAUDE.md) · [../src/README.md](../src/README.md) | Quy tắc thiết kế UI; cấu trúc và quy tắc backend |

### Backend (`backend/guide/`)

| Tài liệu | Nội dung |
|---|---|
| [backend/guide/api.md](backend/guide/api.md) | Cấu trúc module, vertical slice, luồng request, lỗi, phân quyền |
| [backend/guide/database.md](backend/guide/database.md) | PostgreSQL, EF Core, `HrmDbContext`, migration, ràng buộc |
| [backend/guide/background-jobs.md](backend/guide/background-jobs.md) | `BackgroundService` trong cùng tiến trình, khoá phân tán |
| [backend/guide/outbox.md](backend/guide/outbox.md) | Transactional outbox (thiết kế, chưa triển khai) |
| [backend/guide/redis.md](backend/guide/redis.md) | Redis: cache, khoá, pub/sub |
| [backend/guide/vector-store.md](backend/guide/vector-store.md) | `IKnowledgeIndex`, Chroma và Qdrant |
| [backend/guide/ai-platform.md](backend/guide/ai-platform.md) | Nền tảng AI: M.E.AI, Semantic Kernel, MCP, RAG; trạng thái |
| [backend/guide/security-pii.md](backend/guide/security-pii.md) | Dữ liệu cá nhân trong log, telemetry, AI; bí mật |
| [backend/guide/swagger.md](backend/guide/swagger.md) | OpenAPI JSON, file `HRM.Api.http`, định dạng lỗi |
| [backend/guide/testing.md](backend/guide/testing.md) | xUnit: unit, tích hợp, kiến trúc; trạng thái |
| [backend/guide/testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) | Test thủ công API Onboarding: luồng 24 bước |
| [backend/guide/reference.md](backend/guide/reference.md) | Bảng ADR, phiên bản thư viện, liên kết chính thức |

### Quan sát (observability)

| Tài liệu | Nội dung |
|---|---|
| [observability/observability-usage.md](observability/observability-usage.md) | Tìm trace, log, metric; TraceQL, LogQL, PromQL; xử lý khi không thấy dữ liệu |

### Vận hành

| Tài liệu | Nội dung |
|---|---|
| [operations/deployment.md](operations/deployment.md) | Image, compose, biến môi trường, migration, kiểm tra sau triển khai |
| [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) | Sao lưu, khôi phục, rollback migration và image |

### Nghiệp vụ, đặc tả và hợp đồng

| Tài liệu | Nội dung |
|---|---|
| [../00-overview.md](../00-overview.md) · [../01-prd.md](../01-prd.md) | Tổng quan và PRD |
| [../onboarding/docs/api/openapi.yaml](../onboarding/docs/api/openapi.yaml) | Hợp đồng API Onboarding (nguồn sự thật cho path, body, lỗi) |
| [../onboarding/docs/api/README.md](../onboarding/docs/api/README.md) | Mô tả API: lỗi, phân trang, vai trò, chính sách AI |
| [../onboarding/docs/requirements/business-rules.md](../onboarding/docs/requirements/business-rules.md) | Quy tắc nghiệp vụ `BR-ONB-*` |
| [../onboarding/docs/specs/README.md](../onboarding/docs/specs/README.md) | Đặc tả theo tính năng (ff, entity, api, fe) |
| [../onboarding/docs/architecture/arc42/09-architecture-decisions.md](../onboarding/docs/architecture/arc42/09-architecture-decisions.md) | ADR-001 đến ADR-030 |

### Công cụ và frontend

| Tài liệu | Nội dung |
|---|---|
| [../tools/api_sync/README.md](../tools/api_sync/README.md) | Đồng bộ model TypeScript từ OpenAPI, sinh dữ liệu mẫu |
| [../src/hrm-web/CLAUDE.md](../src/hrm-web/CLAUDE.md) | Lệnh và kiến trúc frontend |

> Thêm hướng dẫn mới? Thêm một dòng vào bảng phù hợp ở trên, và thêm liên kết từ [README.md](README.md) nếu là môi trường mới.

---

## 2. Đăng nhập giả lập khi phát triển

Ở `Development`, API nhận danh tính qua header (không có chữ ký, không dùng ngoài máy dev):

```text
X-Dev-User-Id: 1
X-Dev-Roles: ONB_HR
```

- `ONB_HR`: đọc và ghi. `ONB_HR_ADMIN`: chỉ đọc.
- Thiếu `X-Dev-User-Id` hoặc giá trị không hợp lệ: `401`.
- Bật bằng `Authentication:DevHeader:Enabled = true` (đã bật trong `appsettings.Development.json`). Ở môi trường khác ứng dụng không khởi động.

Chi tiết và ví dụ PowerShell: [backend/guide/testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) mục 2–3.

---

## 3. Chạy môi trường local

Thứ tự (từ `hrm\src`):

```powershell
docker compose -f docker-compose.infra.yml up -d          # 1. hạ tầng
dotnet run --project Host\HRM.Api --launch-profile http-infra   # 2a. API bằng dotnet
# hoặc: F5 trong Visual Studio 2026 với profile http-infra
# hoặc: docker compose up -d --build                      # 2b. API trong container
docker compose -f observability/docker-compose.yml up -d  # 3. (tuỳ chọn) observability
cd hrm-web; npm run dev                                   # 4. (tuỳ chọn) frontend
```

Kiểm tra nhanh: `curl http://localhost:5145/health` trả `200` khi PostgreSQL và Redis chạy.

Chi tiết từng môi trường: [README.md](README.md).

---

## 4. Viết một use case mới

Quy trình đầy đủ và quy tắc: [backend/guide/api.md](backend/guide/api.md) mục "Cách thêm một use case". Tóm tắt:

1. Đọc `operationId`, path, body, mã lỗi trong [openapi.yaml](../onboarding/docs/api/openapi.yaml).
2. Đặt rule nghiệp vụ vào aggregate (trả `Result`).
3. Thêm port vào `Domain/Repositories` nếu cần truy vấn mới; cài đặt trong `Infrastructure/Persistence`.
4. Tạo `Features/<UseCase>/` với command, validator, handler, endpoint.
5. Viết unit test cho aggregate ([testing.md](backend/guide/testing.md) mục 3).
6. Thử bằng HTTP ([testing-onboarding-api.md](backend/guide/testing-onboarding-api.md)).
7. Cập nhật trạng thái triển khai trong `onboarding/docs/api/README.md` và [RUNNING_LOCAL_BACKEND.MD](../src/RUNNING_LOCAL_BACKEND.MD).

---

## 5. Migration database

Sau khi đổi entity hoặc cấu hình EF Core (chạy từ `hrm\src`, cần `dotnet-ef` 10.0.15):

```powershell
$env:ConnectionStrings__hrm = "Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password"
$env:ConnectionStrings__redis = "localhost:6379"
dotnet ef migrations add <TenMigration> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --output-dir Migrations --context HrmDbContext
```

Đọc lại file sinh ra trước khi commit. Khi API khởi động ở Development, migration được áp tự động. Quy tắc và xử lý sự cố: [backend/guide/database.md](backend/guide/database.md).

---

## 6. Test API Onboarding bằng HTTP

Luồng 24 bước có mong đợi từng bước, body mẫu và cách kiểm DB: [backend/guide/testing-onboarding-api.md](backend/guide/testing-onboarding-api.md).

Test tự động (unit): `dotnet test Tests\HRM.UnitTests` từ `hrm\src`. Hiện 16 test. Xem [backend/guide/testing.md](backend/guide/testing.md).

---

## 7. Đồng bộ model TypeScript và dữ liệu mẫu (`api_sync`)

Công cụ `tools/api_sync` đọc `/openapi/v1.json` của API đang chạy (ở Development) và sinh model cho `hrm-web`. Quy trình và quy tắc: [CLAUDE.md](../CLAUDE.md) mục 12. Hướng dẫn chi tiết: [tools/api_sync/README.md](../tools/api_sync/README.md).

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm
python tools\api_sync\api_sync.py config     # Backend: UP?
python tools\api_sync\api_sync.py check      # DTO nào đổi (exit 1 nếu có đổi)
python tools\api_sync\api_sync.py sync       # sinh TypeScript vào hrm-web
```

Không sửa tay file sinh ra. Dữ liệu mẫu cho test backend viết vào `src/Tests/HRM.IntegrationTests/TestData/`, không vào thư mục mock của frontend.

---

## 8. Tài liệu không áp dụng cho HRM

Bộ tài liệu của EV Care (`P-146/DEV_GUIDE.md`) được rà soát khi dựng bộ này. Các mục sau **không được chuyển** và lý do:

| Tài liệu của EV Care | Lý do | Thay bằng |
|---|---|---|
| `backend/guide/SUPABASE.MD` | HRM dùng PostgreSQL trong Docker, không dùng Supabase | [database.md](backend/guide/database.md) |
| `backend/guide/alembic.md`, `backend/guide/data-access.md` | Công cụ khác (Alembic, repository SQLModel); HRM dùng EF Core | [database.md](backend/guide/database.md) |
| `backend/guide/agent.md`, `backend/guide/agent-memory.md` | Quy ước agent và bộ nhớ riêng của EV Care | [backend/guide/ai-platform.md](backend/guide/ai-platform.md) |
| `backend/guide/swagger.md` (phần Swagger UI) | HRM không cài Swagger UI | [backend/guide/swagger.md](backend/guide/swagger.md) |
| `docs/technology/celery-background-jobs.md` | HRM không dùng Celery | [backend/guide/background-jobs.md](backend/guide/background-jobs.md) |
| `docs/technology/llm-routing-and-fallback.md`, `docs/technology/prompt-management.md` | Chưa có nhu cầu; ghi nhận ở mục "chưa có" | [backend/guide/ai-platform.md](backend/guide/ai-platform.md) mục 8 |
| `docs/technology/oem-m2m-auth.md` | Không có hệ thống hãng xe | — |
| `docs/technology/observability.md` | Trùng với bài thiết lập observability | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| `docs/observability/OBSERVABILITY_SETUP.md`, `LOCAL_TESTING_GUIDE.md` | Trùng với `RUN_LOCAL_DEBUG_OBSERVABILITY.md` | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| `docs/observability/GRAFANA_ALERTING.md`, `AGENT_COST_LATENCY.md` | Chưa có cảnh báo hay agent để đo | Ghi nhận trong [observability-usage.md](observability/observability-usage.md) mục 7 |
| `docs/deployments/RAILWAY_*`, `VERCEL_*` | HRM chưa dùng Railway hay Vercel | [operations/deployment.md](operations/deployment.md) |
| `docs/RUN_LOCAL_BACKEND*.md`, `RUN_FIREBASE_REAL.md` | Firebase và Railway không dùng | [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) |
| `docs/runbooks/LOAD_SLO_ROLLBACK_BACKUP.md` | Viết lại cho PostgreSQL và Docker | [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) |
| `backend/guide/qdrant.md` | Viết lại theo `IKnowledgeIndex` | [backend/guide/vector-store.md](backend/guide/vector-store.md) |
| `backend/guide/outbox.md`, `redis.md`, `api.md`, `reference.md`, `testing.md` | Có, viết lại theo HRM | Cùng tên trong `backend/guide/` |
| `docs/guide/`, `docs/specs/`, `docs/architecture/` | Bỏ qua theo yêu cầu | — |
| `docs/product/`, `docs/designs/`, `docs/plans/`, `docs/reports/`, `docs/WORKSHOP_*.md` | Nghiệp vụ, báo cáo và kế hoạch riêng của EV Care | Nghiệp vụ HRM: [../01-prd.md](../01-prd.md), [../onboarding/](../onboarding/) |
| `DEV_GUIDE.md` mục 2–6 (mock hãng xe, `find`, onboarding Gmail, RAG nguồn) | Gắn với mock hãng xe và dữ liệu VinFast | [testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) |
