# Class Diagrams — Hồ sơ offboarding, Handover

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

Cùng quy ước lớp với [Onboarding](../../../../onboarding/docs/architecture/uml/01-class-diagrams.md): DTO ở `Modules/Offboarding/Features (*Response.cs)`; command, handler, policy, validator, interface repository ở Application; entity ở Domain; repository ở Infrastructure.

## 1. Hồ sơ offboarding theo LWD (`HRM.Offboarding`)

```mermaid
classDiagram
    direction TB

    class CasesEndpoints {
        +ListAsync(CaseQuery) Task~IActionResult~
        +CreateAsync(OffboardingCreate) Task~IActionResult~
        +GetAsync(long) Task~IActionResult~
        +UpdateAsync(long, OffboardingUpdate) Task~IActionResult~
        +ChangeLwdAsync(long, LwdChange) Task~IActionResult~
        +PublishAsync(long) Task~IActionResult~
        +CloseAsync(long, CaseClose) Task~IActionResult~
    }
    class ChangeLastWorkingDayCommand {
        <<record>>
        +long CaseId
        +DateOnly LastWorkingDay
        +bool AgreedEarlier
        +int Version
    }
    class CreateOffboardingCommand {
        <<record>>
        +ProcessType Type
        +string Name
        +ReasonCode Reason
        +DateOnly LastWorkingDay
        +long? TemplateId
        +long[] ResignationIds
        +LeaverDraft[] Leavers
    }
    class ChangeLastWorkingDayHandler
    class CreateOffboardingHandler
    class CloseOffboardingHandler
    class OffboardingPolicy {
        +bool CanEdit(Actor, OffboardingProcess)
        +bool CanView(Actor, OffboardingProcess)
    }
    class OffboardingProcess {
        +ReasonCode Reason
        +DateOnly LastWorkingDay
        +DateOnly PaymentDueDate
        +long? ClosedOutstandingOwnerId
        +string? ClosedNote
        +static OffboardingProcess FromTemplate(OffboardingTemplate, string, ReasonCode, DateOnly, DueDateCalculator)
        +Result ChangeLastWorkingDay(DateOnly, bool agreedEarlier, NoticePeriodCalculator, DueDateCalculator, PaymentDueCalculator)
        +Result Publish(PublishChecker, NoticePeriodCalculator)
        +Result~CloseResult~ Close(CloseConditions, long? outstandingOwner, string? note)
    }
    class Leaver {
        +long Id
        +long EmployeeId
        +long? ResignationId
        +ContractType ContractType
        +DateOnly SubmittedAt
        +DateOnly EarliestLwd
        +long ManagerId
        +LeaverSource Source
        +LeaverStatus Status
    }
    class NoticePeriodCalculator {
        +DateOnly EarliestLwd(ContractType, DateOnly submittedAt, bool onProbation)
    }
    class PaymentDueCalculator {
        +DateOnly For(DateOnly lwd)
    }
    class CloseConditions {
        <<value object>>
        +bool HandoverConfirmed
        +bool ReturnsResolved
        +bool ClearanceComplete
        +bool SettlementSent
        +bool DocumentsIssued
        +IReadOnlyList~string~ Missing()
    }
    class IOffboardingProcessRepository {
        <<interface>>
        +GetForUpdateAsync(long, CancellationToken) Task~OffboardingProcess~
        +AddAsync(OffboardingProcess, CancellationToken) Task
    }
    class IAssetLedger {
        <<interface>>
        +ListOpenForEmployeeAsync(long employeeId, CancellationToken) Task~AssetLedgerEntry[]~
    }
    class OffboardingProcessRepository

    CasesEndpoints --> ISender
    ISender ..> ChangeLastWorkingDayHandler
    ISender ..> CreateOffboardingHandler
    ISender ..> CloseOffboardingHandler
    ChangeLastWorkingDayHandler ..> ChangeLastWorkingDayCommand
    CreateOffboardingHandler ..> CreateOffboardingCommand
    ChangeLastWorkingDayHandler --> OffboardingPolicy
    ChangeLastWorkingDayHandler --> IOffboardingProcessRepository
    CreateOffboardingHandler --> IAssetLedger
    OffboardingProcess --|> ProcessBase
    OffboardingProcess "1" *-- "many" Leaver
    OffboardingProcess ..> NoticePeriodCalculator
    OffboardingProcess ..> PaymentDueCalculator
    CloseOffboardingHandler ..> CloseConditions
    OffboardingProcessRepository ..|> IOffboardingProcessRepository
```

