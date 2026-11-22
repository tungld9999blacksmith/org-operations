# Target Folder Structure — React and ASP.NET Core

> **Scope:** Step 5 · **Status:** TARGET V1 — cấu trúc frontend hiện có là PROTOTYPE ONLY; backend mới có khung solution
> **Detailed modules:** HRM · Onboarding (kèm phần dùng chung với Offboarding và Ticket M3)

This document defines source-code ownership and dependency directions. Stack chốt ngày 22/11/2026: ASP.NET Core API (.NET 10) + React; một người phát triển (ADR-001, 002, 013–017).

## 1. General Principles

1. The UI does not contain authoritative authorization or business rules; SPA chỉ ẩn/hiện theo vai trò.
2. Controllers contain neither SQL nor business logic; mỗi action gửi đúng một request MediatR trùng `operationId`.
3. Handlers depend on repository and gateway interfaces, not on `HrmDbContext` (ngoại lệ: lớp `ReadDb` cho truy vấn đọc).
4. Infrastructure implements interfaces defined by Application.
5. Module không đọc bảng của module khác; giao tiếp qua interface trong `HRM.Application` (ví dụ `ITicketGateway`, `IAssetLedger`).
6. Resource, DTO, and endpoint names must follow the [API contract](api/openapi.yaml).

## 2. Frontend

### Frontend Mock Strategy

```text
page → features/<x>/api (TanStack Query) → services/http.ts → /api/v1        (target, VITE_API_MODE=http)
page → features/<x>/api (TanStack Query) → mocks/<x>.ts (dữ liệu prototype)  (dev khi backend chưa có, VITE_API_MODE=mock)
```

Hook trong `api/` là ranh giới duy nhất: trang không biết dữ liệu đến từ mock hay HTTP. Mỗi sprint chuyển một feature từ store mock (`src/lib/store.ts`) sang hook gọi API; khi mọi feature đã chuyển thì xoá `lib/store.ts` và `features/*/data` (TD-04).

### 2.1 Current Structure

```text
hrm/src/hrm-web/src/                     # PROTOTYPE ONLY — dữ liệu mẫu, chưa gọi API
├── App.tsx, main.tsx, index.css         # ToastProvider + RouterProvider; token HRM
├── app/                                 # router.tsx, app-shell.tsx, roles.ts, demo-clock.ts
├── components/
│   ├── ui/                              # shadcn: button, card, dialog, table, field, sheet
│   └── hrm/                             # status-badge, time-status-badge, primitives, toast, assistant-chat
├── lib/                                 # dates.ts, time-status.ts, store.ts (store mock)
└── features/
    ├── process-engine/                  # engine dùng chung: types, config, engine, mutations, components/
    ├── tracker/                         # màn theo dõi chung dùng chung (JourneyTracker)
    ├── onboarding/                      # data/ (mock), pages/ (10 trang), *-config, *-store
    └── offboarding/                     # data/ (mock), pages/ (5 trang), *-config, *-store
```

### 2.2 Target Structure

```text
hrm/src/hrm-web/src/
├── app/                      # router, providers (QueryClient, Auth, Toast), app shell, roles
├── components/
│   ├── ui/                   # shadcn (không chứa logic nghiệp vụ)
│   └── hrm/                  # thành phần HRM dùng chung: badge, panel, AiSuggestion, toast
├── services/
│   ├── http.ts               # fetch wrapper: base /api/v1, Bearer token, ProblemDetails → ApiError
│   ├── api-types.ts          # SINH TỪ openapi.yaml (openapi-typescript) — không sửa tay
│   ├── auth/                 # OIDC (oidc-client-ts), useCurrentUser, RequireRole
│   └── query-client.ts       # TanStack Query: retry, staleTime, invalidation chung
├── lib/                      # hàm thuần: dates, format, normalize (không gọi API)
├── features/
│   ├── process-engine/       # engine dùng chung Onboarding + Offboarding (ADR-009)
│   ├── tracker/              # màn theo dõi chung
│   ├── tickets/              # hộp ticket back-office (M3)
│   ├── onboarding/           # màn HR Onboarding
│   ├── portal/               # cổng người mới
│   ├── offboarding/          # màn HR Offboarding
│   ├── leaver-portal/        # cổng người nghỉ
│   └── handover/             # nhận bàn giao
├── mocks/                    # adapter mock (dữ liệu prototype) — chỉ bật khi VITE_API_MODE=mock
└── test/                     # setup Vitest, MSW handlers, fixture
```

### 2.3 Frontend Responsibilities

