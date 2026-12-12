# Triển khai HRM

Tài liệu này thay thế các bài triển khai Railway và Vercel của EV Care. HRM chưa có môi trường triển khai thật. Repo có Dockerfile, compose dựng giống staging và cấu hình theo môi trường. Đây là nền để triển khai; chưa có hạ tầng đám mây, chưa có pipeline CI/CD (repo chưa có thư mục `.github`).

> Trạng thái: mục tiêu triển khai là **một gói cho một người vận hành** (ADR-015): một tiến trình API, một PostgreSQL, một Redis, một Qdrant, hai container cho SPA và API. Không có worker riêng.

## 1. Components

| Thành phần | Image hoặc nguồn | Ghi chú |
|---|---|---|
| API | `hrm.api` từ `hrm/src/Host/HRM.Api/Dockerfile` | Build ba stage (build, publish, final). Image chỉ có API; không có SPA |
| SPA | `hrm-web` từ `hrm/src/hrm-web/Dockerfile` | Node build, nginx-unprivileged 1.27-alpine, proxy `/api` sang `hrm.api` |
| PostgreSQL | `postgres:18.7` | Schema `hrm`; migration áp khi API khởi động (xem mục 4) |
| Redis | `redis:8.10.3` | AOF bật; khoá phân tán và cache |
| Qdrant | `qdrant/qdrant:v1.19.0` | Chỉ khi bật AI (`Ai:VectorStore:Provider = Qdrant`) |
| Observability | `hrm/src/observability/docker-compose.yml` | Tuỳ chọn; collector nối vào `hrm-net` |

Các file compose:

| File | Project | Vai trò |
|---|---|---|
| `hrm/src/docker-compose.infra.yml` | `hrm-infra` | Infrastructure; creates the `hrm-net` network |
| `hrm/src/docker-compose.yml` | `hrm-backend` | `hrm.api` |
| `hrm/src/docker-compose.override.yml` | (merged into the backend) | Development variables; use only during development |
| `hrm/src/observability/docker-compose.yml` | `hrm-observability` | LGTM và collector |
| `hrm/src/hrm-web/docker-compose.yml` | `hrm-web` | SPA |

Thứ tự khởi động: hạ tầng → backend → observability và SPA. Compose không có `depends_on` giữa các project; API tự khởi động lại (`restart: on-failure`) nếu PostgreSQL chưa sẵn sàng.

## 2. Biến môi trường

Put it in a `.env` file next to compose (not committed) or in the platform's secret store.

| Biến | Môi trường | Ghi chú |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | Staging, Production | Do not set `Development` here. Development enables the simulated headers |
| `ConnectionStrings__hrm` | all | PostgreSQL connection string. Required |
| `ConnectionStrings__redis` | all | Redis connection string. Required |
| `Database__MigrateOnStartup` | | `true` in Staging; **`false` in Production** (see section 4) |
| `Authentication__Authority`, `Authentication__Audience` | Staging, Production | OIDC (ADR-016). If missing, every token is rejected |
| `Ai__Enabled`, `Ai__ApiKey`, `Ai__Endpoint` | when AI is enabled | API keys go only in the secret store |
| `Ai__VectorStore__Qdrant__ApiKey` | Staging, Production | Khoá Qdrant |
| `OTEL_EXPORTER_OTLP_ENDPOINT`, `OTEL_SERVICE_NAME` | when a collector exists | `hrm-api` is the service name |
| `Observability:CollectorEndpoint` | AppHost only | Not used in deployment |

Ghi đè trong compose: `${VAR:-mặc định}`. Không để mặc định của máy dev (`hrm_dev_password`, `hrm_dev_qdrant_key`) trong môi trường thật.

Ràng buộc đã có trong code:

- `Authentication:DevHeader:Enabled = true` bị từ chối khi khởi động nếu không phải Development (`HrmAuthenticationExtensions`).
- Chưa kiểm chứng hành vi khi thiếu chuỗi kết nối trong môi trường thật. Đặt đủ `ConnectionStrings__hrm` và `ConnectionStrings__redis` trước khi triển khai.

