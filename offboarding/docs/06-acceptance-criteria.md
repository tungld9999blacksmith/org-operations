# Acceptance Criteria — HRM · Offboarding V1

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

These criteria describe the target product behavior. Authorization and business rules must be enforced in the API, not only in the UI.

Each section `AC-UC-OFB-xx` has the same number as `UC-OFB-xx`. Error codes follow the [API contract](api/openapi.yaml). Execution ticket operations (`acceptTicket`, `declineTicket`, `dispatchTicket`, `completeTicket`) and AI operations (`requestAiSuggestion`, `applyAiSuggestion`) are shared and defined in the [Onboarding API](../../onboarding/docs/api/openapi.yaml).

## AC-UC-OFB-01 — Submit and approve a resignation request

- `createResignationRequest`, `withdrawResignationRequest` only `LEAVER` for their own request (when HR creates it on behalf, a basis is required and logged). `decideResignationRequest` only the approver of the current step; an approver who is the leaver → `403` (BR-OFB-03).
- `calculateEarliestLastWorkingDay` returns the earliest LWD by contract type: 45 days (indefinite term), 30 days (12–36 months), 3 working days (< 12 months), 0 (probation) (BR-OFB-01, 02). A desired date that is earlier while `agreedEarlier=false` → `422` `NOTICE_PERIOD_NOT_MET`.
- Approving the last step → `200`, the LWD is final, a request to create the case is generated for HR. Withdrawal agreed by the company → request `WITHDRAWN`, case (if any) `CANCELLED`, recovery tickets closed (BR-OFB-04).

## AC-UC-OFB-02 — Initiate the offboarding case

- Only `OFB_HR` may call `createOffboarding`.
- The leaver already has an open case → `409` `CASE_ALREADY_OPEN`.
- Success → `201`; each unreturned asset ledger item of the leaver becomes a recovery item; an item added by hand records who added it (BR-OFB-05).

## AC-UC-OFB-03 — Work handover

- `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`: `LEAVER` (own) or `LINE_MANAGER` on behalf. `respondHandoverItem`: only the recipient of the item. `confirmHandoverComplete`: only `LINE_MANAGER`. Otherwise → `403`.
- A question or return without content → `400`. `confirmHandoverComplete` while an item is not yet "Accepted" → `422` `HANDOVER_ITEMS_OPEN`.
- Success → the item status records the person and time; the leaver and the manager see questioned / returned items. **OPEN (D-OFB-04):** if confidentiality is confirmed, the API does not accept the field `link`, `details`.

## AC-UC-OFB-04 — Asset return

- `recordAssetReturn` only the assignee of the recovery ticket or the lead of the receiving department.
- Missing `condition` → `400`. An item that is already returned → `409`.
- Success → the asset ledger item has `returnedAt`, condition; `MISSING` / `DAMAGED` creates a request for Accounting without any calculated amount (BR-OFB-14). **OPEN (D-OFB-06):** evidence from both parties.

## AC-UC-OFB-05 — Access revocation

- `completeAccessRevocation` only the assigned IT staff; `requestMailForwarding` only `LINE_MANAGER`.
- Email forwarding without an expiry date or longer than 30 days (configurable) → `400` (BR-OFB-07).
- The locking ticket has `scheduledAt` = end of the LWD; changing the LWD → `scheduledAt` changes, IT is informed. An account not locked after the LWD → alert to HR and the IT department lead within ≤ 5 minutes (BR-OFB-06).

## AC-UC-OFB-06 — Clearance

- `submitClearance` only the requested department (Accounting, L&D, Administration, IT).
- An outstanding item without `amount` or `basis` → `400`.
- Success → the outstanding item goes into the settlement input. No answer when overdue → escalation; the status remains `NO_RESPONSE`, never `NONE_OUTSTANDING` (BR-OFB-08).

## AC-UC-OFB-07 — Settlement and documents

- `getSettlementInput` for `CB_STAFF`, `OFB_HR`; `LEAVER` sees only their own part after C&B finalizes it; other roles `403`. `sendSettlementInput` only `CB_STAFF`.
- While a clearance is `NO_RESPONSE` → `sendSettlementInput` returns `422` `CLEARANCE_INCOMPLETE`; an item with `DISPUTED` is separated and does not block (BR-OFB-09).
- Every figure (days worked, unused leave, deductions) is calculated by the backend and has a source (BR-OFB-12, 13). `issueOffboardingDocument` only `OFB_HR`; AI content must be applied by HR before it is issued.

