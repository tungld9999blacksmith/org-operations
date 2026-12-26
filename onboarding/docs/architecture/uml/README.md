# Detailed UML — HRM · Onboarding

> Design status: TARGET V1 · Implementation status: PARTIAL (FEAT-ONB-001 backend implemented; other diagrams describe the target design)

Mermaid renders these files on GitHub and in VS Code. Where Mermaid has no matching UML notation, the file says which notation it approximates.

| Diagram | File | Answers |
|---|---|---|
| Use case | [03-use-cases.md § Use Case Diagram](../../03-use-cases.md#use-case-diagram) | Who uses which function, and where the system boundary is |
| Package | [06-package-diagram.md](06-package-diagram.md) | How backend and frontend code is grouped and which way dependencies go |
| Class | [01-class-diagrams.md](01-class-diagrams.md) | Process engine, Processes (setup, publish), Execution tickets (M3) |
| Class (remaining) | [03-additional-class-diagrams.md](03-additional-class-diagrams.md) | Documents and portal, tracking and mail, templates and integration plan, AI Gateway, shared pipeline |
| Sequence | [02-sequence-diagrams.md](02-sequence-diagrams.md) | Publish, change D0, complete an issuance ticket, decline a ticket, complete an outcome — with error paths |
| API traceability | [03-api-traceability.md](03-api-traceability.md) | 61 operations → use case, owner, authorization, runtime patterns S01–S08 |
| State machine | [04-state-machine-diagrams.md](04-state-machine-diagrams.md) | Lifecycle of every model with a status |
| Activity | [05-activity-diagrams.md](05-activity-diagrams.md) | Steps, decisions and parallel work in the main business flows |
| ERD | [DATABASE.md](../../DATABASE.md) | Tables and relations |
| Deployment | [arc42 §7](../arc42/07-deployment-view.md) | Nodes, containers and network |

Related: [master traceability](../../traceability/master-traceability.md) · [folder structure](../../07-folder-structure.md) · [permissions](../../permissions.md) · [threat model](../../security/threat-model.md) · [test strategy](../../testing/test-strategy.md) · [Redis usage (all modules)](../../../../architecture/redis-usage.md)

## Relationship to C4 and arc42

- C4 Level 3 describes architectural components and their major responsibilities.
- C4 Level 4 ([04-code](../c4/04-code.md)) describes code-level dependency patterns.
- UML documents classes, methods, call order and lifecycles.
- The arc42 Runtime View ([06](../arc42/06-runtime-view.md)) provides broader system-wide runtime scenarios.

The [API specification](../../api/openapi.yaml) is the source of truth for HTTP paths, requests, responses, and the security scheme.
