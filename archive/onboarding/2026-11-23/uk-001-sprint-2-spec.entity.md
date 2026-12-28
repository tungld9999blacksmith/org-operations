# Entity Specification — OnboardingProcess

## 1. Entity Information

| Field         | Value                                    |
| ------------- | ---------------------------------------- |
| Entity ID     | `ENT-ONB-001`                            |
| Entity Name   | `OnboardingProcess` (aggregate with `ProcessPerson`, `ProcessStep`, `Outcome`, `StepVariant`, `PrepTask`) |
| Business Name | Process onboarding                       |
| Version       | `v1.0`                                   |
| Status        | `Draft`                                  |
| Owner         | Module `HRM.Onboarding` · Project owner  |
| Created Date  | `2026-11-22`                             |
| Updated Date  | `2026-11-22`                             |

Related: [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) · [05-data-model](../05-data-model.md) · [DATABASE](../DATABASE.md) · [UML class](../architecture/uml/01-class-diagrams.md)

---

# 2. Entity Overview

## 2.1 Description

An onboarding plan on a timeline for one person or for a batch of new hires with the same start date (D0). It is the aggregate root: every change to steps, outcomes, preparation tasks, and new hires goes through the process.

## 2.2 Business Purpose

Prepared once for the whole batch; generates due dates from D0, checks the publish conditions, and opens a case for each person.

## 2.3 Scope

- Includes: `onb_process`, `onb_process_person`, `onb_step`, `onb_step_variant`, `onb_outcome`, `onb_outcome_ack`, `onb_prep_task`.
- Does not include: individual cases (`onb_case` — created on publishing, a separate entity), tickets (`tkt_ticket` — M3), documents.

---

# 3. Business Meaning

## Definition

A process is a plan with a D0, a list of new hires, and steps; each step has a day relative to D0, a time, a location, an assignee, and required outcomes.

## Example

"Batch 01/12/2026 · Technology Division", `BATCH`, D0 01/12/2026, 3 new hires, 11 steps, 9 preparation tasks.

## Terminology

| Term | Meaning |
|---|---|
| D0 | `start_date` |
| Step | `ProcessStep` / `onb_step` |
| Required outcome | `Outcome` / `onb_outcome` |
M-ONB-03 Publish `StepVariant` / `onb_step_variant` |

---

# 4. Identity & Keys

## 4.1 Primary Key

| Field | Type     | Description       |
| ----- | -------- | ----------------- |
| `id`  | `bigint` identity | Technical key; API `int64` |

### Rules

- Does not reveal business meaning; is never reused.

## 4.2 Candidate / Unique Keys

| Field     | Unique | Description                   |
| --------- | -----: | ----------------------------- |
| `code`    |    Yes | Display code `PRC-yymm-nnn`, generated on creation |
| `onb_process_person(process_id, lower(email))` | Yes | A person does not appear twice in the same process |

---

# 5. Attributes

| Field | Type | Required | Nullable | Default | Description | Constraints |
| --- | --- | ---: | ---: | --- | --- | --- |
| `id` | `bigint` | Yes | No | identity | Key | PK |
| `code` | `text` | Yes | No | generated | Process code | Unique, `^PRC-\d{4}-\d{3}$` |
| `name` | `text` | Yes | No | - | Process name | 1–200 characters |
| `type` | `text` | Yes | No | - | Type | `SINGLE`, `BATCH` |
| `start_date` | `date` | Yes | No | - | D0 | > creation date |
| `status` | `text` | Yes | No | `DRAFT` | Status | `DRAFT`, `RUNNING`, `DONE` |
| `template_id` | `bigint` | No | Yes | - | Template used | FK `onb_template` |
| `template_version_no` | `int` | No | Yes | - | Template version at creation time (BR-ONB-02) | |
| `published_at` | `timestamptz` | No | Yes | - | Publish time | Present when `status <> DRAFT` |
| `version` | `int` | Yes | No | `1` | Optimistic lock | Increases on every save |
| `created_by`, `updated_by` | `bigint` | Yes | No | actor | Created / updated by | FK user |
| `created_at`, `updated_at` | `timestamptz` | Yes | No | now (UTC) | | |
| `deleted_at` | `timestamptz` | No | Yes | - | Soft delete (DRAFT only) | |

