# Sequence Diagrams — Case, LWD, handover, clearance, closing

> **Scope:** Step 6 · **Status:** TARGET V1, NOT STARTED
> The `/api/v1/...` endpoints follow the [API contract](../../api/openapi.yaml).

Same presentation as [Onboarding](../../../../onboarding/docs/architecture/uml/02-sequence-diagrams.md): Actor → Page → Hook → Endpoint → Pipeline → Handler → Aggregate → Repository → PostgreSQL.

## 1. Create a case from approved requests — `POST /api/v1/offboarding/cases`

US-OFB-14, 03 · BR-OFB-05

```mermaid
sequenceDiagram
    actor HR
    participant Page as CaseListPage (M-OFB-01)
    participant API as CasesEndpoints
    participant H as CreateOffboardingHandler
    participant Tpl as IOffboardingTemplateRepository
    participant Led as IAssetLedger
    participant P as OffboardingProcess
    participant DB as PostgreSQL

    HR->>Page: Choose the type, reason, LWD, approved requests
    Page->>API: POST /offboarding/cases
    API->>H: Send (Authorization OFB_HR, Validation, Transaction)
    alt Missing reason / LWD
        H-->>Page: 400 VALIDATION_FAILED
    else The leaver already has an open case
        H-->>Page: 409 CASE_ALREADY_OPEN
    else OK
        H->>Tpl: GetEffective(reasonCode, today)
        H->>P: FromTemplate(template, name, reason, lwd)
        loop Each leaver
            H->>Led: ListOpenForEmployeeAsync(employeeId)
            Led-->>H: devices, cards, accounts issued
            H->>P: AddReturnItems(ledger entries)
        end
        H->>DB: INSERT ofb_process, ofb_leaver, ofb_step, ofb_return_item, ofb_access_revocation, audit
        H-->>Page: 201 OffboardingDetail
        Page-->>HR: Open the case editor
    end
```

## 2. Change the LWD — `POST /api/v1/offboarding/cases/{caseId}/lwd`

US-OFB-22 · BR-OFB-01, 06, 10, 17

```mermaid
sequenceDiagram
    actor HR
    participant Page as CaseEditorPage (header LWD)
    participant API as CasesEndpoints
    participant H as ChangeLastWorkingDayHandler
    participant P as OffboardingProcess
    participant N as NoticePeriodCalculator
    participant Tkt as ITicketGateway
    participant DB as PostgreSQL

    HR->>Page: Choose the new LWD
    Page->>API: POST .../lwd {lastWorkingDay, agreedEarlier, version}
    API->>H: Send
    H->>DB: SELECT ... FOR UPDATE
    alt version mismatch
        H-->>Page: 409 BUSINESS_CONFLICT (version mismatch)
    else
        H->>P: ChangeLastWorkingDay(lwd, agreedEarlier, ...)
        P->>N: EarliestLwd(contract, submittedAt) for each leaver
        alt LWD earlier than the earliest LWD and no agreement
            P-->>H: NOTICE_PERIOD_NOT_MET
            H-->>Page: 422 + leavers in violation
        else OK
            P->>P: move unfinished dueAt, locking time = end of the LWD, paymentDue = LWD + 14 working days
            loop Open tickets
                H->>Tkt: RescheduleAsync(ticketId, dueAt)
            end
            H->>DB: UPDATE ofb_process, ofb_step, ofb_outcome, ofb_access_revocation, outbox to inform the parties
            H-->>Page: 200 OffboardingDetail
        end
    end
```

## 3. The recipient responds to an item — `POST /api/v1/offboarding/handover/{itemId}/response`

US-OFB-05 · P-OFB-07

```mermaid
sequenceDiagram
    actor R as Recipient
    participant Page as HandoverPage
    participant API as HandoverEndpoints
    participant Pipe as Pipeline
    participant H as RespondHandoverItemHandler
    participant I as HandoverItem
    participant Out as Outbox
    participant DB as PostgreSQL

    R->>Page: Confirm / Question / Return
    Page->>API: POST .../response {action, text}
    API->>Pipe: Send
    alt QUESTION/RETURN without text
        Pipe-->>Page: 400 VALIDATION_FAILED (missing content)
    else Not the receiver of the item
        Pipe-->>Page: 403 ACCESS_DENIED
    else
        Pipe->>H: Handle
        H->>DB: SELECT ofb_handover_item FOR UPDATE
        H->>I: Confirm() / Question(text) / Return(text)
        alt The item is not in SENT or QUESTIONED
            I-->>H: BUSINESS_CONFLICT
            H-->>Page: 409
        else OK
            H->>Out: inform the leaver (and the manager on RETURN)
            H->>DB: UPDATE item, audit
            H-->>Page: 200 HandoverItem
        end
    end
```

## 4. A department confirms clearance — `POST /api/v1/offboarding/clearances/{clearanceId}`

US-OFB-08 · BR-OFB-08, 09

```mermaid
sequenceDiagram
    actor K as Accounting / C&B / IT
    participant API as ClearanceEndpoints
    participant H as SubmitClearanceHandler
    participant C as Clearance
    participant DB as PostgreSQL

    K->>API: POST {result: NONE | OUTSTANDING, amount?, basis?, fileId?}
    API->>H: Send (role of the assigned department)
    alt OUTSTANDING without a basis
        H-->>K: 400 VALIDATION_FAILED (BR-OFB-09)
    else Already confirmed
        H-->>K: 409 BUSINESS_CONFLICT
    else OK
        H->>C: Submit(actor, result, amount, basis)
        H->>DB: UPDATE ofb_clearance, audit
        H-->>K: 200 Clearance (filtered by role)
    end
    Note over H,DB: ClearanceEscalationJob: no answer when overdue → escalate, never set "none outstanding" (BR-OFB-08)
```

## 5. Close the case — `POST /api/v1/offboarding/cases/{caseId}/close`

US-OFB-23 · BR-OFB-15

```mermaid
sequenceDiagram
    actor HR
    participant Page as CaseEditorPage (M-OFB-04)
    participant API as CasesEndpoints
    participant H as CloseOffboardingHandler
    participant Q as IOffboardingReadDb
    participant P as OffboardingProcess
    participant DB as PostgreSQL

    HR->>Page: Select "Close case"
    Page->>API: POST .../close {outstandingOwnerId?, note?}
    API->>H: Send
    H->>Q: GetCloseConditions(caseId)
    Q-->>H: CloseConditions
    H->>P: Close(conditions, owner, note)
    alt Conditions met
        P-->>H: status CLOSED
    else Missing, without a person who follows up + note
        P-->>H: CLOSE_CONDITIONS_NOT_MET (missing[])
        H-->>Page: 422 + list of missing conditions
    else Missing, with a person who follows up + note
        P-->>H: status CLOSED_WITH_OUTSTANDING
    end
    H->>DB: UPDATE ofb_process, audit
    H-->>Page: 200 OffboardingDetail
```

## 6. Common error conventions

As in [Onboarding section 6](../../../../onboarding/docs/architecture/uml/02-sequence-diagrams.md#6-common-error-conventions); error codes follow [api/README](../../api/README.md#errors).

**Related:** [Class diagrams](01-class-diagrams.md) · [Runtime View](../arc42/06-runtime-view.md) · [Folder structure](../../07-folder-structure.md)
