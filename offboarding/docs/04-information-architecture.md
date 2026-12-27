# Information architecture

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY ([module by role](../prototype/module/index.html))

```text
HRM · Offboarding
│
├── Public
│   └── Sign in (employee SSO · temporary account after the LWD — OPEN)
│
└── Authenticated (app shell: header + sidebar collapsed 64px / open 3/12)
    ├── HR
    │   ├── P-OFB-01 Offboarding cases (by LWD, status filter, Overdue column, payment deadline)
    │   │   └── M-OFB-01 Create case (one person / several people / by reason)
    │   ├── P-OFB-02 Case editor
    │   │   ├── Preparation checklist → D-OFB-01 Prep task
    │   │   ├── LWD-based step timeline (Before the last day · LWD · After the last day)
    │   │   ├── D-OFB-02 Leaver (contract, notice period) · D-OFB-03 Create ticket
    │   │   ├── M-OFB-02 View as leaver · M-OFB-03 Publish / errors · M-OFB-04 Close case
    │   │   └── Right column: Imported / Exported · assistant (waits for Q-27)
    │   ├── P-OFB-03 Resignation requests (waiting for the LWD to be finalized)
    │   ├── P-OFB-04 Exit interview (summary report)
    │   └── P-OFB-05 Offboarding templates
    ├── Leaver
    │   └── P-OFB-06 Leaver portal (tasks before the LWD, handover, assets, clearance, exit interview, last-day schedule, documents, settlement)
    ├── Handover recipient
    │   └── P-OFB-07 Handover (items, transfer sessions, access to be transferred)
    ├── Shared by all parties
    │   └── P-OFB-08 Shared progress (6 stages, tasks by party, shared / internal channel)
    ├── Back-office (ticket platform M3)
    │   └── P-OFB-09 Ticket inbox for recovery, account locking, clearance (uses P-ONB-09/10)
    ├── C&B
    │   └── P-OFB-10 Settlement input
    └── 403 / 404
```

Routes: `/offboarding` `/offboarding/cases/:id?step=` `/offboarding/resignations` `/offboarding/exit-interviews` `/offboarding/templates` `/my-offboarding` `/handover/:caseId` `/offboarding/track/:caseId?channel=` `/tickets?box=` `/offboarding/cases/:id/settlement` `/403`.

Screen codes: `P` page · `D` drawer · `M` modal.

## Page permissions

| Page | Who can access |
|---|---|
| P-OFB-01, 02, 03, 05 | `OFB_HR`; P-OFB-03 also `LINE_MANAGER`, `APPROVER` (own step) |
| P-OFB-04 | `OFB_HR` (summary only) |
| P-OFB-06 | `LEAVER` (own); `OFB_HR` views on behalf (logged) |
| P-OFB-07 | `HANDOVER_RECEIVER` (own items); `LINE_MANAGER` view |
| P-OFB-08 | Every party of the case; the debts, settlement, and exit interview blocks are hidden from people without permission |
| P-OFB-09 | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `CB_STAFF` |
| P-OFB-10 | `CB_STAFF`, `OFB_HR`; `LEAVER` sees their own part after it is finalized (on P-OFB-06) |

## Screen inventory

| Screen ID | Screen | Presentation | Related stories | Status |
|---|---|---|---|---|
| `P-OFB-01` | Offboarding cases | Page | US-OFB-10, 14, 21 | Current mock and target |
| `M-OFB-01` | Create case | Modal | US-OFB-14 | Current mock and target |
| `P-OFB-02` | Case editor | Page | US-OFB-03, 06, 14, 15, 16, 21, 22 | Current mock and target |
| `D-OFB-01` | Prep task | Drawer | US-OFB-14 | Current mock and target |
| `D-OFB-02` | Leaver | Drawer | US-OFB-01, 14 | Current mock and target |
| `D-OFB-03` | Create ticket | Drawer | US-OFB-15, 24 | Current mock and target |
| `M-OFB-02` | View as leaver | Modal | US-OFB-04 | Current mock and target |
| `M-OFB-03` | Publish / errors | Modal | US-OFB-14 | Current mock and target |
| `M-OFB-04` | Close case | Modal | US-OFB-23 | Current mock and target |
| `P-OFB-03` | Resignation requests | Page | US-OFB-01, 02, 13 | Target only |
| `P-OFB-04` | Exit interview | Page | US-OFB-12 | Target only |
| `P-OFB-05` | Offboarding templates | Page | US-OFB-14 | Target only |
| `P-OFB-06` | Leaver portal | Page | US-OFB-04, 13, 17, 18 | Current mock and target |
| `P-OFB-07` | Handover | Page | US-OFB-05, 19 | Current mock and target (content waits for D-OFB-04) |
| `P-OFB-08` | Shared progress | Page | US-OFB-07, 08, 20, 21, 25 | Current mock and target |
| `P-OFB-09` | Ticket inbox | Page | US-OFB-06, 08, 25 | Target (pattern already in Onboarding) |
| `P-OFB-10` | Settlement input | Page | US-OFB-09 | Target only |

## Requirement-to-screen mapping

| Requirement | Primary screen/action |
|---|---|
| US-OFB-14 | `P-OFB-01` → `M-OFB-01` → `P-OFB-02` → `M-OFB-03` |
| US-OFB-15, 24 | `P-OFB-02` In charge block → `D-OFB-03` |
| US-OFB-18 | `P-OFB-06` handover → send to the recipient |
| US-OFB-05, 19 | `P-OFB-07` confirm / question / return, book a session |
| US-OFB-06, 07, 25 | `P-OFB-09` ticket · `P-OFB-08` complete with a result |
| US-OFB-08 | `P-OFB-08` / `P-OFB-09` clearance with outstanding items |
| US-OFB-09 | `P-OFB-10` |
| US-OFB-21, 10 | `P-OFB-01` Overdue column, payment deadline · stepper "!" |
| US-OFB-22 | `P-OFB-02` header, change LWD |
| US-OFB-23 | `P-OFB-02` → `M-OFB-04` |

## Screen hierarchy

```mermaid
flowchart TB
    Login["Sign in"] --> Shell["App shell by role"]
    Shell --> List["P-OFB-01 Offboarding cases"]
    List --> Create["M-OFB-01 Create case"]
    List --> Editor["P-OFB-02 Case editor"]
    Editor --> Leaver["D-OFB-02 Leaver"]
    Editor --> Ticket["D-OFB-03 Create ticket"]
    Editor --> Publish["M-OFB-03 Publish"]
    Editor --> Close["M-OFB-04 Close case"]
    Shell --> Resign["P-OFB-03 Resignation requests"]
    Shell --> Portal["P-OFB-06 Leaver portal"]
    Shell --> Handover["P-OFB-07 Handover"]
    Shell --> Track["P-OFB-08 Shared progress"]
    Shell --> Inbox["P-OFB-09 Ticket inbox"]
    Shell --> Settle["P-OFB-10 Settlement input"]
    Shell --> Forbidden["403"]
```

## Primary task flows

```mermaid
flowchart LR
    A["Request approved / created by HR"] --> B["P-OFB-02 Edit by LWD"] --> C["Assign, tickets"] --> D["Publish"]
    D --> E["Leaver: handover, return assets"]
    D --> F["Back-office: recovery, locking, clearance"]
    E --> G["Recipient confirms → manager confirms"]
    F --> H["LWD: accounts locked 23:59"]
    G --> I["C&B: settlement input ≤ LWD+14 working days"]
    H --> I --> J["M-OFB-04 Close / Close with open items"]
```

| Flow | User | Screens | Story |
|---|---|---|---|
| TF-OFB-01 Create and publish a case | HR | P-OFB-01 → M-OFB-01 → P-OFB-02 → M-OFB-03 | 14, 15 |
| TF-OFB-02 Handover | Leaver → Recipient → Manager | P-OFB-06 → P-OFB-07 → P-OFB-08 | 18, 05, 19 |
| TF-OFB-03 Recovery, locking, clearance | Back-office | P-OFB-09 → P-OFB-08 | 06, 08, 25 |
| TF-OFB-04 Review overdue items before the LWD | HR | P-OFB-01 → P-OFB-02 | 21, 10 |
| TF-OFB-05 Settle, close | C&B → HR | P-OFB-10 → M-OFB-04 | 09, 23 |

## UI/UX state contract

