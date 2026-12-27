# Step 7 Readiness — API Implementation and Unit Tests

> Design status: READY AS TARGET SPECIFICATION for the P1 (Must) scope; P2/P3 still have open decisions
>
> Implementation status: NOT STARTED (backend) · PROTOTYPE ONLY (React with sample data, `hrm/src/hrm-web`)

Steps 1–6 of HRM · Onboarding have target documents. On 2026-11-22 the stack was decided: ASP.NET Core API (.NET 10) + React, PostgreSQL 18.7, one developer. There is no business backend code and no running test yet; every verification code in the [traceability](traceability/master-traceability.md) is PLANNED.

## Sources of truth

Use this precedence when documents appear ambiguous:

1. Accepted ADRs ([arc42 section 9](architecture/arc42/09-architecture-decisions.md)).
2. Explicit business requirements and acceptance criteria ([business rules](requirements/business-rules.md), [06-acceptance-criteria](06-acceptance-criteria.md)).
3. Approved target architecture ([C4](architecture/c4/README.md), [arc42](architecture/arc42/README.md)).
4. API and database contracts ([openapi.yaml](api/openapi.yaml), [05-data-model](05-data-model.md), [DATABASE](DATABASE.md)).
5. C4, UML, sequence, folder, and supporting documents ([UML](architecture/uml/README.md), [07-folder-structure](07-folder-structure.md)).

If implementation exposes a conflict between sources, update the design and API contract together before coding around it.

## Implementation increments

One person, 2-week sprints; each sprint finishes one vertical slice DB → API → React that runs (ADR-015, 017).

| Sprint (2 weeks) | Increment | Scope | Exit condition |
|---|---|---|---|
| S1 | I1 Foundation | Skeleton built on 22/11 (`Host/`, `Shared/`, `Platform/`, `Modules/`, `Tests/` — see [src/README](../../src/README.md)); add the MediatR pipeline, authentication, outbox, Redis lock; `HrmDbContext` + first migration (`shared_*`, `sys_user_role`); pipeline Authorization / Validation / Transaction; `ProblemDetails`; `AuditInterceptor`; `IClock`, `IWorkingCalendar`, `DueDateCalculator`, `TimeStatusCalculator`; OIDC + mock IdP; SPA `services/` (http, auth, `api-types.ts` generated from OpenAPI); CI; architecture tests; delete `/weatherforecast` | `listTemplates` returns 200/401/403 correctly; unit tests for deadlines, `timeStatus` xanh; CI xanh |
| S2 | I2 Onboarding process | US-ONB-01, 18, 20, 27, 29, 34; part of 41 (`timeStatus` in responses) | `createProcess` → edit steps → `publishProcess` runs from screens P-ONB-02/03 with the real API; integration tests 200/400/403/404/409/422 |
| S3 | I3 Assignment + ticket M3 | US-ONB-21, 22, 23, 24, 25, 02, 03 | Assign → create ticket → accept/decline/assign → complete with asset code → Asset ledger; P-ONB-09/10 use the API |
| S4 | I4 Tracking, reminders, letters | US-ONB-04, 15, 41, 31, 10, 28, 33 | D-1 readiness board, reminder/escalation job without duplicates after a restart, letters sent through the outbox, checklist assistant (AI suggestion) |
| S5 | I5 Offboarding case + recovery | US-OFB-14, 03, 15, 16, 21, 22, 06, 07, 25, 10 | Create a case from the Asset ledger, recalculate deadlines and lock time when the LWD changes, warning after the LWD |
| S6 | I6 Handover, clearance, closing | US-OFB-18, 05, 19, 08, 20, 23, 24, 04 | Handover with confirmation, clearance without a default of "nothing outstanding", close / close with outstanding items; Privacy Filter has tests by role |
| S7 | I7 New hire portal + documents (P2) | US-ONB-05, 06, 07, 08, 09, 17, 19, 26 | Consent → upload → background OCR → HR Admin confirms; Q-04, Q-06, Q-14, Q-15 must be decided (ADR-008 accepted) |
| S8 | I8 Resignation, final settlement, documents | US-OFB-01, 02, 13, 09, 11 | Earliest LWD, approval, withdrawal; settlement input with sources, file export; D-OFB-03, 05 must be decided |
| S9+ | P3 and waiting decisions | US-ONB-11…14, 16, 30, 40; US-OFB-12, 17, 26…31 | By priority when the decisions D-OFB-*, Q-27 are made |

## Required Application unit-test matrix

