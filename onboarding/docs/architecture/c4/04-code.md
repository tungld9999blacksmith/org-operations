# C4 Level 4 — Code — Edit and publish a process, complete an execution ticket

> **Purpose:** show the code-level collaboration for the most important features only.
>
> Design status: TARGET V1 · Implementation status: NOT STARTED

Common pattern (ADR-014, ADR-018): Endpoint (Minimal API) → `ISender` (MediatR) → pipeline (Authorization → Validation → Transaction) → Handler → entity / policy → repository → `HrmDbContext`. Request names equal `operationId` trong [openapi.yaml](../../api/openapi.yaml).

## L4.1 Publish a process (`publishProcess`, BR-ONB-01, 16, 18, 20)

```mermaid
flowchart TB
    subgraph feature["Onboarding Planning [Component]"]
        direction TB
        ctrl["ProcessesEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /onboarding/processes/{id}/publish"]
        cmd["PublishProcessCommand<br/><i>[MediatR request]</i>"]
        handler["PublishProcessHandler<br/><i>[Class]</i><br/>Coordinates publishing"]
        policy["ProcessPolicy<br/><i>[Class]</i><br/>ONB_HR, process scope"]
        checker["PublishChecker<br/><i>[Class, engine]</i><br/>BR-ONB-16: people, location, declined steps"]
        due["DueDateCalculator<br/><i>[Class, shared]</i><br/>D0 + dayOffset working days + time"]
        model["OnboardingProcess<br/><i>[Aggregate]</i><br/>Publish(), status DRAFT → RUNNING"]
        caseF["OnboardingCase.Open()<br/><i>[Domain factory]</i><br/>one open case / person (BR-ONB-01)"]
        repo["IOnboardingProcessRepository<br/><i>[Interface]</i>"]
        impl["OnboardingProcessRepository<br/><i>[Class, EF Core]</i>"]
        tickets["ITicketGateway<br/><i>[Interface, M3]</i><br/>Creates the remaining tickets with the table of values per person"]
        outbox["IOutbox<br/><i>[Interface]</i><br/>Notifies after commit"]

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

## L4.2 Complete an equipment ticket (`completeTicket`, BR-ONB-05)

```mermaid
flowchart TB
    subgraph feature["Ticket Platform M3 + Asset Ledger [Component]"]
        direction TB
        ctrl["ExecutionTicketsEndpoints<br/><i>[Minimal API endpoint]</i><br/>POST /tickets/execution/{id}/complete"]
        cmd["CompleteTicketCommand<br/><i>[MediatR request]</i><br/>assetCodes[], note"]
        validator["CompleteTicketValidator<br/><i>[FluentValidation]</i><br/>asset code not empty, not duplicated"]
        handler["CompleteTicketHandler<br/><i>[Class]</i>"]
        policy["TicketPolicy<br/><i>[Class]</i><br/>assigned person or department lead (x-scope)"]
        model["ExecutionTicket<br/><i>[Aggregate]</i><br/>Complete(): ACCEPTED/DEPT_ASSIGNED → DONE"]
        ledger["AssetLedgerEntry<br/><i>[Entity, shared]</i><br/>one row / person / asset code"]
        outcomes["IOutcomeCompletion<br/><i>[Interface, Onboarding]</i><br/>marks the results of the assigned party as done"]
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

- **Endpoint:** only maps request DTO → command, calls `ISender.Send`, map `Result` → HTTP; does not query the DB, does not contain business `if` logic.
- **Handler:** one transaction per command (`TransactionBehavior`); loads the aggregate with a repository, calls a method of the aggregate, saves, writes the outbox. No external HTTP call inside the transaction.
- **Domain:** rules are in the aggregate (`OnboardingProcess.Publish`, `ExecutionTicket.Complete`) and return `Result` with an error code from [api/README](../../api/README.md#errors) (`PUBLISH_VALIDATION_FAILED`, `ASSET_CODE_REQUIRED`); no exceptions for business errors.
- **Repository:** interface in the module (`Application`), implemented with EF Core in `Infrastructure`; parameterized queries that accept a `CancellationToken`.
- **Concurrency:** updates check `version`; a mismatch returns `409 BUSINESS_CONFLICT (version mismatch)` (ADR-013).
- **Audit:** `AuditInterceptor` ghi `shared_audit_log` for every entity changed in `SaveChanges`, with sensitive fields masked.
- **Time:** every time comparison uses `IClock` and `IWorkingCalendar`; never call `DateTime.Now`.

**Related:** [UML class](../uml/01-class-diagrams.md) · [Sequence](../uml/02-sequence-diagrams.md) · [07-folder-structure](../../07-folder-structure.md)
