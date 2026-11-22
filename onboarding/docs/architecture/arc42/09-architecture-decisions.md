# 9. Architecture Decisions

ADR dùng chung cho cụm HRM (Onboarding, Offboarding). Bộ Offboarding tham chiếu cùng số. Stack chốt ngày 22/11/2026: ASP.NET Core API + React, một người phát triển (ADR-001, 002, 004, 013–017).

## ADR-001 Frontend React SPA

| | |
|---|---|
| **Context** | Cần frontend cho app shell theo vai trò, cổng người mới, cổng người nghỉ. Prototype ver-2 đã chuyển sang React trong `hrm/src/hrm-web` (22/11/2026). Một người phát triển toàn bộ. |
| **Decision** | React 19 + TypeScript + Vite, SPA ở `hrm/src/hrm-web`. UI: Tailwind v4, shadcn (base-nova, `@base-ui/react`), `lucide-react`. Routing: React Router 7. Dữ liệu server: TanStack Query; kiểu request/response sinh từ `openapi.yaml`. Bản build tĩnh được HRM.Api phục vụ (ADR-015). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | `HRM.Web` (Blazor) không phải frontend của Onboarding/Offboarding. Quy tắc nghiệp vụ, quyền, hạn vẫn ở backend; SPA chỉ ẩn/hiện. Store mock hiện tại (`src/lib/store.ts`) được thay bằng query/mutation theo `operationId`. |
| **Alternatives** | Blazor: một ngôn ngữ C#, nhưng phải dựng lại toàn bộ prototype. Angular: hệ sinh thái lớn, không có lợi thế khi đã có bản React. |

## ADR-002 Backend ASP.NET Core, modular monolith

| | |
|---|---|
| **Context** | Stack đã chốt: ASP.NET Core API + React (22/11/2026). Onboarding, Offboarding, Ticket M3, Thanh tra M4 dùng chung người dùng, ticket, Sổ cấp phát, audit. |
| **Decision** | Một backend ASP.NET Core (.NET 10) trong `hrm/src/HRM.slnx`, chia module theo nghiệp vụ: `HRM.Onboarding`, `HRM.Offboarding`, `HRM.TicketManagement` (M3); phần dùng chung ở `HRM.SharedKernel`, `HRM.Domain`, `HRM.Application`, `HRM.Infrastructure`; `HRM.Api` là host. Chung một database schema `hrm`. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Giao dịch xuyên module đơn giản (phát hành + ticket); cần kỷ luật ranh giới module. |
| **Alternatives** | Microservice từng module — phức tạp vận hành, giao dịch phân tán, chưa cần ở V1. |

## ADR-003 REST + OpenAPI contract-first, Problem Details

| | |
|---|---|
| **Context** | Frontend chưa chốt; cần hợp đồng ổn định. |
| **Decision** | REST/JSON, OpenAPI 3.0 là nguồn sự thật; lỗi RFC 7807; `operationId` ổn định; `x-roles` cho phân quyền. |
| **Status** | Accepted |
| **Consequences** | Sinh kiểu TypeScript cho React (`openapi-typescript`) từ `openapi.yaml`; lint OpenAPI trong CI; test hợp đồng so phản hồi với schema. |
| **Alternatives** | GraphQL — chưa cần. |

## ADR-004 PostgreSQL

| | |
|---|---|
| **Context** | Dữ liệu quan hệ chặt (process → chặng → kết quả → người); cần transaction, ràng buộc duy nhất. Hạ tầng dự án đã dựng PostgreSQL 18.7 trong `HRM.AppHost` và `docker-compose.yml`. |
| **Decision** | PostgreSQL 18.7, database `hrm`, schema `hrm`. Truy cập qua EF Core (ADR-013). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Dùng kiểu `timestamptz` cho mọi thời điểm (UTC), `date` cho D0/LWD, `jsonb` cho payload audit và gợi ý AI; enum lưu dạng `text` có `CHECK`. Index một phần `WHERE completed_at IS NULL` cho truy vấn quá hạn. |
| **Alternatives** | SQL Server — hợp hệ .NET nhưng khác hạ tầng đã dựng, tốn license. |

## ADR-005 Ticket thực hiện dùng nền tảng ticket M3

| | |
|---|---|
| **Context** | Ticket phê duyệt và ticket thực hiện cùng cơ chế nhận, chuyển, hạn, thông báo, Teams. |
| **Decision** | Onboarding/Offboarding tạo ticket thực hiện trên M3; module chỉ giữ liên kết chặng ↔ ticket và kết quả cần đạt. |
| **Status** | Accepted |
| **Consequences** | Phụ thuộc lịch phát triển M3; cần loại ticket "thực hiện" (chưa có trong prototype M3). |
| **Alternatives** | Ticket riêng cho onboarding — trùng chức năng. |

