# M2 — Offboarding: Requirements

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md) · [Business rules](../requirements/business-rules.md) · Shares the engine and the Asset ledger with [Onboarding](../onboarding/01-requirements.md)

## 1. Scope

**Start:** a contract termination event occurs (a resignation request is submitted, or HR creates the case).
**End:** the handover is done, everything is recovered, documents are returned, the settlement is transferred to Payroll, and the case is closed.

| In-scope | Out-of-scope |
|---|---|
| Resignation request and approval flow; calculation of the last working day (LWD) | Disciplinary dismissal decisions (separate process, only the result is received) |
| Offboarding case by reason for leaving | Salary and severance calculation (Payroll / C&B) |
| Work handover; asset return; access revocation | Filing social insurance records with the insurance agency |
| Debt confirmation by each department (clearance) | Automatic access revocation in IT systems (through tickets in V1) |
| Leaving document set; collection of settlement inputs | Digital signatures with legal value (Q-08) |
| Exit interview; notifications; tracking board | The assessment of "eligibility for rehire" (Q-12) |

## 2. Reasons for leaving and differences in handling

| Reason | Created by | Difference |
|---|---|---|
| Employee resigns | Employee | The notice period is checked; there is an approval and retention flow |
| Contract expires without renewal | HR | Reminder before the expiry date; no request needed |
| Probation not passed | Manager → HR | Short lead time; reduced checklist |
| Mutual agreement to terminate | HR | LWD as agreed |
| Unilateral termination by the company, downsizing | HR (with a decision) | Grounds are required; Legal takes part |
| Retirement | HR | Retirement procedures are added |
| Transfer to another legal entity in the group | HR on both sides | Offboarding at the origin + onboarding at the destination; some assets and accounts can be kept (Q-11) |
| Employee abandons the job | Manager → HR | Access is revoked immediately; the manager assigns a substitute for the handover |

## 3. Actor

| Actor | Tasks in offboarding |
|---|---|
| **Leaver** | Submits the request, hands over work, returns assets, signs the minutes, attends the exit interview |
| **Direct manager** | Approves the request, assigns the handover recipient, confirms that the handover is done |
| **Handover recipient** | Receives and confirms each item |
| **Department head / Director** | Approves by level |
| **HR / HRBP** | Coordinates, runs the exit interview, handles documents, closes the case |
| **C&B** | Attendance, unused leave, social insurance, settlement |
| **IT, Administration, Security** | Recover devices, accounts, badges, parking passes, uniforms |
| **Accounting** | Confirms advances and debts |
| **L&D** | Confirms training commitments that are still in effect |
| **AI-Agent** | Drafts, summarizes, points out what is still open. Does not approve or confirm |

## 4. Main flow

```mermaid
flowchart TD
    A["Employee submits resignation request<br/>(or HR creates the case)"] --> B["Code: calculate the notice period,<br/>earliest LWD"]
    B --> C["Manager discusses, approves"]
    C --> D["Department head / HR approve,<br/>set the LWD"]
    D --> E["Create the offboarding case<br/>from template + Asset ledger"]
    E --> F["Work handover"]
    E --> G["Asset recovery tickets"]
    E --> H["Access revocation schedule<br/>(by LWD)"]
    E --> I["Clearance: Accounting,<br/>L&D, Administration, IT"]
    E --> J["Exit interview"]
    F --> K{"LWD: conditions met?"}
    G --> K
    I --> K
    K -- "Still open" --> L["Alert HR,<br/>record open items"]
    K -- "Met" --> M["Lock accounts and badge<br/>on the LWD"]
    L --> M
    M --> N["C&B: collect settlement inputs,<br/>finalize social insurance"]
    N --> O["Documents: decision, minutes,<br/>return original documents"]
    O --> P["Close the case<br/>(within the legal deadline)"]
    C -. "Employee withdraws the request" .-> X["Cancel: withdraw all tickets,<br/>keep access unchanged"]
```

## 5. Features

