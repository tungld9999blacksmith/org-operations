# Target Folder Structure — React and ASP.NET Core

> **Scope:** Step 5 · **Status:** TARGET V1 — the existing frontend structure is PROTOTYPE ONLY; the backend only has a solution skeleton
> **Detailed modules:** HRM · Onboarding (including the parts shared with Offboarding and Ticket M3)

This document defines source-code ownership and dependency directions. Stack confirmed on 22/11/2026: ASP.NET Core API (.NET 10) + React; a single developer (ADR-001, 002, 013–017).

## 1. General Principles

1. The UI does not contain authoritative authorization or business rules; the SPA only shows or hides by role.
2. Controllers contain neither SQL nor business logic; each action sends exactly one MediatR request matching `operationId`.
3. Handlers depend on repository and gateway interfaces, not on `HrmDbContext` (exception: the `ReadDb` layer for read queries).
4. Infrastructure implements interfaces defined by Application.
5. A module does not read another module’s tables; it communicates through interfaces in `HRM.Application` (for example `ITicketGateway`, `IAssetLedger`).
6. Resource, DTO, and endpoint names must follow the [API contract](api/openapi.yaml).

## 2. Frontend

### Frontend Mock Strategy

```text
page → features/<x>/api (TanStack Query) → services/http.ts → /api/v1        (target, VITE_API_MODE=http)
page → features/<x>/api (TanStack Query) → mocks/<x>.ts (prototype data)  (dev while the backend is not available, VITE_API_MODE=mock)
```

Hook trong `api/` is the only boundary: a page does not know whether its data comes from a mock or from HTTP. Each sprint moves one feature from the mock store (`src/lib/store.ts`) to API hooks; once every feature has moved, delete `lib/store.ts` and `features/*/data` (TD-04).

### 2.1 Current Structure

```text
hrm/src/hrm-web/src/                     # PROTOTYPE ONLY — sample data, no API calls yet
├── App.tsx, main.tsx, index.css         # ToastProvider + RouterProvider; token HRM
├── app/                                 # router.tsx, app-shell.tsx, roles.ts, demo-clock.ts
├── components/
│   ├── ui/                              # shadcn: button, card, dialog, table, field, sheet
│   └── hrm/                             # status-badge, time-status-badge, primitives, toast, assistant-chat
├── lib/                                 # dates.ts, time-status.ts, store.ts (store mock)
└── features/
    ├── process-engine/                  # shared engine: types, config, engine, mutations, components/
    ├── tracker/                         # shared tracking screen (JourneyTracker)
    ├── onboarding/                      # data/ (mock), pages/ (10 trang), *-config, *-store
    └── offboarding/                     # data/ (mock), pages/ (5 trang), *-config, *-store
```

### 2.2 Target Structure

```text
hrm/src/hrm-web/src/
├── app/                      # router, providers (QueryClient, Auth, Toast), app shell, roles
├── components/
│   ├── ui/                   # shadcn (no business logic)
│   └── hrm/                  # shared HRM components: badge, panel, AiSuggestion, toast
├── services/
│   ├── http.ts               # fetch wrapper: base /api/v1, Bearer token, ProblemDetails → ApiError
│   ├── api-types.ts          # GENERATED FROM openapi.yaml (openapi-typescript) — do not edit by hand
│   ├── auth/                 # OIDC (oidc-client-ts), useCurrentUser, RequireRole
│   └── query-client.ts       # TanStack Query: retry, staleTime, invalidation chung
├── lib/                      # pure functions: dates, format, normalize (no API calls)
├── features/
│   ├── process-engine/       # engine shared by Onboarding + Offboarding (ADR-009)
│   ├── tracker/              # shared tracking screen
│   ├── tickets/              # back-office ticket inbox (M3)
│   ├── onboarding/           # HR Onboarding screens
│   ├── portal/               # new hire portal
│   ├── offboarding/          # HR Offboarding screens
│   ├── leaver-portal/        # leaver portal
│   └── handover/             # handover acceptance
├── mocks/                    # mock adapter (prototype data) — enabled only when VITE_API_MODE=mock
└── test/                     # setup Vitest, MSW handlers, fixture
```

### 2.3 Frontend Responsibilities

