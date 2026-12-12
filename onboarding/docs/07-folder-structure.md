# Folder Structure — Onboarding (React + ASP.NET Core)

> **Scope:** Step 5 · **Status:** TARGET V1, đã dựng khung (22/11/2026). Frontend: code prototype đã chuyển sang cấu trúc mới; backend: project và module đã tạo, chưa có slice.
> **Quy tắc chung (không lặp lại ở đây):** backend [hrm/src/README.md](../../src/README.md), frontend [hrm/src/hrm-web/README.md](../../src/hrm-web/README.md), quyết định [ADR-018](architecture/arc42/09-architecture-decisions.md).

Tài liệu này chỉ ghi phần riêng của module Onboarding: thư mục nào, slice nào, ai sở hữu API nào.

## 1. Nguyên tắc

1. Backend theo kiến trúc Strata: modular monolith + clean architecture trong module (`Domain`, `Interfaces`, `Common`, `Infrastructure`, `Features`) + vertical slice mỗi use case + shared kernel. Quy tắc chi tiết: ADR-023…029 (arc42 mục 9).
2. Mỗi `operationId` = một slice `Features/<OperationId>/` gồm Command/Query, Validator, Handler, Response, Endpoint (Minimal API). Không dùng controller.
3. Handler không dùng EF Core hay HTTP; kiểm phạm vi dữ liệu trong handler. Endpoint không chứa nghiệp vụ.
4. Onboarding không tham chiếu `Domain`/`Features` của module khác; chỉ dùng `Interfaces` hoặc integration event.
5. Frontend tổ chức giống backend: `modules/<module>/features/<feature>/presentation`, dùng chung qua `shared/`. Feature không import feature khác; module không import module khác (ESLint `no-restricted-imports`).
6. Tên resource, DTO, endpoint theo [openapi.yaml](api/openapi.yaml).

## 2. Frontend

```text
hrm/src/hrm-web/src/
├── app/        # app.tsx, providers.tsx (TanStack Query, toast), router.tsx (ghép route các module)
├── config/     # api.config.ts, roles.config.ts, demo-clock.config.ts (bỏ khi có API)
├── styles/     # index.css — token HRM, Tailwind v4
├── layout/     # shell/app-shell.tsx: header, menu theo vai trò
├── shared/     # components/ui (shadcn), components (badge, primitives, toast, AiSuggestion),
│               # lib (dates, time-status, store), api (http-client, problem-details),
│               # process-engine (engine + UI dùng chung ONB/OFB — khớp HRM.ProcessKernel), journey-tracker
└── modules/    # onboarding · offboarding · tickets — khớp Modules/ của backend
```

### 2.1 Module Onboarding

```text
modules/onboarding/
├── routes.ts                         # route lazy-load của module (P-ONB-01…18)
├── api/                              # processes.api.ts, templates.api.ts, cases.api.ts, documents.api.ts, portal.api.ts …
├── models/                           # *.api.model.ts (sinh từ openapi.yaml) · *.dto.model.ts (kiểu UI)
├── hooks/                            # useProcessQuery, usePublishProcessMutation … (TanStack Query, theo operationId)
├── config/                           # process.config.ts (ProcessConfig mốc D0), status.config.ts, tracker.config.tsx
├── services/                         # process.store.ts — store mock, bỏ khi mọi feature đã gọi API (TD-04)
├── mocks/                            # *.data.ts — dữ liệu prototype ver-2 (VITE_API_MODE=mock)
└── features/
    ├── dashboard/presentation/       # onboarding-dashboard-page (P-ONB-01)
    ├── processes/presentation/       # process-list-page (P-ONB-02), process-editor-page (P-ONB-03)
    ├── cases/presentation/           # case-detail-page (P-ONB-04)
    ├── document-review/presentation/ # document-review-page (P-ONB-05…07)
    ├── sessions/presentation/        # sessions-page
    ├── templates/presentation/       # templates-page
    ├── tracker/presentation/         # onb-tracker-page
    └── new-hire-portal/presentation/ # new-hire-portal-page (P-ONB-12…18)
modules/tickets/                      # khớp HRM.TicketManagement — dùng chung Onboarding, Offboarding, Teams tab
└── features/inbox/presentation/      # ticket-inbox-page (P-ONB-09, 10)
```

### 2.2 Chế độ dữ liệu

```text
page → modules/onboarding/hooks (TanStack Query) → modules/onboarding/api → shared/api/http-client → /api/v1   (VITE_API_MODE=http)
page → modules/onboarding/hooks → modules/onboarding/mocks                                                     (VITE_API_MODE=mock)
```

Hook là ranh giới: trang không biết dữ liệu từ mock hay HTTP. Mỗi sprint chuyển một feature từ `services/process.store.ts` sang hook; xong hết thì xoá `services/` và `mocks/` (TD-04).

## 3. Backend

