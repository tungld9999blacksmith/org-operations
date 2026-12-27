# Scope V1 — Onboarding

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

Product name in the interface: **HRM · Onboarding** (module M1 of HRM).

## Problem

HR Onboarding needs one place to:

- plan onboarding by hour and by step, for one person or for a batch of people with the same start date (D0);
- assign each step to the right department or person, and know early who accepted and who declined;
- know which work is due soon and which is overdue before day one, without manual reminders;
- tell new hires what to submit, where to go, whom to meet, and what to bring;
- receive and review documents with OCR, AI checks, and verification of the originals;
- have evidence of who did what and when, and which document was written by whom (or by AI).

This is not a recruitment, payroll, asset warehouse, or LMS system. Onboarding receives offer data and only creates a reminder for the probation review.

| Who | Current problem | Consequence |
|---|---|---|
| HR Onboarding | Coordinates 4–6 departments by email, chat, and Excel; one file per person even in the same batch | Delays stay unknown until day one; repeated work |
| Back office (IT, Administration, Security, C&B) | Scattered requests, missing specifications, no formal way to accept or decline | Wrong or late work |
| Named support person | Assigned verbally; nobody checks availability | Conflicting schedules, noticed at the last minute |
| Direct manager | No integration framework | The new hire sits waiting on day one |
| New hire | Does not know what to submit, where to go, whom to meet | Poor experience |
| HR Admin | Manual entry, comparison by eye | Wrong identity data |

An **onboarding process** records: batch name, type (one person / several people), D0, status (Draft, Running, Completed), new hires, steps, preparation checklist, document library.

A **step** records: name, group (Before day one, Day one, First week), relative day D±n, start and end time or deadline, location, what the new hire must do, person in charge (department or person), values that differ per person, expected results, documents.

An **onboarding case** (one per new hire) records: new hire data, direct manager, documents, letters sent, D-1 readiness, log.

An **expected result** records: content, assigned party, who marked it as done, role, time; for work of the new hire, the confirmation of each person.

## Target V1 goals

| ID | Goal | Measure | Target |
|---|---|---|---|
| G1 | New hires are ready on day one | % of new hires with laptop, account, and badge before 09:00 on D0 | ≥ 95% |
| G2 | Complete and correct cases | % of cases with all required documents at D+7 | ≥ 90% |
| G3 | Less manual entry | % of OCR fields that need no correction | ≥ 80% |
| G4 | No work is forgotten | % of tasks and expected results done on time | ≥ 90% |
| G7 | Know early who does not accept work | % of steps with an accepted person in charge before D-3 | ≥ 95% |
| G8 | Fast planning | Time to plan and publish a batch of 5 people | ≤ 30 minutes |

The target V1 supports:

- Onboarding process for one person / several people; step timeline by D0; values per person; preparation checklist with assignees (P1).
- Assign a department or a person by availability; accept/decline tickets; custom tickets (template, AI summary, with email); expected results per step (P1).
- Time status calculated by the system (On time, Due soon, Overdue, Done on time, Done late); reminders, escalation; HR tracking board, D-1 readiness (P1).
- Ticket inbox for the back office and support people: accept, decline, assign within the department, mark as done, record asset codes (P1, on the M3 ticket platform).
- New hire portal: next task, document submission, policies, schedule; shared tracking screen for all parties (P2).
- OCR, AI checks, verification of originals (P2).
- Orientation, quiz, department integration plan, signature tracking (P3).
- AI drafts letters and tickets, summarizes documents, splits tasks (P1); assistant for data entry and planning (P2, waiting for Q-27).

## Non-goals

V1 does **not** include:

- Offers, salary negotiation, recruitment — only receives offer data (Q-02).
- Automatic permission setup in IT systems, asset warehouse management — V1 uses tickets and the Asset ledger (Q-09).
- Reading availability directly from Outlook/Teams — V1 uses the calendar entered in HRM (Q-28).
- Automatic sending of letters, automatic approval, automatic confirmation of valid documents (AI-1).
- AI calculating figures: dates, deadlines, and time status are calculated by code (AI-2).
- Online background checks (Q-05); legally valid digital signatures (Q-08).
- Writing integration course content (LMS / Training Course Studio, Q-16); probation review (separate ticket).
- A separate mobile app — the new hire portal is a responsive web page.

## Current prototype

| Component | Reality |
|---|---|
| Frontend | Static HTML prototype with sample data in the browser: [module by role](../prototype/module/index.html) with HR, shared tracking, new hire portal, back-office ticket inbox. The demo clock is fixed at 17/11/2026 |
| Backend | None yet |
| Database | None yet; the model in [05-data-model.md](05-data-model.md) is a design |
| Auth | None yet; the role is chosen in the dropdown "View as role" |
| Frontend React | `hrm/src/hrm-web`: ver-2 screens built with React 19, Tailwind v4, shadcn; sample data and demo clock as in the prototype. See [04-information-architecture.md](04-information-architecture.md#react-implementation-hrm-web) |
| Ticket (M3) | Separate prototype in `hrm/ticket`; no onboarding execution ticket type yet |
| Email, OCR, AI | Simulated in the page; no email is sent, no real OCR/AI is called |

## Target V1 architecture

```text
Web frontend (HR, back office, manager, new hire portal)
    → HTTPS / REST / JSON
HRM backend (Onboarding module + M3 ticket platform + shared services)
    → Relational database (schema hrm)
    → Encrypted file storage (document photos, documents)
    → OCR / AI service (behind the data masking layer)
    → Email, Teams (notifications)
```

The prototype only demonstrates the flow and the interface; in target V1 the backend handles all authorization, deadlines, and time status. Stack decided on 2026-11-22: ASP.NET Core API + React, PostgreSQL, one developer; see [ADR-001, 002, 004, 013–017](architecture/arc42/09-architecture-decisions.md).
