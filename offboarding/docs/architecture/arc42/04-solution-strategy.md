# 4. Solution Strategy

## 4.1 Strategy in One Sentence

Offboarding reuses the process engine, Due & Time Status, Ticket M3, and asset ledger of HRM; everything tied to the LWD (due dates, locking time, payment deadline) is calculated in the backend, and every response goes through a privacy filter before it reaches the user.

## 4.2 Goal-to-Solution Mapping

| Goal | Strategy |
|---|---|
| QG-1 On time by LWD | `dueAt` calculated from the LWD; an LWD change recalculates in one transaction; a Worker alerts about accounts open after the LWD and about the payment deadline |
| QG-2 Privacy | One Privacy Filter for responses, messages, and notifications; exit interview only as a summary |
| QG-3 Traceability | Append-only audit; every handover, recovery, and clearance confirmation records the person and time |
| QG-4 No false sense of safety | Clearance has a separate status `NO_RESPONSE` ; account locking is done only when IT confirms |
| QG-5 Easy to use | Separate leaver portal and handover screen; the leaver sees "Behind schedule" instead of internal details |
| GO1, GO2 | Recovery list loaded from the asset ledger; locking ticket timed at the end of the LWD |
| GO3 | Settlement input collected automatically; alert when 3 days are left |

## 4.3 Dependency Direction

```mermaid
flowchart LR
    ui["Web Frontend<br/><i>Presentation</i>"]
    api["HTTP API<br/><i>Transport</i>"]
    access["Identity & Access<br/>+ Privacy Filter<br/><i>Security policy</i>"]
    domain["Resignation, Planning, Handover,<br/>Recovery, Settlement<br/><i>Business rules</i>"]
    persistence["Persistence"]
    db[("Database")]
    ui --> api --> access --> domain --> persistence --> db
    style domain fill:#1168bd,color:#fff
```

The frontend does not hide private data in place of the backend; business components do not filter by role outside the Privacy Filter.

## 4.4 Technology Decisions

Stack: React SPA + ASP.NET Core API + PostgreSQL, one container `hrm-api` (ADR-001, 002, 004, 013–017). ADR-001…008 are shared (see [Onboarding](../../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md)); the specific decisions ADR-009…012 are in [section 9](09-architecture-decisions.md).
