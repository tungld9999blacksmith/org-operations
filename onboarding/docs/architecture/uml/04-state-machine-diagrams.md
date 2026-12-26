# State Machine Diagrams — Onboarding

> Design status: TARGET V1 · Implementation status: PARTIAL (`OnboardingProcess` DRAFT → RUNNING and `OnboardingCase` PREPARING are coded; other machines NOT STARTED)

One state machine per data model that has a status. Status values are owned by [DATABASE.md § enums](../../DATABASE.md) and the entity specs; this file shows the allowed transitions. A transition not drawn here is rejected by the domain with `409`.

Transitions marked *(proposed)* are not stated in a spec yet and are listed in §9.

## 1. OnboardingProcess (`onb_process.status`)

Owner spec: [us-001.entity.md](../../specs/process-setup-and-publish/us-001.entity.md).

```mermaid
stateDiagram-v2
    [*] --> DRAFT: createProcess
    DRAFT --> DRAFT: edit steps, people, owners, prep tasks
    DRAFT --> RUNNING: publishProcess [BR-ONB-16 checks pass, BR-ONB-01 no open case for the same email]
    RUNNING --> RUNNING: changeProcessStartDate, add or remove people, edit open items
    RUNNING --> DONE: system [every case CLOSED or CANCELLED]
    DONE --> [*]
```

## 2. OnboardingCase (`onb_case.status`)

One case per new hire, created on publish.

```mermaid
stateDiagram-v2
    [*] --> PREPARING: publishProcess (one per ACTIVE person)
    PREPARING --> READY_DAY1: system [all D-1 readiness items done] (proposed)
    PREPARING --> INTEGRATING: system [D0 reached, readiness not complete] (proposed)
    READY_DAY1 --> INTEGRATING: system [D0 reached]
    PREPARING --> CANCELLED: removeProcessPerson (BR-ONB-12)
    READY_DAY1 --> CANCELLED: removeProcessPerson (BR-ONB-12)
    INTEGRATING --> CLOSED: closeCase (BR-ONB-14)
    CLOSED --> [*]
    CANCELLED --> [*]
```

`CLOSED` and `CANCELLED` are final. While a case is not final, the person's email cannot open a second case (partial unique index, us-001.entity).

## 3. ProcessPerson (`onb_process_person.status`)

```mermaid
stateDiagram-v2
    [*] --> ACTIVE: addProcessPeople, importProcessPeople
    ACTIVE --> REMOVED: removeProcessPerson [reason required]
    REMOVED --> [*]
```

