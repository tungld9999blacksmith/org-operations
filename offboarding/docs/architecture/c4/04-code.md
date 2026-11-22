# C4 Level 4 — Code — Đổi LWD và phản hồi hạng mục bàn giao

> **Purpose:** show the code-level collaboration for the most important features only.
>
> Design status: TARGET V1 · Implementation status: NOT STARTED

Cùng mẫu với [C4 Level 4 Onboarding](../../../../onboarding/docs/architecture/c4/04-code.md): Endpoint (Minimal API) → MediatR → pipeline → Handler → aggregate → repository → `HrmDbContext`. Engine process (chặng, kết quả, việc chuẩn bị, tính hạn) dùng chung (ADR-009).

## L4.1 Đổi ngày làm việc cuối (`changeLastWorkingDay`, BR-OFB-01, 06, 10, 17, US-OFB-22)

```mermaid
flowchart TB
    subgraph feature["Offboarding Planning + Recovery [Component]"]
        direction TB
        ctrl["CasesEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /offboarding/cases/{id}/lwd"]
        cmd["ChangeLastWorkingDayCommand<br/><i>[MediatR request]</i><br/>lastWorkingDay, agreedEarlier, version"]
        validator["ChangeLastWorkingDayValidator<br/><i>[FluentValidation]</i>"]
        handler["ChangeLastWorkingDayHandler<br/><i>[Class]</i>"]
        notice["NoticePeriodCalculator<br/><i>[Class]</i><br/>LWD sớm nhất (BR-OFB-01, 02)"]
        model["OffboardingProcess<br/><i>[Aggregate]</i><br/>ChangeLastWorkingDay()"]
        due["DueDateCalculator<br/><i>[Class, shared]</i><br/>dời dueAt chưa xong"]
        pay["PaymentDueCalculator<br/><i>[Class]</i><br/>LWD + 14 ngày làm việc (BR-OFB-10)"]
        access["AccessRevocation<br/><i>[Entity]</i><br/>giờ khoá = cuối ngày LWD (BR-OFB-06)"]
        tickets["ITicketGateway<br/><i>[Interface, M3]</i><br/>dời hạn ticket đang mở"]
        repo["IOffboardingProcessRepository<br/><i>[Interface]</i>"]
        impl["OffboardingProcessRepository<br/><i>[Class, EF Core]</i>"]

        ctrl --> cmd
        cmd -.->|"pipeline"| validator
        cmd --> handler
        handler --> repo
        handler --> model
        model --> notice
        model --> due
        model --> pay
        model --> access
        handler --> tickets
        impl -.->|"implements"| repo
    end

    db[("PostgreSQL<br/>ofb_process, ofb_step, ofb_outcome,<br/>ofb_access_revocation, tkt_ticket")]
    impl --> db

    style handler fill:#0b4f9e,color:#fff
    style model fill:#0b4f9e,color:#fff
```

## L4.2 Người nhận phản hồi hạng mục bàn giao (`respondHandoverItem`, US-OFB-05)

```mermaid
flowchart TB
    subgraph feature["Handover [Component]"]
        direction TB
        ctrl["HandoverEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /offboarding/handover/{id}/response"]
        cmd["RespondHandoverItemCommand<br/><i>[MediatR request]</i><br/>action CONFIRM / QUESTION / RETURN, text"]
        validator["RespondHandoverItemValidator<br/><i>[FluentValidation]</i><br/>text bắt buộc với QUESTION, RETURN"]
        handler["RespondHandoverItemHandler<br/><i>[Class]</i>"]
        policy["HandoverPolicy<br/><i>[Class]</i><br/>chỉ receiver của hạng mục"]
        model["HandoverItem<br/><i>[Entity]</i><br/>Confirm() / Question() / Return()"]
        progress["IHandoverProgress<br/><i>[Interface]</i><br/>đủ ACCEPTED → mở nút báo quản lý"]
        outbox["IOutbox<br/><i>[Interface]</i><br/>báo người nghỉ, quản lý"]
        repo["IHandoverRepository<br/><i>[Interface]</i>"]
        impl["HandoverRepository<br/><i>[Class, EF Core]</i>"]

        ctrl --> cmd
        cmd -.->|"pipeline"| validator
        cmd --> handler
        handler --> policy
        handler --> repo
        handler --> model
        handler --> progress
        handler --> outbox
        impl -.->|"implements"| repo
    end

    db[("PostgreSQL<br/>ofb_handover_item, shared_audit_log")]
    impl --> db

    style handler fill:#0b4f9e,color:#fff
    style model fill:#0b4f9e,color:#fff
```

## Shared Rules for Both Features

- **Endpoint:** map DTO ↔ command; không có logic nghiệp vụ.
- **Handler:** một transaction; đổi LWD cập nhật hồ sơ, chặng, kết quả, lịch khoá, hạn thanh toán và hạn ticket trong cùng transaction (Transaction boundaries ở [05-data-model](../../05-data-model.md)).
- **Privacy:** phản hồi đọc đi qua `IPrivacyFilter` (ADR-010); lệnh ghi không trả trường công nợ cho vai trò không có quyền.
- **Nội dung bàn giao:** `details`, `link` để nullable tới khi chốt D-OFB-04 (ADR-012); handler không đọc nội dung, chỉ trạng thái.
- **Audit, concurrency, time:** như Onboarding (`AuditInterceptor`, cột `version`, `IClock` + `IWorkingCalendar`).

**Related:** [UML class](../uml/01-class-diagrams.md) · [Sequence](../uml/02-sequence-diagrams.md) · [07-folder-structure](../../07-folder-structure.md)
