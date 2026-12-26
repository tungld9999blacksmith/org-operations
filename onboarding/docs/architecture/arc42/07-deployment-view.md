# 7. Deployment View

> Design status: TARGET V1 · Implementation status: PARTIAL (compose, script và workflow triển khai đã viết và kiểm tra cục bộ ngày 26/12/2026; chưa dựng server staging/prod — DEP-Q1)

Nguồn sự thật cho cách triển khai là thư mục [`deployments/`](../../../../deployments/README.md): file compose của server, script, workflow GitHub Actions, quy trình release và rollback. Mục này mô tả **topology** và **yêu cầu**; chi tiết vận hành nằm ở `deployments/`, không chép lại ở đây.

## 7.1 Hiện trạng

| Phần | Trạng thái |
|---|---|
| Frontend | SPA React (`src/hrm-web`) chạy với dữ liệu mẫu (mock store); chưa nối API |
| Backend | FEAT-ONB-001 đã có backend (15 slice, migration `InitialOnboarding`); các feature khác chưa có |
| Local | Aspire `HRM.AppHost` hoặc Docker Compose trong `src/` ([deployments/local](../../../../deployments/local/README.md)) |
| Staging, prod | Chưa có server. Cấu hình đích: [`deployments/compose/docker-compose.server.yml`](../../../../deployments/compose/docker-compose.server.yml) |
| Prototype HTML tĩnh | Vẫn giữ trong `onboarding/prototype/` để tham khảo; không triển khai |

## 7.2 Target Architecture — Topology (ADR-015)

Một máy Linux cho mỗi môi trường, chạy Docker Compose, một người vận hành. Chỉ Caddy mở cổng ra ngoài.

```mermaid
flowchart LR
    device["Client device<br/><i>Trình duyệt máy tính, điện thoại</i>"]
    subgraph host["Linux server [Docker Compose] — /opt/hrm"]
        subgraph edge["network edge"]
            caddy["caddy<br/><i>Caddy 2.10, TLS</i><br/>cổng 80/443 duy nhất"]
            web["hrm-web<br/><i>nginx</i><br/>SPA tĩnh + proxy /api"]
        end
        api["hrm.api<br/><i>ASP.NET Core .NET 10</i><br/>REST /api/v1 + job nền + bot Teams + MCP"]
        subgraph app["network app (internal, không ra Internet)"]
            db[("postgres<br/><i>PostgreSQL 18.7</i>")]
            redis[("redis<br/><i>Redis 8.10.3, không lưu bền</i>")]
            qdrant[("qdrant<br/><i>Qdrant v1.19.0</i>")]
        end
        migrate["hrm-migrate<br/><i>chạy một lần mỗi lần deploy</i><br/>HRM.Api --migrate-only"]
    end
    idp["IdP công ty<br/><i>OIDC</i>"]
    s3[("Kho tệp<br/><i>AWS S3 (prod), mã hoá</i>")]
    mail["Email / Teams"]
    ai["OCR / AI"]
    ghcr["GHCR<br/><i>image theo commit SHA</i>"]

    device -->|"HTTPS"| caddy
    caddy -->|"HTTP"| web
    web -->|"/api/*"| api
    device -->|"OIDC"| idp
    api -->|"TCP 5432"| db
    api -->|"TCP 6379"| redis
    api -->|"HTTP 6333"| qdrant
    migrate -->|"TCP 5432"| db
    api -->|"HTTPS, URL ký ngắn hạn"| s3
    api -->|"SMTP / Graph"| mail
    api -->|"HTTPS qua AI Gateway"| ai
    host -.->|"docker pull"| ghcr
```

`hrm.api` nối cả hai network: `app` để tới dữ liệu, `edge` để gọi ra IdP, S3, mail, AI.

## 7.3 Container-to-Node Mapping

