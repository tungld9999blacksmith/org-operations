# Backend structure and API conventions

## Goals

The HRM backend is a **modular monolith** running in one process `HRM.Api` (ADR-002, ADR-015). Each business module is a class library, and each use case is a **vertical slice**. Three principles:

- **Vertical slice**: one `operationId` = one folder `Features/<UseCase>/` with command, validator, handler, endpoint.
- **Clean architecture inside a module**: dependencies point from the outside in. The domain knows nothing about HTTP, EF Core, or Redis.
- **Minimal shared kernel**: `HRM.SharedKernel`, `HRM.ProcessKernel` and `HRM.Platform.Abstractions` contains only common building blocks, no business logic.

Original decisions: [ADR-018](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) and ADRs 014, 023–029. The full ADR table is in [reference.md](reference.md).

## Folder structure

```text
hrm/src/
├── HRM.slnx
├── Directory.Build.props               # net10.0, nullable, InternalsVisibleTo for tests
├── Host/
│   ├── HRM.Api/                        # the only executable: Program.cs, Dockerfile, appsettings
│   ├── HRM.AppHost/                    # Aspire, development only
│   └── HRM.ServiceDefaults/            # OpenTelemetry, health, resilience
├── Shared/
│   ├── HRM.SharedKernel/               # Entity, AggregateRoot, Result, Error, ErrorCodes
│   ├── HRM.ProcessKernel/              # process engine shared by Onboarding and Offboarding (ADR-009), TimeStatus
│   └── HRM.Platform.Abstractions/      # port: IClock, ICurrentUser, IUnitOfWork, IOutbox, IDistributedLock, IEndpoint...
├── Platform/
│   ├── HRM.Platform.Persistence/       # the single HrmDbContext, migrations, schema "hrm"
│   ├── HRM.Platform.Infrastructure/    # adapters: authentication, validation pipeline, Problem Details, Redis lock
│   └── HRM.Platform.AI/                # M.E.AI, Semantic Kernel, masking, vector store (xem ai-platform.md)
└── Modules/
    ├── Onboarding/                     # 15 operations so far (sprint 2)
    ├── Offboarding/                    # skeleton, no slices yet
    ├── TicketManagement/, Assets/, Organization/, IdentityAccess/
    ├── Notifications/, Assistant/, TeamsIntegration/, ComplianceInspection/
    └── (each module has the layout below)
```

Layout of one module (for example `Modules/Onboarding`):

```text
Modules/Onboarding/
├── Domain/                    # aggregates, child entities, enums, pure rules; Repositories/ (ports, internal)
├── Interfaces/                # the ONLY public part: API for other modules, configuration options, integration events
├── Common/                    # OnboardingAccess (permissions), ErrorMapping, Mappers/, Responses/, Bodies/, Validation/
├── Infrastructure/
│   └── Persistence/           # IEntityTypeConfiguration, ProcessRepository (implements the port)
├── Features/<UseCase>/        # Command, Validator, Handler, Endpoint (+ Response when separate)
└── OnboardingModule.cs        # AddOnboardingModule(), MapOnboardingEndpoints()
```

Real example: [Modules/Onboarding](../../../src/Modules/Onboarding/) (15 slices, `Common/Responses/ProcessResponses.cs`, `Infrastructure/Persistence/ProcessRepository.cs`).

## Responsibility of each area

| Folder | Contains | Must not contain |
|---|---|---|
| `Domain` | Aggregate (`OnboardingProcess`), child entities, enums, business rules, repository port (`IProcessRepository`) | EF Core, HTTP, DTO, configuration |
| `Interfaces` | Interfaces for other modules, integration records, `OnboardingOptions` | `internal` types of Domain |
| `Common` | Domain → response mapper, `Result` → HTTP mapping, permission helpers, shared validators | Business logic used by only one slice |
| `Infrastructure` | `IEntityTypeConfiguration`, repositories, adapters implementing ports | Used directly from `Features` |
| `Features/<UseCase>` | One command/query, validator, handler, endpoint | Calls other slices |

## Dependency rules

| Folder | May depend on |
|---|---|
| `Domain` | `HRM.SharedKernel`, `HRM.ProcessKernel` (Onboarding, Offboarding only) |
| `Interfaces` | `Domain`, `HRM.SharedKernel`, `HRM.Platform.Abstractions` |
| `Common` | `Domain`, `Interfaces` |
| `Infrastructure` | `Domain`, `Common`, `HRM.Platform.Persistence` |
| `Features` | `Domain`, `Common`, `Interfaces`, `HRM.Platform.Abstractions` — **not** `Infrastructure` or `HRM.Platform.Persistence` |
| Other modules | Only the `Interfaces` of this module |
| `HRM.Api` | Only calls `Add<Module>Module()` and `Map<Module>Endpoints()` |

