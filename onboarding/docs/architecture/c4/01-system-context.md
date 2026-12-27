# C1 — System Context

> **Purpose:** show who uses HRM · Onboarding and what the system is responsible for, without implementation technology.

```mermaid
flowchart LR
    hr(["👤 HR Onboarding"])
    adm(["👤 HR Admin"])
    nh(["👤 New hire"])
    mg(["👤 Manager / Buddy"])
    so(["👤 IT · Administration · Security · C&B · L&D"])

    subgraph boundary[" "]
        sys["HRM · Onboarding<br/><i>[Software System]</i><br/>Plans by step, assigns work through tickets,<br/>tracks deadlines, receives and checks new hire documents"]
    end

    sso["Company SSO<br/><i>[Software System]</i>"]
    mail["Email / Teams<br/><i>[Software System]</i>"]
    ehire["eHiring<br/><i>[Software System]</i>"]
    ai["OCR / AI service<br/><i>[Software System]</i>"]
    lms["LMS / Training Course Studio<br/><i>[Software System]</i>"]

    hr -- "plans and publishes processes, assigns, tracks" --> sys
    adm -- "checks documents, verifies originals" --> sys
    nh -- "sees tasks, submits documents, confirms" --> sys
    mg -- "integration plan, marks as done" --> sys
    so -- "receives tickets, marks as done, records asset codes" --> sys
    sys -- "authenticates employees" --> sso
    sys -- "sends letters and notifications (when a person clicks send)" --> mail
    ehire -. "offer data (file in V1)" .-> sys
    sys -- "masked document photos, text to draft" --> ai
    sys -. "list of sessions, quizzes (after V1)" .-> lms

    style sys fill:#1168bd,color:#fff
    style sso fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style ehire fill:#999,color:#fff
    style ai fill:#999,color:#fff
    style lms fill:#999,color:#fff
```

## System Boundary

HRM · Onboarding is responsible for onboarding processes (steps, parties in charge, expected results, deadlines, and time status), new hire cases, documents and confirmed OCR results, execution tickets (through the M3 ticket platform in the same HRM system), the Asset ledger, and the audit log.

Outside V1 scope: recruitment and offers, automatic access provisioning in IT systems, asset warehouse management, reading Outlook/Teams calendars, legal digital signatures, course content, probation review.

## Users and Primary Permissions

| Person | Primary permissions |
|---|---|
| HR Onboarding | Every action on processes, tickets, and letters; reopens results; closes cases |
| HR Admin | Confirms identity fields, accepts documents, verifies originals |
| New hire | Own data on the portal; confirms items assigned to the new hire |
| Manager / Buddy | New hires of the team / the accompanied person; integration plan; assigned results |
| Support staff / lead | Own tickets / tickets of the department; assigned results; no access to personal documents |

**Next:** [C2 — Container](02-container.md).

**Sources of truth:** `docs/01-scope.md`, `docs/03-use-cases.md`.
