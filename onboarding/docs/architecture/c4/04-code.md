# C4 Level 4 — Code — Soạn, phát hành process và hoàn thành ticket thực hiện

> **Purpose:** show the code-level collaboration for the most important features only.
>
> Design status: TARGET V1 · Implementation status: NOT STARTED

Mẫu chung (ADR-014, ADR-018): Endpoint (Minimal API) → `ISender` (MediatR) → pipeline (Authorization → Validation → Transaction) → Handler → entity / policy → repository → `HrmDbContext`. Tên request trùng `operationId` trong [openapi.yaml](../../api/openapi.yaml).

## L4.1 Phát hành process (`publishProcess`, BR-ONB-01, 16, 18, 20)

```mermaid
flowchart TB
    subgraph feature["Onboarding Planning [Component]"]
        direction TB
        ctrl["ProcessesEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /onboarding/processes/{id}/publish"]
        cmd["PublishProcessCommand<br/><i>[MediatR request]</i>"]
        handler["PublishProcessHandler<br/><i>[Class]</i><br/>Điều phối phát hành"]
        policy["ProcessPolicy<br/><i>[Class]</i><br/>ONB_HR, phạm vi process"]
        checker["PublishChecker<br/><i>[Class, engine]</i><br/>BR-ONB-16: người, địa điểm, chặng bị từ chối"]
        due["DueDateCalculator<br/><i>[Class, shared]</i><br/>D0 + dayOffset ngày làm việc + giờ"]
        model["OnboardingProcess<br/><i>[Aggregate]</i><br/>Publish(), status DRAFT → RUNNING"]
        caseF["OnboardingCase.Open()<br/><i>[Domain factory]</i><br/>một hồ sơ mở / người (BR-ONB-01)"]
        repo["IOnboardingProcessRepository<br/><i>[Interface]</i>"]
        impl["OnboardingProcessRepository<br/><i>[Class, EF Core]</i>"]
        tickets["ITicketGateway<br/><i>[Interface, M3]</i><br/>Tạo ticket còn lại kèm bảng giá trị theo người"]
        outbox["IOutbox<br/><i>[Interface]</i><br/>Thông báo sau commit"]

        ctrl --> cmd --> handler
        handler --> policy
        handler --> repo
        handler --> model
        model --> checker
        model --> due
        model --> caseF
        handler --> tickets
        handler --> outbox
        impl -.->|"implements"| repo
    end

    db[("PostgreSQL<br/>onb_process, onb_step, onb_case, tkt_ticket")]
    impl --> db

    style handler fill:#0b4f9e,color:#fff
    style model fill:#0b4f9e,color:#fff
```

## L4.2 Hoàn thành ticket cấp phát (`completeTicket`, BR-ONB-05)

```mermaid
flowchart TB
    subgraph feature["Ticket Platform M3 + Asset Ledger [Component]"]
        direction TB
        ctrl["ExecutionTicketsEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /tickets/execution/{id}/complete"]
        cmd["CompleteTicketCommand<br/><i>[MediatR request]</i><br/>assetCodes[], note"]
        validator["CompleteTicketValidator<br/><i>[FluentValidation]</i><br/>mã tài sản không rỗng, không trùng"]
        handler["CompleteTicketHandler<br/><i>[Class]</i>"]
        policy["TicketPolicy<br/><i>[Class]</i><br/>người được giao hoặc trưởng phòng (x-scope)"]
        model["ExecutionTicket<br/><i>[Aggregate]</i><br/>Complete(): ACCEPTED/DEPT_ASSIGNED → DONE"]
        ledger["AssetLedgerEntry<br/><i>[Entity, shared]</i><br/>một dòng / người / mã tài sản"]
        outcomes["IOutcomeCompletion<br/><i>[Interface, Onboarding]</i><br/>đánh done kết quả của bên được giao"]
        repo["IExecutionTicketRepository<br/><i>[Interface]</i>"]
        impl["ExecutionTicketRepository<br/><i>[Class, EF Core]</i>"]

        ctrl --> cmd
        cmd -.->|"pipeline"| validator
        cmd --> handler
        handler --> policy
        handler --> repo
        handler --> model
        model --> ledger
        handler --> outcomes
        impl -.->|"implements"| repo
    end

    db[("PostgreSQL<br/>tkt_ticket, shared_asset_ledger, onb_outcome")]
    impl --> db

    style handler fill:#0b4f9e,color:#fff
    style model fill:#0b4f9e,color:#fff
```

## Shared Rules for Both Features

- **Endpoint:** chỉ map request DTO → command, gọi `ISender.Send`, map `Result` → HTTP; không truy vấn DB, không chứa `if` nghiệp vụ.
- **Handler:** một transaction mỗi command (`TransactionBehavior`); tải aggregate bằng repository, gọi phương thức của aggregate, lưu, ghi outbox. Không gọi HTTP ngoài trong transaction.
- **Domain:** quy tắc nằm trong aggregate (`OnboardingProcess.Publish`, `ExecutionTicket.Complete`) và trả `Result` có mã lỗi theo [api/README](../../api/README.md#errors) (`PUBLISH_VALIDATION_FAILED`, `ASSET_CODE_REQUIRED`), không ném exception cho lỗi nghiệp vụ.
- **Repository:** interface ở module (`Application`), cài đặt bằng EF Core ở `Infrastructure`; truy vấn có tham số, nhận `CancellationToken`.
- **Concurrency:** cập nhật kiểm `version`; lệch trả `409 BUSINESS_CONFLICT (version lệch)` (ADR-013).
- **Audit:** `AuditInterceptor` ghi `shared_audit_log` cho mọi entity đổi trong `SaveChanges`, che trường nhạy cảm.
- **Time:** mọi so sánh giờ dùng `IClock` và `IWorkingCalendar`; không gọi `DateTime.Now`.

**Related:** [UML class](../uml/01-class-diagrams.md) · [Sequence](../uml/02-sequence-diagrams.md) · [07-folder-structure](../../07-folder-structure.md)
