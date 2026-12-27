# Folder Structure — Onboarding (React + ASP.NET Core)

> **Scope:** Step 5 · **Status:** TARGET V1, skeleton built (2026-11-22). Frontend: the prototype code was moved to the new structure; backend: projects and modules exist, no slices yet.
> **General rules (not repeated here):** backend [hrm/src/README.md](../../src/README.md), frontend [hrm/src/hrm-web/README.md](../../src/hrm-web/README.md), decision [ADR-018](architecture/arc42/09-architecture-decisions.md).

This document covers only the Onboarding module: which folder, which slice, and who owns which API.

## 1. Principles

1. The backend follows the Strata architecture: modular monolith + clean architecture inside a module (`Domain`, `Interfaces`, `Common`, `Infrastructure`, `Features`) + one vertical slice per use case + shared kernel. Detailed rules: ADR-023…029 (arc42 section 9).
2. Each `operationId` = one slice `Features/<OperationId>/` with Command/Query, Validator, Handler, Response, Endpoint (Minimal API). No controllers.
3. Handlers do not use EF Core or HTTP; the data scope is checked in the handler. Endpoints contain no business logic.
4. Onboarding does not reference `Domain`/`Features` of another module; it uses only `Interfaces` or integration events.
5. The frontend is organized like the backend: `modules/<module>/features/<feature>/presentation`, shared code through `shared/`. A feature does not import another feature; a module does not import another module (ESLint `no-restricted-imports`).
6. Names of resources, DTOs, and endpoints follow [openapi.yaml](api/openapi.yaml).

## 2. Frontend

```text
hrm/src/hrm-web/src/
├── app/        # app.tsx, providers.tsx (TanStack Query, toast), router.tsx (combines the module routes)
├── config/     # api.config.ts, roles.config.ts, demo-clock.config.ts (removed once the API exists)
├── styles/     # index.css — token HRM, Tailwind v4
├── layout/     # shell/app-shell.tsx: header, menu by role
├── shared/     # components/ui (shadcn), components (badge, primitives, toast, AiSuggestion),
│               # lib (dates, time-status, store), api (http-client, problem-details),
│               # process-engine (engine + UI shared by ONB/OFB — matches HRM.ProcessKernel), journey-tracker
└── modules/    # onboarding · offboarding · tickets — matches Modules/ of the backend
```

### 2.1 Module Onboarding

```text
modules/onboarding/
├── routes.ts                         # lazy-loaded routes of the module (P-ONB-01…18)
├── api/                              # processes.api.ts, templates.api.ts, cases.api.ts, documents.api.ts, portal.api.ts …
├── models/                           # *.api.model.ts (generated from openapi.yaml) · *.dto.model.ts (UI types)
├── hooks/                            # useProcessQuery, usePublishProcessMutation … (TanStack Query, theo operationId)
├── config/                           # process.config.ts (ProcessConfig for D0), status.config.ts, tracker.config.tsx
├── services/                         # process.store.ts — mock store, removed when every feature calls the API (TD-04)
├── mocks/                            # *.data.ts — data of prototype ver-2 (VITE_API_MODE=mock)
└── features/
    ├── dashboard/presentation/       # onboarding-dashboard-page (P-ONB-01)
    ├── processes/presentation/       # process-list-page (P-ONB-02), process-editor-page (P-ONB-03)
    ├── cases/presentation/           # case-detail-page (P-ONB-04)
    ├── document-review/presentation/ # document-review-page (P-ONB-05…07)
    ├── sessions/presentation/        # sessions-page
    ├── templates/presentation/       # templates-page
    ├── tracker/presentation/         # onb-tracker-page
    └── new-hire-portal/presentation/ # new-hire-portal-page (P-ONB-12…18)
modules/tickets/                      # matches HRM.TicketManagement — shared by Onboarding, Offboarding, Teams tab
└── features/inbox/presentation/      # ticket-inbox-page (P-ONB-09, 10)
```

