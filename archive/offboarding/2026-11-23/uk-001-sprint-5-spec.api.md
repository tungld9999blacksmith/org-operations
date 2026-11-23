# API Technical Specification — `changeLastWorkingDay`

> [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md) · [ENT-OFB-001](uk-001-sprint-5-spec.entity.md) · [Sequence](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md)

## 1. Overview

| Item | Value |
|---|---|
| Name | `changeLastWorkingDay` — Đổi LWD |
| Endpoint | `POST /api/v1/offboarding/cases/{caseId}/lwd` |
| Purpose | Đổi LWD và tính lại mọi hạn chưa xong, giờ khoá tài khoản, hạn thanh toán |
| Scope | Hồ sơ `DRAFT`, `RUNNING` |

---

# 2. Authentication & Authorization

Bearer JWT. Vai trò `OFB_HR`; hồ sơ phải thuộc công ty con trong phạm vi của người gọi, ngoài phạm vi → `404`.

---

# 3. Request

### Headers

`Authorization`, `Content-Type: application/json`, `Idempotency-Key` (khuyến nghị).

### Path

`caseId` int64.

### Body (`LwdChange`)

| Field | Type | Required | Rule |
|---|---|---|---|
| `lastWorkingDay` | date | Yes | ≥ hôm nay (giờ VN, máy chủ) |
| `agreedEarlier` | boolean | No (false) | True = có thoả thuận LWD sớm hơn thời hạn báo trước |
| `version` | integer | No (khuyến nghị) | Version hồ sơ client đang xem; có thì kiểm lệch |

---

# 4. Request Validation

| Layer | Rule | Error |
|---|---|---|
| Validator | `lastWorkingDay` có, định dạng, ≥ hôm nay | `400 VALIDATION_FAILED` |
| Domain | Hồ sơ `AWAITING_SETTLEMENT` trở đi hoặc `CANCELLED` | `409 BUSINESS_CONFLICT` |
| Domain | `version` lệch | `409 BUSINESS_CONFLICT` |
| Domain | Có leaver `lastWorkingDay < earliest_lwd` và `agreedEarlier = false` | `422 NOTICE_PERIOD_NOT_MET` + `violations[]` (`target: leaver:{id}`) |
| Domain | Cùng ngày hiện tại | `200`, không đổi gì (no-op) |

---

# 5. Internal Processing

```mermaid
sequenceDiagram
    participant C as CasesEndpoints
    participant H as ChangeLastWorkingDayHandler
    participant R as IOffboardingRepository
    participant P as NoticePeriodPolicy
    participant Cal as IBusinessCalendar
    participant T as ITicketService
    participant A as IAvailabilityService
    participant DB as HrmDbContext
    C->>H: ChangeLastWorkingDayCommand
    H->>R: GetWithLeaversAndSteps(caseId)
    H->>P: Check(leavers, newLwd, agreedEarlier)
    H->>Cal: AddWorkingDays(newLwd, 14)
    H->>H: process.ChangeLastWorkingDay(...)
    H->>T: Reschedule(tickets mở của hồ sơ)
    H->>A: FindBusy(assignees, khung giờ mới)
    H->>DB: SaveChanges + outbox LastWorkingDayChanged
    H-->>C: LwdChangeResult
```

## Steps

1. **Authorize** — pipeline + phạm vi công ty con.
2. **Load** — hồ sơ, leaver, chặng, việc chuẩn bị (tracking), `version`.
3. **Notice period** — `NoticePeriodPolicy` so từng leaver; ghi `agreed_earlier_by/at` nếu `agreedEarlier`.
4. **Recalculate** — với mọi chặng/việc/kết quả `completed_at IS NULL`: `due_at = LWD mới + offset` (giữ giờ trong ngày); `payment_due_date` mới; `ofb_access_revocation.scheduled_at` chưa `done_at` = cuối ngày LWD mới (giờ cấu hình) — hoặc ngay nếu lý do nghỉ ngay.
5. **Tickets** — `ITicketService.Reschedule` cập nhật `due_at` ticket mở; lịch sử `RESCHEDULED`.
6. **Busy check** — người phụ trách có lịch bận trùng khung giờ mới → `busyAssignees[]` (không chặn).
7. **Persist** — một transaction; outbox: thông báo IT, quản lý, người nghỉ, người phụ trách bị ảnh hưởng.
8. **Respond** — `200 LwdChangeResult`.

---

