# Step 7 Readiness — API Implementation and Unit Tests

> Design status: READY AS TARGET SPECIFICATION for the P1 scope (Must); P2/P3 still have open decisions
>
> Implementation status: NOT STARTED (backend) · PROTOTYPE ONLY (React with sample data, `hrm/src/hrm-web`)

Steps 1–6 of HRM · Offboarding have target documents. On 22/11/2026 the stack was fixed: ASP.NET Core API (.NET 10) + React, PostgreSQL 18.7, one developer. There is no business backend code and there are no running tests; every verification code in the [traceability](traceability/master-traceability.md) is PLANNED.

The sprint plan covers both modules (one person, one after the other); Offboarding starts from S5, after the shared engine runs in Onboarding.

## Sources of truth

Use this precedence when documents appear ambiguous:

1. Accepted ADRs ([arc42 section 9](architecture/arc42/09-architecture-decisions.md)).
2. Explicit business requirements and acceptance criteria ([business rules](requirements/business-rules.md), [06-acceptance-criteria](06-acceptance-criteria.md)).
3. Approved target architecture ([C4](architecture/c4/README.md), [arc42](architecture/arc42/README.md)).
4. API and database contracts ([openapi.yaml](api/openapi.yaml), [05-data-model](05-data-model.md), [DATABASE](DATABASE.md)).
5. C4, UML, sequence, folder, and supporting documents ([UML](architecture/uml/README.md), [07-folder-structure](07-folder-structure.md)).

If implementation exposes a conflict between sources, update the design and API contract together before coding around it.

## Implementation increments

One person, 2-week sprints, each sprint finishes a working vertical slice DB → API → React (ADR-015, 017).

| Sprint (2 weeks) | Increment | Scope | Exit condition |
|---|---|---|---|
| S1 | I1 Foundation | Skeleton built 22/11 (`Host/`, `Shared/`, `Platform/`, `Modules/`, `Tests/` — see [src/README](../../src/README.md)); add the MediatR pipeline, authentication, outbox, Redis locks; `HrmDbContext` + first migration (`shared_*`, `sys_user_role`); pipeline Authorization / Validation / Transaction; `ProblemDetails`; `AuditInterceptor`; `IClock`, `IWorkingCalendar`, `DueDateCalculator`, `TimeStatusCalculator`; OIDC + simulated IdP; SPA `services/` (http, auth, `api-types.ts` generated from OpenAPI); CI; architecture tests; delete `/weatherforecast` | `listTemplates` returns 200/401/403 correctly; unit tests for due dates, `timeStatus` pass; CI is green |
| S2 | I2 Onboarding process | US-ONB-01, 18, 20, 27, 29, 34; part of 41 (`timeStatus` in the response) | `createProcess` → edit steps → `publishProcess` works from the screens P-ONB-02/03 with the real API; integration tests 200/400/403/404/409/422 |
| S3 | I3 Assignment + ticket M3 | US-ONB-21, 22, 23, 24, 25, 02, 03 | Assign → create ticket → accept/decline/assign → complete with an asset code → asset ledger; P-ONB-09/10 use the API |
| S4 | I4 Tracking, reminders, mail | US-ONB-04, 15, 41, 31, 10, 28, 33 | D-1 readiness board, reminder/escalation job sends no duplicates after a restart, letters sent through the outbox, checklist assistant (AI suggestion) |
| S5 | I5 Offboarding case + recovery | US-OFB-14, 03, 15, 16, 21, 22, 06, 07, 25, 10 | Create a case from the asset ledger, changing the LWD recalculates due dates and locking times, alerts after the LWD |
| S6 | I6 Handover, clearance, closing | US-OFB-18, 05, 19, 08, 20, 23, 24, 04 | Confirmed handover, clearance never defaults to "none outstanding", close / close with open items; the Privacy Filter has tests by role |
| S7 | I7 New hire portal + documents (P2) | US-ONB-05, 06, 07, 08, 09, 17, 19, 26 | Consent → upload → background OCR → HR Admin confirms; needs Q-04, Q-06, Q-14, Q-15 (ADR-008 accepted) |
| S8 | I8 Resignation, settlement, documents | US-OFB-01, 02, 13, 09, 11 | Earliest LWD, approval, withdrawal; settlement input with sources, file export; needs D-OFB-03, 05 |
| S9+ | P3 and pending decisions | US-ONB-11…14, 16, 30, 40; US-OFB-12, 17, 26…31 | In priority order when the decisions D-OFB-* and Q-27 are confirmed |

## Required Application unit-test matrix

