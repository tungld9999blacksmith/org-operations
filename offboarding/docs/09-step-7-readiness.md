# Step 7 Readiness — API Implementation and Unit Tests

> Design status: READY AS TARGET SPECIFICATION cho phạm vi P1 (Must); P2/P3 còn quyết định mở
>
> Implementation status: NOT STARTED (backend) · PROTOTYPE ONLY (React dữ liệu mẫu, `hrm/src/hrm-web`)

Bước 1–6 của HRM · Offboarding đã có tài liệu mục tiêu. Ngày 22/11/2026 chốt stack ASP.NET Core API (.NET 10) + React, PostgreSQL 18.7, một người phát triển. Chưa có mã backend nghiệp vụ, chưa có test chạy; mọi mã kiểm chứng trong [traceability](traceability/master-traceability.md) là PLANNED.

Kế hoạch sprint dùng chung cho cả hai module (một người làm tuần tự); Offboarding bắt đầu từ S5 sau khi engine dùng chung đã chạy ở Onboarding.

## Sources of truth

Use this precedence when documents appear ambiguous:

1. Accepted ADRs ([arc42 mục 9](architecture/arc42/09-architecture-decisions.md)).
2. Explicit business requirements and acceptance criteria ([business rules](requirements/business-rules.md), [06-acceptance-criteria](06-acceptance-criteria.md)).
3. Approved target architecture ([C4](architecture/c4/README.md), [arc42](architecture/arc42/README.md)).
4. API and database contracts ([openapi.yaml](api/openapi.yaml), [05-data-model](05-data-model.md), [DATABASE](DATABASE.md)).
5. C4, UML, sequence, folder, and supporting documents ([UML](architecture/uml/README.md), [07-folder-structure](07-folder-structure.md)).

If implementation exposes a conflict between sources, update the design and API contract together before coding around it.

## Implementation increments

Một người, sprint 2 tuần, mỗi sprint xong một lát dọc DB → API → React chạy được (ADR-015, 017).

| Sprint (2 tuần) | Increment | Scope | Exit condition |
|---|---|---|---|
| S1 | I1 Foundation | Khung đã dựng 22/11 (`Host/`, `Shared/`, `Platform/`, `Modules/`, `Tests/` — xem [src/README](../../src/README.md)); bổ sung pipeline MediatR, xác thực, outbox, khoá Redis; `HrmDbContext` + migration đầu (`shared_*`, `sys_user_role`); pipeline Authorization / Validation / Transaction; `ProblemDetails`; `AuditInterceptor`; `IClock`, `IWorkingCalendar`, `DueDateCalculator`, `TimeStatusCalculator`; OIDC + IdP giả lập; SPA `services/` (http, auth, `api-types.ts` sinh từ OpenAPI); CI; architecture test; xoá `/weatherforecast` | `listTemplates` trả 200/401/403 đúng; unit test tính hạn, `timeStatus` xanh; CI xanh |
| S2 | I2 Onboarding process | US-ONB-01, 18, 20, 27, 29, 34; một phần 41 (`timeStatus` trong phản hồi) | `createProcess` → sửa chặng → `publishProcess` chạy từ màn P-ONB-02/03 với API thật; integration test 200/400/403/404/409/422 |
| S3 | I3 Assignment + ticket M3 | US-ONB-21, 22, 23, 24, 25, 02, 03 | Chỉ định → tạo ticket → nhận/từ chối/phân công → hoàn thành có mã tài sản → Sổ cấp phát; P-ONB-09/10 dùng API |
| S4 | I4 Theo dõi, nhắc, thư | US-ONB-04, 15, 41, 31, 10, 28, 33 | Bảng sẵn sàng D-1, job nhắc/leo thang không gửi trùng sau restart, thư gửi qua outbox, trợ lý checklist (Gợi ý của AI) |
| S5 | I5 Offboarding hồ sơ + thu hồi | US-OFB-14, 03, 15, 16, 21, 22, 06, 07, 25, 10 | Tạo hồ sơ từ Sổ cấp phát, đổi LWD tính lại hạn và giờ khoá, cảnh báo sau LWD |
| S6 | I6 Bàn giao, clearance, đóng | US-OFB-18, 05, 19, 08, 20, 23, 24, 04 | Bàn giao có xác nhận, clearance không mặc định "không tồn", đóng / đóng có tồn đọng; Privacy Filter có test theo vai trò |
| S7 | I7 Cổng người mới + giấy tờ (P2) | US-ONB-05, 06, 07, 08, 09, 17, 19, 26 | Đồng ý → tải → OCR nền → HR Admin xác nhận; cần chốt Q-04, Q-06, Q-14, Q-15 (ADR-008 đã chấp nhận) |
| S8 | I8 Đơn nghỉ, quyết toán, giấy tờ | US-OFB-01, 02, 13, 09, 11 | LWD sớm nhất, duyệt, rút đơn; đầu vào quyết toán có nguồn, xuất file; cần chốt D-OFB-03, 05 |
| S9+ | P3 và quyết định chờ | US-ONB-11…14, 16, 30, 40; US-OFB-12, 17, 26…31 | Theo thứ tự ưu tiên khi các quyết định D-OFB-*, Q-27 được chốt |

## Required Application unit-test matrix

