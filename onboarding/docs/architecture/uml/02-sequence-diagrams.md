# Sequence Diagrams — Publish, change D0, execution tickets, expected results

> **Scope:** Step 6 · **Status:** TARGET V1, NOT STARTED
> The `/api/v1/...` endpoints follow the [API contract](../../api/openapi.yaml).

The diagrams share one presentation pattern: **Actor → Page → Hook (TanStack Query) → Endpoint (Minimal API) → Pipeline → Handler → Aggregate → Repository → Database**. Requests use solid arrows, responses use dashed arrows; `alt` blocks show error paths. Pipeline = `AuthorizationBehavior` → `ValidationBehavior` → `TransactionBehavior` (ADR-014).

## 1. Publish a process — `POST /api/v1/onboarding/processes/{processId}/publish`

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

    HR->>Page: Click "Publish"
    Page->>Hook: mutate(processId)
    Hook->>API: POST /onboarding/processes/{id}/publish
    API->>Pipe: Send(PublishProcessCommand)
    Pipe->>Pipe: Authorization: ONB_HR + process scope
    alt No permission
        Pipe-->>API: Forbidden
        API-->>Hook: 403 ACCESS_DENIED
    else Permitted
        Pipe->>H: Handle (trong transaction)
        H->>Repo: GetForUpdateAsync(id)
        Repo->>DB: SELECT process, people, steps, outcomes
        alt Not found
            Repo-->>H: null
            H-->>API: NotFound
            API-->>Hook: 404 RESOURCE_NOT_FOUND
        else Already RUNNING or DONE
            H-->>API: Conflict
            API-->>Hook: 409 BUSINESS_CONFLICT (process not in DRAFT)
        else DRAFT
            H->>P: Publish(PublishChecker, clock)
            alt BR-ONB-16 violated (no people, no location, declined step)
                P-->>H: Failure(violations[])
                H-->>API: BusinessRuleViolation
                API-->>Hook: 422 PUBLISH_VALIDATION_FAILED + violations
                Hook-->>Page: Open the publish error dialog, point to the step with the error
            else Valid
                P->>P: status = RUNNING, publishedAt, recalculate dueAt
                P-->>H: cases[] (one open case / person, BR-ONB-01)
                loop Step with a party in charge but no ticket
                    H->>Tkt: CreateForStepAsync(step, table of values per person)
                    Tkt->>DB: INSERT tkt_ticket
                end
                H->>Repo: Save
                Repo->>DB: UPDATE onb_process, INSERT onb_case, outbox, audit
                DB-->>Repo: committed
                H-->>API: ProcessDetail
                API-->>Hook: 200 OK
                Hook-->>Page: invalidate process, list, toast "Published"
            end
        end
    end
```

## 2. Change the start date — `POST /api/v1/onboarding/processes/{processId}/start-date`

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

    HR->>Page: Choose a new date
    alt Date ≤ today (client-side check)
        Page-->>HR: Error at the field "Start date"
    else Valid
        Page->>API: POST .../start-date {startDate, version}
        API->>H: Send (Authorization, Validation, Transaction)
        H->>DB: SELECT ... FOR UPDATE
        alt version mismatch
            H-->>API: Conflict
            API-->>Page: 409 BUSINESS_CONFLICT (version mismatch) — reload
        else Match
            H->>P: ChangeStartDate(newDate, Due)
            P->>Due: For(anchor, dayOffset, endTime) for every open step, result, and task
            Due-->>P: new dueAt
            loop Open ticket of the process
                H->>Tkt: RescheduleAsync(ticketId, dueAt)
            end
            H->>DB: UPDATE onb_process, onb_step, onb_outcome, onb_prep_task, outbox "D0 changed"
            API-->>Page: 200 ProcessDetail
            Page-->>HR: Timeline redrawn, toast "Deadlines moved to match the new date"
        end
    end
```

## 3. Complete an equipment ticket — `POST /api/v1/tickets/execution/{ticketId}/complete`

US-ONB-03 · BR-ONB-05 · P-ONB-09/10