| Module | Minimum cases |
|---|---|
| `NoticePeriodCalculator` | Indefinite-term contract 45 days; 12–36 months 30 days; under 12 months 3 working days; probation 0 days |
| `PaymentDueCalculator` | LWD + 14 working days across holidays; alert when 3 days are left |
| `OffboardingProcess.ChangeLastWorkingDay` | moves due dates, locking time, payment deadline; an LWD earlier than the earliest LWD without an agreement → 422; with an agreement → OK |
| `OffboardingProcess.Close` | conditions met → CLOSED; missing without a person who follows up → 422; missing with a person who follows up + note → CLOSED_WITH_OUTSTANDING |
| `HandoverItem` | Confirm / Question / Return from SENT; Return without a reason; a person who is not the receiver → 403; ConfirmHandoverComplete while an item is not ACCEPTED |
| `Clearance` | NONE; OUTSTANDING without a basis → 422; overdue never sets NONE |
| `ReturnItem`, `AccessRevocation` | records the condition; updates the asset ledger; locking after the LWD creates an alert |
| `PrivacyBehavior` | each role × each DTO `[Sensitive]`: the right fields are removed; the internal channel is hidden from the leaver and the recipient |
| Handlers (integration) | each P1 operation: success; 400; 401; 403; 404; 409; 422 if it has a BR; audit |

## Integration tests

- Authorization: each operation × each role in `x-roles` (allowed) and one role outside the list (403); data scope (Own/Team/Dept/All).
- Database: runs on a real PostgreSQL 18.7 (Testcontainers); unique constraints (one open case / person), `CHECK` enums, foreign keys, `version`.
- File / import fixtures: anonymized sample document photos, an Excel file to import new hires, an exported settlement file.
- Error contract: every error returns `application/problem+json` with `errorCode`, `traceId`; 422 has `violations[]` containing the BR code.
- Background jobs: run a job with a fake `IClock` ; a restart midway sends no duplicates (NFR-AVAIL-02).

## Definition of Done for each endpoint

- Endpoint and DTO match the API contract without undocumented fields (a test compares the response with the OpenAPI schema).
- Handler contains validation and authorization through the pipeline; the controller contains no business logic or SQL.
- Repository access is parameterized (EF Core) and honors `CancellationToken`.
- Successful and failure paths have automated tests (unit + integration Testcontainers).
- Logs contain a `traceId` but no secrets or sensitive data (Citizen ID numbers, accounts, handover content).
- The endpoint is exercised from the React page that owns it (`features/<x>/api`), and the mock store is no longer used for that screen.
- `openapi.yaml`, traceability, and statuses in the documents are updated in the same commit.

## Step 1–6 completion index

| Step | Completed design artifacts |
|---|---|
| 1 | [01-scope](01-scope.md), [02-features](02-features.md), [03-use-cases](03-use-cases.md), [08-invest-requirements](08-invest-requirements.md), [06-acceptance-criteria](06-acceptance-criteria.md), [requirements](requirements/business-rules.md) |
| 2 | [04-information-architecture](04-information-architecture.md) (screens, flows, UI states, React version) |
| 3 | [C4 C1–C4](architecture/c4/README.md), [arc42](architecture/arc42/README.md) |
| 4 | [05-data-model](05-data-model.md), [DATABASE](DATABASE.md), [openapi.yaml](api/openapi.yaml) |
| 5 | [07-folder-structure](07-folder-structure.md) |
| 6 | [UML class, sequence, API traceability](architecture/uml/README.md), [C4 Level 4](architecture/c4/04-code.md), [master traceability](traceability/master-traceability.md) |
| Specs | [specs/](specs/README.md) for the features of the next sprint |

## Finalized V1 architecture decisions

- Frontend: React 19 + TypeScript + Vite, `hrm/src/hrm-web` (ADR-001).
- Backend: ASP.NET Core .NET 10, modular monolith `HRM.slnx` (ADR-002).
- API: REST + OpenAPI contract-first, Problem Details (ADR-003).
- Database: PostgreSQL 18.7, EF Core 10 + Npgsql, one `HrmDbContext` (ADR-004, 013).
- Application: MediatR by `operationId` + FluentValidation (ADR-014).
- Deployment: one container `hrm-api` (API + SPA + background jobs), Aspire for dev, Docker Compose for production (ADR-015).
- Testing: xUnit, Testcontainers, NetArchTest, Vitest, Playwright (ADR-017).
- Tickets through M3, due dates calculated in the backend, AI Gateway (ADR-005, 006, 007).

## Open operational decisions

- IdP for SSO (ADR-016) — needed before S1 ends; a simulated IdP is used for now.
- AWS region for the production S3 and the location of OCR/AI processing (Q-15) — needed before S7. File storage is decided: MinIO local, AWS S3 production (ADR-008).
- Assistant chat (Q-27) — affects US-ONB-30, 32; US-OFB-17, 31.
- Due soon threshold, OCR threshold (Q-06) — proposed values are in use, configurable.
- Server location, RPO/RTO — needed before the real deployment.
- D-OFB-01…07 — affect S6, S8 (see [01-scope](01-scope.md)).
- Payroll channel (D-OFB-05, ADR-011) — needed before S8.
