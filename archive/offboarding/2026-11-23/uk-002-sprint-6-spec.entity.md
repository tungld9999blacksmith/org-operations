# Entity Specification — HandoverItem

## 1. Entity Information

| Field | Value |
| --- | --- |
| Entity ID | `ENT-OFB-002` |
| Entity | HandoverItem (+ HandoverSession, HandoverCompletion) |
| Tables | `ofb_handover_item`, `ofb_handover_session`, `ofb_handover_completion` |
| Aggregate | `Handover` theo `leaver_id` (root logic: leaver); hạng mục sửa qua aggregate để kiểm hoàn tất |
| Module | `HRM.Offboarding` |
| Version / Status | `v1.0` / `Draft` |

---

# 2. Overview

Mỗi hạng mục là một thứ người nghỉ chuyển cho một người nhận. Trạng thái do người nhận quyết định.

---

# 3. Business Meaning

Ví dụ: "Dự án X — tài liệu kiến trúc" (PROJECT) → Lê B, `QUESTIONED`, câu hỏi "Bản mới nhất ở đâu?".

---

# 4. Identity & Keys

`id` bigint identity. Không có khoá nghiệp vụ duy nhất (tiêu đề có thể trùng).

---

# 5. Attributes

### `ofb_handover_item`

| Column | Type | Null | Note |
|---|---|---|---|
| `leaver_id` | bigint | No | FK `ofb_leaver` |
| `receiver_id` | bigint | No | Nhân viên |
| `kind` | varchar(20) | No | PROJECT, DOCUMENT, CONTACT, ADMIN_RIGHT, OTHER |
| `title` | varchar(200) | No | |
| `details` | text | Yes | D-OFB-04 |
| `link` | varchar(500) | Yes | D-OFB-04; chỉ `https://` |
| `due_date` | date | Yes | |
| `status` | varchar(20) | No | DRAFT, SENT, QUESTIONED, RETURNED, ACCEPTED |
| `question` | varchar(1000) | Yes | Lần hỏi gần nhất |
| `return_reason` | varchar(1000) | Yes | Lần trả gần nhất |
| `responded_at`, `responded_by` | timestamptz, bigint | Yes | |
| `sent_at` | timestamptz | Yes | |
| `version` + audit | | No | |

### `ofb_handover_session`

`leaver_id`, `receiver_id`, `start_at`, `end_at`, `place`, `topic`, `status` (PLANNED, DONE, CANCELLED).

### `ofb_handover_completion`

`leaver_id` (unique), `manager_id`, `confirmed_at`.

Lịch sử hỏi/trả lời đầy đủ ở `ofb_handover_event` (`item_id`, `action`, `text`, `actor_id`, `at`) — bổ sung vào [05-data-model](../05-data-model.md).

---

# 6. Attribute Details

## `status`

Chỉ người nhận đổi từ `SENT`; người nghỉ/quản lý đổi `DRAFT/QUESTIONED/RETURNED → SENT` khi gửi.

## `details`, `link`

Cấu hình `Handover:AllowDetails=false` → domain bỏ qua/không lưu, API trả `null` (D-OFB-04).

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
| `Send(items)` | Hồ sơ `RUNNING`; item DRAFT/QUESTIONED/RETURNED | `SENT`, `sent_at`, outbox báo người nhận |
| `Respond(item, action, text, actor)` | actor = receiver; item `SENT`; text khi QUESTION/RETURN | Trạng thái mới, event, outbox báo người nghỉ + quản lý |
| `ConfirmComplete(manager)` | Mọi item `ACCEPTED`; ≥ 1 item | Insert completion; `HandoverCompleted` |

---

# 9. Business Rules

BR-HO-01…03 ([FF §12](uk-002-sprint-6-spec.ff.md#12-business-rules)), BR-OFB-15.

---

# 10. Data Integrity

`CHECK (receiver_id <> leaver employee)` kiểm ở domain; `CHECK status IN (...)`; `CHECK link ~ '^https://'`.

---

# 11. Index

| Index | Purpose |
|---|---|
| `(receiver_id, status)` | Hộp nhận bàn giao |
| `(leaver_id)` | Cổng, tracker |
| `(due_date) WHERE status <> 'ACCEPTED'` | Quá hạn |

---

# 12. Ownership & Authorization

Người nghỉ sở hữu nội dung; người nhận sở hữu phản hồi; quản lý sở hữu xác nhận hoàn tất. Truy vấn luôn lọc theo phạm vi (own/team/receiver).

---

# 13. Audit

Cột chung + `ofb_handover_event` + `audit_log` khi xác nhận hoàn tất.

---

# 15. Sensitivity

`details`, `link` có thể chứa thông tin mật dự án → Confidential; không gửi AI; không đưa vào email (email chỉ có tiêu đề và link vào HRM).

---

# 16. Retention

Theo hồ sơ offboarding; không xoá hạng mục đã gửi.

---

# 17. Example

```json
{ "id": 1201, "kind": "DOCUMENT", "title": "Quy trình đối soát", "receiver": { "id": 52, "name": "Lê B" },
  "status": "QUESTIONED", "question": "Bản mới nhất ở đâu?", "details": null, "link": null }
```

---

# 18. API References

`listHandoverItems`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`, `respondHandoverItem`, `scheduleHandoverSession`, `confirmHandoverComplete`, `getMyHandoverInbox` — [respondHandoverItem](uk-002-sprint-6-spec.api.md).

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-OFB-002-Q1 | Có giữ cả lịch sử nhiều vòng hỏi/đáp (bảng event) — spec: có. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |
