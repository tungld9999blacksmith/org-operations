# 6. Runtime View

## 6.1 Publish a process (UC-ONB-13)

```mermaid
sequenceDiagram
    actor HR
    participant Web as Frontend
    participant API as HTTP API
    participant Plan as Onboarding Planning
    participant Tk as Ticket Platform
    participant Clk as Due & Time Status
    participant DB as Database
    HR->>Web: Click Publish
    Web->>API: POST /onboarding/processes/{id}/publish
    API->>Plan: publish(processId, user)
    Plan->>DB: read process, new hires, steps
    alt BR-ONB-16 violated
        Plan-->>API: list of errors
        API-->>Web: 422 PUBLISH_VALIDATION_FAILED
    else Valid
        Plan->>Clk: calculate dueAt of every step and result
        Plan->>Tk: send the remaining tickets (with the table per person)
        Plan->>DB: create a case per person, status RUNNING (1 transaction)
        Plan-->>API: process
        API-->>Web: 200
    end
```

## 6.2 The recipient accepts / declines a ticket (UC-ONB-14)

```mermaid
sequenceDiagram
    actor S as Support staff
    participant API as HTTP API
    participant Tk as Ticket Platform
    participant Asg as Assignment & Outcomes
    participant DB as Database
    S->>API: POST /tickets/{id}/decline {reason}
    API->>Tk: decline(ticketId, user, reason)
    Tk->>DB: ticket DECLINED, audit
    Tk->>Asg: event TicketDeclined
    Asg->>DB: step DECLINED ("Needs action")
    Asg-->>S: 200
    Note over Asg: Notify HR through Messaging & Mail
```

## 6.3 Calculate time status and remind (BR-ONB-07, 20)

```mermaid
sequenceDiagram
    participant W as Worker
    participant Clk as Due & Time Status
    participant DB as Database
    participant M as Messaging & Mail
    loop every 5 minutes
        W->>Clk: scan open items with dueAt
        Clk->>DB: read dueAt, reminders already sent
        Clk-->>W: items over 24 hours / 48 hours / close to D0
        W->>M: remind the holder / inform the department lead / inform HR
        W->>DB: record the reminders sent (no duplicates)
    end
```

`timeStatus` in API responses is calculated on read from `dueAt`, `completedAt` and the server clock; no status column is stored, to avoid drift.

## 6.4 Document OCR (UC-ONB-04)

```mermaid
sequenceDiagram
    actor NH as New hire
    participant API as HTTP API
    participant Doc as Case Documents
    participant AI as AI Gateway
    participant FS as File Storage
    NH->>API: POST /portal/documents (multipart)
    API->>Doc: upload(caseId, file)
    Doc->>Doc: check consent (BR-DOC-01)
    Doc->>FS: store the encrypted file
    Doc->>AI: OCR (sensitive fields not needed are masked)
    alt ≤ 15 seconds
        AI-->>Doc: fields + confidence
        Doc-->>NH: 201, fields below the threshold left empty
    else Timeout
        Doc-->>NH: 202, processed in the background, notified when done
    end
```

## 6.5 Common Errors

| Situation | Expected result |
|---|---|
| Unauthenticated | `401` and return to sign-in |
| Forbidden | `403`; does not depend on hidden buttons |
| Invalid input | `400` with an error per field |
| Not found / out of scope | `404` (does not reveal that another person has a case) |
| Conflict (duplicate, person busy, status already changed) | `409` |
| Business rule violation (publish, close, equipment ticket) | `422` with a list of errors |
