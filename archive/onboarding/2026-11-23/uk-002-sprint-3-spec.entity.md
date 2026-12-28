# Entity Specification — ExecutionTicket

## 1. Entity Information

| Field | Value |
| --- | --- |
| Entity ID | `ENT-TKT-001` |
| Entity Name | ExecutionTicket (execution ticket) |
| Table | `tkt_ticket` (+ `tkt_ticket_history`, `tkt_ticket_person`) |
| Module | `HRM.TicketManagement` (M3); used by Onboarding, Offboarding |
| Aggregate | `ExecutionTicket` is the aggregate root |
| Version | `v1.0` |
| Status | `Draft` |
| Related Feature | [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) |
| Related Data Model | [05-data-model](../05-data-model.md), [DATABASE.md](../DATABASE.md) |
| Last Updated | `2026-11-22` |

---

# 2. Entity Overview

## 2.1 Description

The assignment of a department or a person to complete one step of a process. It has its own life cycle and calls back the module that owns the step when the status changes.

## 2.2 Business Purpose

Records the commitment, response, and result of the back office; it is the source of the step’s assignment status.

## 2.3 Scope

- Includes: execution tickets of onboarding/offboarding, history, per-person table.
- Does not include: approval tickets (leave, OT) — same module M3 but a different type.

---

# 3. Business Meaning

## Definition

One ticket = one step × one receiving party. A declined step can have several tickets over time; only one ticket is open at any time.

## Example

`TKT-2026-0412` "Prepare equipment" sent to Phạm Minh Khoa, accept by 24/11 17:00, 3 new hires, status `ACCEPTED`.

## Terminology

| Term | Meaning |
|---|---|
| `source_module` / `source_ref` | Module and id of the step that owns the ticket (`ONB`, `onb_step.id`) |
| `template_code` | Ticket template: `EQUIPMENT`, `ACCOUNT`, `SEAT`, `CARD`, `INSURANCE`, `ORIENTATION`, `GENERIC` |
| `kind` | `PROVISION` (issuing, needs asset codes) or `TASK` |

---

# 4. Identity & Keys

## 4.1 Primary Key

| Key | Type |
|---|---|
| `id` | `bigint` identity |

### Rules

- The id does not reveal the sequence to people out of scope (out-of-scope access returns 404).

## 4.2 Candidate / Unique Keys

| Key | Rule |
|---|---|
| `code` | Unique across the system, in the form `TKT-YYYY-NNNN` |
| `(source_module, source_ref) WHERE status NOT IN ('DECLINED','DONE')` | One open ticket per step |

---

# 5. Attributes

| Column | Type | Null | Description |
|---|---|---|---|
| `id` | bigint | No | PK |
| `code` | varchar(20) | No | Display code |
| `source_module` | varchar(10) | No | `ONB` / `OFB` |
| `source_ref` | bigint | No | Step id |
| `kind` | varchar(20) | No | `PROVISION` / `TASK` |
| `template_code` | varchar(30) | No | Template |
| `title` | varchar(200) | No | Title |
| `description` | text | Yes | Description written by HR |
| `target_type` | varchar(10) | No | `DEPT` / `USER` |
| `department_id` | bigint | Yes | Receiving department |
| `assignee_id` | bigint | Yes | Recipient / assigned person |
| `status` | varchar(20) | No | Xem §8 |
| `accept_due_at` | timestamptz | Yes | Accept by (tickets to a named person) |
| `due_at` | timestamptz | No | Completion due date = step due date |
| `decline_reason` | varchar(500) | Yes | Decline reason |
| `email_sent_at` | timestamptz | Yes | When HR chooses to send an email |
| `completed_at`, `completed_by` | timestamptz, bigint | Yes | Completion |
| `version` | integer | No | Concurrency |
| `created_at`, `created_by`, `updated_at`, `updated_by` | — | No | Audit chung |

Child tables:

| Table | Columns |
|---|---|
| `tkt_ticket_person` | `ticket_id`, `person_ref`, `value` (per-person values), `asset_code` |
| `tkt_ticket_history` | `ticket_id`, `action` (CREATED, ACCEPTED, DECLINED, DISPATCHED, PROGRESS, COMPLETED), `actor_id`, `note`, `at` |

---

# 6. Attribute Details

## `accept_due_at`

| Property | Value |
|---|---|
| Type | `timestamptz` |
| Default | 17:00 on the next working day after `created_at` (configured by `Tickets:AcceptCutoff`) |

### Business Meaning

The time by which the recipient must respond (BR-ONB-17).

### Constraints

- Present only when `target_type = USER`; calculated with `IBusinessCalendar`.

## `tkt_ticket_person.asset_code`

### Business Meaning

The asset code issued to that person (BR-ONB-05).

### Constraints

- Required for every row when `kind = PROVISION` on completion; unique within the ticket.

---

# 7. Relationships

## 7.1 Relationship Overview

```mermaid
erDiagram
    onb_step ||--o{ tkt_ticket : "source_ref"
    tkt_ticket ||--o{ tkt_ticket_person : has
    tkt_ticket ||--o{ tkt_ticket_history : logs
    tkt_ticket ||--o{ shared_asset_ledger : "source_ticket_id"
```

## 7.2 Relationship Details

