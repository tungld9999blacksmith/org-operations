# HRM · Offboarding

HRM · Offboarding helps HR take one person or a batch of leavers from the request to the closed case with one plan tied to the last working day (LWD): confirmed handover, full recovery by the Asset ledger, accounts locked on time, clearance that never defaults to "none outstanding", and settlement inputs within the legal deadline. The module shares the engine, the Asset ledger, and the ticket platform with Onboarding, and has a portal for leavers, a screen for handover recipients, and a role-based shared progress screen.

> The documents follow `docs-templates/templates`, up to **step 7 – ready to code** (requirements, IA, C4 C1–C4 + arc42, database + API, folder structure, UML, traceability, specs). The stack was fixed on 22/11/2026: ASP.NET Core .NET 10 + React 19, with one developer. The [original requirements](01-requirements.md) are unchanged; the `docs/` set reuses the codes `F-OFB`, `UC-OFB`, `US-OFB`, `BR-OFB` and adds `D-OFB-xx` for **7 design decisions waiting to be settled** (not in the backlog yet).

## 1. Requirements — INVEST, Use Cases, and Acceptance Criteria

Requirements define what HRM · Offboarding must do, who uses it, the value delivered, and the observable conditions of success. User stories are reviewed with INVEST and mapped to use cases and acceptance criteria.

### 1.1 Product mind map

![HRM mind map](../product-mindmap.svg)

### 1.2 INVEST requirements

The V1 backlog includes 25 user stories (Must 17 / 77 SP · Should 6 / 26 · Could 2 / 10) covering resignation requests, cases by LWD, handover, recovery, clearance, settlement, documents, the exit interview, shared progress, and time status. Six stories, US-OFB-26…31, wait for the D-OFB decisions.

| Criterion       | Meaning in HRM · Offboarding |
| --------------- | ---------------------------- |
| **Independent** | The case engine (US-OFB-14) is shared with Onboarding; other stories state their dependencies |
| **Negotiable**  | Legal deadlines are fixed; reminder and Due soon thresholds are configurable; D-OFB stays outside the backlog |
| **Valuable**    | Linked to GO1–GO5 or a legal obligation |
| **Estimable**   | Story point Fibonacci |
| **Small**       | No story is > 8 SP |
| **Testable**    | ACs are observable, with error codes and rules for hiding information |

```text
US-OFB-01, 02, 13              Resignation request, approval, withdrawal
US-OFB-03, 14, 15, 16, 22, 24  Case by LWD, assignment, tickets, results, LWD change
US-OFB-05, 18, 19              Handover
US-OFB-06, 07, 25              Asset recovery, account locking
US-OFB-08, 09, 11              Clearance, settlement, documents
US-OFB-04, 17, 20              Leaver portal, assistant, shared progress
US-OFB-10, 21, 23              Time, overdue, case closure
US-OFB-12                      Exit interview
```

The complete story-level review is maintained in [INVEST Requirements](docs/08-invest-requirements.md).

### 1.3 Use cases

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR / HRBP"])
        lv(["Leaver"])
        mg(["Manager / Approver"])
        rc(["Handover recipient"])
        bo(["Back-office, C&B"])
    end

    subgraph system["HRM · Offboarding — System Boundary"]
        direction LR
        hrC["<b>HR</b><br/><br/>UC-OFB-02 · 07 · 08 · 09<br/>UC-OFB-10 · 11 · 14 · 15"]
        lvC["<b>Leaver</b><br/><br/>UC-OFB-01 · 03 · 04 · 12 · 13"]
        mgC["<b>Manager / Approver</b><br/><br/>UC-OFB-01 · 03 · 13"]
        rcC["<b>Recipient</b><br/><br/>UC-OFB-03 · 13"]
        boC["<b>Back-office, C&B</b><br/><br/>UC-OFB-04 · 05 · 06 · 07 · 12"]
    end

    hr --> hrC
    lv --> lvC
    mg --> mgC
    rc --> rcC
    bo --> boC

    classDef actor fill:#666,color:#fff,stroke:#333
    classDef primary fill:#1168bd,color:#fff,stroke:#0b4f9e
    class hr,lv,mg,rc,bo actor
    class hrC,lvC,mgC,rcC,boC primary
    style roles fill:#fff,stroke:#bbb,stroke-dasharray:5 5
    style system fill:#f8fbff,stroke:#1168bd,stroke-dasharray:5 5
