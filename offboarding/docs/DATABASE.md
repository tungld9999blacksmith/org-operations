# Data Diagram

> Design status: TARGET V1
>
> Runtime status: NOT CONNECTED

PostgreSQL 18.7, schema `hrm` (ADR-004) for **HRM · Offboarding**. Mapping bằng EF Core 10 + Npgsql, tên `snake_case` (ADR-013).

Design files: [05-data-model.md](05-data-model.md) · Migration EF Core: `Platform/HRM.Platform.Persistence/Migrations` (chưa tạo)

## Relationships (tables)

```mermaid
erDiagram
    ofb_resignation_request ||--o| ofb_leaver : approved_into
    ofb_template ||--o{ ofb_process : instantiates
    ofb_process ||--o{ ofb_leaver : includes
    ofb_process ||--o{ ofb_step : has
    ofb_process ||--o{ ofb_prep_task : prepares
    ofb_step ||--o{ ofb_outcome : requires
    ofb_step |o--o| tkt_ticket : assigned_via
    ofb_leaver ||--o{ ofb_handover_item : hands_over
    ofb_leaver ||--o{ ofb_handover_session : meets
    ofb_leaver ||--o| ofb_handover_completion : confirmed_by
    ofb_leaver ||--o{ ofb_return_item : returns
    shared_asset_ledger ||--o| ofb_return_item : recovered_as
    ofb_leaver ||--o{ ofb_access_revocation : revokes
    ofb_leaver ||--o{ ofb_clearance : clears
    ofb_leaver ||--o| ofb_settlement_input : settles
    ofb_leaver ||--o{ ofb_document : receives
    ofb_leaver ||--o| ofb_exit_interview : answers
    ofb_process ||--o{ ofb_track_message : discusses
```

## Enums

| Enum | Values | UI |
|---|---|---|
| `ofb_resignation_status` | SUBMITTED, IN_APPROVAL, APPROVED, REJECTED, WITHDRAWN | Đã gửi, Đang duyệt, Đã duyệt, Từ chối, Đã rút |
| `ofb_process_status` | DRAFT, RUNNING, AWAITING_SETTLEMENT, CLOSED, CLOSED_WITH_OUTSTANDING, CANCELLED | Nháp, Đang chạy, Chờ quyết toán, Đã đóng, Đóng có tồn đọng, Đã huỷ |
| `ofb_step_phase` | BEFORE_LWD, LWD, AFTER_LWD | Trước ngày cuối, Ngày cuối, Sau ngày cuối |
| `ofb_handover_status` | DRAFT, SENT, QUESTIONED, RETURNED, ACCEPTED | Nháp, Chờ xác nhận, Đang hỏi lại, Trả lại, Đã nhận |
| `ofb_return_condition` | GOOD, DAMAGED, MISSING | Bình thường, Hỏng, Thiếu |
| `ofb_clearance_status` | PENDING, NO_RESPONSE, NONE_OUTSTANDING, OUTSTANDING | Chờ, Chưa trả lời (leo thang), Không tồn, Có khoản tồn |
| `ofb_document_status` | DRAFT, ISSUED, SIGNED, RETURNED_ORIGINAL | Nháp, Đã phát hành, Đã ký, Đã trả bản gốc |
| `privacy_tag` | NONE, DEBT, SETTLEMENT, EXIT | — (dùng cho Privacy Filter) |
| `time_status` *(tính)* | ON_TRACK, DUE_SOON, OVERDUE, DONE_ON_TIME, DONE_LATE | Đúng hạn, Sắp đến hạn, Quá hạn, Xong đúng hạn, Xong trễ |

## Views (report aggregates)

```mermaid
flowchart LR
  P[ofb_process] --> V1[vw_ofb_case_overview]
  S[ofb_step] --> V1
  A[ofb_access_revocation] --> V2[vw_ofb_open_access_after_lwd]
  C[ofb_clearance] --> V3[vw_ofb_clearance_pending]
  E[ofb_exit_interview] --> V4[vw_ofb_exit_reasons]
```

## Detailed ER diagram (main columns)

```mermaid
erDiagram
    ofb_process {
        bigint id PK
        varchar code
        varchar type
        varchar reason_code
        date last_working_day
        date payment_due_date
        varchar status
        int version
    }
    ofb_leaver {
        bigint id PK
        bigint process_id FK
        bigint employee_id FK
        bigint resignation_id FK
        varchar contract_type
        date earliest_lwd
        bigint manager_id FK
        varchar source
    }
    ofb_handover_item {
        bigint id PK
        bigint leaver_id FK
        bigint receiver_id FK
        varchar kind
        varchar title
        text details "nullable, D-OFB-04"
        varchar status
        timestamptz responded_at
    }
    ofb_return_item {
        bigint id PK
        bigint leaver_id FK
        bigint asset_ledger_id FK
        bigint ticket_id FK
        varchar condition
        timestamptz received_at
    }
    ofb_access_revocation {
        bigint id PK
        bigint leaver_id FK
        varchar system
        timestamptz scheduled_at
        timestamptz done_at
        date forwarding_until
    }
    ofb_clearance {
        bigint id PK
        bigint leaver_id FK
        bigint department_id FK
        varchar status
        bigint amount
        varchar basis
        boolean disputed
    }
    ofb_settlement_input {
        bigint id PK
        bigint leaver_id FK
        numeric worked_days
        numeric unused_leave_days
        bigint deductions_total
        timestamptz sent_at
    }
```

## Quyền riêng tư dữ liệu

`ofb_clearance.amount`, `ofb_settlement_input.*`, `ofb_exit_interview.answers` chỉ đọc qua Privacy Filter; exit interview mã hoá cột.

**Status:** REQUIRED BEFORE IMPLEMENTATION; verify with `SEC-OFB-001`.