| State | Required behavior |
|---|---|
| Initial loading | Skeleton that follows the layout; AI block "Drafting…" |
| Empty | An explanation + an action (e.g. "No handover items yet. Add ongoing work, documents, and admin rights.") |
| Validation error | Red border, message below the field, focus on the first invalid field |
| API error | Short message, `traceId`, retry button; data is kept |
| Unauthorized | Back to sign-in |
| Forbidden | 403 page; private blocks are hidden, not shown as locked |
| Saving | The primary button shows saving, repeated clicks are blocked |
| Success | A toast says the result and who is informed |
| Destructive confirmation | Close with open items, return an item, withdraw a request: the modal states the consequences |
| Time status | On time / Due soon / Overdue / Done on time / Done late; the leaver sees "Behind schedule" for tasks of other parties |
| Countdown | Case header: working days until the LWD, account locking time, payment deadline |
| Read-only | Closed case: every field is locked |

## Responsive and accessibility rules

- The case table scrolls horizontally with a fixed first column; the leaver portal and the handover screen work at 360 px.
- Drawers/modals trap focus, Esc closes them; the stepper is `tablist`.
- Statuses have text; amounts use the format `1,000,000 VND`; dates `dd/mm/yyyy`, 24-hour time.

## Screen-to-API mapping

| Screen | API operations |
|---|---|
| P-OFB-01, M-OFB-01 | `listOffboardings`, `createOffboarding` |
| P-OFB-02 | `getOffboarding`, `updateOffboarding`, `changeLastWorkingDay`, `createOffboardingStep`, `updateOffboardingStep`, `deleteOffboardingStep`, `createOffboardingOutcome`, `completeOffboardingOutcome`, `reopenOffboardingOutcome`, `publishOffboarding` |
| D-OFB-01 | `createOffboardingPrepTask`, `updateOffboardingPrepTask` |
| D-OFB-02 | `addLeavers`, `updateLeaver`, `calculateEarliestLastWorkingDay` |
| D-OFB-03 | `assignOffboardingStep`, `createOffboardingStepTicket` (+ `listAssigneeAvailability` shared) |
| Documents column | `listOffboardingLibrary`, `listOffboardingExports` |
| M-OFB-04 | `closeOffboarding` |
| P-OFB-03 | `createResignationRequest`, `getResignationRequest`, `decideResignationRequest`, `withdrawResignationRequest` |
| P-OFB-04 | `recordExitInterview`, `getExitInterviewReport` |
| P-OFB-06 | `getMyOffboarding`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`, `recordExitInterview` |
| P-OFB-07 | `getMyHandoverInbox`, `respondHandoverItem`, `scheduleHandoverSession`, `postOffboardingMessage` (report full receipt to the manager) |
| P-OFB-08 | `getOffboardingTracker`, `postOffboardingTaskProgress`, `listOffboardingMessages`, `postOffboardingMessage`, `confirmHandoverComplete`, `submitClearance` |
| P-OFB-09 | `listReturnItems`, `recordAssetReturn`, `listAccessRevocations`, `completeAccessRevocation`, `requestMailForwarding`, `listClearances`, `submitClearance` (+ shared ticket ops) |
| P-OFB-10 | `getSettlementInput`, `sendSettlementInput`, `createOffboardingDocumentDraft`, `issueOffboardingDocument`, `recordDocumentSigned` |

## Current UI versus target V1

- P-OFB-03, 04, 05, 09, 10 are not built yet.
- The handover screen shows links, system names, and suggestions from Jira/Teams/Outlook — this changes if D-OFB-04 confirms confidentiality.
- The assistant on the leaver portal and the handover screen waits for Q-27 / D-OFB-07.
- The demo clock differs between the HR screens (17/11) and shared progress (18/11); sample data is not connected.

## React implementation (hrm-web)

The React version of the ver-2 prototype is in `hrm/src/hrm-web/src`, with sample data and no API calls.

| Screen | Route | Component |
|---|---|---|
| P-OFB-01 | `/offboarding` | `features/offboarding/pages/case-list-page.tsx` |
| P-OFB-02 | `/offboarding/cases/:caseId` | `case-editor-page.tsx` → `features/process-engine/components/process-editor.tsx` |
| P-OFB-06 | `/my-offboarding` | `leaver-portal-page.tsx` |
| P-OFB-07 | `/handover` | `handover-page.tsx` |
| P-OFB-08 | `/offboarding/track/:caseId` | `ofb-tracker-page.tsx` → `features/tracker/journey-tracker.tsx` |

The engine is shared with Onboarding (ADR-009): the configuration `offboarding-config.ts` (LWD anchor, steps by reason for leaving, notice period BR-OFB-01) and `offboarding-tracker-config.tsx` (view permissions `priv`, BR-OFB-12).
