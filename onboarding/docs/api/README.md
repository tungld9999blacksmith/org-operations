# HRM · Onboarding API Documentation

> Design status: TARGET V1
>
> Implementation status: IMPLEMENTED in the backend (`src/Modules/Onboarding`, `src/Modules/TicketManagement`, `src/Modules/Notifications`, `src/Modules/Organization`) with the limits listed in [Implementation status](#implementation-status). The frontend is not connected to the new operations.

## Overview

This is the API contract for HRM · Onboarding. The contract is defined in `openapi.yaml` and is the source of truth for HTTP paths, methods, request and response bodies, authentication, errors, and role access.

The contract has 67 operations. After a change, regenerate [permissions.md](../permissions.md) with `tools/docs/gen-permissions.mjs`.

## API scope

- Templates — onboarding templates
- Processes, Steps — processes, new hires, steps, values per person, publishing, change of D0
- Assignment, Outcomes, Preparation — assignment, availability, custom tickets, expected results, preparation checklist
- Execution tickets — the part of the M3 ticket platform that Onboarding uses
- Tracking — tracking board, cases, time status, shared tracking channel, closing a case
- Documents review, Portal — documents, OCR, verification; new hire portal
- Mail, Library, Integration, AI
- Organization, Notifications — departments and in-app notifications the screens need

## Base URLs

- Relative: `/api/v1`
- Local: `http://localhost:5000/api/v1`
- Production URL: not defined yet

## Authentication

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Employees get a token from the company SSO (OIDC). New hires use a temporary portal account; the token has only the role `NEW_HIRE` and one `caseId`and is valid until the official account exists or the case is cancelled (NFR-SEC-04). There are no public operations. Token lifetime and refresh follow the SSO configuration.

## Content types

- `application/json` — normal request/response
- `application/problem+json` — error responses
- `multipart/form-data` — uploading documents, importing the list of new hires, imported documents

## Dates, times and time status

- Dates use `YYYY-MM-DD`; date-times use ISO 8601 UTC; the client shows them in `Asia/Ho_Chi_Minh`.
- Every step, expected result, preparation task, and ticket returns `dueAt` and `timeStatus` (`ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE`). Both fields are **read-only** and calculated by the backend (ADR-006, BR-ONB-20). Filter with `?timeStatus=OVERDUE`.
- `dayOffset` is the number of working days relative to D0, by the working calendar of the company.

## Pagination

- `page` is one-based; default `1`.
- `pageSize` defaults to `20`; maximum `100`.
- Paginated responses contain `items` and `meta` (`page`, `pageSize`, `totalItems`, `totalPages`).

## Roles and authorization

- `ONB_HR` — HR Onboarding
- `ONB_HR_ADMIN` — HR Admin
- `NEW_HIRE` — New hire
- `LINE_MANAGER` — Direct manager
- `BUDDY` — Buddy
- `SUPPORT_STAFF` — IT, Administration, Security, C&B, L&D
- `SUPPORT_LEAD` — Department lead

`x-roles` lists the roles that may call the operation. `x-scope` states the data scope: `own` (own data), `team`, `mentee`, `assigned` (assigned), `dept`, `all`. An object outside the scope returns `404` so that its existence is not revealed.

## Errors

Errors use RFC 7807-compatible Problem Details (`application/problem+json`).

Primary `errorCode` values:

- `AUTH_INVALID_CREDENTIALS`
- `ACCESS_DENIED`
- `VALIDATION_FAILED`
- `RESOURCE_NOT_FOUND`
- `BUSINESS_CONFLICT`
- `INTERNAL_SERVER_ERROR`
- `PUBLISH_VALIDATION_FAILED` (422, BR-ONB-16) · `CASE_ALREADY_OPEN` (BR-ONB-01)
- `ASSIGNEE_BUSY` (409) · `TICKET_ALREADY_CLOSED` (409)
- `ASSET_CODE_REQUIRED`, `OUTCOMES_OPEN` (422, BR-ONB-05)
- `CONSENT_REQUIRED` (409, BR-DOC-01) · `UNRESOLVED_FLAGS` (422, BR-DOC-04)
- `MISSING_FIRST_DAY_INFO` (422) · `CLOSE_CONDITIONS_NOT_MET` (422, BR-ONB-14)

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process cannot be published",
  "status": 422,
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "detail": "2 errors must be fixed before publishing",
  "traceId": "00-4bf92f35-01",
  "violations": [
    { "rule": "BR-ONB-16", "target": "step:812", "message": "The step has no location" },
    { "rule": "BR-ONB-16", "target": "step:815", "message": "The step is declined" }
  ]
}
```

## Sample cURL: list processes with overdue steps

```bash
curl "http://localhost:5000/api/v1/onboarding/processes?status=RUNNING&timeStatus=OVERDUE&page=1&pageSize=20" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Sample cURL: create a batch process

```bash
curl -X POST http://localhost:5000/api/v1/onboarding/processes \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"type":"BATCH","name":"Batch 01/12/2026 · Technology Division","startDate":"2026-12-01","templateId":12,
       "people":[{"fullName":"Nguyễn Hoàng Nam","jobTitle":"Software Engineer","departmentId":31,"source":"MANUAL"}]}'
```

## Sample cURL: decline an execution ticket

```bash
curl -X POST http://localhost:5000/api/v1/tickets/execution/4097/decline \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"reason":"On leave on 01/12/2026"}'
```

## View and validate

```bash
npx @redocly/cli lint docs/api/openapi.yaml
npx @redocly/cli bundle docs/api/openapi.yaml
```

## AI policy

**Status:** ACCEPTED

- `requestAiSuggestion` only creates suggestions `PENDING`; it does not change business data.
- `applyAiSuggestion` writes data through the owning component with the permissions of the caller; it writes the AI log and the audit.
- AI content in tickets and emails carries `aiGenerated=true` and enters Exported when the user creates or sends it (BR-ONB-19).

## Assignment policy

**Status:** ACCEPTED (source of availability OPEN — Q-28)

- `assignStep` for a busy person returns `409 ASSIGNEE_BUSY` unless `confirmBusy=true`.
- The default acceptance deadline is 17:00 on the next working day; when it passes, a reminder is sent, then HR is informed (BR-ONB-17).

## Implementation status

All 67 operations exist in the backend. The paths, query parameters, and body fields of the contract were compared with the OpenAPI document of the running API on 2026-12-27.

Limits:

- **OCR is a fake adapter in Development and switched off elsewhere.** See [ocr-integration.md](../../../technical-notebook/backend/guide/ocr-integration.md).
- AI operations return `500` until `Ai:Enabled` and a model are configured.
- `ProcessUpdate.notes` and the `note` of `importProcessPeople` are accepted but not stored.
- `submitDocuments` returns `400 VALIDATION_FAILED` for missing documents, because no error code exists for the `422` (API-ONB-004-Q4).
- `sendMail` does not stop a second letter (API-ONB-003-Q1).
- Departments and employees come from demo data until the organization source is connected.

Redocly lint does not run in CI yet.
