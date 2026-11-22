# Class Diagrams — Remaining V1 Modules (Onboarding)

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

These diagrams complete the class-level design beyond the core modules. Names map directly to the target folders and API `operationId` values.

## Documents + Portal (UC-ONB-04, 05, 06)

```mermaid
classDiagram
    direction TB
    class PortalEndpoints {
        +GetMeAsync() Task
        +RecordConsentAsync(ConsentCreate) Task
        +UploadDocumentAsync(IFormFile, string docType) Task
        +UpdateDocumentFieldsAsync(long, DocumentFieldsUpdate) Task
        +SubmitDocumentsAsync() Task
        +AcknowledgePolicyAsync(long) Task
    }
    class DocumentReviewEndpoints {
        +ListQueueAsync(ReviewQuery) Task
        +GetReviewAsync(long caseId) Task
        +ConfirmFieldAsync(long, long) Task
        +AcceptAsync(long) Task
        +RequestSupplementAsync(long, SupplementRequest) Task
        +VerifyOriginalAsync(long, OriginalVerification) Task
    }
    class OnboardingCase {
        +CaseStatus Status
        +Result RecordConsent(string policyVersion, string textHash, DateTimeOffset)
        +bool HasConsent()
    }
    class CaseDocument {
        +long Id
        +string DocType
        +DocumentStatus Status
        +long FileId
        +DateOnly? SupplementDue
        +bool OriginalReturned
        +Result Accept(Actor)
        +Result RequestSupplement(Actor, string)
        +Result VerifyOriginal(Actor, bool returned)
    }
    class DocumentField {
        +string FieldKey
        +string? OcrValue
        +decimal? OcrConfidence
        +string? FinalValue
        +bool IsIdentity
        +Result Confirm(Actor, string value)
    }
    class DocumentFlag {
        +FlagKind Kind
        +string Message
        +string? Resolution
        +Result Resolve(Actor, string resolution)
    }
    class IOcrService {
        <<interface>>
        +ExtractAsync(FileRef, string docType, CancellationToken) Task~OcrResult~
    }
    class IFileStorage {
        <<interface>>
        +PutAsync(Stream, string contentType, CancellationToken) Task~FileRef~
        +GetSignedUrlAsync(FileRef, TimeSpan) Task~Uri~
    }
    class OcrQueueJob
    PortalEndpoints --> ISender
    DocumentReviewEndpoints --> ISender
    OnboardingCase "1" *-- "many" CaseDocument
    CaseDocument "1" *-- "many" DocumentField
    CaseDocument "1" *-- "many" DocumentFlag
    OcrQueueJob --> IOcrService
    OcrQueueJob --> IFileStorage
```

Quy tắc trên mô hình: `CaseDocument.Accept` từ chối khi còn `DocumentFlag` chưa giải quyết (BR-DOC-04) hoặc còn trường định danh chưa xác nhận (BR-DOC-03). Trường dưới ngưỡng tin cậy không chép `OcrValue` sang `FinalValue` (BR-DOC-02). `UploadDocument` kiểm `HasConsent()` trước (BR-DOC-01).

## Tracking + Mail (UC-ONB-07, 10, 18)

```mermaid
classDiagram
    direction TB
    class CasesEndpoints {
        +GetBoardAsync(BoardQuery) Task
        +GetCaseAsync(long) Task
        +CloseAsync(long) Task
    }
    class TrackMessagesEndpoints {
        +ListAsync(long caseId, MessageQuery) Task
        +PostAsync(long caseId, MessageCreate) Task
        +PinAsync(long caseId, long messageId) Task
    }
    class MailEndpoints {
        +CreateDraftAsync(long caseId, MailDraftCreate) Task
        +SendAsync(long caseId, MailSend) Task
    }
    class TrackMessage {
        +long CaseId
        +Channel Channel
        +long AuthorId
        +string Body
        +long? StepId
        +bool Pinned
    }
    class CaseMail {
        +string Subject
        +string Body
        +bool AiGenerated
        +long? SentBy
        +DateTimeOffset? SentAt
        +Result Send(Actor)
    }
    class ReadinessCalculator {
        +ReadinessResult For(OnboardingCase, IReadOnlyList~Outcome~)
    }
    class IOutbox {
        <<interface>>
        +Enqueue(IntegrationMessage)
    }
    class ChannelPolicy {
        +bool CanRead(Actor, Channel)
    }
    CasesEndpoints --> ISender
    TrackMessagesEndpoints --> ISender
    MailEndpoints --> ISender
    CaseMail ..> IOutbox : Send() ghi outbox
```

`ChannelPolicy`: người mới chỉ đọc/ghi kênh `COMMON`. `ReadinessCalculator` áp danh sách điều kiện D-1 (BR-ONB-06). Mail chỉ gửi khi người bấm (BR-ONB-10): job outbox không tự tạo thư nghiệp vụ.

## Templates + Integration

```mermaid
classDiagram
    direction TB
    class OnboardingTemplate {
        +long Id
        +string Name
        +int VersionNo
        +DateOnly EffectiveFrom
        +IReadOnlyList~TemplateStep~ Steps
        +OnboardingTemplate NewVersion(DateOnly effectiveFrom)
    }
    class TemplateStep {
        +string Title
        +StepPhase Phase
        +int DayOffset
        +long? DefaultDepartmentId
        +bool CreatesTicket
        +bool Required
    }
    class Session {
        +long Id
        +string Title
        +DateTimeOffset StartAt
        +Result RecordAttendance(long personId, bool present, decimal? score)
    }
    class IntegrationPlan {
        +long CaseId
        +IReadOnlyList~Checkin~ Checkins
    }
    OnboardingTemplate "1" *-- "many" TemplateStep
```

### Collaboration note

`OnboardingProcess.FromTemplate` đọc phiên bản mẫu có `EffectiveFrom ≤ hôm nay` mới nhất (BR-ONB-02) và chép chặng; sửa mẫu tạo `NewVersion`, không đổi process đang chạy. `Session.RecordAttendance` dùng ngưỡng đạt trong `HrmRules` (BR-ONB-13).

## AI Gateway + pipeline dùng chung (`Modules/Assistant`, `Platform/HRM.Platform.AI`, `HRM.Platform.Infrastructure`)

```mermaid
classDiagram
    direction TB
    class AiSuggestionsEndpoints {
        +RequestAsync(AiSuggestionRequest) Task
        +ApplyAsync(long) Task
    }
    class IAiGateway {
        <<interface>>
        +SuggestAsync(AiFeature, object input, Actor, CancellationToken) Task~AiSuggestion~
    }
    class AiSuggestion {
        +long Id
        +string Feature
        +string TargetRef
        +string InputMasked
        +string Output
        +string Model
        +SuggestionStatus Status
        +Result Apply(Actor)
        +Result Dismiss(Actor)
    }
    class IDataMasker {
        <<interface>>
        +string Mask(string)
    }
    class AuthorizationBehavior~TRequest,TResponse~
    class ValidationBehavior~TRequest,TResponse~
    class TransactionBehavior~TRequest,TResponse~
    class ICurrentActor {
        <<interface>>
        +Actor Actor
    }
    AiSuggestionsEndpoints --> ISender
    IAiGateway ..> IDataMasker
    IAiGateway ..> AiSuggestion : lưu PENDING
    AuthorizationBehavior --> ICurrentActor
```

AI không ghi bảng nghiệp vụ: `ApplyAiSuggestion` gửi tiếp command nghiệp vụ tương ứng (ví dụ `UpdatePrepTaskCommand`) dưới quyền người bấm (NFR-AI-06), rồi đánh dấu gợi ý `APPLIED`.
