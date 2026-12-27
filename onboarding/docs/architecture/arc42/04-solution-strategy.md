# 4. Solution Strategy

## 4.1 Strategy in One Sentence

One ASP.NET Core backend, a modular monolith, is the only trust boundary: it authorizes by role and scope, calculates deadlines and time status, coordinates tickets through the M3 platform, and uses AI only through a gateway that masks data; the frontend only displays.

## 4.2 Goal-to-Solution Mapping

| Goal | Strategy |
|---|---|
| QG-1 On time | A single Due & Time Status component; stores `dueAt` when D0 is set/changed, calculates `timeStatus` by the server clock; the Worker runs reminders with stored state (ADR-006) |
| QG-2 Security | Authorization policies in the API (role + scope); temporary accounts for new hires; encrypted files; a log entry for each photo view |
| QG-3 Traceability | Append-only audit log for every write command; exported documents record the creator and an AI flag |
| QG-4 Safe AI | AI Gateway: masks data, stores suggestions, writes data only when a person clicks Apply; manual entry as fallback (ADR-007) |
| QG-5 Easy to use | One app shell, screens by role; design system `hrm-`; responsive new hire portal |
| G1, G7 | Tickets with an acceptance deadline, reminders, escalation; D-1 readiness board |
| G8 | Process for several people, steps generated from a template, variants per person |

## 4.3 Dependency Direction

```mermaid
flowchart LR
    ui["Web Frontend<br/><i>Presentation</i>"]
    api["HTTP API<br/><i>Transport</i>"]
    access["Identity & Access<br/><i>Security policy</i>"]
    domain["Onboarding, Ticket M3,<br/>Due & Time Status<br/><i>Business rules</i>"]
    persistence["Persistence<br/><i>Repository / transaction</i>"]
    db[("Database")]
    ui --> api --> access --> domain --> persistence --> db
    style domain fill:#1168bd,color:#fff
```

The frontend holds no business rules and calculates no deadlines; the HTTP API does not query the database directly; business components do not know HTTP; Persistence contains no rules.

## 4.4 Technology Decisions

| Layer | Technology | ADR |
|---|---|---|
| Frontend | React 19, TypeScript, Vite, Tailwind v4, shadcn, React Router 7, TanStack Query | ADR-001 |
| API | ASP.NET Core .NET 10, controller, `ProblemDetails`, OpenAPI | ADR-002, 003 |
| Application | MediatR 15 (requests by `operationId`), FluentValidation 12 | ADR-014 |
| Data | PostgreSQL 18.7, EF Core 10 + Npgsql, versioned migrations | ADR-004, 013 |
| Cache, locks | Redis 8.10.3 | ADR-015 |
| Background jobs | `BackgroundService` trong `hrm-api` | ADR-015 |
| Authentication | OIDC + JWT bearer; temporary accounts for new hires | ADR-016 |
| Testing | xUnit, Testcontainers, NetArchTest, Vitest, Playwright | ADR-017 |
| Development, deployment | .NET Aspire (dev), Docker Compose (production) | ADR-015 |

Tickets through M3 (ADR-005); time status calculated in the backend (ADR-006); AI Gateway (ADR-007); encrypted object storage (ADR-008). See [09-architecture-decisions.md](09-architecture-decisions.md).

## 4.5 Strategy for a single developer

- **Few deployment units:** one container `hrm-api` holds the API, the static SPA, and the background jobs (ADR-015).
- **Contract that generates code:** TypeScript types are generated from `openapi.yaml`; MediatR request names equal `operationId` (ADR-014).
- **Shared engine:** Onboarding is built first; Offboarding reuses the process engine, the editor screen, and the tracking screen (ADR-009) and adds only the LWD configuration.
- **Automated checks:** integration tests with a real PostgreSQL, architecture tests, CI on every push (ADR-017).
- **Vertical slices:** each sprint finishes one group of stories from DB → API → UI, see [09-step-7-readiness](../../09-step-7-readiness.md).
