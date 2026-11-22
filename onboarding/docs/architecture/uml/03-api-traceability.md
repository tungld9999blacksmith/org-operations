# API Design Traceability

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

Every API operation maps to an owning module, Application request (ADR-014), authorization rule, and sequence pattern. This is the implementation index for Step 7. Vai trò lấy từ `x-roles`, phạm vi từ `x-scope` trong [openapi.yaml](../../api/openapi.yaml); `AuthorizationBehavior` cưỡng chế cả hai.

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
| `completeOutcome` | UC-ONB-16 | US-ONB-25 | `HRM.Onboarding` · `CompleteOutcomeCommand` (Outcomes) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; phạm vi `assigned | dept | all (ONB_HR)` | S02 |
| `reopenOutcome` | UC-ONB-16 | US-ONB-25 | `HRM.Onboarding` · `ReopenOutcomeCommand` (Outcomes) | `ONB_HR` | S02 |
| `acknowledgeOutcome` | UC-ONB-16 | US-ONB-26 | `HRM.Onboarding` · `AcknowledgeOutcomeCommand` (Outcomes) | `NEW_HIRE`; phạm vi `own` | S02 |
| `createPrepTask` | UC-ONB-13 | US-ONB-27 | `HRM.Onboarding` · `CreatePrepTaskCommand` (Preparation) | `ONB_HR` | S02 |
| `updatePrepTask` | UC-ONB-13 | US-ONB-27 | `HRM.Onboarding` · `UpdatePrepTaskCommand` (Preparation) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `SUPPORT_STAFF`, `NEW_HIRE`; phạm vi `assigned | all (ONB_HR)` | S02 |
| `listMyTickets` | UC-ONB-03, 14 | US-ONB-22, 23, 41 | `HRM.TicketManagement` · `ListMyTicketsQuery` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `LINE_MANAGER` | S01 |
| `acceptTicket` | UC-ONB-14 | US-ONB-22 | `HRM.TicketManagement` · `AcceptTicketCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `LINE_MANAGER`; phạm vi `own` | S05 |
| `declineTicket` | UC-ONB-14 | US-ONB-22 | `HRM.TicketManagement` · `DeclineTicketCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `LINE_MANAGER`; phạm vi `own` | S05 |
| `dispatchTicket` | UC-ONB-14 | US-ONB-23 | `HRM.TicketManagement` · `DispatchTicketCommand` (ExecutionTickets) | `SUPPORT_LEAD`; phạm vi `dept` | S05 |
| `postTicketProgress` | UC-ONB-03 | US-ONB-22 | `HRM.TicketManagement` · `PostTicketProgressCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`; phạm vi `assigned | dept` | S05 |
| `completeTicket` | UC-ONB-03 | US-ONB-03 | `HRM.TicketManagement` · `CompleteTicketCommand` (ExecutionTickets) | `SUPPORT_STAFF`, `SUPPORT_LEAD`; phạm vi `assigned | dept` | S05 |
| `getReadinessBoard` | UC-ONB-10 | US-ONB-04, 15, 41 | `HRM.Onboarding` · `GetReadinessBoardQuery` (Tracking) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER` | S01 |
| `getCase` | UC-ONB-10 | US-ONB-04 | `HRM.Onboarding` · `GetCaseQuery` (Tracking) | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`, `NEW_HIRE`; phạm vi `own | team | mentee | assigned | all` | S01 |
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
| `getMyPortal` | UC-ONB-04, 07 | US-ONB-05 | `HRM.Onboarding` · `GetMyPortalQuery` (Portal) | `NEW_HIRE`; phạm vi `own` | S01 |
| `recordConsent` | UC-ONB-04 | US-ONB-06 | `HRM.Onboarding` · `RecordConsentCommand` (Portal) | `NEW_HIRE`; phạm vi `own` | S02 |
| `uploadDocument` | UC-ONB-04 | US-ONB-06 | `HRM.Onboarding` · `UploadDocumentCommand` (Portal) | `NEW_HIRE`, `ONB_HR`, `ONB_HR_ADMIN`; phạm vi `own | on behalf (log)` | S07 |
| `updateDocumentFields` | UC-ONB-04 | US-ONB-06, 07 | `HRM.Onboarding` · `UpdateDocumentFieldsCommand` (Portal) | `NEW_HIRE`; phạm vi `own` | S02 |
| `submitDocuments` | UC-ONB-04 | US-ONB-06 | `HRM.Onboarding` · `SubmitDocumentsCommand` (Portal) | `NEW_HIRE`; phạm vi `own` | S02 |
| `acknowledgePolicy` | UC-ONB-04 | US-ONB-17 | `HRM.Onboarding` · `AcknowledgePolicyCommand` (Portal) | `NEW_HIRE`; phạm vi `own` | S02 |
| `createMailDraft` | UC-ONB-07 | US-ONB-10 | `HRM.Onboarding` · `CreateMailDraftCommand` (Mail) | `ONB_HR` | S08 |
| `sendMail` | UC-ONB-07 | US-ONB-10 | `HRM.Onboarding` · `SendMailCommand` (Mail) | `ONB_HR` | S06 |
| `listLibraryItems` | UC-ONB-13 | US-ONB-28 | `HRM.Onboarding` · `ListLibraryItemsQuery` (Library) | `ONB_HR`, `ONB_HR_ADMIN` | S01 |
| `uploadLibraryItem` | UC-ONB-13 | US-ONB-28 | `HRM.Onboarding` · `UploadLibraryItemCommand` (Library) | `ONB_HR`, `ONB_HR_ADMIN` | S07 |
| `listExportedDocuments` | UC-ONB-15 | US-ONB-28 | `HRM.Onboarding` · `ListExportedDocumentsQuery` (Library) | `ONB_HR`, `ONB_HR_ADMIN` | S01 |
| `createSession` | UC-ONB-08 | US-ONB-13 | `HRM.Onboarding` · `CreateSessionCommand` (Integration) | `ONB_HR`, `SUPPORT_STAFF`; phạm vi `ONB_HR | L&D` | S02 |
| `recordAttendance` | UC-ONB-08 | US-ONB-13, 14 | `HRM.Onboarding` · `RecordAttendanceCommand` (Integration) | `ONB_HR`, `SUPPORT_STAFF` | S02 |
| `getIntegrationPlan` | UC-ONB-09 | US-ONB-11, 12 | `HRM.Onboarding` · `GetIntegrationPlanQuery` (Integration) | `ONB_HR`, `LINE_MANAGER`, `BUDDY`, `NEW_HIRE`; phạm vi `own | team | mentee | all` | S01 |
| `updateIntegrationPlan` | UC-ONB-09 | US-ONB-11 | `HRM.Onboarding` · `UpdateIntegrationPlanCommand` (Integration) | `LINE_MANAGER`; phạm vi `team` | S02 |
| `requestAiSuggestion` | UC-ONB-13, 15 | US-ONB-24, 30, 33 | `HRM.Application` · `RequestAiSuggestionCommand` (Ai) | `ONB_HR`, `ONB_HR_ADMIN` | S08 |
| `applyAiSuggestion` | UC-ONB-13, 15 | US-ONB-24, 33 | `HRM.Application` · `ApplyAiSuggestionCommand` (Ai) | `ONB_HR`, `ONB_HR_ADMIN` | S08 |

