# 8. Cross-cutting Concepts

## 8.1 Authentication

Employees sign in with the company SSO (OIDC). New hires use a temporary account tied to one case; it ends when the official account exists or the case is cancelled (NFR-SEC-04). The API accepts Bearer tokens.

## 8.2 Authorization

Roles (`ONB_HR`, `ONB_HR_ADMIN`, `NEW_HIRE`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`) are combined with the data scope Own / Team / Dept / All / Assigned and checked in the backend for every operation (`x-roles`, `x-scope` in OpenAPI). A case outside the scope returns `404`. AI runs with the permissions of the user (NFR-AI-06).

## 8.3 Validation

Two levels: format in the HTTP API (`400`), business rules in the component (`409` for status conflicts, `422` for rule violations with a list of errors).

## 8.4 Error Handling

| Situation | Handling |
| --------- | -------- |
| Unauthenticated | 401 |
| Forbidden | 403 |
| Invalid input | 400 |
| Not found / out of scope | 404 |
| Conflict | 409 |
| Business rule violation | 422 with `errors[]` |
| Unexpected | 500 with trace ID |

## 8.5 Logging vs Audit

The technical log (without personal data) serves operations. The business audit log is append-only: who, role, action, object, before/after (masked), time; it supports Inspection (NFR-AUD-01, BR-COM-03).

## 8.6 Database Transactions

One use case is one transaction (ADR-029). Publishing a process (cases + tickets + status), completing an equipment ticket (ticket + Asset ledger), and changing D0 (every `dueAt`) are examples; cross-module cases run in the same transaction. Notifications and files are sent through an outbox written in the same transaction (ADR-026).

## 8.7 Soft Delete

Processes, cases, tickets, and documents are never hard-deleted; use a status (`CANCELLED`) and `deleted_at` for draft data. Deletion by retention period is a separate job (NFR-PDP-02).

## 8.8 Working calendar and time status

One working calendar (holidays, working hours) is configured per company. `dueAt` is calculated when steps are created and when D0 changes; `timeStatus` is calculated on read: `OVERDUE` when not done and past `dueAt`; `DUE_SOON` by the configured threshold; `DONE_ON_TIME` / `DONE_LATE` theo `completedAt`. Roll-up: a step is overdue if one of its results is overdue; a process counts its overdue steps (BR-ONB-20).

## 8.9 Time / Timezone

Stored in UTC; business time is `Asia/Ho_Chi_Minh`; the time of a step is the local time of the location. Displayed as `dd/mm/yyyy`, 24h.

## 8.10 Security

Files are encrypted at rest and with TLS in transit; download URLs are signed and short-lived; every view of a document photo is logged; links in letters contain no personal data.

## 8.11 File Handling

Accepts PDF, JPG, PNG ≤ 10 MB; scanned for viruses before storage; named by internal ID; document photos are not sent outside, except for OCR through the gateway.

## 8.12 Data Integrity

One open case per person (unique constraint); optimistic concurrency (`version`) on processes, steps, and results; the original and final OCR values are stored (BR-DOC-11).

## 8.13 AI

Every AI call goes through the AI Gateway: masks data, logs model/version/masked input/output; stores the suggestion with status `PENDING → APPLIED | DISMISSED`; only `applyAiSuggestion` writes business data (BR-COM-02).

## 8.14 Outbox

Side work tied to a business change (email, notifications, files, synchronization to other systems) goes through `shared_outbox_message` written in the same transaction as the data (ADR-026). The dispatcher is a `BackgroundService` that claims with `SKIP LOCKED` and a lease; handlers are idempotent (at-least-once); events `DEAD` are kept for investigation and can be requeued. The payload contains only ids and minimal data; `last_error_type` stores only the error class name, not the message. Design reference: project P-146 ([ev-care-p146](../technology-reference/ev-care-p146.md)).

## 8.15 Background jobs

Every job is a `BackgroundService` trong `hrm-api` (ADR-027). The job body only sends a command through `ISender`. Each run holds a Redis lock; jobs are idempotent through a business key. The schedules below are **proposed** and configurable; the values come from the specs and business rules.

| Job | Schedule (proposed) | Owner module | Idempotency key | Source |
|---|---|---|---|---|
| Remind about items 24 hours overdue, escalate to the department lead after 48 hours | Every 15 minutes | Onboarding | `(item, threshold)` trong `shared_reminder_log` | BR-ONB-07, AC-UC-ONB-10 |
| Warn HR when fewer than 2 working days remain before D0 | Every 15 minutes | Onboarding | `(item, HR_D1)` | BR-ONB-07 |
| Escalate tickets past the acceptance deadline | Every 15 minutes | TicketManagement | `(ticket, threshold)` | BR-ONB-17, BR-OFB-20 |
| Warn about accounts still open after the lock time (LWD) | Every 5 minutes | Offboarding | `(revocation, threshold)` | BR-OFB-06, AC-UC-OFB-05 |
| Move the case to `AWAITING_SETTLEMENT` after the LWD | Daily | Offboarding | `(case)` | ENT-OFB-001 section 8 |
| Warn when the payment deadline is 3 working days away | Daily | Offboarding | `(case, threshold)` | BR-OFB-10, AC-UC-OFB-14 |
| Leo thang clearance `NO_RESPONSE` (24 hours, 48 hours) | Every 15 minutes | Offboarding | `(clearance, threshold)` | BR-OFB-08, AC-UC-OFB-14 |
| `OutboxDispatcher` | Scan every 10 seconds and on a signal after commit | Platform | `SKIP LOCKED`, `dedup_key` | ADR-026 |
| Clean outbox events `SUCCEEDED` past the retention period | Daily 03:30 | Platform | — | ADR-026 |
| Delete data of candidates who did not join when the retention period ends | Daily | Onboarding | per record | NFR-PDP-02, BR-DOC-12 |
| Background OCR of document photos | By event (outbox) | Onboarding | `ctx.event_id` | US-ONB-06, NFR-AI-05 |

Not a scheduled job: the settlement file for Payroll is exported when C&B finalizes (`sendSettlementInput`), not on a schedule (NFR-INT-01).