| Directory | Term | Responsibility |
|---|---|---|
| `app/` | Composition | Router (lazy route), provider, app shell, bảng vai trò → menu |
| `components/ui`, `components/hrm` | Shared components | Giao diện dùng lại, không gọi API, không biết nghiệp vụ module |
| `services/` | API client | HTTP, token, map `ProblemDetails`, kiểu sinh từ OpenAPI |
| `features/` | Feature modules | Trang, component riêng, hook query/mutation theo `operationId` |
| `features/process-engine` | Engine UI dùng chung | Màn soạn process/hồ sơ, timeline, kết quả, checklist; nhận `ProcessConfig` của module |
| `mocks/` | Mock adapter | Dữ liệu prototype cho chế độ mock và test |

### 2.4 Complete Feature Inventory (Onboarding)

```text
features/process-engine/          # dùng chung (ADR-009)
├── api/                          # getProcess, updateProcess, createStep, updateStep, deleteStep, setStepVariants,
│                                 # assignStep, createStepTicket, createOutcome, completeOutcome, reopenOutcome,
│                                 # createPrepTask, updatePrepTask, listLibraryItems, uploadLibraryItem, listExportedDocuments
├── components/                   # process-editor, step-timeline, step-details, owner-block, ticket-drawer,
│                                 # outcome-list, prep-checklist, library-panel, person-drawer, who-select
├── config.ts, types.ts           # ProcessConfig (D0 / LWD), kiểu UI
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
features/tickets/                 # ticket-inbox-page (P-ONB-09, 10) — chuyển từ features/onboarding/pages
├── api/                          # listMyTickets, acceptTicket, declineTicket, dispatchTicket, postTicketProgress, completeTicket
└── pages/
features/tracker/                 # JourneyTracker + cấu hình theo module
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
│                             #       phục vụ SPA (wwwroot), BackgroundService
├── HRM.SharedKernel/         # Entity, AggregateRoot, Result/Error, IClock, Actor, TimeStatus, Role
├── HRM.Domain/               # domain dùng chung: ProcessEngine, AssetLedger, Files, AiSuggestion, Calendar
├── HRM.Application/          # dùng chung: pipeline behaviors, Identity, Scheduling, Privacy, Ai, abstractions
├── HRM.Infrastructure/       # HrmDbContext, migrations, audit, outbox, files, email, AI client, jobs
├── HRM.TicketManagement/     # module M3: ticket thực hiện (Domain/Application/Infrastructure/Api)
├── HRM.Onboarding/           # module Onboarding
├── HRM.Offboarding/          # module Offboarding
├── HRM.Tests/                # Unit/, Integration/ (Testcontainers), Architecture/ — chia theo module
├── HRM.Web/                  # Blazor (không thuộc Onboarding/Offboarding — TD-06)
└── hrm-web/                  # React SPA (ADR-001)
```

### 3.2 Layer Responsibilities

| Layer | Term | Allowed | Not allowed |
|---|---|---|---|
| `HRM.Api`, `HRM.<Module>/Api` | Presentation | Routing, binding, map DTO ↔ request, `ProblemDetails`, auth middleware | Truy vấn DB, quy tắc nghiệp vụ, `DateTime.Now` |
| `HRM.<Module>/Application`, `HRM.Application` | Application | Handler, validator, policy, interface repository/gateway, điều phối transaction | EF Core `DbContext` trực tiếp (trừ ReadDb), HTTP ngoài |
| `HRM.<Module>/Domain`, `HRM.Domain`, `HRM.SharedKernel` | Domain | Entity, aggregate, value object, quy tắc, `Result` | EF Core, ASP.NET, I/O |
| `HRM.<Module>/Infrastructure`, `HRM.Infrastructure` | Infrastructure | EF Core, Npgsql, Redis, SMTP/Graph, S3, AI client, job | Quy tắc nghiệp vụ |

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
    mod -.->|"chỉ qua interface trong HRM.Application"| mod2["module khác"]
```

### 3.4 Complete Backend Module Inventory

```text
HRM.SharedKernel/
├── Primitives/        Entity, AggregateRoot, ValueObject, IDomainEvent, Result, Error
├── Time/              IClock, TimeStatus, TimeInfo, IWorkingCalendar
└── Security/          Role, DataScope (Own/Team/Dept/All), Actor

HRM.Domain/
├── ProcessEngine/     ProcessBase, ProcessStep, Outcome, OutcomeAck, PrepTask, StepVariant, OwnerAssignment,
│                      PublishChecker, DueDateCalculator   (dùng chung D0 / LWD — ADR-009)
├── AssetLedger/       AssetLedgerEntry
├── Files/             FileObject
└── Ai/                AiSuggestion

