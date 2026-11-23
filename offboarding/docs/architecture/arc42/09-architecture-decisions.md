# 9. Architecture Decisions

ADR dùng chung cho cụm HRM định nghĩa ở [Onboarding arc42 mục 9](../../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md):

| ADR | Quyết định | Status |
|---|---|---|
| ADR-001 | Frontend React 19 + TypeScript + Vite (`hrm/src/hrm-web`) | Accepted |
| ADR-002 | Backend ASP.NET Core (.NET 10), modular monolith | Accepted |
| ADR-003 | REST + OpenAPI contract-first, Problem Details | Accepted |
| ADR-004 | PostgreSQL 18.7, schema `hrm` | Accepted |
| ADR-005 | Ticket thực hiện qua nền tảng M3 | Accepted |
| ADR-006 | Hạn và trạng thái thời gian tính ở backend | Accepted |
| ADR-007 | AI Gateway | Accepted |
| ADR-008 | Object storage mã hoá: MinIO local, AWS S3 production | Accepted |
| ADR-013 | EF Core 10 + Npgsql, một `HrmDbContext` | Accepted |
| ADR-014 | MediatR + FluentValidation theo `operationId` | Accepted |
| ADR-015 | Một container `hrm-api` (API + SPA + job nền) | Accepted |
| ADR-016 | OIDC, phân quyền trong HRM, tài khoản tạm | Proposed |
| ADR-017 | Chiến lược kiểm thử cho một người | Accepted |
| ADR-018 | Tổ chức mã: modular monolith + clean architecture + vertical slice (theo Strata) | Accepted |
| ADR-019 | Nền tảng AI: M.E.AI, Semantic Kernel, ChromaDB (dev) / Qdrant (staging, prod), MCP, A2A | Accepted |
| ADR-020 | Quan sát: OpenTelemetry; Aspire dashboard + Loki, Tempo, Prometheus, Grafana + Langfuse | Accepted |
| ADR-021 | Redis: khoá job, cache model, cache đọc | Accepted |
| ADR-022 | Kênh Teams cho ticket: Chat Bot, Tab, Adaptive Card, Message Extension | Accepted |

Dưới đây là quyết định riêng của Offboarding (ADR-009…012).

## ADR-009 Dùng chung engine process và Sổ cấp phát với Onboarding

| | |
|---|---|
| **Context** | Prototype offboarding dựng trên cùng engine với onboarding v2 (checklist, stepper, kết quả cần đạt, ticket). Danh sách thu hồi phải lấy từ thứ đã cấp khi onboarding. |
| **Decision** | Engine process (chặng, kết quả, việc chuẩn bị, chỉ định) là thư viện dùng chung; Onboarding và Offboarding có bảng riêng (`onb_*`, `ofb_*`) nhưng cùng mô hình. Sổ cấp phát là bảng dùng chung. |
| **Status** | Accepted |
| **Consequences** | Sửa engine ảnh hưởng cả hai module; cần test hồi quy chung. |
| **Alternatives** | Một bảng process chung có cột `kind` — gọn hơn nhưng trộn quy tắc LWD và D0. |

## ADR-010 Privacy Filter tập trung

| | |
|---|---|
| **Context** | Màn tiến độ chung, tin nhắn, thông báo trộn dữ liệu nhiều bên; BR-OFB-16, NFR-SEC-02. |
| **Decision** | Một component lọc phản hồi theo vai trò trước khi trả cho mọi endpoint đọc dữ liệu nhiều bên. |
| **Status** | Accepted |
| **Consequences** | Endpoint mới phải đăng ký qua filter; test theo vai trò bắt buộc. |
| **Alternatives** | Lọc trong từng endpoint — dễ sót. |

## ADR-011 Tích hợp Payroll

| | |
|---|---|
| **Context** | NFR-INT-01: V1 xuất đầu vào quyết toán bằng file. D-OFB-05: đề xuất form chính sách và gọi Payroll API bên ngoài. |
| **Decision** | V1 xuất file qua Worker; thiết kế interface `IPayrollExport` để thay bằng API khi chốt. |
| **Status** | Proposed — chờ D-OFB-05 |
| **Consequences** | Nếu chốt API ở V1, cần hợp đồng API của Payroll, cấp duyệt, xử lý lỗi gửi lại. |
| **Alternatives** | Gọi API ngay ở V1 — phụ thuộc hệ thống chưa xác định. |

## ADR-012 Lưu nội dung bàn giao

| | |
|---|---|
| **Context** | D-OFB-04: nội dung dự án là mật với người ngoài dự án; HRM chỉ nên ghi kết quả. |
| **Decision** | Chưa chốt. Phương án A: lưu tiêu đề, mô tả, link (như prototype). Phương án B: chỉ lưu mã hạng mục, trạng thái xác nhận, người, thời điểm. |
| **Status** | Proposed — OPEN |
| **Consequences** | B bỏ gợi ý từ Jira/Teams/Outlook và AI tóm tắt nội dung bàn giao; schema `ofb_handover_item` giữ cột tuỳ chọn tới khi chốt. |
| **Alternatives** | Lưu mã hoá nội dung, chỉ người nhận giải mã — phức tạp. |

## Decisions deferred

| Topic | Why deferred | Needed before |
|---|---|---|
| D-OFB-01 Quản lý tạo đề xuất nghỉ | Chờ HR | US-OFB-26 |
| D-OFB-03 Bản cứng có chữ ký | Chờ danh sách giấy tờ | US-OFB-27 |
| D-OFB-04 Nội dung bàn giao (ADR-012) | Chờ HR, Bảo mật | US-OFB-05, 18 |
| D-OFB-05 Payroll API (ADR-011) | Chờ hệ thống Payroll | US-OFB-09 phần xuất |
| D-OFB-06 Bằng chứng hai bên | Chờ HR | US-OFB-25 |
| D-OFB-07 Trợ lý việc tiếp theo | Q-27 | US-OFB-31 |
| Truy cập sau LWD | NFR-SEC-06 | Phát hành cổng nghỉ việc |
