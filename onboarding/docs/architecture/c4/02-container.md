# C2 — Container

> **Purpose:** show the runtime units of HRM · Onboarding and how they communicate.
>
> Design status: TARGET V1 (stack chốt 22/11/2026) · Implementation status: PROTOTYPE ONLY (React dữ liệu mẫu; backend mới có khung solution)

Onboarding là một module trong hệ thống HRM; các container dưới đây dùng chung với Offboarding, Ticket (M3) và Thanh tra (M4). Theo ADR-015, SPA, API và job nền chạy chung một container `hrm-api` để một người vận hành được; vector DB, stack quan sát và kênh Teams theo ADR-019, 020, 022.

```mermaid
flowchart TB
    staff(["HR, HR Admin, quản lý, buddy, support"])
    nh(["Người mới"])
    teamsUser(["Người dùng Teams"])

    subgraph platform["HRM [Software System Boundary]"]
        direction TB
        spa["React SPA<br/><i>[React 19, Vite — ADR-001, 018]</i><br/>App shell theo vai trò, cổng, Tab Teams.<br/>Build tĩnh, phục vụ bởi hrm-api"]
        api["hrm-api<br/><i>[ASP.NET Core .NET 10 — ADR-002, 015, 018]</i><br/>REST /api/v1, /api/messages (Teams bot),<br/>/mcp, A2A; job nền; OpenTelemetry"]
        database[("PostgreSQL 18.7<br/><i>schema hrm — ADR-004</i>")]
        cache[("Redis 8.10.3<br/><i>khoá job, cache — ADR-021</i>")]
        vector[("Vector DB<br/><i>ChromaDB (dev) · Qdrant (staging, prod) — ADR-019</i>")]
        files[("Kho tệp<br/><i>MinIO (local) · AWS S3 (prod) — ADR-008</i>")]
    end

    subgraph obs["Quan sát [Docker — ADR-020]"]
        direction TB
        collector["OTel Collector"]
        lgtm["Loki · Tempo · Prometheus → Grafana"]
        aspire["Aspire dashboard"]
        langfuse["Langfuse<br/><i>AI agent</i>"]
    end

    idp["IdP công ty (OIDC)"]
    teams["Microsoft Teams + Azure Bot Service"]
    llm["Model AI<br/><i>API tương thích OpenAI</i>"]
    mail["Email (Graph / SMTP)"]
    agents["AI client / agent bên ngoài<br/><i>MCP, A2A</i>"]

    staff --> spa
    nh --> spa
    teamsUser --> teams
    spa -- "REST / HTTPS, Bearer JWT" --> api
    spa -- "OIDC Auth Code + PKCE" --> idp
    teams -- "Activity (bot, message extension, card action)" --> api
    agents -- "MCP / A2A (HTTPS)" --> api
    api -- "EF Core / Npgsql" --> database
    api -- "RESP" --> cache
    api -- "REST" --> vector
    api -- "HTTPS, URL ký" --> files
    api -- "M.E.AI IChatClient (đã che dữ liệu)" --> llm
    api -- "Graph (outbox)" --> mail
    api -- "Bot Connector (tin nhắn chủ động)" --> teams
    api -- "OTLP: log, metric, trace" --> collector
    collector --> lgtm
    collector --> aspire
    collector -- "span GenAI" --> langfuse

    style spa fill:#1168bd,color:#fff
    style api fill:#1168bd,color:#fff
    style database fill:#1168bd,color:#fff
    style cache fill:#1168bd,color:#fff
    style vector fill:#1168bd,color:#fff
    style files fill:#1168bd,color:#fff
    style collector fill:#438dd5,color:#fff
    style lgtm fill:#438dd5,color:#fff
    style aspire fill:#438dd5,color:#fff
    style langfuse fill:#438dd5,color:#fff
```

## Responsibilities

