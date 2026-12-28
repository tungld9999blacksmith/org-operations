# Actors, roles, use cases

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY

Product name: **HRM · Offboarding**.

## Actors / roles

| Role | Display name in UI | Note |
|---|---|---|
| `OFB_HR` | HR / HRBP | Create, publish, coordinate, exit interview, documents, close cases |
| `LEAVER` | Leaver | Only their own data; the account is locked at the end of the LWD, afterwards access by email / temporary account (OPEN) |
| `LINE_MANAGER` | Direct manager | Approves the request at step 1, assigns the recipient, confirms that the handover is complete |
| `APPROVER` | Department head / Director | Approves requests by level |
| `HANDOVER_RECEIVER` | Handover recipient | Only the handover items assigned to them |
| `CB_STAFF` | C&B | Attendance, leave, social insurance, settlement input, termination decision |
| `SUPPORT_STAFF` | IT · Administration · Security · Accounting · L&D | Recovery tickets, account locking, clearance |
| `SUPPORT_LEAD` | Department lead | Assigns tickets sent to the department |
| AI-Agent | "AI suggestion" | Not a role; runs with the permissions of the current user |

## Role × feature matrix

| Feature / action | HR | Leaver | Manager | Approver | Recipient | C&B | Support | Support lead |
|---|---|---|---|---|---|---|---|---|
| Submit, withdraw a request | create on behalf | own | ✗ (OPEN D-OFB-01) | ✗ | ✗ | ✗ | ✗ | ✗ |
| Approve a request | step | ✗ | step | step | ✗ | ✗ | ✗ | ✗ |
| Create, publish, change the LWD of a case | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Assign, create tickets | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Accept / decline / assign tickets | ✗ | ✗ | own | ✗ | ✗ | own | own | own dept |
| Create the handover list | view | own | on behalf | ✗ | ✗ | ✗ | ✗ | ✗ |
| Confirm handover items | view | ✗ | ✗ | ✗ | own items | ✗ | ✗ | ✗ |
| Confirm that the handover is complete | view | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Record the condition of returned assets | view | own (OPEN D-OFB-06) | ✗ | ✗ | ✗ | ✗ | assigned | own dept |
| Clearance | view | view own | ✗ | ✗ | ✗ | ✓ | assigned | own dept |
| Settlement input | view | own (after it is finalized) | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Reason for leaving, exit interview | ✓ | own | reason on the request | ✗ | ✗ | ✗ | ✗ | ✗ |
| Shared progress: view | ✓ | own (does not see the internal channel) | ✓ | ✗ | handover part | ✓ | ✓ | ✓ |
| Close a case | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |

A manager does **not** see the exit interview content of their own employee (BR-OFB-16). People without permission do not see debts, settlement, or exit interview on the shared progress screen.

## Use Case Diagram

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR / HRBP"])
        lv(["Leaver"])
        mg(["Manager / Approver"])
        rc(["Handover recipient"])
        bo(["C&B · IT · Administration · Accounting · L&D"])
    end
    subgraph system["HRM · Offboarding — System Boundary"]
        direction LR
        hrC["<b>HR</b><br/><br/>UC-OFB-10 Create, publish cases · UC-OFB-11 Assign, tickets<br/>UC-OFB-14 Track overdue · UC-OFB-15 Change the LWD<br/>UC-OFB-07 Documents · UC-OFB-08 Exit interview · UC-OFB-09 Close"]
        lvC["<b>Leaver</b><br/><br/>UC-OFB-01 Submit, withdraw · UC-OFB-03 Create handover<br/>UC-OFB-04 Return assets · UC-OFB-13 Progress"]
        mgC["<b>Manager / Approver</b><br/><br/>UC-OFB-01 Approve · UC-OFB-03 Assign the recipient,<br/>confirm completion · UC-OFB-13"]
        rcC["<b>Recipient</b><br/><br/>UC-OFB-03 Confirm / question / return"]
        boC["<b>Back-office</b><br/><br/>UC-OFB-04 Receive assets · UC-OFB-05 Lock accounts<br/>UC-OFB-06 Clearance · UC-OFB-07 Settlement · UC-OFB-12"]
    end
    hr --> hrC
    lv --> lvC
    mg --> mgC
    rc --> rcC
    bo --> boC
    classDef actor fill:#666,color:#fff,stroke:#333
    class hr,lv,mg,rc,bo actor
