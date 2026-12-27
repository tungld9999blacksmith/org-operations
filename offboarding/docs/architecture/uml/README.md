# Detailed UML — HRM · Offboarding

> **Status:** Step 6 — code-level design for ASP.NET Core (.NET 10) + React; no backend code yet

The process engine (steps, results, prep tasks, due dates), ticket M3, AI Gateway, and pipeline are shared with Onboarding — see [UML Onboarding](../../../../onboarding/docs/architecture/uml/README.md). This document describes only the specific parts.

| Document | Content |
|---|---|
| [Class diagrams](01-class-diagrams.md) | LWD-based offboarding case, Handover |
| [Sequence diagrams](02-sequence-diagrams.md) | Create a case from the asset ledger, change the LWD, item response, clearance, closing |
| [Remaining class diagrams](03-additional-class-diagrams.md) | Resignation, Recovery, Clearance & Settlement, Exit interview, Privacy Filter |
| [API traceability and sequences](03-api-traceability.md) | 53 operations → use case, owner, authorization, runtime patterns S01–S07 |
| [Master traceability](../../traceability/master-traceability.md) | Requirements mapped across screens, C4, API, database, modules, and tests |
| [Folder structure](../../07-folder-structure.md) | Target frontend and backend structure |

## Relationship to C4 and arc42

- C4 Level 3 describes architectural components and their major responsibilities.
- C4 Level 4 ([04-code](../c4/04-code.md)) describes code-level dependency patterns.
- UML documents classes, methods, and call order.
- The arc42 Runtime View ([06](../arc42/06-runtime-view.md)) provides broader system-wide runtime scenarios.

The [API specification](../../api/openapi.yaml) is the source of truth for HTTP paths, requests, responses, and the security scheme.
