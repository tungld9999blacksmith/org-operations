# Functional Specification — Work handover

> Feature **FEAT-OFB-002**, Sprint 6. API: [respondHandoverItem](uk-002-sprint-6-spec.api.md) · Entity: [ENT-OFB-002](uk-002-sprint-6-spec.entity.md) · FE: [P-OFB-07](uk-002-sprint-6-spec.fe.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-OFB-002` (= F-OFB-03, 17) |
| Feature Name | Handover list, recipient confirms / questions / returns, handover session, manager confirms completion |
| Version / Status | `v1.0` / `Draft` — the item content depends on **D-OFB-04** |
| Business Owner | Human Resources |
| Reviewer | HR, department managers, Information Security |
| Created / Updated | `2026-11-22` |
| Related Design | React `leaver-portal-page.tsx` (prepare), `handover-page.tsx` (accept) |

---

# 2. Feature Overview

## 2.1 Description

The leaver (or the manager on their behalf) prepares the list of handover items, selects a recipient for each item, and sends it. The recipient confirms, questions, or returns each item, and can book a handover session. When every item is "Accepted", the manager confirms that the handover is complete — a condition for closing the case (BR-OFB-15).

## 2.2 Business Objective

No work is lost when someone leaves (G4); there is evidence of the handover.

## 2.3 User Value

Recipients accept only when the handover is complete; the manager knows exactly what is missing.

---

# 3. Scope

## 3.1 In Scope

US-OFB-05, 18, 19, 20 (handover part), 04 (task list on the portal), 08, 23, 24 per the sprint plan — this spec covers the handover part in depth (US-OFB-05, 18, 19).

## 3.2 Out of Scope

- Suggesting items from Jira/Teams/Outlook (D-OFB-04 may drop this).
- Automatic transfer of system permissions.

---

# 4. Actors

| Actor | Responsibility |
|---|---|
for the right number of people |`LEAVER`) | Prepare, edit, send items; answer questions |
| Policies | each role in`LINE_MANAGER`) | Prepare on behalf, confirm completion |
| Handlers (integration) | each P1 operation: success; 400; 401; 403; 404; 409; 422 if there is a BR; audit written |`HANDOVER_RECEIVER`) | Confirm / question / return; book a session |
| HR | Track |

`HANDOVER_RECEIVER` is a derived role: a user with at least one item sent to them.

---

# 5. User Story

## US-OFB-05

**As a** handover recipient **I want to** confirm, question, or return each item **So that** I accept only what is complete.

Additional: US-OFB-18 (prepare, send), US-OFB-19 (handover session, confirm full receipt).

---

# 6. Use Case — UC-OFB-03 Work handover

| Item | Value |
|---|---|
| Trigger | Case `RUNNING`; the handover step is open |
| Preconditions | The recipient has an HRM account and is employed |
| Postconditions | Every item `ACCEPTED`; `ofb_handover_completion` is confirmed by the manager |

---

# 7. User Flow

```mermaid
flowchart TD
    A[Leaver prepares items] --> B[Select a recipient for each item]
    B --> C[Send: DRAFT -> SENT]
    C --> D{Recipient}
    D -->|Confirm| E[ACCEPTED]
    D -->|Question + content| F[QUESTIONED]
    D -->|Return + reason| G[RETURNED]
    F --> H[Leaver answers / edits, sends again]
    G --> H
    H --> C
    E --> I{Every item ACCEPTED?}
    I -->|Yes| J[Manager confirms completion]
    I -->|Not yet| K[Wait]
```

---

# 8. Screens

| Screen | Purpose |
|---|---|
| `P-OFB-06` Leaver portal — Handover tab | Prepare, send, view responses |
| `P-OFB-07` Accept handover | My items grouped by leaver, respond, book a session |
| `P-OFB-08` Tracker | The manager views and confirms completion |

---

# 9. Main Flow

1. A prepares 4 items: project X (PROJECT) → B; procedure document (DOCUMENT) → B; customer contact (CONTACT) → C; Jira admin right (ADMIN_RIGHT) → C. Sends them.
2. B confirms 1 item and questions the document item "Where is the latest version?".
3. A answers and sends again; B confirms.
4. C books a handover session on 15/12 14:00 (calendar check) and confirms both items after the session.
5. The manager sees 4/4 "Accepted"and presses Confirm completion.

---

# 10. Alternative Flow

- **AF-001** The manager prepares the list when the leaver does not act (immediate leaving, ABANDONMENT).
- **AF-002** Change the recipient: only when the item is `DRAFT`, `QUESTIONED`, `RETURNED`.

---

# 11. Exception Flow

| Condition | Behavior |
|---|---|
| Question / return without content | `400 VALIDATION_FAILED` |
| Someone other than the recipient responds | `403 ACCESS_DENIED` |
| Response to an item that is not in `SENT` | `409 BUSINESS_CONFLICT` |
| Completion confirmed while an item is not yet `ACCEPTED` | `422 HANDOVER_ITEMS_OPEN` |
| Case already closed | `409 BUSINESS_CONFLICT` |

---

# 12. Business Rules

- **BR-HO-01** Only the recipient of an item responds (AC-UC-OFB-03).
- **BR-HO-02** QUESTION and RETURN require content of 1–1000 characters.
- **BR-HO-03** The manager confirms completion only when every item is `ACCEPTED`.
- **BR-OFB-15** A completed handover is a condition for closing the case.
- **D-OFB-04 (OPEN)** If security confirms: the API does not accept/return `details`, `link`; HRM records only the result.

---

# 13. State / Status

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> SENT: sendHandoverItems
    SENT --> ACCEPTED: CONFIRM
    SENT --> QUESTIONED: QUESTION
    SENT --> RETURNED: RETURN
    QUESTIONED --> SENT: send again
    RETURNED --> SENT: send again
    ACCEPTED --> [*]
```

---

# 14. Data Requirements

| Data | Required | Note |
|---|---|---|
| Item type `kind` | Yes | PROJECT, DOCUMENT, CONTACT, ADMIN_RIGHT, OTHER |
| Title | Yes | ≤ 200 |
| Recipient | Yes | Current employee, not the leaver |
| Details, link | No | Waiting for D-OFB-04 |
| Due date | No | Default LWD − 2 working days |

---

# 15. Edge Cases

| Case | Behavior |
|---|---|
| The recipient also has an offboarding case | Warn on selection; does not block |
| LWD changes | The due date of items not yet `ACCEPTED` move with it |
| The recipient is on leave | The leaver changes the recipient after the recipient returns the item |

---

# 16. Permissions

| Role | View | Create/Update | Respond | Confirm complete |
|---|---|---|---|---|
| `LEAVER` | Own | ✅ | ❌ | ❌ |
| `LINE_MANAGER` | Team | ✅ prepare on behalf | ❌ | ✅ |
| `HANDOVER_RECEIVER` | Items sent to me | ❌ | ✅ | ❌ |
| `OFB_HR` | All | ❌ | ❌ | ❌ |

---

# 17. Acceptance Criteria

- **AC-001** The recipient sends CONFIRM for an item `SENT` → `ACCEPTED`, recording the person and time; the leaver and the manager can see it.
- **AC-002** QUESTION without `text` → `400`.
- **AC-003** Someone else calls respond → `403`.
- **AC-004** The manager confirms while an item is still `QUESTIONED` → `422 HANDOVER_ITEMS_OPEN`.

---

# 18. Non-functional

Audit of every response; notifications through the outbox ≤ 1 minute; handover inbox P95 ≤ 2 s.

---

# 19–21. Dependencies, Assumptions, Constraints

FEAT-OFB-001; busy calendar (Q-28); D-OFB-04 may remove two fields — designed so that they can be removed by configuration `Handover:AllowDetails`.

---

# 22. Glossary

| Term | Meaning |
|---|---|
| Handover item | A task, document, contact, or permission transferred to a recipient |
| Handover session | A meeting for the transfer, with a time and location |

---

# 24. Open Questions

| ID | Question |
|---|---|
| D-OFB-04 | Keep links or only codes; show item names; drop the Jira/Teams/Outlook suggestions? |
| FF-OFB-002-Q1 | May an item that is `ACCEPTED` be reopened? Spec: not in V1. |

---

# 25. Traceability

| Item | Reference |
|---|---|
| US | US-OFB-05, 18, 19 |
| AC | AC-UC-OFB-03 |
| API | `listHandoverItems`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`, `respondHandoverItem`, `scheduleHandoverSession`, `confirmHandoverComplete`, `getMyHandoverInbox` |

---

# 27. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 28. Approval

| Role | Decision | Date |
|---|---|---|
| Business Owner | Pending (D-OFB-04) | |
| Developer | Draft | 2026-11-22 |
