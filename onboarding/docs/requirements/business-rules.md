# Business Rules — HRM · Onboarding V1

> Design status: TARGET V1  
> Implementation status: NOT STARTED (the prototype simulates part of it)

Only rules confirmed by project documentation are catalogued here. Sources: [hrm/requirements/business-rules.md](../../../requirements/business-rules.md) (BR-ONB-01…14, BR-DOC, BR-COM) and [onboarding-prd.md](../../onboarding-prd.md) section 6 (BR-ONB-15…19, proposed). Legal must confirm the legal basis (Q-14). A number marked "configurable" is a parameter.

## BR-ONB-01 — One open case per new hire

- **Source:** Operations · AC-UC-ONB-02
- **Related US:** US-ONB-18
- **Related API:** `publishProcess`
- **Rule:** Each new hire has exactly one open onboarding case. No case is created without a start date, position, department, and direct manager.

## BR-ONB-02 — Templates by effective date

- **Source:** Operations · AC-UC-ONB-01
- **Related US:** US-ONB-01
- **Related API:** `createProcess`, `updateTemplate`
- **Rule:** Steps and tasks are generated from the template in force on the day the process is created. Changing a template does not affect running processes.

## BR-ONB-03 — Deadlines by working days relative to D0

- **Source:** Operations · AC-UC-ONB-11
- **Related US:** US-ONB-34
- **Related API:** `changeProcessStartDate`
- **Rule:** Deadlines are calculated in working days relative to D0. When D0 changes, every open deadline moves with it and the parties are notified.

## BR-ONB-04 — Not applicable needs a reason

- **Source:** Control
- **Related US:** US-ONB-27
- **Related API:** `updatePrepTask`
- **Rule:** A required task changes to "Not applicable" only when HR records a reason.

## BR-ONB-05 — Equipment tickets need complete results

- **Source:** Needed for recovery during offboarding · AC-UC-ONB-03
- **Related US:** US-ONB-03
- **Related API:** `completeTicket`
- **Rule:** An equipment ticket is "Completed" only when all result fields are filled in (asset code per person); the result is written to the Asset ledger.

## BR-ONB-06 — Ready for day one

- **Source:** Goal G1 · AC-UC-ONB-10
- **Related US:** US-ONB-04
- **Related API:** `getReadinessBoard`
- **Rule:** A case is "Ready for day one" when every item in the list of D-1 conditions ([checklist catalog section 7](../../02-checklist-catalog.md)) is done.

## BR-ONB-07 — Reminders and escalation

- **Source:** Ticket platform · AC-UC-ONB-10
- **Related US:** US-ONB-15
- **Related API:** (background job) · `getReadinessBoard`
- **Rule:** Overdue items: remind the holder after 24 hours, inform the department lead after 48 hours. With fewer than 2 working days before D0, inform HR at once (configurable).

## BR-ONB-08 — Sign the contract before starting work

- **Source:** Bộ luật Lao động 2019 (Labor Code 2019), Articles 13, 14
- **Related US:** US-ONB-05
- **Related API:** `getCase`
- **Rule:** The probation or labor contract must be signed before work starts; if no signature is recorded by D0, a warning is shown.

## BR-ONB-09 — Maximum probation period

- **Source:** Bộ luật Lao động 2019 (Labor Code 2019), Article 25
- **Related US:** US-ONB-40
- **Related API:** `closeCase`
- **Rule:** Probation must not exceed 180 days (enterprise managers), 60 days (college degree or higher), 30 days (intermediate level, technical workers, clerical staff), or 6 working days (other work). A reminder for the review is sent before the end.

## BR-ONB-10 — Only a person clicks send

- **Source:** AI-1 · AC-UC-ONB-07, 15
- **Related US:** US-ONB-10, 24
- **Related API:** `sendMail`, `createStepTicket`
- **Rule:** Letters, emails, and announcements are sent only when HR clicks send. The system fills in the letter data from the process.

## BR-ONB-11 — Permissions by position group

- **Source:** Least privilege
- **Related US:** US-ONB-02
- **Related API:** `createStepTicket`
- **Rule:** Access is granted by the permission group of the position; a permission outside the group needs a request by the manager and the consent of the system owner.

## BR-ONB-12 — Cancelling requires recovery

- **Source:** Control of assets and permissions · AC-UC-ONB-11
- **Related US:** US-ONB-16
- **Related API:** `removeProcessPerson`
- **Rule:** Cancelling onboarding closes every open ticket; each issued item creates a recovery ticket. The case is "Cancelled" only when the recovery tickets are done.

## BR-ONB-13 — Passing score of the quiz

- **Source:** Integration training · AC-UC-ONB-08
- **Related US:** US-ONB-13, 14
- **Related API:** `recordAttendance`
- **Rule:** The quiz has a passing score (configurable). A person who fails may retake it; after the allowed number of attempts, HR and the manager are informed.

## BR-ONB-14 — Conditions for closing a case

- **Source:** Operations · AC-UC-ONB-12
- **Related US:** US-ONB-40
- **Related API:** `closeCase`
- **Rule:** A case is closed only when every required task is done, no required document is missing, and the reminder for the probation review exists.

## BR-ONB-15 — Who may mark an expected result as done

