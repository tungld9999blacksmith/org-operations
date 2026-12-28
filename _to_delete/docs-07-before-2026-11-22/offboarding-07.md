# Target Folder Structure — React and ASP.NET Core

> **Scope:** Step 5 · **Status:** TARGET V1 — the existing frontend is PROTOTYPE ONLY; the backend has no Offboarding part yet
> **Detailed modules:** HRM · Offboarding

Solution structure, layers, naming conventions, configuration, and secrets are shared with Onboarding: see [Onboarding 07-folder-structure](../../onboarding/docs/07-folder-structure.md) sections 1, 3.1–3.3, 5, 8, 9. This document describes only the parts specific to Offboarding.

## 1. General Principles

1. The UI does not contain authoritative authorization or business rules.
2. Controllers contain neither SQL nor business logic; one action sends one MediatR request matching `operationId`.
3. Debt, settlement, and exit interview data leaves the backend only after passing through `IPrivacyFilter` (ADR-010).
4. The process engine (steps, outcomes, preparation tasks, due date calculation) is reused from `HRM.Domain/ProcessEngine` and `features/process-engine`; it is not copied (ADR-009).
5. Resource, DTO, and endpoint names must follow the [API contract](api/openapi.yaml).

## 2. Frontend

### Frontend Mock Strategy

Same as Onboarding: page → `features/<x>/api` → `services/http.ts` (http) or `mocks/` (mock).

### 2.1 Current Structure

```text
hrm-web/src/features/offboarding/        # PROTOTYPE ONLY
├── data/                                # process-data, tracker-data, leaver-data (mock from prototype ver-2)
├── pages/                               # case-list, case-editor, leaver-portal, handover, ofb-tracker
├── offboarding-config.ts                # ProcessConfig anchored on LWD, notice period, steps by leaving reason
├── offboarding-store.ts                 # store mock
└── offboarding-tracker-config.tsx       # TrackerConfig, priv permission
```

### 2.2 Target Structure

```text
features/offboarding/            # HR screens (P-OFB-01, 02, 03, 04, 05, 10)
├── api/                         # listOffboardings, createOffboarding, getOffboarding, updateOffboarding,
│                                # changeLastWorkingDay, publishOffboarding, closeOffboarding, addLeavers, updateLeaver,
│                                # calculateEarliestLastWorkingDay, listReturnItems, listAccessRevocations, listClearances,
│                                # getSettlementInput, sendSettlementInput, createOffboardingDocumentDraft,
│                                # issueOffboardingDocument, recordDocumentSigned, getExitInterviewReport
├── components/                  # close-case-dialog, payment-due-tag, notice-summary
├── pages/                       # case-list, case-editor, resignation (target), settlement (target), exit-report (target)
├── offboarding-config.ts        # ProcessConfig anchored on LWD
└── index.ts
features/leaver-portal/          # P-OFB-06
├── api/                         # getMyOffboarding, createHandoverItem, updateHandoverItem, sendHandoverItems,
│                                # recordExitInterview, createResignationRequest, withdrawResignationRequest
└── pages/leaver-portal-page.tsx
features/handover/               # P-OFB-07
├── api/                         # getMyHandoverInbox, respondHandoverItem, scheduleHandoverSession
└── pages/handover-page.tsx
features/tracker/                # P-OFB-08 uses JourneyTracker
└── api/                         # getOffboardingTracker, postOffboardingTaskProgress, listOffboardingMessages,
                                 # postOffboardingMessage, confirmHandoverComplete
features/tickets/                # P-OFB-09 shares the M3 ticket inbox
└── api/                         # recordAssetReturn, completeAccessRevocation, requestMailForwarding, submitClearance
```

### 2.3 Frontend Responsibilities

| Directory | Responsibility |
|---|---|
| `features/offboarding` | HR screens: list, case editor, case closing, settlement, exit interview report |
| `features/leaver-portal` | Leaver portal: tasks before LWD, handover, assets, clearance, exit interview, documents |
| `features/handover` | Recipient: confirm, question, return items; book a session |
| `features/process-engine`, `features/tracker`, `features/tickets` | Shared with Onboarding |

