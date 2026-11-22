# Target Folder Structure — React and ASP.NET Core

> **Scope:** Step 5 · **Status:** TARGET V1 — frontend hiện có là PROTOTYPE ONLY; backend chưa có phần Offboarding
> **Detailed modules:** HRM · Offboarding

Cấu trúc solution, lớp, quy ước đặt tên, cấu hình và secret dùng chung với Onboarding: xem [Onboarding 07-folder-structure](../../onboarding/docs/07-folder-structure.md) mục 1, 3.1–3.3, 5, 8, 9. Tài liệu này chỉ mô tả phần riêng của Offboarding.

## 1. General Principles

1. The UI does not contain authoritative authorization or business rules.
2. Controllers contain neither SQL nor business logic; một action một request MediatR trùng `operationId`.
3. Dữ liệu công nợ, quyết toán, exit interview chỉ rời backend sau khi qua `IPrivacyFilter` (ADR-010).
4. Engine process (chặng, kết quả, việc chuẩn bị, tính hạn) dùng lại từ `HRM.Domain/ProcessEngine` và `features/process-engine`; không sao chép (ADR-009).
5. Resource, DTO, and endpoint names must follow the [API contract](api/openapi.yaml).

## 2. Frontend

### Frontend Mock Strategy

Như Onboarding: trang → `features/<x>/api` → `services/http.ts` (http) hoặc `mocks/` (mock).

### 2.1 Current Structure

```text
hrm-web/src/features/offboarding/        # PROTOTYPE ONLY
├── data/                                # process-data, tracker-data, leaver-data (mock từ prototype ver-2)
├── pages/                               # case-list, case-editor, leaver-portal, handover, ofb-tracker
├── offboarding-config.ts                # ProcessConfig mốc LWD, thời hạn báo trước, chặng theo lý do nghỉ
├── offboarding-store.ts                 # store mock
└── offboarding-tracker-config.tsx       # TrackerConfig, quyền priv
```

### 2.2 Target Structure

```text
features/offboarding/            # màn HR (P-OFB-01, 02, 03, 04, 05, 10)
├── api/                         # listOffboardings, createOffboarding, getOffboarding, updateOffboarding,
│                                # changeLastWorkingDay, publishOffboarding, closeOffboarding, addLeavers, updateLeaver,
│                                # calculateEarliestLastWorkingDay, listReturnItems, listAccessRevocations, listClearances,
│                                # getSettlementInput, sendSettlementInput, createOffboardingDocumentDraft,
│                                # issueOffboardingDocument, recordDocumentSigned, getExitInterviewReport
├── components/                  # close-case-dialog, payment-due-tag, notice-summary
├── pages/                       # case-list, case-editor, resignation (target), settlement (target), exit-report (target)
├── offboarding-config.ts        # ProcessConfig mốc LWD
└── index.ts
features/leaver-portal/          # P-OFB-06
├── api/                         # getMyOffboarding, createHandoverItem, updateHandoverItem, sendHandoverItems,
│                                # recordExitInterview, createResignationRequest, withdrawResignationRequest
└── pages/leaver-portal-page.tsx
features/handover/               # P-OFB-07
├── api/                         # getMyHandoverInbox, respondHandoverItem, scheduleHandoverSession
└── pages/handover-page.tsx
features/tracker/                # P-OFB-08 dùng JourneyTracker
└── api/                         # getOffboardingTracker, postOffboardingTaskProgress, listOffboardingMessages,
                                 # postOffboardingMessage, confirmHandoverComplete
features/tickets/                # P-OFB-09 dùng chung hộp ticket M3
└── api/                         # recordAssetReturn, completeAccessRevocation, requestMailForwarding, submitClearance
```

### 2.3 Frontend Responsibilities

| Directory | Responsibility |
|---|---|
| `features/offboarding` | Màn HR: danh sách, soạn hồ sơ, đóng hồ sơ, quyết toán, báo cáo exit interview |
| `features/leaver-portal` | Cổng người nghỉ: việc trước LWD, bàn giao, tài sản, clearance, exit interview, giấy tờ |
| `features/handover` | Người nhận: xác nhận, hỏi lại, trả lại hạng mục; đặt buổi |
| `features/process-engine`, `features/tracker`, `features/tickets` | Dùng chung với Onboarding |

