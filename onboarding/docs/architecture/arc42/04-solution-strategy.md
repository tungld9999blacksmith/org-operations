# 4. Solution Strategy

## 4.1 Strategy in One Sentence

Một backend ASP.NET Core dạng modular monolith là ranh giới tin cậy duy nhất: nó phân quyền theo vai trò và phạm vi, tính hạn và trạng thái thời gian, điều phối ticket qua nền tảng M3, và chỉ dùng AI qua một gateway che dữ liệu; frontend chỉ hiển thị.

## 4.2 Goal-to-Solution Mapping

| Goal | Strategy |
|---|---|
| QG-1 Đúng hạn | Component Due & Time Status duy nhất; lưu `dueAt` khi lập/đổi D0, tính `timeStatus` theo đồng hồ máy chủ; Worker chạy nhắc có lưu trạng thái (ADR-006) |
| QG-2 Bảo mật | Chính sách phân quyền ở API (vai trò + phạm vi); tài khoản tạm cho người mới; mã hoá tệp; log mỗi lượt xem ảnh |
| QG-3 Truy vết | Audit log chỉ thêm cho mọi lệnh ghi; tài liệu export ghi người tạo, cờ AI |
| QG-4 AI an toàn | AI Gateway: che dữ liệu, lưu gợi ý, chỉ ghi dữ liệu khi người Áp dụng; fallback nhập tay (ADR-007) |
| QG-5 Dễ dùng | Một app shell, màn theo vai trò; design system `hrm-`; cổng người mới responsive |
| G1, G7 | Ticket có hạn chấp nhận, nhắc, leo thang; bảng sẵn sàng D-1 |
| G8 | Process nhiều người, sinh chặng từ mẫu, biến thể theo người |

## 4.3 Dependency Direction

```mermaid
flowchart LR
    ui["Web Frontend<br/><i>Presentation</i>"]
    api["HTTP API<br/><i>Transport</i>"]
    access["Identity & Access<br/><i>Security policy</i>"]
    domain["Onboarding, Ticket M3,<br/>Due & Time Status<br/><i>Business rules</i>"]
    persistence["Persistence<br/><i>Repository / transaction</i>"]
    db[("Database")]
    ui --> api --> access --> domain --> persistence --> db
    style domain fill:#1168bd,color:#fff
```

Frontend không giữ quy tắc nghiệp vụ hay tính hạn; HTTP API không truy vấn database trực tiếp; component nghiệp vụ không biết HTTP; Persistence không chứa quy tắc.

## 4.4 Technology Decisions

| Lớp | Công nghệ | ADR |
|---|---|---|
| Frontend | React 19, TypeScript, Vite, Tailwind v4, shadcn, React Router 7, TanStack Query | ADR-001 |
| API | ASP.NET Core .NET 10, controller, `ProblemDetails`, OpenAPI | ADR-002, 003 |
| Ứng dụng | MediatR 15 (request theo `operationId`), FluentValidation 12 | ADR-014 |
| Dữ liệu | PostgreSQL 18.7, EF Core 10 + Npgsql, migration có phiên bản | ADR-004, 013 |
| Cache, khoá | Redis 8.10.3 | ADR-015 |
| Job nền | `BackgroundService` trong `hrm-api` | ADR-015 |
| Xác thực | OIDC + JWT bearer; tài khoản tạm cho người mới | ADR-016 |
| Kiểm thử | xUnit, Testcontainers, NetArchTest, Vitest, Playwright | ADR-017 |
| Dev, triển khai | .NET Aspire (dev), Docker Compose (production) | ADR-015 |

Ticket qua M3 (ADR-005); trạng thái thời gian tính ở backend (ADR-006); AI Gateway (ADR-007); object storage mã hoá (ADR-008). Xem [09-architecture-decisions.md](09-architecture-decisions.md).

## 4.5 Chiến lược cho một người phát triển

- **Ít đơn vị triển khai:** một container `hrm-api` gồm API, SPA tĩnh và job nền (ADR-015).
- **Hợp đồng sinh mã:** kiểu TypeScript sinh từ `openapi.yaml`; tên request MediatR trùng `operationId` (ADR-014).
- **Engine dùng chung:** Onboarding làm trước; Offboarding dùng lại engine process, màn soạn, màn theo dõi (ADR-009), chỉ thêm cấu hình mốc LWD.
- **Tự động hoá kiểm tra:** test tích hợp với PostgreSQL thật, architecture test, CI trên mỗi push (ADR-017).
- **Làm theo lát dọc:** mỗi sprint xong trọn một nhóm story từ DB → API → UI, xem [09-step-7-readiness](../../09-step-7-readiness.md).