There is no automatic check yet. The project `HRM.ArchitectureTests` exists but has no tests, and NetArchTest is not added (see [testing.md](testing.md)).

## Flow of one request

```text
HTTP ──► IEndpoint.Map (Features/<UseCase>/<UseCase>Endpoint.cs)
           │  reads route/body, builds the Command, calls ISender
           ▼
        MediatR pipeline
           │  ValidationBehavior: runs every FluentValidation validator, errors → ValidationException
           ▼
        Handler.Handle
           │  checks permissions (ICurrentUser) → loads the aggregate through the port → calls the aggregate method
           │  → IUnitOfWork.SaveChangesAsync → returns Result<T>
           ▼
        Result.ToHttpResult()  (Common/ResultHttpExtensions.cs)
           ├─ success → 200 / 201 / 204 (JSON)
           └─ failure → Problem Details (errorCode, violations/errors, traceId)

Exceptions not caught in the handler → HrmExceptionHandler (Platform/HRM.Platform.Infrastructure/Errors)
   ValidationException → 400 · ConcurrencyException → 409 · BadHttpRequest → 400 · other → 500 (no details exposed)
```

Rules:

- **Endpoints contain no business logic**: they only map HTTP → command and `Result` → HTTP.
- **Handlers do not use EF Core, `DbContext` or HTTP types**. A handler only talks to ports in `Domain/Repositories` and `IUnitOfWork`.
- **Business logic lives in the aggregate**. The handler checks permissions, loads data, calls the aggregate, saves.
- **Validation is separate from the domain**: format (length, enum, email) in FluentValidation; state rules (edit only in Draft, D0 must be after today) in the aggregate.

## Naming

| Type | Convention | Example |
|---|---|---|
| Slice | `Features/<OperationId PascalCase>/` | `Features/PublishProcess/` |
| Request | `<OperationId>Command` or `<OperationId>Query` | `PublishProcessCommand` |
| Endpoint | `<OperationId>Endpoint : IEndpoint`, `.WithName("<operationId>")` | `PublishProcessEndpoint` |
| HTTP body | `<Schema>Body` in `Common/Bodies` | `CreateProcessBody`, `PersonWriteBody` |
| Table | module prefix, snake_case | `onb_process`, `ofb_leaver` |
| Route | `/api/v1` + the path in openapi | `/api/v1/onboarding/processes/{processId}` |

`operationId` comes from [openapi.yaml](../../../onboarding/docs/api/openapi.yaml). That name stays stable because the frontend and the documents refer to it.

## Data formats in the API

| Content | Convention | Mechanism |
|---|---|---|
| Enum in JSON | API name `SNAKE_UPPER`: `BATCH`, `NEW_HIRE`, `DONE_ON_TIME` | `JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)` registered in `Program.cs` |
| Enum in the DB | C# name `PascalCase`: `Draft`, `Running`, `Batch` | `HasConversion<string>()`; check constraints use the same names (see [database.md](database.md)) |
| Date | `YYYY-MM-DD` (`DateOnly`) | STJ default |
| Point in time | ISO 8601 UTC (`DateTimeOffset`) | stored as `timestamptz` |
| Time of day | string `HH:mm` | `TimeParser` (STJ does not read `TimeOnly` of type `11:00`) |
| Time status | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` | calculated on read by `TimeStatusCalculator` (ADR-006), not stored |

## Errors

Error codes come only from `ErrorCodes` (`Shared/HRM.SharedKernel/ErrorCodes.cs`), in sync with `onboarding/docs/api/README.md`. Do not add a new code before updating the document.

| `errorCode` | HTTP | When |
|---|---|---|
| `VALIDATION_FAILED` | 400 | Data in the wrong format or breaking a field rule (`errors` by field name) |
| `AUTH_INVALID_CREDENTIALS` | 401 | Authentication missing or wrong |
| `ACCESS_DENIED` | 403 | Signed in, but the role is not enough |
| `RESOURCE_NOT_FOUND` | 404 | Does not exist or is out of scope |
| `BUSINESS_CONFLICT` | 409 | Wrong status, or `version` is stale |
| `CASE_ALREADY_OPEN` | 409 | The new hire already has an open case in another process (BR-ONB-01) |
| `PUBLISH_VALIDATION_FAILED` | 422 | Not eligible for publishing (BR-ONB-16), with `violations[]` |
| `INTERNAL_SERVER_ERROR` | 500 | Unexpected error; full log on the server |

Example `422`:

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process not eligible for publishing",
  "status": 422,
  "detail": "Step \"Receive laptop\" has no location.",
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "traceId": "00-83804babb140d0680b952d5716da27b4-c7fd6d0c58ab8015-01",
  "violations": [
    { "rule": "BR-ONB-16", "target": "step:1", "message": "Step \"Receive laptop\" has no location." }
  ]
}
```