Child tables (summary — column details in [05-data-model](../05-data-model.md)):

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
| Format     | `YYYY-MM-DD` (no time, no time zone) |
| Default    | None        |

### Business Meaning

The first working day of everyone in the process.

### Constraints

- Must be after the current date on creation and on change.
- Changed through `changeProcessStartDate` (not through `updateProcess`) to trigger the due date recalculation.

## `onb_step.due_at`

| Property | Value |
|---|---|
| Type | `timestamptz` (UTC) |
| Required | Yes |
| Format | ISO-8601 |

### Business Meaning

Due date of a step, used to calculate `timeStatus` (not stored).

### Constraints

- `= DueDateCalculator.For(start_date, day_offset, end_time, is_deadline_only)`: date = D0 plus `day_offset` working days; time = `end_time` when there is a time, otherwise 17:30 (configurable), in `Asia/Ho_Chi_Minh` then converted to UTC.
- Written only by the aggregate; never accepted from the client.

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
| `OnboardingTemplate` | created from | N:1 | Source template (may be null when created blank) |
| `ProcessPerson` | contains | 1:N | New hires in the process |
| `ProcessStep` | contains | 1:N | Steps |
| `PrepTask` | contains | 1:N | Preparation tasks |
| `OnboardingCase` | opens | 1:1 / person | Created on publishing |
| `ExecutionTicket` | referenced by step | 1:0..1 | Ticket of the step, in M3 |

### Relationship Rules

- Deleting a process is only a soft delete in `DRAFT`; `RUNNING` is never deleted.
- Child tables do not exist on their own; foreign key `ON DELETE RESTRICT`.

---

# 8. Entity Lifecycle / State

## 8.1 States

| State      | Meaning                |
| ---------- | ---------------------- |
| `DRAFT` | Draft |
| `RUNNING` | Published |
| `DONE` | Every case is closed or cancelled |

## 8.2 State Transition

```mermaid
stateDiagram-v2
    [*] --> DRAFT: createProcess
    DRAFT --> RUNNING: publishProcess
    RUNNING --> DONE: the last case is closed
```

## 8.3 Transition Rules

- `DRAFT → RUNNING`: BR-ONB-16 passes; nobody has another open case (BR-ONB-01).
- `RUNNING → DONE`: the system moves it automatically when every `onb_case` in `CLOSED` or `CANCELLED`.
- No return to `DRAFT`.

---

# 9. Business Rules & Constraints

## BR-ENT-001 — The aggregate calculates due dates

`due_at` of steps, outcomes, and preparation tasks is calculated only by `OnboardingProcess` on creation, on an offset/time change, or on a D0 change (BR-ONB-03, ADR-006).

## BR-ENT-002 — Publish

`Publish()` returns the list of BR-ONB-16 violations; with no violations it changes the status, writes `published_at`, open `OnboardingCase` for each person `ACTIVE`.

## BR-ENT-003 — Steps with variants

`has_variants = true` then every person in `ACTIVE` must have a `onb_step_variant` on publishing; a missing value uses the template default (BR-ONB-18).

## BR-ENT-004 — Not applicable

`onb_prep_task.na_reason` is required when a mandatory task moves to "Not applicable" (BR-ONB-04).

---

# 10. Data Integrity

## Required Relationships

- Each `onb_step`, `onb_prep_task`, `onb_process_person` belongs to exactly one `onb_process`.

## Referential Integrity

- FKs are indexed; `ON DELETE RESTRICT`.

## Uniqueness

