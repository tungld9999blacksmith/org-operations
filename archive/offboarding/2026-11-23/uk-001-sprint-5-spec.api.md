# API Technical Specification — `changeLastWorkingDay`

> [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md) · [ENT-OFB-001](uk-001-sprint-5-spec.entity.md) · [Sequence](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md)

## 1. Overview

| Item | Value |
|---|---|
| Name | `changeLastWorkingDay` — Change LWD |
| Endpoint | `POST /api/v1/offboarding/cases/{caseId}/lwd` |
| Purpose | Change the LWD and recalculate every open due date, the account lock time, and the payment due date |
| Scope | Case `DRAFT`, `RUNNING` |

---

# 2. Authentication & Authorization

Bearer JWT. Role `OFB_HR`; the case must belong to a subsidiary within the caller’s scope; out of scope → `404`.

---

# 3. Request

### Headers

`Authorization`, `Content-Type: application/json`, `Idempotency-Key` (recommended).

### Path

`caseId` int64.

### Body (`LwdChange`)

| Field | Type | Required | Rule |
|---|---|---|---|
| `lastWorkingDay` | date | Yes | ≥ today (Vietnam time, server) |
| `agreedEarlier` | boolean | No (false) | True = an LWD earlier than the notice period has been agreed |
| `version` | integer | No (recommended) | Version of the case the client is viewing; checked for mismatch when present |

---

# 4. Request Validation

| Layer | Rule | Error |
|---|---|---|
| Validator | `lastWorkingDay` present, format, ≥ today | `400 VALIDATION_FAILED` |
| Domain | Case `AWAITING_SETTLEMENT` onwards or `CANCELLED` | `409 BUSINESS_CONFLICT` |
| Domain | `version` mismatch | `409 BUSINESS_CONFLICT` |
| Domain | A leaver has `lastWorkingDay < earliest_lwd` and `agreedEarlier = false` | `422 NOTICE_PERIOD_NOT_MET` + `violations[]` (`target: leaver:{id}`) |
| Domain | Same as the current date | `200`, nothing changes (no-op) |

---

# 5. Internal Processing

```mermaid
sequenceDiagram
    participant C as CasesEndpoints
    participant H as ChangeLastWorkingDayHandler
    participant R as IOffboardingRepository
    participant P as NoticePeriodPolicy
    participant Cal as IBusinessCalendar
    participant T as ITicketService
    participant A as IAvailabilityService
    participant DB as HrmDbContext
    C->>H: ChangeLastWorkingDayCommand
    H->>R: GetWithLeaversAndSteps(caseId)
    H->>P: Check(leavers, newLwd, agreedEarlier)
    H->>Cal: AddWorkingDays(newLwd, 14)
    H->>H: process.ChangeLastWorkingDay(...)
    H->>T: Reschedule(open tickets of the case)
    H->>A: FindBusy(assignees, new time slot)
    H->>DB: SaveChanges + outbox LastWorkingDayChanged
    H-->>C: LwdChangeResult
```

## Steps

1. **Authorize** — pipeline + subsidiary scope.
2. **Load** — case, leavers, steps, preparation tasks (tracking), `version`.
3. **Notice period** — `NoticePeriodPolicy` compare for each leaver; write `agreed_earlier_by/at` if `agreedEarlier`.
4. **Recalculate** — for every step/task/outcome `completed_at IS NULL`: `due_at = new LWD + offset` (keep the time of day); `payment_due_date` new; `ofb_access_revocation.scheduled_at` not yet `done_at` = end of the new LWD (configured time) — or immediately when the reason is immediate leaving.
5. **Tickets** — `ITicketService.Reschedule` update `due_at` open tickets; history `RESCHEDULED`.
6. **Busy check** — an assignee has a busy slot that overlaps the new time slot → `busyAssignees[]` (does not block).
7. **Persist** — one transaction; outbox: notify IT, the manager, the leaver, and affected assignees.
8. **Respond** — `200 LwdChangeResult`.

---

# 6. Database / Entity Interaction

