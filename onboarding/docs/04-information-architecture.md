# Information architecture

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY ([module by role](../prototype/module/index.html))

```text
HRM · Onboarding
│
├── Public
│   └── Sign in (employee SSO · temporary account for new hires)
│
└── Authenticated (app shell: header + sidebar, collapsed 64px / open 3/12)
    ├── HR Onboarding
    │   ├── P-ONB-01 Overview (D-1 readiness, overdue)
    │   ├── P-ONB-02 Process list (status filter, Overdue column)
    │   │   └── M-ONB-01 Create process (one person / several people)
    │   ├── P-ONB-03 Process editor
    │   │   ├── Preparation checklist (dropdown) → D-ONB-01 Preparation task
    │   │   ├── Step timeline (stepper) → step content, expected results
    │   │   ├── D-ONB-02 New hire · D-ONB-03 Create ticket
    │   │   ├── M-ONB-02 View as new hire · M-ONB-03 Publish / errors
    │   │   ├── M-ONB-04 Choose a busy person · M-ONB-05 Exported document
    │   │   └── Right column: Imported / Exported documents · assistant (waiting for Q-27)
    │   ├── P-ONB-04 Case of one new hire
    │   ├── P-ONB-07 Orientation, training
    │   └── P-ONB-08 Onboarding templates
    ├── HR Admin
    │   ├── P-ONB-05 Document review queue
    │   └── P-ONB-06 Document review, OCR, verification of originals
    ├── Support staff / lead (M3 ticket platform)
    │   ├── P-ONB-09 Ticket inbox (Mine / Department; Needs response / In progress / Done)
    │   └── P-ONB-10 Execution ticket details (modals for asset code, update, decline)
    ├── Shared by several parties
    │   └── P-ONB-11 Shared tracking (stages, work by party, shared / internal channel)
    ├── New hire (portal)
    │   ├── P-ONB-12 Portal home (next task, to-dos)
    │   ├── P-ONB-13 Submit documents · P-ONB-14 Personal information · P-ONB-15 Policies
    │   └── P-ONB-16 Schedule · P-ONB-17 Contract · P-ONB-18 Quiz
    ├── Direct manager
    │   ├── P-ONB-20 New hires of the team
    │   └── P-ONB-19 Integration plan
    └── 403 / 404
```

Routes: `/onboarding` `/onboarding/processes` `/onboarding/processes/:id?step=` `/onboarding/cases/:id` `/onboarding/review` `/onboarding/review/:caseId` `/onboarding/sessions` `/onboarding/templates` `/tickets?box=mine|dept` `/tickets/:id` `/onboarding/track/:caseId?channel=` `/portal` `/portal/documents` `/portal/profile` `/portal/policies` `/portal/schedule` `/portal/contracts` `/portal/assessments` `/team/onboarding` `/team/onboarding/:caseId/plan` `/403`.

Screen codes follow the code system of the project: `P` page · `D` drawer · `M` modal (corresponds to `SCR-xx` of the template). Drawers and modals have no route of their own; the open state is stored in the query when a link must be shared (`?step=`, `?channel=`).

## Page permissions

| Page | Who can access |
|---|---|
| P-ONB-01, 02, 03, 07, 08 | `ONB_HR` (P-ONB-01, 02 read-only: `ONB_HR_ADMIN`) |
| P-ONB-04 | `ONB_HR`, `ONB_HR_ADMIN`; `LINE_MANAGER` (team, no document photos); `BUDDY` (limited) |
| P-ONB-05, 06 | `ONB_HR_ADMIN`; `ONB_HR` read-only |
| P-ONB-09, 10 | `SUPPORT_STAFF` (own tickets), `SUPPORT_LEAD` (department tickets), other named recipients |
| P-ONB-11 | every role involved in the case; the new hire does not see the internal channel |
| P-ONB-12…18 | `NEW_HIRE` (own); `ONB_HR` view on behalf (logged) |
| P-ONB-19, 20 | `LINE_MANAGER`; new hire, buddy, and HR only view P-ONB-19 |

