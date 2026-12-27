# Actors, roles, use cases

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY

Product name: **HRM · Onboarding**.

## Actors / roles

| Role | Display name in UI | Notes |
|---|---|---|
| `ONB_HR` | HR Onboarding | Plans, publishes, and coordinates processes |
| `ONB_HR_ADMIN` | HR Admin | Reviews documents and OCR, verifies originals |
| `NEW_HIRE` | New hire | Temporary portal account, own data only |
| `LINE_MANAGER` | Direct manager | New hires of the own team |
| `BUDDY` | Buddy | The person they accompany |
| `SUPPORT_STAFF` | IT · Administration · Security · C&B · L&D | Receives execution tickets; scope by department |
| `SUPPORT_LEAD` | Department lead | Assigns tickets sent to the department |
| AI-Agent | "AI suggestion" | Not a role; runs with the permissions of the current user (NFR-AI-06) |

## Role × feature matrix

| Feature / action | HR | HR Admin | New hire | Manager | Buddy | Support staff | Support lead |
|---|---|---|---|---|---|---|---|
| Onboarding templates | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Create, edit, publish, change D0 of a process | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Assign people in charge, create tickets | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Accept / decline a ticket sent to a named person | ✗ | ✗ | ✗ | own | ✗ | own | own |
| Assign a ticket sent to the department | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | own dept |
| Mark expected results as done | ✓ all results | assigned | own (confirm receipt) | assigned | assigned | assigned | own dept |
| Reopen a result marked as done | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Preparation checklist | ✓ | assigned | assigned | assigned | ✗ | assigned | ✗ |
| Submit documents | on behalf (log) | on behalf (log) | own | ✗ | ✗ | ✗ | ✗ |
| View document photos | ✓ | ✓ | own | ✗ | ✗ | C&B: documents C&B needs | ✗ |
| Confirm identity fields, verify originals | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Send onboarding letters | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Shared tracking: view | ✓ | ✓ | own | team | mentee | ✓ cases with a ticket | ✓ cases with a ticket |
| Shared tracking: internal channel | ✓ | ✓ | ✗ | ✓ | ✓ | ✓ | ✓ |
| Integration plan | view | ✗ | view | ✓ | view | ✗ | ✗ |
| Close the case | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |

The manager does **not** see photos of personal documents, the health certificate, or the background of the new hire.

## Use Case Diagram

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR Onboarding"])
        adm(["HR Admin"])
        nh(["New hire"])
        mg(["Manager / Buddy"])
        so(["Support staff / lead"])
    end
    subgraph system["HRM · Onboarding — System Boundary"]
        direction LR
        hrC["<b>HR Onboarding</b><br/><br/>UC-ONB-01 Templates · UC-ONB-13 Plan and publish a process<br/>UC-ONB-14 Assign · UC-ONB-15 Create a ticket<br/>UC-ONB-07 Send letters · UC-ONB-10 Track<br/>UC-ONB-11 Change date, cancel · UC-ONB-12 Close<br/>UC-ONB-17 Import new hires · UC-ONB-08 Orientation"]
        admC["<b>HR Admin</b><br/><br/>UC-ONB-05 Review documents<br/>UC-ONB-06 Verify originals"]
        nhC["<b>New hire</b><br/><br/>UC-ONB-04 Submit documents<br/>UC-ONB-16 Confirm own part<br/>UC-ONB-18 Discuss in the shared channel"]
        mgC["<b>Manager / Buddy</b><br/><br/>UC-ONB-09 Integration plan<br/>UC-ONB-16 Mark as done · UC-ONB-18 Discuss"]
        soC["<b>Support staff / lead</b><br/><br/>UC-ONB-03 Carry out a ticket<br/>UC-ONB-14 Accept, decline, assign<br/>UC-ONB-16 Mark as done · UC-ONB-18 Discuss"]
    end
    hr --> hrC
    adm --> admC
    nh --> nhC
    mg --> mgC
    so --> soC
    classDef actor fill:#666,color:#fff,stroke:#333
    class hr,adm,nh,mg,so actor
```

### Shared rules and constraints

```mermaid
flowchart LR
    auth["Authenticate Session"]:::shared
    authorize["Check Role + Data Scope"]:::shared
    own["Verify Case / Ticket Ownership"]:::rule
    validate["Validate Input"]:::shared
    time["Compute Due + Time Status"]:::rule
    audit["Write Audit Log"]:::shared
    ai["Label AI Output, wait for Apply"]:::rule

    write["Write use cases<br/>(UC-ONB-13…16)"] --> auth
    write --> authorize
    write --> validate
    write --> time
    write --> audit
    restricted["UC-ONB-04, 14, 16"] --> own
    assist["AI draft / suggest"] --> ai

    classDef shared fill:#1168bd,color:#fff,stroke:#0b4884
    classDef rule fill:#e8f1fc,color:#123,stroke:#3a7bd5