| Directory | Term | Responsibility |
|---|---|---|
| `app/` | Composition | Router (lazy routes), providers, app shell, role → menu table |
| `components/ui`, `components/hrm` | Shared components | Reusable UI; no API calls, no knowledge of module business rules |
| `services/` | API client | HTTP, token, map `ProblemDetails`, types generated from OpenAPI |
| `features/` | Feature modules | Pages, own components, query/mutation hooks by `operationId` |
| `features/process-engine` | Shared engine UI | Process/case editor, timeline, outcomes, checklist; receives `ProcessConfig` of the module |
| `mocks/` | Mock adapter | Prototype data for mock mode and tests |

### 2.4 Complete Feature Inventory (Onboarding)

```text
features/process-engine/          # shared (ADR-009)
├── api/                          # getProcess, updateProcess, createStep, updateStep, deleteStep, setStepVariants,
│                                 # assignStep, createStepTicket, createOutcome, completeOutcome, reopenOutcome,
│                                 # createPrepTask, updatePrepTask, listLibraryItems, uploadLibraryItem, listExportedDocuments
├── components/                   # process-editor, step-timeline, step-details, owner-block, ticket-drawer,
│                                 # outcome-list, prep-checklist, library-panel, person-drawer, who-select
├── config.ts, types.ts           # ProcessConfig (D0 / LWD), UI types
└── index.ts
features/onboarding/
├── api/                          # listTemplates, createTemplate, updateTemplate, listProcesses, createProcess,
│                                 # publishProcess, changeProcessStartDate, addProcessPeople, importProcessPeople,
│                                 # getReadinessBoard, getCase, closeCase, listReviewQueue, getDocumentReview,
│                                 # confirmDocumentField, acceptDocument, requestDocumentSupplement,
│                                 # verifyOriginalDocument, createMailDraft, sendMail, createSession, recordAttendance
├── pages/                        # dashboard, case-detail, process-list, process-editor, document-review,
│                                 # sessions, templates
├── onboarding-config.ts          # ProcessConfig cho D0
└── index.ts
features/tickets/                 # ticket-inbox-page (P-ONB-09, 10) — moved from features/onboarding/pages
├── api/                          # listMyTickets, acceptTicket, declineTicket, dispatchTicket, postTicketProgress, completeTicket
└── pages/
features/tracker/                 # JourneyTracker + per-module configuration
└── api/                          # listTrackMessages, postTrackMessage, pinTrackMessage (onboarding)
features/portal/                  # new-hire-portal-page (P-ONB-12…18)
└── api/                          # getMyPortal, recordConsent, uploadDocument, updateDocumentFields, submitDocuments,
                                  # acknowledgePolicy, acknowledgeOutcome, getIntegrationPlan
```

## 3. Backend — Modular monolith, Clean Architecture theo module

### 3.1 Target Solution

```text
hrm/src/
├── HRM.slnx
├── HRM.AppHost/              # Aspire (dev): postgres 18.7, redis 8.10.3, hrm-api, hrm-web (Vite)
├── HRM.ServiceDefaults/      # OpenTelemetry, health check, resilience
├── HRM.Api/                  # HOST: Program.cs, auth, ProblemDetails, OpenAPI, module registration,
│                             #       serves the SPA (wwwroot), BackgroundService
├── HRM.SharedKernel/         # Entity, AggregateRoot, Result/Error, IClock, Actor, TimeStatus, Role
├── HRM.Domain/               # shared domain: ProcessEngine, AssetLedger, Files, AiSuggestion, Calendar
├── HRM.Application/          # shared: pipeline behaviors, Identity, Scheduling, Privacy, Ai, abstractions
├── HRM.Infrastructure/       # HrmDbContext, migrations, audit, outbox, files, email, AI client, jobs
├── HRM.TicketManagement/     # module M3: execution tickets (Domain/Application/Infrastructure/Api)
├── HRM.Onboarding/           # module Onboarding
├── HRM.Offboarding/          # module Offboarding
├── HRM.Tests/                # Unit/, Integration/ (Testcontainers), Architecture/ — chia theo module
├── HRM.Web/                  # Blazor (not part of Onboarding/Offboarding — TD-06)
└── hrm-web/                  # React SPA (ADR-001)
```

### 3.2 Layer Responsibilities

