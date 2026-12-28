# 9. Architecture Decisions

The ADRs shared by the HRM group are defined in [Onboarding arc42 section 9](../../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md):

| ADR | Decision | Status |
|---|---|---|
| ADR-001 | Frontend React 19 + TypeScript + Vite (`hrm/src/hrm-web`) | Accepted |
| ADR-002 | Backend ASP.NET Core (.NET 10), modular monolith | Accepted |
| ADR-003 | REST + OpenAPI contract-first, Problem Details | Accepted |
| ADR-004 | PostgreSQL 18.7, schema `hrm` | Accepted |
| ADR-005 | Execution tickets through platform M3 | Accepted |
| ADR-006 | Due dates and time statuses calculated in the backend | Accepted |
| ADR-007 | AI Gateway | Accepted |
| ADR-008 | Encrypted object storage: MinIO local, AWS S3 production | Accepted |
| ADR-013 | EF Core 10 + Npgsql, one `HrmDbContext` | Accepted |
| ADR-014 | MediatR + FluentValidation by `operationId` | Accepted |
| ADR-015 | One container `hrm-api` (API + SPA + background jobs) | Accepted |
| ADR-016 | OIDC, authorization in HRM, temporary accounts | Proposed |
| ADR-017 | Test strategy for one person | Accepted |
| ADR-018 | Code organization: modular monolith + clean architecture + vertical slices (based on Strata) | Accepted |
| ADR-019 | AI platform: M.E.AI, Semantic Kernel, ChromaDB (dev) / Qdrant (staging, prod), MCP, A2A | Accepted |
| ADR-020 | Observability: OpenTelemetry; Aspire dashboard + Loki, Tempo, Prometheus, Grafana + Langfuse | Accepted |
| ADR-021 | Redis: job locks, model cache, read cache | Accepted |
| ADR-022 | Teams channel for tickets: Chat Bot, Tab, Adaptive Card, Message Extension | Accepted |

Below are the decisions specific to Offboarding (ADR-009…012).

## ADR-009 Share the process engine and asset ledger with Onboarding

| | |
|---|---|
| **Context** | The offboarding prototype is built on the same engine as onboarding v2 (checklist, stepper, expected results, tickets). The recovery list must come from what was issued during onboarding. |
| **Decision** | The process engine (steps, results, prep tasks, assignment) is a shared library; Onboarding and Offboarding have their own tables (`onb_*`, `ofb_*`) but the same model. The asset ledger is a shared table. |
| **Status** | Accepted |
| **Consequences** | A change in the engine affects both modules; shared regression tests are needed. |
| **Alternatives** | One shared process table with a column `kind` — more compact, but it mixes the LWD and D0 rules. |

## ADR-010 Central Privacy Filter

| | |
|---|---|
| **Context** | The shared progress screen, messages, and notifications mix data from several parties; BR-OFB-16, NFR-SEC-02. |
| **Decision** | One component filters responses by role for every endpoint that reads data from several parties. |
| **Status** | Accepted |
| **Consequences** | A new endpoint must be registered with the filter; tests by role are required. |
| **Alternatives** | Filter in each endpoint — easy to miss one. |

## ADR-011 Payroll integration

| | |
|---|---|
| **Context** | NFR-INT-01: V1 exports the settlement input as a file. D-OFB-05: proposes a policy form and a call to an external Payroll API. |
| **Decision** | V1 exports a file through the Worker; the interface `IPayrollExport` is designed so that an API can replace it when confirmed. |
| **Status** | Proposed — waits for D-OFB-05 |
| **Consequences** | If the API is confirmed for V1, the Payroll API contract, approval level, and error and resend handling are needed. |
| **Alternatives** | Call the API already in V1 — depends on a system that is not identified. |

## ADR-012 Storing handover content

| | |
|---|---|
| **Context** | D-OFB-04: project content is confidential to people outside the project; HRM should record only the result. |
| **Decision** | Not confirmed. Option A: store the title, description, and link (as in the prototype). Option B: store only the item code, confirmation status, person, and time. |
| **Status** | Proposed — OPEN |
| **Consequences** | B removes the Jira/Teams/Outlook suggestions and the AI summary of handover content; schema `ofb_handover_item` keeps optional columns until it is confirmed. |
| **Alternatives** | Store encrypted content that only the recipient can decrypt — complex. |

## Decisions deferred

| Topic | Why deferred | Needed before |
|---|---|---|
| D-OFB-01 Manager creates a leaving proposal | Waiting for HR | US-OFB-26 |
| D-OFB-03 Signed paper copies | Waiting for the document list | US-OFB-27 |
| D-OFB-04 Handover content (ADR-012) | Waiting for HR, Security | US-OFB-05, 18 |
| D-OFB-05 Payroll API (ADR-011) | Waiting for the Payroll system | US-OFB-09 export part |
| D-OFB-06 Evidence from both parties | Waiting for HR | US-OFB-25 |
| D-OFB-07 Next-task assistant | Q-27 | US-OFB-31 |
| Access after the LWD | NFR-SEC-06 | Release of the leaver portal |
