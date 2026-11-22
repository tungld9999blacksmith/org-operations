# API Technical Specification — `completeTicket`

> Feature [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) · Entity [ENT-TKT-001](uk-002-sprint-3-spec.entity.md) · Sequence [02-sequence-diagrams §3](../architecture/uml/02-sequence-diagrams.md) · Code [C4 L4.2](../architecture/c4/04-code.md)

## 1. Overview

### 1.1 API Name

`completeTicket` — Hoàn thành ticket thực hiện.

### 1.2 Purpose

Bên được giao đóng ticket; với ticket cấp phát ghi mã tài sản từng người vào Sổ cấp phát.

### 1.3 Endpoint

`POST /api/v1/tickets/execution/{ticketId}/complete`

### 1.4 HTTP Method

`POST` — chuyển trạng thái, không idempotent tự nhiên (xem §13).

### 1.5 Scope

Ticket thực hiện của Onboarding (và Offboarding dùng chung handler).

---

# 2. Authentication & Authorization

## 2.1 Authentication

Bearer JWT (ADR-016).

## 2.2 Allowed Roles

`SUPPORT_STAFF` (scope `assigned`), `SUPPORT_LEAD` (scope `dept`).

## 2.3 Authorization Rules

- Người gọi = `assignee_id`, hoặc là trưởng của `department_id`.
- Ticket ngoài phạm vi đọc → `404 RESOURCE_NOT_FOUND`; đọc được nhưng không được hoàn thành → `403 ACCESS_DENIED`.

---

# 3. Request

## 3.1 Request Overview

### Request Headers

| Header | Required | Note |
|---|---|---|
| `Authorization` | Yes | Bearer |
| `Idempotency-Key` | Khuyến nghị | UUID |
| `Content-Type` | Yes | `application/json` |

### Path Parameters

| Name | Type | Rule |
|---|---|---|
| `ticketId` | int64 | > 0 |

## 3.2 Request Fields

| Field | Type | Required | Rule |
|---|---|---|---|
| `assetCodes[]` | array | Yes nếu `kind = PROVISION` | Mỗi người trong ticket đúng một dòng |
| `assetCodes[].personId` | int64 | Yes | Thuộc `tkt_ticket_person` |
| `assetCodes[].assetCode` | string | Yes | 1–50 ký tự, `^[A-Z0-9-]+$`, không trùng trong request |
| `note` | string | No | ≤ 1000 ký tự |

## 3.3 Field Technical Specification

### `assetCodes`

Chuẩn hoá: trim, upper-case trước khi kiểm.

---

# 4. Request Validation

| Layer | Rule | Error |
|---|---|---|
| FluentValidation | Định dạng, độ dài, trùng mã trong request | `400 VALIDATION_FAILED` |
| Domain | Ticket đã đóng | `409 TICKET_ALREADY_CLOSED` |
| Domain | Trạng thái không phải `ACCEPTED`/`DEPT_ASSIGNED` | `409 BUSINESS_CONFLICT` |
| Domain | `PROVISION` thiếu mã cho người nào | `422 ASSET_CODE_REQUIRED` + `violations[]` |
| Domain (callback) | Còn kết quả cần đạt của bên được giao chưa done | `422 OUTCOMES_OPEN` + `violations[]` |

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
    CB-->>H: ok hoặc OUTCOMES_OPEN
    H->>L: Record(person, assetCode, ticketId)
    H->>CB: OnCompleted(stepId, actor)
    H->>DB: SaveChanges + outbox (1 transaction)
    H-->>C: ExecutionTicket
