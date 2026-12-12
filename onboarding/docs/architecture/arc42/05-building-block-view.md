# 5. Building Block View

## 5.1 Level 1 — HRM · Onboarding

HRM · Onboarding là một module của hệ thống HRM, dùng bởi HR, HR Admin, người mới, quản lý, buddy, support; nối SSO, Email/Teams, eHiring, OCR/AI. See [C1](../c4/01-system-context.md).

## 5.2 Level 2 — Containers

Sơ đồ: [C2 — Container](../c4/02-container.md).

| Container | Public surface | Owned data |
|---|---|---|
| Web Frontend | Route `/onboarding`, `/portal`, `/team/onboarding`, `/tickets` | Không (chỉ trạng thái UI) |
| HRM Backend API | `/api/v1/onboarding/*`, `/api/v1/tickets/*`, `/api/v1/portal/*` | Toàn bộ dữ liệu nghiệp vụ qua Persistence |
| Background Worker | Không có surface công khai | Lịch nhắc, hàng đợi OCR, hàng đợi email |
| Database | Chỉ Backend, Worker | Schema `hrm` |
| File Storage | URL ký ngắn hạn do Backend cấp | Ảnh giấy tờ, tài liệu |

## 5.3 Level 3 — Backend Components

Sơ đồ: [C3 — Component](../c4/03-component.md).

| Component | Responsibility | API usage |
|---|---|---|
| HTTP API | Endpoint, validate, Problem Details | Mọi operation |
| Identity & Access | Vai trò, phạm vi, tài khoản tạm | Mọi operation |
| Onboarding Planning | Mẫu, process, chặng, biến thể, checklist, phát hành | `createProcess`, `updateStep`, `setStepVariants`, `createPrepTask`, `publishProcess`, `listTemplates` |
| Assignment & Outcomes | Chỉ định, lịch rảnh, kết quả cần đạt | `listAssigneeAvailability`, `assignStep`, `completeOutcome`, `reopenOutcome`, `acknowledgeOutcome` |
| Ticket Platform (M3) | Ticket thực hiện | `createStepTicket`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `completeTicket`, `listMyTickets` |
| Due & Time Status | `dueAt`, `timeStatus`, nhắc | `changeProcessStartDate`, `getReadinessBoard`; trường `timeStatus` trong phản hồi |
| Case Documents | Hồ sơ, giấy tờ, OCR, đối chiếu | `uploadDocument`, `confirmDocumentField`, `acceptDocument`, `verifyOriginalDocument` |
| New-hire Portal | Góc nhìn người mới | `getMyPortal`, `recordConsent`, `acknowledgePolicy` |
| Messaging & Mail | Thư, kênh theo dõi | `createMailDraft`, `sendMail`, `listTrackMessages`, `postTrackMessage` |
| AI Gateway | Gợi ý AI | `requestAiSuggestion`, `applyAiSuggestion` |
| Asset Ledger | Sổ cấp phát | ghi trong `completeTicket` |
| Persistence | Repository, transaction | — |

## 5.4 UI-to-Component Mapping

| UI | Primary component |
|---|---|
| P-ONB-02, 03, 08 | Onboarding Planning |
| Khối Phụ trách, D-ONB-03, M-ONB-04 | Assignment & Outcomes, Ticket Platform |
| P-ONB-01, badge thời gian | Due & Time Status |
| P-ONB-05, 06, 13 | Case Documents |
| P-ONB-09, 10 | Ticket Platform |
| P-ONB-11 | Messaging & Mail |
| P-ONB-12…18 | New-hire Portal |
| Khối "Gợi ý của AI" | AI Gateway |

## 5.5 Dependency Rules

- Module sở hữu entity, aggregate, repository và bảng của mình (ADR-023). Module khác chỉ gọi interface public của module đó; không truy cập bảng của nhau.
- Entity dùng chung nằm trong SharedKernel, mỗi bảng dùng chung có một module chủ ghi (ADR-023).
- Hạ tầng kỹ thuật chỉ qua interface trong `HRM.Platform.Abstractions`; SDK chỉ nằm trong `HRM.Platform.*` (ADR-024).
- Giao tiếp đồng bộ qua interface public (ADR-025); bất đồng bộ qua outbox (ADR-026); xuyên module trong cùng transaction (ADR-029).
- Component nghiệp vụ gọi nhau qua interface ứng dụng, không truy cập bảng của nhau.
- Chỉ Due & Time Status định nghĩa lịch làm việc và ngưỡng; component khác không tự so sánh giờ.
- AI Gateway không ghi bảng nghiệp vụ.

## 5.6 Level 4 — Core Features

Xem [C4 Level 4 — Code](../c4/04-code.md) (soạn và phát hành process, hoàn thành ticket thực hiện) và [UML](../uml/README.md). Thư mục mã nguồn: [07-folder-structure](../../07-folder-structure.md).
