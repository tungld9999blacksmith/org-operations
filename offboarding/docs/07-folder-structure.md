# Folder Structure — Offboarding (React + ASP.NET Core)

> **Scope:** Step 5 · **Status:** TARGET V1, skeleton built (22/11/2026). Frontend: the prototype code has moved to the new structure; backend: the project and module exist, without slices.
> **General rules (not repeated here):** backend [hrm/src/README.md](../../src/README.md), frontend [hrm/src/hrm-web/README.md](../../src/hrm-web/README.md), decision [ADR-018](architecture/arc42/09-architecture-decisions.md).

This document records only what is specific to the Offboarding module: which folder, which slice, who owns which API.

## 1. Principles

1. The backend follows the Strata architecture: modular monolith + clean architecture inside the module (`Domain`, `Interfaces`, `Common`, `Infrastructure`, `Features`) + one vertical slice per use case + shared kernel. Detailed rules: ADR-023…029 (onboarding arc42 section 9).
2. Each `operationId` = one slice `Features/<OperationId>/` with Command/Query, Validator, Handler, Response, Endpoint (Minimal API). No controllers.
3. A handler does not use EF Core or HTTP; it checks the data scope. An endpoint contains no business logic.
4. Offboarding does not reference the `Domain`/`Features` of another module; it uses only `Interfaces` or integration events.
5. The frontend is organized like the backend: `modules/<module>/features/<feature>/presentation`, shared through `shared/`. A feature does not import another feature; a module does not import another module (ESLint `no-restricted-imports`).
6. Resource, DTO, and endpoint names follow [openapi.yaml](api/openapi.yaml).

## 2. Frontend

```text
hrm/src/hrm-web/src/
├── app/        # app.tsx, providers.tsx (TanStack Query, toast), router.tsx (combines the module routes)
├── config/     # api.config.ts, roles.config.ts, demo-clock.config.ts (removed when the API exists)
├── styles/     # index.css — token HRM, Tailwind v4
├── layout/     # shell/app-shell.tsx: header, menu by role
├── shared/     # components/ui (shadcn), components (badge, primitives, toast, AiSuggestion),
│               # lib (dates, time-status, store), api (http-client, problem-details),
│               # process-engine (engine + UI shared by ONB/OFB — matches HRM.ProcessKernel), journey-tracker
└── modules/    # onboarding · offboarding · tickets — matches Modules/ of the backend
```

### 2.1 Module Offboarding

```text
modules/offboarding/
├── routes.ts                         # lazy-loaded routes of the module (P-OFB-01…10)
├── api/                              # cases.api.ts, handover.api.ts, recovery.api.ts, clearance.api.ts …
├── models/                           # *.api.model.ts (generated from openapi.yaml) · *.dto.model.ts
├── hooks/                            # useOffboardingQuery, useChangeLastWorkingDayMutation …
├── config/                           # process.config.ts (ProcessConfig with the LWD anchor), tracker.config.tsx
├── services/                         # process.store.ts — store mock (TD-04)
├── mocks/                            # leaver.data.ts, process.data.ts, tracker.data.ts
└── features/
    ├── cases/presentation/           # case-list-page (P-OFB-01), case-editor-page (P-OFB-02)
    ├── leaver-portal/presentation/   # leaver-portal-page (P-OFB-06)
    ├── handover/presentation/        # handover-page (P-OFB-07)
    ├── tracker/presentation/         # ofb-tracker-page (P-OFB-08)
    ├── resignations/                 # target: P-OFB-03
    ├── exit-interview/               # target: P-OFB-04
    └── settlement/                   # target: P-OFB-10
modules/tickets/features/inbox/       # P-OFB-09 uses the shared ticket inbox
```

### 2.2 Data mode

```text
page → modules/offboarding/hooks (TanStack Query) → modules/offboarding/api → shared/api/http-client → /api/v1   (VITE_API_MODE=http)
page → modules/offboarding/hooks → modules/offboarding/mocks                                                     (VITE_API_MODE=mock)
```

The hook is the boundary: a page does not know whether data comes from mock or HTTP. Each sprint moves one feature from `services/process.store.ts` to hooks; when all are done, delete `services/` and `mocks/` (TD-04).

## 3. Backend

