# Entity Specification — OffboardingProcess + Leaver

## 1. Entity Information

| Field | Value |
| --- | --- |
| Entity ID | `ENT-OFB-001` |
| Aggregate | `OffboardingProcess` (root) contains `Leaver`, steps (`ofb_step`), preparation tasks |
| Tables | `ofb_process`, `ofb_leaver` (+ `ofb_step`, `ofb_prep_task` theo engine chung) |
| Module | `HRM.Offboarding` |
| Version / Status | `v1.0` / `Draft` |
| Related | [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md), [05-data-model](../05-data-model.md) |

---

# 2. Entity Overview

One offboarding case for one person (SINGLE) or for one batch with the same LWD (BATCH). Inherits `ProcessBase` from the engine; the time anchor is the LWD (instead of the D0 of onboarding).

---

# 3. Business Meaning

Example: `OFB-2026-031` "Resignation — Nguyễn Văn A", RESIGNATION, LWD 31/12/2026, payment due date 20/01/2027, `RUNNING`.

---

# 4. Identity & Keys

| Key | Rule |
|---|---|
| `ofb_process.id` | bigint identity |
| `ofb_process.code` | Unique, `OFB-YYYY-NNN` |
| `ofb_leaver (employee_id) WHERE status = 'ACTIVE'` | One open case per employee (`CASE_ALREADY_OPEN`) |

---

# 5. Attributes

### `ofb_process`

| Column | Type | Null | Note |
|---|---|---|---|
| `code`, `name` | varchar | No | |
| `type` | varchar(10) | No | `SINGLE` / `BATCH` |
| `reason_code` | varchar(30) | No | 8 values (CaseStatus doc) |
| `template_id`, `template_version_no` | bigint, int | No | Template that generates the steps |
| `last_working_day` | date | No | LWD |
| `payment_due_date` | date | No | = LWD + 14 working days, calculated by the aggregate |
| `status` | varchar(30) | No | `DRAFT`, `RUNNING`, `AWAITING_SETTLEMENT`, `CLOSED`, `CLOSED_WITH_OUTSTANDING`, `CANCELLED` |
| `published_at` | timestamptz | Yes | |
| `closed_outstanding_owner_id`, `closed_note` | bigint, text | Yes | Closed with outstanding items |
| `version` + audit | | No | |

### `ofb_leaver`

| Column | Type | Null | Note |
|---|---|---|---|
| `process_id`, `employee_id` | bigint | No | |
| `resignation_id` | bigint | Yes | Approved request |
| `contract_type` | varchar(20) | No | `INDEFINITE`, `FIXED_12_36`, `UNDER_12_MONTHS`, `PROBATION` |
| `submitted_at` | date | Yes | Date the request / notice was submitted |
| `earliest_lwd` | date | No | BR-OFB-01, 02 |
| `agreed_earlier_by`, `agreed_earlier_at` | bigint, timestamptz | Yes | Agreement on an earlier LWD |
| `manager_id` | bigint | No | |
| `source` | varchar(20) | No | `APPROVED_REQUEST`, `MANAGER_PROPOSAL`, `EXCEL`, `MANUAL` |
| `status` | varchar(20) | No | `ACTIVE`, `REMOVED` |

---

# 6. Attribute Details

## `payment_due_date`

Calculated with `IBusinessCalendar.AddWorkingDays(LWD, 14)`; never entered by hand. Warn when ≤ 3 working days are left (BR-OFB-10).

## `earliest_lwd`

| contract_type | Rule |
|---|---|
| `INDEFINITE` | `submitted_at + 45 days` |
| `FIXED_12_36` | `+ 30 days` |
| `UNDER_12_MONTHS` | `+ 3 working days` |
| `PROBATION` | `= submitted_at` |

Calculated by the domain service `NoticePeriodPolicy`; the numbers of days come from configuration (special industries).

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
| `Publish()` | `DRAFT`, BR-OFB-19 | `RUNNING`, create tickets, `RecoveryPlanned` |
| `ChangeLastWorkingDay(date, agreedEarlier, actor)` | `DRAFT`/`RUNNING`; date ≥ today; every leaver ≥ `earliest_lwd` or has an agreement | Move the due dates of open steps, `payment_due_date`; event `LastWorkingDayChanged(old,new)` |
| `MarkAwaitingSettlement()` | Job sau LWD | `AWAITING_SETTLEMENT` |
| `Close(...)` | BR-OFB-15 | `CLOSED` / `CLOSED_WITH_OUTSTANDING` |

---

# 9. Business Rules & Constraints

BR-OFB-01, 02, 06, 10, 15, 19. Invariant: `payment_due_date` always matches the LWD; the due date of an open step is always = LWD + offset.

---

# 10. Data Integrity

`CHECK (status IN (...))`; FK `ofb_leaver.process_id`; partial unique: one open case per `employee_id`.

---

# 11. Index & Query Requirements

| Index | Purpose |
|---|---|
| `ofb_process (status, last_working_day)` | List, status transition job |
| `ofb_process (payment_due_date) WHERE status IN ('RUNNING','AWAITING_SETTLEMENT')` | Payment warning |
| `ofb_leaver (employee_id) WHERE status='ACTIVE'` | Unique + lookup |

---

# 12. Ownership & Authorization

Only `OFB_HR` writes. The leaver reads through the portal (own data); the manager reads the team tracker.

---

# 13. Audit Fields

Shared columns + `audit_log` for LWD change (old/new), publish, close.

---

# 14–16. Source, Sensitivity, Retention

Source: HRM. The leaving reason is sensitive internal data — only HR and the manager see it. Retained under the personnel record policy (Q-12); never hard-deleted after publishing.

---

# 17. Example Data

```json
{ "id": 31, "code": "OFB-2026-031", "type": "SINGLE", "reasonCode": "RESIGNATION",
  "lastWorkingDay": "2026-12-31", "paymentDueDate": "2027-01-20", "status": "RUNNING",
  "leavers": [{ "id": 77, "name": "Nguyễn Văn A", "contractType": "INDEFINITE", "earliestLwd": "2026-12-25" }] }
```

---

# 18. API References

`createOffboarding`, `getOffboarding`, `updateOffboarding`, `changeLastWorkingDay`, `publishOffboarding`, `closeOffboarding`, `addLeavers`, `updateLeaver` — details: [changeLastWorkingDay](uk-001-sprint-5-spec.api.md).

---

# 19–20. Related

Entity: `ExecutionTicket` ([ENT-TKT-001](../../../onboarding/docs/specs/uk-002-sprint-3-spec.entity.md)), `HandoverItem` ([ENT-OFB-002](uk-002-sprint-6-spec.entity.md)). FF: [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md).

---

# 21. Open Questions

| ID | Question |
|---|---|
| ENT-OFB-001-Q1 | May a BATCH have a different LWD per person? Spec: no — a different LWD means a separate case. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |
