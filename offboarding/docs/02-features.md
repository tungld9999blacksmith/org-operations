# Feature Catalog

> Design status: TARGET V1 with CURRENT PROTOTYPE status recorded separately

The status column describes the current prototype. Target V1 behavior is defined by the use cases, acceptance criteria, API contract, and architecture documents.

UI product: **HRM · Offboarding**.

Codes follow the project code system (`F-OFB-xx`). F-OFB-01…12 come from [01-requirements.md](../01-requirements.md#5-features); F-OFB-13…20 were added from the prototype; F-OFB-21…23 belong to pending decisions.

| ID | Name | V1 | Status |
|---|---|---|---|
| F-OFB-01 | Resignation request and approval (earliest LWD, withdrawal) | Yes | Partial (notice period calculated in the leaver drawer) |
| F-OFB-02 | Offboarding case generated from a template by reason, loads the asset ledger | Yes | Implemented Mock |
| F-OFB-03 | Work handover | Yes (content OPEN — D-OFB-04) | Implemented Mock |
| F-OFB-04 | Asset return | Yes (evidence OPEN — D-OFB-06) | Implemented Mock |
| F-OFB-05 | Access revocation by LWD | Yes | Implemented Mock |
| F-OFB-06 | Clearance | Yes | Implemented Mock |
| F-OFB-07 | Settlement input | Yes | Partial (payment deadline, table on the portal) |
| F-OFB-08 | Leaving document set | Yes (paper copy OPEN — D-OFB-03) | Partial |
| F-OFB-09 | Exit interview | Yes | Implemented Mock (leaver side) |
| F-OFB-10 | Notifications | Yes | Partial |
| F-OFB-11 | Tracking board | Yes | Implemented Mock |
| F-OFB-12 | AI support (summaries, pointing out open work) | Yes | Implemented Mock |
| F-OFB-13 | Case for one / several people by LWD, step timeline | Yes | Implemented Mock |
| F-OFB-14 | Assigning people in charge, custom tickets, expected results | Yes | Implemented Mock |
| F-OFB-15 | Preparation checklist | Yes | Implemented Mock |
| F-OFB-16 | Leaver portal | Yes | Implemented Mock |
| F-OFB-17 | Handover screen for the recipient | Yes | Implemented Mock |
| F-OFB-18 | Shared progress by role | Yes | Implemented Mock |
| F-OFB-19 | Time statuses, overdue marks | Yes | Implemented Mock |
| F-OFB-20 | Document import / export | Yes | Implemented Mock |
| F-OFB-21 | Leaving proposal created by the manager | OPEN (D-OFB-01) | Not Started |
| F-OFB-22 | Leave payout policy form, Payroll API call | OPEN (D-OFB-05) | Not Started |
| F-OFB-23 | Assistant that guides the next task | OPEN (D-OFB-07, Q-27) | Implemented Mock (assistant on the portal and the handover screen) |

## Initiation

### F-OFB-01 Resignation request and approval

**Current prototype:** the leaver drawer shows the contract type, notice period, and earliest LWD.

**Target V1:** form with reason and desired date; code calculates the notice period and earliest LWD (BR-OFB-01, 02); approval by level on the ticket platform; nobody approves their own request (BR-OFB-03); withdrawal before the LWD when the company agrees (BR-OFB-04).

### F-OFB-13 LWD-based case

**Current prototype:** case list (LWD, reason, leavers, results, accepted tickets, overdue, payment deadline, status); an editor like onboarding with an LWD-based stepper (Before the last day · LWD · After the last day).

**Target V1:** one case for one person or for a batch with the same LWD; steps generated from a template by reason for leaving (BR-OFB-05 loads the asset ledger); when the LWD changes, the recovery schedule, account locking tickets, and payment deadline are recalculated.

### F-OFB-14, F-OFB-15 Coordination and preparation

Same behavior as Onboarding F-ONB-18, 20, 21, 03: assign a department / person, accept / decline, ticket templates for recovery / account locking / clearance, expected results that someone marks as done, a preparation checklist with a performer for each task.

## Execution

- **F-OFB-03 Handover:** the leaver creates the list (work, documents, contacts, admin rights) and sends it to the recipient; the recipient confirms / questions / returns each item; the manager confirms completion. **OPEN (D-OFB-04):** if project content is confidential, HRM stores only the item code and the confirmation result, not links or detailed descriptions.
- **F-OFB-04 Asset return:** one ticket per asset from the asset ledger; record the condition; missing or damaged items go to Accounting, the system does not calculate compensation (BR-OFB-14). **OPEN (D-OFB-06):** evidence from both parties.
- **F-OFB-05 Access revocation:** the locking ticket has an execution time at the end of the LWD (BR-OFB-06); immediate leaving means immediate revocation; email forwarding must be requested by the manager and is time-limited (BR-OFB-07).
- **F-OFB-06 Clearance:** Accounting, L&D, Administration, and IT confirm "none outstanding" or record outstanding items with their basis; overdue answers escalate and never default to "none outstanding" (BR-OFB-08).

## Closing

- **F-OFB-07 Settlement input:** collects attendance up to the LWD, unused leave, and deductions with a basis; figures are calculated by code (BR-OFB-12, 13); sent to C&B / Payroll as a file (NFR-INT-01). Payment deadline LWD + 14 working days (BR-OFB-10).
- **F-OFB-08 Documents:** termination decision / notice, handover minutes, employment confirmation; AI drafts from templates, HR issues; signatures and the return of original documents are tracked (BR-OFB-11).
- **F-OFB-09 Exit interview:** question set, answers recorded; the summary report is anonymous, groups of < 5 people are not shown separately; a manager does not see the answers of their own employee (BR-OFB-16).
- **F-OFB-11 Tracking board, closing:** a case closes when the conditions of BR-OFB-15 are met; otherwise only "Close with open items" with a person who follows up.

## Experience of each party

- **F-OFB-16 Leaver portal:** tasks before the LWD, handover, assets and accounts, clearance, exit interview, last-day schedule, documents, settlement; leaving assistant (questions and answers, drafts) — the assistant waits for Q-27.
- **F-OFB-17 Handover screen:** confirm / question / return each item, transfer sessions with a schedule check, access to be transferred, report full receipt to the manager; AI summarizes and suggests questions.
- **F-OFB-18 Shared progress:** 6 stages; each party updates its progress and completes tasks with a result; clearance records outstanding items; shared / internal channel; debts, settlement, and exit interview are hidden from people without permission.

## Time, traceability, AI

- **F-OFB-19 Time statuses:** On time, Due soon, Overdue, Done on time, Done late for steps, results, prep tasks, and tickets; rolled up to the case; the leaver sees "Behind schedule" instead of "Overdue" for tasks of other parties (BR-OFB-17).
- **F-OFB-20 Document import / export:** like F-ONB-22.
- **F-OFB-12 AI:** summarizes the handover, points out open work, assets, and access; drafts documents; explains settlement figures; does not calculate and does not confirm.