| Module | Minimum cases |
|---|---|
| `NoticePeriodCalculator` | HĐ không xác định thời hạn 45 ngày; 12–36 tháng 30 ngày; dưới 12 tháng 3 ngày làm việc; thử việc 0 ngày |
| `PaymentDueCalculator` | LWD + 14 ngày làm việc qua ngày lễ; cảnh báo khi còn 3 ngày |
| `OffboardingProcess.ChangeLastWorkingDay` | dời hạn, giờ khoá, hạn thanh toán; LWD sớm hơn LWD sớm nhất không có thoả thuận → 422; có thoả thuận → OK |
| `OffboardingProcess.Close` | đủ điều kiện → CLOSED; thiếu không có người theo dõi → 422; thiếu có người theo dõi + ghi chú → CLOSED_WITH_OUTSTANDING |
| `HandoverItem` | Confirm / Question / Return từ SENT; Return thiếu lý do; người không phải receiver → 403; ConfirmHandoverComplete khi còn hạng mục chưa ACCEPTED |
| `Clearance` | NONE; OUTSTANDING thiếu căn cứ → 422; quá hạn không tự đặt NONE |
| `ReturnItem`, `AccessRevocation` | ghi tình trạng; cập nhật Sổ cấp phát; khoá sau LWD sinh cảnh báo |
| `PrivacyBehavior` | mỗi vai trò × mỗi DTO `[Sensitive]`: trường bị bỏ đúng; kênh nội bộ ẩn với người nghỉ, người nhận |
| Handlers (integration) | mỗi operation P1: thành công; 400; 401; 403; 404; 409; 422 nếu có BR; audit |

## Integration tests

- Authorization: mỗi operation × mỗi vai trò trong `x-roles` (được phép) và một vai trò ngoài danh sách (403); phạm vi dữ liệu (Own/Team/Dept/All).
- Database: chạy trên PostgreSQL 18.7 thật (Testcontainers); ràng buộc duy nhất (một hồ sơ mở / người), `CHECK` enum, khoá ngoại, `version`.
- File / import fixture: ảnh giấy tờ mẫu đã ẩn danh, tệp Excel nhập người mới, tệp quyết toán xuất ra.
- Error contract: mọi lỗi trả `application/problem+json` có `errorCode`, `traceId`; 422 có `violations[]` chứa mã BR.
- Job nền: chạy job với `IClock` giả; restart giữa chừng không gửi trùng (NFR-AVAIL-02).

## Definition of Done for each endpoint

- Endpoint and DTO match the API contract without undocumented fields (test so phản hồi với schema OpenAPI).
- Handler contains validation and authorization through the pipeline; the controller contains no business logic or SQL.
- Repository access is parameterized (EF Core) and honors `CancellationToken`.
- Successful and failure paths have automated tests (unit + integration Testcontainers).
- Logs contain a `traceId` but no secrets or sensitive data (số CCCD, tài khoản, nội dung bàn giao).
- The endpoint is exercised from the React page that owns it (`features/<x>/api`), không còn dùng store mock cho màn đó.
- `openapi.yaml`, traceability và trạng thái trong tài liệu được cập nhật trong cùng commit.

## Step 1–6 completion index

| Step | Completed design artifacts |
|---|---|
| 1 | [01-scope](01-scope.md), [02-features](02-features.md), [03-use-cases](03-use-cases.md), [08-invest-requirements](08-invest-requirements.md), [06-acceptance-criteria](06-acceptance-criteria.md), [requirements](requirements/business-rules.md) |
| 2 | [04-information-architecture](04-information-architecture.md) (màn, luồng, trạng thái UI, bản React) |
| 3 | [C4 C1–C4](architecture/c4/README.md), [arc42](architecture/arc42/README.md) |
| 4 | [05-data-model](05-data-model.md), [DATABASE](DATABASE.md), [openapi.yaml](api/openapi.yaml) |
| 5 | [07-folder-structure](07-folder-structure.md) |
| 6 | [UML class, sequence, API traceability](architecture/uml/README.md), [C4 Level 4](architecture/c4/04-code.md), [master traceability](traceability/master-traceability.md) |
| Specs | [specs/](specs/README.md) cho feature của sprint gần nhất |

## Finalized V1 architecture decisions

- Frontend: React 19 + TypeScript + Vite, `hrm/src/hrm-web` (ADR-001).
- Backend: ASP.NET Core .NET 10, modular monolith `HRM.slnx` (ADR-002).
- API: REST + OpenAPI contract-first, Problem Details (ADR-003).
- Database: PostgreSQL 18.7, EF Core 10 + Npgsql, một `HrmDbContext` (ADR-004, 013).
- Ứng dụng: MediatR theo `operationId` + FluentValidation (ADR-014).
- Triển khai: một container `hrm-api` (API + SPA + job nền), Aspire cho dev, Docker Compose cho production (ADR-015).
- Kiểm thử: xUnit, Testcontainers, NetArchTest, Vitest, Playwright (ADR-017).
- Ticket qua M3, hạn tính ở backend, AI Gateway (ADR-005, 006, 007).

## Open operational decisions

- IdP cho SSO (ADR-016) — cần trước S1 kết thúc; tạm dùng IdP giả lập.
- Vùng AWS S3 production và nơi xử lý OCR/AI (Q-15) — cần trước S7. Kho tệp đã chốt: MinIO local, AWS S3 production (ADR-008).
- Chat trợ lý (Q-27) — ảnh hưởng US-ONB-30, 32; US-OFB-17, 31.
- Ngưỡng Sắp đến hạn, ngưỡng OCR (Q-06) — đang dùng giá trị đề xuất, cấu hình được.
- Nơi đặt máy chủ, RPO/RTO — cần trước khi triển khai thật.
- D-OFB-01…07 — ảnh hưởng S6, S8 (xem [01-scope](01-scope.md)).
- Kênh Payroll (D-OFB-05, ADR-011) — cần trước S8.
