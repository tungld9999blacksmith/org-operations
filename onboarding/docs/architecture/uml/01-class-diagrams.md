# Class Diagrams — Engine process, Processes, Execution tickets

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

DTOs belong to the API tier (`Modules/Onboarding/Features (*Response.cs)`); commands, handlers, policies, validators, and repository interfaces belong to Application; entities belong to Domain; repository implementations belong to Infrastructure (ADR-013, 014).

Read the diagrams as **Presentation → Application → Domain ← Infrastructure**; dashed realization arrows indicate interface implementations.

## 1. Shared process engine (`Shared/HRM.ProcessKernel`, ADR-009)

Onboarding (anchor D0) and Offboarding (anchor LWD) inherit the same model; they differ in how the anchor is calculated and in the conditions for publishing.

```mermaid
classDiagram
    direction TB

    class ProcessBase {
        <<abstract>>
        +long Id
        +string Code
        +string Name
        +ProcessType Type
        +ProcessStatus Status
        +int Version
        +DateTimeOffset? PublishedAt
        +IReadOnlyList~ProcessStep~ Steps
        +IReadOnlyList~PrepTask~ PrepTasks
        #DateOnly Anchor()*
        +Result AddStep(StepDraft)
        +Result UpdateStep(long, StepDraft)
        +Result RemoveStep(long)
        +void RecalculateDueDates(DueDateCalculator)
    }
    class ProcessStep {
        +long Id
        +string Title
        +StepPhase Phase
        +int DayOffset
        +TimeOnly? StartTime
        +TimeOnly? EndTime
        +bool DeadlineOnly
        +string? Location
        +string? PersonAction
        +OwnerAssignment Owner
        +long? TicketId
        +DateTimeOffset DueAt
        +DateTimeOffset? DeletedAt
        +IReadOnlyList~Outcome~ Outcomes
        +IReadOnlyList~StepVariant~ Variants
        +Result Assign(OwnerAssignment)
        +Result SetVariants(IEnumerable~StepVariant~)
    }
    class OwnerAssignment {
        <<value object>>
        +OwnerMode Mode
        +long? DepartmentId
        +long? UserId
        +OwnerStatus Status
        +string? DeclineReason
    }
    class Outcome {
        +long Id
        +string Text
        +AssigneeType AssigneeType
        +string AssigneeRef
        +DateTimeOffset DueAt
        +DateTimeOffset? CompletedAt
        +long? CompletedBy
        +string? CompletedRole
        +bool OnBehalf
        +Result Complete(Actor, DateTimeOffset)
        +Result Reopen(Actor)
        +Result Acknowledge(long personId, DateTimeOffset)
    }
    class StepVariant {
        +long PersonId
        +string Kind
        +string Value
    }
    class PrepTask {
        +long Id
        +string Text
        +AssigneeType AssigneeType
        +string AssigneeRef
        +DateTimeOffset DueAt
        +DateTimeOffset? DoneAt
        +string? NotApplicableReason
        +Result MarkDone(Actor, DateTimeOffset)
        +Result MarkNotApplicable(string reason)
    }
    class DueDateCalculator {
        +DueDateCalculator(IWorkingCalendar, HrmRules)
        +DateTimeOffset For(DateOnly anchor, int dayOffset, TimeOnly? endTime, bool deadlineOnly)
    }
    class PublishChecker {
        +IReadOnlyList~RuleViolation~ Check(ProcessBase)
    }
    class TimeStatusCalculator {
        +TimeInfo For(DateTimeOffset dueAt, DateTimeOffset? completedAt, DateTimeOffset now, bool timed)
    }

    ProcessBase "1" *-- "many" ProcessStep
    ProcessBase "1" *-- "many" PrepTask
    ProcessStep "1" *-- "many" Outcome
    ProcessStep "1" *-- "many" StepVariant
    ProcessStep *-- OwnerAssignment
    ProcessBase ..> DueDateCalculator
    ProcessBase ..> PublishChecker
```

## 2. Processes — edit and publish (`HRM.Onboarding`)

