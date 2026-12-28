# 6. Runtime View

## 6.1 Submit a request and calculate the earliest LWD (UC-OFB-01)

```mermaid
sequenceDiagram
    actor L as Leaver
    participant API as HTTP API
    participant R as Resignation
    participant Clk as Due & Time Status
    participant Tk as Ticket M3
    L->>API: GET /resignations/earliest-lwd?desiredDate=
    API->>R: calculate by contract type (BR-OFB-01, 02)
    R->>Clk: add days / working days
    R-->>L: earliestLwd, noticeDays
    L->>API: POST /resignations
    API->>R: create the request
    alt desiredDate < earliestLwd and no agreement
        R-->>L: 422 NOTICE_PERIOD_NOT_MET
    else valid
        R->>Tk: approval flow Manager → Department head → HR
        R-->>L: 201
    end
```

## 6.2 Change the LWD (UC-OFB-15)

```mermaid
sequenceDiagram
    actor HR
    participant API as HTTP API
    participant P as Offboarding Planning
    participant Clk as Due & Time Status
    participant Rec as Recovery
    participant DB as Database
    HR->>API: POST /offboarding/cases/{id}/lwd
    API->>P: changeLwd
    P->>Clk: recalculate dueAt of every unfinished task and the payment deadline
    P->>Rec: move the account locking time to the end of the new LWD
    P->>DB: save everything (1 transaction) + notification outbox
    P-->>HR: 200, list of people in charge who are busy in the new schedule
```

## 6.3 Alert about accounts still open after the LWD (BR-OFB-06)

```mermaid
sequenceDiagram
    participant W as Worker
    participant Rec as Recovery
    participant DB as Database
    participant M as Email / Teams
    loop every 5 minutes
        W->>Rec: unlocked accounts with LWD < today
        Rec->>DB: query
        Rec-->>W: list
        W->>M: alert HR + IT department lead (once per level)
    end
```

## 6.4 Shared progress through the Privacy Filter (UC-OFB-13)

```mermaid
sequenceDiagram
    actor L as Leaver
    participant API as HTTP API
    participant P as Offboarding Planning
    participant F as Privacy Filter
    L->>API: GET /offboarding/cases/{id}/tracker
    API->>P: read stages, tasks, messages
    P-->>F: full data
    F->>F: remove the internal channel, debts, other people’s settlement, exit interview,<br/>overdue task of another party → "Behind schedule"
    F-->>L: 200
```

## 6.5 Common Errors

| Situation | Expected result |
|---|---|
| Unauthenticated | `401` |
| Forbidden | `403`; does not depend on hidden buttons |
| Invalid input | `400` |
| Not found / outside the scope | `404` |
| Conflict (closed, returned, busy person) | `409` |
| Rule violation (notice, publishing, closing, incomplete clearance) | `422` with the BR code |
