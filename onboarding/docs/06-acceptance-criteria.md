# Acceptance Criteria — HRM · Onboarding V1

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

These criteria describe the target product behavior. Authorization and business rules must be enforced in the API, not only in the UI.

Each section `AC-UC-ONB-xx` matches the number of `UC-ONB-xx`. Error codes follow the [API contract](api/openapi.yaml). Story-level Given/When/Then (`AC-ONB-xx.y`) are in [user-stories.md](../user-stories.md).

## AC-UC-ONB-01 — Manage onboarding templates

- Only `ONB_HR` may call `createTemplate`, `updateTemplate`; other roles get `403`.
- Name or effective date missing, or a step without a responsible party → `400` with an error per field. Same name + position + effective date → `409`.
- Saved → `201`/`200`, a new version is created; processes created earlier keep the old version (BR-ONB-02); audit entry `TEMPLATE_VERSIONED`.

## AC-UC-ONB-02 — Create onboarding cases

- Cases are created only in `publishProcess`; there is no separate operation to create a case.
- The new hire already has an open case → `publishProcess` returns `422` with the error `CASE_ALREADY_OPEN` for that person (BR-ONB-01).
- Published → each new hire has exactly one case with the status `PREPARING`; audit `CASE_CREATED`.

## AC-UC-ONB-03 — Carry out a back-office ticket

- Only the assignee or the lead of the receiving department may call `completeOutcome`, `postTicketProgress`, `completeTicket`; others `403`.
- An equipment ticket without an asset code for any new hire → `completeTicket` returns `422` `ASSET_CODE_REQUIRED` (BR-ONB-05). A ticket with open results of the own party → `422` `OUTCOMES_OPEN`.
- Success → `200`, ticket `DONE`, an Asset ledger entry per person, audit entry `TICKET_COMPLETED`; HR sees the updated step.

## AC-UC-ONB-04 — The new hire submits documents

- Only `NEW_HIRE` with their own case may call `uploadDocument`, `submitDocuments`; a case of someone else → `404` (its existence is not revealed). When HR or HR Admin submits for them, the audit entry says "on behalf".
- No consent record → `uploadDocument` returns `409` `CONSENT_REQUIRED` (BR-DOC-01). A file other than PDF/JPG/PNG, or > 10 MB → `400`.
- Success → `201`; OCR runs and returns the confidence of each field; a field below the threshold stays empty (BR-DOC-02); `submitDocuments` moves the documents to `SUBMITTED`.

## AC-UC-ONB-05 — HR Admin reviews documents

- Only `ONB_HR_ADMIN` may call `confirmDocumentField`, `acceptDocument`, `requestDocumentSupplement`; HR Onboarding only reads; AI has no permission.
- An unconfirmed identity field or an open flag `INCONSISTENT` → `acceptDocument` returns `422` `UNRESOLVED_FLAGS` (BR-DOC-03, 04). A supplement request without a reason → `400`.
- Success → the document is `ACCEPTED` or `NEEDS_SUPPLEMENT`; the original OCR value and the final value are stored (BR-DOC-11); every view of a photo is logged (NFR-SEC-03).

## AC-UC-ONB-06 — Verify originals

- Only `ONB_HR_ADMIN` may call `verifyOriginalDocument`; other roles `403`.
- The document is not `ACCEPTED` → `409`. Missing confirmation of "original returned" → `400` (BR-DOC-06).
- Success → `200`, the document is `ORIGINAL_VERIFIED`, with the person, the time, and the difference (if any).

## AC-UC-ONB-07 — Send onboarding information

- Only `ONB_HR` may call `sendMail`; `createMailDraft` returns a draft with `aiGenerated` when AI wrote it. The system never sends by itself (BR-ONB-10).
- Location or host missing in the day-one step → `422` `MISSING_FIRST_DAY_INFO`. Wrong format of a recipient address → `400`.
- Sent → `202`, the letter appears in Exported documents with the creator and the AI flag (BR-ONB-19); links in the letter contain no personal data (NFR-SEC-05).

## AC-UC-ONB-08 — Orientation and integration training

- `ONB_HR` and L&D (`SUPPORT_STAFF` of the L&D department) may call `createSession`, `recordAttendance`; other roles `403`.
- Assigning a new hire who is not in a running process → `400`. Session with the same room and time → `409`.
- Success → attendance is linked to the case; absent people are marked for the next session; a failed quiz opens a retake as configured (BR-ONB-13).

## AC-UC-ONB-09 — Department integration plan

- Only `LINE_MANAGER` of the new hire may call `updateIntegrationPlan`; the new hire, buddy, and HR only read through `getIntegrationPlan`.
- Check-in date outside the probation period → `400`.
- Success → `200`; the new hire sees the plan on the portal. No plan at D-1 → the manager is reminded, then the department head is informed.

