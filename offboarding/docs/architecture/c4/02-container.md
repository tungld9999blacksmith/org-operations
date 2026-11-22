# C2 — Container

> **Purpose:** show the runtime units of HRM · Offboarding and how they communicate.
>
> Design status: TARGET V1 (stack chốt 22/11/2026) · Implementation status: PROTOTYPE ONLY (React dữ liệu mẫu; backend mới có khung solution)

Dùng chung container với Onboarding ([C2 Onboarding](../../../../onboarding/docs/architecture/c4/02-container.md)); thêm kênh xuất file quyết toán tới Payroll.

```mermaid
flowchart TB
    staff(["HR, quản lý, C&B, Kế toán, IT, Hành chính"])
    leaver(["Người nghỉ"])
    recv(["Người nhận bàn giao"])

    subgraph platform["HRM [Software System Boundary]"]
        direction TB
        spa["React SPA<br/><i>[Container: React 19, TypeScript, Vite — ADR-001]</i><br/>App shell, cổng nghỉ việc, nhận bàn giao, tiến độ chung"]
        api["hrm-api<br/><i>[Container: ASP.NET Core .NET 10 — ADR-002, 015]</i><br/>REST /api/v1, phân quyền, lọc riêng tư, LWD,<br/>job nền: nhắc, cảnh báo sau LWD, hạn thanh toán, xuất quyết toán"]
        database[("PostgreSQL<br/><i>[Container: PostgreSQL 18.7 — ADR-004]</i><br/>schema hrm")]
        cache[("Redis<br/><i>[Container: Redis 8.10.3]</i>")]
        files[("Kho tệp<br/><i>[Container: S3-compatible, mã hoá]</i>")]
    end

    idp["IdP công ty (OIDC)"]
    mail["Email / Teams"]
    payroll["Payroll"]
    ai["OCR / AI"]

    staff --> spa
    leaver --> spa
    recv --> spa
    spa -- "REST / HTTPS / JSON, Bearer JWT" --> api
    spa -- "OIDC" --> idp
    api -- "EF Core / Npgsql" --> database
    api -- "RESP" --> cache
    api -- "HTTPS, URL ký ngắn hạn" --> files
    api -- "SMTP / Graph" --> mail
    api -- "file SFTP (V1) · API (D-OFB-05)" --> payroll
    api -- "HTTPS qua AI Gateway" --> ai

    style spa fill:#1168bd,color:#fff
    style api fill:#1168bd,color:#fff
    style database fill:#1168bd,color:#fff
    style cache fill:#1168bd,color:#fff
    style files fill:#1168bd,color:#fff
    style idp fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style payroll fill:#999,color:#fff
    style ai fill:#999,color:#fff
```

## Responsibilities

| Container | Technology | Responsibility | Code | Status |
|---|---|---|---|---|
| React SPA | React 19 (ADR-001) | Màn theo vai trò; không quyết định quyền, không tính hạn | `hrm/src/hrm-web/src/features/offboarding` | PROTOTYPE ONLY |
| hrm-api | ASP.NET Core .NET 10 (ADR-002, 015) | Endpoint, phân quyền, Privacy Filter, LWD, `timeStatus`, audit; job nền | `HRM.Api` + module `HRM.Offboarding` | NOT STARTED |
| PostgreSQL | 18.7 (ADR-004) | Đơn, hồ sơ, bàn giao, thu hồi, clearance, quyết toán, audit | Migration chung `HRM.Infrastructure` | Schema design only |
| Redis | 8.10.3 | Cache, khoá job cảnh báo sau LWD | `HRM.AppHost` | Hạ tầng dev có sẵn |
| Kho tệp | S3-compatible (ADR-008) | Giấy tờ, bản đã ký, bằng chứng trả tài sản | `HRM.Infrastructure/Files` | NOT STARTED |

## Architecture Rules

- Chỉ `hrm-api` truy cập PostgreSQL, Redis, kho tệp.
- Backend lọc công nợ, quyết toán, exit interview theo vai trò trước khi trả dữ liệu, kể cả tin nhắn, thông báo (ADR-010).
- Số quyết toán do backend tính; AI chỉ giải thích (BR-OFB-13).
- Job nền chỉ gửi nhắc, cảnh báo đã cấu hình; thư nghiệp vụ chỉ gửi khi người bấm gửi.

## Current State

React chạy dữ liệu mẫu cho màn danh sách, soạn hồ sơ, cổng người nghỉ, nhận bàn giao, tiến độ chung. Backend chưa có phần Offboarding.

**Next:** [C3 — Component](03-component.md).