```

For detailed actors, permissions, and business flows, see [Actors, roles, and use cases](docs/03-use-cases.md).

### 1.4 Roles and permissions

| Capability | HR | Leaver | Manager | Recipient | C&B | Back-office |
| ---------- | -- | ---------- | ------- | ---------- | --- | ----------- |
| Submit / withdraw a request | On behalf | Own | No (waiting for D-OFB-01) | No | No | No |
| Approve a request | Step | No | Step | No | No | No |
| Create, publish, change LWD, close the case | Yes | No | No | No | No | No |
| Prepare handover / confirm items / confirm completion | View | Own | Completion | Own items | No | No |
| Recover assets, lock accounts | View | No | Email forwarding | No | No | Assigned |
| Clearance | View | View own | No | No | Yes | Assigned |
| Settlement inputs | View | Own (after finalization) | No | No | Yes | No |
| Exit interview | Aggregate | Own | No | No | No | No |

The backend must enforce role, data scope and the privacy filter; hiding frontend controls serves UI/UX only.

## 2. Information Architecture, Screen Hierarchy, and UI/UX

### 2.1 Information architecture

```text
Public
└── Sign in (SSO · temporary account after the LWD — OPEN)

Authenticated
├── HR: Offboarding cases · Case editor · Resignation requests · Exit interview · Templates
├── Leaver: Leaver portal
├── Recipient: Receive handover
├── Shared: Shared progress
├── Back-office: Ticket inbox (M3 platform)
├── C&B: Settlement inputs
└── 403 / 404
```

### 2.2 Screen hierarchy

HR goes from the case list (by LWD, with Overdue and payment deadline columns) to an editor like the one in Onboarding, but with a stepper based on the LWD. The leaver does everything on the leaver portal; the recipient works on the receive handover screen; all parties meet in shared progress, where private information is filtered by role.

Detailed screen IDs, user flows, screen states, accessibility rules, and API mappings are maintained in [Information Architecture](docs/04-information-architecture.md).

### 2.3 Current UI prototype

Prototype: [module by role](prototype/module/index.html) (dropdown "View as role", 8 roles).
React version: `hrm/src/hrm-web` (routes and components: [docs/04-information-architecture.md](docs/04-information-architecture.md#react-implementation-hrm-web)).

#### Offboarding cases (HR)

![Offboarding cases](docs/images/hr/01-cases.png)

#### Case editor — stepper by LWD, overdue step (HR)

![Case editor](docs/images/hr/01b-case-editor.png)

#### Leaver portal

![Leaver portal](docs/images/leaving-employee/01-portal.png)

#### Receive handover

![Receive handover](docs/images/handover-receiver/01-handover.png)

#### Shared progress

![Shared progress](docs/images/common/01-tracker.png)

## 3. C4 Architecture

This README presents only C1–C3. C4 Level 4 and detailed UML belong to step 6 and are not written yet.

### C1 — System Context

```mermaid
flowchart LR
    hr(["HR"])
    lv(["Leaver, recipient"])
    bo(["Manager, back-office, C&B"])
    sys["HRM · Offboarding<br/><i>[Software System]</i><br/>LWD, handover, recovery, clearance, settlement"]
    ext["SSO · Email/Teams · Payroll · AI<br/><i>[External]</i>"]
    hr -- "create, coordinate, close" --> sys
    lv -- "hand over, confirm" --> sys
    bo -- "approve, recover, clearance" --> sys
    sys -- "authentication, notifications, settlement file" --> ext
    style sys fill:#1168bd,color:#fff
    style ext fill:#999,color:#fff
```

### C2 — Container

Shares the HRM containers with Onboarding: React SPA → `hrm-api` (ASP.NET Core, background jobs in the same process) → PostgreSQL `hrm` + Redis + file store; a Worker exports the settlement file for Payroll. See [C2](docs/architecture/c4/02-container.md).

### C3 — Component

```mermaid
flowchart LR
    api["HTTP API"] --> pf["Privacy Filter"]
    api --> res["Resignation"]
    api --> plan["Offboarding Planning"]
    api --> ho["Handover"]
    api --> rec["Recovery"]
    api --> set["Clearance & Settlement"]
    plan --> clk["Due & Time Status"]
    rec --> led["Asset Ledger"]
    plan --> tk["Ticket M3"]
    style pf fill:#0b4f9e,color:#fff
    style plan fill:#0b4f9e,color:#fff
    style rec fill:#0b4f9e,color:#fff
