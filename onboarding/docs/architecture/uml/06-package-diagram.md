# Package Diagram — HRM backend and Onboarding module

> Design status: TARGET V1 · Implementation status: IMPLEMENTED for the project graph (read from the `.csproj` files on 2026-12-26); Onboarding internal layers PARTIAL

Shows how the code is grouped and which way dependencies go. The project graph in §1 is the real one. The rules in §3 are targets for `HRM.ArchitectureTests`; that project exists but has no tests yet (2026-12-26), so today they are enforced only by the project references and code review. Component responsibilities are in [C4 Level 3](../c4/03-component.md); folder conventions in [07-folder-structure.md](../../07-folder-structure.md).

## 1. Solution projects (`src/HRM.slnx`)

```mermaid
flowchart TB
    subgraph host["Host"]
        api["HRM.Api"]
        sd["HRM.ServiceDefaults"]
        apphost["HRM.AppHost (Aspire, dev only)"]
    end
    subgraph modules["Modules"]
        onb["HRM.Onboarding"]
        ofb["HRM.Offboarding"]
        tkt["HRM.TicketManagement"]
        ci["HRM.ComplianceInspection"]
        other["HRM.IdentityAccess · Organization · Assets · Notifications · Assistant · TeamsIntegration"]
    end
    subgraph platform["Platform"]
        infra["HRM.Platform.Infrastructure"]
        ai["HRM.Platform.AI"]
        pers["HRM.Platform.Persistence"]
    end
    subgraph shared["Shared"]
        abs["HRM.Platform.Abstractions"]
        pk["HRM.ProcessKernel"]
        sk["HRM.SharedKernel"]
        common["HRM.Common"]
    end

    api --> sd
    api --> infra
    api --> ai
    api --> onb
    api --> ofb
    api --> tkt
    api --> ci
    api --> other
    onb --> sk
    onb --> abs
    onb --> pers
    onb --> pk
    infra --> abs
    infra --> pers
    ai --> abs
    pers --> abs
    pers --> common
    abs --> sk
    pk --> sk
```

`HRM.Api` is the only project that references every module; modules never reference each other.

## 2. Inside `HRM.Onboarding`

```mermaid
flowchart LR
    subgraph onbmod["HRM.Onboarding"]
        features["Features/ — one folder per vertical slice (CreateProcess, PublishProcess, …): endpoint + command/query + handler + validator"]
        common2["Common/ — request bodies, responses, mappers, errors, access rules, validation"]
        domain["Domain/ — OnboardingProcess, OnboardingCase, ProcessStep, StepVariant, PrepTask, ProcessPerson, DueDateCalculator, WorkSchedule, repositories (interfaces)"]
        infra2["Infrastructure/Persistence — EF Core mapping onb_*, repository implementations"]
        iface["Interfaces/ — OnboardingOptions, contracts other modules may call"]
        module["OnboardingModule.cs — registration"]
    end
    features --> common2
    features --> domain
    common2 --> domain
    infra2 --> domain
    module --> features
    module --> infra2
```

## 3. Dependency rules

| Rule | Why | To be enforced by |
|---|---|---|
| A module references only `Shared/*` and `HRM.Platform.Persistence`, never another module or `HRM.Platform.Infrastructure` | Modules can be split or replaced; infrastructure is chosen by the host | `HRM.ArchitectureTests` |
| `Domain/` references nothing outside `HRM.SharedKernel` | Business rules stay testable without EF Core or ASP.NET | `HRM.ArchitectureTests` |
| Cross-module calls go through the outbox (ADR-026) or an interface in the callee's `Interfaces/` | No shared tables, no hard foreign keys between modules (us-002.entity: `source_module`, `source_ref`) | Code review, architecture test |
| Only `HRM.Platform.Infrastructure` references `StackExchange.Redis`, `AWSSDK.S3`, `Microsoft.Graph` | Adapters behind `HRM.Platform.Abstractions` | `HRM.ArchitectureTests` |
| `HRM.Platform.AI` is the only place that calls a model | Masking and logging in one place (NFR-AI-01, 02) | `HRM.ArchitectureTests` |

## 4. Frontend (`src/hrm-web`)

```mermaid
flowchart LR
    app["app/ — shell, router"] --> mods["modules/onboarding · offboarding · tickets"]
    mods --> sharedw["shared/ — api client, generated api-models.ts, ui components (hrm-*)"]
    subgraph onbweb["modules/onboarding"]
        routes["routes.ts"] --> feats["features/* /presentation"]
        feats --> hooks["hooks/"]
        hooks --> services["services/ (process.store.ts — mock store today)"]
        services --> apiw["api/ (*.api.ts — not written yet)"]
        services --> mocks["mocks/ (sample data)"]
    end
```

Generated API types are imported only through `modules/<module>/api/*.api.ts` ([CLAUDE.md §12.1](../../../../CLAUDE.md)).