| Module | Minimum cases |
|---|---|
| Engine: `DueDateCalculator`, `TimeStatusCalculator` | D0 on a Saturday; public holidays; steps with times vs deadline only (17:30); DUE_SOON threshold 1 working day / 2 hours; DONE_LATE; time zone Asia/Ho_Chi_Minh ↔ UTC |
| `OnboardingProcess.Publish` | valid; no people; person without job title/department; step without location; declined step; already RUNNING; one open case per person |
| `OnboardingProcess.ChangeStartDate` | moves every open deadline; does not move finished ones; date in the past; `version` differs |
| `Outcome` | done by the assigned party; HR on behalf records `onBehalf`; the new hire only acknowledges; only HR reopens; done twice |
| `ExecutionTicket` | accept/decline/dispatch/complete valid; wrong status; equipment ticket without asset code; creates `AssetLedgerEntry` for the right number of people |
| `PrepTask` | done; Not applicable needs a reason (BR-ONB-04) |
| Policies | each role in `x-roles` allowed; other roles 403; scope Own/Team/Dept |
| Handlers (integration) | each P1 operation: success; 400; 401; 403; 404; 409; 422 if there is a BR; audit written |

## Integration tests

- Authorization: each operation × each role in `x-roles` (allowed) and one role outside the list (403); data scope (Own/Team/Dept/All).
- Database: runs on a real PostgreSQL 18.7 (Testcontainers); unique constraints (one open case per person), `CHECK` enums, foreign keys, `version`.
- File / import fixtures: anonymized sample document photos, an Excel file for importing new hires, an exported settlement file.
- Error contract: every error returns `application/problem+json` with `errorCode`, `traceId`; 422 has `violations[]` with the BR code.
- Background job: run the job with a fake `IClock` ; a restart in the middle sends no duplicates (NFR-AVAIL-02).

## Definition of Done for each endpoint

- Endpoint and DTO match the API contract without undocumented fields (test compares the response with the OpenAPI schema).
- Handler contains validation and authorization through the pipeline; the controller contains no business logic or SQL.
- Repository access is parameterized (EF Core) and honors `CancellationToken`.
- Successful and failure paths have automated tests (unit + integration Testcontainers).
- Logs contain a `traceId` but no secrets or sensitive data (citizen ID numbers, accounts, handover content).
- The endpoint is exercised from the React page that owns it (`features/<x>/api`), the mock store is no longer used for that screen.
- `openapi.yaml`, traceability and the status in the documents are updated in the same commit.

## Step 1–6 completion index

| Step | Completed design artifacts |
|---|---|
| 1 | [01-scope](01-scope.md), [02-features](02-features.md), [03-use-cases](03-use-cases.md), [08-invest-requirements](08-invest-requirements.md), [06-acceptance-criteria](06-acceptance-criteria.md), [requirements](requirements/business-rules.md) |
| 2 | [04-information-architecture](04-information-architecture.md) (screens, flows, UI states, React version) |
| 3 | [C4 C1–C4](architecture/c4/README.md), [arc42](architecture/arc42/README.md) |
| 4 | [05-data-model](05-data-model.md), [DATABASE](DATABASE.md), [openapi.yaml](api/openapi.yaml) |
| 5 | [07-folder-structure](07-folder-structure.md) |
| 6 | [UML class, sequence, API traceability](architecture/uml/README.md), [C4 Level 4](architecture/c4/04-code.md), [master traceability](traceability/master-traceability.md) |
| Specs | [specs/](specs/README.md) for the features of the nearest sprint |

## Finalized V1 architecture decisions

- Frontend: React 19 + TypeScript + Vite, `hrm/src/hrm-web` (ADR-001).
- Backend: ASP.NET Core .NET 10, modular monolith `HRM.slnx` (ADR-002).
- API: REST + OpenAPI contract-first, Problem Details (ADR-003).
- Database: PostgreSQL 18.7, EF Core 10 + Npgsql, one `HrmDbContext` (ADR-004, 013).
- Application: MediatR by `operationId` + FluentValidation (ADR-014).
- Deployment: one container `hrm-api` (API + SPA + background jobs), Aspire for development, Docker Compose for production (ADR-015).
- Testing: xUnit, Testcontainers, NetArchTest, Vitest, Playwright (ADR-017).
- Tickets through M3, deadlines calculated in the backend, AI Gateway (ADR-005, 006, 007).

## Open operational decisions

- IdP for SSO (ADR-016) — needed before the end of S1; a mock IdP is used for now.
- AWS S3 production region and the place where OCR/AI runs (Q-15) — needed before S7. File storage is decided: MinIO local, AWS S3 production (ADR-008).
- Assistant chat (Q-27) — affects US-ONB-30, 32; US-OFB-17, 31.
- Due soon threshold, OCR threshold (Q-06) — proposed configurable values are in use.
- Server location, RPO/RTO — needed before the real deployment.
