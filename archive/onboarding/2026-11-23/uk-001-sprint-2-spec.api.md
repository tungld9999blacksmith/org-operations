# API Technical Specification — `publishProcess`

Feature: [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) · Entity: [ENT-ONB-001](uk-001-sprint-2-spec.entity.md) · Contract: [openapi.yaml](../api/openapi.yaml) (`operationId: publishProcess`) · Sprint 2

## 1. Overview

### 1.1 API Name

Publish an onboarding process.

### 1.2 Purpose

Checks the publish conditions (BR-ONB-16), moves the process `DRAFT → RUNNING`, opens one case per new hire (BR-ONB-01), calculates the due date of every task (BR-ONB-20), and sends the remaining tickets with the per-person value table (BR-ONB-18).

### 1.3 Endpoint

```http
POST /api/v1/onboarding/processes/{processId}/publish
```

### 1.4 HTTP Method

| Property       | Value                   |
| -------------- | ----------------------- |
| Method         | `POST`                  |
| Endpoint       | `/api/v1/onboarding/processes/{processId}/publish` |
| Authentication | Required (Bearer JWT, ADR-016) |
| Authorization  | Required (`ONB_HR`)     |

### 1.5 Scope

- In scope: checks, status change, opening cases, calculating due dates, creating the remaining tickets, writing the audit, queuing notifications in the outbox.
- Out of scope: sending the actual emails (outbox job), accepting tickets (Sprint 3).

---

# 2. Authentication & Authorization

## 2.1 Authentication

- Header `Authorization: Bearer <access_token>` issued by the IdP (OIDC); missing or expired → `401 AUTH_INVALID_CREDENTIALS`.

## 2.2 Allowed Roles

| Role              | Access    |
| ----------------- | --------- |
| `ONB_HR`          | ✅ Allowed |
| `ONB_HR_ADMIN`    | ❌ Denied (403) |
| Other roles       | ❌ Denied (403) |
| Anonymous         | ❌ Denied (401) |

## 2.3 Authorization Rules

- `AuthorizationBehavior` reads `x-roles: [ONB_HR]` (attached with `[RequireRoles(Role.OnbHr)]` on the command).
- A process outside the caller’s data scope (a different legal entity when there are several — Q-20) returns `404 RESOURCE_NOT_FOUND`.

---

# 3. Request

## 3.1 Request Overview

No body. `processId` trong path.

### Request Headers

| Field           | Type     | Required | Description          |
| --------------- | -------- | -------: | -------------------- |
| `Authorization` | `string` |      Yes | Bearer access token  |
| `Idempotency-Key` | `string` | No | UUID; recommended when the client retries automatically (section 13) |

### Path Parameters

| Field | Type | Required | Description | Constraints |
|---|---|---:|---|---|
| `processId` | `int64` | Yes | Id process | > 0 |

## 3.2 Request Fields

None.

## 3.3 Field Technical Specification

### `processId`

| Property   | Value     |
| ---------- | --------- |
| Type       | `integer` (`int64`) |
| Required   | Yes       |
| Nullable   | No        |
| Format     | Positive integer |
| Default    | None      |

---

# 4. Request Validation

| Validation        | Rule                        | Error             |
| ----------------- | --------------------------- | ----------------- |
| Valid path | `processId` is a positive integer | `400 VALIDATION_FAILED` |
| Exists | The process exists, is not soft-deleted, and is in scope | `404 RESOURCE_NOT_FOUND` |
| Status | `status = DRAFT` | `409 BUSINESS_CONFLICT` |
| New hires | ≥ 1 person `ACTIVE` with full name, job title, department | `422 PUBLISH_VALIDATION_FAILED` (BR-ONB-16) |
| Location | Every step not deleted has `location` (except step "New hire profiles") | `422 PUBLISH_VALIDATION_FAILED` |
| Declined steps | No step is `owner_status = DECLINED` | `422 PUBLISH_VALIDATION_FAILED` |
| Open cases | Nobody has `onb_case` open in another process | `409 CASE_ALREADY_OPEN` (BR-ONB-01) |

