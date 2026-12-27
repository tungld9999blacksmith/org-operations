# API Design Traceability

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

Every API operation maps to an owning module, Application request (ADR-014), authorization rule, and sequence pattern. This is the implementation index for Step 7. Roles come from `x-roles`, scope from `x-scope` trong [openapi.yaml](../../api/openapi.yaml); `AuthorizationBehavior` enforces both.

| API operation | Use case | User story | Application owner | Authorization | Sequence |
|---|---|---|---|---|---|
| `listTemplates` | UC-ONB-01 | US-ONB-01 | `HRM.Onboarding` · `ListTemplatesQuery` (Templates) | `ONB_HR` | S01 |
| `createTemplate` | UC-ONB-01 | US-ONB-01 | `HRM.Onboarding` · `CreateTemplateCommand` (Templates) | `ONB_HR` | S02 |
| `updateTemplate` | UC-ONB-01 | US-ONB-01 | `HRM.Onboarding` · `UpdateTemplateCommand` (Templates) | `ONB_HR` | S02 |
| `listProcesses` | UC-ONB-13 | US-ONB-18, 41 | `HRM.Onboarding` · `ListProcessesQuery` (Processes) | `ONB_HR`, `ONB_HR_ADMIN` | S01 |
| `createProcess` | UC-ONB-13 | US-ONB-18, 01 | `HRM.Onboarding` · `CreateProcessCommand` (Processes) | `ONB_HR` | S02 |
| `getProcess` | UC-ONB-13 | US-ONB-18, 41 | `HRM.Onboarding` · `GetProcessQuery` (Processes) | `ONB_HR`, `ONB_HR_ADMIN` | S01 |
| `updateProcess` | UC-ONB-13 | US-ONB-18 | `HRM.Onboarding` · `UpdateProcessCommand` (Processes) | `ONB_HR` | S02 |
| `changeProcessStartDate` | UC-ONB-11 | US-ONB-34 | `HRM.Onboarding` · `ChangeProcessStartDateCommand` (Processes) | `ONB_HR` | S03 |
| `publishProcess` | UC-ONB-13, 02 | US-ONB-29, 02, 18 | `HRM.Onboarding` · `PublishProcessCommand` (Processes) | `ONB_HR` | S03 |
| `addProcessPeople` | UC-ONB-13, 17 | US-ONB-18 | `HRM.Onboarding` · `AddProcessPeopleCommand` (Processes) | `ONB_HR` | S02 |
| `importProcessPeople` | UC-ONB-17 | US-ONB-19 | `HRM.Onboarding` · `ImportProcessPeopleCommand` (Processes) | `ONB_HR` | S07 |
| `updateProcessPerson` | UC-ONB-13 | US-ONB-18 | `HRM.Onboarding` · `UpdateProcessPersonCommand` (Processes) | `ONB_HR`, `ONB_HR_ADMIN` | S02 |
| `removeProcessPerson` | UC-ONB-11 | US-ONB-16 | `HRM.Onboarding` · `RemoveProcessPersonCommand` (Processes) | `ONB_HR` | S03 |
| `createStep` | UC-ONB-13 | US-ONB-18 | `HRM.Onboarding` · `CreateStepCommand` (Steps) | `ONB_HR` | S02 |
| `updateStep` | UC-ONB-13 | US-ONB-18 | `HRM.Onboarding` · `UpdateStepCommand` (Steps) | `ONB_HR` | S02 |
| `deleteStep` | UC-ONB-13 | US-ONB-18 | `HRM.Onboarding` · `DeleteStepCommand` (Steps) | `ONB_HR` | S02 |
| `setStepVariants` | UC-ONB-13 | US-ONB-20 | `HRM.Onboarding` · `SetStepVariantsCommand` (Steps) | `ONB_HR` | S02 |
| `listAssigneeAvailability` | UC-ONB-14 | US-ONB-21 | `HRM.Onboarding` · `ListAssigneeAvailabilityQuery` (Assignment) | `ONB_HR` | S01 |
| `assignStep` | UC-ONB-14 | US-ONB-21 | `HRM.Onboarding` · `AssignStepCommand` (Assignment) | `ONB_HR` | S04 |
| `createStepTicket` | UC-ONB-15 | US-ONB-24, 02 | `HRM.Onboarding` · `CreateStepTicketCommand` (Assignment) | `ONB_HR` | S04 |
| `createOutcome` | UC-ONB-16 | US-ONB-25 | `HRM.Onboarding` · `CreateOutcomeCommand` (Outcomes) | `ONB_HR` | S02 |
| `completeOutcome` | UC-ONB-16 | US-ONB-25 | `HRM.Onboarding` · `CompleteOutcomeCommand` (Outcomes) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned | dept | all (ONB_HR)` | S02 |
| `reopenOutcome` | UC-ONB-16 | US-ONB-25 | `HRM.Onboarding` · `ReopenOutcomeCommand` (Outcomes) | `ONB_HR` | S02 |
| `acknowledgeOutcome` | UC-ONB-16 | US-ONB-26 | `HRM.Onboarding` · `AcknowledgeOutcomeCommand` (Outcomes) | `NEW_HIRE`; scope `own` | S02 |
| `createPrepTask` | UC-ONB-13 | US-ONB-27 | `HRM.Onboarding` · `CreatePrepTaskCommand` (Preparation) | `ONB_HR` | S02 |
| `updatePrepTask` | UC-ONB-13 | US-ONB-27 | `HRM.Onboarding` · `UpdatePrepTaskCommand` (Preparation) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `SUPPORT_STAFF`, `NEW_HIRE`; scope `assigned | all (ONB_HR)` | S02 |
| `listMyTickets` | UC-ONB-03, 14 | US-ONB-22, 23, 41 | `HRM.TicketManagement` · `ListMyTicketsQuery` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `LINE_MANAGER` | S01 |
| `acceptTicket` | UC-ONB-14 | US-ONB-22 | `HRM.TicketManagement` · `AcceptTicketCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `LINE_MANAGER`; scope `own` | S05 |
| `declineTicket` | UC-ONB-14 | US-ONB-22 | `HRM.TicketManagement` · `DeclineTicketCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `LINE_MANAGER`; scope `own` | S05 |
| `dispatchTicket` | UC-ONB-14 | US-ONB-23 | `HRM.TicketManagement` · `DispatchTicketCommand` (ExecutionTickets) | `SUPPORT_LEAD`; scope `dept` | S05 |
| `postTicketProgress` | UC-ONB-03 | US-ONB-22 | `HRM.TicketManagement` · `PostTicketProgressCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned | dept` | S05 |
| `completeTicket` | UC-ONB-03 | US-ONB-03 | `HRM.TicketManagement` · `CompleteTicketCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned | dept` | S05 |
| `getReadinessBoard` | UC-ONB-10 | US-ONB-04, 15, 41 | `HRM.Onboarding` · `GetReadinessBoardQuery` (Tracking) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER` | S01 |
| `getCase` | UC-ONB-10 | US-ONB-04 | `HRM.Onboarding` · `GetCaseQuery` (Tracking) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`, `NEW_HIRE`; scope `own | team | mentee | assigned | all` | S01 |
| `closeCase` | UC-ONB-12 | US-ONB-40 | `HRM.Onboarding` · `CloseCaseCommand` (Tracking) | `ONB_HR` | S02 |
| `listTrackMessages` | UC-ONB-18 | US-ONB-31 | `HRM.Onboarding` · `ListTrackMessagesQuery` (Tracking) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`, `NEW_HIRE` | S01 |
| `postTrackMessage` | UC-ONB-18 | US-ONB-31 | `HRM.Onboarding` · `PostTrackMessageCommand` (Tracking) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`, `NEW_HIRE` | S06 |
| `pinTrackMessage` | UC-ONB-18 | US-ONB-31 | `HRM.Onboarding` · `PinTrackMessageCommand` (Tracking) | `ONB_HR` | S02 |
| `listReviewQueue` | UC-ONB-05 | US-ONB-07 | `HRM.Onboarding` · `ListReviewQueueQuery` (Documents) | `ONB_HR_ADMIN`, `ONB_HR` | S01 |
| `getDocumentReview` | UC-ONB-05 | US-ONB-07, 08 | `HRM.Onboarding` · `GetDocumentReviewQuery` (Documents) | `ONB_HR_ADMIN`, `ONB_HR` | S01 |
| `confirmDocumentField` | UC-ONB-05 | US-ONB-07 | `HRM.Onboarding` · `ConfirmDocumentFieldCommand` (Documents) | `ONB_HR_ADMIN` | S02 |
| `acceptDocument` | UC-ONB-05 | US-ONB-08 | `HRM.Onboarding` · `AcceptDocumentCommand` (Documents) | `ONB_HR_ADMIN` | S02 |
| `requestDocumentSupplement` | UC-ONB-05 | US-ONB-07 | `HRM.Onboarding` · `RequestDocumentSupplementCommand` (Documents) | `ONB_HR_ADMIN` | S06 |
| `verifyOriginalDocument` | UC-ONB-06 | US-ONB-09 | `HRM.Onboarding` · `VerifyOriginalDocumentCommand` (Documents) | `ONB_HR_ADMIN` | S02 |
| `getMyPortal` | UC-ONB-04, 07 | US-ONB-05 | `HRM.Onboarding` · `GetMyPortalQuery` (Portal) | `NEW_HIRE`; scope `own` | S01 |
| `recordConsent` | UC-ONB-04 | US-ONB-06 | `HRM.Onboarding` · `RecordConsentCommand` (Portal) | `NEW_HIRE`; scope `own` | S02 |
| `uploadDocument` | UC-ONB-04 | US-ONB-06 | `HRM.Onboarding` · `UploadDocumentCommand` (Portal) | `NEW_HIRE`, `ONB_HR`, `ONB_HR_ADMIN`; scope `own | on behalf (log)` | S07 |
| `updateDocumentFields` | UC-ONB-04 | US-ONB-06, 07 | `HRM.Onboarding` · `UpdateDocumentFieldsCommand` (Portal) | `NEW_HIRE`; scope `own` | S02 |
| `submitDocuments` | UC-ONB-04 | US-ONB-06 | `HRM.Onboarding` · `SubmitDocumentsCommand` (Portal) | `NEW_HIRE`; scope `own` | S02 |
| `acknowledgePolicy` | UC-ONB-04 | US-ONB-17 | `HRM.Onboarding` · `AcknowledgePolicyCommand` (Portal) | `NEW_HIRE`; scope `own` | S02 |
| `createMailDraft` | UC-ONB-07 | US-ONB-10 | `HRM.Onboarding` · `CreateMailDraftCommand` (Mail) | `ONB_HR` | S08 |
| `sendMail` | UC-ONB-07 | US-ONB-10 | `HRM.Onboarding` · `SendMailCommand` (Mail) | `ONB_HR` | S06 |
| `listLibraryItems` | UC-ONB-13 | US-ONB-28 | `HRM.Onboarding` · `ListLibraryItemsQuery` (Library) | `ONB_HR`, `ONB_HR_ADMIN` | S01 |
| `uploadLibraryItem` | UC-ONB-13 | US-ONB-28 | `HRM.Onboarding` · `UploadLibraryItemCommand` (Library) | `ONB_HR`, `ONB_HR_ADMIN` | S07 |
| `listExportedDocuments` | UC-ONB-15 | US-ONB-28 | `HRM.Onboarding` · `ListExportedDocumentsQuery` (Library) | `ONB_HR`, `ONB_HR_ADMIN` | S01 |
| `createSession` | UC-ONB-08 | US-ONB-13 | `HRM.Onboarding` · `CreateSessionCommand` (Integration) | `ONB_HR`, `SUPPORT_STAFF`; scope `ONB_HR | L&D` | S02 |
| `recordAttendance` | UC-ONB-08 | US-ONB-13, 14 | `HRM.Onboarding` · `RecordAttendanceCommand` (Integration) | `ONB_HR`, `SUPPORT_STAFF` | S02 |
| `getIntegrationPlan` | UC-ONB-09 | US-ONB-11, 12 | `HRM.Onboarding` · `GetIntegrationPlanQuery` (Integration) | `ONB_HR`, `LINE_MANAGER`, `BUDDY`, `NEW_HIRE`; scope `own | team | mentee | all` | S01 |
| `updateIntegrationPlan` | UC-ONB-09 | US-ONB-11 | `HRM.Onboarding` · `UpdateIntegrationPlanCommand` (Integration) | `LINE_MANAGER`; scope `team` | S02 |
| `requestAiSuggestion` | UC-ONB-13, 15 | US-ONB-24, 30, 33 | `Modules/Assistant` · `RequestAiSuggestionCommand` (Ai) | `ONB_HR`, `ONB_HR_ADMIN` | S08 |
| `applyAiSuggestion` | UC-ONB-13, 15 | US-ONB-24, 33 | `Modules/Assistant` · `ApplyAiSuggestionCommand` (Ai) | `ONB_HR`, `ONB_HR_ADMIN` | S08 |

## S01 — Scoped read query

```mermaid
sequenceDiagram
    actor User
    participant Web as Hook useXxx (TanStack Query)
    participant Api as Endpoint
    participant Pipe as AuthorizationBehavior
    participant Q as XxxQueryHandler
    participant Read as IOnboardingReadDb
    participant Time as TimeStatusCalculator
    User->>Web: Open the screen
    Web->>Api: GET /api/v1/...
    Api->>Pipe: Send(XxxQuery)
    Pipe->>Pipe: role + scope (Own/Team/Dept/All)
    Pipe->>Q: Handle
    Q->>Read: Projection AsNoTracking, filtered by scope
    Read-->>Q: rows (dueAt, completedAt)
    Q->>Time: For(dueAt, completedAt, now)
    Q-->>Api: DTO + timeStatus
    Api-->>Web: 200 OK
