# Entity Specification — OffboardingProcess + Leaver

## 1. Entity Information

| Field | Value |
| --- | --- |
| Entity ID | `ENT-OFB-001` |
| Aggregate | `OffboardingProcess` (root) chứa `Leaver`, chặng (`ofb_step`), việc chuẩn bị |
| Tables | `ofb_process`, `ofb_leaver` (+ `ofb_step`, `ofb_prep_task` theo engine chung) |
| Module | `HRM.Offboarding` |
| Version / Status | `v1.0` / `Draft` |
| Related | [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md), [05-data-model](../05-data-model.md) |

---

# 2. Entity Overview

Một hồ sơ offboarding cho một người (SINGLE) hoặc một đợt cùng LWD (BATCH). Kế thừa `ProcessBase` của engine; mốc thời gian là LWD (thay D0 của onboarding).

---

# 3. Business Meaning

Ví dụ: `OFB-2026-031` "Nghỉ việc — Nguyễn Văn A", RESIGNATION, LWD 31/12/2026, hạn thanh toán 20/01/2027, `RUNNING`.

---

# 4. Identity & Keys

| Key | Rule |
|---|---|
| `ofb_process.id` | bigint identity |
| `ofb_process.code` | Duy nhất, `OFB-YYYY-NNN` |
| `ofb_leaver (employee_id) WHERE status = 'ACTIVE'` | Một hồ sơ mở mỗi nhân viên (`CASE_ALREADY_OPEN`) |

---

# 5. Attributes

### `ofb_process`

| Column | Type | Null | Note |
|---|---|---|---|
| `code`, `name` | varchar | No | |
| `type` | varchar(10) | No | `SINGLE` / `BATCH` |
| `reason_code` | varchar(30) | No | 8 giá trị (CaseStatus doc) |
| `template_id`, `template_version_no` | bigint, int | No | Mẫu sinh chặng |
| `last_working_day` | date | No | LWD |
| `payment_due_date` | date | No | = LWD + 14 ngày làm việc, aggregate tính |
| `status` | varchar(30) | No | `DRAFT`, `RUNNING`, `AWAITING_SETTLEMENT`, `CLOSED`, `CLOSED_WITH_OUTSTANDING`, `CANCELLED` |
| `published_at` | timestamptz | Yes | |
| `closed_outstanding_owner_id`, `closed_note` | bigint, text | Yes | Đóng có tồn đọng |
| `version` + audit | | No | |

### `ofb_leaver`

| Column | Type | Null | Note |
|---|---|---|---|
| `process_id`, `employee_id` | bigint | No | |
| `resignation_id` | bigint | Yes | Đơn đã duyệt |
| `contract_type` | varchar(20) | No | `INDEFINITE`, `FIXED_12_36`, `UNDER_12_MONTHS`, `PROBATION` |
| `submitted_at` | date | Yes | Ngày nộp đơn / thông báo |
| `earliest_lwd` | date | No | BR-OFB-01, 02 |
| `agreed_earlier_by`, `agreed_earlier_at` | bigint, timestamptz | Yes | Thoả thuận LWD sớm hơn |
| `manager_id` | bigint | No | |
| `source` | varchar(20) | No | `APPROVED_REQUEST`, `MANAGER_PROPOSAL`, `EXCEL`, `MANUAL` |
| `status` | varchar(20) | No | `ACTIVE`, `REMOVED` |

---

# 6. Attribute Details

## `payment_due_date`

Tính bằng `IBusinessCalendar.AddWorkingDays(LWD, 14)`; không bao giờ nhập tay. Cảnh báo khi còn ≤ 3 ngày làm việc (BR-OFB-10).

## `earliest_lwd`

| contract_type | Rule |
|---|---|
| `INDEFINITE` | `submitted_at + 45 ngày` |
| `FIXED_12_36` | `+ 30 ngày` |
| `UNDER_12_MONTHS` | `+ 3 ngày làm việc` |
| `PROBATION` | `= submitted_at` |