## AC-UC-OFB-08 — Exit interview

- `recordExitInterview`: `OFB_HR` or `LEAVER` (own). `getExitInterviewReport`: only `OFB_HR`; `LINE_MANAGER` → `403`.
- The leaver declines → records `DECLINED`, does not block closing the case.
- The report is a summary only; groups of < 5 people are merged into "Other" (BR-OFB-16).

## AC-UC-OFB-09 — Close the case

- Only `OFB_HR` may call `closeOffboarding`.
- A condition of BR-OFB-15 is missing and `withOutstanding=false` → `422` `CLOSE_CONDITIONS_NOT_MET` with the list. `withOutstanding=true` without a person who follows up → `400`.
- Success → `CLOSED` or `CLOSED_WITH_OUTSTANDING`; the employee status changes; audited.

## AC-UC-OFB-10 — Create and publish a case by LWD

- Only `OFB_HR` may call `createOffboarding`, `addLeavers`, `createOffboardingStep`, `updateOffboardingStep`, `createOffboardingPrepTask`, `publishOffboarding`.
- `publishOffboarding` returns `422` `PUBLISH_VALIDATION_FAILED` when: a leaver has no reason, contract type, or manager; the LWD is earlier than the earliest LWD without an agreement; a step has no location; a step is declined (BR-OFB-19).
- Success → `RUNNING`; tickets are sent; the leaver portal and the handover screen open; every `dueAt` is calculated from the LWD.

## AC-UC-OFB-11 — Assign people in charge, create tickets

- `assignOffboardingStep`, `createOffboardingStepTicket` only `OFB_HR`. Ticket responses follow AC-UC-ONB-14 (shared).
- A busy person without `confirmBusy=true` → `409` `ASSIGNEE_BUSY`. A missing title or description, or an invalid email → `400`.
- Success → `201`; the ticket includes the leaver list and the expected results; Exported records the creator and the AI flag. Acceptance overdue → remind, inform HR (BR-OFB-20).

## AC-UC-OFB-12 — Expected results

- `completeOffboardingOutcome`: the assigned party, the department lead, `LEAVER` (own tasks), `OFB_HR` (recorded as on behalf). `reopenOffboardingOutcome`: only `OFB_HR`.
- Marking a done result again → `409`; reopening without a reason → `400`.
- Success → records the person, role, and time (BR-OFB-18); `timeStatus` becomes `DONE_ON_TIME` / `DONE_LATE`.

## AC-UC-OFB-13 — Shared progress, messages

- `getOffboardingTracker` returns data by role: `LEAVER`, `HANDOVER_RECEIVER` does not receive the internal channel, debts, settlement, or exit interview; an overdue task of another party is shown as "Behind schedule" to the leaver.
- `postOffboardingTaskProgress` only the task owner; % outside 0–100 → `400`; completing without a result when the task requires one → `400`.
- `postOffboardingMessage` to the channel `INTERNAL` by `LEAVER` → `403`; success → `201`, audit.

## AC-UC-OFB-14 — Track overdue items and intervene

- `listOffboardings` supports `?timeStatus=OVERDUE`; each step, result, task, and ticket has a `dueAt`, `timeStatus` calculated by the backend (BR-OFB-17).
- The case returns `paymentDueDate` = LWD + 14 working days; ≤ 3 working days left without the settlement input being sent → alert HR (BR-OFB-10).
- Remind the holder after 24 hours overdue, inform the department lead after 48 hours (configurable).

## AC-UC-OFB-15 — Change the LWD

- Only `OFB_HR` may call `changeLastWorkingDay`.
- An LWD in the past → `400`; earlier than the earliest LWD without an agreement → `422` `NOTICE_PERIOD_NOT_MET`; a closed case → `409`.
- Success → every unfinished due date, account locking time, and payment deadline is recalculated; the response lists people in charge who are busy in the new schedule; IT and the parties are informed.

## Definition of Ready for Step 7

A backend work item is ready only when it names its API operation, application service, repository dependencies, authorization and privacy rule, validation/error outcomes, time-status impact, and unit-test cases.
