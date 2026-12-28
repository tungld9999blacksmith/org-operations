# Microsoft Teams channel for tickets: create, approve, execute

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to Ticket handling](README.md) · [← Back to README](../README.md)

This document adds a **Teams channel** to the ticket platform. It does not change the business rules in [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md): ticket types, business rules, approval flows and permissions stay the same. Teams is only **another place to act**, with the same backend, rules and audit log as the web.

Identifiers use the prefix `TEAMS` so that they do not clash with `UC-01…`, `US-01…`, `BR-01…` of the ticket spec.

## 1. Context and points to settle first

| Source | Content | Effect on Teams |
|---|---|---|
| Meeting 15/11, section 2 | Drop the assistant chat; "ticket creation by chat" is replaced by forms | No free-conversation bot. Creating a ticket in Teams must use a **form** (Adaptive Card or tab) |
| BR-COM-04 | No assistant chat. Every action goes through forms and business screens | The wording needs a fix: "form" includes forms in Teams. See Q-21 |
| Brainstorm v1, UC-14, NFR-05 | Quick approval on a phone or from email, because managers are often away from a computer | Teams is the direct answer to UC-14 |
| Brainstorm v1, UC-22, BR-T16 | HR creates a ticket on behalf of an employee; the employee confirms within 3 working days | Employees with Teams confirm there instead of by OTP |
| Brainstorm v1, BR-T15 | Sensitive tickets are not approved through an email link; sign-in and re-authentication are required | Applies to Teams cards too |
| ticket/README.md, T-01 | Back-office execution ticket: Accept → In progress → Completed / Returned | Back-office accepts and closes the work in Teams |

**Proposed reading:** Teams is a **channel for forms and notifications**, not an AI chat. There is no free-text box for creating tickets. AI appears only as on the web: suggestions in the form and summaries for approvers, labeled "AI suggestion".

## 2. Scope

| | In-scope V1 | Out-of-scope V1 |
|---|---|---|
| **Create tickets** | Leave (4 types), overtime requests and attendance explanations with a card form. Recruitment requests open a web tab embedded in Teams (long form with a JD) | Creating tickets from free text; creating tickets in a group chat or channel |
| **Create on behalf** | HR creates on behalf on the web or in the tab; the employee confirms in Teams | Team leaders creating on behalf (later, by configuration) |
| **Approve** | Manager, Department lead, Director, HR, C&B, Finance: Approve / Reject / Request more information on a personal card | Bulk approval on cards (see Q-24); partial approval, inviting comments (done on the web) |
| **Prior consent** | Employees agree to overtime requested by the manager for the team (US-07) | Colleagues agreeing to swap shifts |
| **Execute** | Back office: Accept, Complete (enter the required result), Return | Reassigning work between people in the queue |
| **Notifications** | New tickets, step changes, results, 24-hour reminder, 48-hour escalation, cards that update their status | Notifications to a department channel |
| **Users** | Employees with a Microsoft 365 / Entra ID account | Guest accounts, people without a Teams license (HR creates on their behalf) |

## 3. Actor

| Actor | Type | What they do in Teams |
|---|---|---|
| Employee | Primary | Create, follow, cancel and add to tickets; consent to overtime; confirm tickets HR created on their behalf |
| Approver (Manager, Department lead, Director, HR, C&B, Finance) | Primary | Approve, reject or request more information on tickets waiting for them |
| HR | Primary | Create tickets on behalf of employees; approve the HR step |
| Back office (IT, Administration, C&B, Accounting) | Primary | Accept and complete execution tickets |
| Microsoft 365 IT Admin | Supporting | Approve the app, install it for users, grant Graph permissions |
| HRM Teams Bot | System | Sends cards, receives actions, updates cards |
| Scheduler | System | 24-hour reminder, 48-hour escalation |
| AI Agent | Supporting | Suggestions in the form, summaries for approvers (AI-1…AI-5) |

## 4. Feature

| ID | Feature | Description |
|---|---|---|
| F-TEAMS-01 | HRM app in Teams | A personal bot (1:1 chat) and a personal tab embedding the HRM web, with single sign-on (SSO) |
| F-TEAMS-02 | Identity linking | Maps Entra ID accounts ↔ HRM employee IDs; no match means no actions |
| F-TEAMS-03 | Ticket creation card | A form on a card for leave, overtime and attendance explanations; shows days deducted, balance and expected approver before submitting |
| F-TEAMS-04 | Approval card | The card only shows buttons to the person at the current step; others see a read-only version |
| F-TEAMS-05 | Consent card | The employee agrees or does not agree to work overtime |
| F-TEAMS-06 | On-behalf confirmation card | The employee confirms a ticket HR created on their behalf |
| F-TEAMS-07 | Back-office work card | Accept, Complete (result required), Return (reason required) |
| F-TEAMS-08 | Status sync | When a ticket is handled on the web, the Teams card updates, and vice versa |
| F-TEAMS-09 | Reminders in Teams | Reminders and escalation follow the ticket platform’s SLA |
| F-TEAMS-10 | Notification settings | Users choose Teams, email or both (in-app is always on) |

## 5. Use case

### 5.1 Diagram

```mermaid
flowchart LR
    NV["Employee"]
    ND["Approver<br/>(Manager, Department lead, Director, HR, C&B, Finance)"]
    HR["HR"]
    BO["Back-office"]
    ADM["IT Admin M365"]
    SCH["Scheduler"]
    AI["AI-Agent"]

    subgraph TEAMS["HRM Ticket Teams channel"]
        U1(["UC-TEAMS-01 Install the app, link the account"])
        U2(["UC-TEAMS-02 Create a ticket in Teams"])
        U3(["UC-TEAMS-03 Confirm a ticket HR created on your behalf"])
        U4(["UC-TEAMS-04 Approve a ticket in Teams"])
        U5(["UC-TEAMS-05 Consent to overtime in Teams"])
        U6(["UC-TEAMS-06 Accept and complete back-office work"])
        U7(["UC-TEAMS-07 Remind and escalate through Teams"])
    end

    ADM --- U1
    NV --- U2
    NV --- U3
    HR --- U3
    ND --- U4
    HR --- U4
    NV --- U5
    BO --- U6
    SCH --- U7
    U2 -.- AI
    U4 -.- AI
```

### 5.2 Specification

| UC | Main actor | Main flow (summary) | Exceptions | AI role |
|---|---|---|---|---|
| **UC-TEAMS-01 Install the app, link the account** | IT Admin | Approve the app in the organization’s app store → install it for user groups → on first open, the system maps the Entra ID to an employee ID | No matching employee: shows "Your account is not linked to an employee file, contact HR" and blocks actions · The employee blocks the bot: only email and in-app notifications are received | — |
| **UC-TEAMS-02 Create a ticket in Teams** | Employee | Open the chat with the bot → choose "Create ticket" → choose a type → fill in the card → the system checks the rules and shows days/hours deducted, balance and expected approver → Submit → the card changes to "Pending approval" | Violates BR-02, 03, 05 or overlapping dates: the card shows the error at the field and does not submit · Types that need a long form (recruitment) or several attachments: open the web tab · Attendance period closed (BR-07): cannot submit | Suggests a suitable leave type, warns when close to the overtime cap; labeled "AI suggestion", with Apply / Dismiss buttons |
| **UC-TEAMS-03 Confirm a ticket HR created on your behalf** | Employee, HR | HR creates it on the web → the employee receives the card "HR created this on your behalf" → Confirm or Not correct → the ticket enters the approval flow | Not confirmed within 3 working days: cancelled automatically, HR is notified (BR-T16) · Employee without Teams: use OTP | — |
| **UC-TEAMS-04 Approve a ticket in Teams** | Person at the current step | Receive the card → read the summary and context (team leave schedule, monthly/yearly overtime, headcount plan) → Approve / Reject (reason) / Request more information (content) → the system checks again and moves the step → the card updates for everyone involved | Ticket already handled on the web or cancelled: the card shows "Already handled by … at …"and does nothing · Approval would exceed the overtime cap: blocked · Sensitive ticket: the button "Open to approve" replaces the Approve button (BR-TEAMS-04) | Summarizes the ticket and context; flags anomalies. No button that approves on someone’s behalf |
| **UC-TEAMS-05 Consent to overtime in Teams** | Employee | The manager requests overtime for the team → each person receives a card → Agree or Do not agree → tickets of those who agree go to the Manager approval step | No reply before the overtime starts: the ticket is cancelled · People over the cap: receive no card, the manager sees why they were excluded | — |
| **UC-TEAMS-06 Accept and complete back-office work** | Back office | The department queue receives a new work card → one person presses Accept → the card for others changes to "Already accepted" → Complete (enter the required result) or Return (reason) | Two people press Accept at the same time: the first one gets it · Scheduled work (T-05): the Complete button only opens at the scheduled time | — |
| **UC-TEAMS-07 Remind and escalate through Teams** | Scheduler | Over 24 hours: send a reminder in the approver’s chat · Over 48 hours: escalate, send a new card to the next level, the old card becomes read-only | The approver has an active delegation: the card goes to the delegate | — |

### 5.3 Creating and approving a leave ticket in Teams

```mermaid
sequenceDiagram
    actor NV as Employee
    participant BOT as HRM Teams Bot
    participant SYS as HRM Backend
    actor QL as Manager
    actor HR as HR

    NV->>BOT: Create ticket → Annual leave
    BOT->>SYS: Get balance, calendar, approver (NV’s permissions)
    SYS-->>BOT: 5 days left; approver: QL
    BOT-->>NV: Card form (with AI suggestions if any)
    NV->>BOT: Fill in dates, press Submit
    BOT->>SYS: Create ticket (channel = Teams)
    SYS->>SYS: Check BR-02/03, write audit log
    SYS-->>BOT: Ticket #L-1024 Pending approval
    BOT-->>NV: Card updated: Pending approval, holder: QL
    SYS->>BOT: Send the approval card to QL
    BOT-->>QL: Approval card + AI summary
    QL->>BOT: Approve
    BOT->>SYS: Approve #L-1024 (check status, permission, rules again)
    alt Maternity / unpaid > 14 days
        SYS->>BOT: Approval card for HR
        BOT-->>HR: The card only has the button "Open to approve" (sensitive)
        HR->>SYS: Approve in the web tab, re-authenticate
    end
    SYS-->>BOT: Approved
    BOT-->>NV: Card updated: Approved, balance deducted
    BOT-->>QL: QL’s card becomes read-only
```

### 5.4 Approval card states

```mermaid
stateDiagram-v2
    [*] --> WithButtons: Sent to the person at the current step
    WithButtons --> Handled: Press Approve / Reject / Request more information
    WithButtons --> ReadOnly: Ticket handled on the web or another channel
    WithButtons --> ReadOnly: 48-hour escalation to the next level
    WithButtons --> ReadOnly: The sender cancels the ticket
    Handled --> [*]
    ReadOnly --> [*]
```

`WithButtons` = the card has action buttons · `Handled` = shows what this person just did · `ReadOnly` = only shows the current status and holder.

## 6. User story (I.N.V.E.S.T)

### Epic TEAMS-A — Teams channel foundation

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-01 | As an **IT admin**, I want to install the HRM app for all employees once, so they do not have to find and install it themselves | Given the app is approved in the organisation's app catalogue, When I select the "Whole company" group, Then the app is installed for everyone in the group and the bot sends a greeting. People who blocked the bot are not reinstalled | Pass |
| US-TEAMS-02 | As an **employee**, I want to open the HRM app in Teams without signing in again | Given I am signed in to Teams, When I open the tab or chat with the bot, Then I see my own data. Given the Teams account does not match an HR record, Then I see "This account is not linked to an HR record, contact HR" and cannot act | Pass |
| US-TEAMS-03 | As an **employee**, I want to choose notifications via Teams, email or both, so I am not disturbed twice | Given I choose "Teams only", Then I receive no email for ticket events, except that the system sends email instead if Teams delivery fails | Pass |

### Epic TEAMS-B — Create tickets in Teams

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-04 | As an **employee**, I want to create a leave request in Teams so I do not need to open the web | Given I have 5 leave days, When I pick Friday → Monday on the card, Then the card shows "2 days, 3 left" and the expected approver before I click Submit. Given 1 day left, When I request 2 days, Then the card shows an error at the date field and does not submit. The rules are identical to the web (US-01…03) | I: needs US-01…03 |
| US-TEAMS-05 | As an **employee**, I want to register overtime in Teams and see the hours I still may work | Given I have 38 OT hours this month, When I register 3 hours, Then the card reports "2 hours left this month" and does not submit. The "I agree to work overtime" box is required | I: needs US-06 |
| US-TEAMS-06 | As an **employee**, I want to explain a missing timesheet day from a reminder card in Teams | Given 05/11 only has a check-in time, Then I receive a reminder card with a draft explanation labelled "AI suggestion"; I edit it and click Submit. Given the October pay period is locked, Then the card is read-only (BR-07) | I: needs US-09 |
| US-TEAMS-07 | As an **employee**, I want to track and cancel my tickets in Teams | Given a ticket is Pending approval, When I click Cancel and confirm, Then the ticket becomes Cancelled, the held balance is restored, and the approver's card becomes read-only | Pass |
| US-TEAMS-08 | As a **department head**, I want to start a recruitment request from Teams | When choosing "Recruitment request", Then Teams opens the web tab with the UC-04 form (JD, headcount plan, budget), without a card | I: needs US-11 |

### Epic TEAMS-C — Approve and execute in Teams

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-09 | As a **manager**, I want to approve leave requests directly in Teams with the team's leave calendar, so I do not need to open the web | Given a request awaits my approval, Then the card shows the submitter, dates, number of days, how many team members remain and a one-line "AI suggestion" summary. When I click Approve, Then the ticket moves to the next step within ≤ 3 seconds and the submitter's card updates. When I click Reject with an empty reason, Then submission is blocked | I: needs US-05 |
| US-TEAMS-10 | As an **approver**, I do not want to approve a ticket by mistake when it was already handled elsewhere | Given I approved the ticket on the web, When I click Approve on the old card, Then the card shows "Approved by you at 09:12, 18/11/2026 on Web" and no further action is recorded | Pass |
| US-TEAMS-11 | As **HR**, I want sensitive tickets not to be approvable directly on the card, so medical documents are not exposed in Teams | Given a maternity ticket with medical documents, Then the card shows only the ticket type, submitter, date range and an "Open to approve" button. When clicked, Then the web tab opens and requires re-authentication before documents are viewed (BR-T15) | Pass |
| US-TEAMS-12 | As **Finance / Director**, I want to approve recruitment requests in Teams with a three-line summary | Given a request outside headcount reaches the Finance step, Then the card shows the reason, the headcount variance, estimated cost (figure computed by code) and a warning if it duplicates an open request | I: needs US-13, 14 |
| US-TEAMS-13 | As an **employee**, I want to accept or decline overtime that my manager registered for me, directly in Teams | Given a manager registers OT for 5 people, Then each receives a card. When I click Decline, Then my ticket is cancelled and the manager is notified. No response before the OT start time cancels the ticket | I: needs US-07 |
| US-TEAMS-14 | As an **employee**, I want to confirm a ticket HR created on my behalf in Teams instead of receiving an OTP | Given HR creates a leave request for me, Then I receive the card "HR created this for you". When I confirm, Then the request enters the approval flow, and history records "Created by HR, confirmed by employee in Teams". After 3 working days it is cancelled automatically (BR-T16) | Pass |
| US-TEAMS-15 | As an **IT staff member**, I want to accept and close account-provisioning work in Teams | Given a new execution ticket enters the IT queue, Then everyone in the queue receives the card. When I click Accept, Then others' cards show "Accepted by …". When I click Complete with the account name empty, Then submission is blocked (T-04) | I: needs T-01 |
| US-TEAMS-16 | As an **approver**, I want a Teams reminder when a ticket is about to become overdue | Given the ticket has waited for me 24 working hours, Then I receive a reminder with the card. Given 48 hours, Then the ticket moves to my manager, my card becomes read-only and shows "Escalated to manager due to overdue" | Pass |

## 7. Business rule

| ID | Rule | Reason |
|---|---|---|
| BR-TEAMS-01 | Teams is only a channel. The HRM backend does every rule check, day/hour calculation and approver lookup. Cards calculate nothing | AI-2; one source of truth |
| BR-TEAMS-02 | Every card action is checked again when pressed: ticket status, permission at the current step, rules (for example the overtime cap). Old cards cannot be used to act | Prevents duplicate approval and approval in the wrong status |
| BR-TEAMS-03 | Action buttons are shown only to the person at the current step (or their delegate). Others see a read-only card | BR-01; least privilege |
| BR-TEAMS-04 | Sensitive tickets (maternity and leave with medical documents, discipline, salary) are not approved on a card; the card only has the button "Open to approve", which opens the web tab and asks for re-authentication | BR-T15; AI-5 |
| BR-TEAMS-05 | Cards and messages contain no medical data, salary or identity numbers. AI summaries on cards use masked data | AI-5; NFR-PDP-04 |
| BR-TEAMS-06 | The bot only works in 1:1 (personal) chats. Approval cards and ticket content are never sent to a group chat or channel | Privacy |
| BR-TEAMS-07 | Reject requires a reason; Request more information requires stating what is missing | UC-05 |
| BR-TEAMS-08 | The audit log also records the action channel (Web / Teams / Email) and the Teams message ID | FR-COM-07; Inspection |
| BR-TEAMS-09 | When sending through Teams fails (bot blocked, app not installed, Teams error), email and in-app are used instead. No ticket relies on Teams alone to notify the approver | No ticket stuck for more than 48 hours |
| BR-TEAMS-10 | Tickets are not created from free text in Teams. Every ticket is created with a form (card or tab) | Meeting 15/11 section 2; BR-COM-04 |
| BR-TEAMS-11 | A Teams account must map to exactly one active employee file. Employees who have left lose the right to act in Teams as soon as their account is locked | Security; offboarding |