```text
Modules/Offboarding/                           # class library HRM.Offboarding
├── Domain/
│   ├── OffboardingProcess.cs, Leaver.cs       # aggregate (ProcessBase, LWD anchor), NoticePeriodPolicy
│   ├── HandoverItem.cs, HandoverSession.cs    # handover
│   ├── ReturnItem.cs, AccessRevocation.cs     # recovery
│   ├── Clearance.cs, SettlementInput.cs, OffboardingDocument.cs, ExitInterview.cs
│   └── Events/                                # LastWorkingDayChanged, HandoverCompleted …
├── Interfaces/                                # PUBLIC
│   ├── Ports/IOffboardingRepository.cs, IHandoverRepository.cs
│   └── Events/LeaverExitedIntegrationEvent.cs
├── Common/                                    # ErrorMapping, OffboardingPermissions, PrivacyFilter
├── Infrastructure/Tickets/StepTicketCallback.cs # implements IStepTicketCallback (Interfaces of TicketManagement)
├── Infrastructure/Persistence/                # *Configuration.cs (ofb_* tables), repositories
├── Features/<UseCase>/                        # one slice per operationId (section 6)
└── OffboardingModule.cs
Used through Interfaces: Assets (IAssetLedger — asset ledger), Organization (IBusinessCalendar, busy calendar),
TicketManagement (ITicketCommands), Notifications (integration event).
```

One slice (example `calculateEarliestLastWorkingDay`):

```text
Modules/Offboarding/Features/CalculateEarliestLastWorkingDay/
├── CalculateEarliestLastWorkingDayQuery.cs        # IQuery<CalculateEarliestLastWorkingDayResponse>
├── CalculateEarliestLastWorkingDayValidator.cs
├── CalculateEarliestLastWorkingDayHandler.cs
├── CalculateEarliestLastWorkingDayResponse.cs
├── CalculateEarliestLastWorkingDayEndpoint.cs   # MapGet("/resignations/earliest-lwd").WithName("calculateEarliestLastWorkingDay")
└── CalculateEarliestLastWorkingDayTool.cs       # optional: MCP tool that calls the same Query (ADR-019)
```

## 4. C3 → folders

| C3 component | Backend | Frontend |
|---|---|---|
| Resignation | `Modules/Offboarding` | `modules/offboarding/features/resignations (target)` |
| Offboarding Planning | `Modules/Offboarding` | `modules/offboarding/features/cases + shared/process-engine` |
| Assignment & Outcomes | `Modules/Offboarding` | `shared/process-engine (outcome-list)` |
| Handover | `Modules/Offboarding` | `modules/offboarding/features/handover, leaver-portal` |
| Recovery | `Modules/Offboarding` | `modules/tickets/features/inbox + modules/offboarding/features/cases` |
| Clearance & Settlement | `Modules/Offboarding` | `modules/offboarding/features/clearance, settlement (target)` |
| Exit Interview | `Modules/Offboarding` | `modules/offboarding/features/exit-interview (target)` |
| Privacy Filter + Offboarding Planning | `Modules/Offboarding` | `modules/offboarding/features/tracker` |
| Privacy Filter | `Modules/Offboarding` | `modules/offboarding/features/leaver-portal, handover` |

## 5. Naming conventions

