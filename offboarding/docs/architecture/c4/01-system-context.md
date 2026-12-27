# C1 — System Context

> **Purpose:** show who uses HRM · Offboarding and what the system is responsible for, without implementation technology.

```mermaid
flowchart LR
    hr(["👤 HR / HRBP"])
    lv(["👤 Leaver"])
    mg(["👤 Manager / Approver"])
    rc(["👤 Handover recipient"])
    bo(["👤 C&B · IT · Administration · Security · Accounting · L&D"])

    subgraph boundary[" "]
        sys["HRM · Offboarding<br/><i>[Software System]</i><br/>Resignation, LWD, step plan, handover,<br/>recovery, clearance, settlement input, case closing"]
    end

    sso["Company SSO<br/><i>[Software System]</i>"]
    mail["Email / Teams<br/><i>[Software System]</i>"]
    payroll["Payroll<br/><i>[Software System]</i>"]
    ai["AI services<br/><i>[Software System]</i>"]
    proj["Project systems (Jira, Confluence…)<br/><i>[Software System]</i>"]

    hr -- "creates cases, coordinates, closes" --> sys
    lv -- "submits the request, hands over, returns assets" --> sys
    mg -- "approves, assigns the recipient, confirms" --> sys
    rc -- "confirms items" --> sys
    bo -- "recovery, locking, clearance, settlement" --> sys
    sys -- "authentication" --> sso
    sys -- "notifications (when someone selects send), reminders" --> mail
    sys -- "settlement input (file in V1; API waits for D-OFB-05)" --> payroll
    sys -- "masked text" --> ai
    rc -. "verify handover content (D-OFB-04)" .-> proj

    style sys fill:#1168bd,color:#fff
    style sso fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style payroll fill:#999,color:#fff
    style ai fill:#999,color:#fff
    style proj fill:#999,color:#fff
```

## System Boundary

HRM · Offboarding is responsible for resignation requests and the LWD, offboarding cases (steps, people in charge, expected results, due dates, time statuses), confirmed handover, asset recovery (updates the asset ledger shared with Onboarding), the account locking schedule, clearance, settlement input, documents, exit interview, and audit.

Outside V1 scope: payroll, social insurance filing, disciplinary dismissal, automatic account locking in IT systems, digital signatures; project handover content if D-OFB-04 is confirmed.

## Users and Primary Permissions

| Person | Primary permissions |
|---|---|
| HR / HRBP | Every operation on cases; exit interview; documents; closing |
| Leaver | Own request, handover, tasks, documents, settlement |
| Manager / Approver | Approves by step; assigns the recipient; confirms that the handover is complete |
| Handover recipient | Items assigned to them |
| Back-office, C&B | Own tickets / department tickets; clearance; settlement input (C&B) |

**Next:** [C2 — Container](02-container.md).

**Sources of truth:** `docs/01-scope.md`, `docs/03-use-cases.md`.
