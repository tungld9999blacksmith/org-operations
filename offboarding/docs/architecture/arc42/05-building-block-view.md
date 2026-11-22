# 5. Building Block View

## 5.1 Level 1 — HRM · Offboarding

Module của HRM dùng bởi HR, người nghỉ, quản lý, người nhận, back-office, C&B; nối SSO, Email/Teams, Payroll, AI. See [C1](../c4/01-system-context.md).

## 5.2 Level 2 — Containers

Sơ đồ: [C2 — Container](../c4/02-container.md).

| Container | Public surface | Owned data |
|---|---|---|
| Web Frontend | `/offboarding`, `/my-offboarding`, `/handover`, `/tickets` | Không |
| HRM Backend API | `/api/v1/resignations/*`, `/api/v1/offboarding/*`, `/api/v1/my-offboarding`, `/api/v1/handover/*` | Dữ liệu nghiệp vụ qua Persistence |
| Background Worker | Không | Lịch nhắc, cảnh báo sau LWD, hàng xuất file Payroll |
| Database | Chỉ Backend, Worker | Schema `hrm` |
| File Storage | URL ký ngắn hạn | Giấy tờ, bản đã ký, bằng chứng |

## 5.3 Level 3 — Backend Components

Sơ đồ: [C3 — Component](../c4/03-component.md).

| Component | Responsibility | API usage |
|---|---|---|
| Resignation | Đơn, LWD sớm nhất, duyệt, rút | `calculateEarliestLastWorkingDay`, `createResignationRequest`, `decideResignationRequest`, `withdrawResignationRequest` |
| Offboarding Planning | Hồ sơ, chặng, checklist, phát hành, đổi LWD, đóng | `createOffboarding`, `publishOffboarding`, `changeLastWorkingDay`, `closeOffboarding` |
| Assignment & Outcomes | Chỉ định, ticket, kết quả | `assignOffboardingStep`, `createOffboardingStepTicket`, `completeOffboardingOutcome` |
| Handover | Hạng mục, xác nhận, buổi chuyển giao | `createHandoverItem`, `sendHandoverItems`, `respondHandoverItem`, `confirmHandoverComplete` |
| Recovery | Trả tài sản, khoá tài khoản | `recordAssetReturn`, `completeAccessRevocation`, `requestMailForwarding` |
| Clearance & Settlement | Clearance, quyết toán, giấy tờ | `submitClearance`, `getSettlementInput`, `sendSettlementInput`, `issueOffboardingDocument` |
| Exit Interview | Ghi nhận, báo cáo | `recordExitInterview`, `getExitInterviewReport` |
| Privacy Filter | Lọc phản hồi theo vai trò | `getOffboardingTracker`, `listOffboardingMessages`, `getMyOffboarding` |

## 5.4 UI-to-Component Mapping

| UI | Primary component |
|---|---|
| P-OFB-01, 02, M-OFB-04 | Offboarding Planning |
| D-OFB-03 | Assignment & Outcomes |
| P-OFB-03 | Resignation |
| P-OFB-06 | Handover, Privacy Filter |
| P-OFB-07 | Handover |
| P-OFB-08 | Privacy Filter (đọc), các component (ghi) |
| P-OFB-09 | Recovery, Clearance & Settlement, Ticket M3 |
| P-OFB-10 | Clearance & Settlement |

## 5.5 Dependency Rules

- Resignation chỉ yêu cầu tạo hồ sơ; không ghi bảng hồ sơ.
- Recovery là nơi duy nhất cập nhật `returned_at` trong Sổ cấp phát.
- Mọi phản hồi chứa dữ liệu nhiều bên đi qua Privacy Filter.

## 5.6 Level 4 — Core Features

C4 Code: bước 6, chưa làm.

## 5.7 Level 4 — Core Features

Xem [C4 Level 4 — Code](../c4/04-code.md) (đổi LWD, phản hồi hạng mục bàn giao) và [UML](../uml/README.md). Thư mục mã nguồn: [07-folder-structure](../../07-folder-structure.md).