```

## 5.2 Processing Steps

### Step 1 — Authorize

Pipeline `AuthorizationBehavior` kiểm vai trò; handler kiểm phạm vi trên ticket.

### Step 2 — Load

Tải ticket + `tkt_ticket_person` (tracking).

### Step 3 — Domain

`ticket.Complete(...)`: kiểm trạng thái, đủ mã nếu `PROVISION`; đặt `DONE`, `completed_*`; thêm lịch sử `COMPLETED`.

### Step 4 — Outcomes

`IStepTicketCallback.EnsureCanComplete` kiểm kết quả cần đạt có `assignee_type/ref` khớp bên được giao đều `completed_at` (BR-ONB-15).

### Step 5 — Ledger

Mỗi mã → `shared_asset_ledger` (`employee_ref`, `asset_kind` theo mẫu, `asset_code`, `issued_at = now`, `issued_by`, `source_ticket_id`).

### Step 6 — Callback

`OnCompleted`: chặng cập nhật trạng thái phụ trách, ghi audit.

### Step 7 — Persist

`TransactionBehavior`: một `SaveChanges`, outbox `TicketCompleted` (báo HR, cập nhật board).

### Step 8 — Respond

`200` với `ExecutionTicket`.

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

Một transaction Read Committed; `version` chống ghi đè; mã tài sản có unique `(asset_code) WHERE returned_at IS NULL` ở Sổ cấp phát.

---

# 7. Business Logic

### Rule 1 — BR-ONB-05

Cấp phát chỉ xong khi đủ mã từng người.

### Rule 2 — BR-ONB-15

Bên được giao phải xong phần kết quả của mình trước khi đóng ticket.

### Rule 3 — Mã đang cấp cho người khác

Mã đang ở Sổ cấp phát chưa trả → `422 ASSET_CODE_REQUIRED` với violation `code: "ASSET_IN_USE"`.

---

# 8. Error Handling

## 8.1 Error Response Standard

RFC 7807 ProblemDetails + `errorCode`, `traceId`, `violations[]` (422) — [api/README](../api/README.md).

## 8.2 Error Cases

| Case | HTTP | errorCode |
|---|---|---|
| Body sai định dạng | 400 | `VALIDATION_FAILED` |
| Không đăng nhập | 401 | `AUTH_INVALID_CREDENTIALS` |
| Không phải người được giao | 403 | `ACCESS_DENIED` |
| Không thấy ticket | 404 | `RESOURCE_NOT_FOUND` |
| Đã đóng | 409 | `TICKET_ALREADY_CLOSED` |
| Sai trạng thái / version | 409 | `BUSINESS_CONFLICT` |
| Thiếu mã | 422 | `ASSET_CODE_REQUIRED` |
| Kết quả còn mở | 422 | `OUTCOMES_OPEN` |

---

# 9. HTTP Status Codes

200, 400, 401, 403, 404, 409, 422, 500.

---

# 10. Response

## 10.1 Success Response

### HTTP Status

`200 OK`

### Response Body

`ExecutionTicket` (openapi), `status = DONE`, `history` có dòng hoàn thành.

---

# 11. Response Fields

| Field | Note |
|---|---|
| `id`, `code`, `title`, `status` | |
| `people[]` | Kèm `value` |
| `outcomes[]` | Trạng thái kết quả sau khi đóng |
| `history[]` | `action`, `actor`, `at` |
| `timeStatus`, `dueAt` | `TimeInfo` do backend tính |

---

# 12. Error Response Examples

## 12.1 Business rule

```json
{ "type": "https://hrm/errors/asset-code-required", "title": "Thiếu mã tài sản", "status": 422,
  "errorCode": "ASSET_CODE_REQUIRED", "traceId": "00-ab12…",
  "violations": [{ "code": "ASSET_CODE_REQUIRED", "target": "person:502", "message": "Chưa nhập mã tài sản cho Trần Thu Hà" }] }
```

## 12.2 Conflict

```json
{ "status": 409, "errorCode": "TICKET_ALREADY_CLOSED", "title": "Ticket đã đóng" }
```

---

# 13. Idempotency

`Idempotency-Key` lưu 24 h (bảng `idempotency_key`); lặp cùng key trả lại kết quả cũ. Không key mà ticket đã `DONE` → 409.

---

# 14. Concurrency / Race Condition

Hai người cùng hoàn thành: một thành công, người kia `409 BUSINESS_CONFLICT` (version) hoặc `TICKET_ALREADY_CLOSED`.

---

# 15. External Dependencies

Không gọi hệ thống ngoài đồng bộ; email/notification qua outbox.

---

# 16. Observability

## Logging

`TicketCompleted {ticketId, kind, assetCount}` — không log tên người.

## Metrics

`hrm_ticket_completed_total{kind}`, thời lượng handler.

---

# 17. Performance Requirements

P95 ≤ 500 ms với ≤ 50 người/ticket.

---

# 18. Retry & Timeout

## Timeout

30 s request.

## Retry

Client không tự retry; dùng `Idempotency-Key` nếu retry thủ công.

---

# 19. Versioning

`/api/v1`; thay đổi phá vỡ → `/api/v2`.

---

# 20. Example Request

```http
POST /api/v1/tickets/execution/412/complete
Authorization: Bearer …
Idempotency-Key: 5d1c…
Content-Type: application/json

{ "assetCodes": [ { "personId": 501, "assetCode": "TS-0412" } ], "note": "Đã bàn giao laptop" }
```

---

# 21. Example Success Response

```json
{ "id": 412, "code": "TKT-2026-0412", "title": "Chuẩn bị thiết bị", "status": "DONE",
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
| v1.0 | 2026-11-22 | Bản đầu |

---

# 24. Open Questions

| ID | Question |
|---|---|
| API-TKT-Q1 | Có kiểm mã tài sản với danh mục kho (Q-09)? V1: không. |

---

# 25. References

[openapi.yaml](../api/openapi.yaml) · [business-rules](../requirements/business-rules.md) · [06-acceptance-criteria AC-UC-ONB-03](../06-acceptance-criteria.md)