| Container | Dev (Aspire `HRM.AppHost`) | Staging / Production V1 |
|---|---|---|
| SPA (`hrm-web`) | Vite dev server, proxy `/api` → `hrm-api` | Image `hrm-web:<sha>` riêng (nginx, `src/hrm-web/Dockerfile`); **không** chép vào `wwwroot` của API (đổi từ commit `1435c93`) |
| `hrm.api` | `AddProject<HRM_Api>` | Image `hrm-api:<sha>`, `restart: always`; `/health`, `/alive` bật bằng `HealthChecks:Enabled=true` và chỉ gọi được từ trong host |
| Migration | `Database:MigrateOnStartup=true` | Container `hrm-migrate` (`--migrate-only`) trước `up`; `MigrateOnStartup=false` |
| Job nền | Trong `hrm-api` | Trong `hrm.api`; khoá Redis chống chạy trùng ([redis-usage §4.1](../../../../architecture/redis-usage.md#4-uses-by-module)) |
| `postgres` | `AddPostgres("postgres").WithImageTag("18.7")` + pgAdmin | Container + volume; `backup-db.sh` hằng ngày và trước mỗi deploy |
| `redis` | `AddRedis("redis").WithImageTag("8.10.3")` + RedisInsight | Container, có mật khẩu, không AOF, `allkeys-lru` (chỉ giữ dữ liệu mất được) |
| Vector DB | ChromaDB 1.5.9 | `qdrant` v1.19.0, có API key |
| Kho tệp | MinIO hoặc ổ cục bộ qua `IFileStorage` | `Storage:Provider=S3` bắt buộc trên server (AWS S3 ở prod; region chờ Q-15) — ADR-008 |
| Reverse proxy | Không có | `caddy`: TLS tự động, header bảo mật, trả 404 cho `/health`, `/alive` |
| Máy chủ | Máy dev | 1 máy Linux mỗi môi trường — OPEN (DEP-Q1) |

## 7.4 Deployment requirements

- Cổng người mới (và người nghỉ sau LWD) truy cập từ Internet; phần nội bộ có thể giới hạn theo mạng công ty — OPEN (THR-ONB-Q2).
- Secrets (chuỗi kết nối, mật khẩu Redis, khoá S3, OCR/AI, SMTP, OIDC) chỉ nằm trong `/opt/hrm/.env` trên server (quyền 600), mẫu ở [`.env.example`](../../../../deployments/compose/.env.example). Không để trong GitHub, không commit.
- Migration EF Core chạy bằng `HRM.Api --migrate-only` trong container `hrm-migrate` trước khi khởi động bản mới. Thay đổi schema theo nguyên tắc expand → contract để rollback chỉ cần đổi image ([release-and-rollback §3](../../../../deployments/docs/release-and-rollback.md#3-database-migrations)).
- Phát hành: GitHub Actions build **một lần** hai image `hrm-api` và `hrm-web`, tag bằng 12 ký tự đầu của commit SHA, đẩy lên GHCR; `deploy.sh` trên server pull → backup → migrate → up → smoke test, tự quay về bản trước nếu smoke test lỗi ([ci-cd-github](../../../../deployments/docs/ci-cd-github.md)).
- Health check `/health` (sẵn sàng), `/alive` (sống) dùng cho Docker và smoke test; job nền ghi nhịp vào log, trễ nhịp quá 5 phút thì cảnh báo.
- Log JSON có `traceId` khớp `ProblemDetails.traceId` (OpenTelemetry qua `HRM.ServiceDefaults`); log của script triển khai ở `/opt/hrm/logs` ([logging](../../../../deployments/docs/logging.md)).
- Sao lưu database hằng ngày và trước mỗi deploy, giữ 14 ngày trên host và một bản ngoài host (DEP-Q4); kho tệp S3 bật versioning. RPO đề xuất 24 giờ, RTO 2 giờ — chờ chốt (DEP-Q5).

## 7.5 Môi trường và luồng phát hành

| Môi trường | Triển khai | Chi tiết |
|---|---|---|
| local | `src/scripts/dev-stack.ps1 up` hoặc Aspire | [deployments/local](../../../../deployments/local/README.md) |
| staging | Tự động khi push lên `main` | [deployments/staging](../../../../deployments/staging/README.md) |
| prod | Tag `vX.Y.Z` trên `main` + người duyệt trong GitHub environment `production` | [deployments/prod](../../../../deployments/prod/README.md) |

Chưa có UAT riêng; HR nghiệm thu trên staging với bản được đóng băng (DEP-Q3).

## 7.6 Riêng Onboarding

- Cổng người mới (`/portal`) dùng tài khoản tạm (NFR-SEC-04); cùng host với phần nội bộ.
- OCR nền: job trong `hrm.api`, kích hoạt bằng sự kiện outbox; giới hạn tải lên theo người dùng bằng Redis ([redis-usage §4.3, §4.6](../../../../architecture/redis-usage.md#4-uses-by-module)).
- Ảnh giấy tờ chỉ nằm trên S3, truy cập bằng URL ký ngắn hạn sau khi kiểm tra phạm vi ([threat model T-08](../../security/threat-model.md)).

## Bổ sung 22/11/2026 — môi trường, vector DB, quan sát, Teams (ADR-019–022)

Cập nhật 26/12/2026: SPA không còn đi trong image API; staging/prod dùng `deployments/compose/docker-compose.server.yml` với image từ GHCR, không `--build` trên server.

| Thành phần | Dev (Aspire AppHost) | Staging / Production (Docker Compose) |
|---|---|---|
| hrm.api (job, bot Teams, MCP) | `dotnet run --project Host/HRM.AppHost` | `deploy.sh <sha>` (`ASPNETCORE_ENVIRONMENT=Staging/Production`) |
| hrm-web (SPA) | `npm run dev` (Vite, cổng 5173) | Image `hrm-web:<sha>` sau Caddy |
| PostgreSQL, Redis | Container do AppHost quản lý | Service `postgres`, `redis` trong network nội bộ |
| Vector DB | ChromaDB 1.5.9 (AppHost) | Qdrant v1.19.0, có API key |
| Quan sát | Aspire dashboard của AppHost; tuỳ chọn thêm collector + LGTM (`observability/docker-compose.yml`) | Collector → Loki, Tempo, Prometheus, Grafana; chạy cùng host hay tách — OPEN (DEP-Q2) |
| Langfuse | Tuỳ chọn, profile `langfuse` | Bật khi vận hành agent AI; cần ClickHouse, MinIO riêng |
| Teams | Dev Tunnels → `/api/messages` | Azure Bot Service → `https://<host>/api/messages` (Caddy → nginx → `hrm.api`) |

Cổng mặc định khi chạy local: API 5145, SPA 5173, Grafana 3000, Langfuse 3001, Prometheus 9090, Aspire dashboard (docker) 18888, collector 4317/4318, Qdrant 6333. Trên server chỉ mở 80/443. Chi tiết: [hrm/src/README](../../../../src/README.md), [observability/README](../../../../src/observability/README.md).
