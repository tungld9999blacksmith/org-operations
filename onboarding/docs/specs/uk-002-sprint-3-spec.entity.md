# Entity Specification — ExecutionTicket

## 1. Entity Information

| Field | Value |
| --- | --- |
| Entity ID | `ENT-TKT-001` |
| Entity Name | ExecutionTicket (ticket thực hiện) |
| Table | `tkt_ticket` (+ `tkt_ticket_history`, `tkt_ticket_person`) |
| Module | `HRM.TicketManagement` (M3); dùng bởi Onboarding, Offboarding |
| Aggregate | `ExecutionTicket` là aggregate root |
| Version | `v1.0` |
| Status | `Draft` |
| Related Feature | [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) |
| Related Data Model | [05-data-model](../05-data-model.md), [DATABASE.md](../DATABASE.md) |
| Last Updated | `2026-11-22` |

---

# 2. Entity Overview

## 2.1 Description

Việc giao cho một phòng hoặc một người để hoàn thành một chặng của process. Có vòng đời riêng, gọi lại module sở hữu chặng khi đổi trạng thái.

## 2.2 Business Purpose

Ghi nhận cam kết, phản hồi và kết quả của back-office; là nguồn cho trạng thái phụ trách của chặng.

## 2.3 Scope

- Gồm: ticket thực hiện của onboarding/offboarding, lịch sử, bảng theo người.
- Không gồm: ticket phê duyệt (nghỉ phép, OT) — cùng module M3 nhưng khác loại.

---

# 3. Business Meaning

## Definition

Một ticket = một chặng × một bên nhận. Chặng bị từ chối có thể có nhiều ticket theo thời gian; tại một thời điểm chỉ một ticket mở.

## Example

`TKT-2026-0412` "Chuẩn bị thiết bị" gửi Phạm Minh Khoa, hạn chấp nhận 24/11 17:00, 3 người mới, trạng thái `ACCEPTED`.

## Terminology

| Term | Meaning |
|---|---|
| `source_module` / `source_ref` | Module và id chặng sở hữu ticket (`ONB`, `onb_step.id`) |
| `template_code` | Mẫu ticket: `EQUIPMENT`, `ACCOUNT`, `SEAT`, `CARD`, `INSURANCE`, `ORIENTATION`, `GENERIC` |
| `kind` | `PROVISION` (cấp phát, cần mã tài sản) hoặc `TASK` |

---

# 4. Identity & Keys

## 4.1 Primary Key

| Key | Type |
|---|---|
| `id` | `bigint` identity |

### Rules

- Id không lộ thứ tự cho người ngoài phạm vi (truy cập ngoài phạm vi trả 404).

## 4.2 Candidate / Unique Keys

| Key | Rule |
|---|---|
| `code` | Duy nhất toàn hệ thống, dạng `TKT-YYYY-NNNN` |
| `(source_module, source_ref) WHERE status NOT IN ('DECLINED','DONE')` | Một ticket mở cho một chặng |

---

# 5. Attributes

| Column | Type | Null | Description |
|---|---|---|---|
| `id` | bigint | No | PK |
| `code` | varchar(20) | No | Mã hiển thị |
| `source_module` | varchar(10) | No | `ONB` / `OFB` |
| `source_ref` | bigint | No | Id chặng |
| `kind` | varchar(20) | No | `PROVISION` / `TASK` |
| `template_code` | varchar(30) | No | Mẫu |
| `title` | varchar(200) | No | Tiêu đề |
| `description` | text | Yes | Mô tả HR soạn |
| `target_type` | varchar(10) | No | `DEPT` / `USER` |
| `department_id` | bigint | Yes | Phòng nhận |
| `assignee_id` | bigint | Yes | Người nhận / người được phân công |
| `status` | varchar(20) | No | Xem §8 |
| `accept_due_at` | timestamptz | Yes | Hạn chấp nhận (ticket đích danh) |
| `due_at` | timestamptz | No | Hạn hoàn thành = hạn chặng |
| `decline_reason` | varchar(500) | Yes | Lý do từ chối |
| `email_sent_at` | timestamptz | Yes | Khi HR chọn gửi email |
| `completed_at`, `completed_by` | timestamptz, bigint | Yes | Hoàn thành |
| `version` | integer | No | Concurrency |
| `created_at`, `created_by`, `updated_at`, `updated_by` | — | No | Audit chung |

Bảng con:

| Table | Columns |
|---|---|
| `tkt_ticket_person` | `ticket_id`, `person_ref`, `value` (giá trị theo người), `asset_code` |
| `tkt_ticket_history` | `ticket_id`, `action` (CREATED, ACCEPTED, DECLINED, DISPATCHED, PROGRESS, COMPLETED), `actor_id`, `note`, `at` |

---

# 6. Attribute Details

## `accept_due_at`

| Property | Value |
|---|---|
| Type | `timestamptz` |
| Default | 17:00 ngày làm việc kế tiếp sau `created_at` (cấu hình `Tickets:AcceptCutoff`) |

