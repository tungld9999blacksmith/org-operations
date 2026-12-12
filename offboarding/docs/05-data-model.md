# Data model (relational schema design)

> Design status: TARGET V1
>
> Runtime status: SCHEMA DESIGN ONLY

Goal: lưu đơn nghỉ việc, hồ sơ offboarding theo LWD, bàn giao, thu hồi, clearance, đầu vào quyết toán, giấy tờ và hạn đủ để tính trạng thái thời gian, lọc quyền riêng tư và truy vết, using schema `hrm` (DBMS chưa chốt — ADR-004).

Related sources of truth: [DATABASE.md](DATABASE.md) · [openapi.yaml](api/openapi.yaml) · bảng dùng chung ở [Onboarding data model](../../onboarding/docs/05-data-model.md). Tệp `.dbml` / `.sql` chưa tạo.

Quy ước như Onboarding: `bigint id`, `timestamptz` UTC, tiền tố `ofb_`; bảng nghiệp vụ có `created_at`, `created_by`, `updated_at`, `version`. Số tiền `bigint` VND.

## Tables

| Table | Purpose |
|---|---|
| `ofb_resignation_request` | Đơn: `employee_id`, `reason_code`, `desired_lwd`, `earliest_lwd`, `notice_days`, `agreed_earlier`, `agreement_file_id`, `status`, `approved_lwd`, `initiated_by` (EMPLOYEE, MANAGER — D-OFB-01), `withdrawn_at` |
| `ofb_template`, `ofb_template_step` | Mẫu theo lý do nghỉ; chặng mẫu theo `lwd_offset` |
| `ofb_process` | Hồ sơ: `code`, `name`, `type` (SINGLE, BATCH), `reason_code`, `last_working_day`, `status`, `payment_due_date`, `published_at`, `closed_outstanding_owner_id`, `closed_note` |
| `ofb_leaver` | Người nghỉ: `process_id`, `employee_id`, `resignation_id`, `contract_type`, `submitted_at`, `earliest_lwd`, `manager_id`, `source` (APPROVED_REQUEST, MANAGER_PROPOSAL, EXCEL, MANUAL), `status` |
| `ofb_step` | Chặng: như `onb_step` nhưng `lwd_offset` thay `day_offset`; `phase` (BEFORE_LWD, LWD, AFTER_LWD) |
| `ofb_step_variant` | Giá trị theo người |
| `ofb_outcome`, `ofb_outcome_ack` | Kết quả cần đạt; xác nhận của người nghỉ |
| `ofb_prep_task` | Việc chuẩn bị |
| `ofb_task_progress` | Cập nhật tiến độ trên màn chung: `item_ref`, `percent`, `note`, `result`, `author_id` |
| `ofb_handover_item` | Hạng mục bàn giao: `leaver_id`, `receiver_id`, `kind` (PROJECT, DOCUMENT, CONTACT, ADMIN_RIGHT, OTHER), `title`, `details` (nullable — D-OFB-04), `link` (nullable — D-OFB-04), `status` (DRAFT, SENT, QUESTIONED, RETURNED, ACCEPTED), `question`, `return_reason`, `responded_at` |
| `ofb_handover_session` | Buổi chuyển giao: `leaver_id`, `receiver_id`, `start_at`, `end_at`, `place`, `status` |
| `ofb_handover_event` | Lịch sử hỏi lại / trả lại / xác nhận từng hạng mục: `item_id`, `action`, `text`, `actor_id`, `at` |
| `ofb_handover_completion` | Xác nhận hoàn tất của quản lý: `leaver_id`, `manager_id`, `confirmed_at` |
| `ofb_return_item` | Hạng mục thu hồi: `leaver_id`, `asset_ledger_id`, `added_manually_by`, `ticket_id`, `condition` (GOOD, DAMAGED, MISSING), `note`, `received_by`, `received_at`, `evidence_file_ids` (D-OFB-06) |
| `ofb_access_revocation` | Tài khoản cần khoá: `leaver_id`, `system`, `account`, `scheduled_at`, `done_at`, `done_by`, `forwarding_until`, `forwarding_requested_by` |
| `ofb_clearance` | Clearance: `leaver_id`, `department_id`, `status` (PENDING, NO_RESPONSE, NONE_OUTSTANDING, OUTSTANDING), `amount`, `basis`, `evidence_file_id`, `disputed`, `responded_by`, `responded_at` |
| `ofb_settlement_input` | Đầu vào quyết toán: `leaver_id`, `worked_days`, `unused_leave_days`, `deductions_total`, `disputed_total`, `sources` (JSON nguồn từng số), `locked_by`, `locked_at`, `sent_at`, `export_file_id` |
| `ofb_document` | Giấy tờ: `leaver_id`, `doc_type` (TERMINATION_DECISION, HANDOVER_MINUTES, EMPLOYMENT_CONFIRMATION, SOCIAL_INSURANCE_BOOK), `status` (DRAFT, ISSUED, SIGNED, RETURNED_ORIGINAL), `ai_generated`, `issued_by`, `issued_at`, `signed_file_id` (D-OFB-03) |
| `ofb_exit_interview` | `leaver_id`, `status` (PENDING, DONE, DECLINED), `answers` (mã hoá), `reason_codes`, `recorded_by` |
| `ofb_track_message` | Tin nhắn: `process_id`, `channel` (COMMON, INTERNAL), `author_id`, `body`, `item_ref`, `privacy_tag` (NONE, DEBT, SETTLEMENT, EXIT) |
| `ofb_library_item` | Tài liệu import / export như Onboarding |
| *dùng chung* | `tkt_ticket`, `shared_asset_ledger`, `shared_work_calendar`, `shared_reminder_log`, `shared_outbox_message`, `shared_ai_suggestion`, `shared_audit_log`, `shared_file_object` |

