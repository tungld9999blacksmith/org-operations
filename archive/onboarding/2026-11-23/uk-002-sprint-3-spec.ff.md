# Functional Specification — Assignment and back-office execution tickets

> Feature **FEAT-ONB-002**, Sprint 3 (I3 Assignment + ticket M3). HTTP details: [API completeTicket](uk-002-sprint-3-spec.api.md); UI: [Frontend](uk-002-sprint-3-spec.fe.md); data: [Entity](uk-002-sprint-3-spec.entity.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-ONB-002` (= F-ONB-03, 19, 21, 22, 23 trong [02-features](../02-features.md)) |
| Feature Name | Assignment, execution tickets, required outcomes |
| Document Version | `v1.0` |
| Status | `Draft` |
| Product / Project | HRM · Onboarding + Ticket M3 |
| Business Owner | Human Resources |
| Author | Project owner |
| Reviewer | Human Resources, IT lead, Administration lead |
| Stakeholders | HR, IT, Administration, C&B, L&D, managers |
| Created Date | `2026-11-22` |
| Updated Date | `2026-11-22` |
| Related PRD | [onboarding-prd.md](../../onboarding-prd.md) |
| Related Frontend Spec | [uk-002-sprint-3-spec.fe.md](uk-002-sprint-3-spec.fe.md) |
| Related API Spec | [uk-002-sprint-3-spec.api.md](uk-002-sprint-3-spec.api.md) |
| Related Design / Figma | Prototype `prototype/module/backoffice.html`; React `ticket-inbox-page.tsx`, `owner-block.tsx`, `ticket-drawer.tsx` |
| Related GitHub Issue | Not created |

---

# 2. Feature Overview

## 2.1 Feature Description

HR assigns each step to a department or a specific person (with a view of the busy calendar), then creates an execution ticket from a template, optionally with an email. The recipient accepts or declines with a reason; for a ticket sent to a department, the department lead assigns it. The assigned party updates the progress and marks each required outcome as done; an issuing ticket is done only when every person has an asset code, and the result is written to the Asset ledger.

## 2.2 Business Objective

The back office gets clear tasks and responds early; HR knows immediately which steps have no owner (G1, G7). The Asset ledger is complete enough for offboarding to recover the right items (G5).

## 2.3 User Objective

- HR: knows which steps have an owner, who declined, and why.
- Back office: one ticket inbox with the accept-by time, the completion due date, and the requirements per person.

## 2.4 Business Value

Fewer scattered messages; no missing equipment on the first day; evidence of who did what and when.

---

# 3. Scope

## 3.1 In Scope

- Assign a department/person, view the busy calendar, confirm when selecting a busy person (US-ONB-21).
- Create a custom ticket from a template, with an optional email (US-ONB-24) — the AI summary is only a suggestion (Sprint 4).
- Accept / decline / assign (US-ONB-22, 23); accept-by time (BR-ONB-17).
- Update progress, complete the ticket, asset codes, Asset ledger (US-ONB-03, BR-ONB-05).
- Mark as done, reopen required outcomes; the new hire confirms their own part (US-ONB-25, 26).

## 3.2 Out of Scope

- Reminders and escalation when acceptance is overdue (Sprint 4 job).
- Outlook/Teams calendar sync (Q-28) — in V1 the busy calendar is entered in HRM.
- Approval tickets (shared M3, not part of onboarding).

---

# 4. Actors & Stakeholders

## 4.1 Actors

| Actor | Type | Responsibility |
| --- | --- | --- |
| HR (`ONB_HR`) | User | Assign, create tickets, mark as done on behalf, reopen outcomes |
| Supporter (`SUPPORT_STAFF`) | User | Accept / decline tickets sent to them, work on them, complete them |
| Department lead (`SUPPORT_LEAD`) | User | Assigns tickets sent to the department |
| Manager, buddy | User | Receives the ticket of their step (integration step) |
| New hire (`NEW_HIRE`) | User | Confirms outcomes assigned to "New hire" |
| Ticket M3 | System | Stores the ticket life cycle |

## 4.2 Stakeholders

| Stakeholder | Organization / Team | Interest / Responsibility |
| --- | --- | --- |
| IT lead, Administration lead | Back office | Allocates people in the department |
| Accounting / Offboarding | HR | An accurate Asset ledger |

---

# 5. User Story

## US-ONB-22

**As a** supporter
**I want to** accept or decline a ticket with a reason
**So that** HR knows early and can act

### Additional User Stories

- `US-ONB-21`: assign people by free calendar slots.
- `US-ONB-23`: the department lead receives tickets sent to the department and assigns them.
- `US-ONB-24`: custom tickets from a template, with email.
- `US-ONB-25`: the assigned party marks each outcome as done.
- `US-ONB-26`: the new hire confirms their own part.
- `US-ONB-03`: record asset codes when completing an issuing ticket.
- `US-ONB-02`: back-office tickets are generated on publishing (ticket creation is in [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md)).

---

# 6. Use Case

## UC-ONB-14 — Assign a step owner (with UC-ONB-15, 03, 16)

### 6.1 Use Case Description

HR assigns a step; the recipient responds; the assigned party does the work and marks it as done.

### 6.2 Primary Actor

HR; supporter.

### 6.3 Supporting Actors / Systems

- Ticket M3; Asset ledger; Email (outbox).

### 6.4 Trigger

HR selects an owner on a step, or publishes a process with owners already selected.

### 6.5 Preconditions

- The process has steps; the recipient has an HRM account.

### 6.6 Postconditions

- The step has `ownerStatus` that reflects the ticket: `PENDING`/`SENT` → `ACCEPTED`/`DEPT_ASSIGNED`/`DECLINED`.
- A completed ticket writes to the Asset ledger (issuing ticket) and the required outcomes of the assigned party.

---

# 7. User Flow

## 7.1 Main User Flow

```mermaid
flowchart TD
    A[HR selects the step owner] --> B{Department or person?}
    B -->|Person| C[View busy calendar, select, create ticket]
    B -->|Department| D[Create a ticket for the department]
    C --> E{Recipient}
    E -->|Accept| F[ACCEPTED]
    E -->|Decline + reason| G[DECLINED, HR is notified]
    D --> H[Department lead assigns]
    H --> F2[DEPT_ASSIGNED]
    F --> I[Work, update progress, mark outcomes as done]
    F2 --> I
    I --> J{Issuing ticket?}
    J -->|Yes| K[Enter the asset code of each person]
    J -->|No| L[Complete]
    K --> L
    L --> M[Asset ledger + outcomes updated, visible to HR]
```

## 7.2 Flow Description

| Step | Actor | Action / Event | System Response | Result |
| --- | --- | --- | --- | --- |
| 1 | HR | Select the person IT · Phạm Minh Khoa | Show the busy calendar; ask for confirmation if busy | Step `PENDING` |
| 2 | HR | Create the ticket "Device" | Description from the template + per-person configuration table; accept by 17:00 on the next working day | Ticket `PENDING` |
| 3 | Khoa | Accept | Record the person and time | Step `ACCEPTED` |
| 4 | Khoa | Update progress | Write the history, show it to HR | — |
| 5 | Khoa | Enter the asset codes, complete | Check that all codes are present, write the Asset ledger, mark the IT outcomes as done | Ticket `DONE` |

---

# 8. Screen / UI Flow

## 8.1 Screen Flow

```text
[P-ONB-03 Assignee block] --> [M-ONB-04 confirm busy person] --> [D-ONB-03 Create ticket]
[P-ONB-09 Ticket inbox] --> [P-ONB-10 Ticket details] --> [Modal: decline | update | asset codes]
```

## 8.2 Screen List

| Screen ID | Screen Name | Purpose | Entry From | Exit To |
| --- | --- | --- | --- | --- |
| `P-ONB-03` | Edit process (Assignee block, outcomes) | Assign, create tickets, mark as done on behalf | P-ONB-02 | D-ONB-03 |
| `D-ONB-03` | Create ticket drawer | Template, description, email, accept-by time | P-ONB-03 | P-ONB-03 |
| `P-ONB-09` | Ticket inbox | Mine / Department list | Menu "Ticket inbox" | P-ONB-10 |
| `P-ONB-10` | Ticket details | Respond, work, complete | P-ONB-09 | Modal |

## 8.3 Screen / UI Reference

### P-ONB-09/10 — Ticket inbox

**Purpose** One place for the back office to handle onboarding tickets.

**Main UI** Tabs Mine / Department; filters Needs response / In progress / Done; ticket cards with a status badge and a time badge; the details show the time, location, due date, HR description, per-person table, required outcomes, and history.

**Business Meaning** Each ticket is a commitment of the back office to one step.

**User Action** Accept, decline, assign, update, mark outcomes as done, complete.

**System Behavior** Buttons show only for the right person in the right status; due dates and time status are calculated by the backend.

**Design Reference** `ticket-inbox-page.tsx`.

---

# 9. Main Flow

## 9.1 Happy Path

1. HR selects "Specific person" for step "Prepare equipment", selects Phạm Minh Khoa (free), and creates a ticket from the template "Device".
2. Khoa sees the ticket in "Needs response"and accepts it.
3. Khoa updates "Laptop received from the warehouse, installing software".
4. Khoa marks the outcome "Set up and hand over the laptop"as done, enters code TS-0412 for the new hire, and presses Complete.
5. Ticket `DONE`; the Asset ledger has a row for TS-0412; HR sees the step in green.

---

# 10. Alternative Flow

## AF-001 — Ticket sent to a department

**Condition** HR selects "Department: IT".

**Flow** 1. Ticket `SENT` to "Department" of the IT lead. 2. The IT lead selects a member and presses Assign. 3. The ticket is `DEPT_ASSIGNED`, in "Mine" of the assigned person.

**Expected Result** The step shows "Assigned · name".

## AF-002 — HR marks as done on behalf

**Condition** The assigned party reports that it is done but does not act in the system.

**Flow** HR marks it as done on P-ONB-03; the system records `onBehalf = true`.

**Expected Result** The outcome is done, with a clear note that HR marked it.

---

# 11. Exception Flow

## EF-001 — The recipient declines

**Condition** The recipient is busy or on leave.

**System Behavior** A reason is required; the step is `DECLINED`; HR is notified (outbox).

**User Experience** HR sees the step "Needs action" with the reason and selects someone else.

**Recovery** Assign again, create a new ticket.

## EF-002 — Asset code missing

**Condition** Issuing ticket, one person has no code.

**System Behavior** Not completed (`ASSET_CODE_REQUIRED`).

**User Experience** Error at the code input of that person.

**Recovery** Enter all codes, then complete.

## EF-003 — A busy person is selected

**Condition** The person has a busy slot that overlaps the step time.

**System Behavior** Confirmation is required (`ASSIGNEE_BUSY` when there is no `confirmBusy`).

**User Experience** The M-ONB-04 confirmation dialog shows the busy slot.

**Recovery** Select someone else or confirm the assignment.

---

# 12. Business Rules

## BR-ONB-05 — An issuing ticket needs complete results

Can be completed only with an asset code for every person; the result is written to the Asset ledger. **Priority** High

## BR-ONB-10 — Only a person presses send

The email with a ticket is sent only when HR presses "Create ticket and send email". **Priority** High

## BR-ONB-15 — Who can mark an outcome as done

The assigned party, HR (recorded as on behalf), or the new hire (confirms their own part); only HR reopens it. **Priority** High

## BR-ONB-17 — Ticket accept-by time

A ticket to a named person must be accepted before 17:00 on the next working day (configurable). **Priority** Medium

## BR-ONB-18 — Per-person value table

The ticket of a step with variants always includes the per-person table. **Priority** High

---

# 13. State / Status

## 13.1 State List

| State | Meaning | Entry Condition | Exit Condition |
| --- | --- | --- | --- |
| `SENT` | Sent to a department, waiting for assignment | Ticket reaches the department | Assigned |
| `PENDING` | Sent to a person, waiting for acceptance | Ticket reaches the person | Accept / decline |
| `ACCEPTED` | The recipient has accepted | Accepted | Completed |
| `DEPT_ASSIGNED` | The department lead has assigned it | Assigned | Completed |
| `DECLINED` | Declined | Declined with a reason | — (HR creates a new ticket) |
| `DONE` | Completed | Valid completion | — |

## 13.2 State Transition

```mermaid
stateDiagram-v2
    [*] --> PENDING: ticket to a person
    [*] --> SENT: ticket to a department
    PENDING --> ACCEPTED: acceptTicket
    PENDING --> DECLINED: declineTicket
    SENT --> DEPT_ASSIGNED: dispatchTicket
    ACCEPTED --> DONE: completeTicket
    DEPT_ASSIGNED --> DONE: completeTicket
    DECLINED --> [*]
    DONE --> [*]
```

---

# 14. Data Requirements

## 14.1 Required Data

| Data | Type | Required | Description | Source |
| --- | --- | ---: | --- | --- |
| Assignee | department / person | Yes | `ownerMode`, `departmentId` / `userId` | HR |
| Decline reason | `string` | Yes when declining | ≤ 500 characters | Recipient |
| Asset code | `string` / person | Yes for issuing tickets | Per the warehouse convention (TS-xxxx) | IT, Administration |

## 14.2 Data Dependency

| Data / Entity | Why Needed | Read / Write | Owner |
| --- | --- | --- | --- |
| `onb_step` | Assignment status | Write | Onboarding |
| `tkt_ticket`, `tkt_ticket_history` | Ticket life cycle | Write | Ticket M3 |
| `shared_asset_ledger` | Asset ledger | Write | HRM |
| `onb_outcome` | Required outcomes | Write | Onboarding |

---

# 15. Business Error & Edge Cases

| Case ID | Scenario | Expected Business Behavior | User Outcome |
| --- | --- | --- | --- |
| `EDGE-001` | Response to a closed ticket | Refused (`TICKET_ALREADY_CLOSED`) | Message that the ticket is closed |
| `EDGE-002` | Completing while own outcomes are not done | Refused (`OUTCOMES_OPEN`) | The Complete button is disabled with an explanation |
| `EDGE-003` | The same asset code for two people | Refused (`VALIDATION_FAILED`) | Error at the code input |
| `EDGE-004` | A new hire is removed after the ticket is sent | The per-person table drops that person; a recovery ticket if items were issued (BR-ONB-12, outside the sprint) | — |

---

# 16. Permissions & Access

## 16.1 Access Matrix

| Role / Actor | View | Create | Update | Delete | Notes |
| --- | ---: | ---: | ---: | ---: | --- |
| `ONB_HR` | ✅ | ✅ ticket | ✅ assign, mark as done on behalf, reopen | ❌ | |
| `SUPPORT_STAFF` | ✅ own tickets | ❌ | ✅ accept, decline, work | ❌ | Scope `assigned` |
| `SUPPORT_LEAD` | ✅ department tickets | ❌ | ✅ assign, work | ❌ | Scope `dept` |
| `NEW_HIRE` | ✅ own outcomes | ❌ | ✅ confirm | ❌ | Scope `own` |

## 16.2 Business Authorization Rules

- Only the named recipient accepts/declines; only the lead of the receiving department assigns (AC-UC-ONB-14).
- Only the assignee or the department lead completes a ticket (AC-UC-ONB-03).

---

# 17. Acceptance Criteria

## AC-001 — Accept a ticket

**Given** ticket `PENDING` sent to Khoa **When** Khoa accepts **Then** the ticket is `ACCEPTED`, the step is `ACCEPTED`, and the history records Khoa and the time.

## AC-002 — Declining needs a reason

**Given** ticket `PENDING` **When** declining without a reason **Then** `400`; with a reason **Then** the step is `DECLINED`and HR is notified.

## AC-003 — Complete an issuing ticket

**Given** an issuing ticket for 3 people with all 3 codes **When** completing it **Then** `DONE`, 3 Asset ledger rows, IT outcomes done; with 1 code missing **Then** `422 ASSET_CODE_REQUIRED`.

## AC-004 — Wrong person

**Given** someone who is not the assignee **When** completing the ticket **Then** `403 ACCESS_DENIED`.

## AC-005 — Mark as done on behalf

**Given** HR **When** marking an IT outcome as done **Then** records `onBehalf = true`, the person, and the time.

---

# 18. Non-functional Expectations

- Ticket inbox P95 ≤ 2 s (NFR-PERF-02); time badges follow the server clock (NFR-TIME-01).
- Audit of every ticket status transition and Asset ledger entry (NFR-AUD-01, 02).

---

# 19. Dependencies

- FEAT-ONB-001 (process, steps, outcomes).
- `HRM.TicketManagement` full life cycle; `IStepTicketCallback` in Onboarding.
- The busy calendar table is entered in HRM (Q-28).

---

# 20. Assumptions

- Each back-office department has exactly one department lead in HRM.
- Asset codes come from the warehouse; HRM does not check them against the warehouse system (Q-09).

---

# 21. Business Constraints

- The Asset ledger is the main source for recovery in V1 (Q-09, default).

---

# 22. Terminology / Glossary

| Term | Meaning |
| --- | --- |
| Execution ticket | A task assigned to the back office to complete a step |
| Accept-by time | The time by which the recipient must respond |
| Asset ledger | The list of assets and accounts issued to a person |

### Important Terminology Rules

- "Accept" means taking the work; "Completed" means the work is done. Do not use "approve" for execution tickets.

---

# 23. Partner / Stakeholder Notes

## 23.1 Confirmed

- Accept/decline/assign, required outcomes, accept-by time (request of 18/11/2026).

## 23.2 Pending Confirmation

- Q-18: list of back-office departments per subsidiary.
- Q-28: source of the busy calendar.

---

# 24. Open Questions

| ID | Question |
| --- | --- |
| FF-ONB-002-Q1 | Is a declined ticket cancelled so that HR creates a new one, or does HR reassign the same ticket? The spec chooses a new one (clear history). |
| FF-ONB-002-Q2 | Q-29: may the new hire mark another party’s outcomes as done? Spec: no, only confirm their own part. |

---

# 25. Traceability

| Item | Reference |
| --- | --- |
| User stories | US-ONB-02, 03, 21, 22, 23, 24, 25, 26 |
| Use cases | UC-ONB-03, 14, 15, 16 |
| Acceptance criteria | AC-UC-ONB-03, 14, 15, 16 |
| Business rules | BR-ONB-05, 10, 15, 17, 18 |
| Screens | P-ONB-03, D-ONB-03, M-ONB-04, P-ONB-09, 10 |
| API | `listAssigneeAvailability`, `assignStep`, `createStepTicket`, `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeTicket`, `createOutcome`, `completeOutcome`, `reopenOutcome`, `acknowledgeOutcome` |

---

# 26. Related Documents

[UML sequence 3, 4, 5](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.2](../architecture/c4/04-code.md) · [master-traceability](../traceability/master-traceability.md)

---

# 27. Change Log

| Version | Date | Author | Change |
| --- | --- | --- | --- |
| v1.0 | 2026-11-22 | Project owner | First version for Sprint 3 |

---

# 28. Approval

| Role | Name | Decision | Date |
| --- | --- | --- | --- |
| Business Owner | Human Resources | Pending | |
| Developer | Project owner | Draft | 2026-11-22 |