| From | To | Cardinality | Rule |
|---|---|---|---|
| `tkt_ticket` | `onb_step` | N:1 (logical) | No hard FK between modules; referenced through `source_module`, `source_ref` |
| `tkt_ticket` | `tkt_ticket_person` | 1:N | Deleted with the ticket |
| `tkt_ticket` | `shared_asset_ledger` | 1:N | Written on completion `PROVISION` |

### Relationship Rules

- Module M3 does not read the table `onb_*`; it reports back through `IStepTicketCallback`.

---

# 8. Entity Lifecycle / State

## 8.1 States

`PENDING`, `SENT`, `ACCEPTED`, `DEPT_ASSIGNED`, `DECLINED`, `DONE` (xem [FF §13](uk-002-sprint-3-spec.ff.md#13-state--status)).

## 8.2 State Transition

```mermaid
stateDiagram-v2
    [*] --> PENDING
    [*] --> SENT
    PENDING --> ACCEPTED
    PENDING --> DECLINED
    SENT --> DEPT_ASSIGNED
    ACCEPTED --> DONE
    DEPT_ASSIGNED --> DONE
```

## 8.3 Transition Rules

| Transition | Who | Guard | Side effect |
|---|---|---|---|
| → ACCEPTED | `assignee_id` | `status = PENDING` | Callback `OnAccepted` |
| → DECLINED | `assignee_id` | reason 1–500 characters | Callback `OnDeclined`, outbox notifies HR |
| → DEPT_ASSIGNED | lead `department_id` | the selected person belongs to the department | `assignee_id` = that person |
| → DONE | `assignee_id` or the department lead | this party’s outcomes are done; all codes present if `PROVISION` | Write to the Asset ledger, callback `OnCompleted` |

---

# 9. Business Rules & Constraints

## BR-ENT-TKT-01 — One open ticket per step

Creating a ticket while the step has an open ticket → `409 BUSINESS_CONFLICT`.

## BR-ENT-TKT-02 — Final statuses do not change

`DONE`, `DECLINED` is final; any operation → `409 TICKET_ALREADY_CLOSED`.

## BR-ENT-TKT-03 — Issuing needs codes (BR-ONB-05)

`PROVISION` is missing a code → `422 ASSET_CODE_REQUIRED`.

---

# 10. Data Integrity

## Required Relationships

Every ticket has a `source_ref` valid at creation time (checked in Application).

## Referential Integrity

FK trong M3: `tkt_ticket_person`, `tkt_ticket_history` → `tkt_ticket` (`ON DELETE CASCADE` only for draft data; sent tickets are not deleted).

## Uniqueness

`code`; partial index: one open ticket per step; `(ticket_id, person_ref)`.

## Validation

`CHECK (target_type='DEPT' AND department_id IS NOT NULL OR target_type='USER' AND assignee_id IS NOT NULL)`.

---

# 11. Index & Query Requirements

| Index | Purpose |
|---|---|
| `(assignee_id, status)` | Inbox "Mine" |
| `(department_id, status)` | Inbox "Department" |
| `(accept_due_at) WHERE status='PENDING'` | Reminder job for overdue acceptance |
| `(due_at) WHERE completed_at IS NULL` | Overdue completion |

### Important Query Patterns

`listMyTickets`: theo `assignee_id` or the department the caller leads, filter by status, sort `due_at`.

---

# 12. Ownership & Authorization

## Ownership Rule

M3 owns the tables; the source module owns the business meaning.

## Authorization Rules

Recipient, assigned person, lead of the receiving department, HR of the source process. Others → 404.

---

# 13. Audit Fields

Shared audit columns + `tkt_ticket_history` for every status transition (NFR-AUD-01).

---

# 14. Data Source & Ownership

## Source of Truth

HRM; no synchronization with external ticket systems in V1.

---

# 15. Data Sensitivity & Security

The per-person table contains names, job titles, and configuration values — Internal. It contains no Citizen ID or salary.

## Security Rules

The per-person table is returned only to people with access to the ticket.

---

# 16. Retention & Deletion

## Retention

Follows the source process (Q-12).

## Deletion Strategy

Never deleted; recovery tickets on removing a new hire move to `DECLINED` with a system reason (outside the sprint).

## Deletion Rules

Only tickets created in a process `DRAFT` and not yet sent can be hard-deleted.

---

# 17. Example Data

```json
{ "id": 412, "code": "TKT-2026-0412", "sourceModule": "ONB", "sourceRef": 88, "kind": "PROVISION",
  "templateCode": "EQUIPMENT", "targetType": "USER", "assigneeId": 31, "status": "ACCEPTED",
  "acceptDueAt": "2026-11-24T10:00:00Z", "dueAt": "2026-11-28T10:00:00Z",
  "people": [{ "personRef": 501, "value": "Laptop 14\", 16GB", "assetCode": null }] }
```

---

# 18. API References

## Used By

`createStepTicket`, `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeTicket`.

## Related API Specification

[completeTicket](uk-002-sprint-3-spec.api.md)

---

# 19. Related Entities

`onb_step`, `onb_outcome`, `shared_asset_ledger`, `ofb_*` (shared with offboarding).

---

# 20. Related Functional Specifications

[FEAT-ONB-002](uk-002-sprint-3-spec.ff.md)

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-TKT-001-Q1 | Is a separate status `CANCELLED` needed for tickets withdrawn when a person is removed? Proposal: add it in Sprint 7. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 23. Approval

| Role | Decision | Date |
|---|---|---|
| Developer | Draft | 2026-11-22 |