---

# 5. Internal Processing

## 5.1 Processing Flow

```mermaid
flowchart TD
    A[Request] --> B[AuthorizationBehavior: ONB_HR]
    B --> C[ValidationBehavior: processId]
    C --> D[TransactionBehavior: BEGIN]
    D --> E[Load aggregate FOR UPDATE]
    E --> F{DRAFT?}
    F -->|No| X1[409]
    F -->|Yes| G[PublishChecker BR-ONB-16]
    G -->|Violation| X2[422 + violations]
    G -->|OK| H{Case open in another process?}
    H -->|Yes| X3[409 CASE_ALREADY_OPEN]
    H -->|No| I[Publish: RUNNING, publishedAt, calculate dueAt]
    I --> J[Open an OnboardingCase for each person]
    J --> K[ITicketGateway: remaining tickets + per-person table]
    K --> L[SaveChanges: audit, outbox]
    L --> M[COMMIT]
    M --> N[200 ProcessDetail]
```

## 5.2 Processing Steps

### Step 1 — Authenticate & authorize

Valid JWT; `ICurrentActor` has the role `ONB_HR`.

### Step 2 — Load aggregate

`IOnboardingProcessRepository.GetForUpdateAsync(processId)` loads the process, people, steps, outcomes, variants, preparation tasks; `SELECT … FOR UPDATE` on `onb_process` to block concurrent publishing.

### Step 3 — Check rules

`OnboardingProcess.Publish(PublishChecker, IClock)` collects every BR-ONB-16 violation at once (does not stop at the first error). Queries `HasOpenCaseAsync` for each email.

### Step 4 — Change state & due dates

`status = RUNNING`, `published_at = now`; `RecalculateDueDates` for every open step, outcome, and preparation task.

### Step 5 — Open cases

`OnboardingCase.Open(person)` for each person `ACTIVE`: `status = PREPARING`.

### Step 6 — Create remaining tickets

For each step with an assignee (`owner_mode` not null), without `ticket_id`, not yet `DECLINED`: `ITicketGateway.CreateForStepAsync` with the title and description from the ticket template, `acceptDueAt` (17:00 on the next working day, BR-ONB-17), `dueAt` of the step, the per-person value table if `has_variants`. Ghi `ticket_id`, `owner_status = PENDING` (person) / `SENT` (department).

### Step 7 — Persist

`SaveChanges`: `AuditInterceptor` ghi `PROCESS_PUBLISHED`, `CASE_CREATED` × n, `TICKET_CREATED` × m; outbox `ProcessPublished` to notify the back office and send the new hire portal invitations.

### Step 8 — Respond

Read again `ProcessDetail` qua `IOnboardingReadDb` (after commit) with `timeStatus`.

---

# 6. Database / Entity Interaction

## 6.1 Entities Used

| Entity | Table | Access |
|---|---|---|
| `OnboardingProcess` | `onb_process` | Read + Update |
| `ProcessPerson` | `onb_process_person` | Read |
| `ProcessStep`, `Outcome`, `StepVariant`, `PrepTask` | `onb_step`, `onb_outcome`, `onb_step_variant`, `onb_prep_task` | Read + Update `due_at`, `ticket_id`, `owner_status` |
| `OnboardingCase` | `onb_case` | Insert; Read (check for open cases) |
| `ExecutionTicket` | `tkt_ticket` | Insert (qua `ITicketGateway`) |
| Audit, outbox | `shared_audit_log`, `shared_outbox` | Insert |

## 6.2 Read Data

### `onb_case` (BR-ONB-01 check)

```sql
SELECT 1 FROM hrm.onb_case c
JOIN hrm.onb_process_person p ON p.id = c.process_person_id
WHERE lower(p.email) = lower(@email) AND c.status NOT IN ('CLOSED','CANCELLED')
  AND p.process_id <> @processId
LIMIT 1;
```

## 6.3 Write Data

### Update `onb_process`

`status = 'RUNNING'`, `published_at = now()`, `version = version + 1`, `updated_by`, `updated_at` — `WHERE id = @id AND version = @expectedVersion`.