- **Source:** Q-29 · AC-UC-ONB-16
- **Related US:** US-ONB-25, 26
- **Related API:** `completeOutcome`, `acknowledgeOutcome`, `reopenOutcome`
- **Status:** ACCEPTED (scope of the new hire waits for Q-29)
- **Rule:** A result is marked as done by the assigned party, by HR, or by the new hire (for items the new hire received). Person, role, and time are always recorded; HR acting for someone else is stated.

## BR-ONB-16 — Conditions for publishing

- **Source:** UC-ONB-13 · AC-UC-ONB-13
- **Related US:** US-ONB-29
- **Related API:** `publishProcess`
- **Status:** ACCEPTED
- **Rule:** A process is published only when at least one new hire has a full name, job title, and department; every step has a location; no step is declined.

## BR-ONB-17 — Acceptance deadline of a ticket

- **Source:** UC-ONB-14 · AC-UC-ONB-14
- **Related US:** US-ONB-21, 22
- **Related API:** `acceptTicket`, `declineTicket`, `dispatchTicket`
- **Status:** ACCEPTED
- **Rule:** A ticket to a named person must be accepted before the deadline (default 17:00 on the next working day, configurable). When it passes, a reminder is sent, then HR is informed.

## BR-ONB-18 — The table of values per person is part of the ticket

- **Source:** F-ONB-19 · AC-UC-ONB-13
- **Related US:** US-ONB-20
- **Related API:** `setStepVariants`, `createStepTicket`
- **Status:** ACCEPTED
- **Rule:** The values that "differs per person" are entered by HR or taken from the template of the position; the ticket of that step always includes the table of values per person.

## BR-ONB-19 — Exported documents record the creator

- **Source:** BR-COM-02 · AC-UC-ONB-15
- **Related US:** US-ONB-28
- **Related API:** `listExportedDocuments`
- **Status:** ACCEPTED
- **Rule:** An exported document records the creator and the flag "contains AI"; AI content enters Exported only when HR sends it or clicks Apply.

## BR-ONB-20 — Time status is calculated by the system

- **Source:** Request of 18/11/2026 ("the system checks the time and shows what is overdue") · AC-UC-ONB-10
- **Related US:** US-ONB-41
- **Related API:** every response with `timeStatus`; `getReadinessBoard`
- **Status:** OPEN (threshold)
- **Rule:** Every step, expected result, preparation task, and ticket has a deadline (`dueAt`) and a status: On time, Due soon, Overdue, Done on time, Done late. The backend calculates the status with the server clock and rolls it up from step to process; AI does not calculate it.
- **Execution:** Deadline of a step with times = its end time; step with only a deadline = 17:30 on that day. "Due soon" proposed: ≤ 1 working day left (items due on a day) or ≤ 2 hours left (items with a specific time); HR must confirm it, and whether it counts working days or working hours.

## BR-DOC-01 … BR-DOC-12 — Documents, OCR, AI check

| ID | Rule | Related US | Related API |
|---|---|---|---|
| BR-DOC-01 | Consent to data processing (naming OCR/AI) is required before a document is uploaded; the consent record is stored (Luật 91/2025/QH15 — Personal Data Protection Law; Nghị định 356/2025 — Decree 356/2025) | US-ONB-06 | `recordConsent`, `uploadDocument` |
| BR-DOC-02 | Fields below the confidence threshold are not filled in automatically | US-ONB-07, 19 | `uploadDocument`, `importProcessPeople` |
| BR-DOC-03 | Identity fields always need confirmation by HR Admin | US-ONB-07 | `confirmDocumentField` |
| BR-DOC-04 | A document is "Accepted" only when no Mismatch flag is open; resolving a flag needs a note on how it was resolved | US-ONB-08 | `acceptDocument` |
| BR-DOC-05 | Only HR Admin marks a document as valid and as "Original verified"; AI has no permission | US-ONB-09 | `verifyOriginalDocument` |
| BR-DOC-06 | Originals are not kept; record "Original returned" (Bộ luật Lao động 2019 — Labor Code 2019, Article 17) | US-ONB-09 | `verifyOriginalDocument` |
| BR-DOC-07 | Documents that may be deferred have a due date (proposed 30 days, configurable) | US-ONB-06 | `submitDocuments` |
| BR-DOC-08 | AI does not use the word "forged"; it shows "Check against the original" | US-ONB-08 | `getDocumentReview` |
| BR-DOC-09 | For health, only the conclusion fit/not fit is stored; medical conditions are not sent to AI | US-ONB-06 | `uploadDocument` |
| BR-DOC-10 | Changing information after acceptance needs proof and approval by HR Admin; the old value is kept | US-ONB-07 | `updateDocumentFields` |
| BR-DOC-11 | The original OCR value and the final value are both stored | US-ONB-07 | `confirmDocumentField` |
| BR-DOC-12 | Data of a candidate who does not join is deleted/kept by the required period (Q-07) | US-ONB-16 | `removeProcessPerson` |

## BR-COM-01 … BR-COM-04 — Shared (reference)

| ID | Rule | Notes |
|---|---|---|
| BR-COM-01 | AI-1…AI-5 of the ticket spec apply | |
| BR-COM-02 | AI content has the label "AI suggestion", buttons Apply / Skip, and a log | `requestAiSuggestion`, `applyAiSuggestion` |
| BR-COM-03 | Every action on cases, documents, and the Asset ledger writes the audit log | |
| BR-COM-04 | No assistant chat | **Contradicts the prototype** — Q-27 |
