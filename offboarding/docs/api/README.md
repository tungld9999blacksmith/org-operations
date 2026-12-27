# HRM · Offboarding API Documentation

> Design status: TARGET V1
>
> Implementation status: CONTRACT ONLY (no backend yet)

## Overview

This is the API contract for HRM · Offboarding. The contract is defined in `openapi.yaml` and is the source of truth for HTTP paths, methods, request and response bodies, authentication, errors, and role access.

`openapi.yaml` is generated from a compact description (53 operations, 48 paths). Shared operations are not repeated here; see the [Onboarding API](../../../onboarding/docs/api/openapi.yaml):

- Execution tickets: `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeTicket`
- Availability calendar: `listAssigneeAvailability`
- AI: `requestAiSuggestion`, `applyAiSuggestion`

## API scope

- Resignations — resignation requests, earliest LWD, approval, withdrawal
- Cases, Steps, Outcomes — LWD-based cases, steps, assignment, tickets, expected results, checklist, LWD change, closing
- Handover — items, recipient responses, transfer sessions, manager confirmation
- Recovery — asset return, account locking, email forwarding
- Clearance & Settlement — clearance, settlement input, documents
- Exit interview, Tracking, Portal, Library

## Base URLs

- Relative: `/api/v1`
- Local: `http://localhost:5000/api/v1`
- Production URL: not defined yet

## Authentication

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Company SSO token. After the LWD the leaver’s account is locked; how the leaver accesses `getMyOffboarding` after the LWD (temporary account by personal email) is OPEN (NFR-SEC-06). There are no public operations.

## Content types

- `application/json` — normal request/response
- `application/problem+json` — error responses
- `multipart/form-data` — signed copy (`recordDocumentSigned`)

## Dates, times, money and time status

- Dates `YYYY-MM-DD`; date-times ISO 8601 UTC.
- `lastWorkingDay` is the anchor of every due date; `lwdOffset` is the number of working days relative to the LWD.
- `paymentDueDate` = LWD + 14 working days (BR-OFB-10), read-only.
- Amounts are integers in VND.
- `dueAt`, `timeStatus` is read-only and calculated by the backend (BR-OFB-17). For `LEAVER`, an overdue task of another party has `displayLabel = "Behind schedule"`.

## Pagination

- `page` is one-based; default `1`.
- `pageSize` defaults to `20`; maximum `100`.
- Paginated responses contain `items` and `meta` (`page`, `pageSize`, `totalItems`, `totalPages`).

## Roles and authorization

- `OFB_HR` — HR / HRBP
- `LEAVER` — Leaver
- `LINE_MANAGER` — Direct manager
- `APPROVER` — Department head / Director
- `HANDOVER_RECEIVER` — Handover recipient
- `CB_STAFF` — C&B
- `SUPPORT_STAFF` — IT, Administration, Security, Accounting, L&D
- `SUPPORT_LEAD` — Department lead

`x-roles`, `x-scope` as in Onboarding; plus `step` (the approver of the current step) and `per role` (the response goes through the Privacy Filter). An object outside the scope returns `404`.

## Privacy policy

**Status:** ACCEPTED

- Debts, settlement input: only `CB_STAFF`, `OFB_HR`; `LEAVER` sees their own part after C&B locks the sheet.
- Exit interview: `LEAVER` writes their own; `OFB_HR` sees only the summary report, groups of < 5 are merged; `LINE_MANAGER` has no access (BR-OFB-16).
- The channel `INTERNAL` and messages with `privacy_tag` are not returned to `LEAVER`, `HANDOVER_RECEIVER`.

## Errors

Errors use RFC 7807-compatible Problem Details (`application/problem+json`).

Primary `errorCode` values:

- `AUTH_INVALID_CREDENTIALS`
- `ACCESS_DENIED` (including approving one’s own request, BR-OFB-03)
- `VALIDATION_FAILED`
- `RESOURCE_NOT_FOUND`
- `BUSINESS_CONFLICT`
- `INTERNAL_SERVER_ERROR`
- `NOTICE_PERIOD_NOT_MET` (422, BR-OFB-01) · `CASE_ALREADY_OPEN` (409)
- `PUBLISH_VALIDATION_FAILED` (422, BR-OFB-19) · `CLOSE_CONDITIONS_NOT_MET` (422, BR-OFB-15)
- `HANDOVER_ITEMS_OPEN` (422) · `CLEARANCE_INCOMPLETE` (422, BR-OFB-08)
- `ASSIGNEE_BUSY` (409)

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Notice period not met",
  "status": 422,
  "errorCode": "NOTICE_PERIOD_NOT_MET",
  "detail": "The earliest LWD is 15/01/2027 (indefinite-term contract, 45 days of notice)",
  "traceId": "00-7a1c-02",
  "violations": [{ "rule": "BR-OFB-01", "target": "desiredLwd", "message": "An agreement with the company is needed" }]
}
```

## Sample cURL: earliest LWD

```bash
curl "http://localhost:5000/api/v1/resignations/earliest-lwd?employeeId=1043&desiredDate=2026-12-15" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Sample cURL: change LWD

```bash
curl -X POST http://localhost:5000/api/v1/offboarding/cases/2612001/lwd \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"lastWorkingDay":"2026-12-20","version":7}'
```

## Sample cURL: submit clearance with outstanding amount

```bash
curl -X POST http://localhost:5000/api/v1/offboarding/clearances/88 \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"result":"OUTSTANDING","amount":3000000,"basis":"Advance TU-1123 not repaid","evidenceFileId":5521}'
```

## View and validate

```bash
npx @redocly/cli lint docs/api/openapi.yaml
npx @redocly/cli bundle docs/api/openapi.yaml
```

## Pending decisions affecting the contract

**Status:** OPEN

- D-OFB-01: `createResignationRequest` may receive `initiatedBy=MANAGER`.
- D-OFB-03: `recordDocumentSigned` requires the signed copy file.
- D-OFB-04: remove `details`, `link` from `HandoverItemWrite`.
- D-OFB-05: `sendSettlementInput` calls the Payroll API instead of exporting a file; adds the leave policy form.
- D-OFB-06: `recordAssetReturn` requires evidence from both parties.

## Implementation status

Contract-only. Checked internally: every `$ref` resolves, `operationId` are unique (also across Onboarding), path parameters match.