### 2.2 Data mode

```text
page → modules/onboarding/hooks (TanStack Query) → modules/onboarding/api → shared/api/http-client → /api/v1   (VITE_API_MODE=http)
page → modules/onboarding/hooks → modules/onboarding/mocks                                                     (VITE_API_MODE=mock)
```

The hook is the boundary: a page does not know whether data comes from the mock or HTTP. Each sprint moves one feature from `services/process.store.ts` to a hook; when all are moved, delete `services/` and `mocks/` (TD-04).

## 3. Backend

```text
Modules/Onboarding/                            # class library HRM.Onboarding
├── Domain/
│   ├── OnboardingProcess.cs                   # aggregate, inherits ProcessBase (HRM.ProcessKernel)
│   ├── OnboardingStep.cs, Outcome.cs, PrepTask.cs, ProcessPerson.cs
│   ├── OnboardingCase.cs, CaseDocument.cs     # case of a new hire, documents
│   ├── Repositories/IProcessRepository.cs, ICaseRepository.cs   # internal (ADR-023)
│   └── Events/                                # ProcessPublished, StartDateChanged, DocumentAccepted …
├── Interfaces/                                # PUBLIC: only API interfaces for other modules and integration events
│   ├── IOnboardingQueries.cs                  # for other modules (Offboarding reads employees who have started)
│   └── Events/NewHireStartedIntegrationEvent.cs
├── Common/                                    # ErrorMapping (Result → ProblemDetails), OnboardingPermissions, Mappers/ (ADR-028)
├── Infrastructure/Tickets/StepTicketCallback.cs # implements IStepTicketCallback (Interfaces of TicketManagement)
├── Infrastructure/Persistence/                # *Configuration.cs (tables onb_*), repositories
├── Jobs/                                      # BackgroundService (ADR-027): only sends commands through ISender
├── Features/<UseCase>/                        # one slice per operationId (section 6)
└── OnboardingModule.cs
Modules/TicketManagement/Features/             # slices for execution tickets (completeTicket …)
Modules/Assistant/Features/                    # requestAiSuggestion, applyAiSuggestion, agent checklist (AGT-ONB-001)
```

One slice (for example `listTemplates`):

```text
Modules/Onboarding/Features/ListTemplates/
├── ListTemplatesQuery.cs        # IQuery<ListTemplatesResponse>
├── ListTemplatesValidator.cs
├── ListTemplatesHandler.cs
├── ListTemplatesResponse.cs
├── ListTemplatesEndpoint.cs   # MapGet("/onboarding/templates").WithName("listTemplates")
└── ListTemplatesTool.cs       # optional: MCP tool that calls the same Query (ADR-019)
```

## 4. C3 → folders

| C3 component | Backend | Frontend |
|---|---|---|
| Onboarding Planning | `Modules/Onboarding` | `modules/onboarding/features/templates` |
| Assignment & Outcomes | `Modules/Onboarding` | `shared/process-engine (owner-block)` |
| Ticket Platform (M3) | `Modules/TicketManagement` | `modules/tickets/features/inbox` |
| Messaging & Mail, Due & Time Status | `Modules/Onboarding` | `modules/onboarding/features/dashboard, cases, tracker` |
| Case Documents | `Modules/Onboarding` | `modules/onboarding/features/document-review` |
| New-hire Portal, Case Documents | `Modules/Onboarding` | `modules/onboarding/features/new-hire-portal` |
| Messaging & Mail | `Modules/Onboarding` | `modules/onboarding/features/cases` |
| AI Gateway | `Modules/Assistant` | `shared/components (AiSuggestion)` |

## 5. Naming conventions

