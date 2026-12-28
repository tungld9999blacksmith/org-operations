# API Technical Specification — `respondHandoverItem`

> [FEAT-OFB-002](uk-002-sprint-6-spec.ff.md) · [ENT-OFB-002](uk-002-sprint-6-spec.entity.md) · [C4 L4.2](../architecture/c4/04-code.md)

## 1. Overview

| Item | Value |
|---|---|
| Name | `respondHandoverItem` — Respond to a handover item |
| Endpoint | `POST /api/v1/offboarding/handover/{itemId}/response` |
| Purpose | The recipient confirms, questions, or returns an item |

---

# 2. Authentication & Authorization

Bearer JWT. Role `HANDOVER_RECEIVER`, scope `own items`: `item.receiver_id = caller`. Not the recipient but able to see the item (leaver, manager) → `403 ACCESS_DENIED`; cannot see it → `404`.

---

# 3. Request

### Path

`itemId` int64.

### Body (`HandoverResponse`)

| Field | Type | Required | Rule |
|---|---|---|---|
| `action` | enum | Yes | `CONFIRM`, `QUESTION`, `RETURN` |
| `text` | string | Yes for QUESTION, RETURN | 1–1000 characters after trim |

---

# 4. Request Validation

| Layer | Rule | Error |
|---|---|---|
| Validator | `action` valid; `text` required depending on the action | `400 VALIDATION_FAILED` |
| Domain | The item is not in `SENT` | `409 BUSINESS_CONFLICT` |
| Domain | The case is not `RUNNING` | `409 BUSINESS_CONFLICT` |

---

# 5. Internal Processing

```mermaid
sequenceDiagram
    participant C as HandoverEndpoints
    participant H as RespondHandoverItemHandler
    participant R as IHandoverRepository
    participant DB as HrmDbContext
    C->>H: RespondHandoverItemCommand
    H->>R: GetItemWithLeaver(itemId)
    H->>H: Check receiver = caller
    H->>H: handover.Respond(item, action, text, actor)
    H->>DB: SaveChanges + event + outbox HandoverItemResponded
    H-->>C: HandoverItem
```

Steps:

1. Authorize (pipeline) + check the recipient.
2. Load the item, the leaver, and the case status.
3. Domain `Respond`: change status; QUESTION → `question = text`; RETURN → `return_reason = text`; `responded_at/by`; adds `ofb_handover_event`.
4. Persist in one transaction; outbox notification to the leaver and the manager (QUESTION/RETURN: high priority).
5. Return `200 HandoverItem` (omit `details`, `link` if `Handover:AllowDetails=false`).

---

# 6. Database

```sql
UPDATE hrm.ofb_handover_item
SET status=@status, question=COALESCE(@q, question), return_reason=COALESCE(@r, return_reason),
    responded_at=now(), responded_by=@actor, version=version+1, updated_at=now(), updated_by=@actor
WHERE id=@id AND status='SENT' AND version=@version;
```

0 rows → `409`. Insert `ofb_handover_event`, `outbox_message`, `audit_log`.

---

# 7. Business Logic

BR-HO-01, 02 ([FF](uk-002-sprint-6-spec.ff.md#12-business-rules)); AC-UC-OFB-03.

---

# 8. Error Handling

| Case | HTTP | errorCode |
|---|---|---|
| Missing `text` / action sai | 400 | `VALIDATION_FAILED` |
| Not signed in | 401 | `AUTH_INVALID_CREDENTIALS` |
| Not the recipient | 403 | `ACCESS_DENIED` |
| Item not found | 404 | `RESOURCE_NOT_FOUND` |
| Not in `SENT` / case not running | 409 | `BUSINESS_CONFLICT` |

---

# 10. Response

`200` — `HandoverItem` (`status`, `question`, `returnReason`, `respondedAt`, `receiver`, `TimeInfo`).

---

# 12. Error Example

```json
{ "status": 400, "errorCode": "VALIDATION_FAILED", "title": "Invalid data",
  "errors": { "text": ["Enter the content when you question or return an item"] } }
```

---

# 13. Idempotency

A repeated CONFIRM on an item already `ACCEPTED` → `409` (the client treats it as done). `Idempotency-Key` is supported as in the shared rules.

---

# 14. Concurrency

The leaver edits the item while the recipient responds → the condition `status='SENT' AND version` ensures that only one side wins.

---

# 16. Observability

Log `HandoverItemResponded {itemId, action}` — not logged: `text`.

---

# 17. Performance

P95 ≤ 300 ms.

---

# 20–21. Examples

```http
POST /api/v1/offboarding/handover/1201/response
Content-Type: application/json

{ "action": "QUESTION", "text": "Where is the latest version?" }
```

```json
{ "id": 1201, "kind": "DOCUMENT", "title": "Reconciliation procedure", "status": "QUESTIONED",
  "question": "Where is the latest version?", "respondedAt": "2026-12-10T03:20:00Z" }
```

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 23. Open Questions

| ID | Question |
|---|---|
| D-OFB-04 | Remove `details`, `link` from the request/response if security confirms. |
| API-HO-Q1 | Does the response need `version` in the body? The current openapi does not have it; the spec uses the condition `status='SENT'`. |

---

# 24. References

[openapi.yaml](../api/openapi.yaml) · [AC-UC-OFB-03](../06-acceptance-criteria.md)