| ID | Feature | Description |
|---|---|---|
| F-OFB-01 | Resignation request and approval | Form with reason and desired date; code calculates the notice period and the earliest LWD; approval flow on the ticket platform; withdrawal |
| F-OFB-02 | Offboarding case | Generated from the template for the reason for leaving; the recovery list comes from the Asset ledger |
| F-OFB-03 | Work handover | List of current work, documents, contacts, admin rights; the recipient confirms each item |
| F-OFB-04 | Asset return | One recovery ticket per asset; condition is recorded; missing or damaged items go to Accounting |
| F-OFB-05 | Access revocation | Schedule for locking accounts, email, badge, and parking pass by LWD; when the LWD changes, the schedule follows |
| F-OFB-06 | Clearance | Each department confirms "no debts remaining" or records an outstanding item |
| F-OFB-07 | Settlement inputs | Collects attendance up to the LWD, unused leave, and confirmed deductions; transfers them to C&B / Payroll |
| F-OFB-08 | Leaving document set | Termination decision/notice, handover minutes, employment confirmation; AI drafts from templates; signing and return of original documents are tracked |
| F-OFB-09 | Exit interview | Question set, records; anonymous aggregate report |
| F-OFB-10 | Notifications | Emails to the employee, the team, and stakeholders; HR presses send |
| F-OFB-11 | Tracking board | Cases by LWD, late tasks, settlement deadline |
| F-OFB-12 | AI support | Summarizes the handover; points out open tasks, assets, and access; aggregates reasons for leaving |

## 6. Use cases

| ID | Use case | Main actor | Main flow | Exceptions | AI role |
|---|---|---|---|---|---|
| UC-OFB-01 | Submit and approve a resignation request | Employee, Manager | Choose the reason and desired date → the system shows the earliest LWD by contract type → submit → Manager → Department head → HR sets the LWD | Desired date earlier than the notice period: an agreement is required and recorded · Withdrawal before the LWD: company consent is required | Summarizes for the approver: work held, assets, commitments still in effect |
| UC-OFB-02 | Create an offboarding case | HR | The request is approved or HR creates the case → choose the template by reason → the system loads the Asset ledger → HR finalizes → tickets and the recovery schedule are issued | Empty Asset ledger (employee joined before the system existed): HR and the manager declare the items | Suggests items that may be missed for the position |
| UC-OFB-03 | Work handover | Employee, Recipient, Manager | The manager assigns the recipient → the employee prepares the list → the recipient confirms each item → the manager confirms completion | No recipient yet: the manager receives temporarily · Employee does not cooperate: the manager prepares the list instead | Drafts the list from the job description; summarizes the minutes |
| UC-OFB-04 | Asset return | Employee, IT, Administration | One ticket per asset → the receiving side checks and records the condition → the Asset ledger is updated | Missing or damaged: recorded, then Accounting determines the compensation under the policy | — |
| UC-OFB-05 | Access revocation | IT, Security | The system creates a ticket with an execution time tied to the LWD → IT locks → confirms | Immediate leaving (job abandonment, dismissal): access is revoked at once · Email forwarding needed: requested by the manager, time-limited | Points out access that is not in the Asset ledger but has traces in old tickets |
| UC-OFB-06 | Clearance | Accounting, L&D, Administration, IT | Each department receives a request → confirms "none outstanding" or records an outstanding item with evidence | No answer by the deadline: escalated; **never** treated as "none outstanding" | — |
| UC-OFB-07 | Settlement and documents | C&B, HR | Code collects the inputs → C&B checks → transfer to Payroll → HR issues the documents and returns the originals | Disputed deduction: separated, does not block the undisputed part | Drafts documents; explains the figures |
| UC-OFB-08 | Exit interview | HR | Send the question set → interview → record | Employee declines: recorded, does not block | Aggregates trends by department (anonymous, with a sufficient sample) |
| UC-OFB-09 | Close the case | HR | Check the conditions → close → change the employee status | Open items remain: conditional close, with the outstanding item and the follow-up owner recorded | — |

