# API Technical Specification — `completeTicket`

> Feature [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) · Entity [ENT-TKT-001](uk-002-sprint-3-spec.entity.md) · Sequence [02-sequence-diagrams §3](../architecture/uml/02-sequence-diagrams.md) · Code [C4 L4.2](../architecture/c4/04-code.md)

## 1. Overview

### 1.1 API Name

`completeTicket` — Complete an execution ticket.

### 1.2 Purpose

The assigned party closes the ticket; for issuing tickets, the asset code of each person is recorded in the Asset ledger.

### 1.3 Endpoint

`POST /api/v1/tickets/execution/{ticketId}/complete`

### 1.4 HTTP Method

`POST` — a status transition, not naturally idempotent (see §13).

### 1.5 Scope

Execution tickets of Onboarding (Offboarding shares the handler).

---

# 2. Authentication & Authorization

## 2.1 Authentication

Bearer JWT (ADR-016).

## 2.2 Allowed Roles

`SUPPORT_STAFF` (scope `assigned`), `SUPPORT_LEAD` (scope `dept`).

## 2.3 Authorization Rules

- The caller = `assignee_id`, or is the lead of `department_id`.
- A ticket outside the read scope → `404 RESOURCE_NOT_FOUND`; readable but not allowed to complete → `403 ACCESS_DENIED`.

---

# 3. Request

## 3.1 Request Overview

### Request Headers

| Header | Required | Note |
|---|---|---|
| `Authorization` | Yes | Bearer |
| `Idempotency-Key` | Recommended | UUID |
| `Content-Type` | Yes | `application/json` |

### Path Parameters

| Name | Type | Rule |
|---|---|---|
| `ticketId` | int64 | > 0 |

## 3.2 Request Fields

| Field | Type | Required | Rule |
|---|---|---|---|
| `assetCodes[]` | array | Yes if `kind = PROVISION` | Exactly one row per person in the ticket |
| `assetCodes[].personId` | int64 | Yes | Belongs to `tkt_ticket_person` |
| `assetCodes[].assetCode` | string | Yes | 1–50 characters, `^[A-Z0-9-]+$`, no duplicates in the request |
| `note` | string | No | ≤ 1000 characters |

## 3.3 Field Technical Specification

### `assetCodes`

Normalization: trim and upper-case before checking.

---

# 4. Request Validation

| Layer | Rule | Error |
|---|---|---|
| FluentValidation | Format, length, duplicate codes in the request | `400 VALIDATION_FAILED` |
| Domain | Ticket already closed | `409 TICKET_ALREADY_CLOSED` |
| Domain | Status is not `ACCEPTED`/`DEPT_ASSIGNED` | `409 BUSINESS_CONFLICT` |
| Domain | `PROVISION` is missing the code of someone | `422 ASSET_CODE_REQUIRED` + `violations[]` |
| Domain (callback) | A required outcome of the assigned party is not done | `422 OUTCOMES_OPEN` + `violations[]` |

---

# 5. Internal Processing

## 5.1 Processing Flow

```mermaid
sequenceDiagram
    participant C as TicketsEndpoints
    participant H as CompleteTicketHandler
    participant R as ITicketRepository
    participant CB as IStepTicketCallback (Onboarding)
    participant L as IAssetLedger
    participant DB as HrmDbContext
    C->>H: CompleteTicketCommand
    H->>R: GetAsync(ticketId)
    H->>H: ticket.Complete(actor, assetCodes)
    H->>CB: EnsureCanComplete(stepId, assigneeSide)
    CB-->>H: ok or OUTCOMES_OPEN
    H->>L: Record(person, assetCode, ticketId)
    H->>CB: OnCompleted(stepId, actor)
    H->>DB: SaveChanges + outbox (1 transaction)
    H-->>C: ExecutionTicket
```

## 5.2 Processing Steps

### Step 1 — Authorize

Pipeline `AuthorizationBehavior` checks the role; the handler checks the scope on the ticket.

### Step 2 — Load

Load the ticket + `tkt_ticket_person` (tracking).

### Step 3 — Domain

`ticket.Complete(...)`: check the status, and that all codes are present if `PROVISION`; set `DONE`, `completed_*`; add history `COMPLETED`.

### Step 4 — Outcomes

`IStepTicketCallback.EnsureCanComplete` check that the required outcomes with `assignee_type/ref` matching the assigned party are all `completed_at` (BR-ONB-15).

### Step 5 — Ledger

Each code → `shared_asset_ledger` (`employee_ref`, `asset_kind` from the template, `asset_code`, `issued_at = now`, `issued_by`, `source_ticket_id`).

### Step 6 — Callback

`OnCompleted`: the step updates its assignment status and writes the audit.

### Step 7 — Persist

`TransactionBehavior`: one `SaveChanges`, outbox `TicketCompleted` (notify HR, update the board).

### Step 8 — Respond

`200` with `ExecutionTicket`.

---

# 6. Database / Entity Interaction

## 6.1 Entities Used

| Table | Access |
|---|---|
| `tkt_ticket`, `tkt_ticket_person`, `tkt_ticket_history` | Read/Write |
| `onb_outcome` | Read (qua callback) |
| `onb_step` | Write (qua callback) |
| `shared_asset_ledger` | Insert |
| `outbox_message`, `audit_log` | Insert |

