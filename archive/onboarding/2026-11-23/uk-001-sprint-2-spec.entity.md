# Entity Specification — OnboardingProcess

## 1. Entity Information

| Field         | Value                                    |
| ------------- | ---------------------------------------- |
| Entity ID     | `ENT-ONB-001`                            |
| Entity Name   | `OnboardingProcess` (aggregate gồm `ProcessPerson`, `ProcessStep`, `Outcome`, `StepVariant`, `PrepTask`) |
| Business Name | Process onboarding                       |
| Version       | `v1.0`                                   |
| Status        | `Draft`                                  |
| Owner         | Module `HRM.Onboarding` · Chủ dự án      |
| Created Date  | `2026-11-22`                             |
| Updated Date  | `2026-11-22`                             |

Related: [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) · [05-data-model](../05-data-model.md) · [DATABASE](../DATABASE.md) · [UML class](../architecture/uml/01-class-diagrams.md)

---

# 2. Entity Overview

## 2.1 Description

Kế hoạch onboarding theo timeline cho một người hoặc một đợt người mới cùng ngày đi làm (D0). Là aggregate root: mọi thay đổi chặng, kết quả, việc chuẩn bị, người mới đi qua process.

## 2.2 Business Purpose

Lập một lần cho cả đợt, sinh hạn theo D0, kiểm điều kiện phát hành, mở hồ sơ từng người.

## 2.3 Scope

- Bao gồm: `onb_process`, `onb_process_person`, `onb_step`, `onb_step_variant`, `onb_outcome`, `onb_outcome_ack`, `onb_prep_task`.
- Không bao gồm: hồ sơ từng người (`onb_case` — tạo khi phát hành, entity riêng), ticket (`tkt_ticket` — M3), giấy tờ.

---

# 3. Business Meaning

## Definition

Một process là một bản kế hoạch có D0, danh sách người mới và các chặng; mỗi chặng có ngày tương đối với D0, giờ, địa điểm, phụ trách và kết quả cần đạt.

## Example

"Đợt 01/12/2026 · Khối Công nghệ", `BATCH`, D0 01/12/2026, 3 người mới, 11 chặng, 9 việc chuẩn bị.

## Terminology

| Term | Meaning |
|---|---|
| D0 | `start_date` |
| Chặng | `ProcessStep` / `onb_step` |
| Kết quả cần đạt | `Outcome` / `onb_outcome` |
| Giá trị theo người | `StepVariant` / `onb_step_variant` |

---

# 4. Identity & Keys

## 4.1 Primary Key

| Field | Type     | Description       |
| ----- | -------- | ----------------- |
| `id`  | `bigint` identity | Khoá kỹ thuật; API `int64` |

### Rules

- Không lộ ý nghĩa nghiệp vụ; không dùng lại.

## 4.2 Candidate / Unique Keys

| Field     | Unique | Description                   |
| --------- | -----: | ----------------------------- |
| `code`    |    Yes | Mã hiển thị `PRC-yymm-nnn`, sinh khi tạo |
| `onb_process_person(process_id, lower(email))` | Yes | Một người không xuất hiện hai lần trong cùng process |

---

# 5. Attributes

