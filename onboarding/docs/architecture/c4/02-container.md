# C2 — Container

> **Purpose:** show the runtime units of HRM · Onboarding and how they communicate.
>
> Design status: TARGET V1 (stack chốt 22/11/2026) · Implementation status: PROTOTYPE ONLY (React dữ liệu mẫu; backend mới có khung solution)

Onboarding là một module trong hệ thống HRM; các container dưới đây dùng chung với Offboarding, Ticket (M3) và Thanh tra (M4). Theo ADR-015, SPA, API và job nền chạy chung một container `hrm-api` để một người vận hành được.

```mermaid
flowchart TB
    staff(["HR, HR Admin, quản lý, buddy, support"])
    nh(["Người mới"])

    subgraph platform["HRM [Software System Boundary]"]
        direction TB
        spa["React SPA<br/><i>[Container: React 19, TypeScript, Vite — ADR-001]</i><br/>App shell theo vai trò, cổng người mới.<br/>Build tĩnh, phục vụ bởi hrm-api"]
        api["hrm-api<br/><i>[Container: ASP.NET Core .NET 10 — ADR-002, 015]</i><br/>REST /api/v1, phân quyền, nghiệp vụ Onboarding,<br/>Ticket M3, job nền (nhắc, leo thang, OCR, outbox)"]
        database[("PostgreSQL<br/><i>[Container: PostgreSQL 18.7 — ADR-004]</i><br/>schema hrm")]
        cache[("Redis<br/><i>[Container: Redis 8.10.3 — ADR-015]</i><br/>cache, khoá phân tán của job")]
        files[("Kho tệp<br/><i>[Container: S3-compatible, mã hoá — ADR-008]</i><br/>ảnh giấy tờ, tài liệu")]
    end

    idp["IdP công ty (OIDC)"]
    mail["Email / Teams"]
    ai["OCR / AI"]

    staff --> spa
    nh --> spa
    spa -- "REST / HTTPS / JSON, Bearer JWT" --> api
    spa -- "OIDC Authorization Code + PKCE" --> idp
    api -- "EF Core / Npgsql" --> database
    api -- "RESP" --> cache
    api -- "HTTPS, URL ký ngắn hạn" --> files
    api -- "SMTP / Graph (outbox)" --> mail
    api -- "HTTPS qua AI Gateway (che dữ liệu)" --> ai

    style spa fill:#1168bd,color:#fff
    style api fill:#1168bd,color:#fff
    style database fill:#1168bd,color:#fff
    style cache fill:#1168bd,color:#fff
    style files fill:#1168bd,color:#fff
    style idp fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style ai fill:#999,color:#fff
```

## Responsibilities

| Container | Technology | Responsibility | Code | Status |
|---|---|---|---|---|
| React SPA | React 19, TypeScript, Vite, Tailwind v4, shadcn, React Router 7, TanStack Query (ADR-001) | Giao diện theo vai trò, design system HRM; gọi API theo `operationId`; chỉ ẩn/hiện, không quyết định quyền, không tính hạn | `hrm/src/hrm-web` | PROTOTYPE ONLY (dữ liệu mẫu) |
| hrm-api | ASP.NET Core .NET 10, MediatR, FluentValidation, EF Core (ADR-002, 013, 014) | Endpoint OpenAPI, xác thực, phân quyền vai trò + phạm vi, nghiệp vụ, tính `dueAt`/`timeStatus`, audit; phục vụ SPA tĩnh; chạy job nền | `hrm/src/HRM.Api` + module `HRM.Onboarding`, `HRM.TicketManagement` | NOT STARTED (khung solution có sẵn) |
| Job nền (trong hrm-api) | `BackgroundService` (ADR-015) | Nhắc 24/48 giờ, leo thang, hạn chấp nhận ticket, OCR nền, gửi email từ outbox | `HRM.Infrastructure/BackgroundJobs` | NOT STARTED |
| PostgreSQL | PostgreSQL 18.7 (ADR-004) | Process, chặng, hồ sơ, ticket, Sổ cấp phát, audit | Migration `HRM.Infrastructure/Persistence/Migrations` | Schema design only |
| Redis | Redis 8.10.3 | Cache tra cứu (lịch làm việc, danh mục), khoá phân tán job | `HRM.AppHost` | Hạ tầng dev có sẵn |
| Kho tệp | Thư mục cục bộ (dev), S3-compatible (production) qua `IFileStorage` | Ảnh giấy tờ, tài liệu import/export | `HRM.Infrastructure/Files` | NOT STARTED |

## Architecture Rules

- Chỉ `hrm-api` truy cập PostgreSQL, Redis, kho tệp; SPA không giữ quy tắc nghiệp vụ.
- `hrm-api` là ranh giới tin cậy: phân quyền vai trò + phạm vi kiểm ở pipeline cho mọi operation (ADR-014, 016).
- Gọi OCR/AI chỉ qua AI Gateway trong backend, sau khi che dữ liệu nhạy cảm (NFR-AI-02).
- Job nền không tự gửi thư chưa được người bấm gửi (BR-ONB-10); chỉ gửi nhắc hệ thống đã cấu hình.
- Tệp tải qua URL ký ngắn hạn; mỗi lượt xem ảnh giấy tờ ghi log (NFR-SEC-03).

## Current State

- `hrm/src/hrm-web`: React chạy dữ liệu mẫu cho mọi màn ver-2.
- `hrm/src/HRM.slnx`: khung solution .NET 10, `HRM.AppHost` (Aspire) dựng PostgreSQL 18.7 và Redis 8.10.3; `HRM.Api` mới có endpoint mẫu. Chưa có entity, migration, endpoint nghiệp vụ.

**Next:** [C3 — Component](03-component.md).
