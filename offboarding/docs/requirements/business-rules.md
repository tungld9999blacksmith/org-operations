# Business Rules — HRM · Offboarding V1

> Design status: TARGET V1  
> Implementation status: NOT STARTED (the prototype simulates a part)

Only rules confirmed by project documentation are catalogued here. Source: [hrm/requirements/business-rules.md](../../../requirements/business-rules.md) section 3 (BR-OFB-01…16). BR-OFB-17…20 are rules of the engine shared with Onboarding (BR-ONB-15…17, 20), applied to offboarding. The legal basis must be confirmed by Legal (Q-14).

## BR-OFB-01 — Earliest LWD by notice period

- **Source:** Labor Code 2019 Art. 35 · AC-UC-OFB-01
- **Related US:** US-OFB-01
- **Related API:** `calculateEarliestLastWorkingDay`, `createResignationRequest`
- **Rule:** Earliest LWD: 45 days (indefinite-term contract), 30 days (12–36 month contract), 3 working days (contract under 12 months). An earlier date needs an agreement by both parties. Special industries follow their own regulations.

## BR-OFB-02 — No notice during probation

- **Source:** Labor Code 2019 Art. 27
- **Related US:** US-OFB-01
- **Related API:** `calculateEarliestLastWorkingDay`
- **Rule:** During probation, each party may cancel the agreement without notice.

## BR-OFB-03 — No self-approval

- **Source:** BR-01 (spec ticket) · AC-UC-OFB-01
- **Related US:** US-OFB-02
- **Related API:** `decideResignationRequest`
- **Rule:** Nobody approves their own resignation request.

## BR-OFB-04 — Withdrawal

- **Source:** Labor Code 2019 Art. 38
- **Related US:** US-OFB-13
- **Related API:** `withdrawResignationRequest`
- **Rule:** A request may be withdrawn before the LWD if the company agrees. Withdrawal cancels the case, closes the recovery tickets, and leaves access unchanged.

## BR-OFB-05 — Recovery list from the asset ledger

- **Source:** Control · AC-UC-OFB-02
- **Related US:** US-OFB-03
- **Related API:** `createOffboarding`, `listReturnItems`
- **Rule:** The recovery list comes from the asset ledger; an item added by hand records who added it.

## BR-OFB-06 — Access revoked no later than the end of the LWD

- **Source:** Information security · AC-UC-OFB-05
- **Related US:** US-OFB-06, 07
- **Related API:** `listAccessRevocations`, `completeAccessRevocation`
- **Rule:** Access is revoked no later than the end of the LWD; immediate leaving means immediate revocation. If access is still open after the LWD, HR and IT are alerted.

## BR-OFB-07 — Time-limited email forwarding

- **Source:** Information security
- **Related US:** US-OFB-06
- **Related API:** `requestMailForwarding`
- **Rule:** Keeping / forwarding email after the LWD must be requested by the manager, is time-limited, and is logged.

## BR-OFB-08 — Clearance never defaults to "none outstanding"

- **Source:** Control · AC-UC-OFB-06
- **Related US:** US-OFB-08
- **Related API:** `submitClearance`
- **Rule:** An overdue clearance without an answer escalates; it never defaults to "none outstanding".

## BR-OFB-09 — Deductions must have a basis

- **Source:** Labor Code 2019 Art. 102, 129
- **Related US:** US-OFB-09
- **Related API:** `getSettlementInput`, `sendSettlementInput`
- **Rule:** A deduction must have a basis (supporting document, regulation, signed commitment) and the leaver can see it. A disputed item is separated.

## BR-OFB-10 — Payment within 14 working days

- **Source:** Labor Code 2019 Art. 48 · AC-UC-OFB-14
- **Related US:** US-OFB-10
- **Related API:** `getOffboarding`, `listOffboardings`
- **Rule:** Full payment within 14 working days of the termination date (in special cases no more than 30 days). The system counts the deadline and alerts when 3 days are left.

## BR-OFB-11 — Confirm social insurance, return original documents

- **Source:** Labor Code 2019 Art. 48
- **Related US:** US-OFB-11
- **Related API:** `issueOffboardingDocument`
- **Rule:** The company completes the confirmation of the social and unemployment insurance contribution period and returns it together with any original documents it holds.

## BR-OFB-12 — Pay out unused leave