Example `400` with errors per field:

```json
{
  "errorCode": "VALIDATION_FAILED",
  "status": 400,
  "errors": { "Name": ["Enter the process name."], "People[0].Email": ["The email format is not valid."] }
}
```

Rules for writing errors:

- Messages are in English and say what to do: "Select an end date after the start date."
- `traceId` comes from `Activity.Current` or `HttpContext.TraceIdentifier`. When you report an error to the user, include the `traceId` to look up the log.
- Do not return stack traces or exception content to the client on a 500 error.

## Permissions

- `ICurrentUser.UserId` comes from the claim `NameIdentifier`. `IsInRole` reads the claim `role`.
- Onboarding roles: `ONB_HR` (read and write), `ONB_HR_ADMIN` (read only). Checked in the handler through `OnboardingAccess.CanManage` and `CanView`.
- Without permission, return `ACCESS_DENIED` (403). Callers outside the data scope get `RESOURCE_NOT_FOUND` (404) so that existence is not revealed.
- Roles come from the HRM database, not the IdP (ADR-016). This waits for the IdentityAccess module (sprint 1). For now the claims come from the JWT or the simulated headers.

## Concurrency conflicts

The aggregate root has the column `version` as an optimistic lock (ADR-013):

- On every write, the aggregate increments `Version` (method `Touch`).
- The client sends the `version` it read. The handler compares it with `process.Version` and returns `BUSINESS_CONFLICT` when they differ.
- If two transactions write at the same time, EF Core throws `DbUpdateConcurrencyException`. `HrmDbContext` converts it to `ConcurrencyException`, and `HrmExceptionHandler` returns 409.

## How to add a use case

Example: add the operation `getProcessSummary` (only an example).

1. **Read the contract** in `openapi.yaml`: path, method, request, response, `x-roles`, error codes.
2. **Domain**: if a new rule is needed, add a method to the aggregate that returns `Result`. Do not bring DTOs into the Domain.
3. **Port**: if a new query is needed, add a method to `Domain/Repositories/I<Aggregate>Repository.cs`, implemented in `Infrastructure/Persistence`.
4. **Slice**: create `Features/GetProcessSummary/` with:
   - `GetProcessSummaryQuery.cs`: `internal sealed record GetProcessSummaryQuery(long ProcessId) : IQuery<ProcessSummaryResponse>;`
   - `GetProcessSummaryValidator.cs`: `AbstractValidator<GetProcessSummaryQuery>`.
   - `GetProcessSummaryHandler.cs`: checks permissions, loads, calls the domain, returns `Result`.
   - `GetProcessSummaryEndpoint.cs`: `IEndpoint`, `MapGet(...).WithName("getProcessSummary").RequireAuthorization()`.
5. **Response and mapper**: reuse `Common/Responses` if it exists. Add a mapper to `Common/Mappers` when two or more slices use it.
6. **Registration**: nothing more to do if `MediatR`, `AddValidatorsFromAssembly` and `MapEndpointsFromAssembly` already scans the module assembly.
7. **Test**: unit tests for the aggregate in `Tests/HRM.UnitTests/<Module>/`. Try the endpoint with [testing-onboarding-api.md](testing-onboarding-api.md).
8. **Documents**: update the operation table in `onboarding/docs/api/README.md` (the part "Implementation status") and [RUNNING_LOCAL_BACKEND.MD](../../../src/RUNNING_LOCAL_BACKEND.MD) section 8.

Slice constraints:

- A slice does not call another slice. Logic shared by two or more slices moves to `Domain`, `Common` or behind a port.
- Side effects (email, notifications) go through the outbox in the same transaction (ADR-026, not implemented; see [outbox.md](outbox.md)).
- Do not use `DateTime.Now` or `DateTime.UtcNow` in the Domain or handlers. Take the time from `IClock` (NFR-TIME-01).

## Incomplete points

- `templateId`, `notes`, `phone`, `note` in openapi are not stored yet; the body ignores these fields.
- `busyAssignees`, `acceptedTickets`, `totalTickets` are always empty or 0 until the ticket and availability modules exist.
- The permission "the assignee updates their own prep task" does not exist yet; currently HR only.
- Full details are in [RUNNING_LOCAL_BACKEND.MD](../../../src/RUNNING_LOCAL_BACKEND.MD) section 8.
