# M1 — Onboarding: Requirements

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md) · Related: [Checklist catalog](02-checklist-catalog.md) · [OCR and AI check](03-ocr-ai-check.md) · [Business rules](../requirements/business-rules.md)

## 1. Scope

**Start:** the candidate accepts the offer and has a planned start date.
**End:** the onboarding tasks are completed and the case moves to the probation review.

| In-scope | Out-of-scope |
|---|---|
| Onboarding templates and cases; checklists for HR, back office, manager, buddy, and new hire | Offer, salary negotiation |
| Execution tickets generated automatically for the back office | Asset warehouse management, automatic access provisioning in IT systems |
| New hire portal: submit documents, read information, confirm | Assistant chat |
| OCR, AI check, comparison of paper and digital copies | Online background checks (Q-05) |
| Letters and reminders; orientation; integration training; quiz | Writing course content |
| Department integration plan, 30-60-90 day plan | Probation review (separate ticket) |
| Tracking of document signing status | Legally valid digital signature (Q-08) |

## 2. Actor

| Actor | Work in onboarding |
|---|---|
| **HR Onboarding** | Creates the case, finalizes the checklist, sends information, coordinates the parties, runs the orientation, takes the employee to the department |
| **HR Admin** | Reviews OCR results, checks paper copies, confirms the case |
| **C&B** | Contract, tax code, social insurance, salary account |
| **IT** | Equipment, accounts, email, software, access permissions |
| **Administration** | Seat, employee badge, uniform, parking pass, stationery |
| **Security / Reception** | Access registration, welcome on day one |
| **L&D** | Integration training sessions, tests |
| **Direct manager** | Integration plan, introductions, department policies, documents, roadmap, choice of buddy |
| **Buddy** | Accompanies the new hire |
| **New hire** | Submits documents, signs papers, attends sessions, takes the quiz |
| **AI-Agent** | OCR, suggestions, drafts, warnings. Does not send, approve, or confirm validity |

## 3. Phases

| Phase | Time | Required result |
|---|---|---|
| **G0 Setup** | As soon as the offer is accepted | Onboarding case, final checklist, back-office tickets issued |
| **G1 Pre-boarding** | Until D-1 | The new hire has submitted digital copies and received the day-one information; equipment, accounts, badge, and seat are ready; the manager has an integration plan |
| **G2 Day one** | D0 | Welcome, submit and check paper copies, sign papers, receive equipment, orientation, handover to the department |
| **G3 First week** | D+1 → D+7 | Integration training, department policies, documents, introductions, quiz |
| **G4 Integration** | D+8 → end of probation | 30-60-90 plan, regular check-ins, missing documents submitted |
| **G5 Close** | Before the end of probation | Close the case, move to the probation review |

```mermaid
flowchart LR
    A["Offer accepted"] --> B["G0 Create the case<br/>from a template"]
    B --> C["Issue tickets<br/>back-office"]
    B --> D["Invite the new hire<br/>to the portal"]
    B --> E["Assign tasks<br/>to the manager"]
    D --> F["Submit digital copies<br/>OCR + AI check"]
    C --> G{"D-1: ready?"}
    F --> G
    E --> G
    G -- "Not yet" --> H["Warn HR,<br/>leo thang"]
    H --> G
    G -- "Yes" --> I["D0: welcome, check<br/>paper copies, sign, orientation"]
    I --> J["First week:<br/>training, quiz"]
    J --> K["30-60-90,<br/>check-in"]
    K --> L["Close the case →<br/>Probation review"]
    B -. "Does not join" .-> X["Cancel: recover every ticket"]
```

## 4. Features

| ID | Feature | Description | Release phase |
|---|---|---|---|
| F-ONB-01 | Onboarding templates | Standard tasks by position, department, location, and contract type; with an effective date | P1 |
| F-ONB-02 | Create an onboarding case | From offer data or by hand; generates the checklist, calculates deadlines from the start date | P1 |
| F-ONB-03 | Checklist for several parties | Each task has a person in charge, a deadline, and evidence; view by case or by person | P1 |
| F-ONB-04 | Automatic back-office tickets | Equipment, accounts, badge, uniform, parking pass, seat; written to the Asset ledger when done | P1 |
| F-ONB-05 | New hire portal | Before the start date: see day-one information, submit documents, read and confirm policies | P2 |
| F-ONB-06 | OCR and AI document check | Extract, classify, check completeness and consistency | P2 |
| F-ONB-07 | Compare paper and digital copies | HR Admin confirms that the original matches the submitted copy | P2 |
| F-ONB-08 | Letters and reminders | Welcome letter, day-one information, deadline reminders; AI drafts, HR sends | P1 |
| F-ONB-09 | Orientation and integration training | Session schedule, attendee list, attendance | P3 |
| F-ONB-10 | Quizzes, tests | Assigned after each session, results recorded | P3 |
| F-ONB-11 | Department integration plan | Introductions, department policies, documents, buddy, 30-60-90 plan | P3 |
| F-ONB-12 | Document signing tracking | List of papers to sign, status, signed copies | P3 |
| F-ONB-13 | HR tracking board | Progress by case and by party; late tasks; D-1 readiness | P1 |
| F-ONB-14 | No-show and date change handling | A changed start date moves the deadlines; a no-show cancels and recovers | P3 |
| F-ONB-15 | Close the case, move to probation | Check the closing conditions, create the probation review reminder | P3 |

