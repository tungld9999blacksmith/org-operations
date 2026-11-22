# 2. Architecture Constraints

Only constraints grounded in the repository or architecture baseline are included. Do not invent deadlines or budget. Team size được chủ dự án xác nhận ngày 22/11/2026.

## 2.1 Technical Constraints

| Constraint | Source | Type |
| ---------- | ------ | ---- |
| Frontend = **React 19 + TypeScript + Vite** (`hrm/src/hrm-web`) | ADR-001 | DECISION |
| Backend = **ASP.NET Core, .NET 10**, solution `hrm/src/HRM.slnx` | ADR-002 | DECISION |
| API = **REST, OpenAPI 3.0 contract-first, Problem Details** | ADR-003, [openapi.yaml](../../api/openapi.yaml) | DECISION |
| Database = **PostgreSQL 18.7**, schema `hrm`; EF Core 10 + Npgsql | ADR-004, ADR-013, `HRM.AppHost` | DECISION |
| Cache, khoá phân tán = **Redis 8.10.3** | ADR-015, `HRM.AppHost` | DECISION |
| Thư viện ứng dụng = **MediatR 15, FluentValidation 12** | ADR-014, `HRM.Application.csproj` | FACT |
| Dev chạy bằng **.NET Aspire** (`HRM.AppHost`); production Docker Compose | ADR-015 | DECISION |
| Ticket thực hiện chạy trên **nền tảng ticket M3** | ADR-005, `hrm/ticket` | DECISION |
| Giao diện theo **design system HRM** (prefix `hrm-`, violet + sapphire cho AI) | `hrm/design-system`, CLAUDE.md | FACT |

## 2.2 Organizational Constraints

| Constraint | Source |
| ---------- | ------ |
| AI chỉ soạn nháp, gợi ý; không gửi, duyệt, xác nhận, tính số (AI-1…AI-5) | Spec ticket v2.0, BR-COM-01 |
| Không có assistant chat (đang xem lại) | BR-COM-04, họp 15/11, Q-27 |
| Căn cứ pháp lý (BLLĐ 2019, Luật 91/2025/QH15) cần Pháp chế xác nhận | Q-14 |
| Tài liệu dự án lưu trong `Documents/projects/human-resource/hrm` | Quy ước dự án |
| **Một người** phát triển, kiểm thử và vận hành | Chủ dự án, 22/11/2026 |
| Hệ quả: modular monolith một gói triển khai, kiểm thử tự động thay tester, phạm vi P1 trước | ADR-015, ADR-017, [09-step-7-readiness](../../09-step-7-readiness.md) |

## 2.3 Conventions

| Convention | Details |
| ---------- | ------- |
| Role enum | `ONB_HR`, `ONB_HR_ADMIN`, `NEW_HIRE`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD` |
| Process status | `DRAFT`, `RUNNING`, `DONE` |
| Case status | `PREPARING`, `READY_DAY1`, `INTEGRATING`, `CLOSED`, `CANCELLED` |
| Time status | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` |
| Mã nghiệp vụ | `F-ONB-xx`, `UC-ONB-xx`, `US-ONB-xx`, `BR-ONB-xx`, `P/D/M-ONB-xx` |
| Routes | `/onboarding/*`, `/portal/*`, `/team/onboarding/*`, `/tickets/*`; API `/api/v1/onboarding/*` |
| Ngày giờ | Lưu UTC; hiển thị `Asia/Ho_Chi_Minh`, `dd/mm/yyyy`, 24h |

## 2.4 Business Constraints

| Constraint | Details |
| ---------- | ------- |
| Hạn theo ngày làm việc | Hạn tính theo lịch làm việc so với D0 (BR-ONB-03) |
| Hợp đồng ký trước khi làm việc | BLLĐ 2019 Đ.13, 14 (BR-ONB-08) |
| Không giữ bản chính giấy tờ | BLLĐ 2019 Đ.17 (BR-DOC-06) |
| Đồng ý xử lý dữ liệu trước khi tải giấy tờ | Luật 91/2025/QH15 (BR-DOC-01) |