Details by action: [03-use-cases.md](03-use-cases.md#role--feature-matrix).

## Screen inventory

| Screen ID | Screen | Presentation | Related stories | Status |
|---|---|---|---|---|
| `P-ONB-01` | Overview | Page | US-ONB-04, 15, 41 | Current mock and target |
| `P-ONB-02` | Process list | Page | US-ONB-18, 41 | Current mock and target |
| `M-ONB-01` | Create process | Modal | US-ONB-18 | Current mock and target |
| `P-ONB-03` | Process editor | Page | US-ONB-01, 02, 20, 21, 25, 27, 29, 34, 41 | Current mock and target |
| `D-ONB-01` | Preparation task | Drawer | US-ONB-27, 33 | Current mock and target |
| `D-ONB-02` | New hire | Drawer | US-ONB-18, 19 | Current mock and target |
| `D-ONB-03` | Create ticket | Drawer | US-ONB-24, 28 | Current mock and target |
| `M-ONB-02` | View as new hire | Modal | US-ONB-29 | Current mock and target |
| `M-ONB-03` | Publish / errors | Modal | US-ONB-29 | Current mock and target |
| `M-ONB-04` | Choose a busy person | Modal | US-ONB-21 | Current mock and target |
| `M-ONB-05` | Exported document | Modal | US-ONB-28 | Current mock and target |
| `P-ONB-04` | Case of one new hire | Page | US-ONB-04, 40 | Current mock and target |
| `P-ONB-05` | Document review queue | Page | US-ONB-07 | Current mock and target |
| `P-ONB-06` | Document review, verification | Page | US-ONB-07, 08, 09 | Current mock and target |
| `P-ONB-07` | Orientation, training | Page | US-ONB-13 | Current mock and target |
| `P-ONB-08` | Onboarding templates | Page | US-ONB-01 | Current mock and target |
| `P-ONB-09` | Ticket inbox | Page | US-ONB-22, 23, 41 | Current mock and target |
| `P-ONB-10` | Execution ticket details | Page (panel) | US-ONB-03, 22, 25 | Current mock and target |
| `P-ONB-11` | Shared tracking | Page | US-ONB-31, 41 | Current mock and target |
| `P-ONB-12` | Portal home | Page | US-ONB-05, 26 | Current mock and target |
| `P-ONB-13` | Submit documents | Page | US-ONB-06 | Current mock and target |
| `P-ONB-14…18` | Information, policies, schedule, contract, quiz | Page | US-ONB-05, 12, 14, 17 | Current mock (combined in one page) and target |
| `P-ONB-19, 20` | Integration plan, new hires of the team | Page | US-ONB-11, 12 | Target only |

## Requirement-to-screen mapping

| Requirement | Primary screen/action |
|---|---|
| US-ONB-18, 29 | `P-ONB-02` → `M-ONB-01` → `P-ONB-03` → `M-ONB-03` Publish |
| US-ONB-20 | `P-ONB-03` step → switch on "differs per person" |
| US-ONB-21, 24 | `P-ONB-03` In charge block → `M-ONB-04` → `D-ONB-03` |
| US-ONB-22, 23, 03 | `P-ONB-09` → `P-ONB-10` Accept / Decline / Assign / Record asset code |
| US-ONB-25, 26 | `P-ONB-03` / `P-ONB-10` Done · `P-ONB-12` Confirm |
| US-ONB-27, 33 | `P-ONB-03` checklist → `D-ONB-01` agent command |
| US-ONB-34 | `P-ONB-03` change D0 in the header |
| US-ONB-41, 04, 15 | `P-ONB-01`, `P-ONB-02` Overdue column, stepper "!", `P-ONB-09` badge |
| US-ONB-06, 07, 08, 09 | `P-ONB-13` → `P-ONB-05` → `P-ONB-06` |
| US-ONB-31 | `P-ONB-11` shared / internal channel |

## Screen hierarchy

```mermaid
flowchart TB
    Login["Sign in"] --> Shell["App shell by role"]
    Shell --> Dash["P-ONB-01 Overview"]
    Shell --> List["P-ONB-02 Process list"]
    List --> Create["M-ONB-01 Create process"]
    List --> Editor["P-ONB-03 Process editor"]
    Editor --> Prep["D-ONB-01 Preparation task"]
    Editor --> Person["D-ONB-02 New hire"]
    Editor --> Ticket["D-ONB-03 Create ticket"]
    Editor --> Publish["M-ONB-03 Publish"]
    Shell --> Review["P-ONB-05 → P-ONB-06 Document review"]
    Shell --> Inbox["P-ONB-09 Ticket inbox → P-ONB-10"]
    Shell --> Track["P-ONB-11 Shared tracking"]
    Shell --> Portal["P-ONB-12 New hire portal → P-ONB-13…18"]
    Shell --> Team["P-ONB-20 → P-ONB-19 Integration plan"]
    Shell --> Forbidden["403"]
```

## Primary task flows

```mermaid
flowchart LR
    A["P-ONB-02 Open the list"] --> B["Filter by status / Overdue"] --> C["P-ONB-03 Open a process"]
    C --> D["Edit steps, assign, create tickets"] --> E["Client validation"] --> F["API validation"]
    F -->|Success| G["Update stepper, timeStatus; toast"]
    F -->|Field error| D
    F -->|409 ASSIGNEE_BUSY| H["M-ONB-04 confirm a busy person"]
    F -->|422 PUBLISH_VALIDATION_FAILED| I["M-ONB-03 list of errors"]
    F -->|401| J["Back to sign-in"]
    F -->|403| K["403"]
```

| Flow | User | Screens | Story |
|---|---|---|---|
| TF-ONB-01 Plan and publish a batch | HR | P-ONB-02 → M-ONB-01 → P-ONB-03 → M-ONB-02 → M-ONB-03 | 18, 19, 20, 29 |
| TF-ONB-02 Assign a person by availability | HR | P-ONB-03 → M-ONB-04 → D-ONB-03 | 21, 24 |
| TF-ONB-05 Receive and complete a ticket | Support | P-ONB-09 → P-ONB-10 | 03, 22, 23, 25 |
| TF-ONB-06 The new hire prepares before day one | New hire | P-ONB-12 → 13 → 15 → 16 | 05, 06, 17, 26 |
| TF-ONB-07 Review overdue work and D-1 readiness | HR | P-ONB-01 → P-ONB-03 | 04, 15, 41 |
| TF-ONB-10 Review documents | HR Admin | P-ONB-05 → P-ONB-06 | 07, 08, 09 |

All of TF-ONB-01…10: [information-architecture.md](../information-architecture.md#6-main-task-flows).

## UI/UX state contract

| State | Required behavior |
|---|---|
| Initial loading | Skeleton with the real layout; the AI block shows "Drafting…" |
| Empty | Explanation + next action (for example "No processes yet. Choose a type above to create one.") |
| Validation error | Red border, message below the field, focus on the first invalid field; the drawer/modal stays open |
| API error | Short message, reference code (`traceId`), retry button; entered data is kept |
| Unauthorized | Back to sign-in, the return URL is kept |
| Forbidden | 403 page; inside a page the block is hidden, not shown as locked |
| Saving | The primary button shows the saving state and blocks repeated clicks |
| Success | Short toast with the result and who was notified |
| Destructive confirmation | Modal states the consequence (remove a person → recovery; reopen a result → logged); the confirm button names the exact action |
| Time status | Badge with text: On time (`draft`), Due soon (`pending`), Overdue (`overdue`), Done on time (`done`), Done late (`returned`); the stepper adds a red "!" when overdue |
| AI | Block "AI suggestion" in sapphire, buttons Apply / Skip |
| Read-only | Completed process: all fields are locked, Publish is hidden |

Table of business states (process, person in charge of a step, result, ticket, document): [information-architecture.md section 7.2](../information-architecture.md#72-business-states-and-their-display).

## Responsive and accessibility rules

- Wide tables (process list, per person) scroll horizontally in their own container with a fixed first column; < 1000 px the ticket inbox changes to one column.
- Drawer/modal: focus trap, Esc closes, focus returns to the opening button; the stepper is a `tablist`, arrow keys change the step.
- Every field has a label; states have text, not only color; dates `dd/mm/yyyy`, 24-hour times; the new hire portal works at 360 px.

## Screen-to-API mapping

| Screen | API operations |
|---|---|
| P-ONB-01 | `getReadinessBoard` |
| P-ONB-02, M-ONB-01 | `listProcesses`, `createProcess` |
| P-ONB-03 | `getProcess`, `updateProcess`, `changeProcessStartDate`, `createStep`, `updateStep`, `deleteStep`, `setStepVariants`, `createOutcome`, `completeOutcome`, `reopenOutcome`, `publishProcess` |
| D-ONB-01 | `createPrepTask`, `updatePrepTask`, `requestAiSuggestion`, `applyAiSuggestion` |
| D-ONB-02 | `addProcessPeople`, `importProcessPeople`, `updateProcessPerson`, `removeProcessPerson` |
| D-ONB-03, M-ONB-04 | `listAssigneeAvailability`, `assignStep`, `createStepTicket` |
| Documents column, M-ONB-05 | `listLibraryItems`, `uploadLibraryItem`, `listExportedDocuments` |
| P-ONB-04 | `getCase`, `createMailDraft`, `sendMail`, `closeCase` |
| P-ONB-05, 06 | `listReviewQueue`, `getDocumentReview`, `confirmDocumentField`, `acceptDocument`, `requestDocumentSupplement`, `verifyOriginalDocument` |
| P-ONB-07 | `createSession`, `recordAttendance` |
| P-ONB-08 | `listTemplates`, `createTemplate`, `updateTemplate` |
| P-ONB-09, 10 | `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeOutcome`, `completeTicket` |
| P-ONB-11 | `getCase`, `listTrackMessages`, `postTrackMessage`, `pinTrackMessage` |
| P-ONB-12…18 | `getMyPortal`, `recordConsent`, `uploadDocument`, `updateDocumentFields`, `submitDocuments`, `acknowledgePolicy`, `acknowledgeOutcome` |
| P-ONB-19, 20 | `getIntegrationPlan`, `updateIntegrationPlan` |

## Current UI versus target V1

- P-ONB-01, 04, 07, 08 already use app shell v2 (prototype ver-2, React version).
- The prototype simulates the other side (links "Simulate: …"), the demo clock is fixed; the target uses the server clock and `timeStatus` from the API.
- The assistant chat (P-ONB-03) and the questions and answers on the portal (P-ONB-12) wait for Q-27; if BR-COM-04 stays, they are replaced by a button "Check plan" and an FAQ.
- The card "Next task" on the portal is not a formal requirement yet (F-ONB-29 OPEN).
- TODO before the API integration: decide the Due soon threshold; decide the source of availability (Q-28); badge color of execution tickets (DS-01).

## React implementation (hrm-web)

The React version of prototype ver-2 is in `hrm/src/hrm-web/src`, with sample data and no API calls yet.

| Screen | Route | Component |
|---|---|---|
| P-ONB-01 | `/onboarding` | `features/onboarding/pages/onboarding-dashboard-page.tsx` |
| P-ONB-02, M-ONB-01 | `/onboarding/processes` | `process-list-page.tsx` |
| P-ONB-03 | `/onboarding/processes/:processId` | `process-editor-page.tsx` → `features/process-engine/components/process-editor.tsx` |
| P-ONB-04 | `/onboarding/cases/:caseId` | `case-detail-page.tsx` |
| P-ONB-05, 06 | `/onboarding/review` | `document-review-page.tsx` |
| P-ONB-07 | `/onboarding/sessions` | `sessions-page.tsx` |
| P-ONB-08 | `/onboarding/templates` | `templates-page.tsx` |
| P-ONB-09, 10 | `/tickets` | `ticket-inbox-page.tsx` |
| P-ONB-11 | `/onboarding/track/:caseId` | `onb-tracker-page.tsx` → `features/tracker/journey-tracker.tsx` |
| P-ONB-12…18 | `/portal` | `new-hire-portal-page.tsx` |

The process editor and the shared tracking screen are shared with Offboarding (ADR-009): `features/process-engine` (configuration `onboarding-config.ts`) and `features/tracker` (configuration `onboarding-tracker-config.tsx`).
