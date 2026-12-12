# Data model (relational schema design)

> Design status: TARGET V1
>
> Runtime status: SCHEMA DESIGN ONLY

Goal: lưu process onboarding, chặng, phụ trách, kết quả cần đạt, hồ sơ, giấy tờ và hạn đủ để tính trạng thái thời gian và truy vết, using schema `hrm` (PostgreSQL 18.7, ADR-004; trước đây: DBMS chưa chốt — ADR-004).

Related sources of truth: [DATABASE.md](DATABASE.md) · [openapi.yaml](api/openapi.yaml). DBMS: PostgreSQL 18.7 (ADR-004). Schema sinh bằng migration EF Core (ADR-013), chưa tạo.

Quy ước: khoá `bigint id`, thời điểm `timestamptz` lưu UTC, tiền tố `onb_` cho bảng của module, `shared_` / `tkt_` cho bảng dùng chung. Mọi bảng nghiệp vụ có `created_at`, `created_by`, `updated_at`, `updated_by`, `version` (optimistic concurrency, ADR-013).

## Tables

| Table | Purpose |
|---|---|
| `onb_template` | Mẫu onboarding: tên, nhóm vị trí, phòng ban, địa điểm, loại hợp đồng, `version_no`, `effective_from` |
| `onb_template_step` | Chặng mẫu: tiêu đề, nhóm, `day_offset`, giờ, phòng phụ trách mặc định, có sinh ticket, bắt buộc |
| `onb_template_outcome` | Kết quả mẫu của chặng mẫu, bên được giao mặc định |
| `onb_process` | Process: `code`, `name`, `type` (SINGLE / BATCH), `start_date` (D0), `status`, `template_id`, `template_version_no`, `published_at` |
| `onb_process_person` | Người mới trong process: họ tên, email, chức danh, `department_id`, `manager_id`, `source` (EHIRING, EXCEL, OCR, MANUAL), `status` (ACTIVE, REMOVED), `removed_reason` |
| `onb_case` | Hồ sơ onboarding của một người: `process_person_id` (unique khi đang mở), `status`, `ready_day1_at`, `probation_end_date`, `closed_at` |
| `onb_step` | Chặng: `process_id`, `title`, `phase` (BEFORE, DAY1, WEEK1), `day_offset`, `start_time`, `end_time`, `is_deadline_only`, `location`, `new_hire_action`, `owner_mode` (DEPT, PERSON), `owner_department_id`, `owner_user_id`, `owner_status`, `decline_reason`, `ticket_id`, `has_variants`, `due_at`, `sort_order` |
| `onb_step_variant` | Giá trị khác nhau theo người: `step_id`, `process_person_id`, `variant_kind`, `value` |
| `onb_outcome` | Kết quả cần đạt: `step_id`, `text`, `assignee_type` (DEPT, USER, NEW_HIRE), `assignee_ref`, `due_at`, `completed_at`, `completed_by`, `completed_role`, `on_behalf` |
| `onb_outcome_ack` | Xác nhận của từng người mới với kết quả giao "Người mới": `outcome_id`, `process_person_id`, `acknowledged_at` |
| `onb_prep_task` | Việc chuẩn bị: `process_id`, `text`, `assignee_type`, `assignee_ref`, `day_offset`, `due_at`, `done_at`, `done_by`, `step_id`, `na_reason` |
| `onb_prep_note` | Ghi chú, tài liệu gắn việc chuẩn bị |
| `onb_library_item` | Tài liệu import / export: `kind` (IMPORT, EXPORT), `doc_type`, `name`, `source`, `file_id`, `created_by`, `ai_generated`, `ref_ticket_id`, `ref_mail_id` |
| `onb_library_item_step` | Tài liệu dùng ở chặng nào |
| `onb_consent` | Đồng ý xử lý dữ liệu: `case_id`, `policy_version`, `text_hash`, `agreed_at`, `withdrawn_at` |
| `onb_document` | Giấy tờ: `case_id`, `doc_type`, `status`, `file_id`, `submitted_at`, `accepted_by`, `accepted_at`, `supplement_due`, `original_verified_by`, `original_verified_at`, `original_returned` |
| `onb_document_field` | Trường: `document_id`, `field_key`, `ocr_value`, `ocr_confidence`, `final_value`, `is_identity`, `confirmed_by`, `confirmed_at` |
| `onb_document_flag` | Cờ: `document_id`, `flag_kind` (INCONSISTENT, MISSING, EXPIRED, CHECK_ORIGINAL), `message`, `resolution`, `resolved_by`, `resolved_at` |
| `onb_policy_ack` | Người mới đã đọc policy: `case_id`, `policy_id`, `policy_version`, `acknowledged_at` |
| `onb_mail` | Thư: `process_id`, `case_id`, `template_id`, `subject`, `body`, `ai_generated`, `sent_by`, `sent_at` |
| `onb_track_message` | Theo dõi chung: `case_id`, `channel` (COMMON, INTERNAL), `author_id`, `body`, `step_id`, `pinned` |
| `onb_session`, `onb_session_attendee` | Buổi định hướng, điểm danh, bài thu hoạch, điểm |
| `onb_integration_plan`, `onb_plan_checkin` | Kế hoạch hội nhập phòng ban, buddy, mốc D+7/30/60 |
| `tkt_ticket` *(M3)* | Ticket thực hiện: loại, người nhận / phòng, `status`, `accept_due_at`, `due_at`, mô tả, liên kết `onb_step` |
| `shared_asset_ledger` | Sổ cấp phát: `employee_ref`, `asset_kind`, `asset_code`, `issued_at`, `issued_by`, `source_ticket_id`, `returned_at` |
| `shared_work_calendar` | Ngày nghỉ, giờ làm theo công ty |
| `shared_reminder_log` | Nhắc đã gửi: đối tượng, mức (24h, 48h, sát D0), thời điểm — chống gửi trùng |
| `shared_ai_suggestion` | Gợi ý AI: `feature`, `target_ref`, `input_masked`, `output`, `model`, `status` (PENDING, APPLIED, DISMISSED), `requested_by` |
| `shared_audit_log` | Audit chỉ thêm |
| `shared_file_object` | Metadata tệp trên object storage |
| `shared_outbox_message` | Outbox (ADR-026), chủ: Platform. `event_type`, `aggregate_type`, `aggregate_id`, `payload` (jsonb), `dedup_key` (unique), `status` (PENDING, SUCCEEDED, DEAD), `attempts`, `next_attempt_at`, `lease_until`, `last_error_type`, `created_at`, `processed_at`, `trace_id`. Ghi cùng transaction với dữ liệu nghiệp vụ |