## 3. Backend — Module `HRM.Offboarding`

### 3.1 Module Inventory

```text
HRM.Offboarding/
├── OffboardingModule.cs
├── Domain/
│   ├── ResignationRequest.cs           # BR-OFB-01…04
│   ├── OffboardingProcess.cs           # aggregate: LWD, payment due, Publish(), Close() (BR-OFB-15, 19)
│   ├── Leaver.cs
│   ├── NoticePeriodCalculator.cs       # LWD sớm nhất theo loại hợp đồng
│   ├── PaymentDueCalculator.cs         # LWD + 14 ngày làm việc
│   ├── HandoverItem.cs, HandoverSession.cs, HandoverCompletion.cs
│   ├── ReturnItem.cs, AccessRevocation.cs, MailForwarding.cs
│   ├── Clearance.cs, SettlementInput.cs, OffboardingDocument.cs
│   ├── ExitInterview.cs
│   └── OffboardingErrors.cs            # OFB_* error codes
├── Application/
│   ├── Resignations/   Cases/   Steps/   Outcomes/   Preparation/
│   ├── Handover/   Recovery/   Clearance/   Settlement/   Documents/
│   ├── ExitInterviews/   Tracking/   Portal/   Library/
│   └── Abstractions/   IOffboardingProcessRepository, IHandoverRepository, IOffboardingReadDb, IPayrollExport
├── Infrastructure/
│   └── Persistence/    Configurations (ofb_*), Repositories, OffboardingReadDb
└── Api/
    └── Controllers/    ResignationsController, CasesController, StepsController, OutcomesController,
                        HandoverController, RecoveryController, ClearanceController, SettlementController,
                        OffboardingDocumentsController, ExitInterviewsController, TrackerController,
                        MyOffboardingController, LibraryController
```

Phần dùng chung cần thêm cho Offboarding: `HRM.Application/Privacy` (`IPrivacyFilter`, `PrivacyBehavior`), `HRM.Infrastructure/Payroll` (`FilePayrollExport` cài `IPayrollExport` — ADR-011), job `AccessAfterLwdJob`, `PaymentDueJob`, `ClearanceEscalationJob` trong `HRM.Infrastructure/BackgroundJobs`.

## 4. C3-to-Folder Mapping

