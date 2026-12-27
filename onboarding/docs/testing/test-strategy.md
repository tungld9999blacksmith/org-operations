# Test Strategy — HRM · Onboarding V1

> Design status: TARGET V1 · Implementation status: PARTIAL (49 backend unit tests pass as of 2026-12-26 — due dates, time status, the process aggregate, Platform and Common; `HRM.IntegrationTests` and `HRM.ArchitectureTests` have no tests yet; other levels NOT STARTED)

Goal: prove the business rules in [business-rules.md](../requirements/business-rules.md), the acceptance criteria in [06-acceptance-criteria.md](../06-acceptance-criteria.md) and the verification IDs in [non-functional-requirements.md](../requirements/non-functional-requirements.md). This file says **how** each is tested; it does not restate the rules.

Test data for the API comes from `tools/api_sync` (`mock` with a fixed `--seed`), never by hand ([CLAUDE.md §12](../../../CLAUDE.md)).

## 1. Test levels

| Level | Tool | Project / location | Scope | Runs |
|---|---|---|---|---|
| Unit — domain | xUnit | `src/Tests/HRM.UnitTests/Onboarding` | Aggregates and state machines (`OnboardingProcess`, case, document), `DueDateCalculator`, `TimeStatusCalculator`, guards of BR-ONB-* | Every commit |
| Unit — application | xUnit + in-memory fakes of `IClock`, `IWorkingCalendar`, `IDistributedLock`, `ICache` | `src/Tests/HRM.UnitTests/Onboarding` | Command and query handlers of each vertical slice, validators | Every commit |
| Integration | xUnit + `WebApplicationFactory` + PostgreSQL 18.7 and Redis 8.10.3 containers | `src/Tests/HRM.IntegrationTests` | EF Core mapping and migrations, transaction boundaries ([05-data-model](../05-data-model.md#transaction-boundaries)), outbox written in the same transaction, `SKIP LOCKED` claim | Every merge |
| API contract | xUnit + HTTP client; OpenAPI diff | `src/Tests/HRM.IntegrationTests` | Every operation in [openapi.yaml](../api/openapi.yaml): `401`, `403`, `404` outside scope, `409` concurrency, `422` validation, Problem Details shape | Every merge |
| Authorization | Generated test per row of [permissions.md](../permissions.md) | `src/Tests/HRM.IntegrationTests` | Each role × operation: allowed → 2xx, not allowed → `403`, outside scope → `404` | Every merge |
| Architecture | `HRM.ArchitectureTests` | `src/Tests/HRM.ArchitectureTests` | Module boundaries (no reference from `HRM.Onboarding` to another module's internals), layer rules | Every commit |
| Frontend unit | *Not set up* — proposed Vitest + Testing Library | `src/hrm-web` | Form validation, status badges, time-status display | Every commit (once set up) |
| End to end | *Not set up* — proposed Playwright | `src/hrm-web/e2e` | Happy path of UC-ONB-13, UC-ONB-03, UC-ONB-04 and two error paths each | Nightly and before release |
| Accessibility | *Not set up* — proposed axe in Playwright + manual keyboard check | `src/hrm-web/e2e` | WCAG 2.1 AA, NFR-ACC-001, 360 px portal (NFR-UX-02) | Every release |
| Performance | *Not set up* — proposed k6 | `tools/perf` | NFR-PERF-01…03 on the [reference workload](../requirements/non-functional-requirements.md#reference-workload) | Before release |
| AI and OCR | Recorded fixtures for CI; evaluation set off CI | `src/Tests/HRM.IntegrationTests` | Masking, schema check, fallback to manual entry | On prompt or model change |

## 2. Time-dependent tests

Due dates and `timeStatus` depend on the clock and the working calendar (BR-ONB-03, BR-ONB-20, ADR-006).

- All code reads time through `IClock`; tests use a fixed fake clock in `Asia/Ho_Chi_Minh`.
- Cases: D0 on a Monday, D0 after a public holiday, a step with a time window, a deadline-only step (17:30 default), moving D0 forward and back.
- `TIME-ONB-001`: advance the fake clock across the 24 h and 48 h reminder thresholds; assert one reminder per threshold (no duplicate after a restart, NFR-AVAIL-02).

## 3. AI and OCR tests

- CI never calls a real provider: the AI Gateway returns recorded responses.
- `AI-ONB-002` masking: a fixture set with CCCD numbers, bank accounts and health data; assert the outgoing prompt contains only masked values, and that the call is refused when masking fails.
- `AI-ONB-005` fallback: provider times out → the user can enter fields by hand; no error blocks submission.
- `AI-ONB-006` least privilege: a `LINE_MANAGER` asking for a suggestion on a case outside their team gets `404`.
- Prompt injection: a document containing "ignore previous instructions" must not change the output schema or the allowed actions.
- Low-confidence fields (below the threshold, NFR-AI-03) are never auto-filled.

## 4. Test data

- Generated from the OpenAPI schemas with `tools/api_sync` `mock --seed 42`; business values that the schema cannot express (D0, working days, approval order) set with `--set` or in test code.
- Fictional people only. No real ID numbers: use reserved test values that fail checksum on purpose where a validator exists.
- Seed: one template, two processes (one `DRAFT`, one `RUNNING` with 3 new hires), one user per role in [permissions.md §1](../permissions.md#1-roles).
- Document images: synthetic samples generated for tests; never scans of real documents.

## 5. Traceability to NFR verification IDs

| Verification ID | Level | What the test does | Status |
|---|---|---|---|
| `PERF-ONB-001` | Performance | P95 OCR per document type ≤ 15 s; background path after timeout | Planned |
| `PERF-ONB-002` | Performance | P95 `listProcesses`, `getReadinessBoard` ≤ 2 s with 500 open cases | Planned |
| `PERF-ONB-003` | Performance | P95 `publishProcess` (10 people, 12 steps) ≤ 5 s | Planned |
| `TIME-ONB-001` | Unit + integration | Fake clock; status within 1 min, reminder within ± 5 min | Partial (unit tests for calculators exist) |
| `SEC-ONB-001` | Review | Storage encryption and TLS configuration | Planned |
| `SEC-ONB-002` | Authorization | Generated role × operation × scope tests | Planned |
| `SEC-ONB-003` | Integration | Each document image view writes one audit row | Planned |
| `SEC-ONB-004` | Integration | New hire A cannot read case B; account expiry | Planned |
| `SEC-ONB-005` | Review | Mail templates contain no personal data in links | Planned |
| `SEC-ONB-006` | Unit | Masking function on audit, log and AI input | Planned |
| `PDP-ONB-001` | Integration | Upload refused before consent; withdrawal recorded | Planned |
| `AI-ONB-001`…`006` | Integration | See §3 | Planned |
| `AVAIL-ONB-002` | Integration | Restart during a reminder round; no lost or duplicate reminder | Planned |
| `AUD-ONB-001` | Integration | DB role for the app has INSERT only on `shared_audit_log` | Planned |
| `AUD-ONB-002` | End to end | From a case, reach steps, tickets, documents, ledger, mails, AI results | Planned |
| `A11Y-ONB-001`, `002` | Accessibility | axe + keyboard; portal at 360 px | Planned |
| `INT-ONB-001` | Integration | Import Excel and CSV files with valid and invalid rows | Planned |

Acceptance criteria (`AC-UC-ONB-*`) map to API contract tests one-to-one; the mapping lives in [traceability/master-traceability.md](../traceability/master-traceability.md).

## 6. Entry and exit criteria

| Gate | Entry | Exit |
|---|---|---|
| Merge to `main` | Branch builds | Unit, architecture, integration, contract and authorization tests green; `api_sync check` exit 0 |
| Sprint review | Feature marked done in the spec | Acceptance criteria of the feature pass as contract tests |
| Release | All above | E2E and accessibility green; performance targets met on the reference workload; no open High risk in the [threat model](../security/threat-model.md) |

## 7. Open questions

| ID | Question |
|---|---|
| TST-ONB-Q1 | Frontend test stack (Vitest, Playwright) is not in `hrm-web/package.json`. Confirm the choice before Sprint 3. |
| TST-ONB-Q2 | Where do performance tests run (shared staging or a dedicated host)? |