# 6. Database / Entity Interaction

| Table | Access |
|---|---|
| `ofb_process` | Update `last_working_day`, `payment_due_date`, `version` |
| `ofb_leaver` | Read; update `agreed_earlier_*` |
| `ofb_step`, `ofb_prep_task`, `ofb_outcome` | Update `due_at` chưa xong |
| `ofb_access_revocation` | Update `scheduled_at` chưa xong |
| `tkt_ticket`, `tkt_ticket_history` | Update `due_at`, insert history |
| `audit_log`, `outbox_message` | Insert |

```sql
UPDATE hrm.ofb_process
SET last_working_day=@lwd, payment_due_date=@pay, version=version+1, updated_at=now(), updated_by=@actor
WHERE id=@id AND version=@version AND status IN ('DRAFT','RUNNING');
```

Transaction Read Committed; 0 dòng cập nhật → `409`.

---

# 7. Business Logic

| Rule | Source |
|---|---|
| LWD sớm nhất theo hợp đồng; thử việc không cần báo trước | BR-OFB-01, 02 |
| Khoá quyền chậm nhất cuối ngày LWD | BR-OFB-06 |
| Hạn thanh toán LWD + 14 ngày làm việc | BR-OFB-10 |
| Trạng thái thời gian tính lại phía server | BR-OFB-17 |

Việc đã xong không đổi hạn (lịch sử giữ nguyên).

---

# 8. Error Handling

| Case | HTTP | errorCode |
|---|---|---|
| Body sai | 400 | `VALIDATION_FAILED` |
| Không đăng nhập | 401 | `AUTH_INVALID_CREDENTIALS` |
| Không phải `OFB_HR` | 403 | `ACCESS_DENIED` |
| Ngoài phạm vi / không có | 404 | `RESOURCE_NOT_FOUND` |
| Sai trạng thái / version | 409 | `BUSINESS_CONFLICT` |
| Vi phạm thời hạn báo trước | 422 | `NOTICE_PERIOD_NOT_MET` |

---

# 9–11. Response

`200` — `LwdChangeResult { case: CaseDetail, busyAssignees: [{ stepId, name }] }`. `case.paymentDueDate`, `steps[].dueAt`, `timeStatus` đã tính lại.

---

# 12. Error Response Example

```json
{ "status": 422, "errorCode": "NOTICE_PERIOD_NOT_MET", "title": "Chưa đủ thời hạn báo trước",
  "violations": [{ "code": "NOTICE_PERIOD_NOT_MET", "target": "leaver:77",
    "message": "Nguyễn Văn A: LWD sớm nhất 25/12/2026 (HĐ không xác định thời hạn)" }] }
```

---

# 13. Idempotency

Cùng `Idempotency-Key` trong 24 h → trả kết quả cũ. Không key: gọi lại cùng ngày là no-op.

---

# 14. Concurrency

`version` trên `ofb_process`; đổi LWD đồng thời với cập nhật chặng → một bên `409`, client tải lại.

---

# 15. External Dependencies

Không gọi đồng bộ; email/Teams qua outbox.

---

# 16. Observability

Log `LastWorkingDayChanged {caseId, oldLwd, newLwd, rescheduledCount, busyCount}`; metric `hrm_ofb_lwd_changed_total`.

---

# 17. Performance

P95 ≤ 800 ms với hồ sơ BATCH 20 người, ≤ 200 việc.

---

# 18. Retry & Timeout

Timeout 30 s; client không tự retry.

---

# 19. Versioning

`/api/v1`.

---

# 20–21. Examples

```http
POST /api/v1/offboarding/cases/31/lwd
Content-Type: application/json

{ "lastWorkingDay": "2026-12-27", "agreedEarlier": false, "version": 7 }
```

```json
{ "case": { "id": 31, "lastWorkingDay": "2026-12-27", "paymentDueDate": "2027-01-15", "status": "RUNNING", "version": 8 },
  "busyAssignees": [{ "stepId": 905, "name": "Phạm Minh Khoa" }] }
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
| API-OFB-LWD-Q1 | Khi `agreedEarlier = true` có cần đính kèm biên bản thoả thuận? Đề xuất: Sprint 8 cùng giấy tờ (D-OFB-03). |

---

# 24. References

[openapi.yaml](../api/openapi.yaml) · [AC-UC-OFB-15](../06-acceptance-criteria.md) · [business-rules](../requirements/business-rules.md)
