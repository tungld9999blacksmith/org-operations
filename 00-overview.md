# Overview — HR management business group

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](README.md)

## 1. Requirement sources

| Source | Content used for this group |
|---|---|
| Mindmap "AI in HR" | **Procedures** branch (Data entry and extraction; Comparison and verification), **Management** branch (no children yet), loose ideas **Onboarding**, **Back office** |
| Meeting minutes 15/11/2026 | Section 5 (document OCR), section 6 (Onboarding pushed to the back office), section 2 (drop the assistant chat, create tickets with a form) |
| Ticket spec v2.0 | Approval platform, principles AI-1…AI-5, permissions |
| UC-08 Inspection | Handling process violations, adjustment slips |
| Tùng’s notes (17/11) | Details of multi-party Onboarding, OCR + AI check of paper documents, Offboarding tasks |

This group fills the empty **Management** branch of the mindmap and puts the two loose ideas **Onboarding** and **Back office** in the right place.

## 2. Four modules and how they connect

```mermaid
flowchart LR
    TD["Recruitment<br/>(outside the group)"] -- "Candidate accepts the offer" --> ONB
    subgraph CUM["HR management business group"]
        ONB["M1 Onboarding"]
        OFB["M2 Offboarding"]
        TK["M3 Ticket handling<br/>(approval platform + back-office work)"]
        TT["M4 Inspection<br/>(violations, attendance explanations)"]
    end
    ONB -- "Create tickets for equipment,<br/>accounts, cards, uniforms" --> TK
    OFB -- "Create recovery tickets,<br/>debt confirmation" --> TK
    ONB -- "Asset ledger, granted access" --> OFB
    TK -- "Overdue tickets, process violations" --> TT
    ONB -. "Reports" .-> TT
    OFB -. "Reports" .-> TT
    ONB -- "Employee file" --> HS["Personnel file"]
    OFB -- "Settlement input" --> PAY["Payroll (outside the group)"]
    ONB -- "Induction course, tests" --> LMS["LMS (outside the group)"]
```

| Link | Business meaning |
|---|---|
| Onboarding → Ticket | HR does not issue equipment or accounts itself. Each back-office task is a ticket with an assignee, a due date and a status |
| Onboarding → Offboarding | Everything issued on the way in (assets, accounts, cards, parking passes) is the list to recover on the way out. The two modules share the **Asset ledger** |
| Ticket → Inspection | Stuck tickets and process violations are input for Inspection (as in UC-08) |
| On/Offboarding → Inspection | Employees can report: late contract signing, late settlement, original documents being withheld |

## 3. Shared model for Onboarding and Offboarding

The two modules have the same frame and differ only in content:

| Concept | Explanation | Onboarding | Offboarding |
|---|---|---|---|
| **Case** | One entry or exit of one employee | Onboarding case | Offboarding case |
| **Template** | A standard set of tasks by position, department, location and contract type | Onboarding template | Offboarding template by reason for leaving |
| **Task** | One piece of work with an owner, a due date and proof of completion | Send the welcome email, submit the citizen ID… | Hand over work, return the laptop… |
| **Execution ticket** | A task assigned to the back office, running on the ticket platform | Issue a laptop, create an account | Recover the laptop, lock the account |
| **Milestone** | A control point | D-7, D-1, D0, D+7, D+30, end of probation | Request approval date, last working day (LWD), LWD+14 working days |
| **Asset ledger** | The list of an employee’s assets and access rights | Recorded when issued | Compared when recovered |

Design one engine "Case – Template – Task" for both modules. Do not build two separate systems.

## 4. Role of AI in the group

Applies the AI-1…AI-5 principles of the ticket spec and the decision from the 15/11 meeting (**no chat assistant**, actions done through forms).

| Task | AI does | Code does | Human does |
|---|---|---|---|
| Documents | OCR, document classification, field value suggestions, pointing out mismatches | Rule-based matching, completeness calculation, due date checks | HR confirms each low-confidence field; decides validity |
| Checklist | Suggest additional tasks by position | Generate the checklist from the template, calculate due dates, remind, escalate | HR edits and finalizes the checklist |
| Emails, notices, documents | Draft | Fill data into the template | HR edits and presses send |
| Handover | Summarize the minutes, point out open work, assets and access | Compare with the Asset ledger | The manager and the recipient confirm |
| Settlement | Explain the figures | Calculate attendance and unused leave | C&B confirms |

AI does **not**: send emails for HR, mark documents as valid, approve tickets, conclude that a document is forged, or decide to let someone go or keep them.

## 5. Points to note now

1. **Online background checks** (meeting 15/11, section 6) are not in V1, pending Legal’s opinion. See [open-questions.md](open-questions.md) Q-05.
2. **Personal data**: from 01/01/2026 the Luật Bảo vệ dữ liệu cá nhân số 91/2025/QH15 (Personal Data Protection Law) and Nghị định 356/2025/NĐ-CP (Decree 356/2025) apply, not only Nghị định 13/2023 (Decree 13/2023) as the meeting minutes say. Citizen ID photos, personal background statements and health certificates must be reviewed by Legal under the new law.
3. **Creating tickets by chat** was dropped at the meeting, but ticket spec v2.0 still has US-04 (AI creates a request from a sentence). This needs a decision, see [ticket/README.md](ticket/README.md).
4. Every legal basis in this document set was compiled by the BA and **needs confirmation from Legal** before it is final.