| Kind | Convention | Example |
|---|---|---|
| Slice | `Features/<OperationId PascalCase>/` | `Features/PublishProcess/` |
| Request | `<OperationId>Command` / `<OperationId>Query` | `PublishProcessCommand` |
| Endpoint | `<OperationId>Endpoint : IEndpoint`, `.WithName(operationId)` | `PublishProcessEndpoint` |
| Table | module prefix, snake_case | `onb_process`, `ofb_leaver` |
| FE page | `<name>-page.tsx`, export `function <Name>Page` | `process-editor-page.tsx` |
| FE hook | `use<Resource>Query`, `use<OperationId>Mutation` | `usePublishProcessMutation` |
| FE model | `<resource>.api.model.ts` (OpenAPI), `<resource>.dto.model.ts` (UI) | `process.api.model.ts` |

## 6. API → folders (ownership)

| operationId | HTTP | Backend slice | Frontend | C3 |
|---|---|---|---|---|
| `listTemplates` | GET `/onboarding/templates` | `Modules/Onboarding/Features/ListTemplates` (Query) | `modules/onboarding/features/templates` | Onboarding Planning |
| `createTemplate` | POST `/onboarding/templates` | `Modules/Onboarding/Features/CreateTemplate` (Command) | `modules/onboarding/features/templates` | Onboarding Planning |
| `updateTemplate` | PUT `/onboarding/templates/{templateId}` | `Modules/Onboarding/Features/UpdateTemplate` (Command) | `modules/onboarding/features/templates` | Onboarding Planning |
| `listProcesses` | GET `/onboarding/processes` | `Modules/Onboarding/Features/ListProcesses` (Query) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `createProcess` | POST `/onboarding/processes` | `Modules/Onboarding/Features/CreateProcess` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `getProcess` | GET `/onboarding/processes/{processId}` | `Modules/Onboarding/Features/GetProcess` (Query) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `updateProcess` | PATCH `/onboarding/processes/{processId}` | `Modules/Onboarding/Features/UpdateProcess` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `changeProcessStartDate` | POST `/onboarding/processes/{processId}/start-date` | `Modules/Onboarding/Features/ChangeProcessStartDate` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `publishProcess` | POST `/onboarding/processes/{processId}/publish` | `Modules/Onboarding/Features/PublishProcess` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `addProcessPeople` | POST `/onboarding/processes/{processId}/people` | `Modules/Onboarding/Features/AddProcessPeople` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `importProcessPeople` | POST `/onboarding/processes/{processId}/people/import` | `Modules/Onboarding/Features/ImportProcessPeople` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `updateProcessPerson` | PATCH `/onboarding/processes/{processId}/people/{personId}` | `Modules/Onboarding/Features/UpdateProcessPerson` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `removeProcessPerson` | POST `/onboarding/processes/{processId}/people/{personId}/remove` | `Modules/Onboarding/Features/RemoveProcessPerson` (Command) | `modules/onboarding/features/processes + shared/process-engine` | Onboarding Planning |
| `createStep` | POST `/onboarding/processes/{processId}/steps` | `Modules/Onboarding/Features/CreateStep` (Command) | `shared/process-engine (UI) · modules/onboarding/hooks` | Onboarding Planning |
| `updateStep` | PUT `/onboarding/processes/{processId}/steps/{stepId}` | `Modules/Onboarding/Features/UpdateStep` (Command) | `shared/process-engine (UI) · modules/onboarding/hooks` | Onboarding Planning |
| `deleteStep` | DELETE `/onboarding/processes/{processId}/steps/{stepId}` | `Modules/Onboarding/Features/DeleteStep` (Command) | `shared/process-engine (UI) · modules/onboarding/hooks` | Onboarding Planning |
| `setStepVariants` | PUT `/onboarding/processes/{processId}/steps/{stepId}/variants` | `Modules/Onboarding/Features/SetStepVariants` (Command) | `shared/process-engine (UI) · modules/onboarding/hooks` | Onboarding Planning |
| `listAssigneeAvailability` | GET `/onboarding/assignees/availability` | `Modules/Onboarding/Features/ListAssigneeAvailability` (Query) | `shared/process-engine (owner-block)` | Assignment & Outcomes |
| `assignStep` | PUT `/onboarding/processes/{processId}/steps/{stepId}/owner` | `Modules/Onboarding/Features/AssignStep` (Command) | `shared/process-engine (owner-block)` | Assignment & Outcomes |
| `createStepTicket` | POST `/onboarding/processes/{processId}/steps/{stepId}/tickets` | `Modules/Onboarding/Features/CreateStepTicket` (Command) | `shared/process-engine (owner-block)` | Assignment & Outcomes |
| `createOutcome` | POST `/onboarding/processes/{processId}/steps/{stepId}/outcomes` | `Modules/Onboarding/Features/CreateOutcome` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `completeOutcome` | POST `/onboarding/outcomes/{outcomeId}/complete` | `Modules/Onboarding/Features/CompleteOutcome` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `reopenOutcome` | POST `/onboarding/outcomes/{outcomeId}/reopen` | `Modules/Onboarding/Features/ReopenOutcome` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `acknowledgeOutcome` | POST `/onboarding/outcomes/{outcomeId}/acknowledge` | `Modules/Onboarding/Features/AcknowledgeOutcome` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `createPrepTask` | POST `/onboarding/processes/{processId}/prep-tasks` | `Modules/Onboarding/Features/CreatePrepTask` (Command) | `shared/process-engine (prep-checklist)` | Onboarding Planning |
| `updatePrepTask` | PATCH `/onboarding/prep-tasks/{prepTaskId}` | `Modules/Onboarding/Features/UpdatePrepTask` (Command) | `shared/process-engine (prep-checklist)` | Onboarding Planning |
| `listMyTickets` | GET `/tickets/execution` | `Modules/TicketManagement/Features/ListMyTickets` (Query) | `modules/tickets/features/inbox` | Ticket Platform (M3) |
| `acceptTicket` | POST `/tickets/execution/{ticketId}/accept` | `Modules/TicketManagement/Features/AcceptTicket` (Command) | `modules/tickets/features/inbox` | Ticket Platform (M3) |
| `declineTicket` | POST `/tickets/execution/{ticketId}/decline` | `Modules/TicketManagement/Features/DeclineTicket` (Command) | `modules/tickets/features/inbox` | Ticket Platform (M3) |
| `dispatchTicket` | POST `/tickets/execution/{ticketId}/dispatch` | `Modules/TicketManagement/Features/DispatchTicket` (Command) | `modules/tickets/features/inbox` | Ticket Platform (M3) |
| `postTicketProgress` | POST `/tickets/execution/{ticketId}/progress` | `Modules/TicketManagement/Features/PostTicketProgress` (Command) | `modules/tickets/features/inbox` | Ticket Platform (M3) |
| `completeTicket` | POST `/tickets/execution/{ticketId}/complete` | `Modules/TicketManagement/Features/CompleteTicket` (Command) | `modules/tickets/features/inbox` | Ticket Platform (M3) |
| `getReadinessBoard` | GET `/onboarding/board` | `Modules/Onboarding/Features/GetReadinessBoard` (Query) | `modules/onboarding/features/dashboard, cases, tracker` | Messaging & Mail, Due & Time Status |
| `getCase` | GET `/onboarding/cases/{caseId}` | `Modules/Onboarding/Features/GetCase` (Query) | `modules/onboarding/features/dashboard, cases, tracker` | Messaging & Mail, Due & Time Status |
| `closeCase` | POST `/onboarding/cases/{caseId}/close` | `Modules/Onboarding/Features/CloseCase` (Command) | `modules/onboarding/features/dashboard, cases, tracker` | Messaging & Mail, Due & Time Status |
| `listTrackMessages` | GET `/onboarding/cases/{caseId}/messages` | `Modules/Onboarding/Features/ListTrackMessages` (Query) | `modules/onboarding/features/dashboard, cases, tracker` | Messaging & Mail, Due & Time Status |
| `postTrackMessage` | POST `/onboarding/cases/{caseId}/messages` | `Modules/Onboarding/Features/PostTrackMessage` (Command) | `modules/onboarding/features/dashboard, cases, tracker` | Messaging & Mail, Due & Time Status |
| `pinTrackMessage` | POST `/onboarding/cases/{caseId}/messages/{messageId}/pin` | `Modules/Onboarding/Features/PinTrackMessage` (Command) | `modules/onboarding/features/dashboard, cases, tracker` | Messaging & Mail, Due & Time Status |
| `listReviewQueue` | GET `/onboarding/review` | `Modules/Onboarding/Features/ListReviewQueue` (Query) | `modules/onboarding/features/document-review` | Case Documents |
| `getDocumentReview` | GET `/onboarding/review/{caseId}` | `Modules/Onboarding/Features/GetDocumentReview` (Query) | `modules/onboarding/features/document-review` | Case Documents |
| `confirmDocumentField` | POST `/onboarding/documents/{documentId}/fields/{fieldId}/confirm` | `Modules/Onboarding/Features/ConfirmDocumentField` (Command) | `modules/onboarding/features/document-review` | Case Documents |
| `acceptDocument` | POST `/onboarding/documents/{documentId}/accept` | `Modules/Onboarding/Features/AcceptDocument` (Command) | `modules/onboarding/features/document-review` | Case Documents |
| `requestDocumentSupplement` | POST `/onboarding/documents/{documentId}/supplement` | `Modules/Onboarding/Features/RequestDocumentSupplement` (Command) | `modules/onboarding/features/document-review` | Case Documents |
| `verifyOriginalDocument` | POST `/onboarding/documents/{documentId}/verify-original` | `Modules/Onboarding/Features/VerifyOriginalDocument` (Command) | `modules/onboarding/features/document-review` | Case Documents |
| `getMyPortal` | GET `/portal/me` | `Modules/Onboarding/Features/GetMyPortal` (Query) | `modules/onboarding/features/new-hire-portal` | New-hire Portal, Case Documents |
| `recordConsent` | POST `/portal/consent` | `Modules/Onboarding/Features/RecordConsent` (Command) | `modules/onboarding/features/new-hire-portal` | New-hire Portal, Case Documents |
| `uploadDocument` | POST `/portal/documents` | `Modules/Onboarding/Features/UploadDocument` (Command) | `modules/onboarding/features/new-hire-portal` | New-hire Portal, Case Documents |
| `updateDocumentFields` | PATCH `/portal/documents/{documentId}` | `Modules/Onboarding/Features/UpdateDocumentFields` (Command) | `modules/onboarding/features/new-hire-portal` | New-hire Portal, Case Documents |
| `submitDocuments` | POST `/portal/documents/submit` | `Modules/Onboarding/Features/SubmitDocuments` (Command) | `modules/onboarding/features/new-hire-portal` | New-hire Portal, Case Documents |
| `acknowledgePolicy` | POST `/portal/policies/{policyId}/acknowledge` | `Modules/Onboarding/Features/AcknowledgePolicy` (Command) | `modules/onboarding/features/new-hire-portal` | New-hire Portal, Case Documents |
| `createMailDraft` | POST `/onboarding/cases/{caseId}/mail/drafts` | `Modules/Onboarding/Features/CreateMailDraft` (Command) | `modules/onboarding/features/cases` | Messaging & Mail |
| `sendMail` | POST `/onboarding/cases/{caseId}/mail` | `Modules/Onboarding/Features/SendMail` (Command) | `modules/onboarding/features/cases` | Messaging & Mail |
| `listLibraryItems` | GET `/onboarding/processes/{processId}/library` | `Modules/Onboarding/Features/ListLibraryItems` (Query) | `shared/process-engine (library-panel)` | Onboarding Planning |
| `uploadLibraryItem` | POST `/onboarding/processes/{processId}/library` | `Modules/Onboarding/Features/UploadLibraryItem` (Command) | `shared/process-engine (library-panel)` | Onboarding Planning |
| `listExportedDocuments` | GET `/onboarding/processes/{processId}/exports` | `Modules/Onboarding/Features/ListExportedDocuments` (Query) | `shared/process-engine (library-panel)` | Onboarding Planning |
| `createSession` | POST `/onboarding/sessions` | `Modules/Onboarding/Features/CreateSession` (Command) | `modules/onboarding/features/sessions` | Onboarding Planning |
| `recordAttendance` | POST `/onboarding/sessions/{sessionId}/attendance` | `Modules/Onboarding/Features/RecordAttendance` (Command) | `modules/onboarding/features/sessions` | Onboarding Planning |
| `getIntegrationPlan` | GET `/onboarding/cases/{caseId}/integration-plan` | `Modules/Onboarding/Features/GetIntegrationPlan` (Query) | `modules/onboarding/features/sessions` | Onboarding Planning |
| `updateIntegrationPlan` | PUT `/onboarding/cases/{caseId}/integration-plan` | `Modules/Onboarding/Features/UpdateIntegrationPlan` (Command) | `modules/onboarding/features/sessions` | Onboarding Planning |
| `requestAiSuggestion` | POST `/ai/suggestions` | `Modules/Assistant/Features/RequestAiSuggestion` (Command) | `shared/components (AiSuggestion)` | AI Gateway |
| `applyAiSuggestion` | POST `/ai/suggestions/{suggestionId}/apply` | `Modules/Assistant/Features/ApplyAiSuggestion` (Command) | `shared/components (AiSuggestion)` | AI Gateway |