```mermaid
sequenceDiagram
    actor IT as IT staff
    participant Page as TicketInboxPage
    participant API as ExecutionTicketsEndpoints
    participant Pipe as Pipeline
    participant H as CompleteTicketHandler
    participant T as ExecutionTicket
    participant CB as IStepTicketCallback (Onboarding)
    participant DB as PostgreSQL

    IT->>Page: Enter the asset code for each person, click "Save and mark as done"
    Page->>API: POST .../complete {assetCodes[], note}
    API->>Pipe: Send(CompleteTicketCommand)
    alt Validation: code missing, code duplicated
        Pipe-->>API: 400 VALIDATION_FAILED + errors theo personId
    else Not the assigned person / department lead
        Pipe-->>API: 403 ACCESS_DENIED
    else Valid
        Pipe->>H: Handle
        H->>DB: SELECT tkt_ticket FOR UPDATE
        H->>T: Complete(actor, assetCodes)
        alt Status is not ACCEPTED/DEPT_ASSIGNED
            T-->>H: Failure BUSINESS_CONFLICT
            API-->>Page: 409
        else Equipment ticket has no code for one person (BR-ONB-05)
            T-->>H: Failure ASSET_CODE_REQUIRED
            API-->>Page: 422
        else OK
            T-->>H: AssetLedgerEntry[]
            H->>CB: OnCompletedAsync(stepId, actor)
            CB->>DB: UPDATE onb_outcome (results of the assigned party)
            H->>DB: UPDATE tkt_ticket DONE, INSERT shared_asset_ledger, tkt_ticket_history, audit
            API-->>Page: 200 ExecutionTicket
            Page-->>IT: Toast "Marked as done. HR sees the updated results."
        end
    end
```

## 4. Decline a ticket — `POST /api/v1/tickets/execution/{ticketId}/decline`

US-ONB-22 · BR-ONB-17

```mermaid
sequenceDiagram
    actor S as Support person
    participant API as ExecutionTicketsEndpoints
    participant H as DeclineTicketHandler
    participant T as ExecutionTicket
    participant CB as IStepTicketCallback
    participant Out as Outbox
    participant DB as PostgreSQL

    S->>API: POST .../decline {reason}
    alt reason empty
        API-->>S: 400 VALIDATION_FAILED
    else
        API->>H: Send
        H->>T: Decline(actor, reason)
        alt Not PENDING / SENT
            T-->>H: TICKET_ALREADY_CLOSED
            H-->>S: 409
        else OK
            H->>CB: OnDeclinedAsync(stepId, reason)
            CB->>DB: onb_step.owner_status = DECLINED, decline_reason
            H->>Out: "Ticket declined" → HR in charge
            H->>DB: commit
            H-->>S: 200 ExecutionTicket
        end
    end
```

## 5. Mark an expected result as done — `POST /api/v1/onboarding/outcomes/{outcomeId}/complete`

US-ONB-25 · BR-ONB-15

```mermaid
sequenceDiagram
    actor A as Assigned party / HR
    participant API as OutcomesEndpoints
    participant H as CompleteOutcomeHandler
    participant Pol as OutcomePolicy
    participant O as Outcome
    participant DB as PostgreSQL

    A->>API: POST .../complete {onBehalf?}
    API->>H: Send
    H->>DB: SELECT outcome + step + process
    H->>Pol: CanComplete(actor, outcome)
    alt Not the assigned party and not HR
        Pol-->>H: false
        H-->>A: 403 ACCESS_DENIED
    else Result assigned to "New hire" (must use acknowledgeOutcome)
        H-->>A: 403 ACCESS_DENIED (a result assigned to the new hire is confirmed only through acknowledgeOutcome)
    else Already done
        H-->>A: 409 BUSINESS_CONFLICT (already done)
    else OK
        H->>O: Complete(actor, now) — records person, role, onBehalf
        H->>DB: UPDATE onb_outcome, audit
        H-->>A: 200 Outcome (timeStatus DONE_ON_TIME / DONE_LATE)
    end
```

## 6. Common error conventions

| HTTP | `errorCode` | Meaning | Use case |
|---|---|---|---|
| `400` | `VALIDATION_FAILED` | Bad Request | Wrong request format, missing field (FluentValidation) |
| `401` | `AUTH_INVALID_CREDENTIALS` | Unauthorized | Token missing, invalid, or expired |
| `403` | `ACCESS_DENIED` | Forbidden | Wrong role for the operation |
| `404` | `RESOURCE_NOT_FOUND` | Not Found | Does not exist, soft-deleted, or outside the data scope of the caller (existence is not revealed) |
| `409` | `BUSINESS_CONFLICT`, `ASSIGNEE_BUSY`, `TICKET_ALREADY_CLOSED`, `CASE_ALREADY_OPEN`, `CONSENT_REQUIRED` | Conflict | Mismatched `version`, wrong status, duplicate |
| `422` | `PUBLISH_VALIDATION_FAILED`, `ASSET_CODE_REQUIRED`, `OUTCOMES_OPEN`, `UNRESOLVED_FLAGS`, `CLOSE_CONDITIONS_NOT_MET`, … | Business rule | BR violated; `violations[]` lists the BR codes |
| `500` | `INTERNAL_SERVER_ERROR` | Internal Server Error | Unexpected error, with `traceId` |

Full list: [api/README](../../api/README.md#errors).

**Related:** [Class diagrams](01-class-diagrams.md) · [Runtime View](../arc42/06-runtime-view.md) · [Folder structure](../../07-folder-structure.md)
