# DEV GUIDE — HRM

Starting point for backend and infrastructure developers: the index of all guides in the repo and common daily tasks. Paths in this file are relative to `hrm/technical-notebook/`.

## Table of contents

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

| Document | Content |
|---|---|
| [README.md](README.md) | Four local environments and the startup order |
| [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) | Docker infrastructure: PostgreSQL, Redis, RedisInsight, Qdrant |
| [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) | Debug `HRM.Api` trong Visual Studio 2026 |
| [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) | Stack LGTM và OpenTelemetry Collector |
| [RUN_LOCAL_DEBUG_FRONTEND.md](RUN_LOCAL_DEBUG_FRONTEND.md) | `hrm-web`: Vite or an nginx container |
| [local-scripts.md](local-scripts.md) | Script `infra-stack`, `dev-stack`, `compose-build` (PowerShell và sh) |
| [../src/RUNNING_LOCAL_BACKEND.MD](../src/RUNNING_LOCAL_BACKEND.MD) | Running the backend, quick test flow, current scope |
| [../CLAUDE.md](../CLAUDE.md) · [../src/README.md](../src/README.md) | UI design rules; backend structure and rules |

### Backend (`backend/guide/`)

| Document | Content |
|---|---|
| [backend/guide/api.md](backend/guide/api.md) | Module structure, vertical slices, request flow, errors, authorization |
| [backend/guide/database.md](backend/guide/database.md) | PostgreSQL, EF Core, `HrmDbContext`, mapping conventions, constraints |
| [backend/guide/migrations.md](backend/guide/migrations.md) | EF Core tools: create, apply, verify migrations; commands; incidents |
| [backend/guide/background-jobs.md](backend/guide/background-jobs.md) | `BackgroundService` in the same process, distributed locks |
| [backend/guide/outbox.md](backend/guide/outbox.md) | Transactional outbox (design, not yet implemented) |
| [backend/guide/redis.md](backend/guide/redis.md) | Redis: cache, khoá, pub/sub |
| [backend/guide/vector-store.md](backend/guide/vector-store.md) | `IKnowledgeIndex`, Chroma và Qdrant |
| [backend/guide/ai-platform.md](backend/guide/ai-platform.md) | AI platform: M.E.AI, Semantic Kernel, MCP, RAG; status |
| [backend/guide/security-pii.md](backend/guide/security-pii.md) | Personal data in logs, telemetry, AI; secrets |
| [backend/guide/swagger.md](backend/guide/swagger.md) | OpenAPI JSON, the `HRM.Api.http` file, error format |
| [backend/guide/testing.md](backend/guide/testing.md) | xUnit: unit, integration, architecture; status |
| [backend/guide/testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) | Manual testing of the Onboarding API: a 24-step flow |
| [backend/guide/reference.md](backend/guide/reference.md) | ADR table, library versions, official links |

### Quan sát (observability)

| Document | Content |
|---|---|
| [observability/observability-usage.md](observability/observability-usage.md) | Finding traces, logs, metrics; TraceQL, LogQL, PromQL; handling when no data is found |

### Vận hành

| Document | Content |
|---|---|
| [operations/deployment.md](operations/deployment.md) | Images, compose, environment variables, migrations, post-deployment checks |
| [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) | Backup, restore, rollback of migrations and images |

### Nghiệp vụ, đặc tả và hợp đồng

| Document | Content |
|---|---|
| [../00-overview.md](../00-overview.md) · [../01-prd.md](../01-prd.md) | Overview and PRD |
| [../onboarding/docs/api/openapi.yaml](../onboarding/docs/api/openapi.yaml) | Onboarding API contract (source of truth for paths, bodies, errors) |
| [../onboarding/docs/api/README.md](../onboarding/docs/api/README.md) | API description: errors, paging, roles, AI policy |
| [../onboarding/docs/requirements/business-rules.md](../onboarding/docs/requirements/business-rules.md) | Quy tắc nghiệp vụ `BR-ONB-*` |
| [../onboarding/docs/specs/README.md](../onboarding/docs/specs/README.md) | Feature specifications (ff, entity, api, fe) |
| [../onboarding/docs/architecture/arc42/09-architecture-decisions.md](../onboarding/docs/architecture/arc42/09-architecture-decisions.md) | ADR-001 to ADR-030 |

