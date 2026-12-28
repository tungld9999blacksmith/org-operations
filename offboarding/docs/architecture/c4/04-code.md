# C4 Level 4 — Code — LWD change and handover item response

> **Purpose:** show the code-level collaboration for the most important features only.
>
> Design status: TARGET V1 · Implementation status: NOT STARTED

Same pattern as [C4 Level 4 Onboarding](../../../../onboarding/docs/architecture/c4/04-code.md): Endpoint (Minimal API) → MediatR → pipeline → Handler → aggregate → repository → `HrmDbContext`. The process engine (steps, results, prep tasks, due dates) is shared (ADR-009).

## L4.1 Change the last working day (`changeLastWorkingDay`, BR-OFB-01, 06, 10, 17, US-OFB-22)

```mermaid
flowchart TB
    subgraph feature["Offboarding Planning + Recovery [Component]"]
        direction TB
        ctrl["CasesEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /offboarding/cases/{id}/lwd"]
        cmd["ChangeLastWorkingDayCommand<br/><i>[MediatR request]</i><br/>lastWorkingDay, agreedEarlier, version"]
        validator["ChangeLastWorkingDayValidator<br/><i>[FluentValidation]</i>"]
        handler["ChangeLastWorkingDayHandler<br/><i>[Class]</i>"]
        notice["NoticePeriodCalculator<br/><i>[Class]</i><br/>earliest LWD (BR-OFB-01, 02)"]
        model["OffboardingProcess<br/><i>[Aggregate]</i><br/>ChangeLastWorkingDay()"]
        due["DueDateCalculator<br/><i>[Class, shared]</i><br/>moves unfinished dueAt"]
        pay["PaymentDueCalculator<br/><i>[Class]</i><br/>LWD + 14 working days (BR-OFB-10)"]
        access["AccessRevocation<br/><i>[Entity]</i><br/>locking time = end of the LWD (BR-OFB-06)"]
        tickets["ITicketGateway<br/><i>[Interface, M3]</i><br/>moves the due dates of open tickets"]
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

## L4.2 The recipient responds to a handover item (`respondHandoverItem`, US-OFB-05)

```mermaid
flowchart TB
    subgraph feature["Handover [Component]"]
        direction TB
        ctrl["HandoverEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /offboarding/handover/{id}/response"]
        cmd["RespondHandoverItemCommand<br/><i>[MediatR request]</i><br/>action CONFIRM / QUESTION / RETURN, text"]
        validator["RespondHandoverItemValidator<br/><i>[FluentValidation]</i><br/>text required with QUESTION, RETURN"]
        handler["RespondHandoverItemHandler<br/><i>[Class]</i>"]
        policy["HandoverPolicy<br/><i>[Class]</i><br/>only the receiver of the item"]
        model["HandoverItem<br/><i>[Entity]</i><br/>Confirm() / Question() / Return()"]
        progress["IHandoverProgress<br/><i>[Interface]</i><br/>all ACCEPTED → enables the button to inform the manager"]
        outbox["IOutbox<br/><i>[Interface]</i><br/>informs the leaver, the manager"]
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

- **Endpoint:** maps DTO ↔ command; no business logic.
- **Handler:** one transaction; an LWD change updates the case, steps, results, locking schedule, payment deadline, and ticket due dates in the same transaction (Transaction boundaries in [05-data-model](../../05-data-model.md)).
- **Privacy:** read responses go through `IPrivacyFilter` (ADR-010); write commands do not return debt fields to roles without permission.
- **Handover content:** `details`, `link` stay nullable until D-OFB-04 is confirmed (ADR-012); the handler does not read the content, only the status.
- **Audit, concurrency, time:** as in Onboarding (`AuditInterceptor`, column `version`, `IClock` + `IWorkingCalendar`).

**Related:** [UML class](../uml/01-class-diagrams.md) · [Sequence](../uml/02-sequence-diagrams.md) · [07-folder-structure](../../07-folder-structure.md)
