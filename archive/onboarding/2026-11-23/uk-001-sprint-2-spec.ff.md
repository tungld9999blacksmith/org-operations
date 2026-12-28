# Functional Specification — Prepare and publish an onboarding process

> Functional specification for the feature **FEAT-ONB-001**, Sprint 2 (I2 Onboarding process).
>
> **Principle:** describes how the feature must work from the business point of view. HTTP details are in the [API spec](uk-001-sprint-2-spec.api.md), the UI in the [Frontend spec](uk-001-sprint-2-spec.fe.md), data in the [Entity spec](uk-001-sprint-2-spec.entity.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-ONB-001` (= F-ONB-01, 02, 18, 20, 27, 29, 34 trong [02-features](../02-features.md)) |
| Feature Name | Prepare and publish an onboarding process |
| Document Version | `v1.0` |
| Status | `Draft` |
| Product / Project | HRM · Onboarding |
| Business Owner | Human Resources (HR Onboarding) |
| Author | Project owner (single developer) |
| Reviewer | Human Resources |
| Stakeholders | HR, HR Admin, back office (IT, Administration, C&B, L&D), direct manager |
| Created Date | `2026-11-22` |
| Updated Date | `2026-11-22` |
| Related PRD | [onboarding-prd.md](../../onboarding-prd.md) |
| Related Frontend Spec | [uk-001-sprint-2-spec.fe.md](uk-001-sprint-2-spec.fe.md) |
| Related API Spec | [uk-001-sprint-2-spec.api.md](uk-001-sprint-2-spec.api.md) |
| Related Design / Figma | Prototype ver-2 `prototype/module/hr.html`; React `hrm-web/src/features/onboarding/pages/process-editor-page.tsx` |
| Related GitHub Issue | Not created |

---

# 2. Feature Overview

## 2.1 Feature Description

HR creates an onboarding process for one person or for a batch of people with the same start date (D0). Steps and required outcomes are generated from the template in effect; HR adjusts the steps (time, location, new hire tasks), turns on the values that "values per person", assigns tasks in the preparation checklist, and then publishes. Publishing checks the conditions, opens a case for each person, sends the remaining tickets, and calculates the due date of every task.

## 2.2 Business Objective

Reduces repeated planning for each new hire (G8) and ensures that every party receives its work at the same time with clear due dates (G1, G7).

## 2.3 User Objective

HR has a complete onboarding plan with the right D0, published once for the whole batch, and knows immediately which steps lack information.

## 2.4 Business Value

- A batch of 10 people is planned once instead of ten times.
- Due dates are calculated automatically by working days; a D0 change needs no manual edits.
- A plan without people, without locations, or with a declined step cannot be published.

---

# 3. Scope

## 3.1 In Scope

- Create a process for one or several people from a template (US-ONB-01, 18).
- Add, edit, delete steps; turn on different values per person (US-ONB-20).
- Preparation checklist: add tasks, assign people, mark as done, Not applicable with a reason (US-ONB-27).
- Change D0 and move every open due date (US-ONB-34).
- Publish with checks (US-ONB-29), open a case for each person (US-ONB-02, case opening part).
- Time status on steps, outcomes, preparation tasks (US-ONB-41, display part).

## 3.2 Out of Scope

- Assigning people by free calendar slots, custom tickets, accepting/declining tickets — [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md).
- Importing new hires from eHiring, Excel, OCR (US-ONB-19, P2).
- AI assistant that checks conflicts (US-ONB-30, waiting for Q-27) and the checklist agent ([AI-ONB-001](aa-001-sprint-4-spec.agent.md)).
- Automatic reminders and escalation (US-ONB-15, Sprint 4).

---

# 4. Actors & Stakeholders

## 4.1 Actors

| Actor | Type | Responsibility |
| --- | --- | --- |
| HR Onboarding (`ONB_HR`) | User | Create, edit, change D0, publish the process |
| HR Admin (`ONB_HR_ADMIN`) | User | View the process; edit new hire information |
| Preparation task assignee | User | Marks their own preparation tasks as done |
| HRM backend | System | Generates steps from the template, calculates due dates, checks publishing, opens cases |
| Ticket platform M3 | System | Receives the step tickets on publishing |

## 4.2 Stakeholders

| Stakeholder | Organization / Team | Interest / Responsibility |
| --- | --- | --- |
| Head of Human Resources | HR | A correct, complete, on-time plan |
| Back office | IT, Administration, C&B, L&D | Clear tasks with enough time to prepare |
| Direct manager | The new hire’s department | The new hire is ready on the first day |

---

# 5. User Story

## US-ONB-18

**As a** HR
**I want to** create one process for a whole batch of new hires with the same D0
**So that** I do not repeat the work for each person

### Additional User Stories

- `US-ONB-01`: steps and tasks are generated from the template by position.
- `US-ONB-20`: steps have different values per person (equipment, size, department).
- `US-ONB-27`: assign preparation checklist tasks to individuals.
- `US-ONB-29`: publish a process with error checks.
- `US-ONB-34`: change D0 and every due date moves with it.
- `US-ONB-41`: each step and task shows its time status.

---

# 6. Use Case

## UC-ONB-13 — Prepare and publish a process

### 6.1 Use Case Description

HR prepares an onboarding plan on a timeline for one or more new hires and publishes it so that every party can start.

### 6.2 Primary Actor

HR Onboarding.

### 6.3 Supporting Actors / Systems

- Ticket platform M3.
- Company working calendar (`shared_work_calendar`).

### 6.4 Trigger

A new hire has accepted an offer and has a start date.

### 6.5 Preconditions

- HR is signed in with the role `ONB_HR`.
- At least one onboarding template is in effect.
- D0 is after today.

### 6.6 Postconditions

- The process is in `RUNNING`, has `publishedAt`.
- Each new hire has exactly one case `onb_case` in `PREPARING`.
- Every step, outcome, and preparation task has `dueAt`.
- Steps with an assignee but no ticket yet are sent a ticket with the per-person value table.

---

# 7. User Flow

## 7.1 Main User Flow

```mermaid
flowchart TD
    A[Process list P-ONB-02] --> B[Select One person / Several people]
    B --> C[M-ONB-01: name, D0]
    C --> D[The system generates steps from the template]
    D --> E[P-ONB-03: add new hires, adjust steps, checklist]
    E --> F{Press Publish}
    F -->|Errors| G[Dialog lists the errors and points to the steps]
    G --> E
    F -->|Valid| H[Process RUNNING, cases open, tickets sent]
```

## 7.2 Flow Description

| Step | Actor | Action / Event | System Response | Result |
| --- | --- | --- | --- | --- |
| 1 | HR | Select the process type, enter the name and D0 | Check that D0 is after today; pick the template in effect | Process `DRAFT` with steps from the template |
| 2 | HR | Add new hires (full name, job title, department, manager) | Save the person and link them to step "New hire profiles" | The person is in `ACTIVE` |
| 3 | HR | Edit steps, turn on per-person values | Recalculate `dueAt` of the step | Step updated |
| 4 | HR | Add and assign preparation tasks | Calculate `dueAt` from the offset | The task has a due date and an owner |
| 5 | HR | Press Publish | Check BR-ONB-16, open cases, send tickets | `RUNNING` or a list of errors |

---

# 8. Screen / UI Flow

## 8.1 Screen Flow

```text
[P-ONB-02 Process list]
    |
    +--> [M-ONB-01 Create process] --> [P-ONB-03 Edit process]
                                        |
                                        +--> [M-ONB-03 Publish errors]
                                        +--> [View as new hire (preview)]
```

## 8.2 Screen List

| Screen ID | Screen Name | Purpose | Entry From | Exit To |
| --- | --- | --- | --- | --- |
| `P-ONB-02` | Process list | View, filter, create processes | Menu "Process onboarding" | `M-ONB-01`, `P-ONB-03` |
| `M-ONB-01` | Create process | Enter the name, D0 | `P-ONB-02` | `P-ONB-03` |
| `P-ONB-03` | Edit process | New hires, steps, checklist, publish | `P-ONB-02`, `M-ONB-01` | `M-ONB-03`, `P-ONB-02` |
| `M-ONB-03` | Publish errors | Lists the BR-ONB-16 errors | `P-ONB-03` | `P-ONB-03` (step with the error) |

## 8.3 Screen / UI Reference

### P-ONB-03 — Edit process

**Purpose** Complete the plan before publishing.

**Main UI** Header (name, status, type, D0, working days left, View as new hire, Save draft, Publish); Preparation checklist; Step timeline (stepper with the groups Initial steps / Before the first day / First day / First week); step details; Document library.

**Business Meaning** One screen holds the whole plan of the batch; each step is a milestone with a due date and a responsible person.

**User Action** Edit steps, add people, assign tasks, change D0, publish.

**System Behavior** Due dates and time status are returned by the backend; the Publish button exists only in `DRAFT`, in `RUNNING` is "Update the".

**Design Reference** React `process-editor.tsx`; prototype `hr.html` ver-2.

---

# 9. Main Flow

## 9.1 Happy Path

1. HR opens P-ONB-02, selects "Onboard several people", enters "Batch 01/12/2026 · Technology Division", D0 01/12/2026.
2. The system creates the process `DRAFT`, generates 11 steps and 9 preparation tasks from the template "Technology Division · Hanoi" version in effect.
3. HR adds 3 new hires, turns on "values per person" for step "Prepare equipment" and enters the machine configuration of each person.
4. HR checks that every step has a location and presses Publish.
5. Process `RUNNING`; each person has one case; the equipment ticket with the configuration table is sent to IT.

---

# 10. Alternative Flow

## AF-001 — Change D0 after publishing

**Condition** A new hire postpones the start date.

**Flow**

1. HR changes the date in the P-ONB-03 header.
2. The system moves every open due date by working days; finished due dates stay the same.
3. Open tickets get new due dates; every party is notified.

**Expected Result** The timeline and the time status follow the new D0.

## AF-002 — Process for one person

**Condition** HR selects "Onboard one person".

**Flow** Same as the happy path, but only one person can be added; there is no per-person value column.

**Expected Result** Process `SINGLE` `RUNNING` with one case.

---

# 11. Exception Flow

## EF-001 — Publish when the conditions are not met

**Condition** No valid new hire, a step without a location, or a declined step.

**System Behavior** The status does not change; returns the list of BR-ONB-16 errors, each linked to a step or a person.

**User Experience** The M-ONB-03 dialog lists the errors; selecting an error goes to the matching step.

**Recovery** Fix the errors and press Publish again.

## EF-002 — The new hire has an open case in another process

**Condition** The same person (by email) has an open onboarding case.

**System Behavior** Publishing is refused with `CASE_ALREADY_OPEN` (BR-ONB-01).

**User Experience** The message names the person and the open process.

**Recovery** Remove the person from one of the two processes.

## EF-003 — Two people edit at the same time

**Condition** Someone else saved the process after HR opened it.

**System Behavior** Saving is refused (mismatch of `version`).

**User Experience** Message "The process has just been updated, reload to continue".

**Recovery** Reload and apply the change again.

---

# 12. Business Rules

## BR-ONB-01 — One open case per new hire

**Rule** Each new hire has exactly one open onboarding case. **Condition** On publishing. **Expected Behavior** Refuse when there is already an open case. **Priority** High

## BR-ONB-02 — Template by effective date

**Rule** Steps are generated from the template in effect on the process creation date; a template change does not affect running processes. **Priority** High

## BR-ONB-03 — Due dates in working days relative to D0

**Rule** Due dates are calculated in working days relative to D0; when D0 changes, open due dates move with it. **Priority** High

## BR-ONB-04 — Not applicable needs a reason

**Rule** A mandatory preparation task moves to "Not applicable" only with a reason. **Priority** Medium

## BR-ONB-16 — Publish conditions

**Rule** At least one new hire has a full name, job title, and department; every step has a location; no step is declined. **Priority** High

## BR-ONB-18 — Per-person value table with the ticket

**Rule** The ticket of a step with "values per person" always includes the per-person value table. **Priority** High

## BR-ONB-20 — The system calculates the time status

**Rule** Steps, outcomes, and preparation tasks have `dueAt` and a time status On time / Due soon / Overdue / Done on time / Done late calculated by the backend. **Priority** High

---

# 13. State / Status

## 13.1 State List

| State | Meaning | Entry Condition | Exit Condition |
| --- | --- | --- | --- |
| `DRAFT` | Draft, visible to HR only | Process created | Published successfully |
| `RUNNING` | Running, every party is working | Published | Every case closed or cancelled |
| `DONE` | Completed | Every case `CLOSED` / `CANCELLED` | — |

## 13.2 State Transition

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> RUNNING: publishProcess (BR-ONB-16 passes)
    RUNNING --> RUNNING: changeProcessStartDate, edit steps
    RUNNING --> DONE: every case closed
    DONE --> [*]
```

---

# 14. Data Requirements

## 14.1 Required Data

| Data | Type | Required | Description | Source |
| --- | --- | ---: | --- | --- |
| Process name | `string` | Yes | Up to 200 characters | HR |
| Type | `enum` | Yes | `SINGLE`, `BATCH` | HR |
| D0 | `date` | Yes | After today | HR |
| New hire: full name, email, job title, department, manager | `string`, `id` | Yes (on publishing) | Minimum information BR-ONB-16 | HR |
| Step: title, date (offset), time, location, new hire tasks | mixed | Yes (location on publishing) | One milestone in the timeline | Template / HR |

## 14.2 Data Dependency

| Data / Entity | Why Needed | Read / Write | Owner |
| --- | --- | --- | --- |
| `onb_template` | Generate steps | Read | Onboarding |
| `shared_work_calendar` | Calculate working-day due dates | Read | HRM |
| `onb_process`, `onb_step`, `onb_outcome`, `onb_prep_task` | Plan | Write | Onboarding |
| `onb_case` | Individual cases | Write | Onboarding |
| `tkt_ticket` | Remaining tickets on publishing | Write (through M3) | Ticket M3 |

---

# 15. Business Error & Edge Cases

| Case ID | Scenario | Expected Business Behavior | User Outcome |
| --- | --- | --- | --- |
| `EDGE-001` | D0 falls on a non-working day | Allowed with a warning; D-x due dates still count working days | A warning shows next to D0 |
| `EDGE-002` | The template gets a new version after the process is created | The process keeps the generated steps | No change |
| `EDGE-003` | Deleting a step that has a ticket | Not allowed in `RUNNING`; only a soft delete in `DRAFT` | Message that the ticket must be cancelled first |
| `EDGE-004` | The new D0 makes an overdue task on time again | Recalculated from the new D0; the time status changes | The badge updates |
| `EDGE-005` | A batch with 0 new hires | Cannot be published | BR-ONB-16 error |

---

# 16. Permissions & Access

## 16.1 Access Matrix

| Role / Actor | View | Create | Update | Delete | Notes |
| --- | ---: | ---: | ---: | ---: | --- |
| `ONB_HR` | ✅ | ✅ | ✅ | ✅ (steps in DRAFT) | Publish, change D0 |
| `ONB_HR_ADMIN` | ✅ | ❌ | New hire information only | ❌ | |
| `SUPPORT_STAFF`, `LINE_MANAGER`, `NEW_HIRE` | ❌ editor | ❌ | Assigned preparation tasks | ❌ | Through `updatePrepTask` |

## 16.2 Business Authorization Rules

## React implementation (hrm-web) `ONB_HR` The React version of prototype ver-2 is in `createProcess`, `updateProcess`, `createStep`, `updateStep`, `setStepVariants`, `createPrepTask`, `publishProcess`, `changeProcessStartDate` (AC-UC-ONB-13).
- A preparation task assignee changes only the status of their own tasks.

---

# 17. Acceptance Criteria

## AC-001 — Publish successfully

**Given** process `DRAFT` has 3 people with full name, job title, and department, and every step has a location
**When** HR publishes
**Then** process `RUNNING`, there are 3 cases `PREPARING`, steps with an assignee and no ticket are sent a ticket with the per-person table, every task has `dueAt`.

## AC-002 — Publishing is blocked

**Given** one step without a location and one declined step
**When** HR publishes
**Then** returns `422 PUBLISH_VALIDATION_FAILED` with 2 BR-ONB-16 violations; the process is still `DRAFT`.

## AC-003 — Change D0

**Given** process `RUNNING`, D0 01/12/2026, one finished outcome
**When** HR changes D0 to 08/12/2026
**Then** every open due date moves by 5 working days; the finished outcome keeps `completedAt`; open tickets get new due dates.

## AC-004 — Not applicable needs a reason

**Given** a mandatory preparation task
**When** it moves to "Not applicable" without a reason
**Then** returns `400 VALIDATION_FAILED`.

## AC-005 — Permissions

**Given** a user with `ONB_HR_ADMIN`
**When** calling `publishProcess`
**Then** returns `403 ACCESS_DENIED`.

---

# 18. Non-functional Expectations

- Publish a process with 10 people and 12 steps in ≤ 5 s (NFR-PERF-03).
- Process list P95 ≤ 2 s with 500 processes (NFR-PERF-02).
- `timeStatus` by the server clock, deviation ≤ 1 minute (NFR-TIME-01).
- Every change is written to the audit (NFR-AUD-01).

---

# 19. Dependencies

- Sprint 1 Foundation: auth, pipeline, `HrmDbContext`, `DueDateCalculator`, `TimeStatusCalculator`.
- `HRM.TicketManagement` at least with `ITicketGateway.CreateForStepAsync` (ticket in status `SENT`/`PENDING`); the full ticket life cycle comes in Sprint 3.
- The sample onboarding template is seeded from the [checklist catalog](../../02-checklist-catalog.md).

---

# 20. Assumptions

- The working calendar of the current year is entered.
- New hires are entered manually in Sprint 2 (importing from a source is P2).
- The default due time for steps with only a date is 17:30 (configurable).

---

# 21. Business Constraints

- Due dates count working days, not calendar days (BR-ONB-03).
- The contract must be signed before work starts (BR-ONB-08) — the step "Sign contract" is mandatory in the template.

---

# 22. Terminology / Glossary

| Term | Meaning |
| --- | --- |
| Process | Onboarding plan for one person or a batch with the same D0 |
| Step | A milestone in the timeline with a due date, location, and assignee |
| D0 | First working day |
| Required outcome | A verifiable output of a step, assigned to one party |
| Case | The onboarding tracking record of one person (`onb_case`) |

### Important Terminology Rules

- Use "process" for the plan, "case" for each person; do not mix them.
- "Publish" means moving to `DRAFT` → `RUNNING`; "Update the" means saving while running.

---

# 23. Partner / Stakeholder Notes

## 23.1 Confirmed

- One process for several people with the same D0 (request of 18/11/2026).
- Due and overdue dates are checked by the system (ADR-006).

## 23.2 Pending Confirmation

- Whether the D-7, D-5, D-2 milestones in the template match reality (Q-03).
- Threshold "Due soon" (currently 1 working day or 2 hours).

---

# 24. Open Questions

| ID | Question | Owner |
| --- | --- | --- |
| FF-ONB-001-Q1 | D0 falls on a non-working day: block or only warn? Currently: warn. | HR |
| FF-ONB-001-Q2 | Q-03 — minimum number of preparation days that triggers a warning on process creation | HR, back office |

---

# 25. Traceability

| Item | Reference |
| --- | --- |
| User stories | US-ONB-01, 18, 20, 27, 29, 34, 41 |
| Use case | UC-ONB-13, 11 (change D0), 02 (open cases) |
| Acceptance criteria | AC-UC-ONB-13, 11, 01 |
| Business rules | BR-ONB-01, 02, 03, 04, 16, 18, 20 |
| Screens | P-ONB-02, 03, M-ONB-01, 03 |
| API | `listTemplates`, `createProcess`, `getProcess`, `updateProcess`, `addProcessPeople`, `updateProcessPerson`, `createStep`, `updateStep`, `deleteStep`, `setStepVariants`, `createPrepTask`, `updatePrepTask`, `changeProcessStartDate`, `publishProcess` |
| Matrix | [master-traceability](../traceability/master-traceability.md) |

---

# 26. Related Documents

- [03-use-cases](../03-use-cases.md) · [06-acceptance-criteria](../06-acceptance-criteria.md) · [business-rules](../requirements/business-rules.md)
- [UML sequence 1, 2](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md)

---

# 27. Change Log

| Version | Date | Author | Change |
| --- | --- | --- | --- |
| v1.0 | 2026-11-22 | Project owner | First version for Sprint 2 |

---

# 28. Approval

| Role | Name | Decision | Date |
| --- | --- | --- | --- |
| Business Owner | Human Resources | Pending | |
| Developer | Project owner | Draft | 2026-11-22 |