### Công cụ và frontend

| Document | Content |
|---|---|
| [../tools/api_sync/README.md](../tools/api_sync/README.md) | Syncs TypeScript models from OpenAPI, generates sample data |
| [../src/hrm-web/CLAUDE.md](../src/hrm-web/CLAUDE.md) | Frontend commands and architecture |

### Frontend (`frontend/`)

Hướng dẫn riêng cho `hrm-web`, bắt đầu từ [frontend/DEV_GUIDE.md](frontend/DEV_GUIDE.md): lệnh, cấu trúc, package, quy ước viết code, gọi API, kiểm thử.

> Thêm hướng dẫn mới? Thêm một dòng vào bảng phù hợp ở trên, và thêm liên kết từ [README.md](README.md) nếu là môi trường mới.

---

## 2. Đăng nhập giả lập khi phát triển

In `Development`, the API receives identity through headers (no signature, never use outside a dev machine):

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

Review the generated file before committing, then apply and verify it following [backend/guide/migrations.md](backend/guide/migrations.md). When the API starts in Development, migrations are applied automatically.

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

| Documents of EV Care | Reason | Replaced by |
|---|---|---|
| `backend/guide/SUPABASE.MD` | HRM dùng PostgreSQL trong Docker, không dùng Supabase | [database.md](backend/guide/database.md) |
| `backend/guide/alembic.md`, `backend/guide/data-access.md` | Other tools (Alembic, SQLModel repository); HRM uses EF Core | [database.md](backend/guide/database.md) |
| `backend/guide/agent.md`, `backend/guide/agent-memory.md` | Agent conventions and memory specific to EV Care | [backend/guide/ai-platform.md](backend/guide/ai-platform.md) |
| `backend/guide/swagger.md` (Swagger UI section) | HRM does not install Swagger UI | [backend/guide/swagger.md](backend/guide/swagger.md) |
| `docs/technology/celery-background-jobs.md` | HRM không dùng Celery | [backend/guide/background-jobs.md](backend/guide/background-jobs.md) |
| `docs/technology/llm-routing-and-fallback.md`, `docs/technology/prompt-management.md` | Not needed yet; recorded in the "not yet" section | [backend/guide/ai-platform.md](backend/guide/ai-platform.md) section 8 |
| `docs/technology/oem-m2m-auth.md` | No vehicle-manufacturer system | — |
| `docs/technology/observability.md` | Duplicates the observability setup guide | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| `docs/observability/OBSERVABILITY_SETUP.md`, `LOCAL_TESTING_GUIDE.md` | Duplicates `RUN_LOCAL_DEBUG_OBSERVABILITY.md` | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| `docs/observability/GRAFANA_ALERTING.md`, `AGENT_COST_LATENCY.md` | No alerts or agents to measure yet | Recorded in [observability-usage.md](observability/observability-usage.md) section 7 |
| `docs/deployments/RAILWAY_*`, `VERCEL_*` | HRM does not use Railway or Vercel | [operations/deployment.md](operations/deployment.md) |
| `docs/RUN_LOCAL_BACKEND*.md`, `RUN_FIREBASE_REAL.md` | Firebase và Railway không dùng | [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) |
| `docs/runbooks/LOAD_SLO_ROLLBACK_BACKUP.md` | Rewritten for PostgreSQL and Docker | [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) |
| `backend/guide/qdrant.md` | Rewritten for `IKnowledgeIndex` | [backend/guide/vector-store.md](backend/guide/vector-store.md) |
| `backend/guide/outbox.md`, `redis.md`, `api.md`, `reference.md`, `testing.md` | Exists, rewritten for HRM | Same names in `backend/guide/` |
| `docs/guide/`, `docs/specs/`, `docs/architecture/` | Skipped as requested | — |
| `docs/product/`, `docs/designs/`, `docs/plans/`, `docs/reports/`, `docs/WORKSHOP_*.md` | Business, reports and plans specific to EV Care | HRM business: [../01-prd.md](../01-prd.md), [../onboarding/](../onboarding/) |
| `DEV_GUIDE.md` sections 2–6 (vehicle-maker mock, `find`, Gmail onboarding, RAG sources) | Tied to a vehicle-maker mock and VinFast data | [testing-onboarding-api.md](backend/guide/testing-onboarding-api.md) |