```mermaid
classDiagram
    direction TB

    class ProcessesEndpoints {
        +ListAsync(ProcessQuery) Task~IActionResult~
        +CreateAsync(ProcessCreate) Task~IActionResult~
        +GetAsync(long) Task~IActionResult~
        +UpdateAsync(long, ProcessUpdate) Task~IActionResult~
        +ChangeStartDateAsync(long, StartDateChange) Task~IActionResult~
        +PublishAsync(long) Task~IActionResult~
    }
    class ProcessCreate {
        +ProcessType type
        +string name
        +DateOnly startDate
        +long? templateId
    }
    class ProcessDetail {
        +long id
        +string code
        +ProcessStatus status
        +ProcessPerson[] people
        +Step[] steps
        +PrepTask[] prepTasks
        +int version
    }
    class CreateProcessCommand {
        <<record>>
        +ProcessType Type
        +string Name
        +DateOnly StartDate
        +long? TemplateId
    }
    class PublishProcessCommand {
        <<record>>
        +long ProcessId
    }
    class ChangeProcessStartDateCommand {
        <<record>>
        +long ProcessId
        +DateOnly StartDate
        +int Version
    }
    class PublishProcessHandler {
        +Handle(PublishProcessCommand, CancellationToken) Task~Result~ProcessDetail~~
    }
    class CreateProcessValidator {
        +CreateProcessValidator(IClock)
    }
    class ProcessPolicy {
        +bool CanEdit(Actor, OnboardingProcess)
        +bool CanView(Actor, OnboardingProcess)
    }
    class OnboardingProcess {
        +long? TemplateId
        +DateOnly StartDate
        +IReadOnlyList~ProcessPerson~ People
        +static OnboardingProcess FromTemplate(OnboardingTemplate, string, DateOnly, DueDateCalculator)
        +Result~IReadOnlyList~OnboardingCase~~ Publish(PublishChecker, IClock)
        +Result ChangeStartDate(DateOnly, DueDateCalculator)
        +Result AddPeople(IEnumerable~PersonDraft~)
        +Result RemovePerson(long, string reason)
    }
    class ProcessPerson {
        +long Id
        +string FullName
        +string JobTitle
        +long DepartmentId
        +long? ManagerId
        +PersonSource Source
        +PersonStatus Status
    }
    class OnboardingCase {
        +long Id
        +long ProcessPersonId
        +CaseStatus Status
        +DateTimeOffset? ReadyDay1At
        +static OnboardingCase Open(ProcessPerson)
    }
    class IOnboardingProcessRepository {
        <<interface>>
        +GetForUpdateAsync(long, CancellationToken) Task~OnboardingProcess?~
        +AddAsync(OnboardingProcess, CancellationToken) Task
        +HasOpenCaseAsync(string personKey, CancellationToken) Task~bool~
    }
    class IOnboardingReadDb {
        <<interface>>
        +GetProcessDetailAsync(long, Actor, CancellationToken) Task~ProcessDetail?~
        +ListProcessesAsync(ProcessQuery, Actor, CancellationToken) Task~Page~ProcessSummary~~
    }
    class ITicketGateway {
        <<interface>>
        +CreateForStepAsync(StepTicketRequest, CancellationToken) Task~long~
        +RescheduleAsync(long ticketId, DateTimeOffset dueAt, CancellationToken) Task
    }
    class OnboardingProcessRepository
    class OnboardingReadDb

    ProcessesEndpoints --> ISender
    ProcessesEndpoints ..> ProcessCreate
    ProcessesEndpoints ..> ProcessDetail
    ISender ..> PublishProcessHandler
    PublishProcessHandler ..> PublishProcessCommand
    PublishProcessHandler --> ProcessPolicy
    PublishProcessHandler --> IOnboardingProcessRepository
    PublishProcessHandler --> ITicketGateway
    PublishProcessHandler --> IOnboardingReadDb
    OnboardingProcess --|> ProcessBase
    OnboardingProcess "1" *-- "many" ProcessPerson
    OnboardingProcess ..> OnboardingCase : creates
    OnboardingProcessRepository ..|> IOnboardingProcessRepository
    OnboardingReadDb ..|> IOnboardingReadDb
    CreateProcessValidator ..> CreateProcessCommand
```

## 3. Execution tickets (`HRM.TicketManagement`, M3)