| Field | Type | Required | Nullable | Default | Description | Constraints |
| --- | --- | ---: | ---: | --- | --- | --- |
| `id` | `bigint` | Yes | No | identity | Khoá | PK |
| `code` | `text` | Yes | No | sinh | Mã process | Unique, `^PRC-\d{4}-\d{3}$` |
| `name` | `text` | Yes | No | - | Tên process | 1–200 ký tự |
| `type` | `text` | Yes | No | - | Loại | `SINGLE`, `BATCH` |
| `start_date` | `date` | Yes | No | - | D0 | > ngày tạo |
| `status` | `text` | Yes | No | `DRAFT` | Trạng thái | `DRAFT`, `RUNNING`, `DONE` |
| `template_id` | `bigint` | No | Yes | - | Mẫu đã dùng | FK `onb_template` |
| `template_version_no` | `int` | No | Yes | - | Phiên bản mẫu tại lúc tạo (BR-ONB-02) | |
| `published_at` | `timestamptz` | No | Yes | - | Thời điểm phát hành | Có khi `status <> DRAFT` |
| `version` | `int` | Yes | No | `1` | Khoá lạc quan | Tăng mỗi lần lưu |
| `created_by`, `updated_by` | `bigint` | Yes | No | actor | Người tạo / sửa | FK user |
| `created_at`, `updated_at` | `timestamptz` | Yes | No | now (UTC) | | |
| `deleted_at` | `timestamptz` | No | Yes | - | Xoá mềm (chỉ DRAFT) | |

Bảng con (tóm tắt — chi tiết cột ở [05-data-model](../05-data-model.md)):

| Table | Key columns |
|---|---|
| `onb_process_person` | `full_name`, `email`, `job_title`, `department_id`, `manager_id`, `source`, `status`, `removed_reason` |
| `onb_step` | `title`, `phase`, `day_offset`, `start_time`, `end_time`, `is_deadline_only`, `location`, `new_hire_action`, `owner_mode`, `owner_department_id`, `owner_user_id`, `owner_status`, `decline_reason`, `ticket_id`, `has_variants`, `due_at`, `sort_order`, `deleted_at` |
| `onb_step_variant` | `step_id`, `process_person_id`, `variant_kind`, `value` |
| `onb_outcome` | `step_id`, `text`, `assignee_type`, `assignee_ref`, `due_at`, `completed_at`, `completed_by`, `completed_role`, `on_behalf` |
| `onb_prep_task` | `text`, `assignee_type`, `assignee_ref`, `day_offset`, `due_at`, `done_at`, `done_by`, `step_id`, `na_reason` |

---

# 6. Attribute Details

## `start_date`

| Property   | Value       |
| ---------- | ----------- |
| Type       | `date`      |
| Required   | Yes         |
| Nullable   | No          |
| Format     | `YYYY-MM-DD` (không có giờ, không múi giờ) |
| Default    | Không       |

### Business Meaning

Ngày đi làm đầu tiên của mọi người trong process.

### Constraints

- Phải sau ngày hiện tại khi tạo và khi đổi.
- Đổi qua `changeProcessStartDate` (không qua `updateProcess`) để kích hoạt tính lại hạn.

## `onb_step.due_at`

| Property | Value |
|---|---|
| Type | `timestamptz` (UTC) |
| Required | Yes |
| Format | ISO-8601 |

### Business Meaning

Hạn của chặng, dùng tính `timeStatus` (không lưu).

### Constraints

- `= DueDateCalculator.For(start_date, day_offset, end_time, is_deadline_only)`: ngày = D0 cộng `day_offset` ngày làm việc; giờ = `end_time` nếu có giờ, ngược lại 17:30 (cấu hình), theo `Asia/Ho_Chi_Minh` rồi đổi UTC.
- Chỉ được ghi bởi aggregate; không nhận từ client.

---

# 7. Relationships

## 7.1 Relationship Overview

```mermaid
erDiagram
    onb_template ||--o{ onb_process : instantiates
    onb_process ||--o{ onb_process_person : includes
    onb_process ||--o{ onb_step : has
    onb_process ||--o{ onb_prep_task : prepares
    onb_step ||--o{ onb_outcome : requires
    onb_step ||--o{ onb_step_variant : varies_by
    onb_process_person ||--o{ onb_step_variant : receives
    onb_process_person ||--o| onb_case : opens
    onb_step |o--o| tkt_ticket : assigned_via
```

## 7.2 Relationship Details

