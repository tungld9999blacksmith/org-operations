# Entity Specification — HandoverItem

## 1. Entity Information

| Field | Value |
| --- | --- |
| Entity ID | `ENT-OFB-002` |
| Entity | HandoverItem (+ HandoverSession, HandoverCompletion) |
| Tables | `ofb_handover_item`, `ofb_handover_session`, `ofb_handover_completion` |
| Aggregate | `Handover` theo `leaver_id` (logical root: leaver); items are edited through the aggregate to check completion |
| Module | `HRM.Offboarding` |
| Version / Status | `v1.0` / `Draft` |

---

# 2. Overview

Each item is one thing the leaver transfers to one recipient. The recipient decides its status.

---

# 3. Business Meaning

Example: "Project X — architecture document" (PROJECT) → Lê B, `QUESTIONED`, question "Where is the latest version?".

---

# 4. Identity & Keys

`id` bigint identity. No unique business key (titles may repeat).

---

# 5. Attributes

### `ofb_handover_item`

| Column | Type | Null | Note |
|---|---|---|---|
| `leaver_id` | bigint | No | FK `ofb_leaver` |
| `receiver_id` | bigint | No | Employee |
| `kind` | varchar(20) | No | PROJECT, DOCUMENT, CONTACT, ADMIN_RIGHT, OTHER |
| `title` | varchar(200) | No | |
| `details` | text | Yes | D-OFB-04 |
| `link` | varchar(500) | Yes | D-OFB-04; only `https://` |
| `due_date` | date | Yes | |
| `status` | varchar(20) | No | DRAFT, SENT, QUESTIONED, RETURNED, ACCEPTED |
| `question` | varchar(1000) | Yes | Latest question |
| `return_reason` | varchar(1000) | Yes | Latest return |
| `responded_at`, `responded_by` | timestamptz, bigint | Yes | |
| `sent_at` | timestamptz | Yes | |
| `version` + audit | | No | |

### `ofb_handover_session`

`leaver_id`, `receiver_id`, `start_at`, `end_at`, `place`, `topic`, `status` (PLANNED, DONE, CANCELLED).

### `ofb_handover_completion`

`leaver_id` (unique), `manager_id`, `confirmed_at`.

The full question/answer history is in `ofb_handover_event` (`item_id`, `action`, `text`, `actor_id`, `at`) — to be added to [05-data-model](../05-data-model.md).

---

# 6. Attribute Details

## `status`

Only the recipient changes it from `SENT`; the leaver/manager changes `DRAFT/QUESTIONED/RETURNED → SENT` when sending.

## `details`, `link`

Configure `Handover:AllowDetails=false` → the domain ignores/does not store it, the API returns `null` (D-OFB-04).

---

# 7. Relationships

```mermaid
erDiagram
    ofb_leaver ||--o{ ofb_handover_item : has
    ofb_leaver ||--o{ ofb_handover_session : has
    ofb_leaver ||--o| ofb_handover_completion : confirmed_by
    ofb_handover_item ||--o{ ofb_handover_event : logs
```

---

# 8. Lifecycle

Xem [FF §13](uk-002-sprint-6-spec.ff.md#13-state--status).

| Method | Guard | Effect |
|---|---|---|
| `Send(items)` | Case `RUNNING`; item DRAFT/QUESTIONED/RETURNED | `SENT`, `sent_at`, outbox notifies the recipient |
| `Respond(item, action, text, actor)` | actor = receiver; item `SENT`; text for QUESTION/RETURN | New status, event, outbox notifies the leaver + manager |
| `ConfirmComplete(manager)` | Every item `ACCEPTED`; ≥ 1 item | Insert completion; `HandoverCompleted` |

---

# 9. Business Rules

BR-HO-01…03 ([FF §12](uk-002-sprint-6-spec.ff.md#12-business-rules)), BR-OFB-15.

---

# 10. Data Integrity

`CHECK (receiver_id <> leaver employee)` checked in the domain; `CHECK status IN (...)`; `CHECK link ~ '^https://'`.

---

# 11. Index

| Index | Purpose |
|---|---|
| `(receiver_id, status)` | Handover inbox |
| `(leaver_id)` | Portal, tracker |
| `(due_date) WHERE status <> 'ACCEPTED'` | Overdue |

---

# 12. Ownership & Authorization

The leaver owns the content; the recipient owns the response; the manager owns the completion confirmation. Queries always filter by scope (own/team/receiver).

---

# 13. Audit

Shared columns + `ofb_handover_event` + `audit_log` when completion is confirmed.

---

# 15. Sensitivity

`details`, `link` may contain confidential project information → Confidential; not sent to AI; not included in emails (emails contain only the title and a link to HRM).

---

# 16. Retention

Follows the offboarding case; sent items are not deleted.

---

# 17. Example

```json
{ "id": 1201, "kind": "DOCUMENT", "title": "Reconciliation procedure", "receiver": { "id": 52, "name": "Lê B" },
  "status": "QUESTIONED", "question": "Where is the latest version?", "details": null, "link": null }
```

---

# 18. API References

`listHandoverItems`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`, `respondHandoverItem`, `scheduleHandoverSession`, `confirmHandoverComplete`, `getMyHandoverInbox` — [respondHandoverItem](uk-002-sprint-6-spec.api.md).

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-OFB-002-Q1 | Keep the history of several question/answer rounds (event table)? — spec: yes. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |
