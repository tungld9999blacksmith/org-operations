# Data model (relational schema design)

> Design status: TARGET V1
>
> Runtime status: SCHEMA DESIGN ONLY

Goal: store resignation requests, LWD-based offboarding cases, handover, recovery, clearance, settlement input, documents, and due dates in enough detail to calculate time statuses, filter by privacy, and trace, using schema `hrm` (DBMS not chosen — ADR-004).

Related sources of truth: [DATABASE.md](DATABASE.md) · [openapi.yaml](api/openapi.yaml) · shared tables in the [Onboarding data model](../../onboarding/docs/05-data-model.md). The file `.dbml` / `.sql` does not exist yet.

Conventions as in Onboarding: `bigint id`, `timestamptz` UTC, prefix `ofb_`; business tables have `created_at`, `created_by`, `updated_at`, `version`. Amounts `bigint` VND.

## Tables

| Table | Purpose |
|---|---|
| `ofb_resignation_request` | Request: `employee_id`, `reason_code`, `desired_lwd`, `earliest_lwd`, `notice_days`, `agreed_earlier`, `agreement_file_id`, `status`, `approved_lwd`, `initiated_by` (EMPLOYEE, MANAGER — D-OFB-01), `withdrawn_at` |
| `ofb_template`, `ofb_template_step` | Template by reason for leaving; template steps by `lwd_offset` |
| `ofb_process` | Case: `code`, `name`, `type` (SINGLE, BATCH), `reason_code`, `last_working_day`, `status`, `payment_due_date`, `published_at`, `closed_outstanding_owner_id`, `closed_note` |
| `ofb_leaver` | Leaver: `process_id`, `employee_id`, `resignation_id`, `contract_type`, `submitted_at`, `earliest_lwd`, `manager_id`, `source` (APPROVED_REQUEST, MANAGER_PROPOSAL, EXCEL, MANUAL), `status` |
| `ofb_step` | Step: like `onb_step` but `lwd_offset` replaces `day_offset`; `phase` (BEFORE_LWD, LWD, AFTER_LWD) |
| `ofb_step_variant` | Values per person |
| `ofb_outcome`, `ofb_outcome_ack` | Expected results; confirmation by the leaver |
| `ofb_prep_task` | Prep tasks |
| `ofb_task_progress` | Progress updates on the shared screen: `item_ref`, `percent`, `note`, `result`, `author_id` |
| `ofb_handover_item` | Handover item: `leaver_id`, `receiver_id`, `kind` (PROJECT, DOCUMENT, CONTACT, ADMIN_RIGHT, OTHER), `title`, `details` (nullable — D-OFB-04), `link` (nullable — D-OFB-04), `status` (DRAFT, SENT, QUESTIONED, RETURNED, ACCEPTED), `question`, `return_reason`, `responded_at` |
| `ofb_handover_session` | Transfer session: `leaver_id`, `receiver_id`, `start_at`, `end_at`, `place`, `status` |
| `ofb_handover_event` | History of questions / returns / confirmations per item: `item_id`, `action`, `text`, `actor_id`, `at` |
| `ofb_handover_completion` | Completion confirmed by the manager: `leaver_id`, `manager_id`, `confirmed_at` |
| `ofb_return_item` | Recovery item: `leaver_id`, `asset_ledger_id`, `added_manually_by`, `ticket_id`, `condition` (GOOD, DAMAGED, MISSING), `note`, `received_by`, `received_at`, `evidence_file_ids` (D-OFB-06) |
| `ofb_access_revocation` | Account to be locked: `leaver_id`, `system`, `account`, `scheduled_at`, `done_at`, `done_by`, `forwarding_until`, `forwarding_requested_by` |
| `ofb_clearance` | Clearance: `leaver_id`, `department_id`, `status` (PENDING, NO_RESPONSE, NONE_OUTSTANDING, OUTSTANDING), `amount`, `basis`, `evidence_file_id`, `disputed`, `responded_by`, `responded_at` |
| `ofb_settlement_input` | Settlement input: `leaver_id`, `worked_days`, `unused_leave_days`, `deductions_total`, `disputed_total`, `sources` (JSON source of each figure), `locked_by`, `locked_at`, `sent_at`, `export_file_id` |
| `ofb_document` | Document: `leaver_id`, `doc_type` (TERMINATION_DECISION, HANDOVER_MINUTES, EMPLOYMENT_CONFIRMATION, SOCIAL_INSURANCE_BOOK), `status` (DRAFT, ISSUED, SIGNED, RETURNED_ORIGINAL), `ai_generated`, `issued_by`, `issued_at`, `signed_file_id` (D-OFB-03) |
| `ofb_exit_interview` | `leaver_id`, `status` (PENDING, DONE, DECLINED), `answers` (encrypted), `reason_codes`, `recorded_by` |
| `ofb_track_message` | Message: `process_id`, `channel` (COMMON, INTERNAL), `author_id`, `body`, `item_ref`, `privacy_tag` (NONE, DEBT, SETTLEMENT, EXIT) |
| `ofb_library_item` | Document import / export as in Onboarding |
| *shared* | `tkt_ticket`, `shared_asset_ledger`, `shared_work_calendar`, `shared_reminder_log`, `shared_outbox_message`, `shared_ai_suggestion`, `shared_audit_log`, `shared_file_object` |

## Soft delete

No hard deletes. Withdrawal: `ofb_resignation_request.status = WITHDRAWN`, case `CANCELLED`, recovery tickets closed. Steps and results of a Draft case are soft-deleted with `deleted_at`.

## Audit payload security

Audit and logs do not store exit interview answers, detailed deduction amounts, or handover content; only the object code and the changed fields. `ofb_exit_interview.answers` column encryption; read only through summary reports. `privacy_tag` on messages so that the Privacy Filter can remove them by role.

## Transaction boundaries

| Area | Confirmed boundary | Status |
|---|---|---|
| Publish case | Status + tickets + `due_at` + recovery items from the asset ledger | Confirmed |
| Change the LWD | `last_working_day`, every unfinished `due_at` , `scheduled_at` of account locking, `payment_due_date` | Confirmed |
| Return asset | `ofb_return_item` + `shared_asset_ledger.returned_at` | Confirmed |
| Withdraw request | Request + case + recovery tickets | Confirmed |
| Send settlement input | Lock the sheet + create the file + `sent_at` | Confirmed |
| Notifications | Outbox, sent after commit | Confirmed |

## LWD and due dates

- `earliest_lwd` calculated from `submitted_at` + the notice period by `contract_type` (BR-OFB-01, 02); stored for comparison, cannot be edited by hand.
- `due_at` = `last_working_day` ± `lwd_offset` working days + step time (default 17:30); account locking `scheduled_at` = 23:59 on the LWD (configurable).
- `payment_due_date` = `last_working_day` + 14 working days (BR-OFB-10).
- `timeStatus` is not stored; it is calculated on read (ADR-006).

## Views (reporting design)

`vw_ofb_case_overview` (LWD, number of people, steps, accepted tickets, overdue steps, payment deadline), `vw_ofb_open_access_after_lwd`, `vw_ofb_clearance_pending`, `vw_ofb_exit_reasons` (summary, without groups of < 5).

## Seed data

- Roles: `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `APPROVER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD`.
- Reasons for leaving: 8 reasons in [01-requirements.md section 2](../01-requirements.md#2-reasons-for-leaving-and-differences-in-handling).
- Notice period by contract type; checklist template OF-01…18.

## UI/mock mapping

| UI / JS field (prototype) | SQL column |
|---|---|
| `p.d0` (LWD) | `ofb_process.last_working_day` |
| `REASONS`, `p.reason` | `ofb_process.reason_code` |
| `CONTRACTS`, `NOTICE`, `earliestLWD()` | `ofb_leaver.contract_type`, `earliest_lwd` |
| `pay = addBiz(d0,14)` | `ofb_process.payment_due_date` |
| `HO` (leaver portal) | `ofb_handover_item` |
| Tracker `TK[].st/pct/res` | `ofb_task_progress`, `tkt_ticket.status` |
| Tracker `priv` | `ofb_track_message.privacy_tag` |
| `PST.issue` (close with open items) | `ofb_process.status = CLOSED_WITH_OUTSTANDING` |