- **Source:** Labor Code 2019 Art. 113
- **Related US:** US-OFB-09
- **Related API:** `getSettlementInput`
- **Rule:** Unused annual leave is paid out on leaving. The number of days is calculated by code.

## BR-OFB-13 — Settlement figures calculated by code / Payroll

- **Source:** AI-2
- **Related US:** US-OFB-09
- **Related API:** `getSettlementInput`
- **Rule:** Settlement figures are calculated by code / Payroll. AI only explains them.

## BR-OFB-14 — Missing or damaged assets

- **Source:** Labor Code 2019 Art. 129 · AC-UC-OFB-04
- **Related US:** US-OFB-25
- **Related API:** `recordAssetReturn`
- **Rule:** Record the condition; Accounting and the authorized person determine the compensation by regulation. The system does not calculate it.

## BR-OFB-15 — Conditions for closing a case

- **Source:** Operations · AC-UC-OFB-09
- **Related US:** US-OFB-23
- **Related API:** `closeOffboarding`
- **Rule:** "Closed" when: the manager has confirmed the handover, every recovery ticket is done or recorded as outstanding, clearance is complete, the settlement input has been sent, and documents have been issued. Otherwise only "Close with open items" with a person who follows up.

## BR-OFB-16 — Anonymous exit interview

- **Source:** Confidentiality, honest feedback · AC-UC-OFB-08
- **Related US:** US-OFB-12
- **Related API:** `getExitInterviewReport`
- **Rule:** Reports are summaries only; groups of < 5 people are not shown separately (configurable). A direct manager does not see the answers of their own employee.

## BR-OFB-17 — Time statuses calculated by the system

- **Source:** Decision D-OFB-08 (18/11/2026) · BR-ONB-20
- **Related US:** US-OFB-21
- **Related API:** every response with `timeStatus`; `listOffboardings`
- **Status:** OPEN (threshold; does overdue block closing the case)
- **Rule:** Steps, results, prep tasks, and tickets have a `dueAt` calculated from the LWD and a status On time, Due soon, Overdue, Done on time, or Done late; rolled up to the case. For the leaver, an overdue task of another party is shown as "Behind schedule".
- **Execution:** Proposed Due soon threshold ≤ 1 working day / ≤ 2 hours (tasks with a time); configurable.

## BR-OFB-18 — Who may mark an expected result as done

- **Source:** BR-ONB-15 · AC-UC-OFB-12
- **Related US:** US-OFB-16
- **Related API:** `completeOffboardingOutcome`, `reopenOffboardingOutcome`
- **Status:** ACCEPTED
- **Rule:** The assigned party, HR, or the leaver (own tasks) marks it as done; the person, role, and time are recorded; HR marking on behalf is stated clearly; only HR reopens.

## BR-OFB-19 — Conditions for publishing a case

- **Source:** UC-OFB-10 · AC-UC-OFB-10
- **Related US:** US-OFB-14
- **Related API:** `publishOffboarding`
- **Status:** ACCEPTED
- **Rule:** Publish when every leaver has a reason, contract type, and manager; the LWD is not earlier than the earliest LWD unless there is an agreement; every step has a location; no step is declined.

## BR-OFB-20 — Ticket acceptance deadline

- **Source:** BR-ONB-17 · AC-UC-OFB-11
- **Related US:** US-OFB-15
- **Related API:** `acceptTicket`, `declineTicket` (shared)
- **Status:** ACCEPTED
- **Rule:** A ticket sent to a specific person must be accepted before 17:00 on the next working day (configurable); when overdue, the person is reminded, then HR is informed.

## Pending decisions (not rules yet)

| ID | Proposal | Status |
|---|---|---|
| D-OFB-01 | A manager may create a leaving proposal; approval generates a case | OPEN |
| D-OFB-03 | Documents signed on paper must be uploaded as evidence | OPEN |
| D-OFB-04 | HRM does not store project handover content; only the confirmation result | OPEN |
| D-OFB-05 | Leave payout by policy form, sent to Payroll through an API | OPEN — conflicts with NFR-INT-01 |
| D-OFB-06 | Asset return needs evidence from both parties | OPEN |
| D-OFB-07 | AI assistant that guides the next task | OPEN — conflicts with BR-COM-04 (Q-27) |

BR-COM-01…04 (AI, AI label, audit, no chat) apply as in [Onboarding](../../../onboarding/docs/requirements/business-rules.md).