## 5. Use cases

| ID | Use case | Main actor | Main flow | Exceptions | Role of AI |
|---|---|---|---|---|---|
| UC-ONB-01 | Manage onboarding templates | HR | Create a template → add tasks (party in charge, deadline relative to D, required/optional, ticket or not) → set the effective date | Running cases keep the old template | Suggests tasks missing compared with templates of the same position group |
| UC-ONB-02 | Create an onboarding case | HR | Choose a candidate who accepted the offer → the system chooses the template → HR adjusts the checklist → finalize → the system issues tickets, invites the employee, assigns tasks to the manager | No direct manager: finalizing is blocked · Start date < minimum preparation days: warn about tasks that will be late | Summarizes the differences from the template |
| UC-ONB-03 | Carry out a back-office ticket | IT, Administration, Security, C&B | Receive the ticket → do the work → enter the result (asset code, account name…) → complete → write the Asset ledger | Cannot be done: return with a reason, HR decides | — |
| UC-ONB-04 | New hire submits documents | New hire | Open the portal → consent to data processing → upload each document → view the extracted data → correct errors → submit | Blurred photo or wrong document type: ask for a new upload · Choose "submit later" for documents that may be deferred | OCR, classification, suggested values |
| UC-ONB-05 | HR checks the documents | HR Admin | Open the case → view the completeness table and flags → confirm low-confidence fields → accept or request more information per document | Mismatch between documents: must be resolved before acceptance | Points out mismatches, missing and expired items |
| UC-ONB-06 | Check paper copies | HR Admin | On D0 receive the paper copies → compare with the digital copies → mark "original verified" → return originals that may not be kept | Paper differs from digital: scan again, run OCR again, record the difference | Compares the new scan with the submitted copy, marks different fields |
| UC-ONB-07 | Send onboarding information | HR | Choose a letter template → the system fills in the data → HR reviews and edits → send; reminders run automatically | Required data missing (location, welcoming person): sending is blocked | Drafts, adjusts the tone |
| UC-ONB-08 | Run orientation and integration training | HR, L&D | Create a session → assign new hires → take attendance → assign the quiz → record results | Absent: schedule the next session · Failed: retake | Suggests sessions from the list of people joining in the week |
| UC-ONB-09 | Create and carry out the department integration plan | Manager, Buddy | Receive the task → choose a buddy → create the plan from the department template → carry it out → check-in at D+7, D+30, D+60 | The manager has no plan before D-1: remind, escalate to the department head | Drafts a 30-60-90 plan from the job description and the department template |
| UC-ONB-10 | Track and intervene | HR | Open the tracking board → filter late tasks → remind, reassign, escalate | — | Summarizes the risk of each case |
| UC-ONB-11 | Change the date, cancel onboarding | HR | Change the date: move deadlines, notify the parties · Cancel: close open tickets, create recovery tickets for issued items | Account already issued: a recovery ticket is mandatory | — |
| UC-ONB-12 | Close the case | HR | Check the closing conditions → close → create the probation review reminder | Required tasks open: closing is blocked | — |