### Insert `onb_case`

One row / person `ACTIVE`: `process_person_id`, `status = 'PREPARING'`.

## 6.4 Database Transaction

One transaction (`TransactionBehavior`, Read Committed + `FOR UPDATE` on the process). No external HTTP calls inside the transaction; emails go through the outbox after commit. An error in any step → full rollback (there is never a process `RUNNING` without its cases).

---

# 7. Business Logic

### Rule 1 — Publish conditions (BR-ONB-16)

Collects every violation; each violation has a `rule`, `target` (`person:{id}` / `step:{id}`), `message` in English.

### Rule 2 — One open case (BR-ONB-01)

Compared by email (case-insensitive). An open case in another process → 409, no new case is opened.

### Rule 3 — Tickets with the per-person table (BR-ONB-18)

Steps `has_variants` sends a ticket with the table `{ name, jobTitle, value }` for each person; a person without a value uses the template default.

---

# 8. Error Handling

## 8.1 Error Response Standard

`application/problem+json` theo [api/README](../api/README.md#errors): `type`, `title`, `status`, `errorCode`, `detail`, `traceId`; 422 adds `violations[]`.

## 8.2 Error Cases

| Case | HTTP | `errorCode` |
|---|---|---|
| Token missing / invalid | 401 | `AUTH_INVALID_CREDENTIALS` |
| Not `ONB_HR` | 403 | `ACCESS_DENIED` |
| Process does not exist / out of scope | 404 | `RESOURCE_NOT_FOUND` |
| Not in `DRAFT`; concurrent publishing | 409 | `BUSINESS_CONFLICT` |
| The person already has an open case | 409 | `CASE_ALREADY_OPEN` |
| BR-ONB-16 violated | 422 | `PUBLISH_VALIDATION_FAILED` |
| Unexpected error | 500 | `INTERNAL_SERVER_ERROR` |

---

# 9. HTTP Status Codes

| Status | Meaning |
|---|---|
| `200` | Published, returns `ProcessDetail` |
| `401`, `403`, `404`, `409`, `422`, `500` | As in section 8 |

---

# 10. Response

## 10.1 Success Response

### HTTP Status

`200 OK`

### Response Body

Schema `ProcessDetail` (= `ProcessSummary` + `people`, `steps`, `prepTasks`, `version`).

---

# 11. Response Fields

| Field | Type | Description |
|---|---|---|
| `id`, `code`, `name`, `type`, `startDate` | | As on creation |
| `status` | `ProcessStatus` | `RUNNING` |
| `peopleCount`, `stepCount` | `int` | |
| `acceptedTickets`, `totalTickets` | `int` | After publishing, `acceptedTickets` usually equals the number of steps HR owns |
| `overdueSteps` | `int` | Usually 0 |
| `steps[].ownerStatus` | `OwnerStatus` | `PENDING` / `SENT` / `ACCEPTED` |
| `steps[].dueAt`, `steps[].timeStatus` | `TimeInfo` | Calculated on read |
| `version` | `int` | Used for the next edit |

## 11.1 Response Field Details

### `status`

`RUNNING` on success. The client changes the button "Publish" | Notifications, email | Write the outbox in the transaction; send after commit | Confirmed | "Update the".

---

# 12. Error Response Examples

## 12.1 Business rule

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process cannot be published",
  "status": 422,
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "detail": "2 errors to fix before publishing",
  "traceId": "00-4bf92f35-01",
  "violations": [
    { "rule": "BR-ONB-16", "target": "step:812", "message": "Step \"Receive equipment\" has no location" },
    { "rule": "BR-ONB-16", "target": "step:815", "message": "Step \"Sign the contract\" is declined" }
  ]
}
```

## 12.2 Unauthorized

`401` · `AUTH_INVALID_CREDENTIALS`.

## 12.3 Forbidden

`403` · `ACCESS_DENIED` · detail "Only HR Onboarding can publish a process".

## 12.4 Conflict

```json
{ "type": "https://hrm.example/problems/conflict", "title": "Case already open", "status": 409,
  "errorCode": "CASE_ALREADY_OPEN", "detail": "Phạm Thu Trang has an open case in PRC-2611-014", "traceId": "00-9c1d-03" }