```

## S02 — Write command on one aggregate

Authorization → Validation → Transaction → load the aggregate → call the method → `SaveChanges` (audit, `version`) → 200/201. Errors: 400 (validation), 403, 404, 409 (`version`, status), 422 (BR). Full example: [Sequence 5](02-sequence-diagrams.md#5-mark-an-expected-result-as-done--post-apiv1onboardingoutcomesoutcomeidcomplete).

## S03 — Command on several aggregates in one transaction

Publish, change D0, remove a new hire: updates the process, cases, steps, and results and calls `ITicketGateway` (same `HrmDbContext`, same transaction); notifications are written to the outbox and sent after commit. See [Sequence 1, 2](02-sequence-diagrams.md).

## S04 — Assign and create a ticket for a step

```mermaid
sequenceDiagram
    actor HR
    participant Web as OwnerBlock / TicketDrawer
    participant Api as AssignmentEndpoints
    participant H as AssignStepHandler / CreateStepTicketHandler
    participant Cal as IAvailabilityService
    participant Tkt as ITicketGateway
    HR->>Web: Choose a person or department
    Web->>Api: GET /onboarding/assignees/availability
    Api-->>Web: busy times (Q-28: entered in HRM)
    HR->>Web: Confirm, write the ticket
    Web->>Api: PUT .../owner then POST .../tickets
    Api->>H: Send
    H->>Tkt: CreateForStepAsync(step, variants, acceptDueAt)
    Tkt-->>H: ticketId
    H-->>Api: Step (ownerStatus PENDING / SENT)
    Api-->>Web: 200 / 201
