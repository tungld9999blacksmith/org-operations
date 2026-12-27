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

Rules on the model: `CaseDocument.Accept` is refused while a `DocumentFlag` is unresolved (BR-DOC-04) or an identity field is unconfirmed (BR-DOC-03). A field below the confidence threshold is not copied from `OcrValue` to `FinalValue` (BR-DOC-02). `UploadDocument` checks `HasConsent()` first (BR-DOC-01).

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
    CaseMail ..> IOutbox : Send() writes the outbox
```

`ChannelPolicy`: a new hire reads/writes only the channel `COMMON`. `ReadinessCalculator` applies the list of D-1 conditions (BR-ONB-06). A mail is sent only when a person clicks (BR-ONB-10): the outbox job never creates business letters itself.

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

`OnboardingProcess.FromTemplate` reads the latest template version with `EffectiveFrom ≤ today` (BR-ONB-02) and copies its steps; editing a template creates a `NewVersion`and does not change running processes. `Session.RecordAttendance` uses the passing score in `HrmRules` (BR-ONB-13).

## AI Gateway + shared pipeline (`Modules/Assistant`, `Platform/HRM.Platform.AI`, `HRM.Platform.Infrastructure`)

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
    IAiGateway ..> AiSuggestion : stores PENDING
    AuthorizationBehavior --> ICurrentActor
```

AI does not write business tables: `ApplyAiSuggestion` sends the matching business command (for example `UpdatePrepTaskCommand`) with the permissions of the person who clicked (NFR-AI-06), then marks the suggestion as `APPLIED`.
