# Data Diagram

> Design status: TARGET V1
>
> Runtime status: NOT CONNECTED

PostgreSQL 18.7, schema `hrm` (ADR-004) for **HRM · Onboarding**. Mapping bằng EF Core 10 + Npgsql, tên `snake_case` (ADR-013).

Design files: [05-data-model.md](05-data-model.md) · Migration EF Core: `Platform/HRM.Platform.Persistence/Migrations` (chưa tạo)

## Relationships (tables)

```mermaid
erDiagram
    onb_template ||--o{ onb_template_step : has
    onb_template ||--o{ onb_process : instantiates
    onb_process ||--o{ onb_process_person : includes
    onb_process ||--o{ onb_step : has
    onb_process ||--o{ onb_prep_task : prepares
    onb_process ||--o{ onb_library_item : stores
    onb_process_person ||--o| onb_case : opens
    onb_step ||--o{ onb_outcome : requires
    onb_step ||--o{ onb_step_variant : varies_by
    onb_process_person ||--o{ onb_step_variant : receives
    onb_outcome ||--o{ onb_outcome_ack : acknowledged_by
    onb_step |o--o| tkt_ticket : assigned_via
    tkt_ticket ||--o{ shared_asset_ledger : records
    onb_case ||--o{ onb_document : collects
    onb_document ||--o{ onb_document_field : extracts
    onb_document ||--o{ onb_document_flag : flags
    onb_case ||--o{ onb_consent : agrees
    onb_case ||--o{ onb_track_message : discusses
    onb_case ||--o{ onb_mail : receives
```

## Enums

| Enum | Values | UI |
|---|---|---|
| `onb_process_status` | DRAFT, RUNNING, DONE | Nháp, Đang chạy, Hoàn tất |
| `onb_case_status` | PREPARING, READY_DAY1, INTEGRATING, CLOSED, CANCELLED | Đang chuẩn bị, Sẵn sàng ngày đầu, Đang hội nhập, Đã đóng, Đã huỷ |
| `onb_step_phase` | BEFORE, DAY1, WEEK1 | Trước ngày đầu, Ngày đầu, Tuần đầu |
| `onb_owner_mode` | DEPT, PERSON | Phòng ban, Người cụ thể |
| `onb_owner_status` | NONE, SENT, DEPT_ASSIGNED, PENDING, ACCEPTED, DECLINED | Chưa chỉ định, Chờ phân công, Đã phân công, Chờ chấp nhận, Đã nhận, Từ chối |
| `onb_assignee_type` | DEPT, USER, NEW_HIRE | Phòng, Người, Người mới |
| `onb_document_status` | NOT_SUBMITTED, SUBMITTED, NEEDS_SUPPLEMENT, ACCEPTED, ORIGINAL_VERIFIED, DEFERRED | Chưa nộp, Đã nộp, Cần bổ sung, Đã chấp nhận, Đã đối chiếu bản gốc, Bổ sung sau |
| `onb_flag_kind` | INCONSISTENT, MISSING, EXPIRED, CHECK_ORIGINAL | Bất nhất, Thiếu, Hết hạn, Cần kiểm tra bản gốc |
| `track_channel` | COMMON, INTERNAL | Kênh chung, Nội bộ |
| `time_status` *(tính, không lưu)* | ON_TRACK, DUE_SOON, OVERDUE, DONE_ON_TIME, DONE_LATE | Đúng hạn, Sắp đến hạn, Quá hạn, Xong đúng hạn, Xong trễ |

## Views (report aggregates)

```mermaid
flowchart LR
  P[onb_process] --> V1[vw_onb_process_overview]
  S[onb_step] --> V1
  O[onb_outcome] --> V3[vw_onb_overdue_items]
  T[onb_prep_task] --> V3
  K[tkt_ticket] --> V3
  C[onb_case] --> V2[vw_onb_readiness_day1]
  O --> V2
```

## Detailed ER diagram (main columns)

```mermaid
erDiagram
    onb_process {
        bigint id PK
        varchar code
        varchar name
        varchar type
        date start_date
        varchar status
        bigint template_id FK
        timestamptz published_at
        int version
    }
    onb_process_person {
        bigint id PK
        bigint process_id FK
        varchar full_name
        varchar email
        varchar job_title
        bigint department_id FK
        bigint manager_id FK
        varchar source
        varchar status
    }
    onb_case {
        bigint id PK
        bigint process_person_id FK
        varchar status
        timestamptz ready_day1_at
        date probation_end_date
        timestamptz closed_at
    }
    onb_step {
        bigint id PK
        bigint process_id FK
        varchar title
        varchar phase
        int day_offset
        time start_time
        time end_time
        boolean is_deadline_only
        varchar location
        varchar owner_mode
        bigint owner_department_id FK
        bigint owner_user_id FK
        varchar owner_status
        bigint ticket_id FK
        timestamptz due_at
        timestamptz deleted_at
    }
    onb_outcome {
        bigint id PK
        bigint step_id FK
        varchar text
        varchar assignee_type
        varchar assignee_ref
        timestamptz due_at
        timestamptz completed_at
        bigint completed_by FK
        boolean on_behalf
    }
    onb_document {
        bigint id PK
        bigint case_id FK
        varchar doc_type
        varchar status
        bigint file_id FK
        timestamptz accepted_at
        timestamptz original_verified_at
        boolean original_returned
    }
    onb_document_field {
        bigint id PK
        bigint document_id FK
        varchar field_key
        varchar ocr_value
        numeric ocr_confidence
        varchar final_value
        boolean is_identity
        bigint confirmed_by FK
    }
    tkt_ticket {
        bigint id PK
        varchar ticket_type
        bigint assignee_user_id FK
        bigint assignee_department_id FK
        varchar status
        timestamptz accept_due_at
        timestamptz due_at
    }
```

## Mã hoá và che dữ liệu định danh

`onb_document_field.ocr_value`, `final_value` với `is_identity = true` mã hoá cột; audit và log AI chỉ lưu giá trị đã che.

**Status:** REQUIRED BEFORE IMPLEMENTATION; verify with `SEC-ONB-006`.