## 6.2 Read Data

```sql
SELECT count(*) FROM hrm.onb_outcome
WHERE step_id = @stepId AND completed_at IS NULL
  AND assignee_type = @side AND assignee_ref = @ref;
```

## 6.3 Write Data

```sql
UPDATE hrm.tkt_ticket SET status='DONE', completed_at=now(), completed_by=@actor,
  version = version + 1, updated_at=now(), updated_by=@actor
WHERE id=@id AND version=@version;
```

## 6.4 Database Transaction

One Read Committed transaction; `version` prevents overwrites; asset codes have a unique constraint on `(asset_code) WHERE returned_at IS NULL` in the Asset ledger.

---

# 7. Business Logic

### Rule 1 — BR-ONB-05

Issuing is done only when the code of every person is present.

### Rule 2 — BR-ONB-15

The assigned party must finish its own outcomes before closing the ticket.

### Rule 3 — Code already issued to someone else

A code in the Asset ledger that has not been returned → `422 ASSET_CODE_REQUIRED` with violation `code: "ASSET_IN_USE"`.

---

# 8. Error Handling

## 8.1 Error Response Standard

RFC 7807 ProblemDetails + `errorCode`, `traceId`, `violations[]` (422) — [api/README](../api/README.md).

## 8.2 Error Cases

| Case | HTTP | errorCode |
|---|---|---|
| Malformed body | 400 | `VALIDATION_FAILED` |
| Not signed in | 401 | `AUTH_INVALID_CREDENTIALS` |
| Not the assignee | 403 | `ACCESS_DENIED` |
| Ticket not found | 404 | `RESOURCE_NOT_FOUND` |
| Already closed | 409 | `TICKET_ALREADY_CLOSED` |
| Wrong status / version | 409 | `BUSINESS_CONFLICT` |
| Codes missing | 422 | `ASSET_CODE_REQUIRED` |
| Outcomes still open | 422 | `OUTCOMES_OPEN` |

---

# 9. HTTP Status Codes

200, 400, 401, 403, 404, 409, 422, 500.

---

# 10. Response

## 10.1 Success Response

### HTTP Status

`200 OK`

### Response Body

`ExecutionTicket` (openapi), `status = DONE`, `history` has a completion entry.

---

# 11. Response Fields

| Field | Note |
|---|---|
| `id`, `code`, `title`, `status` | |
| `people[]` | With `value` |
| `outcomes[]` | Outcome status after closing |
| `history[]` | `action`, `actor`, `at` |
| `timeStatus`, `dueAt` | `TimeInfo` calculated by the backend |

---

# 12. Error Response Examples

## 12.1 Business rule

```json
{ "type": "https://hrm/errors/asset-code-required", "title": "Asset code missing", "status": 422,
  "errorCode": "ASSET_CODE_REQUIRED", "traceId": "00-ab12…",
  "violations": [{ "code": "ASSET_CODE_REQUIRED", "target": "person:502", "message": "No asset code entered for Trần Thu Hà" }] }
```

## 12.2 Conflict

```json
{ "status": 409, "errorCode": "TICKET_ALREADY_CLOSED", "title": "The ticket is closed" }
```

---

# 13. Idempotency

`Idempotency-Key` kept 24 h (table `idempotency_key`); a repeated call with the same key returns the previous result. Without a key when the ticket is already `DONE` → 409.

---

# 14. Concurrency / Race Condition

Two people complete at the same time: one succeeds, the other gets `409 BUSINESS_CONFLICT` (version) or `TICKET_ALREADY_CLOSED`.

---

# 15. External Dependencies

No synchronous calls to external systems; email/notifications go through the outbox.

---

# 16. Observability

## Logging

`TicketCompleted {ticketId, kind, assetCount}` — people names are not logged.

## Metrics

`hrm_ticket_completed_total{kind}`, handler duration.

---

# 17. Performance Requirements

P95 ≤ 500 ms with ≤ 50 people/ticket.

---

# 18. Retry & Timeout

## Timeout

30 s request.

## Retry

The client does not retry automatically; use `Idempotency-Key` for a manual retry.

---

# 19. Versioning

`/api/v1`; breaking change → `/api/v2`.

---

# 20. Example Request

```http
POST /api/v1/tickets/execution/412/complete
Authorization: Bearer …
Idempotency-Key: 5d1c…
Content-Type: application/json

{ "assetCodes": [ { "personId": 501, "assetCode": "TS-0412" } ], "note": "Laptop handed over" }
```

---

# 21. Example Success Response

```json
{ "id": 412, "code": "TKT-2026-0412", "title": "Prepare equipment", "status": "DONE",
  "timeStatus": "ON_TRACK", "dueAt": "2026-11-28T10:00:00Z",
  "history": [{ "action": "COMPLETED", "actor": "Phạm Minh Khoa", "at": "2026-11-26T08:12:00Z" }] }
```

---

# 22. Example Error Response

Xem §12.

---

# 23. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 24. Open Questions

| ID | Question |
|---|---|
| API-TKT-Q1 | Check asset codes against the inventory catalog (Q-09)? V1: no. |

---

# 25. References

[openapi.yaml](../api/openapi.yaml) · [business-rules](../requirements/business-rules.md) · [06-acceptance-criteria AC-UC-ONB-03](../06-acceptance-criteria.md)
