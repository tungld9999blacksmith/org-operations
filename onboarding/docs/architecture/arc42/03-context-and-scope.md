# 3. Context and Scope

## 3.1 Business context — C4 Level 1

```mermaid
flowchart LR
    hr(["HR Onboarding / HR Admin"])
    nh(["New hire"])
    mg(["Manager / Buddy"])
    so(["Support staff / lead"])
    sys["HRM · Onboarding<br/><i>[Software System]</i>"]
    sso["SSO<br/><i>[External]</i>"]
    mail["Email / Teams<br/><i>[External]</i>"]
    ehire["eHiring<br/><i>[External]</i>"]
    ai["OCR / AI<br/><i>[External]</i>"]
    hr --> sys
    nh --> sys
    mg --> sys
    so --> sys
    sys -.-> sso
    sys -.-> mail
    ehire -.-> sys
    sys -.-> ai
    style sys fill:#1168bd,color:#fff
    style sso fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style ehire fill:#999,color:#fff
    style ai fill:#999,color:#fff
```

Details: [C1 — System Context](../c4/01-system-context.md).

## 3.2 Business Scope

| Inside HRM · Onboarding | Outside V1 scope |
|---|---|
| Templates, processes, steps, values per person, preparation checklist | Offer, recruitment |
| Assignment, execution tickets, expected results, Asset ledger | Asset warehouse, automatic IT access provisioning |
| Deadlines, time status, reminders, escalation | Reading Outlook/Teams calendars |
| New hire portal, documents, OCR, verification | Background checks, digital signature |
| Letters (a person clicks send), shared tracking | Course content, probation review |

## 3.3 Business interfaces

| Actor | Input | Output |
|---|---|---|
| HR Onboarding | Processes, steps, assignment, tickets, letters | Tracking board, time status, exported documents |
| HR Admin | Confirmed fields, acceptance, verification | Accepted case, original and final OCR values |
| New hire | Data consent, documents, confirmations | Tasks, schedule, day-one information |
| Support staff / lead | Accept/decline, assign, done, asset code | Ticket with description, table per person, deadline |
| eHiring (V1: file) | Offer data | — |
| Email / Teams | — | Letters, notifications, reminders |

## 3.4 Technical context

Browser ↔ Backend API: HTTPS, REST/JSON, OIDC token from the SSO (employees) or a temporary account (new hires). Backend ↔ Database: TLS connection in the internal network. Backend ↔ File Storage: HTTPS, short-lived signed URLs. Backend/Worker ↔ Email/Teams: SMTP or Microsoft Graph. Backend ↔ OCR/AI: HTTPS through the AI Gateway after data is masked. eHiring: file import in V1, API connection point later (NFR-INT-01).

## 3.5 Status boundary

Only a static HTML prototype exists. All integrations, authentication, and storage are target design.
