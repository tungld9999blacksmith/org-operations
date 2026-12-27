# Data Diagram

> Design status: TARGET V1
>
> Runtime status: NOT CONNECTED

PostgreSQL 18.7, schema `hrm` (ADR-004) for **HRM · Onboarding**. Mapping with EF Core 10 + Npgsql, names in `snake_case` (ADR-013).

Design files: [05-data-model.md](05-data-model.md) · Migration EF Core: `Platform/HRM.Platform.Persistence/Migrations` (not created yet)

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
| `onb_process_status` | DRAFT, RUNNING, DONE | Draft, Running, Completed |
| `onb_case_status` | PREPARING, READY_DAY1, INTEGRATING, CLOSED, CANCELLED | Preparing, Ready for day one, Integrating, Closed, Cancelled |
| `onb_step_phase` | BEFORE, DAY1, WEEK1 | Before day one, Day one, First week |
| `onb_owner_mode` | DEPT, PERSON | Department, Named person |
| `onb_owner_status` | NONE, SENT, DEPT_ASSIGNED, PENDING, ACCEPTED, DECLINED | Not assigned, Waiting for assignment, Assigned, Waiting for acceptance, Accepted, Declined |
| `onb_assignee_type` | DEPT, USER, NEW_HIRE | Department, Person, New hire |
| `onb_document_status` | NOT_SUBMITTED, SUBMITTED, NEEDS_SUPPLEMENT, ACCEPTED, ORIGINAL_VERIFIED, DEFERRED | Not submitted, Submitted, More information needed, Accepted, Original verified, Submit later |
| `onb_flag_kind` | INCONSISTENT, MISSING, EXPIRED, CHECK_ORIGINAL | Mismatch, Missing, Expired, Check against the original |
| `track_channel` | COMMON, INTERNAL | Shared channel, Internal |
| `time_status` *(calculated, not stored)* | ON_TRACK, DUE_SOON, OVERDUE, DONE_ON_TIME, DONE_LATE | On time, Due soon, Overdue, Done on time, Done late |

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

## Encryption and masking of identity data

`onb_document_field.ocr_value`, `final_value` with `is_identity = true` column encryption; the audit and the AI log store only the masked value.

**Status:** REQUIRED BEFORE IMPLEMENTATION; verify with `SEC-ONB-006`.
