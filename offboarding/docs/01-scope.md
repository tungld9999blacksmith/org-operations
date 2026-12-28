# Scope V1 — Offboarding

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

Product name in the interface: **HRM · Offboarding** (module M2 of HRM; shares the process engine, asset ledger, and ticket platform with Onboarding).

## Problem

From the moment a leaving event occurs until the case is closed, HR needs one single place to:

- calculate the last working day (LWD) with the correct notice period for the contract type and reason for leaving;
- create an LWD-based offboarding plan for one person or for a batch (contract expiry, downsizing);
- assign work handover, asset recovery, account locking, and clearance to the right parties, with due dates and evidence;
- know which tasks are due soon or overdue before the LWD and before the payment deadline of 14 working days;
- tell the leaver and the handover recipient what they must do;
- collect the settlement input, issue documents, and close the case with or without open items.

This is not a system for payroll, social insurance filing, disciplinary dismissal, or asset warehousing. Offboarding only collects input and tracks deadlines.

| Who | Current problem | Consequence |
|---|---|---|
| HR | Tracks in Excel; the LWD is calculated by hand; does not know which party has not confirmed | Wrong notice period, late payment |
| IT, Administration, Security | No recovery schedule tied to the LWD | Accounts still open after the LWD |
| Accounting, L&D | Clearance by email; silence is understood as "none outstanding" | Lost advances and training commitments |
| Manager, handover recipient | Verbal handover, no confirmation per item | Lost work, lost access to systems |
| Leaver | Does not know what to do, what to submit, or whom to meet on the last day | Poor experience, complaints |

**Offboarding case (process)** records: type (one person / several people), reason for leaving, LWD, status, leavers, LWD-based steps, preparation checklist, documents.

**Leaver** records: contract type, request date, notice period, earliest LWD, manager, source (approved request, manager proposal, manual entry).

**Handover** records: items, recipient, status (waiting for confirmation, questioned, accepted, returned), transfer sessions.

**Recovery** records: assets from the asset ledger, condition on receipt, accounts and locking time by LWD, email forwarding (time-limited).

**Clearance** records: department, "none outstanding" or outstanding items with their basis. **Final settlement** records: attendance up to the LWD, unused leave, confirmed deductions — all figures are calculated by code.

## Target V1 goals

| ID | Goal | Indicator | Target |
|---|---|---|---|
| GO1 | No access remains after the LWD | % of accounts locked by the end of the LWD | 100% |
| GO2 | Complete recovery | % of asset ledger items returned or recorded as outstanding at the LWD | ≥ 98% |
| GO3 | Payment within the legal deadline | % of cases whose settlement input is sent within 14 working days | 100% |
| GO4 | Handover is confirmed | % of cases with the manager’s handover confirmation before the LWD | ≥ 95% |
| GO5 | No task is forgotten | % of tasks and expected results done on time | ≥ 90% |

The target V1 supports:

- Resignation request, earliest LWD by contract (BR-OFB-01, 02), approval flow on the ticket platform, withdrawal.
- Offboarding case for one / several people by LWD and reason for leaving; steps generated from a template by reason; preparation checklist; assignment, custom tickets, expected results (same engine as Onboarding).
- Work handover confirmed item by item; asset recovery from the asset ledger; account locking schedule by LWD; clearance that never defaults to "none outstanding".
- Time statuses and overdue marks calculated by the system; payment deadline LWD + 14 working days.
- Leaver portal, handover screen for the recipient, shared progress screen by role.
- Settlement input, leaving document set, anonymous exit interview, closing a case with open items.

## Non-goals

V1 does **not** include:

- Disciplinary dismissal decisions (a separate process; offboarding only receives the result).
- Payroll and severance calculation; filing social insurance with the insurance agency.
- Automatic access revocation in IT systems (V1 uses tickets).
- Legally valid digital signatures (Q-08); evaluation of "eligible for rehire" (Q-12).
- AI calculating settlement figures, approving requests, or confirming clearance (AI-1, AI-2).

## Pending design decisions

The eight decisions raised by HR on 18/11/2026 are **not confirmed**; this document describes them as OPEN, and they are not in the V1 backlog.

| ID | Proposed decision | Impact | Open question |
|---|---|---|---|
| D-OFB-01 | Preceding step: a leaving proposal ticket created by the employee **or the manager**; approval generates the offboarding case | Extends F-OFB-01 | When does the leaver see a proposal created by the manager |
| D-OFB-02 | HR creates the case and assigns the back-office as in onboarding | Already in the prototype | — |
| D-OFB-03 | Documents that need a paper signature: export, sign, upload again as evidence | Extends F-OFB-08 | Which documents need paper; is electronic confirmation by both parties enough |
| D-OFB-04 | Project handover content is confidential; HRM records only the result, the recipient verifies | Changes F-OFB-03 and the handover screen | Keep the link or only a code; show the item name or not; drop the Jira/Teams/Outlook suggestions or not |
| D-OFB-05 | Pay out leave and remaining days through a configurable policy form, call an external Payroll API | Conflicts with NFR-INT-01 (V1 uses files) | V1 or P5; which Payroll system; approval level |
| D-OFB-06 | Asset return needs evidence from both the leaver and the receiving party (IT, HR, security) | Extends F-OFB-04 | Is the evidence a photo, a signature, or an electronic confirmation |
| D-OFB-07 | An AI agent reads the progress and guides the next task: time, place, whom to meet, what to do | New F-OFB-23 | Conflicts with BR-COM-04 (Q-27) |
| D-OFB-08 | The system checks time and shows overdue marks at each step | F-OFB-19 — already in V1 | Due soon threshold; working days or working hours; does an overdue item block closing the case |

## Current prototype

| Component | Reality |
|---|---|
| Frontend | Static HTML prototype: [module by role](../prototype/module/index.html) with HR (case list by LWD, editor), leaver portal, handover, shared progress. Fixed demo clock (HR 17/11/2026, shared progress 18/11/2026) |
| Frontend React | `hrm/src/hrm-web`: the ver-2 screens built in React with sample data. See [04-information-architecture.md](04-information-architecture.md#react-implementation-hrm-web) |
| Backend | None yet |
| Database | None yet; [05-data-model.md](05-data-model.md) is the design |
| Auth | None yet; the role is chosen in a dropdown |
| Payroll, Email, OCR, AI | Simulated in the page |
| Differs from pending decisions | The handover screen shows document links, system names, and suggestions from Jira/Teams/Outlook — may conflict with D-OFB-04 |

## Target V1 architecture

```text
Web frontend (HR, leaver, recipient, manager, back-office)
    → HTTPS / REST / JSON
HRM backend (Offboarding module + process engine + Ticket M3 + asset ledger + shared services)
    → Relational database (schema hrm)
    → Encrypted file storage (documents, evidence)
    → Email, Teams · Payroll (file in V1) · AI through the AI Gateway
```

The architecture is shared with Onboarding; the architecture decisions are in [arc42 section 9](architecture/arc42/09-architecture-decisions.md).