## 3. Build image

From `hrm/src`:

```powershell
docker compose -f docker-compose.infra.yml up -d
docker compose up -d --build                 # API (dùng override Development khi chạy local)
cd hrm-web
docker compose up -d --build                 # SPA
```

To build the image without the Development override (as in a real deployment), use the direct command:

```powershell
docker build -f Host/HRM.Api/Dockerfile -t hrm.api:<phiên-bản> .
docker build -t hrm-web:<phiên-bản> hrm-web
```

Gắn tag phiên bản rõ ràng, không dùng `latest` khi triển khai. Lưu lại tag để rollback (xem [runbook-backup-rollback.md](runbook-backup-rollback.md)).

Dockerfile API: build context là `hrm/src`; `.dockerignore` loại `Tests/`, `observability/`, `hrm-web/`, `AppHost`, tài liệu `.md`.

## 4. Migration

| Chế độ | Khi nào | Cách làm |
|---|---|---|
| Automatic at startup | Staging, internal test environment | `Database__MigrateOnStartup=true`. Several API instances starting together can race to migrate; deploy only one instance |
| Thủ công | Production | `MigrateOnStartup=false`; chạy migration bằng bước riêng trước khi thay bản API |

Chạy migration thủ công từ máy có mã nguồn và chuỗi kết nối đúng:

```powershell
cd hrm\src
dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
```

Hoặc tạo file SQL để DBA xem trước:

```powershell
dotnet ef migrations script --idempotent --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api -o migrate.sql
```

Quy tắc: không chạy migration mới trước khi có bản sao lưu (xem runbook).

## 5. Kiểm tra sau triển khai

| Kiểm tra | Lệnh hoặc địa chỉ | Mong đợi |
|---|---|---|
| Liveness | `/alive` | Chỉ map ở Development (xem mục 6) |
| Readiness | `/health` | Chỉ map ở Development |
| Một API có dữ liệu | `GET /api/v1/onboarding/processes` có xác thực | `200` hoặc `401` không có token |
| SPA | `GET /` | `200`, trả `index.html` |
| SPA proxy | `GET /api/v1/...` qua cổng SPA | Cùng kết quả với gọi trực tiếp API |
| Migration | `__ef_migrations_history` | Có bản ghi cho migration mới nhất |

## 6. Hạn chế của health check

`MapDefaultEndpoints()` chỉ map `/health` và `/alive` khi `IsDevelopment()` (xem `HRM.ServiceDefaults/Extensions.cs`). Lý do: `/health` lộ trạng thái phụ thuộc. Hệ quả:

- Staging và production không có endpoint HTTP để load balancer hoặc Docker `HEALTHCHECK` kiểm tra.
- Cách xử lý đề xuất: map `/alive` (không phụ thuộc hạ tầng) ở mọi môi trường, và giữ `/health` ở Development. Chưa làm; cần quyết định về bảo mật trước.

## 7. Bảo mật khi triển khai

- Cổng publish: compose local chỉ mở `127.0.0.1`. Trên máy chủ, đặt reverse proxy (có TLS) đứng trước API và SPA; không publish trực tiếp PostgreSQL, Redis, Qdrant.
- TLS: `UseHttpsRedirection` đã bật; cần chứng chỉ ở proxy.
- Dữ liệu cá nhân: xem [security-pii.md](../backend/guide/security-pii.md). Không copy dữ liệu thật về máy dev.
- Quyền database: user `hrm` không dùng quyền superuser cho ứng dụng; quyền tạo extension (nếu có) chỉ cấp cho bước migration.

## 8. Chưa có

- Pipeline CI/CD (build, test, quét, đẩy image).
- Đăng ký image ở registry.
- Cấu hình TLS và domain.
- Sao lưu tự động (xem runbook).
- Triển khai SPA lên CDN; hiện SPA là container nginx.
- Kiểm tra `openapi.yaml` và runtime trong CI.
