# 2. Architecture Constraints

Only constraints grounded in the repository or architecture baseline are included. Do not invent deadlines, budget, or team size.

## 2.1 Technical Constraints

| Constraint | Source | Type |
| ---------- | ------ | ---- |
| Frontend React, backend ASP.NET Core, REST + OpenAPI, PostgreSQL, ticket M3; EF Core, MediatR, một container, OIDC, kiểm thử | ADR-001…005, ADR-013…017 ([Onboarding arc42 mục 9](../../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md)) | DECISION (dùng chung) |
| Dùng chung engine process, Due & Time Status, Sổ cấp phát với Onboarding | ADR-006, ADR-009 | DECISION |
| Payroll nhận đầu vào bằng file ở V1 | NFR-INT-01 | DECISION (mâu thuẫn D-OFB-05) |

## 2.2 Organizational Constraints

| Constraint | Source |
| ---------- | ------ |
| AI không duyệt, không xác nhận clearance, không tính số quyết toán | AI-1, AI-2, BR-OFB-13 |
| Không assistant chat (đang xem lại) | BR-COM-04, Q-27 |
| Căn cứ pháp lý cần Pháp chế xác nhận | Q-14 |
| Tám quyết định thiết kế ngày 18/11 chưa chốt | D-OFB-01…08 |

## 2.3 Conventions

| Convention | Details |
| ---------- | ------- |
| Role enum | `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `APPROVER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD` |
| Case status | `DRAFT`, `RUNNING`, `AWAITING_SETTLEMENT`, `CLOSED`, `CLOSED_WITH_OUTSTANDING`, `CANCELLED` |
| Resignation status | `SUBMITTED`, `IN_APPROVAL`, `APPROVED`, `REJECTED`, `WITHDRAWN` |
| Time status | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` |
| Mã nghiệp vụ | `F-OFB`, `UC-OFB`, `US-OFB`, `BR-OFB`, `P/D/M-OFB`, `D-OFB` (quyết định chờ) |
| Routes | `/offboarding/*`, `/my-offboarding`, `/handover/*`; API `/api/v1/offboarding/*`, `/api/v1/resignations/*` |

## 2.4 Business Constraints

| Constraint | Details |
| ---------- | ------- |
| Thời hạn báo trước | 45 / 30 / 3 ngày làm việc theo hợp đồng; thử việc không cần (BLLĐ 2019 Đ.35, 27) |
| Thanh toán | Trong 14 ngày làm việc từ ngày chấm dứt (Đ.48) |
| Phép chưa nghỉ | Thanh toán khi thôi việc (Đ.113) |
| Khấu trừ | Có căn cứ, người nghỉ được xem (Đ.102, 129) |

## Team

| Constraint | Source |
|---|---|
| **Một người** phát triển, kiểm thử và vận hành cả Onboarding và Offboarding | Chủ dự án, 22/11/2026 |
| Offboarding làm sau Onboarding, dùng lại engine process và màn theo dõi (ADR-009) | [09-step-7-readiness](../../09-step-7-readiness.md) |