| C3 component | Primary location |
|---|---|
| Resignation | `HRM.Offboarding/Application/Resignations`, `Domain/ResignationRequest.cs`, `NoticePeriodCalculator.cs` |
| Offboarding Planning | `HRM.Offboarding/Application/{Cases,Steps,Preparation,Library}`, `HRM.Domain/ProcessEngine` |
| Assignment & Outcomes | `HRM.Offboarding/Application/Outcomes` + engine dùng chung |
| Handover | `HRM.Offboarding/Application/Handover` |
| Recovery | `HRM.Offboarding/Application/Recovery`; ticket qua `ITicketGateway` |
| Clearance & Settlement | `HRM.Offboarding/Application/{Clearance,Settlement,Documents}`, `HRM.Infrastructure/Payroll` |
| Exit Interview | `HRM.Offboarding/Application/ExitInterviews` |
| Privacy Filter | `HRM.Application/Privacy` |
| Dùng chung | Xem [Onboarding 07 mục 4](../../onboarding/docs/07-folder-structure.md#4-c3-to-folder-mapping) |

## 5. Naming Conventions

Như Onboarding. Mã lỗi theo [api/README](api/README.md#errors): `NOTICE_PERIOD_NOT_MET`, `CASE_ALREADY_OPEN`, `PUBLISH_VALIDATION_FAILED`, `CLOSE_CONDITIONS_NOT_MET`, `HANDOVER_ITEMS_OPEN`, `CLEARANCE_INCOMPLETE`, `ASSIGNEE_BUSY`.

## 6. API-to-Folder Ownership

| Tag | API operations | Frontend feature | API controller | Application module |
|---|---|---|---|---|
| Resignations | `calculateEarliestLastWorkingDay`, `createResignationRequest`, `getResignationRequest`, `decideResignationRequest`, `withdrawResignationRequest` | `features/offboarding (resignation)` | `ResignationsController` | `HRM.Offboarding/Application/Resignations` |
| Cases | `listOffboardings`, `createOffboarding`, `getOffboarding`, `updateOffboarding`, `changeLastWorkingDay`, `publishOffboarding`, `closeOffboarding`, `addLeavers`, `updateLeaver` | `features/offboarding (cases) + features/process-engine` | `CasesController` | `HRM.Offboarding/Application/Cases` |
| Steps | `createOffboardingStep`, `updateOffboardingStep`, `deleteOffboardingStep`, `assignOffboardingStep`, `createOffboardingStepTicket` | `features/process-engine` | `StepsController` | `HRM.Offboarding/Application/Steps` |
| Outcomes | `createOffboardingOutcome`, `completeOffboardingOutcome`, `reopenOffboardingOutcome`, `createOffboardingPrepTask`, `updateOffboardingPrepTask` | `features/process-engine` | `OutcomesController` | `HRM.Offboarding/Application/Outcomes` |
| Handover | `listHandoverItems`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`, `respondHandoverItem`, `scheduleHandoverSession`, `confirmHandoverComplete` | `features/handover + features/leaver-portal` | `HandoverController` | `HRM.Offboarding/Application/Handover` |
| Recovery | `listReturnItems`, `recordAssetReturn`, `listAccessRevocations`, `completeAccessRevocation`, `requestMailForwarding` | `features/tickets + features/offboarding (recovery)` | `RecoveryController` | `HRM.Offboarding/Application/Recovery` |
| Clearance & Settlement | `listClearances`, `submitClearance`, `getSettlementInput`, `sendSettlementInput`, `createOffboardingDocumentDraft`, `issueOffboardingDocument`, `recordDocumentSigned` | `features/offboarding (clearance, settlement)` | `ClearanceController, SettlementController, OffboardingDocumentsController` | `HRM.Offboarding/Application/Clearance, Settlement, Documents` |
| Exit interview | `recordExitInterview`, `getExitInterviewReport` | `features/offboarding (exit interview)` | `ExitInterviewsController` | `HRM.Offboarding/Application/ExitInterviews` |
| Tracking | `getOffboardingTracker`, `postOffboardingTaskProgress`, `listOffboardingMessages`, `postOffboardingMessage` | `features/tracker` | `TrackerController` | `HRM.Offboarding/Application/Tracking` |
| Portal | `getMyOffboarding`, `getMyHandoverInbox` | `features/leaver-portal, features/handover` | `MyOffboardingController` | `HRM.Offboarding/Application/Portal` |
| Library | `listOffboardingLibrary`, `listOffboardingExports` | `features/process-engine` | `LibraryController` | `HRM.Offboarding/Application/Library` |

## 7. Concrete Feature Templates

Dùng mẫu feature frontend và module backend của [Onboarding 07 mục 7](../../onboarding/docs/07-folder-structure.md#7-concrete-feature-templates).

## 8. Project References and Enforcement

Như Onboarding. Thêm luật architecture test: `HRM.Offboarding` không tham chiếu `HRM.Onboarding`; mọi query handler đọc `Clearance`, `SettlementInput`, `ExitInterview` phải đi qua `PrivacyBehavior` (kiểm bằng test quét handler có `[Sensitive]`).

## 9. Configuration and Secret Placement

Như Onboarding, thêm: thông tin SFTP / thư mục Payroll (secret), ngưỡng nhóm ẩn danh exit interview (mặc định 5), số ngày cảnh báo trước hạn thanh toán (mặc định 3).

## 10. Step 5 Verification Checklist

- [x] Current frontend structure and its status are documented.
- [x] Target feature-based structure covers all screens (P-OFB-01…10).
- [x] Shared-versus-feature ownership rules are explicit.
- [x] Backend module corresponds to the defined layers.
- [x] All API operations have a frontend, controller, and Application owner (mục 6).
- [x] All C3 components map to folders (mục 4).
- [x] Reference directions and forbidden dependencies are explicit.
- [x] Test locations are defined (`HRM.Tests/Offboarding`).
- [x] Naming, configuration, and secrets rules are defined.
- [x] The document distinguishes target structure from implemented source code.

## 11. Future Implementation Scope

Offboarding bắt đầu từ Sprint 5 sau khi engine dùng chung chạy ổn ở Onboarding (xem [09-step-7-readiness](09-step-7-readiness.md)). Thiết kế lớp chi tiết: [UML](architecture/uml/README.md).