| Layer | Term | Allowed | Not allowed |
|---|---|---|---|
| `HRM.Api`, `HRM.<Module>/Api` | Presentation | Routing, binding, map DTO ↔ request, `ProblemDetails`, auth middleware | DB queries, business rules, `DateTime.Now` |
| `HRM.<Module>/Application`, `HRM.Application` | Application | Handlers, validators, policies, repository/gateway interfaces, transaction coordination | EF Core `DbContext` directly (except ReadDb), external HTTP |
| `HRM.<Module>/Domain`, `HRM.Domain`, `HRM.SharedKernel` | Domain | Entities, aggregates, value objects, rules, `Result` | EF Core, ASP.NET, I/O |
| `HRM.<Module>/Infrastructure`, `HRM.Infrastructure` | Infrastructure | EF Core, Npgsql, Redis, SMTP/Graph, S3, AI client, jobs | Business rules |

### 3.3 Dependency Direction

```mermaid
flowchart LR
    api["HRM.Api (host)"] --> mod["HRM.Onboarding / HRM.Offboarding / HRM.TicketManagement"]
    api --> infra["HRM.Infrastructure"]
    mod --> app["HRM.Application"]
    mod --> dom["HRM.Domain"]
    infra --> app
    app --> dom
    dom --> sk["HRM.SharedKernel"]
    mod -.->|"only through interfaces in HRM.Application"| mod2["another module"]
```

### 3.4 Complete Backend Module Inventory

```text
HRM.SharedKernel/
├── Primitives/        Entity, AggregateRoot, ValueObject, IDomainEvent, Result, Error
├── Time/              IClock, TimeStatus, TimeInfo, IWorkingCalendar
└── Security/          Role, DataScope (Own/Team/Dept/All), Actor

HRM.Domain/
├── ProcessEngine/     ProcessBase, ProcessStep, Outcome, OutcomeAck, PrepTask, StepVariant, OwnerAssignment,
│                      PublishChecker, DueDateCalculator   (shared D0 / LWD — ADR-009)
├── AssetLedger/       AssetLedgerEntry
├── Files/             FileObject
└── Ai/                AiSuggestion

HRM.Application/
├── Behaviors/         LoggingBehavior, AuthorizationBehavior, ValidationBehavior, TransactionBehavior, PrivacyBehavior
├── Identity/          ICurrentActor, IScopeResolver, RoleRequirementAttribute
├── Scheduling/        TimeStatusCalculator, ReminderPolicy (BR-ONB-07)
├── Tickets/           ITicketGateway (gateway to M3)
├── Ai/                IAiGateway, RequestAiSuggestion, ApplyAiSuggestion
├── Privacy/           IPrivacyFilter (ADR-010)
└── Abstractions/      IUnitOfWork, IOutbox, IFileStorage, IEmailSender, IAuditContext

HRM.Infrastructure/
├── Persistence/       HrmDbContext, Migrations/, AuditInterceptor, VersionInterceptor, Configurations/ (shared_*)
├── Identity/          JwtSetup, CurrentActor, ScopeResolver, TemporaryAccountService
├── Messaging/         OutboxProcessor, EmailSender (SMTP/Graph)
├── Files/             LocalFileStorage, S3FileStorage
├── Ai/                AiGatewayClient, DataMasker
├── Calendar/          WorkingCalendar (cache Redis)
└── BackgroundJobs/    ReminderScanJob, TicketAcceptanceJob, OcrQueueJob, OutboxJob

HRM.TicketManagement/  (M3)
├── Domain/            ExecutionTicket, TicketHistory, TicketStatus
├── Application/       ExecutionTickets/ (ListMyTickets, AcceptTicket, DeclineTicket, DispatchTicket,
│                      PostTicketProgress, CompleteTicket), TicketGateway (implements ITicketGateway)
├── Infrastructure/    Persistence/ (tkt_ticket, tkt_ticket_history)
└── Api/               Controllers/ExecutionTicketsController.cs

HRM.Onboarding/
├── Domain/            OnboardingTemplate, OnboardingProcess, ProcessPerson, OnboardingCase, Document, DocumentField,
│                      DocumentFlag, Consent, PolicyAck, Mail, TrackMessage, Session, IntegrationPlan
├── Application/       Templates/, Processes/, Steps/, Assignment/, Outcomes/, Preparation/, Tracking/,
│                      Documents/, Portal/, Mail/, Library/, Integration/
├── Infrastructure/    Persistence/Configurations (onb_*), Repositories, OnboardingReadDb
└── Api/               Controllers (one controller / OpenAPI tag), Contracts/
```

