# Sequence Diagrams — Phát hành, đổi D0, ticket thực hiện, kết quả cần đạt

> **Scope:** Step 6 · **Status:** TARGET V1, NOT STARTED
> The `/api/v1/...` endpoints follow the [API contract](../../api/openapi.yaml).

The diagrams share one presentation pattern: **Actor → Page → Hook (TanStack Query) → Endpoint (Minimal API) → Pipeline → Handler → Aggregate → Repository → Database**. Requests use solid arrows, responses use dashed arrows; `alt` blocks show error paths. Pipeline = `AuthorizationBehavior` → `ValidationBehavior` → `TransactionBehavior` (ADR-014).

## 1. Phát hành process — `POST /api/v1/onboarding/processes/{processId}/publish`

US-ONB-29, 02 · BR-ONB-01, 16, 18, 20 · P-ONB-03 → M-ONB-03

```mermaid
sequenceDiagram
    actor HR
    participant Page as ProcessEditorPage
    participant Hook as usePublishProcess
    participant API as ProcessesEndpoints
    participant Pipe as Pipeline
    participant H as PublishProcessHandler
    participant Repo as IOnboardingProcessRepository
    participant P as OnboardingProcess
    participant Tkt as ITicketGateway
    participant DB as PostgreSQL

    HR->>Page: Bấm "Phát hành"
    Page->>Hook: mutate(processId)
    Hook->>API: POST /onboarding/processes/{id}/publish
    API->>Pipe: Send(PublishProcessCommand)
    Pipe->>Pipe: Authorization: ONB_HR + phạm vi process
    alt Không có quyền
        Pipe-->>API: Forbidden
        API-->>Hook: 403 ACCESS_DENIED
    else Có quyền
        Pipe->>H: Handle (trong transaction)
        H->>Repo: GetForUpdateAsync(id)
        Repo->>DB: SELECT process, people, steps, outcomes
        alt Không tồn tại
            Repo-->>H: null
            H-->>API: NotFound
            API-->>Hook: 404 RESOURCE_NOT_FOUND
        else Đã RUNNING hoặc DONE
            H-->>API: Conflict
            API-->>Hook: 409 BUSINESS_CONFLICT (process không ở DRAFT)
        else DRAFT
            H->>P: Publish(PublishChecker, clock)
            alt Vi phạm BR-ONB-16 (thiếu người, thiếu địa điểm, chặng bị từ chối)
                P-->>H: Failure(violations[])
                H-->>API: BusinessRuleViolation
                API-->>Hook: 422 PUBLISH_VALIDATION_FAILED + violations
                Hook-->>Page: Mở hộp thoại lỗi phát hành, trỏ tới chặng lỗi
            else Hợp lệ
                P->>P: status = RUNNING, publishedAt, tính lại dueAt
                P-->>H: cases[] (một hồ sơ mở / người, BR-ONB-01)
                loop Chặng có phụ trách chưa có ticket
                    H->>Tkt: CreateForStepAsync(step, bảng giá trị theo người)
                    Tkt->>DB: INSERT tkt_ticket
                end
                H->>Repo: Save
                Repo->>DB: UPDATE onb_process, INSERT onb_case, outbox, audit
                DB-->>Repo: committed
                H-->>API: ProcessDetail
                API-->>Hook: 200 OK
                Hook-->>Page: invalidate process, list, toast "Đã phát hành"
            end
        end
    end
```

## 2. Đổi ngày đi làm — `POST /api/v1/onboarding/processes/{processId}/start-date`

US-ONB-34 · BR-ONB-03 · UC-ONB-11

```mermaid
sequenceDiagram
    actor HR
    participant Page as ProcessEditor (header D0)
    participant API as ProcessesEndpoints
    participant H as ChangeProcessStartDateHandler
    participant P as OnboardingProcess
    participant Due as DueDateCalculator
    participant Tkt as ITicketGateway
    participant DB as PostgreSQL

    HR->>Page: Chọn ngày mới
    alt Ngày ≤ hôm nay (kiểm tra phía client)
        Page-->>HR: Lỗi tại trường "Ngày đi làm"
    else Hợp lệ
        Page->>API: POST .../start-date {startDate, version}
        API->>H: Send (Authorization, Validation, Transaction)
        H->>DB: SELECT ... FOR UPDATE
        alt version lệch
            H-->>API: Conflict
            API-->>Page: 409 BUSINESS_CONFLICT (version lệch) — tải lại
        else Khớp
            H->>P: ChangeStartDate(newDate, Due)
            P->>Due: For(anchor, dayOffset, endTime) cho mọi chặng, kết quả, việc chưa xong
            Due-->>P: dueAt mới
            loop Ticket đang mở của process
                H->>Tkt: RescheduleAsync(ticketId, dueAt)
            end
            H->>DB: UPDATE onb_process, onb_step, onb_outcome, onb_prep_task, outbox "D0 đổi"
            API-->>Page: 200 ProcessDetail
            Page-->>HR: Timeline vẽ lại, toast "Đã dời các hạn theo ngày mới"
        end
    end
```

## 3. Hoàn thành ticket cấp phát — `POST /api/v1/tickets/execution/{ticketId}/complete`

US-ONB-03 · BR-ONB-05 · P-ONB-09/10

