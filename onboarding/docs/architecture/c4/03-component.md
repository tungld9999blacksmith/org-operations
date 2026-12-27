# C3 — Component — HRM Backend API (Onboarding part)

> **Purpose:** show how the backend is decomposed into components and their dependencies.

```mermaid
flowchart TB
    subgraph rt["HRM Backend API [Container]"]
        direction TB
        api["HTTP API<br/><i>[Component]</i><br/>Endpoints, validation, Problem Details"]
        identity["Identity & Access<br/><i>[Component]</i><br/>SSO, temporary accounts, roles, data scope"]
        planning["Onboarding Planning<br/><i>[Component]</i><br/>Templates, processes, steps, values per person,<br/>preparation checklist, publishing"]
        coord["Assignment & Outcomes<br/><i>[Component]</i><br/>Assignment, availability, expected results"]
        ticket["Ticket Platform (M3)<br/><i>[Component]</i><br/>Execution tickets, accept/decline, assign"]
        clock["Due & Time Status<br/><i>[Component]</i><br/>Working calendar, dueAt, timeStatus, reminders"]
        docs["Case Documents<br/><i>[Component]</i><br/>Cases, documents, OCR, verification"]
        portal["New-hire Portal<br/><i>[Component]</i><br/>Tasks of the new hire, data consent"]
        comms["Messaging & Mail<br/><i>[Component]</i><br/>Letters, shared tracking channels"]
        aigw["AI Gateway<br/><i>[Component]</i><br/>Masks data, calls OCR/AI, stores suggestions"]
        ledger["Asset Ledger<br/><i>[Component]</i><br/>Asset ledger (shared with Offboarding)"]
        audit["Audit Log<br/><i>[Component]</i>"]
        persistence["Persistence<br/><i>[Component]</i><br/>Repositories, transactions"]
    end

    web["Web Frontend<br/><i>[Container]</i>"]
    db[("Database<br/><i>[Container]</i>")]
    ext["OCR / AI"]

    web --> api
    api --> identity
    api --> planning
    api --> coord
    api --> ticket
    api --> docs
    api --> portal
    api --> comms
    planning --> clock
    coord --> clock
    ticket --> clock
    planning --> ticket
    coord --> ticket
    ticket --> ledger
    docs --> aigw
    planning --> aigw
    aigw --> ext
    planning & coord & ticket & docs & portal & comms & ledger & clock --> persistence
    planning -.->|"events"| audit
    coord -.->|"events"| audit
    ticket -.->|"events"| audit
    docs -.->|"events"| audit
    audit --> persistence
    persistence --> db

    style api fill:#1168bd,color:#fff
    style planning fill:#0b4f9e,color:#fff
    style coord fill:#0b4f9e,color:#fff
    style clock fill:#0b4f9e,color:#fff
```

## Component catalog

| Component | Owns | Does not own |
|---|---|---|
| HTTP API | Routes, binding, format validation, mapping errors to Problem Details | Business rules |
| Identity & Access | SSO / temporary account authentication, roles, scope Own/Team/Dept/All | Business data |
| Onboarding Planning | Templates, processes, steps, variants per person, preparation checklist, publish check (BR-ONB-16) | Ticket lifecycle |
| Assignment & Outcomes | Assigning departments/people, availability, expected results, who may mark as done (BR-ONB-15) | Sending email |
| Ticket Platform (M3) | Execution tickets, accept/decline/assign, acceptance deadline (BR-ONB-17) | The onboarding plan |
| Due & Time Status | Calendar of working days, `dueAt`, `timeStatus`, configurable thresholds, reminder schedule (BR-ONB-03, 07, 20) | Notification content |
| Case Documents | New hire cases, documents, OCR fields, flags, verification (BR-DOC-*) | OCR models |
| New-hire Portal | View of the new hire, data consent, confirmations | Data of other people |
| Messaging & Mail | Letter templates, drafts, sending when a person clicks, shared / internal channels | The decision to send |
| AI Gateway | Masks data, calls services, stores suggestions waiting for Apply, AI log (NFR-AI-01) | Writing business data |
| Asset Ledger | Asset ledger per person (input for recovery in Offboarding) | Asset warehouse |
| Audit Log | Append-only records | Technical log |
| Persistence | Repositories, transactions, optimistic concurrency | Business rules |

## Dependency Flow

The HTTP API calls Identity & Access first, then the business component. Business components call Due & Time Status to calculate deadlines, call the Ticket Platform to create/change tickets, raise events for the Audit Log, and touch the Database only through Persistence. The AI Gateway only returns suggestions; business data is always written by the owning component when the user clicks Apply.

## Time status is a separate component

Time status is used on steps, results, preparation tasks, and tickets of both Onboarding and Offboarding. It is kept in one component so that a single place defines the working calendar, the threshold "Due soon" , and the roll-up rules (ADR-006).

## Implementation mapping (ADR-002, 013, 014)

| Component | Project / folder | Notes |
|---|---|---|
| HTTP API | `HRM.Api` (host, middleware, `ProblemDetails`), `Modules/Onboarding/Features/*/*Endpoint.cs` | Thin Minimal API endpoints, call `ISender` |
| Identity & Access | `HRM.Application/Identity`, `Platform/HRM.Platform.Infrastructure/Identity` | `ICurrentActor`, `AuthorizationBehavior`, tables `sys_user_role` |
| Onboarding Planning | `Modules/Onboarding/Features (Processes)`, `Templates`, `Steps`, `Preparation` | Uses the engine `Shared/HRM.ProcessKernel` |
| Assignment & Outcomes | `Modules/Onboarding/Features (Assignment)`, `Outcomes` | |
| Ticket Platform (M3) | `HRM.TicketManagement` | Onboarding calls it through `ITicketGateway` |
| Due & Time Status | `Shared/HRM.Platform.Abstractions/Time`, `HRM.Application/Scheduling` | `IWorkingCalendar`, `DueDateCalculator`, `TimeStatusCalculator` |
| Case Documents | `Modules/Onboarding/Features (Documents)` | |
| New-hire Portal | `Modules/Onboarding/Features (Portal)` | Scope `Own` |
| Messaging & Mail | `Modules/Onboarding/Features (Tracking)`, `Mail`; outbox `Platform/HRM.Platform.Infrastructure/Messaging` | |
| AI Gateway | `Modules/Assistant`, `Platform/HRM.Platform.AI` | |
| Asset Ledger | `Modules/Assets/Domain` | Shared with Offboarding |
| Audit Log | `Platform/HRM.Platform.Persistence/AuditInterceptor` | Written in `SaveChanges` |
| Persistence | `Platform/HRM.Platform.Persistence` (`HrmDbContext`), `Modules/Onboarding/Infrastructure/Persistence` (configured by `onb_*`) | |

Details: [07-folder-structure](../../07-folder-structure.md) · [C4 Level 4](04-code.md).

**Next:** [C4 — Code](04-code.md).