## ADR-006 Hạn và trạng thái thời gian tính ở backend

| | |
|---|---|
| **Context** | Yêu cầu 18/11: hệ thống tự kiểm tra theo thời gian, hiển thị quá hạn ở từng bước. AI-2: số do code tính. |
| **Decision** | Lưu `dueAt` (UTC) cho chặng, kết quả, việc chuẩn bị, ticket; tính `timeStatus` khi đọc; Worker quét để nhắc; ngưỡng và lịch làm việc cấu hình. |
| **Status** | Accepted (ngưỡng OPEN) |
| **Consequences** | Không có cột trạng thái bị lệch; truy vấn "quá hạn" dựa trên `dueAt` có index. |
| **Alternatives** | Lưu cột trạng thái cập nhật bằng job — dễ lệch khi job trễ. |

## ADR-007 AI Gateway

| | |
|---|---|
| **Context** | AI-1…AI-5, NFR-AI-01, 02, 05, 06. |
| **Decision** | Mọi gọi OCR/AI qua một component: che dữ liệu, log, lưu gợi ý chờ Áp dụng, timeout có fallback. |
| **Status** | Accepted |
| **Consequences** | Đổi nhà cung cấp AI không ảnh hưởng module; nơi xử lý dữ liệu chờ Q-15. |
| **Alternatives** | Gọi trực tiếp từ từng module — khó kiểm soát. |

## ADR-008 Lưu tệp trên object storage mã hoá

| | |
|---|---|
| **Context** | Ảnh giấy tờ, tài liệu lớn; NFR-SEC-01, 03. |
| **Decision** | Object storage mã hoá; database chỉ giữ metadata (`shared_file_object`); tải qua URL ký ngắn hạn do backend cấp. Truy cập qua `IFileStorage`: dev dùng thư mục cục bộ, production dùng kho tương thích S3 (MinIO tự host hoặc dịch vụ cloud). |
| **Status** | Proposed — nhà cung cấp, vùng lưu OPEN |
| **Consequences** | Cần chọn nhà cung cấp/vùng lưu. |
| **Alternatives** | Lưu BLOB trong database — nặng backup. |

## ADR-013 EF Core 10 + Npgsql, một DbContext

| | |
|---|---|
| **Context** | Một người phát triển; cần migration có phiên bản, LINQ an toàn tham số, ít mã lặp. `HRM.Api` đã tham chiếu `Aspire.Npgsql`. |
| **Decision** | EF Core 10 với provider Npgsql. Một `HrmDbContext` ở `HRM.Infrastructure`; mỗi module đăng ký cấu hình entity của mình (`IEntityTypeConfiguration`) bằng quét assembly. Migration nằm ở `HRM.Infrastructure/Persistence/Migrations`, chạy bằng job riêng trước khi app khởi động. Tên bảng, cột `snake_case` (`UseSnakeCaseNamingConvention`). Khoá chính `bigint` identity (khớp `int64` của API). Đồng thời lạc quan bằng cột `version` (`[ConcurrencyCheck]`, tăng ở `SaveChanges`). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Module không truy cập `DbSet` của module khác; đọc chéo qua interface ứng dụng. Truy vấn đọc dùng `AsNoTracking` và projection thẳng sang DTO. |
| **Alternatives** | Dapper — nhanh nhưng phải tự viết mapping, migration. Mỗi module một DbContext — tách sạch hơn nhưng giao dịch phát hành + ticket phải phối hợp hai context. |

## ADR-014 Mẫu ứng dụng: MediatR + FluentValidation theo operationId

| | |
|---|---|
| **Context** | API có 61 operation (Onboarding) và 53 (Offboarding). `HRM.Application` đã tham chiếu MediatR 15 và FluentValidation 12. |
| **Decision** | Mỗi `operationId` là một request MediatR (`Command` ghi, `Query` đọc) với một handler. Pipeline chung theo thứ tự: Logging → Authorization (vai trò + phạm vi, ADR-016) → Validation (FluentValidation) → Transaction + Outbox (chỉ cho Command). Controller chỉ map DTO ↔ request và trả `ProblemDetails`. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Tên lớp khớp hợp đồng (`PublishProcessCommand` ↔ `publishProcess`), dễ truy vết. Quy tắc nghiệp vụ nằm trong entity và policy, không nằm trong controller. |
| **Alternatives** | Service lớn theo module — ít file hơn nhưng handler dài, khó test riêng. |

## ADR-015 Một gói triển khai cho một người vận hành

