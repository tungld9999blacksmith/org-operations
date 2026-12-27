# 8. Cross-cutting Concepts

The shared concepts (authentication, validation, error handling, logs and audit, transactions, soft delete, time zone, security, files, AI) are the same as in Onboarding — see [Onboarding section 8](../../../../onboarding/docs/architecture/arc42/08-crosscutting-concepts.md). Only the specific points are listed below.

## 8.1 Authentication

Leavers use SSO until the end of the LWD. After the LWD the company account is locked; to receive documents and settlement on the portal they use a temporary account by personal email — OPEN (NFR-SEC-06).

## 8.2 Authorization

Role + scope as in Onboarding; plus the Privacy Filter for sensitive data: debts, settlement (only C&B, HR, and the leaver after it is finalized), exit interview (only HR, only as a summary), internal channel.

## 8.3 Validation

The notice period is checked in the backend; an earlier desired date needs `agreedEarlier` and evidence of the agreement.

## 8.4 Error Handling

| Situation | Handling |
| --------- | -------- |
| Unauthenticated | 401 |
| Forbidden | 403 |
| Invalid input | 400 |
| Not found / outside the scope | 404 |
| Conflict | 409 |
| Business rule violation | 422 with the BR code |
| Unexpected | 500 with trace ID |

## 8.5 Logging vs Audit

Audit records every handover, recovery, and clearance confirmation, settlement submission, and issued document. Technical logs do not contain amounts, reasons for leaving, or exit interview answers.

## 8.6 Database Transactions

LWD change: due dates, locking time, and payment deadline in one transaction. Asset return: recovery item + asset ledger. Withdrawal: request + case + recovery tickets.

## 8.7 Soft Delete

No hard deletes; a withdrawn case is `CANCELLED`.

## 8.8 LWD and the working calendar

The LWD is the anchor of every due date: `dueAt = LWD ± n working days` (time by step, default 17:30); account locking at the end of the LWD (23:59, configurable); payment deadline LWD + 14 working days. Time statuses are calculated on read as in Onboarding (ADR-006, BR-OFB-17).

## 8.9 Time / Timezone

Stored in UTC; business logic uses `Asia/Ho_Chi_Minh`.

## 8.10 Security

Evidence (asset photos, signed copies) is encrypted at rest; views are logged. If D-OFB-04 is confirmed, HRM does not accept links or detailed descriptions of project handover items.

## 8.11 File Handling

As in Onboarding; plus the settlement file export (CSV/XLSX in the Payroll format — OPEN).

## 8.12 Data Integrity

One open case per leaver; one return record per asset ledger item; one clearance record per department.

## 8.13 Amounts

Stored as integers in VND; not rounded in the frontend; every figure in the settlement input has a source (attendance sheet, leave balance, supporting document).
