# Feature Catalog

> Design status: TARGET V1 with CURRENT PROTOTYPE status recorded separately
>
> Backend status (2026-12-27): every feature below has its API, except F-ONB-12 (signature tracking) and F-ONB-25 (questions and answers, waiting for Q-27). OCR (F-ONB-06) uses a fake adapter. The screens are not connected yet. See [api/README](./api/README.md#implementation-status).

The status column describes the current implementation as of 2026-12-27: the React prototype (`src/hrm-web`, mock data, not wired to the API) and the backend (`src/Modules/Onboarding`). Target V1 behavior is defined by the use cases, acceptance criteria, API contract, and architecture documents.

Status values: **Implemented Mock** = screen works on sample data only · **Partial** = part of the behavior exists · **Backend implemented** = API slices built and tested, UI still on mock data · **Backend partial** = some API slices built · **Not Started**.

UI product: **HRM · Onboarding**.

Feature codes follow the code system of the project (`F-ONB-xx`) to match older documents and the other modules. Release phases: P1 → P2 → P3 within V1.

| ID | Name | V1 | Phase | Status |
|---|---|---|---|---|
| F-ONB-01 | Onboarding templates | Yes | P1 | Backend implemented (`listTemplates`, `createTemplate`, `updateTemplate`; `createProcess` generates steps from the version in force — FEAT-ONB-006) · UI connected to the API in `VITE_API_MODE=http` |
| F-ONB-02 | Create onboarding cases (through a process) | Yes | P1 | Backend implemented (`publishProcess` opens one case per person; `getCase` follows it to `CLOSED`) · UI mock |
| F-ONB-03 | Multi-party preparation checklist | Yes | P1 | Backend implemented (`createPrepTask`, `updatePrepTask`) · UI mock |
| F-ONB-04 | Automatically created back-office tickets | Yes | P1 | Backend implemented (tickets are created when publishing, `createStepTicket`; asset codes go to the Assets ledger) · UI mock |
| F-ONB-05 | New hire portal | Yes | P2 | Backend implemented (`getMyPortal`, `recordConsent`, `uploadDocument`, `submitDocuments`, `acknowledgePolicy`) · portal accounts are a stand-in · UI mock |
| F-ONB-06 | OCR and AI document checks | Yes | P2 | Backend partial (threshold, checks, and review are implemented; **the OCR engine is a fake adapter**, see [ocr-integration](../../technical-notebook/backend/guide/ocr-integration.md)) · UI mock |
| F-ONB-07 | Compare originals with digital copies | Yes | P2 | Backend implemented (`verifyOriginalDocument`) · UI mock |
| F-ONB-08 | Letters and reminders | Yes | P1 | Backend implemented (`createMailDraft`, `sendMail`, reminder job; SMTP not tested against a real server) · UI mock |
| F-ONB-09 | Orientation and integration training | Yes | P3 | Backend implemented (`createSession`, `listSessions`, `recordAttendance`) · UI mock |
| F-ONB-10 | Quiz and tests | Yes | P3 | Backend partial (scores and attempts in `recordAttendance`; no online test) · UI mock |
| F-ONB-11 | Department integration plan | Yes | P3 | Backend implemented (`getIntegrationPlan`, `updateIntegrationPlan`) |
| F-ONB-12 | Signature tracking | Yes | P3 | Partial (list on the portal, mock only; no API operation) |
| F-ONB-13 | HR tracking board | Yes | P1 | Backend implemented (`getReadinessBoard`) · UI mock |
| F-ONB-14 | Change of start date, no-show | Yes | P1 (change of D0) · P3 (no-show) | Backend implemented (`changeProcessStartDate` moves deadlines and tickets and reports busy people; `removeProcessPerson` closes tickets and creates recovery tickets) · UI mock |
| F-ONB-15 | Close the case, hand over to probation | Yes | P3 | Backend implemented (`closeCase`, reminder for the probation review) |
| F-ONB-16 | Onboarding process for one / several people | Yes | P1 | Backend implemented (FEAT-ONB-001: `createProcess`, `updateProcess`, `getProcess`, `listProcesses`, `publishProcess`, add/edit new hires) · UI mock |
| F-ONB-17 | Step timeline (stepper) | Yes | P1 | Backend implemented (`createStep`, `updateStep`, `deleteStep`; the step shows the owner status) · UI mock |
| F-ONB-18 | Assign people in charge, accept/decline | Yes | P1 | Backend implemented (`listAssigneeAvailability`, `assignStep`; busy times come from HRM steps and tickets only — Q-28) · UI mock |
| F-ONB-19 | Values per person | Yes | P1 | Backend implemented (`setStepVariants`) · UI mock |
| F-ONB-20 | Expected results | Yes | P1 | Backend implemented (`createOutcome`, `completeOutcome`, `reopenOutcome`, `acknowledgeOutcome`) · UI mock |
| F-ONB-21 | Create custom tickets | Yes | P1 | Backend implemented (`createStepTicket`) · UI mock |
| F-ONB-22 | Import / export documents | Yes | P2 | Backend implemented (`uploadLibraryItem`, `listLibraryItems`, `listExportedDocuments`) · UI mock |
| F-ONB-23 | Assistant for data entry and planning | OPEN (Q-27) | P2 | Backend partial (`importProcessPeople`, `planCheck`; not tested with a real model) · UI mock |
| F-ONB-24 | Shared tracking screen | Yes | P2 | Backend implemented (`listTrackMessages`, `postTrackMessage`, `pinTrackMessage`) · UI mock |
| F-ONB-25 | Questions and answers on the new hire portal | No (Q-27) | — | Implemented Mock (removed if Q-27 keeps BR-COM-04) |
| F-ONB-26 | Agent in checklist tasks | Yes | P1 | Backend partial (`requestAiSuggestion`, `applyAiSuggestion`; not tested with a real model) · UI mock |
| F-ONB-27 | Time status, overdue | Yes | P1 | Backend implemented (steps, results, preparation tasks, tickets, cases) · UI mock |
| F-ONB-28 | Execution ticket inbox (back office, support people) | Yes | P1 | Backend implemented (ticket operations of `TicketManagement`) · UI mock |
| F-ONB-29 | Next task on the new hire portal | OPEN | P2 | Backend implemented (`nextStep` in `getMyPortal`) · UI mock |

## L1 Planning

### F-ONB-01 Onboarding templates

**Current prototype:** template screen in HR version v1, not moved to the v2 layout yet.

**Target V1:** standard steps and tasks by position, department, location, and contract type; versioned with an effective date; a new process generates steps from the template in force on the creation date (BR-ONB-02).

### F-ONB-16 Process onboarding

**Current prototype:** process list (All, Draft, Running, Completed); create for one person or several people; editor screen.

**Target V1:** one process for one person or for a batch with the same D0. Status Draft → Running → Completed. Publishing is possible only after the BR-ONB-16 check; publishing creates one case per person (F-ONB-02), sends the remaining tickets (F-ONB-04), and opens the portal.

- F-ONB-16.1 List: columns process, type, start date, new hires, number of steps, tickets accepted, overdue, status, updated.
- F-ONB-16.2 Editor: preparation checklist (dropdown) above the step timeline; the right column has import/export documents and the assistant.
- F-ONB-16.3 View as new hire; Save draft; Publish / Update plan.

### F-ONB-17 Step timeline

**Target V1:** horizontal numbered stepper, groups Before day one / Day one / First week; clicking a number opens the step content (scrolls separately). Each number shows the person in charge (accepted, waiting for a response, needs action) and the time status (mark "!" when overdue).

### F-ONB-19 Values per person

**Target V1:** a step with "differs per person" switched on has its own value table (equipment, logistics, documents, department); the ticket of the step always includes this table (BR-ONB-18).

### F-ONB-03 Preparation checklist

**Target V1:** HR preparation tasks before publishing; each task has an assignee (HR, a support party, or a new hire), a deadline by D0, notes, documents, and a linked step. The checklist header shows the number of overdue tasks.

## L2 Coordination

### F-ONB-18 Assign people in charge

**Target V1:** send a ticket to a department (the department lead assigns it) or to a named person by availability; warn when the person is busy; the recipient accepts, or declines with a reason; the default acceptance deadline is 17:00 on the next working day (BR-ONB-17).

### F-ONB-21 Create custom tickets

**Target V1:** drawer with recipient, acceptance deadline, delivery (ticket only / ticket with email), description from a template or an AI summary (labelled, edited by HR), attached expected results, table per person, documents. Email is sent only when HR clicks (BR-ONB-10).

### F-ONB-20 Expected results

**Target V1:** each step has a list of results, each assigned to one party; the assigned party, HR, or the new hire (for received items) marks it as done; person, role, and time are recorded; work assigned to "New hire" is tracked per person (BR-ONB-15).

### F-ONB-04 Back-office tickets and F-ONB-28 Execution ticket inbox

**Current prototype:** ticket inbox by role IT, Administration, C&B, L&D; tabs Mine / Department; filters Needs response, In progress, Done.

**Target V1:** execution tickets run on the M3 ticket platform. The recipient accepts/declines; the department lead assigns within the department; each result is marked as done; an equipment ticket needs an asset code before completion (BR-ONB-05); the result is written to the Asset ledger.

### F-ONB-14 Change of start date, no-show

**Target V1:** when D0 changes, every open deadline moves with it, people in charge are notified, and people who are busy at the new time are flagged (BR-ONB-03). No-show: remove the person, close open tickets, create recovery tickets (BR-ONB-12).

### F-ONB-27 Time status, overdue

**Current prototype:** badges on the stepper, step, result, checklist, process list, shared tracking, ticket inbox.

**Target V1:** the system calculates the status of steps, expected results, preparation tasks, and tickets: On time, Due soon, Overdue, Done on time, Done late. The status rolls up from step to process. The threshold for "Due soon" is configurable (BR-ONB-20).

## L3 Case and documents

- **F-ONB-06 OCR, AI checks:** extraction with a confidence per field; nothing is filled in below the threshold; mismatches, missing, and expired documents are flagged (BR-DOC-02…04).
- **F-ONB-07 Verify originals:** HR Admin marks "Original verified", record "Original returned" (BR-DOC-05, 06).
- **F-ONB-08 Letters, reminders:** welcome letter, day-one information; AI drafts, HR clicks send.
- **F-ONB-12 Signature tracking:** list of documents to sign, status, scan.

## L4 Experience of the parties

- **F-ONB-05 New hire portal:** to-dos, document submission, personal information, policies, schedule, contacts, contract, quiz. Temporary account (NFR-SEC-04).
- **F-ONB-29 Next task:** card with the time, place, whom to meet, what to bring, and the task after that; taken from the timeline and chosen by code. **Status:** OPEN — not confirmed as a requirement; added by the prototype.
- **F-ONB-24 Shared tracking screen:** 6 stages, work by party, pinned key information, shared / internal channel; the new hire does not see the internal channel.
- **F-ONB-25 Questions and answers on the portal:** contradicts BR-COM-04; waiting for Q-27. Proposed replacement: searchable FAQ.
- **F-ONB-09, 10, 11:** orientation (session schedule, attendance), quiz (passing score), department 30-60-90 integration plan.

## L5 AI support

- **F-ONB-26 Agent in checklist tasks:** `/soan`, `/tomtat`, `/viecnho`, `/email`; results have an Apply button.
- **F-ONB-23 Assistant for data entry and planning:** import new hires from eHiring, Excel, OCR, or a pasted list; check schedule conflicts; every change waits until HR clicks Apply. **Status:** OPEN (Q-27).

## L6 Control and traceability

- **F-ONB-13 Tracking board:** progress by case and by party; late work; D-1 readiness.
- **F-ONB-22 Import / export documents:** Imported (source, used in which step); Exported (tickets, emails, AI content; creator, AI flag) (BR-ONB-19).
- **F-ONB-15 Close the case:** check the conditions, create a reminder for the probation review (BR-ONB-14).