HRM.Application/
├── Behaviors/         LoggingBehavior, AuthorizationBehavior, ValidationBehavior, TransactionBehavior, PrivacyBehavior
├── Identity/          ICurrentActor, IScopeResolver, RoleRequirementAttribute
├── Scheduling/        TimeStatusCalculator, ReminderPolicy (BR-ONB-07)
├── Tickets/           ITicketGateway (cổng sang M3)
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
│                      PostTicketProgress, CompleteTicket), TicketGateway (cài đặt ITicketGateway)
├── Infrastructure/    Persistence/ (tkt_ticket, tkt_ticket_history)
└── Api/               Controllers/ExecutionTicketsController.cs

HRM.Onboarding/
├── Domain/            OnboardingTemplate, OnboardingProcess, ProcessPerson, OnboardingCase, Document, DocumentField,
│                      DocumentFlag, Consent, PolicyAck, Mail, TrackMessage, Session, IntegrationPlan
├── Application/       Templates/, Processes/, Steps/, Assignment/, Outcomes/, Preparation/, Tracking/,
│                      Documents/, Portal/, Mail/, Library/, Integration/
├── Infrastructure/    Persistence/Configurations (onb_*), Repositories, OnboardingReadDb
└── Api/               Controllers (một controller / tag OpenAPI), Contracts/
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