## S01 — Truy vấn đọc có phạm vi

```mermaid
sequenceDiagram
    actor User
    participant Web as Hook useXxx (TanStack Query)
    participant Api as Controller
    participant Pipe as AuthorizationBehavior
    participant Q as XxxQueryHandler
    participant Read as IOnboardingReadDb
    participant Time as TimeStatusCalculator
    User->>Web: Mở màn
    Web->>Api: GET /api/v1/...
    Api->>Pipe: Send(XxxQuery)
    Pipe->>Pipe: vai trò + phạm vi (Own/Team/Dept/All)
    Pipe->>Q: Handle
    Q->>Read: Projection AsNoTracking, lọc theo phạm vi
    Read-->>Q: rows (dueAt, completedAt)
    Q->>Time: For(dueAt, completedAt, now)
    Q-->>Api: DTO + timeStatus
    Api-->>Web: 200 OK
```

## S02 — Lệnh ghi một aggregate

Authorization → Validation → Transaction → tải aggregate → gọi phương thức → `SaveChanges` (audit, `version`) → 200/201. Lỗi: 400 (validation), 403, 404, 409 (`version`, trạng thái), 422 (BR). Ví dụ đầy đủ: [Sequence 5](02-sequence-diagrams.md#5-đánh-done-kết-quả-cần-đạt--post-apiv1onboardingoutcomesoutcomeidcomplete).

## S03 — Lệnh nhiều aggregate trong một transaction

Phát hành, đổi D0, gỡ người mới: cập nhật process, hồ sơ, chặng, kết quả và gọi `ITicketGateway` (cùng `HrmDbContext`, cùng transaction); thông báo ghi outbox, gửi sau commit. Xem [Sequence 1, 2](02-sequence-diagrams.md).

## S04 — Chỉ định và tạo ticket theo chặng

```mermaid
sequenceDiagram
    actor HR
    participant Web as OwnerBlock / TicketDrawer
    participant Api as AssignmentController
    participant H as AssignStepHandler / CreateStepTicketHandler
    participant Cal as IAvailabilityService
    participant Tkt as ITicketGateway
    HR->>Web: Chọn người hoặc phòng
    Web->>Api: GET /onboarding/assignees/availability
    Api-->>Web: lịch bận (Q-28: nhập trong HRM)
    HR->>Web: Xác nhận, soạn ticket
    Web->>Api: PUT .../owner rồi POST .../tickets
    Api->>H: Send
    H->>Tkt: CreateForStepAsync(step, variants, acceptDueAt)
    Tkt-->>H: ticketId
    H-->>Api: Step (ownerStatus PENDING / SENT)
    Api-->>Web: 200 / 201
```

## S05 — Vòng đời ticket thực hiện (M3)

Chấp nhận, từ chối, phân công, cập nhật, hoàn thành đều qua `ExecutionTicket` và gọi lại `IStepTicketCallback` để chặng phía Onboarding cập nhật `owner_status`, kết quả. Xem [Sequence 3, 4](02-sequence-diagrams.md).

## S06 — Gửi thư, tin nhắn qua outbox

Handler ghi bản ghi nghiệp vụ (`onb_mail`, `onb_track_message`) và một dòng outbox trong cùng transaction; `OutboxJob` gửi SMTP/Graph sau commit, thử lại có giới hạn. Thư nghiệp vụ chỉ tạo khi người bấm gửi (BR-ONB-10).

## S07 — Tải tệp, OCR nền, import

```mermaid
sequenceDiagram
    actor U as Người mới / HR
    participant Api as PortalController / LibraryController
    participant H as UploadDocumentHandler
    participant FS as IFileStorage
    participant DB as PostgreSQL
    participant Job as OcrQueueJob
    participant AI as IAiGateway / IOcrService
    U->>Api: POST multipart
    Api->>H: Send
    H->>H: Kiểm đồng ý (BR-DOC-01), loại tệp, kích thước
    H->>FS: PutAsync (mã hoá)
    H->>DB: INSERT shared_file_object, onb_document (SUBMITTED), outbox "ocr-requested"
    H-->>U: 202 Accepted
    Job->>DB: lấy yêu cầu OCR từ outbox
    Job->>AI: Extract (dữ liệu đã che)
    alt OCR lỗi / quá 15 s (NFR-PERF-01)
        Job->>DB: không tạo trường gợi ý — người dùng tự nhập (NFR-AI-05)
    else OK
        Job->>DB: INSERT onb_document_field (dưới ngưỡng: final_value NULL)
    end
```

## S08 — Gợi ý AI (soạn nháp, tổng hợp)

`requestAiSuggestion` che dữ liệu, gọi AI, lưu `shared_ai_suggestion` trạng thái `PENDING` và trả nội dung có nhãn "Gợi ý của AI". `applyAiSuggestion` gửi command nghiệp vụ tương ứng dưới quyền người bấm và đánh dấu `APPLIED`. Không có đường nào để AI ghi trực tiếp (BR-COM-01, 02).
