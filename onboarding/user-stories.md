# M1 — Onboarding: User stories

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Back to README](../README.md) · [Scope](scope.md) · [PRD](onboarding-prd.md) · [INVEST](invest-requirements.md) · [Information architecture](information-architecture.md)

Each story has: the story (**As … I want … so that …**), context, acceptance criteria with IDs `AC-ONB-xx.y` in *Given – When – Then* form, links to the feature (F), use case (UC), and page (P, see [IA](information-architecture.md#2-sitemap)), and an INVEST conclusion. Priority, story points, dependencies, and the detailed INVEST check are in [invest-requirements.md](invest-requirements.md).

US-ONB-01…17 come from [01-requirements.md](01-requirements.md#6-user-stories-invest) and are rewritten in full here. US-ONB-18…34 were added from prototype v2, the shared tracking screen, and the new hire portal.

INVEST legend: ✅ pass · ⚠ conditional pass (see the note).

## Story groups

```text
US-ONB-01, 18–20, 27, 34   Planning: process, steps, values per person, preparation checklist, date change
US-ONB-02–03, 15–16, 21–26, 29   Coordination: tickets, assignment, accept/decline, expected results, publishing
US-ONB-07–10               Case, documents, letters
US-ONB-04–06, 11–14, 17, 31–32   Experience of the parties: tracking board, new hire portal, integration, shared tracking screen
US-ONB-19, 24, 30, 33      AI support
US-ONB-28                  Document traceability
```

---

## 1. Planning

### US-ONB-01 · Create a case from a template
> As **HR Onboarding**, I want the case of a new hire to be created from a template by position, so that I do not rebuild the task list for each person.

Context: templates by position, department, location, and contract type (F-ONB-01). Since v2, the case is created when the process is published (US-ONB-29).

- **AC-ONB-01.1** *Given* a new hire for the position "Software Engineer" in Hà Nội, D0 01/12/2026, *when* HR creates the process, *then* the system chooses the template in force and generates steps and the checklist; each task has a person in charge and a deadline calculated from 01/12/2026.
- **AC-ONB-01.2** *Given* no matching template, *then* the general template is used and this message appears: "No template for this position yet".
- **AC-ONB-01.3** *Given* a template edited after creation, *then* running processes keep their old steps (BR-ONB-02).

F-ONB-01, 02, 16 · UC-ONB-01, 13 · P-ONB-02, 03 · INVEST ✅

### US-ONB-18 · Create an onboarding batch for several people
> As **HR Onboarding**, I want to create one process for several new hires with the same start date, so that they share the orientation and the day-one schedule instead of separate cases.

Context: a batch at the start of a month usually has 3–10 people from different departments.

- **AC-ONB-18.1** *Given* I choose "Onboarding for several people", *when* I enter the batch name, D0, and 3 people (full name, job title, department), *then* the system creates a Draft process and opens the editor with shared steps from the template.
- **AC-ONB-18.2** *Given* a row with a full name but no job title or department, *when* I create, *then* nothing is created; the field with the error is marked and receives focus.
- **AC-ONB-18.3** *Given* D0 is not after today, *then* the message "Choose a start date after today" appears and nothing is created.
- **AC-ONB-18.4** *Given* process "One person", *when* I add a second person, *then* the system blocks it and suggests a process for several people.

F-ONB-16 · UC-ONB-13 · P-ONB-02, M-ONB-01 · INVEST ✅

### US-ONB-20 · Steps with values per person
> As **HR Onboarding**, I want a step to have separate values per person (laptop configuration, uniform size, integration department), so that the plan is shared but the back office prepares the right items for each person.

- **AC-ONB-20.1** *Given* the step "Prepare equipment and accounts", *when* I turn on "Values per person", *then* a table appears with one row per person and default values by job title and department.
- **AC-ONB-20.2** *When* I edit the value of one person, *then* only that person changes; the new hire drawer shows the same value.
- **AC-ONB-20.3** *Given* a step with a table per person, *when* I create a ticket, *then* the ticket includes this table (BR-ONB-18).

F-ONB-19 · UC-ONB-13 · P-ONB-03, D-ONB-02 · INVEST ✅

### US-ONB-27 · Assign tasks in the preparation checklist
> As **HR Onboarding**, I want to assign each preparation task to a person, a department, or the new hire, so that everyone knows their work before day one.

- **AC-ONB-27.1** *When* I add a task, *then* an assignee is mandatory; the default is the current HR user.
- **AC-ONB-27.2** *Given* a task, *when* I change the assignee in the task drawer, *then* the assignee label changes and this message appears: "Assigned … to …".
- **AC-ONB-27.3** *When* the checklist is collapsed, *then* the next open task, the progress bar, and the number of done / total tasks are still visible.

F-ONB-03 · UC-ONB-13 · P-ONB-03, D-ONB-01 · INVEST ✅

### US-ONB-34 · Change the start date of a process
> As **HR Onboarding**, I want to change D0 of the whole process, so that all steps and deadlines move without editing each step.

- **AC-ONB-34.1** *When* D0 changes from 01/12 to 03/12, *then* every open step moves by working days; the people in charge are notified (BR-ONB-03).
- **AC-ONB-34.2** *Given* a person in charge who is busy at the new time, *then* the step shows a warning and suggests a new assignment.
- **AC-ONB-34.3** *Given* a new D0 that is not after today, *then* the change is refused and the old D0 is kept.

F-ONB-14, 17 · UC-ONB-11 · P-ONB-03 · INVEST ✅

## 2. Coordination

### US-ONB-02 · Automatic back-office tickets
> As **HR Onboarding**, I want the system to issue tickets to the back office when I publish, so that I do not message each department.

- **AC-ONB-02.1** *Given* the steps "Prepare equipment", "Logistics" without tickets, *when* I publish, *then* each step becomes a ticket to the right department with full name, position, D0, requests per person, and deadline.
- **AC-ONB-02.2** *Given* a step that is already accepted, *when* I publish, *then* no duplicate ticket is created.

F-ONB-04 · UC-ONB-13 · P-ONB-03, P-ONB-09 · INVEST ⚠ depends on US-ONB-18

### US-ONB-03 · Record the asset code on completion
> As **IT staff**, I want to record the asset code at handover, so that the Asset ledger has complete data for recovery when the person leaves.

- **AC-ONB-03.1** *Given* ticket "Issue a laptop", *when* I complete it, *then* the asset code is mandatory; without it the ticket cannot be completed (BR-ONB-05).
- **AC-ONB-03.2** *Then* the Asset ledger of the new hire has an additional row with the issuer and issue date.

F-ONB-04 · UC-ONB-03 · P-ONB-10 · INVEST ✅

### US-ONB-15 · Remind and escalate late tasks
> As **HR Onboarding**, I want late tasks to be reminded and escalated automatically, so that I do not track them by hand.

- **AC-ONB-15.1** *Given* an overdue ticket, *then* the holder is reminded after 24 hours and the department lead is informed after 48 hours.
- **AC-ONB-15.2** *Given* fewer than 2 working days before D0, *then* HR is informed at once (configurable, BR-ONB-07).

F-ONB-13 · UC-ONB-10 · P-ONB-01 · INVEST ✅

### US-ONB-16 · Cancel when a new hire does not join
> As **HR Onboarding**, I want to remove a person who does not join from the process cleanly, so that no unneeded tickets or permissions remain.

- **AC-ONB-16.1** *When* I remove a person from the process, *then* a reason is mandatory.
- **AC-ONB-16.2** *Given* an issued account and badge, *then* the open tickets of that person are closed and each issued item has a recovery ticket; the case is "Cancelled" only when recovery is done (BR-ONB-12).

F-ONB-14 · UC-ONB-11 · D-ONB-02 · INVEST ✅

### US-ONB-21 · Assign a named person by availability
> As **HR Onboarding**, I want to find a support person and see availability in the time slot of the step, so that I choose the right person the first time.

- **AC-ONB-21.1** *Given* the step "Sign the contract" 13:30–14:30 on D0, *when* I choose "Choose a named person" and search, *then* the list shows department, role, and Free / Busy with the reason.
- **AC-ONB-21.2** *When* I choose a busy person, *then* a confirmation box names the busy time; the ticket is sent only when HR confirms.
- **AC-ONB-21.3** *When* I choose a person, *then* the ticket drawer (US-ONB-24) opens with the recipient filled in.
- **AC-ONB-21.4** *Given* the recipient has declined, *then* the step shows "Needs action", the reason, and the button "Choose another person".

F-ONB-18 · UC-ONB-14 · P-ONB-03, M-ONB-04, D-ONB-03 · INVEST ⚠ 8 SP, can be split (see INVEST)

### US-ONB-22 · Support person accepts or declines
> As a **support person** (session host, C&B, IT), I want to receive a ticket with complete information and accept it or decline with a reason, so that HR knows early when I cannot do it.

- **AC-ONB-22.1** *Given* a ticket sent to me, *then* I see the step, time, location, list of new hires, expected results, and acceptance deadline.
- **AC-ONB-22.2** *When* I decline, *then* a reason is mandatory; HR is notified at once.
- **AC-ONB-22.3** *Given* the acceptance deadline has passed, *then* I am reminded, then HR is informed (BR-ONB-17).

F-ONB-18 · UC-ONB-14 · P-ONB-09, P-ONB-10 · INVEST ⚠ depends on the M3 ticket screen

### US-ONB-23 · Department lead receives department tickets
> As a **back-office lead**, I want to receive tickets sent to the department and assign people, so that HR does not need to know who in the department is free.

- **AC-ONB-23.1** *Given* a ticket sent to IT, *then* it appears in the IT queue with the status "Sent, waiting for assignment".
- **AC-ONB-23.2** *When* I assign a person, *then* the step on the HR side becomes "Assigned · name".

F-ONB-18 · UC-ONB-14 · P-ONB-09 · INVEST ✅

### US-ONB-24 · Create a custom ticket
> As **HR Onboarding**, I want to write a ticket from a template or ask AI to summarize, and choose to send an email with it, so that the recipient has enough information and I still decide.

- **AC-ONB-24.1** *When* I click "Create a ticket for the department" or choose a person, *then* the drawer opens: recipient, acceptance deadline, sending method, subject, and a description prefilled from the template that matches the step.
- **AC-ONB-24.2** *When* I click "Ask AI to summarize", *then* the description contains the step information, list of new hires, requests per person, expected results, and documents; it has the label "Summarized by AI, check before sending".
- **AC-ONB-24.3** *Given* I choose "Ticket and email", *then* the recipients (department mailbox prefilled), CC, subject, and body (from the description or written by AI) appear.
- **AC-ONB-24.4** *Given* a missing subject or description or an invalid email, *when* I click create, *then* nothing is created; the field with the error receives focus.
- **AC-ONB-24.5** *When* the ticket is created, *then* the step shows the ticket code, sending method, author, and the button "View content"; the ticket and email enter "Exported".
- **AC-ONB-24.6** No ticket or email is sent before HR clicks the send button (AI-1).

F-ONB-21 · UC-ONB-15 · D-ONB-03 · INVEST ⚠ 8 SP, split: template / AI / email

### US-ONB-25 · Mark expected results as done
> As the **assigned party** (IT, Administration, manager…), I want to mark each result of the step as done, so that HR knows the work is finished without asking.

- **AC-ONB-25.1** *Given* the result "Create email, HRM account, VPN" assigned to IT, *when* IT marks it as done, *then* the system records "Done · person · IT · time".
- **AC-ONB-25.2** *When* HR marks it as done for someone else, *then* the role is recorded as "HR".
- **AC-ONB-25.3** *When* HR removes the done mark, *then* the result is open again and a log entry exists.
- **AC-ONB-25.4** *When* the assigned party changes, *then* the label changes; a change between "New hire" and another party clears the done status.
- **AC-ONB-25.5** The top of the step shows "Results x/y".

F-ONB-20 · UC-ONB-16 · P-ONB-03, P-ONB-10 · INVEST ✅

### US-ONB-26 · The new hire confirms own part
> As a **new hire**, I want to confirm my own items (laptop received, sign-in works, handbook read), so that HR does not have to ask again.

- **AC-ONB-26.1** *Given* a result assigned to "New hire" in a process with 3 people, *then* each person is tracked separately; the result is done when all 3 have confirmed.
- **AC-ONB-26.2** *When* I confirm on the portal, *then* HR sees my name as confirmed with the time.
- **AC-ONB-26.3** *Given* a result assigned to another party, *when* I click "Received", *then* the confirmation of the new hire is recorded; the party in charge must still finish its part (waits for Q-29).

F-ONB-20 · UC-ONB-16 · P-ONB-12 · INVEST ⚠ depends on the portal (US-ONB-05)

### US-ONB-29 · Publish a process with a check
> As **HR Onboarding**, I want the system to check the plan before publishing, so that no incomplete plan is sent.

- **AC-ONB-29.1** *Given* a person without a job title, a step without a location, or a declined step, *when* I click Publish, *then* a list of errors appears and nothing is published (BR-ONB-16).
- **AC-ONB-29.2** *Given* a valid plan, *when* I confirm, *then* unsent tickets are sent, the new hire portal opens, a case per person is created, and the process becomes "Running".
- **AC-ONB-29.3** *Given* a running process, *then* the button changes to "Update the plan" and only the changes are sent.

F-ONB-16 · UC-ONB-13 · P-ONB-03, M-ONB-03 · INVEST ✅

## 3. Case, documents, letters

### US-ONB-07 · Prefill from OCR
> As **HR Admin**, I want data prefilled from documents and to review only what is uncertain, so that I type less.

- **AC-ONB-07.1** *Given* submitted documents, *then* high-confidence fields are filled in; fields below the threshold are empty with a suggestion and the image area (BR-DOC-02).
- **AC-ONB-07.2** Identity fields always need confirmation, even with high confidence (BR-DOC-03).

F-ONB-06 · UC-ONB-05 · P-ONB-06 · INVEST ⚠ depends on US-ONB-06, Q-06, Q-15

### US-ONB-08 · Mismatch warnings
> As **HR Admin**, I want a warning when documents do not match, so that I do not accept a wrong case.

- **AC-ONB-08.1** *Given* a date of birth on the Citizen ID card that differs from the personal résumé, *then* there is a flag "Mismatch" that names both sources.
- **AC-ONB-08.2** The case cannot be accepted while a flag is open; resolving it requires a note on the solution (BR-DOC-04).

F-ONB-06 · UC-ONB-05 · P-ONB-06 · INVEST ✅

### US-ONB-09 · Verify originals
> As **HR Admin**, I want to record that the original was verified, so that there is evidence and documents are returned as required.

- **AC-ONB-09.1** *When* I mark "Original verified", *then* the person and time are stored.
- **AC-ONB-09.2** For a document that may not be kept, it is mandatory to record "Original returned" (BR-DOC-06).

F-ONB-07 · UC-ONB-06 · P-ONB-06 · INVEST ✅

### US-ONB-10 · Prepared letters
> As **HR Onboarding**, I want prepared onboarding letters, so that I only check and send.

- **AC-ONB-10.1** *Then* the name, position, date and time, location, and welcoming person are filled in from the process.
- **AC-ONB-10.2** The part changed by AI has the label "AI suggestion"; the letter goes out only when HR clicks Send (BR-ONB-10).
- **AC-ONB-10.3** Without a location or welcoming person, the letter cannot be sent.

F-ONB-08 · UC-ONB-07 · P-ONB-04 · INVEST ✅

## 4. Experience of the parties

### US-ONB-04 · Know the D-1 readiness
> As **HR Onboarding**, I want to know one day before D0 whether each person is ready, so that I can act in time.

- **AC-ONB-04.1** *Given* D-1, *then* each person shows Ready / Not ready with the open required tasks and who holds them (BR-ONB-06).
- **AC-ONB-04.2** Expected results of steps before D0 count toward the readiness conditions.

F-ONB-13, 20 · UC-ONB-10 · P-ONB-01 · INVEST ⚠ depends on US-ONB-02, 25

### US-ONB-05 · The new hire knows the day-one information
> As a **new hire**, I want to know before day one where to go, when, whom to meet, and what to bring, so that I am not lost.

- **AC-ONB-05.1** *Given* a published process, *then* the portal shows the time, location, welcoming person, parking place, paper copies to bring, and the first-week schedule.
- **AC-ONB-05.2** The section "For you only" shows only my own values.

F-ONB-05 · UC-ONB-07 · P-ONB-12, P-ONB-16 · INVEST ✅

### US-ONB-06 · Submit digital copies of documents
> As a **new hire**, I want to submit digital copies in advance, so that day one is not wasted.

- **AC-ONB-06.1** Consent to data processing is required before a document is uploaded (BR-DOC-01).
- **AC-ONB-06.2** *When* I upload a Citizen ID photo, *then* the type is recognized and the extracted data is shown for me to check and correct; I see which documents are missing.
- **AC-ONB-06.3** For a blurred photo or a wrong type, a new upload is requested.

F-ONB-05, 06 · UC-ONB-04 · P-ONB-13 · INVEST ⚠ 8 SP; depends on Q-04, Q-15

### US-ONB-11 · Integration plan template
> As a **direct manager**, I want a template for the integration plan, so that I can prepare quickly for a new hire.

- **AC-ONB-11.1** *Then* the template contains an introduction session, department policies, documents, a buddy, and a 30-60-90 plan; it is saved before D-1.
- **AC-ONB-11.2** If it is not saved by D-1, a reminder is sent, then the department head is informed.

F-ONB-11 · UC-ONB-09 · P-ONB-19 · INVEST ✅

### US-ONB-12 · The new hire sees the plan
> As a **new hire**, I want to see the plan for the coming days, so that I know what I need to do.

- **AC-ONB-12.1** *Given* the manager has saved the plan, *then* the portal shows the first-week schedule, the 30-60-90 goals, the buddy, and the documents to read.

F-ONB-11 · UC-ONB-09 · P-ONB-16 · INVEST ⚠ depends on US-ONB-11

### US-ONB-13 · Orientation attendance, assign the quiz
> As **HR / L&D**, I want to take attendance and assign the quiz, so that I know who took part.

- **AC-ONB-13.1** *Given* 8 people, *when* 7 are marked present, *then* 7 people receive the quiz with a deadline; the absent person is scheduled for the next session.

F-ONB-09, 10 · UC-ONB-08 · P-ONB-07 · INVEST ✅

### US-ONB-14 · Take the quiz
> As a **new hire**, I want to take the quiz and know the result, so that I complete my integration.

- **AC-ONB-14.1** *Given* a passing score of 80%, *when* I get 7/10, *then* I am told that I did not pass and may retake it; when I pass, the task completes automatically (BR-ONB-13).

F-ONB-10 · UC-ONB-08 · P-ONB-18 · INVEST ⚠ depends on the LMS (Q-16)

### US-ONB-17 · Read and confirm policies
> As a **new hire**, I want to read and confirm policies in the system, so that there is a record that I read them.

- **AC-ONB-17.1** Until the document is opened, I cannot click "Read and understood"; when I click, the time is stored.

F-ONB-05 · UC-ONB-04 · P-ONB-15 · INVEST ✅

### US-ONB-31 · Discuss on the shared tracking screen
> As **HR, new hire, back office, or manager**, I want to see progress and discuss in one place, so that I do not ask through many channels.

- **AC-ONB-31.1** *Then* the screen shows the current phase, the tasks by party, and the pinned key information.
- **AC-ONB-31.2** The new hire does not see the internal channel.
- **AC-ONB-31.3** HR pins / unpins messages; pinned messages appear at the top for every party with permission.

F-ONB-24 · UC-ONB-18 · P-ONB-11 · INVEST ⚠ write permission of the back office is not decided

### US-ONB-32 · The new hire asks questions on the portal
> As a **new hire**, I want to ask quickly about the schedule, location, and contacts, so that I do not have to message HR.

- **AC-ONB-32.1** Answers come from the process data of the person asking, with a source; when there is no answer, a contact person is suggested.
- **AC-ONB-32.2** Questions about salary, evaluations, or data of other people are not answered.

F-ONB-25 · UC-ONB-18 · P-ONB-12 · INVEST ⚠ waits for Q-27 (contradicts BR-COM-04 if the old decision stands)

## 5. AI support

### US-ONB-19 · Import new hires from a source
> As **HR Onboarding**, I want to add new hires from eHiring, Excel, or scanned CVs, so that I do not type them.

- **AC-ONB-19.1** *When* I choose a source, *then* a table of extracted data appears; HR selects rows and clicks "Add".
- **AC-ONB-19.2** Low-confidence fields are left empty and marked; CVs are stored in the personal case, not in the shared library.
- **AC-ONB-19.3** People already in the process are skipped and reported.

F-ONB-23 · UC-ONB-17 · P-ONB-03, D-ONB-02 · INVEST ⚠ 8 SP, depends on Q-02

### US-ONB-30 · Assistant checks conflicts and makes proposals
> As **HR Onboarding**, I want the assistant to point out schedule conflicts and steps without a person and propose fixes, so that I review the plan quickly.

- **AC-ONB-30.1** *When* I request "check conflicts", *then* overlapping times, declined steps, and steps without tickets are listed; each row opens its step.
- **AC-ONB-30.2** Proposed changes (move a time, add a step) are applied only when HR clicks "Apply".

F-ONB-23 · UC-ONB-13 · P-ONB-03 · INVEST ⚠ waits for Q-27

### US-ONB-33 · Agent in checklist tasks
> As **HR Onboarding**, I want to call the agent inside a preparation task, so that it drafts, summarizes documents, or splits the task.

- **AC-ONB-33.1** *When* I type `/` in the task drawer, *then* this appears: `/soan`, `/tomtat`, `/viecnho`, `/email`.
- **AC-ONB-33.2** `/tomtat` when the task has no document, a message says that one must be attached.
- **AC-ONB-33.3** The result has an AI label and an Apply button; `/viecnho` adds subtasks to the checklist that inherit the assignee.

F-ONB-26 · UC-ONB-13 · D-ONB-01 · INVEST ✅

## 6. Traceability

### US-ONB-28 · Exported documents and their creator
> As **HR Onboarding**, I want to see every ticket, email, and AI text created in the process and who created it, so that I can explain it when there is a complaint.

- **AC-ONB-28.1** Tab "Exported" lists the type, name, creator (stated as "Written by AI · sent by HR" when AI was involved), time, and step.
- **AC-ONB-28.2** AI content enters "Exported" only when HR sends it or clicks Apply (BR-ONB-19).
- **AC-ONB-28.3** Clicking "View" opens the content read-only.

F-ONB-22 · UC-ONB-15 · P-ONB-03, M-ONB-05 · INVEST ✅