## 3. Backend — Module `HRM.Offboarding`

### 3.1 Module Inventory

```text
HRM.Offboarding/
├── OffboardingModule.cs
├── Domain/
│   ├── ResignationRequest.cs           # BR-OFB-01…04
│   ├── OffboardingProcess.cs           # aggregate: LWD, payment due, Publish(), Close() (BR-OFB-15, 19)
│   ├── Leaver.cs
│   ├── NoticePeriodCalculator.cs       # earliest LWD by contract type
│   ├── PaymentDueCalculator.cs         # LWD + 14 working days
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

Shared parts to add for Offboarding: `HRM.Application/Privacy` (`IPrivacyFilter`, `PrivacyBehavior`), `HRM.Infrastructure/Payroll` (`FilePayrollExport` implements `IPayrollExport` — ADR-011), job `AccessAfterLwdJob`, `PaymentDueJob`, `ClearanceEscalationJob` trong `HRM.Infrastructure/BackgroundJobs`.

## 4. C3-to-Folder Mapping

| C3 component | Primary location |
|---|---|
| Resignation | `HRM.Offboarding/Application/Resignations`, `Domain/ResignationRequest.cs`, `NoticePeriodCalculator.cs` |
| Offboarding Planning | `HRM.Offboarding/Application/{Cases,Steps,Preparation,Library}`, `HRM.Domain/ProcessEngine` |
| Assignment & Outcomes | `HRM.Offboarding/Application/Outcomes` + shared engine |
| Handover | `HRM.Offboarding/Application/Handover` |
| Recovery | `HRM.Offboarding/Application/Recovery`; ticket qua `ITicketGateway` |
| Clearance & Settlement | `HRM.Offboarding/Application/{Clearance,Settlement,Documents}`, `HRM.Infrastructure/Payroll` |
| Exit Interview | `HRM.Offboarding/Application/ExitInterviews` |
| Privacy Filter | `HRM.Application/Privacy` |
| Shared | See [Onboarding 07 section 4](../../onboarding/docs/07-folder-structure.md#4-c3-to-folder-mapping) |

## 5. Naming Conventions

Same as Onboarding. Error codes follow [api/README](api/README.md#errors): `NOTICE_PERIOD_NOT_MET`, `CASE_ALREADY_OPEN`, `PUBLISH_VALIDATION_FAILED`, `CLOSE_CONDITIONS_NOT_MET`, `HANDOVER_ITEMS_OPEN`, `CLEARANCE_INCOMPLETE`, `ASSIGNEE_BUSY`.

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

Use the frontend feature and backend module templates in [Onboarding 07 section 7](../../onboarding/docs/07-folder-structure.md#7-concrete-feature-templates).

## 8. Project References and Enforcement

Same as Onboarding. Additional architecture test rules: `HRM.Offboarding` does not reference another `HRM.Onboarding`; every query handler that reads `Clearance`, `SettlementInput`, `ExitInterview` must go through `PrivacyBehavior` (checked by a test that scans for handlers with `[Sensitive]`).

## 9. Configuration and Secret Placement

Same as Onboarding, plus: Payroll SFTP / folder credentials (secret), exit interview anonymity group threshold (default 5), number of warning days before the payment due date (default 3).

## 10. Step 5 Verification Checklist

- [x] Current frontend structure and its status are documented.
- [x] Target feature-based structure covers all screens (P-OFB-01…10).
- [x] Shared-versus-feature ownership rules are explicit.
- [x] Backend module corresponds to the defined layers.
- [x] All API operations have a frontend, controller, and Application owner (section 6).
- [x] All C3 components map to folders (section 4).
- [x] Reference directions and forbidden dependencies are explicit.
- [x] Test locations are defined (`HRM.Tests/Offboarding`).
- [x] Naming, configuration, and secrets rules are defined.
- [x] The document distinguishes target structure from implemented source code.

## 11. Future Implementation Scope

Offboarding starts from Sprint 5, once the shared engine runs stably in Onboarding (see [09-step-7-readiness](09-step-7-readiness.md)). Detailed class design: [UML](architecture/uml/README.md).