| Type | Convention | Example |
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
| `calculateEarliestLastWorkingDay` | GET `/resignations/earliest-lwd` | `Modules/Offboarding/Features/CalculateEarliestLastWorkingDay` (Query) | `modules/offboarding/features/resignations (target)` | Resignation |
| `createResignationRequest` | POST `/resignations` | `Modules/Offboarding/Features/CreateResignationRequest` (Command) | `modules/offboarding/features/resignations (target)` | Resignation |
| `getResignationRequest` | GET `/resignations/{resignationId}` | `Modules/Offboarding/Features/GetResignationRequest` (Query) | `modules/offboarding/features/resignations (target)` | Resignation |
| `decideResignationRequest` | POST `/resignations/{resignationId}/decision` | `Modules/Offboarding/Features/DecideResignationRequest` (Command) | `modules/offboarding/features/resignations (target)` | Resignation |
| `withdrawResignationRequest` | POST `/resignations/{resignationId}/withdraw` | `Modules/Offboarding/Features/WithdrawResignationRequest` (Command) | `modules/offboarding/features/resignations (target)` | Resignation |
| `listOffboardings` | GET `/offboarding/cases` | `Modules/Offboarding/Features/ListOffboardings` (Query) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `createOffboarding` | POST `/offboarding/cases` | `Modules/Offboarding/Features/CreateOffboarding` (Command) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `getOffboarding` | GET `/offboarding/cases/{caseId}` | `Modules/Offboarding/Features/GetOffboarding` (Query) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `updateOffboarding` | PATCH `/offboarding/cases/{caseId}` | `Modules/Offboarding/Features/UpdateOffboarding` (Command) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `changeLastWorkingDay` | POST `/offboarding/cases/{caseId}/lwd` | `Modules/Offboarding/Features/ChangeLastWorkingDay` (Command) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `publishOffboarding` | POST `/offboarding/cases/{caseId}/publish` | `Modules/Offboarding/Features/PublishOffboarding` (Command) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `closeOffboarding` | POST `/offboarding/cases/{caseId}/close` | `Modules/Offboarding/Features/CloseOffboarding` (Command) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `addLeavers` | POST `/offboarding/cases/{caseId}/leavers` | `Modules/Offboarding/Features/AddLeavers` (Command) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `updateLeaver` | PATCH `/offboarding/cases/{caseId}/leavers/{leaverId}` | `Modules/Offboarding/Features/UpdateLeaver` (Command) | `modules/offboarding/features/cases + shared/process-engine` | Offboarding Planning |
| `createOffboardingStep` | POST `/offboarding/cases/{caseId}/steps` | `Modules/Offboarding/Features/CreateOffboardingStep` (Command) | `shared/process-engine (UI) · modules/offboarding/hooks` | Offboarding Planning |
| `updateOffboardingStep` | PUT `/offboarding/cases/{caseId}/steps/{stepId}` | `Modules/Offboarding/Features/UpdateOffboardingStep` (Command) | `shared/process-engine (UI) · modules/offboarding/hooks` | Offboarding Planning |
| `deleteOffboardingStep` | DELETE `/offboarding/cases/{caseId}/steps/{stepId}` | `Modules/Offboarding/Features/DeleteOffboardingStep` (Command) | `shared/process-engine (UI) · modules/offboarding/hooks` | Offboarding Planning |
| `assignOffboardingStep` | PUT `/offboarding/cases/{caseId}/steps/{stepId}/owner` | `Modules/Offboarding/Features/AssignOffboardingStep` (Command) | `shared/process-engine (UI) · modules/offboarding/hooks` | Offboarding Planning |
| `createOffboardingStepTicket` | POST `/offboarding/cases/{caseId}/steps/{stepId}/tickets` | `Modules/Offboarding/Features/CreateOffboardingStepTicket` (Command) | `shared/process-engine (UI) · modules/offboarding/hooks` | Offboarding Planning |
| `createOffboardingOutcome` | POST `/offboarding/cases/{caseId}/steps/{stepId}/outcomes` | `Modules/Offboarding/Features/CreateOffboardingOutcome` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `completeOffboardingOutcome` | POST `/offboarding/outcomes/{outcomeId}/complete` | `Modules/Offboarding/Features/CompleteOffboardingOutcome` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `reopenOffboardingOutcome` | POST `/offboarding/outcomes/{outcomeId}/reopen` | `Modules/Offboarding/Features/ReopenOffboardingOutcome` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `createOffboardingPrepTask` | POST `/offboarding/cases/{caseId}/prep-tasks` | `Modules/Offboarding/Features/CreateOffboardingPrepTask` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `updateOffboardingPrepTask` | PATCH `/offboarding/prep-tasks/{prepTaskId}` | `Modules/Offboarding/Features/UpdateOffboardingPrepTask` (Command) | `shared/process-engine (outcome-list)` | Assignment & Outcomes |
| `listHandoverItems` | GET `/offboarding/leavers/{leaverId}/handover` | `Modules/Offboarding/Features/ListHandoverItems` (Query) | `modules/offboarding/features/handover, leaver-portal` | Handover |
| `createHandoverItem` | POST `/offboarding/leavers/{leaverId}/handover` | `Modules/Offboarding/Features/CreateHandoverItem` (Command) | `modules/offboarding/features/handover, leaver-portal` | Handover |
| `updateHandoverItem` | PATCH `/offboarding/handover/{itemId}` | `Modules/Offboarding/Features/UpdateHandoverItem` (Command) | `modules/offboarding/features/handover, leaver-portal` | Handover |
| `sendHandoverItems` | POST `/offboarding/leavers/{leaverId}/handover/send` | `Modules/Offboarding/Features/SendHandoverItems` (Command) | `modules/offboarding/features/handover, leaver-portal` | Handover |
| `respondHandoverItem` | POST `/offboarding/handover/{itemId}/response` | `Modules/Offboarding/Features/RespondHandoverItem` (Command) | `modules/offboarding/features/handover, leaver-portal` | Handover |
| `scheduleHandoverSession` | POST `/offboarding/leavers/{leaverId}/handover/sessions` | `Modules/Offboarding/Features/ScheduleHandoverSession` (Command) | `modules/offboarding/features/handover, leaver-portal` | Handover |
| `confirmHandoverComplete` | POST `/offboarding/leavers/{leaverId}/handover/complete` | `Modules/Offboarding/Features/ConfirmHandoverComplete` (Command) | `modules/offboarding/features/handover, leaver-portal` | Handover |
| `listReturnItems` | GET `/offboarding/leavers/{leaverId}/returns` | `Modules/Offboarding/Features/ListReturnItems` (Query) | `modules/tickets/features/inbox + modules/offboarding/features/cases` | Recovery |
| `recordAssetReturn` | POST `/offboarding/returns/{returnItemId}` | `Modules/Offboarding/Features/RecordAssetReturn` (Command) | `modules/tickets/features/inbox + modules/offboarding/features/cases` | Recovery |
| `listAccessRevocations` | GET `/offboarding/leavers/{leaverId}/access` | `Modules/Offboarding/Features/ListAccessRevocations` (Query) | `modules/tickets/features/inbox + modules/offboarding/features/cases` | Recovery |
| `completeAccessRevocation` | POST `/offboarding/access/{revocationId}/complete` | `Modules/Offboarding/Features/CompleteAccessRevocation` (Command) | `modules/tickets/features/inbox + modules/offboarding/features/cases` | Recovery |
| `requestMailForwarding` | POST `/offboarding/access/{revocationId}/forwarding` | `Modules/Offboarding/Features/RequestMailForwarding` (Command) | `modules/tickets/features/inbox + modules/offboarding/features/cases` | Recovery |
| `listClearances` | GET `/offboarding/leavers/{leaverId}/clearances` | `Modules/Offboarding/Features/ListClearances` (Query) | `modules/offboarding/features/clearance, settlement (target)` | Clearance & Settlement |
| `submitClearance` | POST `/offboarding/clearances/{clearanceId}` | `Modules/Offboarding/Features/SubmitClearance` (Command) | `modules/offboarding/features/clearance, settlement (target)` | Clearance & Settlement |
| `getSettlementInput` | GET `/offboarding/leavers/{leaverId}/settlement` | `Modules/Offboarding/Features/GetSettlementInput` (Query) | `modules/offboarding/features/clearance, settlement (target)` | Clearance & Settlement |
| `sendSettlementInput` | POST `/offboarding/leavers/{leaverId}/settlement/send` | `Modules/Offboarding/Features/SendSettlementInput` (Command) | `modules/offboarding/features/clearance, settlement (target)` | Clearance & Settlement |
| `createOffboardingDocumentDraft` | POST `/offboarding/leavers/{leaverId}/documents/drafts` | `Modules/Offboarding/Features/CreateOffboardingDocumentDraft` (Command) | `modules/offboarding/features/clearance, settlement (target)` | Clearance & Settlement |
| `issueOffboardingDocument` | POST `/offboarding/documents/{documentId}/issue` | `Modules/Offboarding/Features/IssueOffboardingDocument` (Command) | `modules/offboarding/features/clearance, settlement (target)` | Clearance & Settlement |
| `recordDocumentSigned` | POST `/offboarding/documents/{documentId}/signed` | `Modules/Offboarding/Features/RecordDocumentSigned` (Command) | `modules/offboarding/features/clearance, settlement (target)` | Clearance & Settlement |
| `recordExitInterview` | POST `/offboarding/leavers/{leaverId}/exit-interview` | `Modules/Offboarding/Features/RecordExitInterview` (Command) | `modules/offboarding/features/exit-interview (target)` | Exit Interview |
| `getExitInterviewReport` | GET `/offboarding/exit-interviews/report` | `Modules/Offboarding/Features/GetExitInterviewReport` (Query) | `modules/offboarding/features/exit-interview (target)` | Exit Interview |
| `getOffboardingTracker` | GET `/offboarding/cases/{caseId}/tracker` | `Modules/Offboarding/Features/GetOffboardingTracker` (Query) | `modules/offboarding/features/tracker` | Privacy Filter + Offboarding Planning |
| `postOffboardingTaskProgress` | POST `/offboarding/cases/{caseId}/tracker/progress` | `Modules/Offboarding/Features/PostOffboardingTaskProgress` (Command) | `modules/offboarding/features/tracker` | Privacy Filter + Offboarding Planning |
| `listOffboardingMessages` | GET `/offboarding/cases/{caseId}/messages` | `Modules/Offboarding/Features/ListOffboardingMessages` (Query) | `modules/offboarding/features/tracker` | Privacy Filter + Offboarding Planning |
| `postOffboardingMessage` | POST `/offboarding/cases/{caseId}/messages` | `Modules/Offboarding/Features/PostOffboardingMessage` (Command) | `modules/offboarding/features/tracker` | Privacy Filter + Offboarding Planning |
| `getMyOffboarding` | GET `/my-offboarding` | `Modules/Offboarding/Features/GetMyOffboarding` (Query) | `modules/offboarding/features/leaver-portal, handover` | Privacy Filter |
| `getMyHandoverInbox` | GET `/handover/inbox` | `Modules/Offboarding/Features/GetMyHandoverInbox` (Query) | `modules/offboarding/features/leaver-portal, handover` | Privacy Filter |
| `listOffboardingLibrary` | GET `/offboarding/cases/{caseId}/library` | `Modules/Offboarding/Features/ListOffboardingLibrary` (Query) | `shared/process-engine (library-panel)` | Offboarding Planning |
| `listOffboardingExports` | GET `/offboarding/cases/{caseId}/exports` | `Modules/Offboarding/Features/ListOffboardingExports` (Query) | `shared/process-engine (library-panel)` | Offboarding Planning |

