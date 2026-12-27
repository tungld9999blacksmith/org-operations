# Technical notebook — HRM

Thư mục này gom hướng dẫn kỹ thuật cho dev backend và hạ tầng HRM. Bắt đầu từ [DEV_GUIDE.md](DEV_GUIDE.md): mục lục và các việc thường làm.

## 1. Bốn môi trường local

| Môi trường | Chạy bằng | Compose / cách chạy | Hướng dẫn |
|---|---|---|---|
| **Hạ tầng** | Docker | `hrm/src/docker-compose.infra.yml`: PostgreSQL 18.7, Redis 8.10.3, RedisInsight, Qdrant | [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) |
| **Backend (API)** | Visual Studio 2026 (debug) hoặc Docker | Debug: profile `http-infra` của `HRM.Api`. Docker: `hrm/src/docker-compose.yml` | [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md) |
| **Observability (LGTM)** | Docker | `hrm/src/observability/docker-compose.yml`: OTel Collector, Tempo, Loki, Prometheus, Grafana, Aspire dashboard | [RUN_LOCAL_DEBUG_OBSERVABILITY.md](RUN_LOCAL_DEBUG_OBSERVABILITY.md) |
| **Frontend (SPA)** | `npm run dev` (Vite, HMR) hoặc Docker | Docker: `hrm/src/hrm-web/docker-compose.yml` | [RUN_LOCAL_DEBUG_FRONTEND.md](RUN_LOCAL_DEBUG_FRONTEND.md) |

Ba compose là ba project Docker độc lập, nối với nhau bằng network cố định `hrm-net`. Không file nào `include` file khác.

## 2. Thứ tự khởi động

1. **Hạ tầng**: luôn chạy đầu tiên. File này tạo network `hrm-net`.
2. **Backend**: Visual Studio 2026 (debug) hoặc container.
3. **Observability**: tuỳ chọn, khi cần xem trace, log, metric.
4. **Frontend**: tuỳ chọn, khi cần giao diện.

## 3. Tài liệu

| Nhóm | Tài liệu |
|---|---|
| Starting point | [DEV_GUIDE.md](DEV_GUIDE.md) (backend) · [frontend/DEV_GUIDE.md](frontend/DEV_GUIDE.md) (frontend) |
| Frontend | [frontend/guide/](frontend/guide/): [setup-and-commands](frontend/guide/setup-and-commands.md), [project-structure](frontend/guide/project-structure.md), [packages](frontend/guide/packages.md), [coding-conventions](frontend/guide/coding-conventions.md), [api-integration](frontend/guide/api-integration.md), [testing-and-quality](frontend/guide/testing-and-quality.md) |
| Script | [local-scripts.md](local-scripts.md): `infra-stack`, `dev-stack`, `compose-build` |
| Backend | [backend/guide/](backend/guide/): [api](backend/guide/api.md), [database](backend/guide/database.md), [testing](backend/guide/testing.md), [testing-onboarding-api](backend/guide/testing-onboarding-api.md), [background-jobs](backend/guide/background-jobs.md), [outbox](backend/guide/outbox.md), [redis](backend/guide/redis.md), [vector-store](backend/guide/vector-store.md), [ai-platform](backend/guide/ai-platform.md), [security-pii](backend/guide/security-pii.md), [ocr-integration](backend/guide/ocr-integration.md), [swagger](backend/guide/swagger.md), [reference](backend/guide/reference.md) |
| Quan sát | [observability/observability-usage.md](observability/observability-usage.md) |
| Operations | [operations/deployment.md](operations/deployment.md), [operations/runbook-backup-rollback.md](operations/runbook-backup-rollback.md) |

## 4. Mật khẩu và giá trị mặc định

Các giá trị dưới đây chỉ dùng cho máy phát triển. Chúng nằm trong repo, không phải bí mật:

| Biến | Mặc định | Nơi đặt |
|---|---|---|
| `POSTGRES_PASSWORD` | `hrm_dev_password` | compose infra, profile `http-infra` |
| `QDRANT_API_KEY` | `hrm_dev_qdrant_key` | compose infra |

Muốn đổi: đặt biến môi trường trước khi chạy compose. Không commit file `.env` có giá trị thật.

## 5. Bảng cổng

| Dịch vụ | Địa chỉ trên máy | Ghi chú |
|---|---|---|
| hrm-api (VS 2026 or container) | http://localhost:5145 | OpenAPI: `/openapi/v1.json` in Development |
| hrm-web (Vite or container) | http://localhost:5173 | Run only one of them |
| PostgreSQL | localhost:5432 | user `hrm`, database `hrm` |
| Redis | localhost:6379 | |
| RedisInsight | http://localhost:5540 | |
| Qdrant | http://localhost:6333 | |
| OTel Collector | localhost:4317 (gRPC), 4318 (HTTP) | |
| Grafana | http://localhost:3000 | |
| Aspire dashboard (observability) | http://localhost:18888 | |

Mọi cổng trên chỉ mở cho `127.0.0.1`.

## 6. Xử lý sự cố chung

- Docker Desktop chưa chạy: `docker info` báo lỗi `dockerDesktopLinuxEngine`. Mở Docker Desktop và chờ engine sẵn sàng.
- Cổng đã bị chiếm: `Get-NetTCPConnection -LocalPort <cổng> -State Listen` để xem tiến trình, hoặc dừng PostgreSQL/Redis cài sẵn trên máy.
- Lỗi `network hrm-net not found`: chưa chạy `docker-compose.infra.yml`.
- Sau khi đổi compose: `docker compose -f <file> up -d --build <service>`.
