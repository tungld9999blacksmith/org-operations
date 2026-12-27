# HRM · Onboarding

HRM · Onboarding helps HR Onboarding take a new hire from the accepted offer to the end of the first week with a plan that has times, steps, and people in charge, so that the new hire is ready to work on day one. The module combines planning for one person or a whole batch, work assignment through tickets with accept/decline, expected results for each party, time status and overdue detection calculated by the system, the new hire portal, OCR, and document checks.

> The documents follow `docs-templates/templates`up to **step 7 – ready to code** (requirements, IA, C4 C1–C4 + arc42, database + API, folder structure, UML, traceability, specs). Stack decided on 2026-11-22: ASP.NET Core .NET 10 + React 19, one person. The older documents ([scope](scope.md), [PRD](onboarding-prd.md), [user stories](user-stories.md), [INVEST](invest-requirements.md), [IA](information-architecture.md), [original requirements](01-requirements.md)) are kept; the set `docs/` reuses their IDs (`F-ONB`, `UC-ONB`, `US-ONB`, `BR-ONB`, `P/D/M-ONB`).

## 1. Requirements — INVEST, Use Cases, and Acceptance Criteria

Requirements define what HRM · Onboarding must do, who uses it, the value delivered, and the observable conditions of success. User stories are reviewed with INVEST and mapped to use cases and acceptance criteria.

### 1.1 Product mind map

![HRM mind map](../product-mindmap.svg)

### 1.2 INVEST requirements

