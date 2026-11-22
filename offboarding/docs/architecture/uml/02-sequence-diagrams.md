# Sequence Diagrams — Hồ sơ, LWD, bàn giao, clearance, đóng hồ sơ

> **Scope:** Step 6 · **Status:** TARGET V1, NOT STARTED
> The `/api/v1/...` endpoints follow the [API contract](../../api/openapi.yaml).

Cùng mẫu trình bày với [Onboarding](../../../../onboarding/docs/architecture/uml/02-sequence-diagrams.md): Actor → Page → Hook → Controller → Pipeline → Handler → Aggregate → Repository → PostgreSQL.

## 1. Tạo hồ sơ từ đơn đã duyệt — `POST /api/v1/offboarding/cases`

US-OFB-14, 03 · BR-OFB-05

```mermaid
sequenceDiagram
    actor HR
    participant Page as CaseListPage (M-OFB-01)
    participant API as CasesController
    participant H as CreateOffboardingHandler
    participant Tpl as IOffboardingTemplateRepository
    participant Led as IAssetLedger
    participant P as OffboardingProcess
    participant DB as PostgreSQL

    HR->>Page: Chọn kiểu, lý do, LWD, đơn đã duyệt
    Page->>API: POST /offboarding/cases
    API->>H: Send (Authorization OFB_HR, Validation, Transaction)
    alt Thiếu lý do / LWD
        H-->>Page: 400 VALIDATION_FAILED
    else Người nghỉ đã có hồ sơ mở
        H-->>Page: 409 CASE_ALREADY_OPEN
    else OK
        H->>Tpl: GetEffective(reasonCode, today)
        H->>P: FromTemplate(template, name, reason, lwd)
        loop Mỗi người nghỉ
            H->>Led: ListOpenForEmployeeAsync(employeeId)
            Led-->>H: thiết bị, thẻ, tài khoản đã cấp
            H->>P: AddReturnItems(ledger entries)
        end
        H->>DB: INSERT ofb_process, ofb_leaver, ofb_step, ofb_return_item, ofb_access_revocation, audit
        H-->>Page: 201 OffboardingDetail
        Page-->>HR: Mở màn soạn hồ sơ
    end
```

## 2. Đổi LWD — `POST /api/v1/offboarding/cases/{caseId}/lwd`

US-OFB-22 · BR-OFB-01, 06, 10, 17

```mermaid
sequenceDiagram
    actor HR
    participant Page as CaseEditorPage (header LWD)
    participant API as CasesController
    participant H as ChangeLastWorkingDayHandler
    participant P as OffboardingProcess
    participant N as NoticePeriodCalculator
    participant Tkt as ITicketGateway
    participant DB as PostgreSQL

    HR->>Page: Chọn LWD mới
    Page->>API: POST .../lwd {lastWorkingDay, agreedEarlier, version}
    API->>H: Send
    H->>DB: SELECT ... FOR UPDATE
    alt version lệch
        H-->>Page: 409 BUSINESS_CONFLICT (version lệch)
    else
        H->>P: ChangeLastWorkingDay(lwd, agreedEarlier, ...)
        P->>N: EarliestLwd(contract, submittedAt) cho từng người nghỉ
        alt LWD sớm hơn LWD sớm nhất và chưa có thoả thuận
            P-->>H: NOTICE_PERIOD_NOT_MET
            H-->>Page: 422 + người nghỉ vi phạm
        else OK
            P->>P: dời dueAt chưa xong, giờ khoá = cuối ngày LWD, paymentDue = LWD + 14 ngày làm việc
            loop Ticket đang mở
                H->>Tkt: RescheduleAsync(ticketId, dueAt)
            end
            H->>DB: UPDATE ofb_process, ofb_step, ofb_outcome, ofb_access_revocation, outbox báo các bên
            H-->>Page: 200 OffboardingDetail
        end
    end
```

## 3. Người nhận phản hồi hạng mục — `POST /api/v1/offboarding/handover/{itemId}/response`

US-OFB-05 · P-OFB-07