```text
Modules/Onboarding/                            # class library HRM.Onboarding
├── Domain/
│   ├── OnboardingProcess.cs                   # aggregate, kế thừa ProcessBase (HRM.ProcessKernel)
│   ├── OnboardingStep.cs, Outcome.cs, PrepTask.cs, ProcessPerson.cs
│   ├── OnboardingCase.cs, CaseDocument.cs     # hồ sơ người mới, giấy tờ
│   ├── Repositories/IProcessRepository.cs, ICaseRepository.cs   # internal (ADR-023)
│   └── Events/                                # ProcessPublished, StartDateChanged, DocumentAccepted …
├── Interfaces/                                # PUBLIC: chỉ API interface cho module khác và integration event
│   ├── IOnboardingQueries.cs                  # cho module khác (Offboarding đọc người mới đã vào làm)
│   └── Events/NewHireStartedIntegrationEvent.cs
├── Common/                                    # ErrorMapping (Result → ProblemDetails), OnboardingPermissions, Mappers/ (ADR-028)
├── Infrastructure/Tickets/StepTicketCallback.cs # cài IStepTicketCallback (Interfaces của TicketManagement)
├── Infrastructure/Persistence/                # *Configuration.cs (bảng onb_*), repository
├── Jobs/                                      # BackgroundService (ADR-027): chỉ gửi command qua ISender
├── Features/<UseCase>/                        # một slice mỗi operationId (mục 6)
└── OnboardingModule.cs
Modules/TicketManagement/Features/             # slice ticket thực hiện (completeTicket …)
Modules/Assistant/Features/                    # requestAiSuggestion, applyAiSuggestion, agent checklist (AGT-ONB-001)
```

Một slice (ví dụ `listTemplates`):

```text
Modules/Onboarding/Features/ListTemplates/
├── ListTemplatesQuery.cs        # IQuery<ListTemplatesResponse>
├── ListTemplatesValidator.cs
├── ListTemplatesHandler.cs
├── ListTemplatesResponse.cs
├── ListTemplatesEndpoint.cs   # MapGet("/onboarding/templates").WithName("listTemplates")
└── ListTemplatesTool.cs       # tuỳ chọn: công cụ MCP gọi cùng Query (ADR-019)
```

## 4. C3 → thư mục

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

## 5. Quy ước đặt tên

| Loại | Quy ước | Ví dụ |
|---|---|---|
| Slice | `Features/<OperationId PascalCase>/` | `Features/PublishProcess/` |
| Request | `<OperationId>Command` / `<OperationId>Query` | `PublishProcessCommand` |
| Endpoint | `<OperationId>Endpoint : IEndpoint`, `.WithName(operationId)` | `PublishProcessEndpoint` |
| Bảng | tiền tố module, snake_case | `onb_process`, `ofb_leaver` |
| FE page | `<name>-page.tsx`, export `function <Name>Page` | `process-editor-page.tsx` |
| FE hook | `use<Resource>Query`, `use<OperationId>Mutation` | `usePublishProcessMutation` |
| FE model | `<resource>.api.model.ts` (OpenAPI), `<resource>.dto.model.ts` (UI) | `process.api.model.ts` |

## 6. API → thư mục (sở hữu)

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

## 7. Cưỡng chế ranh giới

| Luật | Công cụ |
|---|---|
| `Features` không dùng `Infrastructure`, `HRM.Platform.Persistence`, EF Core | `HRM.ArchitectureTests` (NetArchTest) theo namespace |
| Onboarding chỉ dùng `*.Interfaces.*` của module khác | `HRM.ArchitectureTests` |
| Type ngoài `Interfaces` là `internal` | `HRM.ArchitectureTests` |
| Slice không tham chiếu slice khác | `HRM.ArchitectureTests` (namespace `Features.<A>` ↛ `Features.<B>`) |
| `shared/` không import `modules/`, `layout/`, `app/`; module không import module khác | ESLint `no-restricted-imports` (`hrm-web/eslint.config.js`) |

## 8. Cấu hình và bí mật

```text
hrm/src/Host/HRM.Api/appsettings.json              # không bí mật: ngưỡng DUE_SOON, giờ hạn, Ai:Enabled, VectorStore
hrm/src/Host/HRM.Api/appsettings.{Staging,Production}.json  # Qdrant cho staging/production
hrm/src/.env, observability/.env                   # KHÔNG commit: mật khẩu DB, khoá AI, Qdrant, Langfuse
hrm/src/hrm-web/.env.local                         # KHÔNG commit: VITE_API_MODE, VITE_OIDC_*
```

- Dev: `dotnet user-secrets` (AppHost, Api). Docker: biến môi trường / `.env`. Bundle SPA chỉ chứa giá trị `VITE_*` công khai.
- Tham số nghiệp vụ đổi được (ngưỡng, giờ hạn, số lần nhắc) đọc qua `IOptions<...>` của module.

## 9. Kiểm tra bước 5

- [x] Cấu trúc frontend hiện tại khớp tài liệu (đã chuyển, tsc + eslint sạch).
- [x] Mọi màn có feature trong `modules/`.
- [x] Mọi operationId có slice backend và nơi gọi frontend (mục 6).
- [x] Mọi C3 component có thư mục (mục 4).
- [x] Luật phụ thuộc có công cụ cưỡng chế (mục 7).
- [x] Vị trí test: `hrm/src/Tests/*`, `hrm-web/src/**/*.test.tsx`.

Đọc thêm: [UML](architecture/uml/README.md) · [09-step-7-readiness](09-step-7-readiness.md) · module [Offboarding](../../offboarding/docs/07-folder-structure.md).
