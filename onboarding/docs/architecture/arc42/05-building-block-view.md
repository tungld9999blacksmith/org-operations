# 5. Building Block View

## 5.1 Level 1 — HRM · Onboarding

HRM · Onboarding is a module of the HRM system, used by HR, HR Admin, new hires, managers, buddies, and support; it connects to SSO, Email/Teams, eHiring, and OCR/AI. See [C1](../c4/01-system-context.md).

## 5.2 Level 2 — Containers

Diagram: [C2 — Container](../c4/02-container.md).

| Container | Public surface | Owned data |
|---|---|---|
| Web Frontend | Route `/onboarding`, `/portal`, `/team/onboarding`, `/tickets` | None (UI state only) |
| HRM Backend API | `/api/v1/onboarding/*`, `/api/v1/tickets/*`, `/api/v1/portal/*` | All business data through Persistence |
| Background Worker | No public surface | Reminder schedule, OCR queue, email queue |
| Database | Backend and Worker only | Schema `hrm` |
| File Storage | Short-lived signed URLs issued by the Backend | Document photos, files |

## 5.3 Level 3 — Backend Components

Diagram: [C3 — Component](../c4/03-component.md).

| Component | Responsibility | API usage |
|---|---|---|
| HTTP API | Endpoints, validation, Problem Details | All operations |
| Identity & Access | Roles, scope, temporary accounts | All operations |
| Onboarding Planning | Templates, processes, steps, variants, checklist, publishing | `createProcess`, `updateStep`, `setStepVariants`, `createPrepTask`, `publishProcess`, `listTemplates` |
| Assignment & Outcomes | Assignment, availability, expected results | `listAssigneeAvailability`, `assignStep`, `completeOutcome`, `reopenOutcome`, `acknowledgeOutcome` |
| Ticket Platform (M3) | Execution tickets | `createStepTicket`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `completeTicket`, `listMyTickets` |
| Due & Time Status | `dueAt`, `timeStatus`, reminders | `changeProcessStartDate`, `getReadinessBoard`; field `timeStatus` in responses |
| Case Documents | Cases, documents, OCR, verification | `uploadDocument`, `confirmDocumentField`, `acceptDocument`, `verifyOriginalDocument` |
| New-hire Portal | View of the new hire | `getMyPortal`, `recordConsent`, `acknowledgePolicy` |
| Messaging & Mail | Letters, tracking channels | `createMailDraft`, `sendMail`, `listTrackMessages`, `postTrackMessage` |
| AI Gateway | AI suggestions | `requestAiSuggestion`, `applyAiSuggestion` |
| Asset Ledger | Asset ledger | written in `completeTicket` |
| Persistence | Repository, transaction | — |

## 5.4 UI-to-Component Mapping

| UI | Primary component |
|---|---|
| P-ONB-02, 03, 08 | Onboarding Planning |
| In charge block, D-ONB-03, M-ONB-04 | Assignment & Outcomes, Ticket Platform |
| P-ONB-01, time badge | Due & Time Status |
| P-ONB-05, 06, 13 | Case Documents |
| P-ONB-09, 10 | Ticket Platform |
| P-ONB-11 | Messaging & Mail |
| P-ONB-12…18 | New-hire Portal |
| Block "AI suggestion" | AI Gateway |

## 5.5 Dependency Rules

- A module owns its entities, aggregates, repositories, and tables (ADR-023). Other modules only call the public interface of that module; they do not access each other’s tables.
- Shared entities live in the SharedKernel; each shared table has one owner module that writes it (ADR-023).
- Technical infrastructure is used only through interfaces in `HRM.Platform.Abstractions`; SDKs exist only in `HRM.Platform.*` (ADR-024).
- Synchronous communication through public interfaces (ADR-025); asynchronous through the outbox (ADR-026); across modules in the same transaction (ADR-029).
- Business components call each other through application interfaces and do not access each other’s tables.
- Only Due & Time Status defines the working calendar and the thresholds; other components do not compare times themselves.
- The AI Gateway does not write business tables.

## 5.6 Level 4 — Core Features

See [C4 Level 4 — Code](../c4/04-code.md) (edit and publish a process, complete an execution ticket) and [UML](../uml/README.md). Source folders: [07-folder-structure](../../07-folder-structure.md).
