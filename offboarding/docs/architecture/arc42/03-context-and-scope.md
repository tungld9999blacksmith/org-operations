# 3. Context and Scope

## 3.1 Business context — C4 Level 1

```mermaid
flowchart LR
    hr(["HR / HRBP"])
    lv(["Leaver"])
    mg(["Manager / Approver"])
    rc(["Recipient"])
    bo(["Back-office, C&B"])
    sys["HRM · Offboarding<br/><i>[Software System]</i>"]
    payroll["Payroll<br/><i>[External]</i>"]
    mail["Email / Teams<br/><i>[External]</i>"]
    sso["SSO<br/><i>[External]</i>"]
    hr --> sys
    lv --> sys
    mg --> sys
    rc --> sys
    bo --> sys
    sys -.-> payroll
    sys -.-> mail
    sys -.-> sso
    style sys fill:#1168bd,color:#fff
    style payroll fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style sso fill:#999,color:#fff
```

Details: [C1 — System Context](../c4/01-system-context.md).

## 3.2 Business Scope

| Inside HRM · Offboarding | Outside V1 scope |
|---|---|
| Resignation request, LWD, approval, withdrawal | Disciplinary dismissal (only the result is received) |
| LWD-based case, steps, tickets, expected results | Payroll and severance calculation |
| Confirmed handover | Project content (if D-OFB-04 is confirmed) |
| Recovery by asset ledger, account locking schedule | Automatic locking in IT systems |
| Clearance, settlement input, documents | Filing social insurance with the insurance agency |
| Anonymous exit interview | Evaluation of "eligible for rehire" (Q-12) |

## 3.3 Business interfaces

| Actor | Input | Output |
|---|---|---|
| Leaver | Request, handover list, exit interview | Earliest LWD, tasks, documents, own settlement |
| Manager / Approver | Approval decision, recipient, completion confirmation | Request context, handover status |
| Recipient | Confirm / question / return | Items, transfer sessions |
| Back-office | Asset condition, account locking, clearance | Tickets with times based on the LWD |
| C&B | Checks and sends the settlement input | Prepared sheet with sources |
| Payroll | — | Settlement input file (V1) |

## 3.4 Technical context

As in Onboarding: HTTPS REST/JSON, OIDC, TLS to the database, short-lived signed URLs to object storage, SMTP/Graph for notifications. In addition: settlement file export to Payroll (SFTP or shared folder — OPEN).

## 3.5 Status boundary

Only a static HTML prototype exists. The Payroll, SSO, and email integrations are target designs.
