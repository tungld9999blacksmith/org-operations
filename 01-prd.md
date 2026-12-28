# PRD — HR management business group (Onboarding, Offboarding, Ticket, Inspection)

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026
>
> Owner: @Tùng · Author: BA/HR (AI assisted with the draft)

[← Back to README](README.md)

## 1. Problem

| Who | Current problem |
|---|---|
| **HR** | Onboarding runs on email, chat and Excel files. For every new employee HR has to chase 4–6 departments. Nobody knows which task is late until the first day |
| **Back office** (IT, Administration, Security, C&B) | Requests arrive piecemeal and lack information (start date, position, machine configuration), with no clear due date |
| **Direct manager** | No induction framework: introductions, department policy, documents and the plan for the first days depend on each person |
| **New employee** | Does not know what to submit, what to sign, where to go, who to meet or where to park. No machine and no account on the first day |
| **HR (documents)** | Types in information from documents by hand and compares paper and digital copies by eye; easy to miss things and make mistakes |
| **Company (when an employee leaves)** | Assets are not fully recovered, accounts stay open after the leaving date, work is handed over incompletely, settlement and book closing are slow |

## 2. Goals and metrics

The metrics below are **proposed**; the baseline and thresholds must be agreed with HR (Q-01).

| # | Goal | Metric | Proposed threshold |
|---|---|---|---|
| G1 | New employees are ready to work on the first day | % of employees with a machine, account and card before 09:00 on D0 | ≥ 95% |
| G2 | Documents are complete and correct | % of cases with all required documents at D+7 | ≥ 90% |
| G3 | Less manual entry | % of document fields filled from OCR that HR does not have to correct | ≥ 80% |
| G4 | No task is forgotten | % of onboarding/offboarding tasks completed on time | ≥ 90% |
| G5 | Clean exit | % of offboarding cases with 100% of assets and access recovered on the last working day | 100% of access; ≥ 98% of assets |
| G6 | Settlement on time | % of cases paid within the statutory limit (14 working days) | 100% |

## 3. Users

| Role | Main work in the group |
|---|---|
| **HR Onboarding / HRBP** | Creates and coordinates cases, sends information, runs the orientation, checks documents |
| **HR Admin (documents)** | Compares OCR results, confirms paper copies |
| **C&B** | Contracts, social insurance, tax, settlement |
| **Back office**: IT, Administration, Security/Reception, Accounting | Receive and complete equipment tickets, recovery tickets and debt confirmations |
| **Direct manager / Department head** | Department induction plan; approves resignations; assigns the handover |
| **Buddy** | Supports the new employee in the first weeks |
| **New employee** | Submits documents, signs papers, attends the orientation, takes the quiz |
| **Leaving employee** | Submits the request, hands over, returns assets, signs the minutes |
| **Training (L&D)** | Induction training sessions, tests |
| **Inspection** | Handles reports of process violations |

## 4. Scope

### In-scope V1

| Module | Scope |
|---|---|
| **M1 Onboarding** | Onboarding templates and cases · multi-party checklist · automatically created back-office tickets · new employee portal (submit documents, read information, confirm) · OCR + AI check · paper copy comparison · emails and reminders · orientation, induction training, quiz · department induction plan · HR tracking board · no-show |
| **M2 Offboarding** | Resignation request and approval · offboarding case by reason for leaving · work handover · asset return · access revocation · debt confirmation (clearance) · leaving document set · collecting settlement input · exit interview · tracking board |
| **M3 Ticket** | Reuses the approval platform of spec v2.0 · adds the **execution ticket** type for the back office |
| **M4 Inspection** | Keeps UC-08 unchanged · adds report types related to onboarding/offboarding |

### Out-of-scope V1

- Recruitment (CV–JD matching, interviews, offers): another group.
- Assistant chat for employees: dropped at the 15/11 meeting.
- Background checks on social networks: waiting for Legal (Q-05).
- Calculating salary and allowances, filing social insurance: belongs to Payroll/C&B; the system only collects the input and tracks due dates.
- Legally binding digital signatures: V1 only tracks the signing status and stores the signed copy; integration with a digital signature provider comes in a later phase (Q-08).
- Asset inventory management: V1 has only an Asset ledger per employee and does not replace the asset management system.
- Induction course content: provided by the LMS / Training Course Studio; here we only assign courses and record results.

## 5. Main features

| Module | Feature | Details |
|---|---|---|
| M1 | 15 features `F-ONB-01…15` | [onboarding/01-requirements.md](onboarding/01-requirements.md) |
| M1 | Task catalog by party | [onboarding/02-checklist-catalog.md](onboarding/02-checklist-catalog.md) |
| M1 | OCR and AI document check | [onboarding/03-ocr-ai-check.md](onboarding/03-ocr-ai-check.md) |
| M2 | 12 features `F-OFB-01…12` | [offboarding/01-requirements.md](offboarding/01-requirements.md) |
| M3 | Approval platform, execution tickets | [ticket/README.md](ticket/README.md) |
| M4 | Inspection | [infringement/README.md](infringement/README.md) |

## 6. Proposed roadmap

| Phase | Content | Reason for the order |
|---|---|---|
| **P1** | Case – Template – Task engine · core Onboarding (F-ONB-01…04, 08, 13) · execution tickets | Solves the biggest pain: multi-party coordination |
| **P2** | New employee portal · OCR + AI check · paper copy comparison (F-ONB-05…07) | Depends on decisions about the confidence threshold and personal data law |
| **P3** | Orientation, quiz, department induction plan (F-ONB-09…12, 14, 15) | Needs the LMS / Training Course Studio |
| **P4** | Offboarding (F-OFB-01…12) | Reuses the engine and the Asset ledger, which already has data from P1 |
| **P5** | Integrations: digital signatures, asset system, IAM, Payroll | Depends on the infrastructure |

Ticket (M3) and Inspection (M4) follow their own existing roadmaps.

## 7. Dependencies

| Dependency | Needed for | If not available |
|---|---|---|
| Ticket platform (approval flow, SLA, audit log) | Execution tickets, approving resignation requests | P1 is not possible |
| Personnel records (employee master data, organization chart) | Approvers, direct managers, departments | Temporary manual entry |
| Offer data from recruitment (eHiring?) | Creating onboarding cases automatically | HR creates them by hand |
| OCR service / AI model | F-ONB-06, 07 | Postpone P2 |
| Email / notifications | Onboarding emails, due date reminders | P1 is not possible |
| LMS | Induction course, tests | Manual recording |
| Payroll | Settlement | File export |

## 8. Risks

| # | Risk | Level | Mitigation |
|---|---|---|---|
| R1 | Handling identity, health and background documents against personal data rules | High | Legal review before P2; explicit employee consent; mask sensitive data before sending it to AI (AI-5) |
| R2 | OCR is wrong but trusted | High | Confidence threshold; fields below the threshold are not filled automatically; HR confirms identity fields |
| R3 | The back office does not use the system and keeps working by chat | High | Tickets are the only channel with SLA tracking; lateness reports by department |
| R4 | Too many onboarding template variants | Medium | Base template + additions by position/location |
| R5 | Access is revoked too early or too late | High | Scheduled revocation tied to the last working day; when the date changes, the schedule changes with it |
| R6 | AI drafts emails or documents with wrong information | Medium | Data is filled from the template by code; AI only edits the wording; HR presses send |
| R7 | Overlap with existing tools (eHiring, ViVi, asset system) | Medium | Agree the boundaries in Q-02, Q-09 |

## 9. Conditions for finalizing the PRD

Answer the **Blocking** questions in [open-questions.md](open-questions.md).