Tính bởi domain service `NoticePeriodPolicy`; số ngày lấy cấu hình (ngành đặc thù).

---

# 7. Relationships

```mermaid
erDiagram
    ofb_process ||--o{ ofb_leaver : has
    ofb_process ||--o{ ofb_step : has
    ofb_leaver ||--o{ ofb_return_item : returns
    ofb_leaver ||--o{ ofb_access_revocation : revokes
    ofb_leaver ||--o{ ofb_handover_item : hands_over
    ofb_return_item }o--|| shared_asset_ledger : from
```

---

# 8. Lifecycle

Xem [FF §13](uk-001-sprint-5-spec.ff.md#13-state--status).

| Method | Guard | Effect |
|---|---|---|
| `Publish()` | `DRAFT`, BR-OFB-19 | `RUNNING`, tạo ticket, `RecoveryPlanned` |
| `ChangeLastWorkingDay(date, agreedEarlier, actor)` | `DRAFT`/`RUNNING`; ngày ≥ hôm nay; mọi leaver ≥ `earliest_lwd` hoặc có thoả thuận | Dời hạn chặng chưa xong, `payment_due_date`; sự kiện `LastWorkingDayChanged(old,new)` |
| `MarkAwaitingSettlement()` | Job sau LWD | `AWAITING_SETTLEMENT` |
| `Close(...)` | BR-OFB-15 | `CLOSED` / `CLOSED_WITH_OUTSTANDING` |

---

# 9. Business Rules & Constraints

BR-OFB-01, 02, 06, 10, 15, 19. Invariant: `payment_due_date` luôn khớp LWD; hạn chặng chưa xong luôn = LWD + offset.

---

# 10. Data Integrity

`CHECK (status IN (...))`; FK `ofb_leaver.process_id`; unique partial một hồ sơ mở mỗi `employee_id`.

---

# 11. Index & Query Requirements

| Index | Purpose |
|---|---|
| `ofb_process (status, last_working_day)` | Danh sách, job chuyển trạng thái |
| `ofb_process (payment_due_date) WHERE status IN ('RUNNING','AWAITING_SETTLEMENT')` | Cảnh báo thanh toán |
| `ofb_leaver (employee_id) WHERE status='ACTIVE'` | Unique + tra cứu |

---

# 12. Ownership & Authorization

Chỉ `OFB_HR` ghi. Người nghỉ đọc qua cổng (dữ liệu của mình); quản lý đọc tracker của nhóm.

---

# 13. Audit Fields

Cột chung + `audit_log` cho đổi LWD (old/new), phát hành, đóng.

---

# 14–16. Source, Sensitivity, Retention

Nguồn: HRM. Lý do nghỉ là dữ liệu nội bộ nhạy cảm — chỉ HR và quản lý thấy. Lưu theo chính sách hồ sơ nhân sự (Q-12); không xoá cứng sau khi phát hành.

---

# 17. Example Data

```json
{ "id": 31, "code": "OFB-2026-031", "type": "SINGLE", "reasonCode": "RESIGNATION",
  "lastWorkingDay": "2026-12-31", "paymentDueDate": "2027-01-20", "status": "RUNNING",
  "leavers": [{ "id": 77, "name": "Nguyễn Văn A", "contractType": "INDEFINITE", "earliestLwd": "2026-12-25" }] }
```

---

# 18. API References

`createOffboarding`, `getOffboarding`, `updateOffboarding`, `changeLastWorkingDay`, `publishOffboarding`, `closeOffboarding`, `addLeavers`, `updateLeaver` — chi tiết: [changeLastWorkingDay](uk-001-sprint-5-spec.api.md).

---

# 19–20. Related

Entity: `ExecutionTicket` ([ENT-TKT-001](../../../onboarding/docs/specs/uk-002-sprint-3-spec.entity.md)), `HandoverItem` ([ENT-OFB-002](uk-002-sprint-6-spec.entity.md)). FF: [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md).

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-OFB-001-Q1 | Đợt BATCH có cho LWD khác nhau từng người? Spec: không — khác LWD thì tách hồ sơ. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |
