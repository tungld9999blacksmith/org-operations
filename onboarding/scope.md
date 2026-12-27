# M1 — Onboarding: Scope

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Back to README](../README.md) · [Onboarding PRD](onboarding-prd.md) · [User stories](user-stories.md) · [INVEST](invest-requirements.md) · [Information architecture](information-architecture.md) · [Original requirements](01-requirements.md)

## 1. Problem

| Who | Current problem | Consequence |
|---|---|---|
| **HR Onboarding** | Coordinates 4–6 departments for each new hire by email, chat, and Excel. There is no shared plan by time and step | Late work is unknown until day one; reminders are manual |
| **HR Onboarding** (batch of several people) | One file per person, even with the same start date and the same orientation session | Repeated work, different schedules within one batch |
| **Back office** (IT, Administration, Security, C&B) | Receives scattered requests without laptop configuration, uniform size, or date and time; no formal way to accept or decline | Wrong or late work; HR does not know who holds the task |
| **Named support person** (session host, C&B for contract signing) | Assigned verbally, nobody checks availability first | Schedule conflicts found at the last minute |
| **Direct manager** | Has no integration framework, does not know what the new hire has received | The new hire waits on day one |
| **New hire** | Does not know what to submit, where to go, whom to meet, what to bring; has nowhere to ask | No laptop or account on day one; poor experience |
| **HR Admin** | Types data from documents, compares by eye | Wrong or missing identity data |
| **Control** | No evidence of who did what and when, or who wrote documents and letters | Hard to trace when there is a complaint (M4) |

## 2. Top-down breakdown

From **vision → goals → capabilities → features**; detailed functions are in the [PRD](onboarding-prd.md), stories in [user-stories.md](user-stories.md). Backend design, data model, API, and C4 architecture are **not part of** this document set.

**Level 0 — Vision.** Every new hire, alone or in a batch, has a clear plan by time; every party knows what to do, whether it was accepted, and whether it is done; HR steps in only when there is a risk.

**Level 1 — Goals:** G1, G2, G3, G4, G7, G8 (table in section 3).

**Level 2 — Capabilities**

```text
M1 Onboarding
├── C1 Plan by batch (Plan)                      → G8
├── C2 Coordinate and commit (Coordinate)       → G1, G4, G7
├── C3 Case and documents (Document)            → G2, G3
├── C4 Experience of each party (Experience)    → G1
├── C5 Controlled AI support (Assist)            → G3, G8
└── C6 Track and trace (Control)                 → G4
```

**Level 3 — Features**

| Capability | Features | Scope |
|---|---|---|
| C1 | F-ONB-01 Templates · F-ONB-03 Preparation checklist · F-ONB-16 Process · F-ONB-17 Step timeline · F-ONB-19 Values per person | V1 · P1 |
| C2 | F-ONB-04 Back-office tickets · F-ONB-18 Assign, accept/decline · F-ONB-20 Expected results · F-ONB-21 Create a custom ticket | V1 · P1 |
| C2 | F-ONB-14 Date change, no-show | V1 · P3 |
| C3 | F-ONB-06 OCR, AI check · F-ONB-07 Paper copy check | V1 · P2 |
| C3 | F-ONB-08 Letters, reminders | V1 · P1 |
| C3 | F-ONB-12 Signing tracking | V1 · P3 |
| C4 | F-ONB-05 New hire portal · F-ONB-24 Shared tracking screen | V1 · P2 |
| C4 | F-ONB-09, 10, 11 Orientation, quiz, department plan | V1 · P3 |
| C4 | F-ONB-25 Q&A on the portal | Proposed · waits for Q-27 |
| C5 | F-ONB-26 Agent in checklist tasks | V1 · P1 |
| C5 | F-ONB-23 Data entry and planning assistant | V1 · P2 · waits for Q-27 |
| C6 | F-ONB-13 Tracking board · F-ONB-15 Close the case · F-ONB-22 Imported/exported documents | V1 · P1–P3 |

**Level 4 — Screens and flows:** [information-architecture.md](information-architecture.md).

## 3. Target V1 — Goals

The figures are **proposals** until HR confirms the baseline (Q-01).

| # | Goal | Metric | V1 threshold | Contributing features |
|---|---|---|---|---|
| G1 | New hires are ready to work on day one | % of new hires with laptop, account, and badge before 09:00 on D0 | ≥ 95% | F-ONB-03, 04, 13, 17, 18, 20 |
| G2 | Complete and correct cases | % of cases with all required documents at D+7 | ≥ 90% | F-ONB-05, 06, 07 |
| G3 | Less manual entry | % of OCR-filled fields that need no correction | ≥ 80% | F-ONB-06, 23 |
| G4 | No task is forgotten | % of tasks and expected results done on time | ≥ 90% | F-ONB-03, 15, 20 |
| G7 | Know early who does not accept | % of steps whose party in charge accepted before D-3 | ≥ 95% | F-ONB-18, 21 |
| G8 | Fast planning | Time for HR to plan and publish a batch of 5 people | ≤ 30 minutes | F-ONB-16, 17, 19, 23 |

G7 and G8 are new goals from prototype v2; they must be added to the [overall PRD](../01-prd.md) when decided.

## 4. V1 scope

| Slice | Content | Phase |
|---|---|---|
| **Planning** | Onboarding process for one or several people; step timeline by D0; values per person; preparation checklist with assignees | P1 |
| **Coordination** | Assign a department or a person by availability; accept/decline tickets; create custom tickets (template, AI summary, with email); expected results per step | P1 |
| **Tracking** | HR tracking board; D-1 readiness; reminders, escalation; shared tracking screen for all parties | P1 (HR board) · P2 (shared screen) |
| **Case, documents** | New hire portal; OCR, AI check; paper copy check | P2 |
| **Integration** | Orientation, quiz, department plan, signing papers | P3 |
| **AI support** | Drafts letters and tickets, summarizes documents, splits tasks; data entry and planning assistant | P1 (drafting) · P2 (assistant, waits for Q-27) |

## 5. Non-goals V1

| Not done | Reason / replacement |
|---|---|
| Offers, salary negotiation, recruitment | Recruitment group; only offer data is received (Q-02) |
| Automatic access provisioning in IT systems, asset warehouse management | V1 uses tickets and the Asset ledger (Q-09) |
| Reading availability directly from Outlook/Teams | V1 uses calendars entered in HRM; integration later (Q-28) |
| Automatic sending of letters, automatic approval, automatic confirmation of valid documents | AI-1: AI only drafts; a person clicks send and confirm |
| AI calculating figures (leave days, salary, deadlines) | AI-2: figures are calculated by code |
| Online background checks | Waits for Legal (Q-05) |
| Legally valid digital signature | V1 tracks the signing status and stores the scan (Q-08) |
| Writing integration course content | LMS / Training Course Studio (Q-16) |
| Probation review | Separate ticket; onboarding only creates a reminder |
| Separate mobile app | The new hire portal is a responsive web app (NFR-UX-02) |

## 6. Current prototype

All in [`prototype/`](prototype/). The data is sample data without a backend; actions of the other side (IT accepts a ticket, the new hire confirms) are **Simulate** buttons.

| File | Role | Shown | Missing / simulated |
|---|---|---|---|
| [onboarding-hr-v2.html](prototype/onboarding-hr-v2.html) | **HR · current version** | Process list (one person, several people) · editor: preparation checklist as a dropdown with assignees and a drawer (notes, documents, command `/soan /tomtat /viecnho /email`) · horizontal step stepper · expected results assigned to each party, who marks as done · assigning a department or a person by availability · ticket drawer (template, AI summary, with email) · new hire drawer · values per person · imported / exported documents (who created them) · data entry and planning assistant · view as new hire · publish | The side of the ticket recipient, real availability, real email sending, storing data |
| [onboarding-hr.html](prototype/onboarding-hr.html) | HR · v1 (kept for comparison) | Overview, case details (checklist, documents, letters, history), OCR document review, orientation, onboarding templates | The case creation screen was replaced by v2 |
| [onboarding-tracker.html](prototype/onboarding-tracker.html) | Shared tracking screen | Stepper with 6 phases, tasks by party, pinned key information, shared and internal discussion channels | Write permission of the back office in the shared channel is not decided |
| [onboarding-newhire.html](prototype/onboarding-newhire.html) | New hire portal | Tasks, navigation cards (submit documents, personal information, policies, schedule, contacts, contract, quiz), Q&A window | Real document submission, real OCR |

### Differences from the existing requirements

| # | Prototype | Requirement | Handling |
|---|---|---|---|
| D-01 | Has an assistant chat in the process editor and a Q&A chat on the new hire portal | BR-COM-04 / meeting of 15/11: no assistant chat | Open **Q-27**. Proposal: keep the internal assistant chat for HR (it only proposes, HR clicks Apply); on the new hire portal replace the chat with a searchable FAQ if Q-27 keeps the old decision |
| D-02 | An onboarding case is created inside a **process** (possibly several people) | UC-ONB-02 creates a case per person | The process is the planning layer; each person still has one case (BR-ONB-01). UC-ONB-13 added |
| D-03 | The assigned person, HR, **or the new hire** can mark a result as done | No rule yet | Open **Q-29**; proposed BR-ONB-15 |
| D-04 | The availability of support people is sample data | No source yet | Open **Q-28** |
| D-05 | The prototype uses violet / sapphire (HRM design system) | NFR-UX-01 points to the VSF rules in the root CLAUDE.md | Decide the final palette before the real UI is built |

## 7. Assumptions

| # | Assumption | If wrong |
|---|---|---|
| A-01 | A process has only one start date (D0) | Split the process |
| A-02 | The steps managed by HR are the same for everyone in a process; only department integration, equipment, logistics, and documents differ | Add a kind of variant |
| A-03 | Each back-office department has one ticket queue and one lead who assigns people (Q-18) | Department tickets have nobody to assign them |
| A-04 | One legal entity, several locations (Q-20) | Add a legal entity dimension to templates and permissions |

## 8. Related open questions

Q-01, Q-02, Q-04, Q-06, Q-09, Q-15, Q-18, Q-20 (existing) and Q-27, Q-28, Q-29 (new) in [open-questions.md](../open-questions.md).