## AC-UC-ONB-10 — Track and intervene

- `getReadinessBoard` returns only processes in the scope of the caller; `ONB_HR` sees all.
- Every step, result, preparation task, and ticket in a response has `timeStatus` ∈ `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` and `dueAt`, calculated by the backend with the server clock (BR-ONB-20).
- Overdue item → the holder is reminded after 24 hours, the department lead is informed after 48 hours; with fewer than 2 working days before D0, HR is informed at once (BR-ONB-07). D-1 readiness = every D-1 condition is done (BR-ONB-06).

## AC-UC-ONB-11 — Change the date, cancel onboarding

- Only `ONB_HR` may call `changeProcessStartDate`, `removeProcessPerson`; other roles `403`.
- New D0 in the past → `400`. Process `DONE` → `409`.
- D0 changed → every open deadline moves by working days (BR-ONB-03); the response lists people in charge who are busy at the new time; all parties are notified. Person removed → open tickets are closed and recovery tickets are created for issued items; the case is `CANCELLED` when recovery is done (BR-ONB-12).

## AC-UC-ONB-12 — Close the case

- Only `ONB_HR` may call `closeCase`.
- Required work is open or a required document is missing → `422` `CLOSE_CONDITIONS_NOT_MET` with the list (BR-ONB-14).
- Success → the case is `CLOSED`, a reminder for the probation review is created before the end of probation (BR-ONB-09); the process is `DONE` when every case is closed.

## AC-UC-ONB-13 — Plan and publish a process

- Only `ONB_HR` may call `createProcess`, `updateProcess`, `createStep`, `updateStep`, `setStepVariants`, `createPrepTask`, `publishProcess`.
- `publishProcess` returns `422` `PUBLISH_VALIDATION_FAILED` with a list of errors when: no new hire has a full name, job title, and department; a step has no location; a step is declined (BR-ONB-16).
- Success → `200`, process `RUNNING`; the remaining tickets are sent with the table per person (BR-ONB-18); the portal opens; cases are created (AC-UC-ONB-02). The AI conflict check only returns suggestions (`requestAiSuggestion`) and changes no data until `applyAiSuggestion`.

## AC-UC-ONB-14 — Assign the person in charge of a step

- `assignStep` only `ONB_HR`. `acceptTicket`, `declineTicket` only the named recipient; `dispatchTicket` only the lead of the receiving department. Wrong person → `403`.
- Choosing a person who is busy during the step without `confirmBusy=true` → `409` `ASSIGNEE_BUSY`. Declining without a reason → `400`. Responding to a closed ticket → `409`.
- Accepted / assigned → the step is `ACCEPTED` / `DEPT_ASSIGNED`. Declined → the step is `DECLINED` ("Needs action"), HR is informed. Acceptance overdue (default 17:00 on the next working day) → reminder, then HR is informed (BR-ONB-17).

## AC-UC-ONB-15 — Create a custom ticket

- Only `ONB_HR` may call `createStepTicket`.
- Subject, description, or recipient missing; `sendEmail=true` with a wrong email address → `400`.
- Success → `201`; the ticket (and the email, if chosen) is created; the entry in Exported records `createdBy`, `aiGenerated` (BR-ONB-19). An AI description enters the ticket only when HR clicks Create.

## AC-UC-ONB-16 — Expected results

- `completeOutcome`: the assigned party, the lead of that party, or `ONB_HR` (records `onBehalf=true`). `acknowledgeOutcome`: only `NEW_HIRE` for results assigned to "New hire" themselves. `reopenOutcome`: only `ONB_HR`. Otherwise → `403`.
- Marking a done result as done again → `409`. Reopening without a reason → `400`.
- Success → person, role, and time are recorded (BR-ONB-15); `timeStatus` becomes `DONE_ON_TIME` or `DONE_LATE`; the step is done when all results are done.

## AC-UC-ONB-17 — Import new hires from a source

- Only `ONB_HR` may call `importProcessPeople`, `addProcessPeople`.
- Wrong file format → `400`. Duplicate person (same email or citizen ID number) → skipped, returned in `skipped`.
- Success → `200` with the list of added people, the source, and low-confidence fields left empty (BR-DOC-02).

## AC-UC-ONB-18 — Discuss on the shared tracking screen

- `postTrackMessage` channel `INTERNAL` by `NEW_HIRE` → `403`; `listTrackMessages` does not return internal messages to the new hire. `pinTrackMessage` only `ONB_HR`.
- Empty message or > 2,000 characters → `400`.
- Success → `201`, the message is stored with the case and audited (BR-COM-03).

## Definition of Ready for Step 7

A backend work item is ready only when it names its API operation, application service, repository dependencies, authorization rule, validation/error outcomes, time-status impact, and unit-test cases.
