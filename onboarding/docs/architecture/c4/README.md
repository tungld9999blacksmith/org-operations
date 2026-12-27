# C4 Model — HRM · Onboarding

> **Status:** Architecture baseline (stack decided 2026-11-22: React + ASP.NET Core API) · **Audience:** developers, reviewers, and maintainers

The documentation proceeds from the outside in. Every node has a **name**, **type** (`Person`, `Software System`, `Container`, `Component`), technology where relevant, and a short description.

```mermaid
flowchart LR
    C1["C1 · System Context<br/><small>Who uses the system?</small>"]
    C2["C2 · Container<br/><small>What runtime units make up the system?</small>"]
    C3["C3 · Component<br/><small>How is the backend decomposed?</small>"]
    C4["C4 · Code<br/><small>Core feature</small>"]
    C1 --> C2 --> C3 --> C4
```

| Level | Document | Scope |
|---|---|---|
| C1 | [System Context](01-system-context.md) | 5 user groups; SSO, Email/Teams, eHiring, OCR/AI, LMS |
| C2 | [Container](02-container.md) | React SPA, `hrm-api` (API + background jobs), PostgreSQL, Redis, file storage (shared by HRM) |
| C3 | [Component](03-component.md) | Components of the Backend API that serve Onboarding |
| C4 | [Code](04-code.md) | Publish a process; complete an equipment ticket |

## Implementation Status

| Unit | Actual status |
|---|---|
| React SPA | PROTOTYPE ONLY — `hrm/src/hrm-web`, sample data |
| hrm-api | NOT STARTED — skeleton `HRM.slnx`, Aspire, PostgreSQL, Redis available |
| Background jobs | NOT STARTED (run in hrm-api, ADR-015) |
| Database | Schema design only ([05-data-model.md](../../05-data-model.md)) |
| File Storage | Not started |

## Color Conventions

- Dark blue: the primary unit being described.
- Light blue: a neighboring element in the same system.
- Gray: a user or element outside the boundary being zoomed.
- Dashed line: a Software System or Container boundary.

See also: [Use Case Diagram](../../03-use-cases.md#use-case-diagram) · [arc42](../arc42/README.md).