| Related Entity | Relationship | Cardinality | Description |
| --- | --- | --- | --- |
| `OnboardingTemplate` | created from | N:1 | Mẫu nguồn (có thể null nếu tạo trống) |
| `ProcessPerson` | contains | 1:N | Người mới trong process |
| `ProcessStep` | contains | 1:N | Chặng |
| `PrepTask` | contains | 1:N | Việc chuẩn bị |
| `OnboardingCase` | opens | 1:1 / người | Tạo khi phát hành |
| `ExecutionTicket` | referenced by step | 1:0..1 | Ticket của chặng, ở M3 |

### Relationship Rules

- Xoá process chỉ là xoá mềm ở `DRAFT`; `RUNNING` không xoá.
- Bảng con không tồn tại độc lập; khoá ngoại `ON DELETE RESTRICT`.

---

# 8. Entity Lifecycle / State

## 8.1 States

| State      | Meaning                |
| ---------- | ---------------------- |
| `DRAFT` | Nháp |
| `RUNNING` | Đã phát hành |
| `DONE` | Mọi hồ sơ đã đóng hoặc huỷ |

## 8.2 State Transition

```mermaid
stateDiagram-v2
    [*] --> DRAFT: createProcess
    DRAFT --> RUNNING: publishProcess
    RUNNING --> DONE: hồ sơ cuối cùng đóng
```

## 8.3 Transition Rules

- `DRAFT → RUNNING`: BR-ONB-16 đạt; không người nào có hồ sơ mở khác (BR-ONB-01).
- `RUNNING → DONE`: hệ thống tự chuyển khi mọi `onb_case` ở `CLOSED` hoặc `CANCELLED`.
- Không quay lại `DRAFT`.

---

# 9. Business Rules & Constraints

## BR-ENT-001 — Hạn do aggregate tính

`due_at` của chặng, kết quả, việc chuẩn bị chỉ do `OnboardingProcess` tính khi tạo, sửa offset/giờ, hoặc đổi D0 (BR-ONB-03, ADR-006).

## BR-ENT-002 — Phát hành

`Publish()` trả danh sách vi phạm BR-ONB-16; không vi phạm thì đổi trạng thái, ghi `published_at`, mở `OnboardingCase` cho mỗi người `ACTIVE`.

## BR-ENT-003 — Chặng có biến thể

`has_variants = true` thì mọi người `ACTIVE` phải có một `onb_step_variant` khi phát hành; thiếu thì dùng giá trị mặc định của mẫu (BR-ONB-18).

## BR-ENT-004 — Không áp dụng

`onb_prep_task.na_reason` bắt buộc khi việc bắt buộc chuyển "Không áp dụng" (BR-ONB-04).

---

# 10. Data Integrity

## Required Relationships

- Mỗi `onb_step`, `onb_prep_task`, `onb_process_person` thuộc đúng một `onb_process`.

## Referential Integrity

- FK có index; `ON DELETE RESTRICT`.

## Uniqueness

- `code` duy nhất; `(process_id, lower(email))` duy nhất trong `onb_process_person` khi `status = 'ACTIVE'`.
- `onb_case(process_person_id)` duy nhất khi `status NOT IN ('CLOSED','CANCELLED')` (index một phần).

## Validation

- `CHECK (type IN ('SINGLE','BATCH'))`, `CHECK (status IN ('DRAFT','RUNNING','DONE'))`.
- `CHECK (status = 'DRAFT' OR published_at IS NOT NULL)`.

---

# 11. Index & Query Requirements

| Query          | Fields    | Frequency | Required Index |
| -------------- | --------- | --------- | -------------- |
| Danh sách process theo trạng thái, D0 | `status`, `start_date` | Cao | `ix_onb_process_status_start_date` |
| Chặng chưa xong quá hạn | `onb_outcome.due_at` | Cao (job) | `ix_onb_outcome_due_open (due_at) WHERE completed_at IS NULL` |
| Việc chuẩn bị quá hạn | `onb_prep_task.due_at` | Cao (job) | `ix_onb_prep_task_due_open (due_at) WHERE done_at IS NULL` |
| Chặng theo process | `onb_step.process_id`, `sort_order` | Cao | `ix_onb_step_process_sort` |

