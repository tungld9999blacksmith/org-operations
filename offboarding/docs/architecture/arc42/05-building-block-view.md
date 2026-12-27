# 5. Building Block View

## 5.1 Level 1 — HRM · Offboarding

A module of HRM used by HR, leavers, managers, recipients, back-office, and C&B; connected to SSO, Email/Teams, Payroll, AI. See [C1](../c4/01-system-context.md).

## 5.2 Level 2 — Containers

Diagram: [C2 — Container](../c4/02-container.md).

| Container | Public surface | Owned data |
|---|---|---|
| Web Frontend | `/offboarding`, `/my-offboarding`, `/handover`, `/tickets` | No |
| HRM Backend API | `/api/v1/resignations/*`, `/api/v1/offboarding/*`, `/api/v1/my-offboarding`, `/api/v1/handover/*` | Business data through Persistence |
| Background Worker | No | Reminder schedule, alerts after the LWD, Payroll file export queue |
| Database | Only Backend, Worker | Schema `hrm` |
| File Storage | Short-lived signed URL | Documents, signed copies, evidence |

## 5.3 Level 3 — Backend Components

Diagram: [C3 — Component](../c4/03-component.md).

| Component | Responsibility | API usage |
|---|---|---|
| Resignation | Requests, earliest LWD, approval, withdrawal | `calculateEarliestLastWorkingDay`, `createResignationRequest`, `decideResignationRequest`, `withdrawResignationRequest` |
| Offboarding Planning | Cases, steps, checklist, publishing, LWD change, closing | `createOffboarding`, `publishOffboarding`, `changeLastWorkingDay`, `closeOffboarding` |
| Assignment & Outcomes | Assignment, tickets, results | `assignOffboardingStep`, `createOffboardingStepTicket`, `completeOffboardingOutcome` |
| Handover | Items, confirmation, transfer sessions | `createHandoverItem`, `sendHandoverItems`, `respondHandoverItem`, `confirmHandoverComplete` |
| Recovery | Asset return, account locking | `recordAssetReturn`, `completeAccessRevocation`, `requestMailForwarding` |
| Clearance & Settlement | Clearance, settlement, documents | `submitClearance`, `getSettlementInput`, `sendSettlementInput`, `issueOffboardingDocument` |
| Exit Interview | Recording, reports | `recordExitInterview`, `getExitInterviewReport` |
| Privacy Filter | Filters responses by role | `getOffboardingTracker`, `listOffboardingMessages`, `getMyOffboarding` |

## 5.4 UI-to-Component Mapping

| UI | Primary component |
|---|---|
| P-OFB-01, 02, M-OFB-04 | Offboarding Planning |
| D-OFB-03 | Assignment & Outcomes |
| P-OFB-03 | Resignation |
| P-OFB-06 | Handover, Privacy Filter |
| P-OFB-07 | Handover |
| P-OFB-08 | Privacy Filter (read), the components (write) |
| P-OFB-09 | Recovery, Clearance & Settlement, Ticket M3 |
| P-OFB-10 | Clearance & Settlement |

## 5.5 Dependency Rules

- Resignation only requests that a case is created; it does not write to the case tables.
- Recovery is the only place that updates `returned_at` in the asset ledger.
- Every response with data from several parties goes through the Privacy Filter.

## 5.6 Level 4 — Core Features

C4 Code: step 6, not done yet.

## 5.7 Level 4 — Core Features

See [C4 Level 4 — Code](../c4/04-code.md) (LWD change, handover item response) and [UML](../uml/README.md). Source folders: [07-folder-structure](../../07-folder-structure.md).