## 4. C3-to-Folder Mapping

| C3 component | Primary location |
|---|---|
| HTTP API | `HRM.Api` (host, middleware), `HRM.Onboarding/Api/Controllers` |
| Identity & Access | `HRM.Application/Identity`, `HRM.Infrastructure/Identity` |
| Onboarding Planning | `HRM.Onboarding/Application/{Templates,Processes,Steps,Preparation,Library,Integration}`, `HRM.Domain/ProcessEngine` |
| Assignment & Outcomes | `HRM.Onboarding/Application/{Assignment,Outcomes}` |
| Ticket Platform (M3) | `HRM.TicketManagement` |
| Due & Time Status | `HRM.SharedKernel/Time`, `HRM.Domain/ProcessEngine/DueDateCalculator`, `HRM.Application/Scheduling`, `HRM.Infrastructure/BackgroundJobs` |
| Case Documents | `HRM.Onboarding/Application/Documents` |
| New-hire Portal | `HRM.Onboarding/Application/Portal`; SPA `features/portal` |
| Messaging & Mail | `HRM.Onboarding/Application/{Tracking,Mail}`, `HRM.Infrastructure/Messaging` |
| AI Gateway | `HRM.Application/Ai`, `HRM.Infrastructure/Ai` |
| Asset Ledger | `HRM.Domain/AssetLedger` |
| Audit Log | `HRM.Infrastructure/Persistence/AuditInterceptor` |
| Persistence | `HRM.Infrastructure/Persistence`, `HRM.Onboarding/Infrastructure/Persistence` |

## 5. Naming Conventions

