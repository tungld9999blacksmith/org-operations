# Permission Matrix — Role × Operation × Data Scope (Onboarding)

> Design status: TARGET V1 · Implementation status: PARTIAL (every endpoint enforces its roles and the data scope; roles still come from the token claims, not from the HRM database — ADR-016)

The backend is the authorization boundary (NFR-SEC-02). The UI hides what a role cannot do, but every rule below is checked again in the API.

Sources:

- Business view (who does what): [03-use-cases.md § Role × feature matrix](03-use-cases.md#role--feature-matrix).
- Page access: [04-information-architecture.md § Page permissions](04-information-architecture.md#page-permissions).
- Operation view (this file): generated from `x-roles` and `x-scope` in [openapi.yaml](api/openapi.yaml). To change a permission, edit the contract and run the generator; do not edit the generated block.

```bash
# from hrm/
node tools/docs/gen-permissions.mjs onboarding/docs/api/openapi.yaml onboarding/docs/permissions.md
node tools/docs/gen-permissions.mjs onboarding/docs/api/openapi.yaml onboarding/docs/permissions.md --check   # CI
```

## 1. Roles

One person can hold several roles (for example a line manager who is also a buddy). Roles come from `sys_user_role`; the new-hire role is a temporary portal account (NFR-SEC-04).

| Role | UI name | Typical holder |
|---|---|---|
| `ONB_HR` | HR Onboarding | HR staff who build, publish and run processes |
| `ONB_HR_ADMIN` | HR Admin | Staff who check documents, OCR results and originals |
| `NEW_HIRE` | New hire | Candidate who accepted the offer; temporary portal account |
| `LINE_MANAGER` | Direct manager | Manager of the new hire's team |
| `BUDDY` | Buddy | Colleague assigned to guide the new hire |
| `SUPPORT_STAFF` | IT · Administration · Security · C&B · L&D | Receives and completes execution tickets |
| `SUPPORT_LEAD` | Department lead | Dispatches department tickets to members |

The AI agent is not a role. It runs with the permissions of the user who calls it (NFR-AI-06) and writes nothing until the user applies the suggestion (BR-COM-02).

## 2. Data scopes

| Scope | Meaning | Filter applied in the query |
|---|---|---|
| `own` | Records about the caller | `case.process_person.user_id = caller` (new hire), `ticket.assignee_id = caller` (ticket) |
| `assigned` | Items assigned to the caller | `outcome.assignee_ref = caller`, `prep_task.assignee_ref = caller`, `ticket.assignee_id = caller` |
| `team` | New hires whose manager is the caller | `process_person.manager_id = caller` |
| `mentee` | New hires the caller is buddy for | `integration_plan.buddy_id = caller` |
| `dept` | Items sent to the caller's department | `ticket.department_id ∈ caller departments` (lead only) |
| `on behalf (log)` | HR acts for the new hire; the action is audited with `on_behalf = true` | Same as `all`, plus audit |
| `all` | Every record of the module | No row filter |

A record outside the caller's scope returns `404 NOT_FOUND`, not `403`, so the API does not reveal that the record exists (see [threat model T-03](security/threat-model.md)).

## 3. Data that never crosses roles

- Line managers and buddies never see document images, health certificates or CVs of the new hire (see [03-use-cases.md](03-use-cases.md#role--feature-matrix)).
- New hires never see the internal channel of the shared tracker (`channel = INTERNAL`).
- C&B support staff see only the document types C&B needs (bank account, tax code).
- Every view of a document image is logged (NFR-SEC-03).

## 4. Matrix by operation

<!-- BEGIN GENERATED: permissions -->

Generated from `onboarding/docs/api/openapi.yaml` by `tools/docs/gen-permissions.mjs`. 67 operations, 7 roles. Do not edit this block by hand.

✓ = the role may call the operation. The data the call may touch is limited by the scope column; `all` = single-role operation with no row filter. **not declared** = several roles may call it but the contract has no `x-scope`: the scope rule must be added to openapi.yaml (see PERM-*-Q in the open questions).

### `/onboarding/templates`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listTemplates` — List templates | ✓ |  |  |  |  |  |  | all |
| `createTemplate` — Create a template version | ✓ |  |  |  |  |  |  | all |
| `updateTemplate` — Save a new version of a template | ✓ |  |  |  |  |  |  | all |

### `/onboarding/processes`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listProcesses` — List processes with overdue counts | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `createProcess` — Create a process (single or batch) from a template | ✓ |  |  |  |  |  |  | all |
| `getProcess` — Get a process with steps, outcomes, prep tasks and time status | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `updateProcess` — Update process name or notes | ✓ |  |  |  |  |  |  | all |
| `changeProcessStartDate` — Change D0; open due dates move by working days (BR-ONB-03) | ✓ |  |  |  |  |  |  | all |
| `publishProcess` — Validate and publish; creates one case per new hire (BR-ONB-01, 16) | ✓ |  |  |  |  |  |  | all |
| `addProcessPeople` — Add new hires | ✓ |  |  |  |  |  |  | all |
| `importProcessPeople` — Extract new hires from a file (Excel, CSV, PDF via OCR) | ✓ |  |  |  |  |  |  | all |
| `updateProcessPerson` — Update a new hire | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `removeProcessPerson` — Remove a no-show; close open tickets, create return tickets (BR-ONB-12) | ✓ |  |  |  |  |  |  | all |
| `createStep` — Add a step | ✓ |  |  |  |  |  |  | all |
| `updateStep` — Update time, place, new-hire action, documents | ✓ |  |  |  |  |  |  | all |
| `deleteStep` — Soft-delete a step of a draft process | ✓ |  |  |  |  |  |  | all |
| `setStepVariants` — Set per-person values (BR-ONB-18) | ✓ |  |  |  |  |  |  | all |
| `assignStep` — Assign a step to a department or a person | ✓ |  |  |  |  |  |  | all |
| `createStepTicket` — Create a custom execution ticket, optionally with email (BR-ONB-10, 19) | ✓ |  |  |  |  |  |  | all |
| `createOutcome` — Add an outcome to a step | ✓ |  |  |  |  |  |  | all |
| `createPrepTask` — Add a preparation task | ✓ |  |  |  |  |  |  | all |
| `listLibraryItems` — Imported documents and where they are used | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `uploadLibraryItem` — Import a document | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `getLibraryFile` — Download a file of the library | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `listExportedDocuments` — Exported tickets, emails, AI content with creator and AI flag (BR-ONB-19) | ✓ | ✓ |  |  |  |  |  | **not declared** |

### `/onboarding/assignees`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listAssigneeAvailability` — Free/busy of candidate assignees for a time window | ✓ |  |  |  |  |  |  | all |

### `/onboarding/outcomes`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `completeOutcome` — Mark an outcome done (BR-ONB-15) | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |  | assigned \| dept \| all (ONB_HR) |
| `reopenOutcome` — Reopen a done outcome | ✓ |  |  |  |  |  |  | all |
| `acknowledgeOutcome` — New hire confirms an outcome assigned to new hires |  |  |  |  |  |  | ✓ | own |

### `/onboarding/prep-tasks`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `updatePrepTask` — Assign, mark done, mark not applicable with reason (BR-ONB-04) | ✓ | ✓ | ✓ |  | ✓ |  | ✓ | assigned \| all (ONB_HR) |

### `/tickets/execution`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listMyTickets` — Inbox of execution tickets (mine or my department) |  |  | ✓ |  | ✓ | ✓ |  | **not declared** |
| `acceptTicket` — Accept a ticket addressed to me |  |  | ✓ |  | ✓ | ✓ |  | own |
| `declineTicket` — Decline with a reason |  |  | ✓ |  | ✓ | ✓ |  | own |
| `dispatchTicket` — Department lead assigns a member |  |  |  |  |  | ✓ |  | dept |
| `postTicketProgress` — Post a progress update visible to HR and the tracker |  |  |  |  | ✓ | ✓ |  | assigned \| dept |
| `completeTicket` — Complete; issuance tickets require asset codes (BR-ONB-05) |  |  |  |  | ✓ | ✓ |  | assigned \| dept |

### `/onboarding/board`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `getReadinessBoard` — Readiness D-1 and overdue items in caller scope | ✓ | ✓ | ✓ |  |  |  |  | **not declared** |

### `/onboarding/cases`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `getCase` — Get a case with phases, items per party, time status | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | own \| team \| mentee \| assigned \| all |
| `closeCase` — Close a case and create probation review reminder (BR-ONB-14) | ✓ |  |  |  |  |  |  | all |
| `listTrackMessages` — Messages of the shared tracker; internal channel hidden from new hires | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **not declared** |
| `postTrackMessage` — Post a message | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **not declared** |
| `pinTrackMessage` — Pin key information | ✓ |  |  |  |  |  |  | all |
| `createMailDraft` — Draft a mail from a template; AI tone optional | ✓ |  |  |  |  |  |  | all |
| `sendMail` — Send a mail; only on explicit HR action (BR-ONB-10) | ✓ |  |  |  |  |  |  | all |
| `getIntegrationPlan` — Get the department integration plan | ✓ |  | ✓ | ✓ |  |  | ✓ | own \| team \| mentee \| all |
| `updateIntegrationPlan` — Line manager writes the 30-60-90 plan |  |  | ✓ |  |  |  |  | team |

### `/onboarding/review`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listReviewQueue` — Queue of cases with documents to review | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `getDocumentReview` — Documents, fields with confidence, flags (never the word "forged", BR-DOC-08) | ✓ | ✓ |  |  |  |  |  | **not declared** |

### `/onboarding/documents`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `confirmDocumentField` — Confirm or correct a field; keeps OCR and final value (BR-DOC-03, 11) |  | ✓ |  |  |  |  |  | all |
| `getDocumentFile` — Open the uploaded file; every view is written to the audit log (NFR-SEC-03) | ✓ | ✓ |  |  |  |  | ✓ | NEW_HIRE own \| all |
| `acceptDocument` — Accept when no unresolved flags (BR-DOC-04) |  | ✓ |  |  |  |  |  | all |
| `requestDocumentSupplement` — Ask the new hire to re-submit |  | ✓ |  |  |  |  |  | all |
| `verifyOriginalDocument` — Mark original verified and returned (BR-DOC-05, 06) |  | ✓ |  |  |  |  |  | all |

### `/portal/me`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `getMyPortal` — My next step, to-dos, schedule, documents |  |  |  |  |  |  | ✓ | own |

### `/portal/consent`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `recordConsent` — Record consent to personal data processing (BR-DOC-01) |  |  |  |  |  |  | ✓ | own |

### `/portal/documents`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `uploadDocument` — Upload a document; OCR runs (≤15 s or background) | ✓ | ✓ |  |  |  |  | ✓ | own \| on behalf (log) |
| `updateDocumentFields` — New hire corrects extracted values before submit |  |  |  |  |  |  | ✓ | own |
| `submitDocuments` — Submit documents for review; deferred items need a due date (BR-DOC-07) |  |  |  |  |  |  | ✓ | own |

### `/portal/policies`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `acknowledgePolicy` — Confirm a policy has been read |  |  |  |  |  |  | ✓ | own |

### `/onboarding/sessions`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listSessions` — Sessions in a period | ✓ |  |  |  | ✓ |  |  | **not declared** |
| `createSession` — Create an orientation session | ✓ |  |  |  | ✓ |  |  | ONB_HR \| L&D |
| `recordAttendance` — Record attendance and assessment results (BR-ONB-13) | ✓ |  |  |  | ✓ |  |  | **not declared** |

### `/ai/suggestions`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `requestAiSuggestion` — Request an AI suggestion; nothing changes until apply (BR-COM-02) | ✓ | ✓ |  |  |  |  |  | **not declared** |
| `applyAiSuggestion` — Apply a suggestion through the owning component | ✓ | ✓ |  |  |  |  |  | **not declared** |

### `/organization/departments`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listDepartments` — Departments, to choose a department by name | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **not declared** |

### `/notifications`

| Operation | `ONB_HR` | `ONB_HR_ADMIN` | `LINE_MANAGER` | `BUDDY` | `SUPPORT_STAFF` | `SUPPORT_LEAD` | `NEW_HIRE` | Scope (`x-scope`) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|---|
| `listMyNotifications` — Notifications of the caller, newest first | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | own |
| `markNotificationRead` — Mark a notification as read | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | own |

<!-- END GENERATED: permissions -->

## 5. Open questions

| ID | Question | Status |
|---|---|---|
| PERM-ONB-Q1 | Does `ONB_HR_ADMIN` need write access to `updateProcessPerson` beyond fixing identity fields? The contract allows it; the business matrix does not list it. | Open |
| PERM-ONB-Q2 | Can a department lead see tickets of other departments that work on the same case (read-only)? Currently no. | Open |
| PERM-ONB-Q3 | Add `x-scope` to the multi-role reads that need a row filter: `listMyTickets` (`own \| dept`), `getReadinessBoard` (`team` for `LINE_MANAGER`), `listTrackMessages` and `postTrackMessage` (same scope as `getCase`; `INTERNAL` channel excluded for `NEW_HIRE`). Operations shared only by `ONB_HR` and `ONB_HR_ADMIN` are `all` and need no change. | Open — contract change |
