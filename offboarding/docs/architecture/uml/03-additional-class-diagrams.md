# Class Diagrams — Remaining V1 Modules (Offboarding)

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

## Resignation (UC-OFB-01)

```mermaid
classDiagram
    direction TB
    class ResignationsEndpoints {
        +EarliestLwdAsync(EarliestLwdQuery) Task
        +CreateAsync(ResignationCreate) Task
        +GetAsync(long) Task
        +DecideAsync(long, ResignationDecision) Task
        +WithdrawAsync(long) Task
    }
    class ResignationRequest {
        +long Id
        +long EmployeeId
        +ReasonCode Reason
        +DateOnly DesiredLwd
        +DateOnly EarliestLwd
        +bool AgreedEarlier
        +long? AgreementFileId
        +ResignationStatus Status
        +DateOnly? ApprovedLwd
        +InitiatedBy InitiatedBy
        +Result Decide(Actor, bool approve, DateOnly? lwd)
        +Result Withdraw(Actor, bool companyAgreed)
    }
    class NoticePeriodCalculator
    class ResignationPolicy {
        +bool CanDecide(Actor, ResignationRequest)
    }
    ResignationsEndpoints --> ISender
    ResignationRequest ..> NoticePeriodCalculator
```

`ResignationPolicy.CanDecide` returns `false` when `actor.EmployeeId == EmployeeId` (BR-OFB-03). `InitiatedBy = MANAGER` is enabled only when D-OFB-01 is confirmed.

## Recovery (UC-OFB-04, 05)

```mermaid
classDiagram
    direction TB
    class RecoveryEndpoints {
        +ListReturnsAsync(long leaverId) Task
        +RecordReturnAsync(long, AssetReturn) Task
        +ListAccessAsync(long leaverId) Task
        +CompleteAccessAsync(long, AccessRevocationDone) Task
        +RequestForwardingAsync(long, ForwardingRequest) Task
    }
    class ReturnItem {
        +long Id
        +long? AssetLedgerId
        +long? AddedManuallyBy
        +long? TicketId
        +ReturnCondition? Condition
        +Result Record(Actor, ReturnCondition, string? note)
    }
    class AccessRevocation {
        +long Id
        +string System
        +DateTimeOffset DueAt
        +DateTimeOffset? RevokedAt
        +Result Complete(Actor, DateTimeOffset)
    }
    class MailForwarding {
        +long RevocationId
        +long RequestedBy
        +DateOnly Until
    }
    class IAssetLedger {
        <<interface>>
        +MarkReturnedAsync(long ledgerId, DateTimeOffset, CancellationToken) Task
    }
    class AccessAfterLwdJob
    RecoveryEndpoints --> ISender
    ReturnItem ..> IAssetLedger : on return
    AccessRevocation "1" o-- "0..1" MailForwarding
```

`ReturnItem.Record` only records the condition; missing/damaged items go to Accounting, no amount is calculated (BR-OFB-14). `AccessAfterLwdJob` scans `AccessRevocation` not done after `DueAt` and alerts HR + IT (BR-OFB-06). `MailForwarding` requires `Until` (BR-OFB-07).

## Clearance & Settlement (UC-OFB-06, 07)

```mermaid
classDiagram
    direction TB
    class ClearanceEndpoints {
        +ListAsync(long leaverId) Task
        +SubmitAsync(long, ClearanceSubmit) Task
    }
    class SettlementEndpoints {
        +GetAsync(long leaverId) Task
        +SendAsync(long leaverId) Task
    }
    class Clearance {
        +long Id
        +string Department
        +ClearanceResult? Result
        +decimal? Amount
        +string? Basis
        +DateTimeOffset DueAt
        +Result Submit(Actor, ClearanceResult, decimal?, string?)
    }
    class SettlementInput {
        +long LeaverId
        +decimal UnusedLeaveDays
        +IReadOnlyList~SettlementLine~ Lines
        +DateTimeOffset? SentAt
        +Result Send(Actor)
    }
    class SettlementLine {
        +string Kind
        +decimal Amount
        +string Source
        +bool Disputed
    }
    class IPayrollExport {
        <<interface>>
        +ExportAsync(SettlementInput, CancellationToken) Task~ExportReceipt~
    }
    class FilePayrollExport
    class OffboardingDocument {
        +DocumentKind Kind
        +DocumentStatus Status
        +long? SignedFileId
        +Result Issue(Actor)
        +Result RecordSigned(Actor, long fileId)
    }
    ClearanceEndpoints --> ISender
    SettlementEndpoints --> ISender
    SettlementInput "1" *-- "many" SettlementLine
    FilePayrollExport ..|> IPayrollExport
```

Each `SettlementLine` requires `Source` (BR-OFB-09, 13); figures are calculated by code, AI only explains. `FilePayrollExport` is the V1 implementation (ADR-011); it changes to an API when D-OFB-05 is confirmed.

## Exit interview + Privacy Filter

```mermaid
classDiagram
    direction TB
    class ExitInterviewsEndpoints {
        +RecordAsync(long leaverId, ExitInterviewWrite) Task
        +ReportAsync(ExitReportQuery) Task
    }
    class ExitInterview {
        +long LeaverId
        +bool Declined
        +string? AnswersJson
        +DateTimeOffset RecordedAt
    }
    class ExitReportBuilder {
        +ExitReport Build(IEnumerable~ExitInterview~, int minGroupSize)
    }
    class IPrivacyFilter {
        <<interface>>
        +T Apply~T~(T dto, Actor actor)
    }
    class PrivacyBehavior~TRequest,TResponse~
    class SensitiveAttribute
    ExitInterviewsEndpoints --> ISender
    ExitReportBuilder ..> ExitInterview
    PrivacyBehavior --> IPrivacyFilter
```

### Collaboration note

`PrivacyBehavior` runs after the handler of every query whose response is marked `[Sensitive]` (tracker, messages, leaver portal, clearance, settlement): it removes debts, settlement, exit interview, and internal channel messages for roles without permission (ADR-010, BR-OFB-16, NFR-SEC-02). `ExitReportBuilder` hides groups below `minGroupSize` (default 5) and excludes an employee’s answers from the report of their own manager.
