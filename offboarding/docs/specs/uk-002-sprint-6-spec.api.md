# API Technical Specification — `respondHandoverItem`

> [FEAT-OFB-002](uk-002-sprint-6-spec.ff.md) · [ENT-OFB-002](uk-002-sprint-6-spec.entity.md) · [C4 L4.2](../architecture/c4/04-code.md)

## 1. Overview

| Item | Value |
|---|---|
| Name | `respondHandoverItem` — Phản hồi hạng mục bàn giao |
| Endpoint | `POST /api/v1/offboarding/handover/{itemId}/response` |
| Purpose | Người nhận xác nhận, hỏi lại hoặc trả lại một hạng mục |

---

# 2. Authentication & Authorization

Bearer JWT. Vai trò `HANDOVER_RECEIVER`, scope `own items`: `item.receiver_id = caller`. Không phải người nhận nhưng thấy được hạng mục (người nghỉ, quản lý) → `403 ACCESS_DENIED`; không thấy → `404`.

---

# 3. Request

### Path

`itemId` int64.

### Body (`HandoverResponse`)

| Field | Type | Required | Rule |
|---|---|---|---|
| `action` | enum | Yes | `CONFIRM`, `QUESTION`, `RETURN` |
| `text` | string | Có với QUESTION, RETURN | 1–1000 ký tự sau trim |

---

# 4. Request Validation

| Layer | Rule | Error |
|---|---|---|
| Validator | `action` hợp lệ; `text` bắt buộc theo action | `400 VALIDATION_FAILED` |
| Domain | Hạng mục không ở `SENT` | `409 BUSINESS_CONFLICT` |
| Domain | Hồ sơ không `RUNNING` | `409 BUSINESS_CONFLICT` |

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
    H->>H: Kiểm receiver = caller
    H->>H: handover.Respond(item, action, text, actor)
    H->>DB: SaveChanges + event + outbox HandoverItemResponded
    H-->>C: HandoverItem
```

Steps:

1. Authorize (pipeline) + kiểm người nhận.
2. Load hạng mục, leaver, trạng thái hồ sơ.
3. Domain `Respond`: đổi trạng thái; QUESTION → `question = text`; RETURN → `return_reason = text`; `responded_at/by`; thêm `ofb_handover_event`.
4. Persist một transaction; outbox thông báo người nghỉ và quản lý (QUESTION/RETURN: ưu tiên cao).
5. Trả `200 HandoverItem` (bỏ `details`, `link` nếu `Handover:AllowDetails=false`).

---

# 6. Database

```sql
UPDATE hrm.ofb_handover_item
SET status=@status, question=COALESCE(@q, question), return_reason=COALESCE(@r, return_reason),
    responded_at=now(), responded_by=@actor, version=version+1, updated_at=now(), updated_by=@actor
WHERE id=@id AND status='SENT' AND version=@version;
```

0 dòng → `409`. Insert `ofb_handover_event`, `outbox_message`, `audit_log`.

---

# 7. Business Logic

BR-HO-01, 02 ([FF](uk-002-sprint-6-spec.ff.md#12-business-rules)); AC-UC-OFB-03.

---

# 8. Error Handling

| Case | HTTP | errorCode |
|---|---|---|
| Thiếu `text` / action sai | 400 | `VALIDATION_FAILED` |
| Không đăng nhập | 401 | `AUTH_INVALID_CREDENTIALS` |
| Không phải người nhận | 403 | `ACCESS_DENIED` |
| Không thấy hạng mục | 404 | `RESOURCE_NOT_FOUND` |
| Không ở `SENT` / hồ sơ không chạy | 409 | `BUSINESS_CONFLICT` |

---

# 10. Response

`200` — `HandoverItem` (`status`, `question`, `returnReason`, `respondedAt`, `receiver`, `TimeInfo`).

---

# 12. Error Example

```json
{ "status": 400, "errorCode": "VALIDATION_FAILED", "title": "Dữ liệu không hợp lệ",
  "errors": { "text": ["Nhập nội dung khi hỏi lại hoặc trả lại"] } }
```

---

# 13. Idempotency

CONFIRM lặp lại trên hạng mục đã `ACCEPTED` → `409` (client coi là đã xong). `Idempotency-Key` hỗ trợ như chung.

---

# 14. Concurrency

Người nghỉ sửa hạng mục trong lúc người nhận phản hồi → điều kiện `status='SENT' AND version` bảo đảm chỉ một bên thắng.

---

# 16. Observability

Log `HandoverItemResponded {itemId, action}` — không log `text`.

---

# 17. Performance

P95 ≤ 300 ms.

---

# 20–21. Examples

```http
POST /api/v1/offboarding/handover/1201/response
Content-Type: application/json

{ "action": "QUESTION", "text": "Bản mới nhất ở đâu?" }
```

```json
{ "id": 1201, "kind": "DOCUMENT", "title": "Quy trình đối soát", "status": "QUESTIONED",
  "question": "Bản mới nhất ở đâu?", "respondedAt": "2026-12-10T03:20:00Z" }
```

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |

---

# 23. Open Questions

| ID | Question |
|---|---|
| D-OFB-04 | Bỏ `details`, `link` khỏi request/response nếu chốt bảo mật. |
| API-HO-Q1 | Phản hồi cần `version` trong body? Hiện openapi không có; spec dùng điều kiện `status='SENT'`. |

---

# 24. References

[openapi.yaml](../api/openapi.yaml) · [AC-UC-OFB-03](../06-acceptance-criteria.md)