```

---

# 13. Idempotency

- A repeated call when the process is already `RUNNING` returns `409 BUSINESS_CONFLICT`, creates no new cases or tickets — safe to repeat.
- If there is an `Idempotency-Key` and the previous call succeeded (kept 24 hours in Redis), returns `200` again with the same body instead of 409.

---

# 14. Concurrency / Race Condition

- `SELECT … FOR UPDATE` on `onb_process` + checks `version` on update: of two concurrent publish requests only one succeeds, the other receives 409.
- The BR-ONB-01 check and the insert into `onb_case` run in the same transaction; a partial unique index on `onb_case(process_person_id)` prevents duplicates when two processes publish the same person.

---

# 15. External Dependencies

| Dependency | Usage | Failure |
|---|---|---|
| `ITicketGateway` (M3, same DB) | Create tickets | Error → rollback, 500 |
| Outbox → Email/Teams | Notify after commit | Does not affect the response; the job retries |

---

# 16. Observability

## Logging

- Information: `ProcessPublished {ProcessId} {PeopleCount} {TicketCount} {ElapsedMs}`.
- Warning: `PublishRejected {ProcessId} {ViolationCount}`.
- Do not log emails or full names.

## Metrics

- `hrm_onboarding_publish_duration_ms` (histogram), `hrm_onboarding_publish_total{result}`.

---

# 17. Performance Requirements

- ≤ 5 s for 10 people, 12 steps (NFR-PERF-03); practical target < 1 s.
- Load the aggregate with `AsSplitQuery`; insert tickets in a batch in the same `SaveChanges`.

---

# 18. Retry & Timeout

## Timeout

Request timeout 30 s in Kestrel; DB command timeout 15 s.

## Retry

No automatic retry on the server. The client retries only on network errors, with `Idempotency-Key`.

---

# 19. Versioning

`/api/v1`. A breaking change (a required field changes) → `/api/v2`; adding an optional field does not change the version.

---

# 20. Example Request

```bash
curl -X POST "http://localhost:5000/api/v1/onboarding/processes/1201/publish" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Idempotency-Key: 6f1c2a8e-5b7d-4e1f-9a0b-3c2d1e0f9a8b"
```

---

# 21. Example Success Response

```json
{
  "id": 1201, "code": "PRC-2612-001", "name": "Batch 01/12/2026 · Technology Division", "type": "BATCH",
  "startDate": "2026-12-01", "status": "RUNNING", "peopleCount": 3, "stepCount": 11,
  "acceptedTickets": 2, "totalTickets": 10, "overdueSteps": 0, "updatedAt": "2026-11-22T09:15:04Z",
  "people": [{ "id": 501, "fullName": "Nguyễn Hoàng Nam", "jobTitle": "Software engineer" }],
  "steps": [{ "id": 812, "title": "Receive devices, change the first-time password", "phase": "DAY1", "dayOffset": 0,
              "startTime": "11:00", "endTime": "11:30", "ownerStatus": "SENT",
              "dueAt": "2026-12-01T04:30:00Z", "timeStatus": "ON_TRACK" }],
  "prepTasks": [],
  "version": 5
}
```

---

# 22. Example Error Response

See section 12.1.

---

# 23. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |

---

# 24. Open Questions

| ID | Question |
|---|---|
| API-ONB-001-Q1 | Allow publishing when D0 falls on a non-working day? Currently allowed, with a warning in the UI only (FF-ONB-001-Q1). |
| API-ONB-001-Q2 | A dedicated error code for publishing a process that is already running, instead of `BUSINESS_CONFLICT`? Currently uses the shared code per api/README. |

---

# 25. References

[AC-UC-ONB-13](../06-acceptance-criteria.md) · [BR-ONB-01, 16, 18, 20](../requirements/business-rules.md) · [UML sequence 1](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md)