## 7. Enforcing the boundaries

| Rule | Tool |
|---|---|
| `Features` does not use `Infrastructure`, `HRM.Platform.Persistence`, EF Core | `HRM.ArchitectureTests` (NetArchTest) theo namespace |
| Onboarding uses only `*.Interfaces.*` of other modules | `HRM.ArchitectureTests` |
| Types outside `Interfaces` are `internal` | `HRM.ArchitectureTests` |
| A slice does not reference another slice | `HRM.ArchitectureTests` (namespace `Features.<A>` ↛ `Features.<B>`) |
| `shared/` does not import `modules/`, `layout/`, `app/`; a module does not import another module | ESLint `no-restricted-imports` (`hrm-web/eslint.config.js`) |

## 8. Configuration and secrets

```text
hrm/src/Host/HRM.Api/appsettings.json              # not secret: DUE_SOON threshold, deadline time, Ai:Enabled, VectorStore
hrm/src/Host/HRM.Api/appsettings.{Staging,Production}.json  # Qdrant cho staging/production
hrm/src/.env, observability/.env                   # DO NOT commit: DB password, AI key, Qdrant, Langfuse
hrm/src/hrm-web/.env.local                         # DO NOT commit: VITE_API_MODE, VITE_OIDC_*
```

- Dev: `dotnet user-secrets` (AppHost, Api). Docker: environment variables / `.env`. The SPA bundle contains only values `VITE_*` that are public.
- Business parameters that can change (thresholds, deadline time, number of reminders) are read through `IOptions<...>` of the module.

## 9. Step 5 check

- [x] The current frontend structure matches the document (moved, tsc + eslint clean).
- [x] Every screen has a feature in `modules/`.
- [x] Every operationId has a backend slice and a caller in the frontend (section 6).
- [x] Every C3 component has a folder (section 4).
- [x] Dependency rules have an enforcement tool (section 7).
- [x] Test locations: `hrm/src/Tests/*`, `hrm-web/src/**/*.test.tsx`.

Read more: [UML](architecture/uml/README.md) · [09-step-7-readiness](09-step-7-readiness.md) · module [Offboarding](../../offboarding/docs/07-folder-structure.md).
