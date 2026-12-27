# C3 — Component — HRM Backend API (Offboarding part)

> **Purpose:** show how the backend is decomposed into components and their dependencies.

```mermaid
flowchart TB
    subgraph rt["HRM Backend API [Container]"]
        direction TB
        api["HTTP API<br/><i>[Component]</i>"]
        identity["Identity & Access<br/><i>[Component]</i><br/>roles, scope"]
        privacy["Privacy Filter<br/><i>[Component]</i><br/>hides debts, settlement, exit interview"]
        resign["Resignation<br/><i>[Component]</i><br/>requests, earliest LWD, approval, withdrawal"]
        planning["Offboarding Planning<br/><i>[Component]</i><br/>LWD-based cases, steps, checklist, publishing, closing"]
        coord["Assignment & Outcomes<br/><i>[Component — shared with Onboarding]</i>"]
        handover["Handover<br/><i>[Component]</i><br/>items, recipients, transfer sessions"]
        recovery["Recovery<br/><i>[Component]</i><br/>asset return, account locking, email forwarding"]
        settle["Clearance & Settlement<br/><i>[Component]</i><br/>clearance, settlement input, documents"]
        exit["Exit Interview<br/><i>[Component]</i>"]
        ticket["Ticket Platform (M3)"]
        clock["Due & Time Status<br/><i>[shared]</i>"]
        ledger["Asset Ledger<br/><i>[shared]</i>"]
        aigw["AI Gateway<br/><i>[shared]</i>"]
        audit["Audit Log"]
        persistence["Persistence"]
    end

    web["Web Frontend"]
    db[("Database")]

    web --> api
    api --> identity
    api --> privacy
    api --> resign & planning & coord & handover & recovery & settle & exit
    resign --> planning
    planning --> ledger
    planning --> ticket
    coord --> ticket
    recovery --> ledger
    recovery --> ticket
    planning & coord & recovery & settle --> clock
    settle --> aigw
    handover --> aigw
    resign & planning & coord & handover & recovery & settle & exit & ledger & clock --> persistence
    planning -.->|"events"| audit
    recovery -.->|"events"| audit
    settle -.->|"events"| audit
    audit --> persistence
    persistence --> db

    style api fill:#1168bd,color:#fff
    style planning fill:#0b4f9e,color:#fff
    style recovery fill:#0b4f9e,color:#fff
    style settle fill:#0b4f9e,color:#fff
    style privacy fill:#0b4f9e,color:#fff
```

## Component catalog

| Component | Owns | Does not own |
|---|---|---|
| Resignation | Requests, reasons, earliest LWD (BR-OFB-01, 02), approval by step, withdrawal | Offboarding cases |
| Offboarding Planning | Cases for one/several people, LWD-based steps, checklist, publishing checks (BR-OFB-19), closing (BR-OFB-15) | Ticket lifecycle |
| Assignment & Outcomes | As in Onboarding: assignment, expected results (BR-OFB-18) | — |
| Handover | Items, confirmation status, transfer sessions, manager confirmation | Project content (D-OFB-04) |
| Recovery | Recovery items from the asset ledger, condition, account locking schedule (BR-OFB-06, 07) | Target IT systems |
| Clearance & Settlement | Clearance (BR-OFB-08), settlement input, figures calculated by code (BR-OFB-12, 13), documents | Payroll |
| Exit Interview | Answers, anonymous reports (BR-OFB-16) | — |
| Privacy Filter | Removes debts, settlement, exit interview, and internal channel fields from responses by role | Business decisions |
| Shared | Due & Time Status, Ticket M3, Asset Ledger, AI Gateway, Audit, Persistence — see [C3 Onboarding](../../../../onboarding/docs/architecture/c4/03-component.md) | |

## Dependency Flow

HTTP API → Identity & Access → business components → Persistence. Read responses go through the Privacy Filter before they are returned. An LWD change goes through Offboarding Planning, which calls Due & Time Status to recalculate every due date and Recovery to move the account locking schedule in the same transaction.

## The Privacy Filter is a separate component

The shared progress screen, messages, and notifications mix data from several parties. Filtering in one single place prevents debts, settlement, and exit interview from leaking through a forgotten endpoint (NFR-SEC-02).

## Implementation mapping (ADR-002, 013, 014)

| Component | Project / folder |
|---|---|
| Resignation | `Modules/Offboarding/Features (Resignations)` |
| Offboarding Planning | `Modules/Offboarding/Features (Cases)`, `Steps`, `Preparation` (engine `Shared/HRM.ProcessKernel`) |
| Assignment & Outcomes | `Modules/Offboarding/Features (Outcomes)` + shared engine |
| Handover | `Modules/Offboarding/Features (Handover)` |
| Recovery | `Modules/Offboarding/Features (Recovery)` |
| Clearance & Settlement | `Modules/Offboarding/Features (Clearance)`, `Settlement`, `Documents`; Payroll export `Modules/Offboarding/Infrastructure/Payroll` (`IPayrollExport`) |
| Exit Interview | `Modules/Offboarding/Features (ExitInterviews)` |
| Privacy Filter | `Modules/Offboarding/Common/Privacy` (`IPrivacyFilter`, `PrivacyBehavior`) |
| Shared | `Shared/HRM.SharedKernel`, `Shared/HRM.ProcessKernel`, `Shared/HRM.Platform.Abstractions`, `Platform/*`, `Modules/TicketManagement`, `Modules/Assets` (Interfaces) |

Details: [07-folder-structure](../../07-folder-structure.md) · [C4 Level 4](04-code.md).

**Next:** [C4 — Code](04-code.md).