```

### Shared rules and constraints

```mermaid
flowchart LR
    auth["Authenticate Session"]:::shared
    authorize["Check Role + Data Scope"]:::shared
    own["Verify Leaver / Receiver / Ticket Ownership"]:::rule
    priv["Hide debts, settlement, exit interview<br/>from roles without permission"]:::rule
    validate["Validate Input"]:::shared
    time["Compute Due from LWD + Time Status"]:::rule
    audit["Write Audit Log"]:::shared

    write["Write use cases"] --> auth
    write --> authorize
    write --> validate
    write --> time
    write --> audit
    restricted["UC-OFB-03, 04, 06, 12"] --> own
    read["UC-OFB-13 Shared progress"] --> priv

    classDef shared fill:#1168bd,color:#fff,stroke:#0b4884
    classDef rule fill:#e8f1fc,color:#123,stroke:#3a7bd5
```

Every write operation is authenticated, checked for role and scope, validated, and audited (BR-COM-03). Due dates are calculated from the LWD in working days; time statuses are calculated by the backend (BR-OFB-17). Information about debts, settlement, and exit interview is returned only to roles with permission.

## Use cases

### UC-OFB-01 Submit and approve a resignation request

- **Actor:** Leaver; Manager, Approver, HR
- **Preconditions:** the leaver has an active contract
- **Main flow:** choose the reason and desired date → the system shows the earliest LWD by contract type → submit → Manager → Department head → HR finalizes the LWD
- **Alternative:** a date earlier than the notice period → record "needs an agreement" · probation → no notice needed (BR-OFB-02) · withdrawal before the LWD → the company must agree, the case is cancelled (BR-OFB-04)
- **AI:** summary for the approver: work held, assets, commitments
- **Permission:** `offboarding.resignation.submit` (own) · `offboarding.resignation.decide` (step)
- **Result:** the request is approved and the LWD is final; a request to create the case is generated for HR

#### Leaving proposal created by the manager

**Status:** OPEN (D-OFB-01)

Proposal: besides the employee’s request, the manager may create a leaving proposal ticket (probation not passed, job abandonment). To be confirmed: when the leaver sees the proposal.

### UC-OFB-02 Initiate the offboarding case

- **Actor:** HR
- **Main flow:** performed in UC-OFB-10: approved request or created by HR → choose a template by reason → load the asset ledger as recovery items (BR-OFB-05)
- **Alternative:** the asset ledger is empty → HR and the manager declare the items (the person who added them is recorded)
- **AI:** suggests items that may have been missed for the position
- **Permission:** `offboarding.case.write`
- **Result:** a Draft case with a complete recovery list

### UC-OFB-03 Work handover

- **Actor:** Leaver, Recipient, Manager
- **Main flow:** the manager assigns the recipient → the leaver creates and sends the list → the recipient confirms / questions / returns each item → transfer session → the manager confirms completion
- **Alternative:** no recipient yet → the manager receives temporarily · the leaver does not cooperate → the manager creates the list on their behalf
- **AI:** drafts the list; summarizes; suggests questions for the recipient
- **Permission:** `offboarding.handover.write` (own) · `offboarding.handover.respond` (own items) · `offboarding.handover.complete` (manager)
- **Result:** handover complete, confirmed by the manager

#### Confidentiality of handover content

**Status:** OPEN (D-OFB-04)

Proposal: HRM stores only the item code and the confirmation result; content and project links stay in the project system; the recipient verifies them. Impact: remove the Jira/Teams/Outlook suggestions and the link in each item.

### UC-OFB-04 Asset return

- **Actor:** Leaver, IT, Administration, Security
- **Main flow:** one ticket per asset → the receiving party checks and records the condition → the asset ledger is updated
- **Alternative:** missing, damaged → recorded and sent to Accounting; the system does not calculate compensation (BR-OFB-14)
- **Permission:** `offboarding.return.record` (assigned)
- **Result:** the asset ledger item has a return date and condition

**Status of evidence from both parties:** OPEN (D-OFB-06).

### UC-OFB-05 Access revocation

- **Actor:** IT, An ninh
- **Main flow:** the system creates a ticket with an execution time at the end of the LWD → IT locks → confirms
- **Alternative:** immediate leaving → immediate revocation · keep email forwarding → requested by the manager, time-limited, logged (BR-OFB-07) · an account is still open after the LWD → alert HR and the IT department lead (BR-OFB-06)
- **AI:** points out access that is not in the asset ledger but appears in old tickets
- **Permission:** `offboarding.access.complete` (assigned)
- **Result:** every account is locked; forwarding (if any) has an expiry date

### UC-OFB-06 Clearance

- **Actor:** Accounting, L&D, Administration, IT
- **Main flow:** each department receives a request → confirms "none outstanding" or records outstanding items with their basis
- **Alternative:** no answer when overdue → escalate; **never** treated as "none outstanding" (BR-OFB-08)
- **Permission:** `offboarding.clearance.submit` (assigned dept)
- **Result:** outstanding items go into the settlement input

### UC-OFB-07 Settlement and documents

- **Actor:** C&B, HR
- **Main flow:** code collects the input → C&B checks → sent to Payroll (file in V1) → HR issues documents, returns originals
- **Alternative:** a disputed deduction → separated, does not block the rest (BR-OFB-09)
- **AI:** drafts documents; explains figures; does not calculate
- **Permission:** `offboarding.settlement.send` (C&B) · `offboarding.document.issue` (HR)
- **Result:** the settlement input is sent before the deadline LWD + 14 working days (BR-OFB-10)

**Status of the Payroll API and policy form:** OPEN (D-OFB-05). **Signed paper copies:** OPEN (D-OFB-03).

### UC-OFB-08 Exit interview

- **Actor:** HR, leaver
- **Main flow:** send the question set → interview, or the leaver fills it in → record
- **Alternative:** the leaver declines → recorded, does not block
- **AI:** summarizes trends anonymously with a sufficient sample size
- **Permission:** `offboarding.exitInterview.record` · `offboarding.exitInterview.report`
- **Result:** summary report; groups of < 5 people are not shown separately (BR-OFB-16)

### UC-OFB-09 Close the case

- **Actor:** HR
- **Main flow:** check the conditions of BR-OFB-15 → close → change the employee status
- **Alternative:** open items remain → "Close with open items", record the open items and the person who follows up
- **Permission:** `offboarding.case.close`
- **Result:** the case is Closed / Closed with open items

### UC-OFB-10 Create and publish a case by LWD

- **Actor:** HR
- **Main flow:** choose one person / several people → reason, LWD, leavers (from approved requests, Excel, manual entry) → the system generates steps from a template by reason and loads the asset ledger → HR adjusts steps, checklist, and assignments → View as leaver → Publish
- **Alternative:** an LWD earlier than the earliest LWD without an agreement; a step without a location or declined → not published, errors are listed (BR-OFB-19)
- **Permission:** `offboarding.case.publish`
- **Result:** the case is Running; tickets are sent; the leaver portal and the handover screen open

### UC-OFB-11 Assign people in charge, create tickets

- **Actor:** HR; Support staff / lead; C&B; Manager
- **Main flow:** like UC-ONB-14, 15: department, or person based on the availability calendar → ticket drawer (templates for recovery, account locking, clearance, general; or compiled by AI; with email) → the recipient accepts / declines / assigns
- **Alternative:** declined → the step "Needs action"; acceptance overdue → remind, inform HR (BR-OFB-20)
- **Permission:** `offboarding.step.assign` · `ticket.execution.respond` · `ticket.execution.dispatch`
- **Result:** the step has someone who accepted it; the ticket appears in Exported

### UC-OFB-12 Expected results

- **Actor:** the assigned party, HR, the leaver (their own tasks)
- **Main flow:** mark as done → person, role, and time are recorded (BR-OFB-18)
- **Alternative:** HR marks on behalf or reopens, with a log entry
- **Permission:** `offboarding.outcome.complete`
- **Result:** the step is done when every result is done

### UC-OFB-13 Shared progress, messages

- **Actor:** every party of the case
- **Main flow:** open the progress screen → see 6 stages and own tasks → update the progress %, complete tasks with a result → exchange messages in the shared / internal channel
- **Alternative:** the leaver and the recipient do not see the internal channel or information about debts, settlement, and exit interview
- **Permission:** `offboarding.track.read` · `offboarding.track.post`
- **Result:** progress and messages are stored per case and audited

### UC-OFB-14 Track overdue items and intervene

- **Actor:** HR
- **Main flow:** case list filtered by Overdue / LWD approaching → open the case → steps with "!" → remind, reassign, escalate
- **Alternative:** an account still open after the LWD → immediate alert (BR-OFB-06); 3 days left until the payment deadline → alert (BR-OFB-10)
- **Permission:** `offboarding.case.read`
- **Result:** every overdue item has someone handling it

### UC-OFB-15 Change the LWD

- **Actor:** HR
- **Main flow:** change the LWD → check the notice period → recalculate every unfinished due date, account locking time, and payment deadline → inform the people in charge
- **Alternative:** an LWD earlier than the earliest LWD → an agreement must be recorded; an LWD in the past → blocked
- **Permission:** `offboarding.case.write`
- **Result:** new schedule; the account locking ticket gets a new time, IT is informed