Removing a person closes open tickets and creates return tickets for issued assets in the same transaction ([05-data-model § Transaction boundaries](../../05-data-model.md#transaction-boundaries)).

## 4. Step owner (`onb_step.owner_status`)

Owner spec: [us-002.ff.md](../../specs/assignment-and-execution-tickets/us-002.ff.md).

```mermaid
stateDiagram-v2
    [*] --> NONE
    NONE --> PENDING: assignStep (person)
    NONE --> SENT: assignStep (department)
    SENT --> DEPT_ASSIGNED: dispatchTicket (lead picks a member)
    PENDING --> ACCEPTED: acceptTicket
    PENDING --> DECLINED: declineTicket [reason]
    DECLINED --> PENDING: assignStep (HR picks another person)
    DECLINED --> SENT: assignStep (HR sends to a department)
```

## 5. Execution ticket (`tkt_ticket.status`)

Owner spec: [us-002.entity.md §8](../../specs/assignment-and-execution-tickets/us-002.entity.md). Shown here because Onboarding drives it.

```mermaid
stateDiagram-v2
    [*] --> PENDING: sent to a person
    [*] --> SENT: sent to a department
    PENDING --> ACCEPTED: acceptTicket
    PENDING --> DECLINED: declineTicket [reason 1–500 chars]
    SENT --> DEPT_ASSIGNED: dispatchTicket
    ACCEPTED --> DONE: completeTicket [outcomes done, asset codes if PROVISION]
    DEPT_ASSIGNED --> DONE: completeTicket
    DONE --> [*]
    DECLINED --> [*]
```

`DONE` and `DECLINED` are final → `409 TICKET_ALREADY_CLOSED`. A `CANCELLED` state for recalled tickets is open (ENT-TKT-001-Q1).

## 6. Outcome and prep task

Outcomes and prep tasks have no status column; their state is derived from `completed_at` / `done_at` and `na_reason`. Time status (`ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE`) is computed on read and never stored (ADR-006).

```mermaid
stateDiagram-v2
    state "Open" as open
    state "Done" as done
    state "Not applicable" as na
    [*] --> open: createOutcome / createPrepTask
    open --> done: completeOutcome / updatePrepTask(done) [BR-ONB-15]
    done --> open: reopenOutcome (ONB_HR only)
    open --> na: updatePrepTask(not applicable) [reason, BR-ONB-04]
    na --> open: updatePrepTask (ONB_HR)
```

## 7. Document (`onb_document.status`)

Owner spec: [us-004.entity.md](../../specs/new-hire-portal-documents/us-004.entity.md).

```mermaid
stateDiagram-v2
    [*] --> NOT_SUBMITTED
    NOT_SUBMITTED --> SUBMITTED: submitDocuments [consent recorded, BR-DOC-01]
    NOT_SUBMITTED --> DEFERRED: submitDocuments [due date given, BR-DOC-07]
    DEFERRED --> SUBMITTED: submitDocuments
    SUBMITTED --> NEEDS_SUPPLEMENT: requestDocumentSupplement
    NEEDS_SUPPLEMENT --> SUBMITTED: submitDocuments
    SUBMITTED --> ACCEPTED: acceptDocument [no unresolved flag, BR-DOC-04]
    ACCEPTED --> ORIGINAL_VERIFIED: verifyOriginalDocument (BR-DOC-05, 06)
    ORIGINAL_VERIFIED --> [*]
```

## 8. Supporting models

### Consent (`onb_consent`)

```mermaid
stateDiagram-v2
    [*] --> Given: recordConsent (policy version, text hash)
    Given --> Withdrawn: withdraw (withdrawn_at)
    Withdrawn --> Given: recordConsent (new row)
```

### AI suggestion (`shared_ai_suggestion.status`)

```mermaid
stateDiagram-v2
    [*] --> PENDING: requestAiSuggestion
    PENDING --> APPLIED: applyAiSuggestion (user action, BR-COM-02)
    PENDING --> DISMISSED: dismiss
    APPLIED --> [*]
    DISMISSED --> [*]
```

### Outbox message (`shared_outbox_message.status`, ADR-026)

```mermaid
stateDiagram-v2
    [*] --> PENDING: written in the business transaction
    PENDING --> PENDING: handler failed [attempts < max] / next_attempt_at
    PENDING --> SUCCEEDED: handler succeeded
    PENDING --> DEAD: attempts = max
    DEAD --> PENDING: requeue (operator)
    SUCCEEDED --> [*]: cleanup job
```

### Template (`onb_template`)

Templates are versioned, not status-driven: `updateTemplate` writes a new `version_no` with `effective_from`. A process keeps the `template_version_no` it was created from.

## 9. Open questions

| ID | Question |
|---|---|
| UML-ONB-Q1 | Which items make a case `READY_DAY1`? Proposed: the readiness conditions of `vw_onb_readiness_day1` ([05-data-model § Views](../../05-data-model.md#views-reporting-design)). Confirm the list and whether the transition is automatic. |
| UML-ONB-Q2 | Does a case move to `INTEGRATING` at D0 even when readiness is incomplete (proposed: yes, with an alert)? |
| UML-ONB-Q3 | Can a `RUNNING` process go back to `DRAFT` (unpublish)? Not allowed in this design. |