| Table | Access |
|---|---|
| `ofb_process` | Update `last_working_day`, `payment_due_date`, `version` |
| `ofb_leaver` | Read; update `agreed_earlier_*` |
| `ofb_step`, `ofb_prep_task`, `ofb_outcome` | Update `due_at` not finished |
| `ofb_access_revocation` | Update `scheduled_at` not finished |
| `tkt_ticket`, `tkt_ticket_history` | Update `due_at`, insert history |
| `audit_log`, `outbox_message` | Insert |

```sql
UPDATE hrm.ofb_process
SET last_working_day=@lwd, payment_due_date=@pay, version=version+1, updated_at=now(), updated_by=@actor
WHERE id=@id AND version=@version AND status IN ('DRAFT','RUNNING');
```

Read Committed transaction; 0 rows updated → `409`.

---

# 7. Business Logic

| Rule | Source |
|---|---|
| Earliest LWD by contract; no notice needed during probation | BR-OFB-01, 02 |
| Lock access by the end of the LWD at the latest | BR-OFB-06 |
| Payment due date LWD + 14 working days | BR-OFB-10 |
| Time status recalculated on the server | BR-OFB-17 |

Finished tasks keep their due date (the history does not change).

---

# 8. Error Handling

| Case | HTTP | errorCode |
|---|---|---|
| Body sai | 400 | `VALIDATION_FAILED` |
| Not signed in | 401 | `AUTH_INVALID_CREDENTIALS` |
| Not `OFB_HR` | 403 | `ACCESS_DENIED` |
| Out of scope / does not exist | 404 | `RESOURCE_NOT_FOUND` |
| Wrong status / version | 409 | `BUSINESS_CONFLICT` |
| Notice period violated | 422 | `NOTICE_PERIOD_NOT_MET` |

---

# 9–11. Response

`200` — `LwdChangeResult { case: CaseDetail, busyAssignees: [{ stepId, name }] }`. `case.paymentDueDate`, `steps[].dueAt`, `timeStatus` recalculated.

---

# 12. Error Response Example

```json
{ "status": 422, "errorCode": "NOTICE_PERIOD_NOT_MET", "title": "Notice period not met",
  "violations": [{ "code": "NOTICE_PERIOD_NOT_MET", "target": "leaver:77",
    "message": "Nguyễn Văn A: earliest LWD 25/12/2026 (indefinite-term contract)" }] }
```

---

# 13. Idempotency

Same `Idempotency-Key` within 24 h → returns the previous result. Without a key: a repeated call with the same date is a no-op.

---

# 14. Concurrency

`version` on `ofb_process`; an LWD change concurrent with a step update → one side `409`, the client reloads.

---

# 15. External Dependencies

No synchronous calls; email/Teams go through the outbox.

---

# 16. Observability

Log `LastWorkingDayChanged {caseId, oldLwd, newLwd, rescheduledCount, busyCount}`; metric `hrm_ofb_lwd_changed_total`.

---

# 17. Performance

P95 ≤ 800 ms for a BATCH case with 20 people, ≤ 200 tasks.

---

# 18. Retry & Timeout

Timeout 30 s; the client does not retry automatically.

---

# 19. Versioning

`/api/v1`.

---

# 20–21. Examples

```http
POST /api/v1/offboarding/cases/31/lwd
Content-Type: application/json

{ "lastWorkingDay": "2026-12-27", "agreedEarlier": false, "version": 7 }
```

```json
{ "case": { "id": 31, "lastWorkingDay": "2026-12-27", "paymentDueDate": "2027-01-15", "status": "RUNNING", "version": 8 },
  "busyAssignees": [{ "stepId": 905, "name": "Phạm Minh Khoa" }] }
```

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 23. Open Questions

| ID | Question |
|---|---|
| API-OFB-LWD-Q1 | Khi `agreedEarlier = true` need the agreement minutes attached? Proposal: Sprint 8 together with documents (D-OFB-03). |

---

# 24. References

[openapi.yaml](../api/openapi.yaml) · [AC-UC-OFB-15](../06-acceptance-criteria.md) · [business-rules](../requirements/business-rules.md)
