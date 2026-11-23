# 7. Deployment View

## 7.1 Current State — Prototype

```mermaid
flowchart LR
    subgraph machine["Máy người xem"]
        browser["Trình duyệt"]
        html["Tệp HTML tĩnh<br/>(module/index.html)"]
        browser --> html
    end
```

## 7.2 Target Architecture — Topology (ADR-015)

```mermaid
flowchart LR
    device["Client device<br/><i>Trình duyệt máy tính, điện thoại</i>"]
    subgraph host["Linux server [Docker Compose]"]
        proxy["Reverse proxy<br/><i>Caddy / Nginx, TLS</i>"]
        api["hrm-api<br/><i>ASP.NET Core .NET 10</i><br/>REST API + SPA tĩnh + job nền"]
        db[("postgres<br/><i>PostgreSQL 18.7</i>")]
        redis[("redis<br/><i>Redis 8.10.3</i>")]
        files[("Kho tệp<br/><i>MinIO (local) · AWS S3 (prod), mã hoá</i>")]
    end
    idp["IdP công ty<br/><i>OIDC</i>"]
    mail["Email / Teams"]
    ai["OCR / AI"]
    device -->|"HTTPS"| proxy
    proxy -->|"HTTP nội bộ"| api
    device -->|"OIDC"| idp
    api -->|"TCP 5432"| db
    api -->|"TCP 6379"| redis
    api -->|"HTTPS, URL ký ngắn hạn"| files
    api -->|"SMTP / Graph"| mail
    api -->|"HTTPS qua AI Gateway"| ai
```

## 7.3 Container-to-Node Mapping

| Container | Dev (Aspire `HRM.AppHost`) | Production V1 |
|---|---|---|
| SPA (`hrm-web`) | Vite dev server, proxy `/api` → `hrm-api` | Bản build `dist/` chép vào `wwwroot` của `hrm-api` |
| `hrm-api` | `AddProject<HRM_Api>` | 1 container, `restart: always`; health `/health`, `/alive` |
| Job nền | Trong `hrm-api` | Trong `hrm-api`; khoá Redis chống chạy trùng |
| `postgres` | `AddPostgres("postgres").WithImageTag("18.7")` + pgAdmin | Container + volume; sao lưu `pg_dump` hằng ngày |
| `redis` | `AddRedis("redis").WithImageTag("8.10.3")` + RedisInsight | Container + volume |
| Kho tệp | MinIO qua `IFileStorage` | AWS S3 (production; region chờ Q-15) — ADR-008 |
| Máy chủ | Máy dev | 1 máy Linux nội bộ hoặc cloud — OPEN |

## 7.4 Deployment requirements

- Cổng người mới (và người nghỉ sau LWD) truy cập từ Internet; phần nội bộ có thể giới hạn theo mạng công ty — OPEN.
- Secrets (chuỗi kết nối, khoá OCR/AI, SMTP, client secret OIDC) qua biến môi trường từ tệp `.env` không commit, hoặc kho secrets của nơi host.
- Migration EF Core chạy bằng lệnh `hrm-api migrate` (hoặc bundle `efbundle`) trước khi khởi động bản mới; không tự migrate khi app chạy.
- Phát hành: CI build image `hrm-api` (kèm SPA), gắn tag theo commit; triển khai bằng `docker compose pull && docker compose up -d`.
- Health check `/health` (sẵn sàng), `/alive` (sống); job nền ghi nhịp vào log, trễ nhịp quá 5 phút thì cảnh báo.
- Log JSON có `traceId` khớp `ProblemDetails.traceId` (OpenTelemetry qua `HRM.ServiceDefaults`).
- Sao lưu database hằng ngày và kho tệp; RPO/RTO chờ chốt.

## 7.5 Riêng Offboarding

- Xuất file quyết toán tới Payroll (SFTP / thư mục chia sẻ) chạy trong job nền của `hrm-api` — kênh cụ thể chờ D-OFB-05 (ADR-011).
- Job cảnh báo sau LWD và hạn thanh toán có giám sát nhịp.
- Người nghỉ truy cập cổng sau LWD bằng tài khoản tạm (ADR-016, NFR-SEC-06).

## Bổ sung 22/11/2026 — môi trường, vector DB, quan sát, Teams (ADR-019–022)

| Thành phần | Dev (Aspire AppHost) | Staging / Production (Docker Compose) |
|---|---|---|
| hrm-api (+ SPA, job, bot Teams, MCP) | `dotnet run --project Host/HRM.AppHost` | `docker compose up -d --build` (`ASPNETCORE_ENVIRONMENT=Staging/Production`) |
| PostgreSQL, Redis | Container do AppHost quản lý | Service `postgres`, `redis` |
| Vector DB | ChromaDB 1.5.9 (AppHost) | Qdrant v1.19.0, có API key |
| Quan sát | Aspire dashboard của AppHost; tuỳ chọn thêm collector + LGTM (`observability/docker-compose.yml`) | Collector → Loki, Tempo, Prometheus, Grafana + Aspire dashboard container |
| Langfuse | Tuỳ chọn, profile `langfuse` | Bật khi vận hành agent AI; cần ClickHouse, MinIO riêng |
| Teams | Dev Tunnels → `/api/messages` | Azure Bot Service → `https://<host>/api/messages` |

Cổng mặc định: API + SPA 5145, Grafana 3000, Langfuse 3001, Prometheus 9090, Aspire dashboard (docker) 18888, collector 4317/4318, Qdrant 6333. Chi tiết: [hrm/src/README](../../../../src/README.md), [observability/README](../../../../src/observability/README.md).