| | |
|---|---|
| **Context** | Một người phát triển và vận hành. NFR-AVAIL-01 chỉ yêu cầu 99,5% trong giờ làm việc. `HRM.AppHost` (Aspire) đã có Postgres, Redis. |
| **Decision** | Một container `hrm-api` chứa: REST API, bản build tĩnh của SPA (phục vụ ở `/`, fallback về `index.html`), và các job nền chạy dạng `BackgroundService` (nhắc, leo thang, OCR nền, outbox email, cảnh báo sau LWD). Redis 8.10.3 dùng cho cache và khoá phân tán của job. Môi trường dev chạy bằng Aspire (`HRM.AppHost`: Postgres, Redis, API, Vite dev server có proxy `/api`). Production: Docker Compose trên một máy chủ Linux sau reverse proxy TLS. |
| **Status** | Accepted — 22/11/2026 (nơi đặt máy chủ: OPEN) |
| **Consequences** | Cùng origin nên không cần CORS. Job chạy trong cùng tiến trình: trạng thái nhắc lưu ở `shared_reminder_log` để không mất khi khởi động lại (NFR-AVAIL-02); khoá Redis chống chạy trùng khi sau này có nhiều instance. Khi tải tăng, tách job thành container `hrm-worker` dùng cùng mã (`HRM.Worker` host) mà không đổi kiến trúc. |
| **Alternatives** | Tách sẵn Web, API, Worker thành ba container — đúng sách hơn nhưng tăng việc vận hành cho một người. |

## ADR-016 Xác thực OIDC, phân quyền trong HRM

| | |
|---|---|
| **Context** | API khai báo `bearerAuth` (JWT). Nhân viên đăng nhập SSO công ty; người mới chưa có tài khoản công ty cần tài khoản tạm (NFR-SEC-04); người nghỉ có thể cần vào cổng sau LWD (NFR-SEC-06). |
| **Decision** | SPA đăng nhập bằng OIDC Authorization Code + PKCE với IdP công ty và gửi `Authorization: Bearer` cho API. Người mới, người nghỉ sau LWD dùng tài khoản tạm do HRM cấp (đăng nhập bằng mã một lần qua email cá nhân), token cùng định dạng, phạm vi `Own`. Vai trò và phạm vi (Own / Team / Dept / All) đọc từ bảng phân quyền của HRM theo `sub`, không lấy từ nhóm của IdP. |
| **Status** | Proposed — IdP cụ thể OPEN (đề xuất Microsoft Entra ID vì công ty dùng Teams/Outlook) |
| **Consequences** | Phân quyền kiểm ở pipeline Authorization (ADR-014) cho mọi operation theo `x-roles`, `x-scope` trong `openapi.yaml`. Dev dùng IdP giả lập (token ký bằng khoá dev) để làm việc không cần mạng công ty. |
| **Alternatives** | Cookie BFF — an toàn hơn cho token trên trình duyệt nhưng thêm lớp proxy; có thể chuyển sau vì SPA và API cùng origin. |

## ADR-017 Chiến lược kiểm thử cho một người

| | |
|---|---|
| **Context** | Không có tester riêng; cần tự tin khi sửa engine dùng chung (ADR-009). |
| **Decision** | Backend: xUnit; unit test cho entity, policy, tính hạn, `timeStatus`; integration test qua `WebApplicationFactory` + Testcontainers PostgreSQL cho mỗi operation P1 (thành công, 400, 403, 404, 409/422); architecture test (NetArchTest) cưỡng chế hướng phụ thuộc. Frontend: Vitest + Testing Library cho hook và component có logic; Playwright cho 3 luồng khói (soạn và phát hành process, back-office nhận ticket, cổng người nghỉ). CI chạy `dotnet test`, `npm run build`, `npm run lint` mỗi lần push. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Mã kiểm thử nằm ở `HRM.Tests` (chia thư mục theo module) và `hrm-web/src/**/*.test.tsx`. Mã test trong traceability ghi `PLANNED` tới khi có bằng chứng chạy. |
| **Alternatives** | Chỉ test thủ công — rủi ro hồi quy cao khi một người sửa engine dùng chung. |

## Decisions deferred

| Topic | Why deferred | Needed before |
|---|---|---|
| IdP cho SSO | ADR-016 | Sprint 1 (Foundation) |
| Kho tệp production | ADR-008 | Sprint 7 (giấy tờ) |
| Hosting, vùng lưu dữ liệu | Q-15, chính sách công ty | Bước 7 triển khai |
| Nguồn lịch rảnh | Q-28 | US-ONB-21 phần (b) |
| Chat trợ lý | Q-27 | Phát hành P2 |