## 7. Boundary enforcement

| Rule | Tool |
|---|---|
| `Features` does not use `Infrastructure`, `HRM.Platform.Persistence`, EF Core | `HRM.ArchitectureTests` (NetArchTest) by namespace |
| Offboarding uses only the `*.Interfaces.*` of other modules | `HRM.ArchitectureTests` |
| Types outside `Interfaces` are `internal` | `HRM.ArchitectureTests` |
| A slice does not reference another slice | `HRM.ArchitectureTests` (namespace `Features.<A>` ↛ `Features.<B>`) |
| `shared/` does not import `modules/`, `layout/`, `app/`; a module does not import another module | ESLint `no-restricted-imports` (`hrm-web/eslint.config.js`) |

## 8. Configuration and secrets

```text
hrm/src/Host/HRM.Api/appsettings.json              # not secret: DUE_SOON threshold, due time, Ai:Enabled, VectorStore
hrm/src/Host/HRM.Api/appsettings.{Staging,Production}.json  # Qdrant for staging/production
hrm/src/.env, observability/.env                   # NEVER commit: DB password, AI keys, Qdrant, Langfuse
hrm/src/hrm-web/.env.local                         # NEVER commit: VITE_API_MODE, VITE_OIDC_*
```

- Dev: `dotnet user-secrets` (AppHost, Api). Docker: environment variables / `.env`. The SPA bundle contains only `VITE_*` values that are public.
- Business parameters that can change (thresholds, due time, number of reminders) are read through the `IOptions<...>` of the module.

## 9. Step 5 check

- [x] The current frontend structure matches the document (moved, tsc + eslint clean).
- [x] Every screen has a feature in `modules/`.
- [x] Every operationId has a backend slice and a frontend caller (section 6).
- [x] Every C3 component has a folder (section 4).
- [x] The dependency rules have an enforcement tool (section 7).
- [x] Test locations: `hrm/src/Tests/*`, `hrm-web/src/**/*.test.tsx`.

Further reading: [UML](architecture/uml/README.md) · [09-step-7-readiness](09-step-7-readiness.md) · module [Onboarding](../../onboarding/docs/07-folder-structure.md).