- Controllers: `<Tag>Controller` (PascalCase, số nhiều theo resource), route khớp `paths` trong [openapi.yaml](api/openapi.yaml), ví dụ `ProcessesController` → `/api/v1/onboarding/processes`.
- MediatR request: `<OperationId>Command` / `<OperationId>Query`; handler `<OperationId>Handler`; validator `<OperationId>Validator` (ADR-014).
- Entities: tên nghiệp vụ tiếng Anh số ít (`OnboardingProcess`, `ProcessStep`, `Outcome`, `ExecutionTicket`, `OffboardingProcess`, `Leaver`, `HandoverItem`).
- Request/response DTO: tên schema trong OpenAPI (`ProcessCreate`, `ProcessDetail`, `TicketComplete`, `ExecutionTicket`); hậu tố `Request`/`Response` chỉ dùng khi schema không có tên.
- Repository interfaces: `I<Aggregate>Repository`; đọc nhiều bảng: `I<Module>ReadDb`.
- Mã lỗi (`ProblemDetails.errorCode`): theo [api/README](api/README.md#errors), `UPPER_SNAKE` không tiền tố module — chung `VALIDATION_FAILED`, `ACCESS_DENIED`, `RESOURCE_NOT_FOUND`, `BUSINESS_CONFLICT`, `INTERNAL_SERVER_ERROR`; nghiệp vụ như `PUBLISH_VALIDATION_FAILED`, `ASSET_CODE_REQUIRED`, `OUTCOMES_OPEN`. Hằng số đặt ở `HRM.SharedKernel/Primitives/ErrorCodes.cs`.
- Frontend: file `kebab-case.tsx`, component `PascalCase`, hook `useXxx`, hàm API trùng `operationId`.
- Casing: SQL `snake_case`; C# `PascalCase`; JSON `camelCase`; enum JSON `UPPER_SNAKE` (khớp OpenAPI).

## 6. API-to-Folder Ownership

Every API operation has exactly one frontend feature owner, one API controller, and one Application module. Đường dẫn Application tương đối với solution `hrm/src`; frontend tương đối với `hrm-web/src`.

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
│   ├── queries.ts            # useXxx() — mỗi hàm một operationId GET
│   └── mutations.ts          # useXxx() — mỗi hàm một operationId ghi; invalidate keys
├── components/               # component riêng của feature
├── pages/                    # route entry (lazy import trong app/router.tsx)
├── <feature>.permissions.ts  # ẩn/hiện theo vai trò; không thay kiểm tra ở API
├── <feature>.validation.ts   # zod: kiểm tra UX phía client; API vẫn là nguồn quyết định
├── <feature>.test.tsx        # Vitest + Testing Library
└── index.ts                  # export công khai duy nhất của feature
```

Rules:

- Feature chỉ import từ `components/`, `services/`, `lib/`, `features/process-engine`, `features/tracker`; không import nội bộ của feature khác (chỉ qua `index.ts`).
- Chỉ `services/http.ts` gọi `fetch`; hook trong `api/` là nơi duy nhất gọi `http`.
- Test đặt cạnh file (`*.test.tsx`); handler MSW đặt ở `src/test/handlers`.

### 7.2 Backend Module Template

```text
HRM.<Module>/
├── <Module>Module.cs                     # AddOnboardingModule(): MediatR, validators, policies, repositories
├── Domain/
│   ├── <Aggregate>.cs                    # OnboardingProcess, OnboardingCase, ...
│   ├── <Aggregate>Errors.cs              # mã lỗi nghiệp vụ (ONB_*, OFB_*)
│   └── Events/                           # domain event → outbox
├── Application/
│   ├── <Feature>/
│   │   ├── <OperationId>Command.cs       # hoặc <OperationId>Query.cs — tên khớp operationId
│   │   ├── <OperationId>Handler.cs
│   │   ├── <OperationId>Validator.cs     # FluentValidation
│   │   ├── <Feature>Policy.cs            # vai trò + phạm vi (x-roles, x-scope)
│   │   └── Dtos.cs                       # response DTO (khớp schema OpenAPI)
│   └── Abstractions/                     # I<Aggregate>Repository, I<Module>ReadDb, gateway sang module khác
├── Infrastructure/
│   └── Persistence/
│       ├── Configurations/<Entity>Configuration.cs   # onb_* / ofb_* — snake_case
│       ├── Repositories/<Aggregate>Repository.cs
│       └── <Module>ReadDb.cs             # truy vấn đọc AsNoTracking + projection
└── Api/
    ├── Controllers/<Tag>Controller.cs    # mỏng: DTO ↔ request, ISender.Send
    └── Contracts/<Tag>/                  # request DTO (khớp schema OpenAPI)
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
HRM.Tests            → mọi project
```

Forbidden dependencies:

- `HRM.Domain`, `HRM.SharedKernel` tham chiếu EF Core, ASP.NET Core, Npgsql.
- `HRM.Onboarding` tham chiếu `HRM.Offboarding` (và ngược lại) hoặc `HRM.TicketManagement` trực tiếp; đi qua interface trong `HRM.Application`.
- Namespace `*.Api` gọi `HrmDbContext`.
- Frontend `features/<a>` import `features/<b>/components/*`.

Cưỡng chế: architecture test bằng NetArchTest trong `HRM.Tests/Architecture` chạy ở CI (ADR-017); ESLint `no-restricted-imports` cho ranh giới feature.

## 9. Configuration and Secret Placement

```text
hrm/src/
├── HRM.Api/appsettings.json               # cấu hình không bí mật: ngưỡng DUE_SOON, giờ hạn mặc định 17:30, múi giờ
├── HRM.Api/appsettings.Development.json   # IdP giả lập, FileStorage:Local
├── .env                                   # KHÔNG commit: chuỗi kết nối, OIDC client secret, SMTP, khoá AI/OCR, S3
└── hrm-web/.env.local                     # KHÔNG commit: VITE_OIDC_AUTHORITY, VITE_OIDC_CLIENT_ID, VITE_API_MODE
```

- Secret không bao giờ commit; dev đọc từ `dotnet user-secrets` / Aspire parameters, production từ biến môi trường của Docker Compose (`env_file`).
- Bundle SPA chỉ chứa giá trị công khai `VITE_*` (authority, client id, chế độ mock). Không đưa khoá API hay chuỗi kết nối vào frontend.
- Tệp tải lên lưu ở kho tệp qua `IFileStorage` (dev: `HRM.Api/App_Data/files`, đã `.gitignore`; production: S3-compatible). Database chỉ lưu metadata `shared_file_object`.
- Tham số nghiệp vụ có thể đổi (ngưỡng, giờ hạn, số lần nhắc) đọc qua `IOptions<HrmRules>` để chỉnh không cần build lại.

## 10. Step 5 Verification Checklist

- [x] Current frontend structure and its status are documented.
- [x] Target feature-based structure covers all screens (P-ONB-01…18).
- [x] Shared-versus-feature ownership rules are explicit.
- [x] Backend projects correspond to the defined layers.
- [x] All API operations have a frontend, controller, and Application owner (mục 6).
- [x] All C3 components map to folders (mục 4).
- [x] Reference directions and forbidden dependencies are explicit.
- [x] Test locations are defined (`HRM.Tests`, `hrm-web/src/**/*.test.tsx`).
- [x] Naming, configuration, and secrets rules are defined.
- [x] The document distinguishes target structure from implemented source code.

## 11. Future Implementation Scope

Bước này chưa tạo project hay thư mục. Sprint 1 (Foundation, xem [09-step-7-readiness](09-step-7-readiness.md)) tạo khung `HRM.SharedKernel`, `HRM.Domain`, `HRM.Application`, `HRM.Infrastructure`, các project module, `services/` của SPA và architecture test. Thiết kế lớp chi tiết: [UML](architecture/uml/README.md).
