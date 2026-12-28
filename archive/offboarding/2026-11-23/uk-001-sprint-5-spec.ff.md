# Functional Specification — Offboarding case by LWD

> Feature **FEAT-OFB-001**, Sprint 5. API: [changeLastWorkingDay](uk-001-sprint-5-spec.api.md) · Entity: [ENT-OFB-001](uk-001-sprint-5-spec.entity.md) · FE: [P-OFB-02](uk-001-sprint-5-spec.fe.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-OFB-001` (= F-OFB-02, 11, 13, 19 trong [02-features](../02-features.md)) |
| Feature Name | Create and publish an offboarding case; change LWD; payment due date |
| Document Version | `v1.0` |
| Status | `Draft` |
| Business Owner | Human Resources |
| Author | Project owner |
| Reviewer | HR, IT, Accounting, Legal (Q-14) |
| Created / Updated | `2026-11-22` |
| Related PRD | [01-requirements.md](../../01-requirements.md) |
| Related Design | Prototype ver-2 `offboarding.html`; React `case-editor-page.tsx` |

---

# 2. Feature Overview

## 2.1 Feature Description

HR creates a case for one person or for a batch with the same LWD; steps are generated from the template by leaving reason; the recovery list comes from the Asset ledger. HR assigns owners and publishes. When the LWD changes, every open due date, the account lock time, and the payment due date (LWD + 14 working days) are recalculated.

## 2.2 Business Objective

No manual lists, no missed assets or access rights, no late statutory payment (G2, G3, G5).

## 2.3 User Objective

HR sees all tasks before and after the LWD on one screen, with their time status.

## 2.4 Business Value

Reduces information security risk (access still open after the LWD) and legal risk (BR-OFB-10).

---

# 3. Scope

## 3.1 In Scope

- Create a SINGLE/BATCH case from an approved request or by manual entry (US-OFB-14).
- Recovery list from the Asset ledger (US-OFB-03); account lock tickets by LWD (US-OFB-06).
- Assignment, tickets from templates, required outcomes (US-OFB-15, 16) — shares the engine and M3.
- Time status (US-OFB-21), LWD change (US-OFB-22), payment due date (US-OFB-10).
- Record returned assets (US-OFB-25).

## 3.2 Out of Scope

- Leaving request and approval (Sprint 8), settlement (Sprint 8), documents (Sprint 8), exit interview (Sprint 8+).
- Handover (FEAT-OFB-002, Sprint 6), case closing (Sprint 6).

---

# 4. Actors & Stakeholders

| Actor | Responsibility |
| --- | --- |
| HR (`OFB_HR`) | Create, publish, change LWD |
| IT, Administration (`SUPPORT_STAFF`, `SUPPORT_LEAD`) | Receive recovery tickets, lock accounts |
| Accounting | Track the payment due date |
| Direct manager | Receives the LWD notification |
| System | Calculates the earliest LWD, due dates, time status |

---

# 5. User Story

## US-OFB-22

**As a** HR **I want to** change the LWD and have every due date, lock time, and payment due date recalculated **So that** nothing is edited by hand.

### Additional User Stories

US-OFB-03, 06, 10, 14, 15, 16, 21, 25.

---

# 6. Use Case

## UC-OFB-10 / UC-OFB-15 — Create a case, change LWD

### 6.1 Description

HR creates and publishes a case; when the leaver and the company agree on another date, HR changes the LWD.

### 6.4 Trigger

The leaving request is approved, or HR needs to change the date.

### 6.5 Preconditions

The leaver has a contract in HRM (to calculate the earliest LWD).

### 6.6 Postconditions

Case `RUNNING`; back-office tickets sent; due dates correct for the LWD.

---

# 7. User Flow

```mermaid
flowchart TD
    A[HR: Create case] --> B[Select leaver, reason, LWD]
    B --> C{LWD >= earliest LWD?}
    C -->|No, not agreed| C1[Warn, choose another date or mark as agreed]
    C -->|Yes| D[Generate steps by reason + recovery list]
    D --> E[Assign owners, publish]
    E --> F[RUNNING: tickets sent, payment due date = LWD + 14 working days]
    F --> G{Change LWD?}
    G -->|Yes| H[Recalculate due dates, lock time, payment due date; report busy assignees]
    H --> F
```

---

# 8. Screen / UI Flow

| Screen ID | Name | Purpose |
|---|---|---|
| `P-OFB-01` | Case list | Filter by status, LWD, payment due date |
| `M-OFB-01` | Create case | Type, reason, LWD, leaver |
| `P-OFB-02` | Edit case | LWD header + payment due date; steps; recovery; assignees |
| `M-OFB-02` | Change LWD | New date, earlier agreement, impact preview |
| `M-OFB-03` | Publish errors | `violations[]` |

---

# 9. Main Flow

1. HR creates a SINGLE case, reason RESIGNATION, LWD 31/12, and selects Nguyễn Văn A (indefinite-term contract, request submitted 10/11 → earliest LWD 25/12).
2. The system generates the steps from the template "Resignation"and takes 2 assets + 3 accounts from the Asset ledger.
3. HR assigns IT and Administration, then publishes. The payment due date 20/01 appears in the header.
4. A asks to leave earlier, on 27/12 (≥ 25/12) → HR changes the LWD; every due date moves; the account lock ticket moves its execution time; IT is notified.

---

# 10. Alternative Flow

## AF-001 — LWD earlier than the notice period, with an agreement

HR marks `agreedEarlier`, the system records who and when; it does not block.

## AF-002 — Probation

`contractType = PROBATION`: earliest LWD = submission date (BR-OFB-02).

---

# 11. Exception Flow

| ID | Condition | Behavior |
|---|---|---|
| EF-001 | LWD < earliest LWD, no agreement | `422 NOTICE_PERIOD_NOT_MET` |
| EF-002 | LWD in the past | `400 VALIDATION_FAILED` |
| EF-003 | Case closed/cancelled | `409 BUSINESS_CONFLICT` |
| EF-004 | The leaver already has an open case | `409 CASE_ALREADY_OPEN` |
| EF-005 | An assignee is busy on the new schedule | Succeeds, returns `busyAssignees[]` for HR to handle |

---

# 12. Business Rules

BR-OFB-01, 02 (earliest LWD) · BR-OFB-05 (recovery from the Asset ledger) · BR-OFB-06 (lock access by the end of the LWD at the latest) · BR-OFB-10 (payment within 14 working days, warn at 3 days left) · BR-OFB-17 (time status calculated by the system) · BR-OFB-19 (publish conditions) — [business-rules](../requirements/business-rules.md).

---

# 13. State / Status

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> RUNNING: publishOffboarding
    DRAFT --> CANCELLED
    RUNNING --> AWAITING_SETTLEMENT: LWD passed, tasks before LWD done
    RUNNING --> CANCELLED: request withdrawn
    AWAITING_SETTLEMENT --> CLOSED: conditions met (BR-OFB-15)
    AWAITING_SETTLEMENT --> CLOSED_WITH_OUTSTANDING: closed with outstanding items
```

The LWD can be changed in `DRAFT`, `RUNNING`; it cannot be changed from `AWAITING_SETTLEMENT` onwards (FF-OFB-001-Q1).

---

# 14. Data Requirements

| Data | Required | Source |
|---|---|---|
| Leaving reason (`reasonCode`) | Yes | HR |
| LWD | Yes | Approved request / HR |
| Contract type, submission date | Yes | Personnel record |
| Asset ledger | Yes | Onboarding / declaration |

---

# 15. Business Error & Edge Cases

| Case | Behavior |
|---|---|
| A BATCH has people with different earliest LWDs | Check each person; `violations[]` names the person in violation |
| The LWD falls on a non-working day | Allowed; the payment due date counts from the LWD on the working calendar |
| The LWD moves past a lock time already executed | A DONE lock ticket stays as is; HR is warned |
| Immediate leaving (ABANDONMENT, COMPANY_TERMINATION) | Lock time = immediately on publishing (BR-OFB-06) |

---

# 16. Permissions & Access

| Role | View | Create | Update |
|---|---|---|---|
| `OFB_HR` | ✅ | ✅ | ✅ |
| `LINE_MANAGER` | Tracking (tracker) | ❌ | ❌ |
| `LEAVER` | Own portal | ❌ | ❌ |

---

# 17. Acceptance Criteria

- **AC-001** (AC-UC-OFB-15) Valid LWD change → open step due dates, lock time, and payment due date are recalculated; the response has `busyAssignees`.
- **AC-002** LWD earlier than the earliest LWD, no agreement → `422 NOTICE_PERIOD_NOT_MET`.
- **AC-003** Case closed → `409`.
- **AC-004** (AC-UC-OFB-14) The header shows the payment due date; ≤ 3 working days left → "Due soon".
- **AC-005** (AC-UC-OFB-02) Publish → the recovery list matches the leaver’s Asset ledger.

---

# 18. Non-functional Expectations

NFR-TIME-01 (server clock, working calendar), NFR-AUD-01 (audit of LWD changes: old value, new value, person, reason).

---

# 19. Dependencies

Shared process engine (Onboarding S2), Ticket M3 (S3), Asset ledger, `IBusinessCalendar`.

---

# 20. Assumptions

The public holiday calendar is entered in HRM beforehand; the default lock time is 18:00 on the LWD (configurable).

---

# 21. Business Constraints

The legal basis, Labor Code 2019 Art. 35 and 48, needs confirmation from Legal (Q-14).

---

# 22. Glossary

| Term | Meaning |
|---|---|
| LWD | Last working day |
| Earliest LWD | Submission date + notice period by contract type |
| Payment due date | LWD + 14 working days |

---

# 23. Partner Notes

Confirmed: cases by LWD, assigned to the back office as in onboarding (D-OFB-02). Pending: D-OFB-08 threshold "Due soon".

---

# 24. Open Questions

| ID | Question |
|---|---|
| FF-OFB-001-Q1 | Allow an LWD change after the LWD has passed (AWAITING_SETTLEMENT)? Spec: no. |
| FF-OFB-001-Q2 | Is a reason mandatory for an LWD change? Spec: optional, written to the audit. |

---

# 25. Traceability

| Item | Reference |
|---|---|
| US | US-OFB-03, 06, 10, 14, 15, 16, 21, 22, 25 |
| UC / AC | UC-OFB-02, 04, 05, 10, 11, 12, 14, 15 |
| API | `createOffboarding`, `getOffboarding`, `changeLastWorkingDay`, `publishOffboarding`, `addLeavers`, `listReturnItems`, `recordAssetReturn`, `listAccessRevocations` |

---

# 26. Related Documents

[UML sequence](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md) · [master-traceability](../traceability/master-traceability.md)

---

# 27. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 28. Approval

| Role | Decision | Date |
|---|---|---|
| Business Owner | Pending | |
| Developer | Draft | 2026-11-22 |