The V1 backlog includes 36 user stories (Must 17 / 83 SP · Should 12 / 57 · Could 6 / 26 · Won't 1 / 5) covering planning, coordination, time and overdue items, case documents, the experience of the parties, AI support, and traceability.

| Criterion       | Meaning in HRM · Onboarding |
| --------------- | --------------------------- |
| **Independent** | The process engine (US-ONB-18) is the base; other stories depend only on the engine or on one stated story |
| **Negotiable**  | Reminder and Due soon thresholds, OCR confidence, and the acceptance deadline are configuration |
| **Valuable**    | Each story is linked to a goal G1–G8 or a control risk |
| **Estimable**   | Fibonacci story points; 8 SP stories have a proposed split |
| **Small**       | No story > 8 SP |
| **Testable**    | Observable acceptance criteria with API error codes |

```text
US-ONB-01, 18, 20, 27, 34          Planning (process, steps, values per person, checklist, change of D0)
US-ONB-02, 03, 15, 16, 21–26, 29   Coordination (tickets, assignment, accept/decline, expected results, publishing)
US-ONB-04, 41                      Time (D-1 readiness, time status, overdue)
US-ONB-06–10                       Case, documents, letters
US-ONB-05, 11–14, 17, 31, 32       Experience of the parties
US-ONB-19, 30, 33                  AI support
US-ONB-28, 40                      Traceability, closing the case
```

The complete story-level review is maintained in [INVEST Requirements](docs/08-invest-requirements.md).

### 1.3 Use cases

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR Onboarding"])
        adm(["HR Admin"])
        nh(["New hire"])
        mg(["Manager / Buddy"])
        so(["Support staff / lead"])
    end

    subgraph system["HRM · Onboarding — System Boundary"]
        direction LR
        hrC["<b>HR Onboarding</b><br/><br/>UC-ONB-01 · 07 · 08 · 10 · 11 · 12<br/>UC-ONB-13 · 14 · 15 · 17"]
        admC["<b>HR Admin</b><br/><br/>UC-ONB-05 · 06"]
        nhC["<b>New hire</b><br/><br/>UC-ONB-04 · 16 · 18"]
        mgC["<b>Manager / Buddy</b><br/><br/>UC-ONB-09 · 16 · 18"]
        soC["<b>Support staff / lead</b><br/><br/>UC-ONB-03 · 14 · 16 · 18"]
    end

    hr --> hrC
    adm --> admC
    nh --> nhC
    mg --> mgC
    so --> soC

    classDef actor fill:#666,color:#fff,stroke:#333
    classDef primary fill:#1168bd,color:#fff,stroke:#0b4f9e
    class hr,adm,nh,mg,so actor
    class hrC,admC,nhC,mgC,soC primary
    style roles fill:#fff,stroke:#bbb,stroke-dasharray:5 5
    style system fill:#f8fbff,stroke:#1168bd,stroke-dasharray:5 5
```

For detailed actors, permissions, and business flows, see [Actors, roles, and use cases](docs/03-use-cases.md).

### 1.4 Roles and permissions

| Capability | HR | HR Admin | New hire | Manager | Support staff / lead |
| ---------- | -- | -------- | --------- | ------- | -------------------- |
| Create, publish, change D0 of a process | Yes | No | No | No | No |
| Assign, create tickets | Yes | No | No | No | No |
| Accept / decline / assign tickets | No | No | No | Own | Own / own dept |
| Mark expected results as done | All | Assigned | Own (confirm) | Assigned | Assigned / dept |
| Submit documents | On behalf | On behalf | Own | No | No |
| Confirm documents, verify originals | No | Yes | No | No | No |
| View document photos | Yes | Yes | Own | No | C&B: the part needed |
| Shared tracking, internal channel | Yes | Yes | Shared channel | Yes | Yes |

The backend must enforce role plus data scope (Own / Team / Mentee / Assigned / Dept / All); hiding frontend controls serves UI/UX only.

## 2. Information Architecture, Screen Hierarchy, and UI/UX

### 2.1 Information architecture

```text
Public
└── Sign in (SSO · temporary account for new hires)

Authenticated
├── HR Onboarding: Overview · Process list · Process editor · Cases · Orientation · Templates
├── HR Admin: Review queue · Document review, verification
├── Support staff / lead: Ticket inbox · Execution ticket details
├── Shared: Shared tracking screen
├── New hire: Portal (next task, submit documents, policies, schedule, contract, quiz)
├── Manager: New hires of the team · Integration plan
└── 403 / 404
```

### 2.2 Screen hierarchy

HR goes from the process list into the editor: the preparation checklist is at the top, the step timeline as a stepper in the middle, documents and the assistant in the right column; assignment, ticket creation, and new hires open in drawers. The back office works in the ticket inbox; a new hire sees only the own portal; all parties meet on the shared tracking screen.

Detailed screen IDs, user flows, screen states, accessibility rules, and API mappings are maintained in [Information Architecture](docs/04-information-architecture.md).

### 2.3 Current UI prototype

Prototype: [module by role](prototype/module/index.html) (dropdown "View as role", 8 roles).
React version: `hrm/src/hrm-web` (routes and components: [docs/04-information-architecture.md](docs/04-information-architecture.md#react-implementation-hrm-web)).

#### Process list (HR)

![Process list](docs/images/hr-onboarding/02-processes.png)

#### Process editor — stepper with an overdue step (HR)

![Process editor](docs/images/hr-onboarding/02b-process-editor.png)

#### Ticket inbox (IT)

![Ticket inbox](docs/images/back-office/01-ticket-inbox.png)

#### New hire portal

![New hire portal](docs/images/new-hire/01-portal.png)

#### Shared tracking screen

![Shared tracking](docs/images/common/01-tracker.png)

## 3. C4 Architecture

This README presents only C1–C3. C4 Level 4 and detailed UML belong to step 6 and are not written yet.

### C1 — System Context

```mermaid
flowchart LR
    hr(["HR, HR Admin"])
    nh(["New hire"])
    so(["Manager, support"])
    sys["HRM · Onboarding<br/><i>[Software System]</i><br/>Plan by step, tickets, deadlines, new hire cases"]
    ext["SSO · Email/Teams · eHiring · OCR/AI<br/><i>[External]</i>"]
    hr -- "plans, publishes, checks" --> sys
    nh -- "submits documents, confirms" --> sys
    so -- "receives tickets, marks as done" --> sys
    sys -- "authentication, notifications, OCR" --> ext
    style sys fill:#1168bd,color:#fff
    style ext fill:#999,color:#fff
```

### C2 — Container

```mermaid
flowchart TB
    user(["Users"])
    subgraph platform["HRM [Software System Boundary]"]
        web["React SPA<br/><i>hrm-web</i>"]
        api["HRM Backend API<br/><i>ASP.NET Core</i>"]
        worker["Worker<br/><i>.NET</i>"]
        db[("Database<br/><i>PostgreSQL, schema hrm</i>")]
        fs[("File Storage<br/><i>encrypted</i>")]
    end
    user --> web -- "REST / JSON" --> api
    api --> db
    worker --> db
    api --> fs
    style web fill:#1168bd,color:#fff
    style api fill:#1168bd,color:#fff
    style worker fill:#1168bd,color:#fff
    style db fill:#1168bd,color:#fff
    style fs fill:#1168bd,color:#fff
```

### C3 — Component

```mermaid
flowchart LR
    api["HTTP API"] --> iam["Identity & Access"]
    api --> plan["Onboarding Planning"]
    api --> asg["Assignment & Outcomes"]
    api --> tk["Ticket Platform M3"]
    api --> docs["Case Documents"]
    plan --> clk["Due & Time Status"]
    asg --> clk
    tk --> clk
    docs --> ai["AI Gateway"]
    tk --> led["Asset Ledger"]
    style clk fill:#0b4f9e,color:#fff
    style plan fill:#0b4f9e,color:#fff
```

Complete documentation: [C4 Architecture](docs/architecture/c4/README.md) and [arc42 Architecture Handbook](docs/architecture/arc42/README.md).

## 4. Database Diagrams and API Contract

### 4.1 Database diagrams

```mermaid
erDiagram
    onb_process ||--o{ onb_process_person : includes
    onb_process ||--o{ onb_step : has
    onb_process_person ||--o| onb_case : opens
    onb_step ||--o{ onb_outcome : requires
    onb_step |o--o| tkt_ticket : assigned_via
    onb_case ||--o{ onb_document : collects
    onb_process {
        bigint id PK
        date start_date
        varchar status
    }
    onb_step {
        bigint id PK
        bigint process_id FK
        int day_offset
        timestamptz due_at
        varchar owner_status
    }
    onb_outcome {
        bigint id PK
        bigint step_id FK
        timestamptz due_at
        timestamptz completed_at
    }
```

See the [detailed database diagram](docs/DATABASE.md) and [data model](docs/05-data-model.md). PostgreSQL 18, schema `hrm`, EF Core migrations (ADR-004, ADR-013); SQL is generated from migrations in Sprint 1.

### 4.2 OpenAPI API documentation

```text
54 paths
61 operations
Bearer JWT (SSO; temporary account for new hires)
RFC 7807 Problem Details; 422 with the list of violated rules
```

- [OpenAPI specification](docs/api/openapi.yaml)
- [API documentation and sample calls](docs/api/README.md)

## 5. Frontend and Backend Folder Structures

Xem [Folder structure](docs/07-folder-structure.md): React SPA `hrm/src/hrm-web` (feature folder, `VITE_API_MODE` mock/http) and modular monolith `hrm/src/HRM.slnx` (`HRM.Api`, `HRM.Onboarding`, `HRM.Offboarding`, `HRM.TicketManagement`, …).

## 6. Detailed Class and Sequence Design

See [UML](docs/architecture/uml/README.md) (class, sequence, API traceability) and [C4 Code](docs/architecture/c4/04-code.md). Traceability: [master-traceability](docs/traceability/master-traceability.md). Coding plan: [09-step-7-readiness](docs/09-step-7-readiness.md); detailed specs: [specs](docs/specs/README.md) (Sprints 2–4: FEAT-ONB-001, FEAT-ONB-002, AGT-ONB-001).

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
- [x] Write non-functional requirements (thresholds still proposed)
- [x] Design the information architecture and screen permissions
- [x] Design the screen hierarchy, task flows, and UI states
- [x] Build the UI prototype for each role
- [x] Convert ver-2 prototype to React UI components and pages (`hrm/src/hrm-web`, mock data)
- [x] Design the C4 System Context, Container, Component
- [x] Write the arc42 documentation (stack decided: ASP.NET Core + React + PostgreSQL)
- [x] Design the database schema and data relationships (design only, no SQL yet)
- [x] Write the API documentation in OpenAPI
- [x] Design the frontend and backend folder structures
- [x] Design class diagrams and sequence diagrams
- [x] Create traceability between requirements, screens, API, and database
- [x] Write detailed specs (Sprint 2–4: FEAT-ONB-001, FEAT-ONB-002, AGT-ONB-001)
- [ ] Build the backend and APIs
- [ ] Write unit tests and API integration tests
- [ ] Connect the frontend to the API