```

Complete documentation: [C4 Architecture](docs/architecture/c4/README.md) and [arc42 Architecture Handbook](docs/architecture/arc42/README.md).

## 4. Database Diagrams and API Contract

### 4.1 Database diagrams

```mermaid
erDiagram
    ofb_resignation_request ||--o| ofb_leaver : approved_into
    ofb_process ||--o{ ofb_leaver : includes
    ofb_process ||--o{ ofb_step : has
    ofb_leaver ||--o{ ofb_handover_item : hands_over
    ofb_leaver ||--o{ ofb_return_item : returns
    ofb_leaver ||--o{ ofb_clearance : clears
    ofb_leaver ||--o| ofb_settlement_input : settles
    ofb_process {
        bigint id PK
        date last_working_day
        date payment_due_date
        varchar status
    }
    ofb_clearance {
        bigint id PK
        bigint leaver_id FK
        varchar status
        bigint amount
    }
```

See the [detailed database diagram](docs/DATABASE.md) and [data model](docs/05-data-model.md). PostgreSQL 18, schema `hrm`, EF Core migrations (ADR-004, ADR-013); SQL is generated from the migrations in Sprint 1.

### 4.2 OpenAPI API documentation

```text
48 paths
53 operations (+ tickets, availability, and AI shared from the Onboarding API)
Bearer JWT (SSO)
RFC 7807 Problem Details; 422 with the violated BR code
```

- [OpenAPI specification](docs/api/openapi.yaml)
- [API documentation and sample calls](docs/api/README.md)

## 5. Frontend and Backend Folder Structures

See [Folder structure](docs/07-folder-structure.md): React SPA `hrm/src/hrm-web` (feature folder, `VITE_API_MODE` mock/http) and a modular monolith `hrm/src/HRM.slnx` (`HRM.Api`, `HRM.Onboarding`, `HRM.Offboarding`, `HRM.TicketManagement`, …).

## 6. Detailed Class and Sequence Design

See [UML](docs/architecture/uml/README.md) (class, sequence, API traceability) and [C4 Code](docs/architecture/c4/04-code.md). Traceability: [master-traceability](docs/traceability/master-traceability.md). Coding plan: [09-step-7-readiness](docs/09-step-7-readiness.md); detailed specs: [specs](docs/specs/README.md) (Sprint 5–6: FEAT-OFB-001, FEAT-OFB-002).

## Documentation

- Requirements: [Scope](docs/01-scope.md), [Features](docs/02-features.md), [Use cases](docs/03-use-cases.md), [INVEST backlog](docs/08-invest-requirements.md), [Acceptance criteria](docs/06-acceptance-criteria.md).
- Requirements catalogs: [Business rules](docs/requirements/business-rules.md) and [Non-functional requirements](docs/requirements/non-functional-requirements.md).
- UI/UX: [Information architecture](docs/04-information-architecture.md), [Screenshots](docs/images/README.md).
- Architecture: [C4](docs/architecture/c4/README.md), [arc42](docs/architecture/arc42/README.md).
- Database: [Data model](docs/05-data-model.md), [ER diagram](docs/DATABASE.md).
- API contract: [OpenAPI specification](docs/api/openapi.yaml) and [API documentation](docs/api/README.md).
- Steps 5–7: [Folder structure](docs/07-folder-structure.md), [UML](docs/architecture/uml/README.md), [Master traceability](docs/traceability/master-traceability.md), [Step 7 readiness](docs/09-step-7-readiness.md), [Specs](docs/specs/README.md).

## Project Progress

- [x] Define scope, goals, and user roles
- [x] Write the feature list and use cases
- [x] Write user stories following INVEST
- [x] Write acceptance criteria and business rules
- [x] Write non-functional requirements (thresholds are still proposed)
- [x] Design the information architecture and screen permissions
- [x] Design the screen hierarchy, task flows, and UI states
- [x] Build the UI prototype for each role (missing: resignation request, exit interview, settlement, ticket inbox)
- [x] Convert ver-2 prototype to React UI components and pages (`hrm/src/hrm-web`, mock data)
- [x] Design the C4 System Context, Container, Component
- [x] Write the arc42 documentation (fixed stack: ASP.NET Core + React + PostgreSQL)
- [x] Design the database schema and data relationships (design only, no SQL yet)
- [x] Write the API documentation in OpenAPI
- [ ] Settle the 7 decisions D-OFB-01…07
- [x] Design the frontend and backend folder structures
- [x] Design class diagrams and sequence diagrams
- [x] Create traceability between requirements, screens, API, and database
- [x] Write detailed specs (Sprint 5–6: FEAT-OFB-001, FEAT-OFB-002)
- [ ] Build the backend and APIs
- [ ] Write unit tests and API integration tests
- [ ] Connect the frontend to the API