### Business Meaning

Mốc người nhận phải phản hồi (BR-ONB-17).

### Constraints

- Chỉ có khi `target_type = USER`; tính bằng `IBusinessCalendar`.

## `tkt_ticket_person.asset_code`

### Business Meaning

Mã tài sản đã cấp cho người đó (BR-ONB-05).

### Constraints

- Bắt buộc mỗi dòng khi `kind = PROVISION` lúc hoàn thành; duy nhất trong ticket.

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
| `tkt_ticket` | `onb_step` | N:1 (logic) | Không FK cứng giữa module; tham chiếu qua `source_module`, `source_ref` |
| `tkt_ticket` | `tkt_ticket_person` | 1:N | Xoá theo ticket |
| `tkt_ticket` | `shared_asset_ledger` | 1:N | Ghi khi hoàn thành `PROVISION` |

### Relationship Rules

- Module M3 không đọc bảng `onb_*`; báo lại qua `IStepTicketCallback`.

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
| → DECLINED | `assignee_id` | lý do 1–500 ký tự | Callback `OnDeclined`, outbox báo HR |
| → DEPT_ASSIGNED | trưởng `department_id` | người được chọn thuộc phòng | `assignee_id` = người đó |
| → DONE | `assignee_id` hoặc trưởng phòng | kết quả của bên này đã done; đủ mã nếu `PROVISION` | Ghi Sổ cấp phát, callback `OnCompleted` |

---

# 9. Business Rules & Constraints

## BR-ENT-TKT-01 — Một ticket mở mỗi chặng

Tạo ticket mới khi chặng còn ticket mở → `409 BUSINESS_CONFLICT`.

## BR-ENT-TKT-02 — Trạng thái cuối không đổi

`DONE`, `DECLINED` là cuối; mọi thao tác → `409 TICKET_ALREADY_CLOSED`.

## BR-ENT-TKT-03 — Cấp phát cần mã (BR-ONB-05)

`PROVISION` thiếu mã → `422 ASSET_CODE_REQUIRED`.

---

# 10. Data Integrity

## Required Relationships

Mỗi ticket có `source_ref` hợp lệ tại thời điểm tạo (kiểm ở Application).

## Referential Integrity

FK trong M3: `tkt_ticket_person`, `tkt_ticket_history` → `tkt_ticket` (`ON DELETE CASCADE` chỉ cho dữ liệu nháp; ticket đã gửi không xoá).

## Uniqueness

`code`; index partial một ticket mở mỗi chặng; `(ticket_id, person_ref)`.

## Validation

`CHECK (target_type='DEPT' AND department_id IS NOT NULL OR target_type='USER' AND assignee_id IS NOT NULL)`.

---

# 11. Index & Query Requirements

| Index | Purpose |
|---|---|
| `(assignee_id, status)` | Hộp "Của tôi" |
| `(department_id, status)` | Hộp "Của phòng" |
| `(accept_due_at) WHERE status='PENDING'` | Job nhắc quá hạn chấp nhận |
| `(due_at) WHERE completed_at IS NULL` | Quá hạn hoàn thành |

### Important Query Patterns

`listMyTickets`: theo `assignee_id` hoặc phòng mà người gọi là trưởng, lọc trạng thái, sắp `due_at`.

---

# 12. Ownership & Authorization

## Ownership Rule

M3 sở hữu bảng; module nguồn sở hữu ý nghĩa nghiệp vụ.

## Authorization Rules

Người nhận, người được phân công, trưởng phòng nhận, HR của process nguồn. Khác → 404.

---

# 13. Audit Fields

Cột audit chung + `tkt_ticket_history` cho mọi chuyển trạng thái (NFR-AUD-01).

---

# 14. Data Source & Ownership

## Source of Truth

HRM; không đồng bộ với hệ thống ticket ngoài ở V1.

---

# 15. Data Sensitivity & Security

Bảng theo người chứa tên, chức danh, giá trị cấu hình — Internal. Không chứa CCCD, lương.

## Security Rules

Chỉ trả bảng theo người cho người có quyền trên ticket.

---

# 16. Retention & Deletion

## Retention

Theo process nguồn (Q-12).

## Deletion Strategy

Không xoá; ticket thu hồi khi gỡ người mới chuyển `DECLINED` với lý do hệ thống (ngoài sprint).

## Deletion Rules

Chỉ ticket tạo trong process `DRAFT` chưa gửi mới được xoá cứng.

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

`onb_step`, `onb_outcome`, `shared_asset_ledger`, `ofb_*` (offboarding dùng chung).

---

# 20. Related Functional Specifications

[FEAT-ONB-002](uk-002-sprint-3-spec.ff.md)

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-TKT-001-Q1 | Có cần trạng thái `CANCELLED` riêng cho ticket bị thu hồi khi gỡ người? Đề xuất thêm ở Sprint 7. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |

---

# 23. Approval

| Role | Decision | Date |
|---|---|---|
| Developer | Draft | 2026-11-22 |