```mermaid
classDiagram
    direction TB

    class ExecutionTicketsEndpoints {
        +ListMineAsync(TicketQuery) Task~IActionResult~
        +AcceptAsync(long) Task~IActionResult~
        +DeclineAsync(long, TicketDecline) Task~IActionResult~
        +DispatchAsync(long, TicketDispatch) Task~IActionResult~
        +PostProgressAsync(long, TicketProgress) Task~IActionResult~
        +CompleteAsync(long, TicketComplete) Task~IActionResult~
    }
    class CompleteTicketCommand {
        <<record>>
        +long TicketId
        +IReadOnlyList~AssetCodeInput~ AssetCodes
        +string? Note
    }
    class CompleteTicketValidator
    class CompleteTicketHandler {
        +Handle(CompleteTicketCommand, CancellationToken) Task~Result~ExecutionTicketDto~~
    }
    class DeclineTicketHandler
    class TicketPolicy {
        +bool CanRespond(Actor, ExecutionTicket)
        +bool CanDispatch(Actor, ExecutionTicket)
        +bool CanComplete(Actor, ExecutionTicket)
    }
    class ExecutionTicket {
        +long Id
        +string Code
        +TicketKind Kind
        +TicketStatus Status
        +long? AssigneeUserId
        +long? DepartmentId
        +DateTimeOffset AcceptDueAt
        +DateTimeOffset DueAt
        +string SourceModule
        +long SourceStepId
        +int Version
        +Result Accept(Actor, DateTimeOffset)
        +Result Decline(Actor, string reason)
        +Result Dispatch(Actor, long userId)
        +Result PostProgress(Actor, string text)
        +Result~IReadOnlyList~AssetLedgerEntry~~ Complete(Actor, IReadOnlyList~AssetCodeInput~)
    }
    class TicketHistory {
        +long TicketId
        +long ActorId
        +string Action
        +string? Text
        +DateTimeOffset At
    }
    class AssetLedgerEntry {
        +long Id
        +string EmployeeRef
        +string AssetKind
        +string AssetCode
        +DateTimeOffset IssuedAt
        +long IssuedBy
        +long SourceTicketId
        +DateTimeOffset? ReturnedAt
    }
    class IExecutionTicketRepository {
        <<interface>>
        +GetForUpdateAsync(long, CancellationToken) Task~ExecutionTicket?~
    }
    class IStepTicketCallback {
        <<interface>>
        +OnAcceptedAsync(long stepId, long userId, CancellationToken) Task
        +OnDeclinedAsync(long stepId, string reason, CancellationToken) Task
        +OnCompletedAsync(long stepId, Actor, CancellationToken) Task
    }
    class OnboardingStepTicketCallback

    ExecutionTicketsEndpoints --> ISender
    ISender ..> CompleteTicketHandler
    CompleteTicketValidator ..> CompleteTicketCommand
    CompleteTicketHandler --> TicketPolicy
    CompleteTicketHandler --> IExecutionTicketRepository
    CompleteTicketHandler --> IStepTicketCallback
    DeclineTicketHandler --> IStepTicketCallback
    ExecutionTicket "1" *-- "many" TicketHistory
    ExecutionTicket ..> AssetLedgerEntry : creates
    OnboardingStepTicketCallback ..|> IStepTicketCallback
```

`IStepTicketCallback` declared in `Modules/TicketManagement/Interfaces`; Onboarding and Offboarding each implement a class that updates `owner_status` and the expected results of the step when a ticket changes status — M3 does not read the tables `onb_*`.

## 4. Shared Enums

Names and values must match the database (`text` + `CHECK`, ADR-004) and OpenAPI.

| Code enum | Database column | Values |
|---|---|---|
| `ProcessType` | `onb_process.type` | `SINGLE`, `BATCH` |
| `ProcessStatus` | `onb_process.status` | `DRAFT`, `RUNNING`, `DONE` |
| `CaseStatus` | `onb_case.status` | `PREPARING`, `READY_DAY1`, `INTEGRATING`, `CLOSED`, `CANCELLED` |
| `StepPhase` | `onb_step.phase` | `BEFORE`, `DAY1`, `WEEK1` |
| `OwnerMode` | `onb_step.owner_mode` | `DEPT`, `PERSON` |
| `OwnerStatus` | `onb_step.owner_status` | `NONE`, `SENT`, `DEPT_ASSIGNED`, `PENDING`, `ACCEPTED`, `DECLINED` |
| `AssigneeType` | `onb_outcome.assignee_type`, `onb_prep_task.assignee_type` | `DEPT`, `USER`, `NEW_HIRE` |
| `PersonSource` | `onb_process_person.source` | `EHIRING`, `EXCEL`, `OCR`, `MANUAL` |
| `TicketStatus` | `tkt_ticket.status` | `SENT`, `PENDING`, `ACCEPTED`, `DEPT_ASSIGNED`, `DECLINED`, `DONE` |
| `TimeStatus` | not stored (ADR-006) | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` |

## 5. Mapping Boundaries

- API DTO ↔ command/query: trong controller (`ProcessCreate` → `CreateProcessCommand`); entities never leave the Application layer.
- Entity ↔ table: `IEntityTypeConfiguration` trong `Modules/Onboarding/Infrastructure/Persistence`; enums are stored as strings.
- Response DTOs for read queries: projected directly in `OnboardingReadDb`, calculating `timeStatus` with `TimeStatusCalculator` after the read.
- Never crosses a boundary: `HrmDbContext` out of Infrastructure; entities of another module; document photos or full identity numbers in the log/audit.

## 6. DTO Naming Convention

**Status:** ACCEPTED

Request/response DTOs use exactly the schema names in `openapi.yaml` (`ProcessCreate`, `ProcessDetail`, `TicketComplete`, `ExecutionTicket`). Command/query MediatR: `<OperationId>Command` / `<OperationId>Query` (ADR-014). The TypeScript types of the SPA are generated from the same schema, so names match on both sides.

**Related:** [C4 Level 4](../c4/04-code.md) · [Database](../../DATABASE.md) · [Sequence diagrams](02-sequence-diagrams.md)
