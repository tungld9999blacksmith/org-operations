# 2. Architecture Constraints

Only constraints grounded in the repository or architecture baseline are included. Do not invent deadlines, budget, or team size.

## 2.1 Technical Constraints

| Constraint | Source | Type |
| ---------- | ------ | ---- |
| Frontend React, backend ASP.NET Core, REST + OpenAPI, PostgreSQL, ticket M3; EF Core, MediatR, one container, OIDC, testing | ADR-001…005, ADR-013…017 ([Onboarding arc42 section 9](../../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md)) | DECISION (shared) |
| Share the process engine, Due & Time Status, and asset ledger with Onboarding | ADR-006, ADR-009 | DECISION |
| Payroll receives input as a file in V1 | NFR-INT-01 | DECISION (conflicts with D-OFB-05) |

## 2.2 Organizational Constraints

| Constraint | Source |
| ---------- | ------ |
| AI does not approve, confirm clearance, or calculate settlement figures | AI-1, AI-2, BR-OFB-13 |
| No assistant chat (under review) | BR-COM-04, Q-27 |
| The legal basis must be confirmed by Legal | Q-14 |
| Eight design decisions of 18/11 are not confirmed | D-OFB-01…08 |

## 2.3 Conventions

| Convention | Details |
| ---------- | ------- |
| Role enum | `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `APPROVER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD` |
| Case status | `DRAFT`, `RUNNING`, `AWAITING_SETTLEMENT`, `CLOSED`, `CLOSED_WITH_OUTSTANDING`, `CANCELLED` |
| Resignation status | `SUBMITTED`, `IN_APPROVAL`, `APPROVED`, `REJECTED`, `WITHDRAWN` |
| Time status | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` |
| Business codes | `F-OFB`, `UC-OFB`, `US-OFB`, `BR-OFB`, `P/D/M-OFB`, `D-OFB` (pending decisions) |
| Routes | `/offboarding/*`, `/my-offboarding`, `/handover/*`; API `/api/v1/offboarding/*`, `/api/v1/resignations/*` |

## 2.4 Business Constraints

| Constraint | Details |
| ---------- | ------- |
| Notice period | 45 / 30 / 3 working days by contract; none for probation (Labor Code 2019 Art. 35, 27) |
| Payment | Within 14 working days of the termination date (Art. 48) |
| Unused leave | Paid out on leaving (Art. 113) |
| Deductions | Have a basis, visible to the leaver (Art. 102, 129) |

## Team

| Constraint | Source |
|---|---|
| **One person** develops, tests, and operates both Onboarding and Offboarding | Project owner, 22/11/2026 |
| Offboarding comes after Onboarding and reuses the process engine and tracking screen (ADR-009) | [09-step-7-readiness](../../09-step-7-readiness.md) |