```

Every write operation authenticates the user, checks the role and data scope (Own / Team / Dept / All), validates the input, and writes an audit entry (BR-COM-03). The backend calculates deadlines and time status (BR-ONB-03, BR-ONB-20). AI content is labelled and takes effect only when the user clicks Apply or Send (BR-COM-02).

## Use cases

### UC-ONB-01 Manage onboarding templates

- **Actor:** HR Onboarding
- **Preconditions:** permission to manage templates
- **Main flow:** create a template → add steps and tasks (responsible party, day relative to D0, required/optional, creates a ticket or not) → set the effective date → save
- **Alternative:** running process → keeps the old template (BR-ONB-02)
- **AI:** suggests missing tasks compared with templates of the same position group
- **Permission:** `onboarding.template.manage`
- **Result:** the template has a new version, used for processes created after the effective date

### UC-ONB-02 Create onboarding cases

- **Actor:** system (when a process is published)
- **Preconditions:** the process passed the publishing check
- **Main flow:** runs inside UC-ONB-13: each new hire gets exactly one case (BR-ONB-01)
- **Alternative:** the new hire already has an open case → blocked, HR is notified
- **Permission:** `onboarding.process.publish`
- **Result:** the case has the status Preparing

### UC-ONB-03 Carry out a back-office ticket

- **Actor:** Support staff (IT, Administration, Security, C&B, L&D)
- **Preconditions:** the ticket was taken (accepted or assigned)
- **Main flow:** open the ticket → do the work → mark results as done → enter the result (asset code, account name) → complete → write to the Asset ledger
- **Alternative:** cannot be done → update progress, return with a reason; HR decides
- **Permission:** `ticket.execution.work` (own / dept)
- **Result:** the ticket is Completed; the Asset ledger has an entry (BR-ONB-05)

### UC-ONB-04 The new hire submits documents

- **Actor:** New hire
- **Preconditions:** the process is published, a temporary account exists
- **Main flow:** open the portal → consent to data processing (BR-DOC-01) → upload each document → OCR → check, correct → send
- **Alternative:** blurred photo, wrong type → upload again · choose "submit later" for documents that may be deferred (BR-DOC-07)
- **AI:** OCR, classification, suggested values
- **Permission:** `portal.documents.submit` (own)
- **Result:** documents are Submitted and enter the HR Admin queue

### UC-ONB-05 HR Admin reviews documents

- **Actor:** HR Admin
- **Main flow:** open the queue → check fields and flags → confirm identity fields and low-confidence fields → accept or request more information for each document
- **Alternative:** open mismatch flags → acceptance is blocked (BR-DOC-04)
- **AI:** points out mismatches, missing, and expired documents; does not use the word "forged" (BR-DOC-08)
- **Permission:** `onboarding.documents.review`
- **Result:** the document is Accepted or More information needed; the original OCR value and the final value are stored (BR-DOC-11)

### UC-ONB-06 Verify originals

- **Actor:** HR Admin
- **Main flow:** receive the originals on D0 → compare → mark "Original verified" → record "Original returned"
- **Alternative:** differs from the digital copy → scan again, run OCR again, record the difference
- **Permission:** `onboarding.documents.verifyOriginal`
- **Result:** the document is Original verified (BR-DOC-05, 06)

### UC-ONB-07 Send onboarding information

- **Actor:** HR Onboarding
- **Main flow:** choose a letter template → the system fills in the data → AI adjusts the tone (optional) → HR edits → clicks send; reminders run by themselves
- **Alternative:** location or host missing → sending is blocked
- **Permission:** `onboarding.mail.send`
- **Result:** the letter is sent and appears in Exported documents (BR-ONB-10, 19)

### UC-ONB-08 Orientation and integration training

- **Actor:** HR Onboarding, L&D
- **Main flow:** create a session → assign new hires → take attendance → assign the quiz → record the result
- **Alternative:** absent → schedule the next session · not passed → retake (BR-ONB-13)
- **Permission:** `onboarding.session.manage`
- **Result:** attendance and quiz result are linked to the case

### UC-ONB-09 Department integration plan

- **Actor:** Direct manager, Buddy
- **Main flow:** receive the task → choose a buddy → plan from the department template → carry out → check-in at D+7, D+30, D+60
- **Alternative:** no plan before D-1 → reminder, escalation to the department head
- **AI:** drafts the 30-60-90 plan
- **Permission:** `onboarding.integrationPlan.manage` (team)
- **Result:** the new hire sees the plan on the portal

### UC-ONB-10 Track and intervene

- **Actor:** HR Onboarding
- **Main flow:** open the overview → filter Overdue / Due soon / Not ready at D-1 → open the process → remind, reassign, escalate
- **Alternative:** threshold passed → the system reminds the holder and informs the department lead (BR-ONB-07)
- **AI:** summarizes the risks of each process; does not calculate the status
- **Permission:** `onboarding.process.read`
- **Result:** someone handles each overdue item; reminders are logged

### UC-ONB-11 Change the date, cancel onboarding

- **Actor:** HR Onboarding
- **Main flow:** change D0 → every open deadline moves → people in charge are notified → people who are busy at the new time are flagged
- **Alternative:** the new hire does not join → remove from the process (with a reason) → close open tickets → create recovery tickets for issued items (BR-ONB-12)
- **Permission:** `onboarding.process.write`
- **Result:** a new schedule, or the case is Cancelled when the recovery tickets are done

### UC-ONB-12 Close the case

- **Actor:** HR Onboarding
- **Main flow:** check the conditions → close → create a reminder for the probation review
- **Alternative:** required work or documents missing → closing is blocked and the reasons are listed (BR-ONB-14)
- **Permission:** `onboarding.case.close`
- **Result:** the case is Closed; the process is Completed when every case is closed

### UC-ONB-13 Plan and publish a process

- **Actor:** HR Onboarding
- **Preconditions:** a template is in force
- **Main flow:** choose one person / several people → enter the batch name, D0, and the list → the system generates steps from the template → HR adjusts steps, values per person, and the preparation checklist → assign → View as new hire → Publish: check → send remaining tickets → open the portal → create cases
- **Alternative:** job title, department, or location missing; declined step → not published, errors are listed (BR-ONB-16)
- **AI:** checks conflicts, summarizes the plan (proposal, waits for Apply)
- **Permission:** `onboarding.process.publish`
- **Result:** the process is Running

### UC-ONB-14 Assign the person in charge of a step

- **Actor:** HR Onboarding; Support staff / lead; Manager (when assigned)
- **Main flow:** choose a department → the ticket enters its queue → the department lead assigns it; **or** find a person → check availability → send the ticket → the recipient accepts / declines
- **Alternative:** person is busy → warning before sending · declined → the step is "Needs action" · acceptance overdue → reminder, HR is informed (BR-ONB-17)
- **AI:** suggests available people
- **Permission:** `onboarding.step.assign` · `ticket.execution.respond` · `ticket.execution.dispatch`
- **Result:** the step is "Accepted"

### UC-ONB-15 Create a custom ticket

- **Actor:** HR Onboarding
- **Main flow:** click create ticket → prefilled drawer → choose the delivery → description from a template or AI summary → choose attachments → (email) recipients, subject, content → Create
- **Alternative:** subject or description missing, wrong email → blocked, the fields are marked
- **AI:** drafts the description and the email; labelled
- **Permission:** `onboarding.ticket.create`
- **Result:** the ticket (and email) is created; stored in Exported with the creator and the AI flag

### UC-ONB-16 Track and confirm expected results

- **Actor:** assigned party, HR, new hire
- **Main flow:** the assigned party marks it as done → person, role, and time are recorded; for work of the new hires each person confirms
- **Alternative:** HR marks it for someone else → recorded as "on behalf" · HR reopens it → logged · the assigned party changes between "New hire" and another party → the done state is cleared
- **Permission:** `onboarding.outcome.complete` (assigned / own / all)
- **Result:** the step is done when all results are done; time status Done on time / Done late

### UC-ONB-17 Import new hires from a source

- **Actor:** HR Onboarding
- **Main flow:** choose a source (eHiring, Excel, OCR, pasted list) → extract → HR ticks people → add to the process
- **Alternative:** low-confidence field → left empty and marked (BR-DOC-02) · duplicate person → skipped and reported
- **Permission:** `onboarding.process.write`
- **Result:** the new hires are added to the process with their source

### UC-ONB-18 Discuss on the shared tracking screen

- **Actor:** HR, new hire, support, manager
- **Main flow:** open the tracking screen → view stages and work by party → send a message in the shared or internal channel → HR pins key information
- **Alternative:** the new hire does not see the internal channel
- **Permission:** `onboarding.track.read` · `onboarding.track.post`
- **Result:** messages are stored with the case and audited

#### Questions and answers, and the assistant on the new hire portal

**Status:** OPEN (Q-27)

BR-COM-04 (meeting on 15/11) says that there is no assistant chat. The prototype has a chat on the portal and an assistant in the editor. There is no formal requirement for an AI agent that supports new hires; HR must decide to keep it or to replace it with a searchable FAQ.