```mermaid
sequenceDiagram
    actor R as Người nhận
    participant Page as HandoverPage
    participant API as HandoverController
    participant Pipe as Pipeline
    participant H as RespondHandoverItemHandler
    participant I as HandoverItem
    participant Out as Outbox
    participant DB as PostgreSQL

    R->>Page: Xác nhận / Hỏi lại / Trả lại
    Page->>API: POST .../response {action, text}
    API->>Pipe: Send
    alt QUESTION/RETURN thiếu text
        Pipe-->>Page: 400 VALIDATION_FAILED (thiếu nội dung)
    else Không phải receiver của hạng mục
        Pipe-->>Page: 403 ACCESS_DENIED
    else
        Pipe->>H: Handle
        H->>DB: SELECT ofb_handover_item FOR UPDATE
        H->>I: Confirm() / Question(text) / Return(text)
        alt Hạng mục không ở SENT hoặc QUESTIONED
            I-->>H: BUSINESS_CONFLICT
            H-->>Page: 409
        else OK
            H->>Out: báo người nghỉ (và quản lý khi RETURN)
            H->>DB: UPDATE item, audit
            H-->>Page: 200 HandoverItem
        end
    end
```

## 4. Bộ phận xác nhận clearance — `POST /api/v1/offboarding/clearances/{clearanceId}`

US-OFB-08 · BR-OFB-08, 09

```mermaid
sequenceDiagram
    actor K as Kế toán / C&B / IT
    participant API as ClearanceController
    participant H as SubmitClearanceHandler
    participant C as Clearance
    participant DB as PostgreSQL

    K->>API: POST {result: NONE | OUTSTANDING, amount?, basis?, fileId?}
    API->>H: Send (vai trò bộ phận được giao)
    alt OUTSTANDING thiếu căn cứ
        H-->>K: 400 VALIDATION_FAILED (BR-OFB-09)
    else Đã xác nhận trước đó
        H-->>K: 409 BUSINESS_CONFLICT
    else OK
        H->>C: Submit(actor, result, amount, basis)
        H->>DB: UPDATE ofb_clearance, audit
        H-->>K: 200 Clearance (đã lọc theo vai trò)
    end
    Note over H,DB: ClearanceEscalationJob: quá hạn không trả lời → leo thang, không đặt "không tồn" (BR-OFB-08)
```

## 5. Đóng hồ sơ — `POST /api/v1/offboarding/cases/{caseId}/close`

US-OFB-23 · BR-OFB-15

```mermaid
sequenceDiagram
    actor HR
    participant Page as CaseEditorPage (M-OFB-04)
    participant API as CasesController
    participant H as CloseOffboardingHandler
    participant Q as IOffboardingReadDb
    participant P as OffboardingProcess
    participant DB as PostgreSQL

    HR->>Page: Bấm "Đóng hồ sơ"
    Page->>API: POST .../close {outstandingOwnerId?, note?}
    API->>H: Send
    H->>Q: GetCloseConditions(caseId)
    Q-->>H: CloseConditions
    H->>P: Close(conditions, owner, note)
    alt Đủ điều kiện
        P-->>H: status CLOSED
    else Thiếu và không có người theo dõi + ghi chú
        P-->>H: CLOSE_CONDITIONS_NOT_MET (missing[])
        H-->>Page: 422 + danh sách điều kiện thiếu
    else Thiếu nhưng có người theo dõi + ghi chú
        P-->>H: status CLOSED_WITH_OUTSTANDING
    end
    H->>DB: UPDATE ofb_process, audit
    H-->>Page: 200 OffboardingDetail
```

## 6. Common error conventions

Như [Onboarding mục 6](../../../../onboarding/docs/architecture/uml/02-sequence-diagrams.md#6-common-error-conventions); mã lỗi theo [api/README](../../api/README.md#errors).

**Related:** [Class diagrams](01-class-diagrams.md) · [Runtime View](../arc42/06-runtime-view.md) · [Folder structure](../../07-folder-structure.md)