| Container | Technology | Responsibility | Code | Status |
|---|---|---|---|---|
| React SPA | React 19, TypeScript, Vite, Tailwind v4, shadcn, React Router 7, TanStack Query (ADR-001, 018) | Giao diện theo vai trò, cổng, Tab Teams; gọi API theo `operationId`; không quyết định quyền, không tính hạn | `hrm/src/hrm-web` (`app/ config/ shared/ layout/ modules/`) | PROTOTYPE ONLY (dữ liệu mẫu, cấu trúc đích đã áp) |
| hrm-api | ASP.NET Core .NET 10, Minimal API + MediatR, EF Core, M.E.AI, Semantic Kernel, MCP, M365 Agents SDK (ADR-002, 013, 014, 018, 019, 022) | REST, xác thực, phân quyền, nghiệp vụ theo slice, `dueAt`/`timeStatus`, audit; SPA tĩnh; bot Teams; MCP/A2A; job nền | `hrm/src/Host/HRM.Api` + `Modules/*` + `Platform/*` | Khung đã dựng (chưa có slice) |
| Job nền (trong hrm-api) | `BackgroundService` + khoá Redis (ADR-015, 021) | Nhắc, leo thang, hạn chấp nhận ticket, OCR nền, outbox email / Teams | `Platform/HRM.Platform.Infrastructure` | NOT STARTED |
| PostgreSQL | 18.7 (ADR-004) | Dữ liệu nghiệp vụ, audit, outbox | `Platform/HRM.Platform.Persistence/Migrations` | Schema design only |
| Redis | 8.10.3 (ADR-021) | Khoá job, cache model/embedding, cache đọc | AppHost, docker-compose | Hạ tầng có sẵn |
| Vector DB | ChromaDB 1.5.9 (dev, AppHost) · Qdrant 1.19.0 (staging, prod, docker-compose) (ADR-019) | Chỉ mục RAG cho chính sách, quy trình | `Platform/HRM.Platform.AI/Knowledge` | Adapter đã viết, chưa có dữ liệu |
| Kho tệp | MinIO (local), AWS S3 (production) qua `IFileStorage` (ADR-008) | Giấy tờ, tài liệu | `Platform/HRM.Platform.Infrastructure/Files` | NOT STARTED |
| OTel Collector + LGTM + Aspire dashboard | OpenTelemetry Collector, Loki, Tempo, Prometheus, Grafana, Aspire dashboard (ADR-020) | Thu và lưu log, metric, trace; dashboard, liên kết trace ↔ log | `hrm/src/observability` | Cấu hình đã viết |
| Langfuse | Langfuse v3 tự host (ADR-020) | Quan sát AI agent: span GenAI, token, chi phí, đánh giá | `hrm/src/observability/langfuse` (profile `langfuse`) | Cấu hình đã viết |

## Architecture Rules

- Chỉ `hrm-api` truy cập PostgreSQL, Redis, vector DB, kho tệp, model AI; SPA và Teams không giữ quy tắc nghiệp vụ.
- Mọi lối vào (REST, bot Teams, MCP, A2A, job) gửi cùng command qua `ISender`; quyền và phạm vi kiểm trong pipeline + handler (ADR-014, 016).
- Gọi model chỉ qua `IChatClient` đã che dữ liệu (NFR-AI-02); vector DB chỉ chứa tài liệu nội bộ đã duyệt.
- Mọi log, metric, trace đi qua OpenTelemetry; không ghi nội dung prompt hay dữ liệu cá nhân vào telemetry.
- Job nền không tự gửi thư chưa được người bấm gửi (BR-ONB-10).

## Current State

- `hrm/src/hrm-web`: React chạy dữ liệu mẫu, đã chuyển sang cấu trúc `modules/` (22/11/2026).
- `hrm/src/`: khung `Host/ Shared/ Platform/ Modules/ Tests/`, AppHost dựng PostgreSQL, Redis, ChromaDB, Vite; `docker-compose.yml` thêm Qdrant và stack quan sát. Chưa có entity, migration, slice.

**Next:** [C3 — Component](03-component.md).