## 7. User stories (I.N.V.E.S.T)

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-OFB-01 | As an **employee**, I want to submit a resignation request and know my earliest last working day | Given an indefinite-term contract, When I submit the request on 01/12, Then the system shows the earliest LWD based on the 45-day notice period; if I choose an earlier date, it says "an agreement with the company is required" | Pass |
| US-OFB-02 | As a **manager**, I want to see the context when I approve a resignation | Given an employee’s request, When I open it, Then I see the work in charge, assets held, remaining leave, and training commitments; with a summary labeled "AI suggestion" | Pass |
| US-OFB-03 | As **HR**, I want the offboarding case to load the recovery list automatically | Given the Asset ledger has a laptop, a badge, 3 accounts, and a parking pass, When I create the case, Then it has the 6 matching recovery tasks | Pass |
| US-OFB-04 | As a **leaver**, I want one clear list of what I must do before my last day | Given a finalized case, When I open it, Then I see my tasks (handover, return, signing), their due dates, and statuses | Pass |
| US-OFB-05 | As a **handover recipient**, I want to confirm each item | Given a list of 8 items, When I confirm 7 and return 1 with a reason, Then the handover is not complete; the manager sees the open item | Pass |
| US-OFB-06 | As an **IT staff member**, I want recovery tickets with a clear execution time | Given LWD 15/01, Then the account locking ticket is timed for the end of 15/01; when the LWD changes to 20/01, the ticket changes with it and I am notified | Pass |
| US-OFB-07 | As **HR**, I want an alert if an account is still open after the LWD | Given the LWD has passed and the account locking ticket is not done, Then HR and the IT lead are alerted at once | Pass |
| US-OFB-08 | As an **accountant**, I want to confirm the leaver’s debts | Given a clearance request, When I record "outstanding advance of 5,000,000 VND" with evidence, Then this item goes into the settlement inputs; no answer by the deadline is escalated and never becomes "none outstanding" | Pass |
| US-OFB-09 | As **C&B**, I want the settlement inputs already collected in one table | Given a case with full clearance, Then I see attendance up to the LWD, unused leave, and confirmed deductions; every figure has a source; figures are calculated by code | I: needs US-OFB-08 |
| US-OFB-10 | As **HR**, I want to track the settlement deadline | Given LWD 15/01, Then the tracking board shows the payment deadline (14 working days) and alerts when 3 days are left | Pass |
| US-OFB-11 | As **HR**, I want leaving documents drafted in advance | Given the template "Labor contract termination decision", Then the system fills in the data; HR edits and issues it; the signing status and the return date of original documents are tracked | Pass |
| US-OFB-12 | As **HR**, I want to record exit interviews and see trends | Given 20 exit interviews in one division, Then there is a summary of reasons by group; departments with fewer than 5 leavers are not shown separately | Pass |
| US-OFB-13 | As an **employee**, I want to withdraw my request if I change my mind | Given an approved request before the LWD, When I ask to withdraw and the company agrees, Then the case is canceled, the recovery tickets are closed, and access is unchanged | Pass |

## 8. Template checklist

| Code | Task | Party | Due (by LWD) | Type |
|---|---|---|---|---|
| OF-01 | Assign the handover recipient | Manager | Within 3 days of approval | BB |
| OF-02 | Prepare the handover list: current work, documents, contacts, passwords of shared systems, admin rights | Employee | LWD-10 | BB |
| OF-03 | Receive and confirm the handover | Recipient | LWD-2 | BB |
| OF-04 | Confirm that the handover is complete | Manager | LWD-1 | BB |
| OF-05 | Recover work devices | IT | LWD | BB · Ticket |
| OF-06 | Lock accounts and email, revoke licenses | IT | LWD (end of day) | BB · Ticket |
| OF-07 | Transfer ownership of documents, groups, and data stores | IT + Manager | LWD | BB · Ticket |
| OF-08 | Recover the employee badge, access card, parking pass, uniform, and locker | Administration / Security | LWD | BB · Ticket |
| OF-09 | Confirm advances and debts | Accounting | LWD-3 | BB · Ticket |
| OF-10 | Confirm training commitments and repayments (if any) | L&D | LWD-3 | BB · Ticket |
| OF-11 | Finalize attendance and unused leave | C&B | LWD+3 | BB · Ticket |
| OF-12 | Finalize and return the social insurance book, report the labor decrease | C&B | By the legal deadline | BB · Ticket |
| OF-13 | Issue the termination decision/notice and the handover minutes | HR | LWD | BB |
| OF-14 | Return original documents held by the company; issue an employment confirmation on request | HR | LWD | BB |
| OF-15 | Exit interview | HR | LWD-3 | TC |
| OF-16 | Notify the team and related partners | Manager / HR | LWD-5 | TC |
| OF-17 | Transfer the settlement inputs to Payroll | C&B | Within the legal deadline | BB |
| OF-18 | Close the case | HR | After OF-17 | BB |

## 9. Statuses

**Offboarding case:** Pending approval → Handover in progress → Awaiting settlement → Closed. Side branches: Canceled (withdrawal), Closed with open items.

## 10. Permissions

| Function | Leaver | Manager | Recipient | HR | C&B | Back-office / Accounting | AI-Agent |
|---|---|---|---|---|---|---|---|
| Submit, withdraw a request | Own | — | — | Create on behalf (with grounds) | — | — | — |
| Approve a request | — | Step | — | Step | — | — | **No** |
| View the offboarding case | Own tasks | Own employees | Handover part | All | C&B part | Own tickets | By the user’s permissions |
| Confirm the handover | Prepare | Final confirmation | Confirm items | View | — | — | Summarize |
| Confirm clearance | — | — | — | View | ✓ | ✓ | **No** |
| View settlement inputs | Own part (after finalization) | — | — | View | ✓ | — | Explain only |
| View the reason for leaving, exit interview | Own | Reason on the request | — | ✓ | — | — | Anonymous aggregate only |

Managers do **not** see the exit interview content of their own employees.