## 6. User stories (I.N.V.E.S.T)

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-ONB-01 | As **HR**, I want to create an onboarding case from a template so that I do not rebuild the task list for each person | Given a candidate for the position "Software Engineer" in Hà Nội with start date 01/12, When the case is created, Then the system chooses the right template and generates the checklist, and each task has a person in charge and a deadline calculated from 01/12 | Pass |
| US-ONB-02 | As **HR**, I want the system to issue tickets to the back office when I finalize the case | Given a checklist with "Issue a laptop", "Create an account", "Make a badge", When I click Finalize, Then each task becomes a ticket to the right department with full name, position, start date, specific request, and deadline | I: needs US-ONB-01 |
| US-ONB-03 | As **IT staff**, I want to receive equipment tickets with complete information and record the asset code at handover | Given the ticket "Issue a laptop", When I complete it, Then the asset code is mandatory; the Asset ledger of the employee gets this new row | Pass |
| US-ONB-04 | As **HR**, I want to know one day before the start date whether the employee is ready | Given D-1, When I open the tracking board, Then each case shows Ready / Not ready with the list of open required tasks and who holds them | Pass |
| US-ONB-05 | As a **new hire**, I want to know before day one where to go, when, whom to meet, where to park, and what to bring | Given a finalized case, When I open the portal, Then I see the time, location, welcoming person, parking place, list of paper copies to bring, and the first-week schedule | Pass |
| US-ONB-06 | As a **new hire**, I want to submit digital copies in advance so that day one is not wasted | Given the list of required documents, When I upload a photo of my Citizen ID card, Then the system recognizes the type and shows the extracted data for me to check and correct; I see which documents are missing | Pass |
| US-ONB-07 | As **HR Admin**, I want data prefilled from the documents and to review only what is uncertain | Given submitted documents, When I open the review screen, Then high-confidence fields are filled in; fields below the threshold are empty with a suggestion and the image area; I confirm each field | I: needs US-ONB-06 |
| US-ONB-08 | As **HR Admin**, I want a warning when data in the documents does not match | Given a date of birth on the Citizen ID card that differs from the personal résumé, Then there is a flag "Mismatch" that names both sources; the case cannot be marked valid while the flag is open | Pass |
| US-ONB-09 | As **HR Admin**, I want to record that the original was verified | Given an employee who brings paper copies on D0, When I mark "Original verified" for the university degree, Then the person and time are stored; for an original that may not be kept, the system records "Original returned" | Pass |
| US-ONB-10 | As **HR**, I want prepared onboarding letters so that I only check and send | Given the template "Welcome letter", When I choose a case, Then the name, position, date and time, location, and welcoming person are filled in by the system; the part changed by AI has the label "AI suggestion"; the letter goes out only when I click Send | Pass |
| US-ONB-11 | As a **manager**, I want a template for the integration plan so that I can prepare quickly for a new hire | Given a new hire about to join the team, When I open the task "Create an integration plan", Then I get a template: introduction session, department policies, documents, buddy, 30-60-90 plan; I edit and save it before D-1 | Pass |
| US-ONB-12 | As a **new hire**, I want to see my plan for the coming days | Given that the manager has saved the plan, When I open the portal, Then I see the first-week schedule, the 30-60-90 goals, the name of my buddy, and the documents to read | I: needs US-ONB-11 |
| US-ONB-13 | As **HR / L&D**, I want to take attendance at the orientation and assign the quiz | Given an orientation session with 8 people, When 7 people are marked present, Then 7 people receive the quiz with a deadline; the absent person is scheduled for the next session | Pass |
| US-ONB-14 | As a **new hire**, I want to take the quiz and know the result | Given a test with 10 questions and a passing score of 80%, When I submit 7/10, Then I am told that I did not pass and may retake it; when I pass, the task completes automatically | Pass |
| US-ONB-15 | As **HR**, I want late tasks to be reminded and escalated automatically | Given an overdue laptop ticket, Then the holder is reminded after 24 hours, the department lead is informed after 48 hours, and HR is informed at once when fewer than 2 working days remain before D0 | Pass |
| US-ONB-16 | As **HR**, I want to cancel onboarding cleanly when a candidate does not come | Given an issued account and badge, When I report "does not join", Then open tickets are closed, there is a recovery ticket for each issued item, and the case becomes "Cancelled" | Pass |
| US-ONB-17 | As a **new hire**, I want to read and confirm the policies and internal rules in the system | Given the list of required policies, When I open each document and click "Read and understood", Then the time is stored; the button is disabled until the document is opened | Pass |

## 7. States

**Onboarding case:** Draft → Preparing → Ready for day one → Integrating → Closed. Side branch: Cancelled.

**Task:** Not started → In progress → Waiting for confirmation → Done. Side branches: Overdue (flag), Not applicable (needs a reason), Returned.

**Document:** Not submitted → Submitted (digital copy) → More information needed / Accepted → Original verified. Side branch: Submit later (with a deadline).

Badge colors use the status table in [CLAUDE.md](../../CLAUDE.md) section 3; a new state must be agreed before the UI is built.

## 8. Permissions

| Function | New hire | Manager | Buddy | HR Onboarding | HR Admin | C&B | Back office | AI-Agent |
|---|---|---|---|---|---|---|---|---|
| Manage templates | — | — | — | ✓ | — | — | — | Suggests |
| Create, finalize, cancel a case | — | — | — | ✓ | — | — | — | — |
| View case progress | Own tasks | Own employees | Accompanied employee | All | All | C&B part | Own tickets | By the permissions of the user |
| Submit documents | Own | — | — | On behalf (logged) | On behalf | — | — | — |
| View document photos | Own | — | — | ✓ | ✓ | Documents C&B needs | — | With sensitive data masked |
| Confirm the case, verify originals | — | — | — | — | ✓ | — | — | **No** |
| Send onboarding letters | — | — | — | ✓ | — | — | — | Drafts |
| Create the integration plan | View | ✓ | View | View | — | — | — | Drafts |
| Carry out tickets | — | — | — | — | — | C&B tickets | Tickets of the department | — |

Managers do **not** see photos of personal documents, health certificates, or résumés of new hires.