```

## S05 — Lifecycle of an execution ticket (M3)

Accept, decline, assign, update, and complete all go through `ExecutionTicket` and call back `IStepTicketCallback` so that the step on the Onboarding side updates its `owner_status`and results. See [Sequence 3, 4](02-sequence-diagrams.md).

## S06 — Send letters and messages through the outbox

The handler writes the business record (`onb_mail`, `onb_track_message`) and an outbox row in the same transaction; `OutboxJob` sends through SMTP/Graph after commit, with a limited number of retries. A business letter is created only when a person clicks send (BR-ONB-10).

## S07 — File upload, background OCR, import

```mermaid
sequenceDiagram
    actor U as New hire / HR
    participant Api as PortalEndpoints / LibraryEndpoints
    participant H as UploadDocumentHandler
    participant FS as IFileStorage
    participant DB as PostgreSQL
    participant Job as OcrQueueJob
    participant AI as IAiGateway / IOcrService
    U->>Api: POST multipart
    Api->>H: Send
    H->>H: Check consent (BR-DOC-01), file type, size
    H->>FS: PutAsync (encrypted)
    H->>DB: INSERT shared_file_object, onb_document (SUBMITTED), outbox "ocr-requested"
    H-->>U: 202 Accepted
    Job->>DB: take the OCR request from the outbox
    Job->>AI: Extract (masked data)
    alt OCR fails / takes over 15 s (NFR-PERF-01)
        Job->>DB: no suggested fields — the user enters them by hand (NFR-AI-05)
    else OK
        Job->>DB: INSERT onb_document_field (below the threshold: final_value NULL)
    end
```

## S08 — AI suggestions (draft, summarize)

`requestAiSuggestion` masks data, calls AI, stores `shared_ai_suggestion` with status `PENDING` and returns content with the label "AI suggestion". `applyAiSuggestion` sends the matching business command with the permissions of the person who clicked and marks it `APPLIED`. There is no path for AI to write directly (BR-COM-01, 02).