### Important Query Patterns

- Màn soạn tải cả aggregate (`Include` people, steps, outcomes, variants, prep tasks) một truy vấn tách (`AsSplitQuery`).
- Danh sách dùng projection có đếm (`peopleCount`, `overdueSteps`) — không tải aggregate.

---

# 12. Ownership & Authorization

## Ownership Rule

Process thuộc phạm vi phòng Nhân sự; người tạo không có quyền riêng.

## Authorization Rules

- Ghi: `ONB_HR`. Đọc: `ONB_HR`, `ONB_HR_ADMIN`.
- Việc chuẩn bị: người được giao đổi trạng thái việc của mình (`updatePrepTask`, phạm vi `assigned`).

---

# 13. Audit Fields

| Field | Meaning |
|---|---|
| `created_by`, `created_at` | Người, thời điểm tạo |
| `updated_by`, `updated_at` | Lần sửa cuối |
| `version` | Khoá lạc quan |
| `shared_audit_log` | Mỗi lệnh ghi: `entity`, `entity_id`, `action` (`PROCESS_CREATED`, `PROCESS_PUBLISHED`, `START_DATE_CHANGED`, `STEP_UPDATED`, …), `actor_id`, `before`/`after` (jsonb, đã che) |

---

# 14. Data Source & Ownership

## Source of Truth

HRM là nguồn duy nhất của process. Người mới nhập tay ở V1 Sprint 2; eHiring/Excel là P2 (Q-02).

---

# 15. Data Sensitivity & Security

- Email, họ tên người mới: dữ liệu cá nhân (Luật 91/2025) — chỉ vai trò HR thấy ở màn soạn.
- Không có dữ liệu định danh (CCCD) trong aggregate này.

## Security Rules

- Không ghi email đầy đủ vào log kỹ thuật; audit lưu bản che.

---

# 16. Retention & Deletion

## Retention

Theo thời hạn lưu hồ sơ nhân sự — chờ Q-07.

## Deletion Strategy

Xoá mềm (`deleted_at`) cho process và chặng ở `DRAFT`. Không xoá cứng.

## Deletion Rules

- `RUNNING`, `DONE`: không xoá.
- Gỡ người mới sau phát hành: `status = REMOVED` + lý do (BR-ONB-12, ngoài sprint này).

---

# 17. Example Data

```json
{
  "id": 1201,
  "code": "PRC-2612-001",
  "name": "Đợt 01/12/2026 · Khối Công nghệ",
  "type": "BATCH",
  "startDate": "2026-12-01",
  "status": "DRAFT",
  "templateId": 3,
  "version": 4
}
```

---

# 18. API References

## Used By

`createProcess`, `getProcess`, `listProcesses`, `updateProcess`, `addProcessPeople`, `updateProcessPerson`, `createStep`, `updateStep`, `deleteStep`, `setStepVariants`, `createPrepTask`, `updatePrepTask`, `changeProcessStartDate`, `publishProcess`.

## Related API Specification

[uk-001-sprint-2-spec.api.md](uk-001-sprint-2-spec.api.md) · [openapi.yaml](../api/openapi.yaml)

---

# 19. Related Entities

`OnboardingTemplate`, `OnboardingCase`, `ExecutionTicket` ([ENT-TKT-001](uk-002-sprint-3-spec.entity.md)), engine `ProcessBase` dùng chung với `OffboardingProcess` (ADR-009).

---

# 20. Related Functional Specifications

[FEAT-ONB-001](uk-001-sprint-2-spec.ff.md)

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-ONB-001-Q1 | Thời hạn lưu process của người không nhận việc (Q-07) |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |

---

# 23. Approval

| Role | Decision | Date |
|---|---|---|
| Developer (chủ dự án) | Draft | 2026-11-22 |