```mermaid
sequenceDiagram
    actor IT as Nhân viên IT
    participant Page as TicketInboxPage
    participant API as ExecutionTicketsEndpoints
    participant Pipe as Pipeline
    participant H as CompleteTicketHandler
    participant T as ExecutionTicket
    participant CB as IStepTicketCallback (Onboarding)
    participant DB as PostgreSQL

    IT->>Page: Nhập mã tài sản từng người, bấm "Lưu và đánh done"
    Page->>API: POST .../complete {assetCodes[], note}
    API->>Pipe: Send(CompleteTicketCommand)
    alt Validation: thiếu mã, mã trùng
        Pipe-->>API: 400 VALIDATION_FAILED + errors theo personId
    else Không phải người được giao / trưởng phòng
        Pipe-->>API: 403 ACCESS_DENIED
    else Hợp lệ
        Pipe->>H: Handle
        H->>DB: SELECT tkt_ticket FOR UPDATE
        H->>T: Complete(actor, assetCodes)
        alt Trạng thái không phải ACCEPTED/DEPT_ASSIGNED
            T-->>H: Failure BUSINESS_CONFLICT
            API-->>Page: 409
        else Ticket cấp phát thiếu mã cho một người (BR-ONB-05)
            T-->>H: Failure ASSET_CODE_REQUIRED
            API-->>Page: 422
        else OK
            T-->>H: AssetLedgerEntry[]
            H->>CB: OnCompletedAsync(stepId, actor)
            CB->>DB: UPDATE onb_outcome (kết quả của bên được giao)
            H->>DB: UPDATE tkt_ticket DONE, INSERT shared_asset_ledger, tkt_ticket_history, audit
            API-->>Page: 200 ExecutionTicket
            Page-->>IT: Toast "Đã đánh done. HR thấy kết quả cập nhật."
        end
    end
```

## 4. Từ chối ticket — `POST /api/v1/tickets/execution/{ticketId}/decline`

US-ONB-22 · BR-ONB-17

```mermaid
sequenceDiagram
    actor S as Người hỗ trợ
    participant API as ExecutionTicketsEndpoints
    participant H as DeclineTicketHandler
    participant T as ExecutionTicket
    participant CB as IStepTicketCallback
    participant Out as Outbox
    participant DB as PostgreSQL

    S->>API: POST .../decline {reason}
    alt reason rỗng
        API-->>S: 400 VALIDATION_FAILED
    else
        API->>H: Send
        H->>T: Decline(actor, reason)
        alt Không phải PENDING / SENT
            T-->>H: TICKET_ALREADY_CLOSED
            H-->>S: 409
        else OK
            H->>CB: OnDeclinedAsync(stepId, reason)
            CB->>DB: onb_step.owner_status = DECLINED, decline_reason
            H->>Out: "Ticket bị từ chối" → HR phụ trách
            H->>DB: commit
            H-->>S: 200 ExecutionTicket
        end
    end
```

## 5. Đánh done kết quả cần đạt — `POST /api/v1/onboarding/outcomes/{outcomeId}/complete`

US-ONB-25 · BR-ONB-15

```mermaid
sequenceDiagram
    actor A as Bên được giao / HR
    participant API as OutcomesEndpoints
    participant H as CompleteOutcomeHandler
    participant Pol as OutcomePolicy
    participant O as Outcome
    participant DB as PostgreSQL

    A->>API: POST .../complete {onBehalf?}
    API->>H: Send
    H->>DB: SELECT outcome + step + process
    H->>Pol: CanComplete(actor, outcome)
    alt Không phải bên được giao và không phải HR
        Pol-->>H: false
        H-->>A: 403 ACCESS_DENIED
    else Kết quả giao "Người mới" (phải dùng acknowledgeOutcome)
        H-->>A: 403 ACCESS_DENIED (kết quả giao Người mới chỉ xác nhận qua acknowledgeOutcome)
    else Đã done
        H-->>A: 409 BUSINESS_CONFLICT (đã done)
    else OK
        H->>O: Complete(actor, now) — ghi người, vai trò, onBehalf
        H->>DB: UPDATE onb_outcome, audit
        H-->>A: 200 Outcome (timeStatus DONE_ON_TIME / DONE_LATE)
    end
```

## 6. Common error conventions

| HTTP | `errorCode` | Meaning | Use case |
|---|---|---|---|
| `400` | `VALIDATION_FAILED` | Bad Request | Request sai định dạng, thiếu trường (FluentValidation) |
| `401` | `AUTH_INVALID_CREDENTIALS` | Unauthorized | Token thiếu, sai, hết hạn |
| `403` | `ACCESS_DENIED` | Forbidden | Sai vai trò cho operation |
| `404` | `RESOURCE_NOT_FOUND` | Not Found | Không tồn tại, đã xoá mềm, hoặc nằm ngoài phạm vi dữ liệu của người gọi (không lộ sự tồn tại) |
| `409` | `BUSINESS_CONFLICT`, `ASSIGNEE_BUSY`, `TICKET_ALREADY_CLOSED`, `CASE_ALREADY_OPEN`, `CONSENT_REQUIRED` | Conflict | Lệch `version`, sai trạng thái, trùng |
| `422` | `PUBLISH_VALIDATION_FAILED`, `ASSET_CODE_REQUIRED`, `OUTCOMES_OPEN`, `UNRESOLVED_FLAGS`, `CLOSE_CONDITIONS_NOT_MET`, … | Business rule | Vi phạm BR; `violations[]` liệt kê mã BR |
| `500` | `INTERNAL_SERVER_ERROR` | Internal Server Error | Lỗi ngoài dự kiến, kèm `traceId` |

Danh sách đầy đủ: [api/README](../../api/README.md#errors).

**Related:** [Class diagrams](01-class-diagrams.md) · [Runtime View](../arc42/06-runtime-view.md) · [Folder structure](../../07-folder-structure.md)