## Soft delete

Không xoá cứng process, hồ sơ, giấy tờ, ticket. Người mới bị gỡ: `onb_process_person.status = REMOVED`, hồ sơ `CANCELLED`. Chặng, kết quả ở process Nháp được xoá mềm bằng `deleted_at`; "active" = `deleted_at IS NULL`. Mỗi xoá mềm ghi audit `*_DELETED`. Xoá theo thời hạn lưu (NFR-PDP-02) là job ẩn danh hoá riêng.

## Audit payload security

Audit không lưu ảnh giấy tờ, số CCCD, số tài khoản, mã số thuế đầy đủ — chỉ lưu khoá trường và giá trị đã che (`***1234`). `shared_ai_suggestion.input_masked` chỉ chứa đầu vào đã che. Bắt buộc trước triển khai: hàm che dùng chung cho audit, log, AI (`SEC-ONB-006`).

## Transaction boundaries

| Area | Confirmed boundary | Status |
|---|---|---|
| Phát hành process | Đổi `status`, tạo `onb_case` từng người, tạo ticket còn lại, tính `due_at` | Confirmed |
| Đổi D0 | Cập nhật `start_date` và mọi `due_at` chưa xong | Confirmed |
| Hoàn thành ticket cấp phát | `tkt_ticket` DONE + `shared_asset_ledger` + kết quả liên quan | Confirmed |
| Gỡ người mới | `REMOVED`, đóng ticket mở, tạo ticket thu hồi | Confirmed |
| Thông báo, email | Ghi outbox trong transaction; gửi sau commit | Confirmed |

## Hạn và trạng thái thời gian

- `due_at` lưu UTC, tính từ `start_date` + `day_offset` ngày làm việc (theo `shared_work_calendar`) + giờ: chặng có giờ → `end_time`; chặng chỉ có hạn → 17:30 (cấu hình).
- `timeStatus` **không lưu**; tính khi đọc từ `due_at`, `completed_at`/`done_at` và đồng hồ máy chủ (ADR-006).
- Index `(due_at) WHERE completed_at IS NULL` trên `onb_outcome`, `onb_prep_task`, `tkt_ticket` cho truy vấn quá hạn.

## Views (reporting design)

`vw_onb_process_overview` (số người, chặng, ticket đã nhận, số chặng quá hạn), `vw_onb_readiness_day1` (điều kiện D-1 theo hồ sơ), `vw_onb_overdue_items` (kết quả, việc, ticket chưa xong quá `due_at`).

## Seed data

- Vai trò: `ONB_HR`, `ONB_HR_ADMIN`, `NEW_HIRE`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`.
- Loại giấy tờ: CCCD, bằng cấp, sơ yếu lý lịch, tài khoản ngân hàng, giấy khám sức khoẻ, ảnh thẻ.
- Mẫu chặng chuẩn theo [checklist catalog](../02-checklist-catalog.md); lịch làm việc năm hiện tại.

## UI/mock mapping

| UI / JS field (prototype) | SQL column |
|---|---|
| `p.d0` | `onb_process.start_date` |
| `p.status` (`draft`, `running`, `done`) | `onb_process.status` |
| `s.day`, `s.start`, `s.end`, `s.dl` | `onb_step.day_offset`, `start_time`, `end_time`, `is_deadline_only` |
| `s.own.mode`, `s.own.st` | `onb_step.owner_mode`, `owner_status` |
| `s.var` / bảng theo người | `onb_step_variant` |
| `o.txt`, `o.who`, `o.done.by/t`, `o.dp[...]` | `onb_outcome.text`, `assignee_*`, `completed_*`, `onb_outcome_ack` |
| `c.d` (checklist) | `onb_prep_task.due_at` |
| `lib[]`, `exp[]` | `onb_library_item` (`kind`) |
| `timeStat()` | tính ở backend, trả `timeStatus` |