## Soft delete

Không xoá cứng. Rút đơn: `ofb_resignation_request.status = WITHDRAWN`, hồ sơ `CANCELLED`, ticket thu hồi đóng. Chặng, kết quả của hồ sơ Nháp xoá mềm bằng `deleted_at`.

## Audit payload security

Audit và log không lưu câu trả lời exit interview, số tiền khấu trừ chi tiết, nội dung bàn giao; chỉ lưu mã đối tượng và trường thay đổi. `ofb_exit_interview.answers` mã hoá cột; chỉ đọc qua báo cáo tổng hợp. `privacy_tag` trên tin nhắn để Privacy Filter loại theo vai trò.

## Transaction boundaries

| Area | Confirmed boundary | Status |
|---|---|---|
| Phát hành hồ sơ | Trạng thái + ticket + `due_at` + hạng mục thu hồi từ Sổ cấp phát | Confirmed |
| Đổi LWD | `last_working_day`, mọi `due_at` chưa xong, `scheduled_at` khoá tài khoản, `payment_due_date` | Confirmed |
| Trả tài sản | `ofb_return_item` + `shared_asset_ledger.returned_at` | Confirmed |
| Rút đơn | Đơn + hồ sơ + ticket thu hồi | Confirmed |
| Gửi đầu vào quyết toán | Khoá bảng + tạo file + `sent_at` | Confirmed |
| Thông báo | Outbox, gửi sau commit | Confirmed |

## LWD và hạn

- `earliest_lwd` tính từ `submitted_at` + thời hạn báo trước theo `contract_type` (BR-OFB-01, 02); lưu để đối chiếu, không cho sửa tay.
- `due_at` = `last_working_day` ± `lwd_offset` ngày làm việc + giờ chặng (mặc định 17:30); khoá tài khoản `scheduled_at` = 23:59 ngày LWD (cấu hình).
- `payment_due_date` = `last_working_day` + 14 ngày làm việc (BR-OFB-10).
- `timeStatus` không lưu; tính khi đọc (ADR-006).

## Views (reporting design)

`vw_ofb_case_overview` (LWD, số người, chặng, ticket đã nhận, chặng quá hạn, hạn thanh toán), `vw_ofb_open_access_after_lwd`, `vw_ofb_clearance_pending`, `vw_ofb_exit_reasons` (tổng hợp, bỏ nhóm < 5).

## Seed data

- Vai trò: `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `APPROVER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD`.
- Lý do nghỉ: 8 lý do ở [01-requirements.md mục 2](../01-requirements.md#2-lý-do-nghỉ-và-khác-biệt-xử-lý).
- Thời hạn báo trước theo loại hợp đồng; mẫu checklist OF-01…18.

## UI/mock mapping

| UI / JS field (prototype) | SQL column |
|---|---|
| `p.d0` (LWD) | `ofb_process.last_working_day` |
| `REASONS`, `p.reason` | `ofb_process.reason_code` |
| `CONTRACTS`, `NOTICE`, `earliestLWD()` | `ofb_leaver.contract_type`, `earliest_lwd` |
| `pay = addBiz(d0,14)` | `ofb_process.payment_due_date` |
| `HO` (cổng nghỉ việc) | `ofb_handover_item` |
| Tracker `TK[].st/pct/res` | `ofb_task_progress`, `tkt_ticket.status` |
| Tracker `priv` | `ofb_track_message.privacy_tag` |
| `PST.issue` (đóng có tồn đọng) | `ofb_process.status = CLOSED_WITH_OUTSTANDING` |