## 8. Additional permissions

No new permissions. Teams inherits the permission table in section 5 of the ticket spec.

| Function in Teams | Who | Scope |
|---|---|---|
| Create, cancel, track tickets | All linked employees | Own |
| See approval buttons on the card | Person at the current step, delegate | Step |
| View read-only card | Submitter, approvers of previous steps | Own / Step already passed |
| Accept back-office work | Members of the department queue | Their own queue |
| Install the app, grant Graph permissions | M365 IT Admin | Cannot see ticket content |
| Bot | No permissions of its own; every action runs with the identity of the person who pressed | AI-3, NFR-AI-06 |

## 9. Additional non-functional requirements

| ID | Requirement |
|---|---|
| NFR-TEAMS-01 | Pressing a button on a card gets a response in ≤ 3 seconds (proposed); beyond that the card shows "In progress" and then updates itself |
| NFR-TEAMS-02 | Cards update the status for everyone involved within ≤ 10 seconds after the ticket changes status in any channel (proposed) |
| NFR-TEAMS-03 | Cards display correctly in Teams desktop, web and mobile; English interface, dates `dd/mm/yyyy`, 24-hour time |
| NFR-TEAMS-04 | Statuses on cards use the exact names and colors of CLAUDE.md section 3, always with text |
| NFR-TEAMS-05 | The bot’s tokens and secrets are kept in the secret store; card content is not written to application logs |

## 10. Technical notes (for the engineering team to verify)

| Topic | Note |
|---|---|
| Cards with buttons by viewer | Teams supports Universal Actions: use `Action.Execute` and the property `refresh.userIds` so that each person sees their own version of the card (the approver sees buttons, others read-only). Limit: at most 60 people see their own version of one card — enough for 1:1 cards |
| Updating the card when the status changes | The bot edits the message it sent so that everyone sees the new status; this is the standard mechanism of the template "up-to-date cards" |
| Proactive messages | The bot can only send when the app is installed for the user. Bulk installation through Microsoft Graph needs the app in the organization’s app store and the permission `TeamsAppInstallation.ReadWriteSelfForUser.All` |
| Activity feed | Graph activity feed notifications are text only, without cards; use them as secondary notifications, not instead of approval cards |
| Current codebase | `HRM.Api` already references the library `Microsoft.Graph`; a Bot (Teams SDK / Bot Framework) and an app manifest must be added |
| Built-in Microsoft Approvals | Not recommended: approval flows, rules and DoA live in HRM; Approvals does not know BR-01…08 (see Q-26) |

Sources: Microsoft Learn — [Up to date cards](https://learn.microsoft.com/en-us/microsoftteams/platform/task-modules-and-cards/cards/universal-actions-for-adaptive-cards/up-to-date-views), [User specific views](https://learn.microsoft.com/microsoftteams/platform/task-modules-and-cards/cards/universal-actions-for-adaptive-cards/user-specific-views), [Proactive installation](https://learn.microsoft.com/en-us/microsoftteams/platform/graph-api/proactive-bots-and-messages/graph-proactive-bots-and-messages), [Send proactive messages](https://learn.microsoft.com/en-ie/MicrosoftTeams/platform/bots/how-to/conversations/send-proactive-messages).

## 11. Existing documents to update

| Document | Section | What to change |
|---|---|---|
| [requirements/business-rules.md](../requirements/business-rules.md) | BR-COM-04 | "No chat assistant. Every action goes through forms and business screens, **on the web or in Teams**" (after Q-21 was settled) |
| [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) | Context diagram in section 1 | Add "Microsoft Teams" next to "Email / Notifications" |
| [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) | US-04 | Free-text messages in Teams are not used (BR-TEAMS-10); still waiting on Q-10 |
| [requirements/non-functional-requirements.md](../requirements/non-functional-requirements.md) | NFR-INT-02 | Add Teams to the shared notification service |
| [open-questions.md](../open-questions.md) | — | Q-21…Q-26 added |
