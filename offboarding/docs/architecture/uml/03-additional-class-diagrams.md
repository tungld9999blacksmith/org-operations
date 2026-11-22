# Class Diagrams — Remaining V1 Modules (Offboarding)

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

## Resignation (UC-OFB-01)

```mermaid
classDiagram
    direction TB
    class ResignationsController {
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
    ResignationsController --> ISender
    ResignationRequest ..> NoticePeriodCalculator
```

`ResignationPolicy.CanDecide` trả `false` khi `actor.EmployeeId == EmployeeId` (BR-OFB-03). `InitiatedBy = MANAGER` chỉ bật khi chốt D-OFB-01.

## Recovery (UC-OFB-04, 05)

```mermaid
classDiagram
    direction TB
    class RecoveryController {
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
    RecoveryController --> ISender
    ReturnItem ..> IAssetLedger : khi nhận lại
    AccessRevocation "1" o-- "0..1" MailForwarding
```

`ReturnItem.Record` chỉ ghi tình trạng; thiếu/hỏng chuyển Kế toán, không tính tiền (BR-OFB-14). `AccessAfterLwdJob` quét `AccessRevocation` chưa xong sau `DueAt` và cảnh báo HR + IT (BR-OFB-06). `MailForwarding` bắt buộc `Until` (BR-OFB-07).

## Clearance & Settlement (UC-OFB-06, 07)

```mermaid
classDiagram
    direction TB
    class ClearanceController {
        +ListAsync(long leaverId) Task
        +SubmitAsync(long, ClearanceSubmit) Task
    }
    class SettlementController {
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
    ClearanceController --> ISender
    SettlementController --> ISender
    SettlementInput "1" *-- "many" SettlementLine
    FilePayrollExport ..|> IPayrollExport
```

Mỗi `SettlementLine` bắt buộc `Source` (BR-OFB-09, 13); số do code tính, AI chỉ giải thích. `FilePayrollExport` là cài đặt V1 (ADR-011); đổi sang API khi chốt D-OFB-05.

## Exit interview + Privacy Filter

```mermaid
classDiagram
    direction TB
    class ExitInterviewsController {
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
    ExitInterviewsController --> ISender
    ExitReportBuilder ..> ExitInterview
    PrivacyBehavior --> IPrivacyFilter
```

### Collaboration note

`PrivacyBehavior` chạy sau handler của mọi query có response đánh `[Sensitive]` (tracker, tin nhắn, cổng người nghỉ, clearance, quyết toán): bỏ trường công nợ, quyết toán, exit interview và tin kênh nội bộ với vai trò không có quyền (ADR-010, BR-OFB-16, NFR-SEC-02). `ExitReportBuilder` ẩn nhóm dưới `minGroupSize` (mặc định 5) và loại bản của nhân viên khỏi báo cáo của chính quản lý họ.