`ProcessBase`, `ProcessStep`, `Outcome`, `PrepTask`, `DueDateCalculator`, `PublishChecker`: xem [engine Onboarding](../../../../onboarding/docs/architecture/uml/01-class-diagrams.md#1-engine-process-dùng-chung-hrmdomainprocessengine-adr-009). `OffboardingProcess.Anchor()` trả `LastWorkingDay`; `dayOffset` hiểu là `lwd_offset`.

## 2. Handover

```mermaid
classDiagram
    direction TB

    class HandoverEndpoints {
        +ListAsync(long leaverId) Task~IActionResult~
        +CreateAsync(long leaverId, HandoverItemWrite) Task~IActionResult~
        +UpdateAsync(long itemId, HandoverItemWrite) Task~IActionResult~
        +SendAsync(long leaverId, HandoverSend) Task~IActionResult~
        +RespondAsync(long itemId, HandoverResponse) Task~IActionResult~
        +ScheduleSessionAsync(long leaverId, SessionCreate) Task~IActionResult~
        +ConfirmCompleteAsync(long leaverId) Task~IActionResult~
    }
    class RespondHandoverItemCommand {
        <<record>>
        +long ItemId
        +HandoverAction Action
        +string? Text
    }
    class RespondHandoverItemValidator
    class RespondHandoverItemHandler
    class ConfirmHandoverCompleteHandler
    class HandoverPolicy {
        +bool IsReceiver(Actor, HandoverItem)
        +bool CanEdit(Actor, Leaver)
        +bool IsManager(Actor, Leaver)
    }
    class HandoverItem {
        +long Id
        +long LeaverId
        +long? ReceiverId
        +HandoverKind Kind
        +string Title
        +string? Details
        +string? Link
        +HandoverStatus Status
        +string? Question
        +string? ReturnReason
        +DateTimeOffset? RespondedAt
        +Result Send(long receiverId)
        +Result Confirm(Actor, DateTimeOffset)
        +Result Question(Actor, string)
        +Result Return(Actor, string)
    }
    class HandoverSession {
        +long LeaverId
        +long ReceiverId
        +DateTimeOffset StartAt
        +DateTimeOffset EndAt
        +string Place
        +SessionStatus Status
    }
    class HandoverCompletion {
        +long LeaverId
        +long ManagerId
        +DateTimeOffset ConfirmedAt
    }
    class IHandoverRepository {
        <<interface>>
        +GetItemForUpdateAsync(long, CancellationToken) Task~HandoverItem~
        +ListForLeaverAsync(long, CancellationToken) Task~HandoverItem[]~
    }
    class IAvailabilityService {
        <<interface>>
        +IsFreeAsync(long userId, DateTimeOffset, DateTimeOffset, CancellationToken) Task~bool~
    }
    class HandoverRepository

    HandoverEndpoints --> ISender
    ISender ..> RespondHandoverItemHandler
    ISender ..> ConfirmHandoverCompleteHandler
    RespondHandoverItemValidator ..> RespondHandoverItemCommand
    RespondHandoverItemHandler --> HandoverPolicy
    RespondHandoverItemHandler --> IHandoverRepository
    ConfirmHandoverCompleteHandler ..> HandoverCompletion : creates
    HandoverItem ..> HandoverSession
    HandoverRepository ..|> IHandoverRepository
```

`Details`, `Link` nullable tới khi chốt D-OFB-04 (ADR-012); nếu chốt phương án B thì bỏ hai thuộc tính và trường tương ứng trong `HandoverItemWrite`. `ConfirmHandoverComplete` chỉ thành công khi mọi hạng mục đã gửi ở trạng thái `ACCEPTED`.

## 3. Shared Enums

| Code enum | Database column | Values |
|---|---|---|
| `ReasonCode` | `ofb_process.reason_code`, `ofb_resignation_request.reason_code` | `RESIGNATION`, `CONTRACT_END`, `PROBATION_FAILED`, `MUTUAL_AGREEMENT`, `COMPANY_TERMINATION`, `RETIREMENT`, `ENTITY_TRANSFER`, `ABANDONMENT` |
| `CaseStatus` | `ofb_process.status` | `DRAFT`, `RUNNING`, `AWAITING_SETTLEMENT`, `CLOSED`, `CLOSED_WITH_OUTSTANDING`, `CANCELLED` |
| `StepPhase` | `ofb_step.phase` | `BEFORE_LWD`, `LWD`, `AFTER_LWD` |
| `LeaverSource` | `ofb_leaver.source` | `APPROVED_REQUEST`, `MANAGER_PROPOSAL`, `EXCEL`, `MANUAL` |
| `HandoverKind` | `ofb_handover_item.kind` | `PROJECT`, `DOCUMENT`, `CONTACT`, `ADMIN_RIGHT`, `OTHER` |
| `HandoverStatus` | `ofb_handover_item.status` | `DRAFT`, `SENT`, `QUESTIONED`, `RETURNED`, `ACCEPTED` |
| `HandoverAction` | (request) | `CONFIRM`, `QUESTION`, `RETURN` |
| `TimeStatus` | không lưu (ADR-006) | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` |

`AWAITING_SETTLEMENT`: sau LWD, chờ quyết toán và giấy tờ. Giá trị khớp `CaseStatus` trong `openapi.yaml` và enum `ofb_process_status` ở [DATABASE.md](../../DATABASE.md).

## 4. Mapping Boundaries

- API DTO ↔ command trong controller; entity không ra khỏi Application.
- Query đọc dữ liệu nhạy cảm (clearance, quyết toán, exit interview, tin nội bộ) trả DTO có đánh dấu `[Sensitive]` và đi qua `PrivacyBehavior` → `IPrivacyFilter` (ADR-010).
- Offboarding đọc Sổ cấp phát qua `IAssetLedger`, không đọc bảng `shared_asset_ledger` trực tiếp.
- Không bao giờ đi qua ranh giới: nội dung bàn giao trong log; số tiền quyết toán do AI tạo ra.

## 5. DTO Naming Convention

**Status:** ACCEPTED — như Onboarding: tên schema OpenAPI cho DTO, `<OperationId>Command` / `<OperationId>Query` cho MediatR.

**Related:** [C4 Level 4](../c4/04-code.md) · [Database](../../DATABASE.md) · [Sequence diagrams](02-sequence-diagrams.md)