- `code` unique; `(process_id, lower(email))` unique within `onb_process_person` khi `status = 'ACTIVE'`.
- `onb_case(process_person_id)` unique when `status NOT IN ('CLOSED','CANCELLED')` (partial index).

## Validation

- `CHECK (type IN ('SINGLE','BATCH'))`, `CHECK (status IN ('DRAFT','RUNNING','DONE'))`.
- `CHECK (status = 'DRAFT' OR published_at IS NOT NULL)`.

---

# 11. Index & Query Requirements

| Query          | Fields    | Frequency | Required Index |
| -------------- | --------- | --------- | -------------- |
| Process list by status, D0 | `status`, `start_date` | Cao | `ix_onb_process_status_start_date` |
| Open overdue steps | `onb_outcome.due_at` | Cao (job) | `ix_onb_outcome_due_open (due_at) WHERE completed_at IS NULL` |
| Overdue preparation tasks | `onb_prep_task.due_at` | Cao (job) | `ix_onb_prep_task_due_open (due_at) WHERE done_at IS NULL` |
| Steps by process | `onb_step.process_id`, `sort_order` | Cao | `ix_onb_step_process_sort` |

### Important Query Patterns

- The editor loads the whole aggregate (`Include` people, steps, outcomes, variants, prep tasks) with a split query (`AsSplitQuery`).
- The list uses a projection with counts (`peopleCount`, `overdueSteps`) — it does not load the aggregate.

---

# 12. Ownership & Authorization

## Ownership Rule

A process belongs to the Human Resources scope; the creator has no special rights.

## Authorization Rules

- Ghi: `ONB_HR`. Read: `ONB_HR`, `ONB_HR_ADMIN`.
- Preparation tasks: the assignee changes the status of their own tasks (`updatePrepTask`, scope `assigned`).

---

# 13. Audit Fields

| Field | Meaning |
|---|---|
| `created_by`, `created_at` | Created by, created at |
| `updated_by`, `updated_at` | Last edit |
| `version` | Optimistic lock |
| `shared_audit_log` | Every write command: `entity`, `entity_id`, `action` (`PROCESS_CREATED`, `PROCESS_PUBLISHED`, `START_DATE_CHANGED`, `STEP_UPDATED`, …), `actor_id`, `before`/`after` (jsonb, masked) |

---

# 14. Data Source & Ownership

## Source of Truth

HRM is the only source of processes. New hires are entered manually in V1 Sprint 2; eHiring/Excel is P2 (Q-02).

---

# 15. Data Sensitivity & Security

- New hire email and full name: personal data (Law 91/2025) — only HR roles see them in the editor.
- There is no identity data (Citizen ID) in this aggregate.

## Security Rules

- Never write full emails to technical logs; the audit stores the masked version.

---

# 16. Retention & Deletion

## Retention

Follows the personnel record retention period — waiting for Q-07.

## Deletion Strategy

Soft delete (`deleted_at`) for processes and steps in `DRAFT`. No hard delete.

## Deletion Rules

- `RUNNING`, `DONE`: never deleted.
- Removing a new hire after publishing: `status = REMOVED` + reason (BR-ONB-12, outside this sprint).

---

# 17. Example Data

```json
{
  "id": 1201,
  "code": "PRC-2612-001",
  "name": "Batch 01/12/2026 · Technology Division",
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

`OnboardingTemplate`, `OnboardingCase`, `ExecutionTicket` ([ENT-TKT-001](uk-002-sprint-3-spec.entity.md)), engine `ProcessBase` shared with `OffboardingProcess` (ADR-009).

---

# 20. Related Functional Specifications

[FEAT-ONB-001](uk-001-sprint-2-spec.ff.md)

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-ONB-001-Q1 | Retention period for the process of someone who does not start (Q-07) |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 23. Approval

| Role | Decision | Date |
|---|---|---|
| Developer (project owner) | Draft | 2026-11-22 |