- Controllers: `<Tag>Controller` (PascalCase, plural by resource), routes match `paths` in [openapi.yaml](api/openapi.yaml), for example `ProcessesController` → `/api/v1/onboarding/processes`.
- MediatR request: `<OperationId>Command` / `<OperationId>Query`; handler `<OperationId>Handler`; validator `<OperationId>Validator` (ADR-014).
- Entities: singular English business names (`OnboardingProcess`, `ProcessStep`, `Outcome`, `ExecutionTicket`, `OffboardingProcess`, `Leaver`, `HandoverItem`).
- Request/response DTO: the schema name in OpenAPI (`ProcessCreate`, `ProcessDetail`, `TicketComplete`, `ExecutionTicket`); the suffix `Request`/`Response` is used only when the schema has no name.
- Repository interfaces: `I<Aggregate>Repository`; reading several tables: `I<Module>ReadDb`.
- Error codes (`ProblemDetails.errorCode`): theo [api/README](api/README.md#errors), `UPPER_SNAKE` have no module prefix — shared by `VALIDATION_FAILED`, `ACCESS_DENIED`, `RESOURCE_NOT_FOUND`, `BUSINESS_CONFLICT`, `INTERNAL_SERVER_ERROR`; business codes such as `PUBLISH_VALIDATION_FAILED`, `ASSET_CODE_REQUIRED`, `OUTCOMES_OPEN`. Constants live in `HRM.SharedKernel/Primitives/ErrorCodes.cs`.
- Frontend: file `kebab-case.tsx`, component `PascalCase`, hook `useXxx`, API functions match `operationId`.
- Casing: SQL `snake_case`; C# `PascalCase`; JSON `camelCase`; enum JSON `UPPER_SNAKE` (matches OpenAPI).

## 6. API-to-Folder Ownership

Every API operation has exactly one frontend feature owner, one API controller, and one Application module. Application paths are relative to the solution `hrm/src`; frontend paths are relative to `hrm-web/src`.

| Tag | API operations | Frontend feature | API controller | Application module |
|---|---|---|---|---|
| Templates | `listTemplates`, `createTemplate`, `updateTemplate` | `features/onboarding (templates)` | `TemplatesController` | `HRM.Onboarding/Application/Templates` |
| Processes | `listProcesses`, `createProcess`, `getProcess`, `updateProcess`, `changeProcessStartDate`, `publishProcess`, `addProcessPeople`, `importProcessPeople`, `updateProcessPerson`, `removeProcessPerson` | `features/onboarding (processes) + features/process-engine` | `ProcessesController` | `HRM.Onboarding/Application/Processes` |
| Steps | `createStep`, `updateStep`, `deleteStep`, `setStepVariants` | `features/process-engine` | `StepsController` | `HRM.Onboarding/Application/Steps` |
| Assignment | `listAssigneeAvailability`, `assignStep`, `createStepTicket` | `features/process-engine` | `AssignmentController` | `HRM.Onboarding/Application/Assignment` |
| Outcomes | `createOutcome`, `completeOutcome`, `reopenOutcome`, `acknowledgeOutcome` | `features/process-engine` | `OutcomesController` | `HRM.Onboarding/Application/Outcomes` |
| Preparation | `createPrepTask`, `updatePrepTask` | `features/process-engine` | `PrepTasksController` | `HRM.Onboarding/Application/Preparation` |
| Execution tickets | `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeTicket` | `features/tickets` | `ExecutionTicketsController` | `HRM.TicketManagement/Application/ExecutionTickets` |
| Tracking | `getReadinessBoard`, `getCase`, `closeCase`, `listTrackMessages`, `postTrackMessage`, `pinTrackMessage` | `features/onboarding (dashboard, case) + features/tracker` | `CasesController, TrackMessagesController` | `HRM.Onboarding/Application/Tracking` |
| Documents review | `listReviewQueue`, `getDocumentReview`, `confirmDocumentField`, `acceptDocument`, `requestDocumentSupplement`, `verifyOriginalDocument` | `features/onboarding (review)` | `DocumentReviewController` | `HRM.Onboarding/Application/Documents` |
| Portal | `getMyPortal`, `recordConsent`, `uploadDocument`, `updateDocumentFields`, `submitDocuments`, `acknowledgePolicy` | `features/portal` | `PortalController` | `HRM.Onboarding/Application/Portal` |
| Mail | `createMailDraft`, `sendMail` | `features/onboarding (case)` | `MailController` | `HRM.Onboarding/Application/Mail` |
| Library | `listLibraryItems`, `uploadLibraryItem`, `listExportedDocuments` | `features/process-engine` | `LibraryController` | `HRM.Onboarding/Application/Library` |
| Integration | `createSession`, `recordAttendance`, `getIntegrationPlan`, `updateIntegrationPlan` | `features/onboarding (sessions, integration plan)` | `SessionsController, IntegrationPlanController` | `HRM.Onboarding/Application/Integration` |
| AI | `requestAiSuggestion`, `applyAiSuggestion` | `components/hrm (AiSuggestion)` | `AiSuggestionsController` | `HRM.Application/Ai` |

## 7. Concrete Feature Templates

### 7.1 Frontend Feature Template

```text
features/<feature>/
├── api/
│   ├── keys.ts               # query key theo resource
│   ├── queries.ts            # useXxx() — one function per GET operationId
│   └── mutations.ts          # useXxx() — one function per write operationId; invalidate keys
├── components/               # components private to the feature
├── pages/                    # route entry (lazy import trong app/router.tsx)
├── <feature>.permissions.ts  # show/hide by role; does not replace API checks
├── <feature>.validation.ts   # zod: client-side UX checks; the API remains the source of truth
├── <feature>.test.tsx        # Vitest + Testing Library
└── index.ts                  # the only public export of the feature
```

Rules:

- A feature imports only from `components/`, `services/`, `lib/`, `features/process-engine`, `features/tracker`; it does not import the internals of another feature (only through `index.ts`).
## React implementation (hrm-web) `services/http.ts` The React version of prototype ver-2 is in `fetch`; hook trong `api/` is the only place that calls `http`.
- Tests sit next to the file (`*.test.tsx`); MSW handlers go in `src/test/handlers`.

### 7.2 Backend Module Template

```text
HRM.<Module>/
├── <Module>Module.cs                     # AddOnboardingModule(): MediatR, validators, policies, repositories
├── Domain/
│   ├── <Aggregate>.cs                    # OnboardingProcess, OnboardingCase, ...
│   ├── <Aggregate>Errors.cs              # business error codes (ONB_*, OFB_*)
│   └── Events/                           # domain event → outbox
├── Application/
│   ├── <Feature>/
│   │   ├── <OperationId>Command.cs       # or <OperationId>Query.cs — name matches the operationId
│   │   ├── <OperationId>Handler.cs
│   │   ├── <OperationId>Validator.cs     # FluentValidation
│   │   ├── <Feature>Policy.cs            # role + scope (x-roles, x-scope)
│   │   └── Dtos.cs                       # response DTOs (match the OpenAPI schema)
│   └── Abstractions/                     # I<Aggregate>Repository, I<Module>ReadDb, gateways to other modules
├── Infrastructure/
│   └── Persistence/
│       ├── Configurations/<Entity>Configuration.cs   # onb_* / ofb_* — snake_case
│       ├── Repositories/<Aggregate>Repository.cs
│       └── <Module>ReadDb.cs             # AsNoTracking + projection read queries
└── Api/
    ├── Controllers/<Tag>Controller.cs    # thin: DTO ↔ request, ISender.Send
    └── Contracts/<Tag>/                  # request DTOs (match the OpenAPI schema)
```

## 8. Project References and Enforcement

Allowed:

```text
HRM.Api              → HRM.<Module>, HRM.Infrastructure, HRM.Application, HRM.ServiceDefaults   (composition root)
HRM.<Module>         → HRM.Application, HRM.Domain, HRM.SharedKernel
HRM.Infrastructure   → HRM.Application, HRM.Domain, HRM.SharedKernel
HRM.Application      → HRM.Domain, HRM.SharedKernel
HRM.Domain           → HRM.SharedKernel
HRM.SharedKernel     → (none)
HRM.Tests            → every project
```

Forbidden dependencies:

- `HRM.Domain`, `HRM.SharedKernel` referencing EF Core, ASP.NET Core, Npgsql.
- `HRM.Onboarding` referencing `HRM.Offboarding` (or the reverse) or `HRM.TicketManagement` directly; go through an interface in `HRM.Application`.
- Namespace `*.Api` The React version of prototype ver-2 is in `HrmDbContext`.
- Frontend `features/<a>` import `features/<b>/components/*`.

Enforcement: architecture tests with NetArchTest in `HRM.Tests/Architecture` run in CI (ADR-017); ESLint `no-restricted-imports` for feature boundaries.

## 9. Configuration and Secret Placement

```text
hrm/src/
├── HRM.Api/appsettings.json               # non-secret configuration: DUE_SOON threshold, default due time 17:30, time zone
├── HRM.Api/appsettings.Development.json   # simulated IdP, FileStorage:Local
├── .env                                   # DO NOT commit: connection strings, OIDC client secret, SMTP, AI/OCR keys, S3
└── hrm-web/.env.local                     # DO NOT commit: VITE_OIDC_AUTHORITY, VITE_OIDC_CLIENT_ID, VITE_API_MODE
```

- Secrets are never committed; dev reads them from `dotnet user-secrets` / Aspire parameters, production from the Docker Compose environment variables (`env_file`).
- The SPA bundle contains only public `VITE_*` values (authority, client id, mock mode). Never put API keys or connection strings in the frontend.
- Uploaded files are kept in the file store through `IFileStorage` (dev: `HRM.Api/App_Data/files`, already `.gitignore`; production: S3-compatible). The database stores only metadata `shared_file_object`.
- Adjustable business parameters (thresholds, due times, number of reminders) are read through `IOptions<HrmRules>` so that they can be tuned without a rebuild.

## 10. Step 5 Verification Checklist

- [x] Current frontend structure and its status are documented.
- [x] Target feature-based structure covers all screens (P-ONB-01…18).
- [x] Shared-versus-feature ownership rules are explicit.
- [x] Backend projects correspond to the defined layers.
- [x] All API operations have a frontend, controller, and Application owner (section 6).
- [x] All C3 components map to folders (section 4).
- [x] Reference directions and forbidden dependencies are explicit.
- [x] Test locations are defined (`HRM.Tests`, `hrm-web/src/**/*.test.tsx`).
- [x] Naming, configuration, and secrets rules are defined.
- [x] The document distinguishes target structure from implemented source code.

## 11. Future Implementation Scope

This step does not create any project or folder yet. Sprint 1 (Foundation, see [09-step-7-readiness](09-step-7-readiness.md)) creates the skeleton of `HRM.SharedKernel`, `HRM.Domain`, `HRM.Application`, `HRM.Infrastructure`, the module projects, `services/` of the SPA, and the architecture tests. Detailed class design: [UML](architecture/uml/README.md).
