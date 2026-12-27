# M1 — Onboarding: User stories theo INVEST

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Back to README](../README.md) · [Scope](scope.md) · [PRD](onboarding-prd.md) · [User stories](user-stories.md) · [Information architecture](information-architecture.md)

The backlog has **34 user stories**: 17 inherited from [01-requirements.md](01-requirements.md) and 17 added from prototype v2. Each story must pass the INVEST check before it enters a sprint; stories and acceptance criteria are in [user-stories.md](user-stories.md).

## 1. INVEST criteria for M1

| Criterion | Meaning in onboarding |
|---|---|
| **I**ndependent | Delivers its own value. A dependency exists only when it is mandatory (needs an existing process, the M3 ticket screen, the new hire portal) and is listed in the Dependencies column |
| **N**egotiable | Layout, the way to choose people, ticket templates, and the AI model can change, as long as people decide, AI only drafts (AI-1…AI-5), and every action is logged |
| **V**aluable | Has value for HR (less manual coordination), for the party in charge (complete information, clear work), for the new hire (knows in advance, no waiting), or for control (traceability) |
| **E**stimable | Clear role, screen, states, rules, error cases, and permissions. A story that depends on a **Blocking** open question is marked ⚠ |
| **S**mall | One capability that splits into UI / logic / test tasks within ≤ 1 sprint (2 weeks). An 8 SP story needs a proposed split; 13 SP must be split |
| **T**estable | Has observable Given–When–Then criteria, including missing data, declined, overdue, and unauthorized cases |

## 2. Backlog

MoSCoW: **Must** = needed for P1 (planning, coordination); **Should** = needed for V1 but after the core; **Could** = supporting; **Won't (V1)** = waits for a decision. SP by Fibonacci. Phases follow the [overall PRD](../01-prd.md#6-proposed-roadmap).

| ID | User story (short) | Priority | SP | Phase | Dependencies |
|---|---|---|---|---|---|
| US-ONB-01 | HR: case created from a template by position | Must | 5 | P1 | — |
| US-ONB-02 | HR: automatic back-office tickets on publish | Must | 5 | P1 | 18 |
| US-ONB-03 | IT: record the asset code on completion | Must | 3 | P1 | 02 |
| US-ONB-04 | HR: D-1 readiness | Must | 5 | P1 | 02, 25 |
| US-ONB-05 | New hire: day-one information on the portal | Should | 3 | P2 | 29 |
| US-ONB-06 | New hire: submit digital copies | Should | 8 | P2 | 05 |
| US-ONB-07 | HR Admin: prefill from OCR | Should | 8 | P2 | 06 |
| US-ONB-08 | HR Admin: mismatch warnings | Should | 5 | P2 | 07 |
| US-ONB-09 | HR Admin: verify originals | Should | 3 | P2 | 06 |
| US-ONB-10 | HR: prepared letters, HR clicks send | Must | 5 | P1 | 01 |
| US-ONB-11 | Manager: integration plan template | Could | 5 | P3 | — |
| US-ONB-12 | New hire: see the plan | Could | 3 | P3 | 11, 05 |
| US-ONB-13 | HR/L&D: attendance, assign the quiz | Could | 5 | P3 | — |
| US-ONB-14 | New hire: take the quiz | Could | 5 | P3 | 13 |
| US-ONB-15 | HR: remind and escalate late tasks | Must | 5 | P1 | 02 |
| US-ONB-16 | HR: remove a person who does not join | Should | 5 | P3 | 02 |
| US-ONB-17 | New hire: read and confirm policies | Should | 3 | P2 | 05 |
| US-ONB-18 | HR: process for several people | Must | 5 | P1 | — |
| US-ONB-19 | HR: import new hires from a source | Should | 8 | P2 | 18 |
| US-ONB-20 | HR: steps with values per person | Must | 5 | P1 | 18 |
| US-ONB-21 | HR: assign a person by availability | Must | 8 | P1 | 18 |
| US-ONB-22 | Support person: accept / decline a ticket | Must | 5 | P1 | 21, M3 |
| US-ONB-23 | Department lead: receive department tickets, assign | Must | 3 | P1 | 18, M3 |
| US-ONB-24 | HR: create a custom ticket (template, AI, email) | Must | 8 | P1 | 21 or 23 |
| US-ONB-25 | Assigned party: mark expected results as done | Must | 5 | P1 | 18 |
| US-ONB-26 | New hire: confirm own part | Should | 3 | P2 | 25, 05 |
| US-ONB-27 | HR: assign preparation checklist tasks | Must | 3 | P1 | 18 |
| US-ONB-28 | HR: exported documents, creator | Should | 3 | P2 | 24 |
| US-ONB-29 | HR: publish with a check | Must | 5 | P1 | 18, 21 |
| US-ONB-30 | HR: assistant checks conflicts, proposes | Could | 5 | P2 | 18, Q-27 |
| US-ONB-31 | Parties: discuss on the shared tracking screen | Should | 5 | P2 | 29 |
| US-ONB-32 | New hire: Q&A on the portal | Won't (V1) | 5 | — | 05, Q-27 |
| US-ONB-33 | HR: agent in checklist tasks | Should | 3 | P1 | 27 |
| US-ONB-34 | HR: change D0 of a process | Must | 3 | P1 | 18 |

**Total:** Must 16 stories / 78 SP · Should 12 / 57 SP · Could 5 / 23 SP · Won't 1 / 5 SP.

## 3. Detailed INVEST check

| ID | I | N | V | E | S | T | Notes, risks, proposed split |
|---|---|---|---|---|---|---|---|
| US-ONB-01 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | Templates may be seeded by hand in P1 |
| US-ONB-02 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Needs the process (18) |
| US-ONB-03 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Needs tickets (02); the Asset ledger is the main source (Q-09) |
| US-ONB-04 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Needs 02, 25; the list of D-1 conditions is in [checklist section 7](02-checklist-catalog.md#7-conditions-for-ready-for-day-one-checked-at-d-1) |
| US-ONB-05 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Needs a published process; temporary account (NFR-SEC-04) |
| US-ONB-06 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Split: (a) data consent + document upload, (b) view and correct extraction results. E ⚠ because Q-04 and Q-15 are Blocking |
| US-ONB-07 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Split: (a) fill in high-confidence fields, (b) review fields below the threshold with the image area. The threshold waits for Q-06 |
| US-ONB-08 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Needs 07 |
| US-ONB-09 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-10 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-11 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-12 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Needs 11 |
| US-ONB-13 | ✅ | ✅ | ✅ | ⚠ | ✅ | ✅ | LMS not decided (Q-16); manual recording is possible |
| US-ONB-14 | ⚠ | ✅ | ✅ | ⚠ | ✅ | ✅ | Same as 13 |
| US-ONB-15 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | The hour thresholds are configuration |
| US-ONB-16 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-17 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-18 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | Prototype v2 exists |
| US-ONB-19 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Split: (a) pasted list, Excel; (b) eHiring (waits for Q-02); (c) OCR of CVs (waits for Q-15) |
| US-ONB-20 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | HR must confirm the kinds of variants (equipment, logistics, documents, department) |
| US-ONB-21 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Split: (a) send to a department, (b) find a person + availability + busy warning, (c) handle a decline. The source of availability waits for Q-28 |
| US-ONB-22 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | The screen for receiving tickets belongs to M3 ([ticket](../ticket/README.md)) |
| US-ONB-23 | ⚠ | ✅ | ✅ | ⚠ | ✅ | ✅ | The department queue in each subsidiary waits for Q-18 |
| US-ONB-24 | ⚠ | ✅ | ✅ | ✅ | ⚠ | ✅ | 8 SP. Split: (a) drawer + template + ticket only, (b) AI summarizes the description, (c) with email |
| US-ONB-25 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-26 | ⚠ | ⚠ | ✅ | ✅ | ✅ | ✅ | N ⚠: what a new hire may confirm waits for Q-29 |
| US-ONB-27 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-28 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-29 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Check rules in BR-ONB-16 (proposed) |
| US-ONB-30 | ⚠ | ⚠ | ✅ | ✅ | ✅ | ✅ | V and N depend on Q-27; without a chat, keep the button "Check the plan" as a replacement |
| US-ONB-31 | ⚠ | ⚠ | ✅ | ✅ | ✅ | ✅ | Write permission of the back office in the shared channel is not decided |
| US-ONB-32 | ⚠ | ⚠ | ⚠ | ⚠ | ✅ | ✅ | Contradicts BR-COM-04 if the decision of the meeting of 15/11 stands; replacement: a searchable FAQ |
| US-ONB-33 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-34 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |

**Summary:** all 5 stories with 8 SP have a proposed split (06, 07, 19, 21, 24). 4 stories have ⚠ in N or V (26, 30, 31, 32) because of Q-27, Q-29, and write permission in the shared channel. No story has 13 SP.

## 4. Traceability matrix

Trang `P-ONB-*`, drawer `D-ONB-*`, modal `M-ONB-*` are defined in [information-architecture.md](information-architecture.md#2-sitemap).

| US | Feature | UC | AC | BR | Trang |
|---|---|---|---|---|---|
| US-ONB-01 | F-ONB-01, 02, 16 | UC-ONB-01, 13 | AC-ONB-01.1–3 | BR-ONB-01, 02 | P-ONB-02, 03 |
| US-ONB-02 | F-ONB-04 | UC-ONB-13 | AC-ONB-02.1–2 | BR-ONB-16 | P-ONB-03, 09 |
| US-ONB-03 | F-ONB-04 | UC-ONB-03 | AC-ONB-03.1–2 | BR-ONB-05 | P-ONB-10 |
| US-ONB-04 | F-ONB-13, 20 | UC-ONB-10 | AC-ONB-04.1–2 | BR-ONB-06 | P-ONB-01 |
| US-ONB-05 | F-ONB-05 | UC-ONB-07 | AC-ONB-05.1–2 | NFR-SEC-04 | P-ONB-12, 16 |
| US-ONB-06 | F-ONB-05, 06 | UC-ONB-04 | AC-ONB-06.1–3 | BR-DOC-01, 02 | P-ONB-13 |
| US-ONB-07 | F-ONB-06 | UC-ONB-05 | AC-ONB-07.1–2 | BR-DOC-02, 03, 11 | P-ONB-06 |
| US-ONB-08 | F-ONB-06 | UC-ONB-05 | AC-ONB-08.1–2 | BR-DOC-04, 08 | P-ONB-06 |
| US-ONB-09 | F-ONB-07 | UC-ONB-06 | AC-ONB-09.1–2 | BR-DOC-05, 06 | P-ONB-06 |
| US-ONB-10 | F-ONB-08 | UC-ONB-07 | AC-ONB-10.1–3 | BR-ONB-10 | P-ONB-04 |
| US-ONB-11 | F-ONB-11 | UC-ONB-09 | AC-ONB-11.1–2 | — | P-ONB-19 |
| US-ONB-12 | F-ONB-11 | UC-ONB-09 | AC-ONB-12.1 | — | P-ONB-16 |
| US-ONB-13 | F-ONB-09, 10 | UC-ONB-08 | AC-ONB-13.1 | BR-ONB-13 | P-ONB-07 |
| US-ONB-14 | F-ONB-10 | UC-ONB-08 | AC-ONB-14.1 | BR-ONB-13 | P-ONB-18 |
| US-ONB-15 | F-ONB-13 | UC-ONB-10 | AC-ONB-15.1–2 | BR-ONB-07 | P-ONB-01 |
| US-ONB-16 | F-ONB-14 | UC-ONB-11 | AC-ONB-16.1–2 | BR-ONB-12 | D-ONB-02 |
| US-ONB-17 | F-ONB-05 | UC-ONB-04 | AC-ONB-17.1 | — | P-ONB-15 |
| US-ONB-18 | F-ONB-16 | UC-ONB-13 | AC-ONB-18.1–4 | BR-ONB-01 | P-ONB-02, M-ONB-01 |
| US-ONB-19 | F-ONB-23 | UC-ONB-17 | AC-ONB-19.1–3 | BR-DOC-02 | P-ONB-03, D-ONB-02 |
| US-ONB-20 | F-ONB-19 | UC-ONB-13 | AC-ONB-20.1–3 | BR-ONB-18 | P-ONB-03, D-ONB-02 |
| US-ONB-21 | F-ONB-18 | UC-ONB-14 | AC-ONB-21.1–4 | BR-ONB-17 | P-ONB-03, M-ONB-04, D-ONB-03 |
| US-ONB-22 | F-ONB-18 | UC-ONB-14 | AC-ONB-22.1–3 | BR-ONB-17 | P-ONB-09, 10 |
| US-ONB-23 | F-ONB-18 | UC-ONB-14 | AC-ONB-23.1–2 | — | P-ONB-09 |
| US-ONB-24 | F-ONB-21 | UC-ONB-15 | AC-ONB-24.1–6 | BR-ONB-10, 19 | D-ONB-03 |
| US-ONB-25 | F-ONB-20 | UC-ONB-16 | AC-ONB-25.1–5 | BR-ONB-15 | P-ONB-03, 10 |
| US-ONB-26 | F-ONB-20 | UC-ONB-16 | AC-ONB-26.1–3 | BR-ONB-15 | P-ONB-12 |
| US-ONB-27 | F-ONB-03 | UC-ONB-13 | AC-ONB-27.1–3 | — | P-ONB-03, D-ONB-01 |
| US-ONB-28 | F-ONB-22 | UC-ONB-15 | AC-ONB-28.1–3 | BR-ONB-19, BR-COM-02 | P-ONB-03, M-ONB-05 |
| US-ONB-29 | F-ONB-16 | UC-ONB-13 | AC-ONB-29.1–3 | BR-ONB-16 | P-ONB-03, M-ONB-03 |
| US-ONB-30 | F-ONB-23 | UC-ONB-13 | AC-ONB-30.1–2 | BR-COM-02 | P-ONB-03 |
| US-ONB-31 | F-ONB-24 | UC-ONB-18 | AC-ONB-31.1–3 | BR-COM-03 | P-ONB-11 |
| US-ONB-32 | F-ONB-25 | UC-ONB-18 | AC-ONB-32.1–2 | BR-COM-04 | P-ONB-12 |
| US-ONB-33 | F-ONB-26 | UC-ONB-13 | AC-ONB-33.1–3 | BR-COM-02 | D-ONB-01 |
| US-ONB-34 | F-ONB-14, 17 | UC-ONB-11 | AC-ONB-34.1–3 | BR-ONB-03 | P-ONB-03 |

**Coverage:** F-ONB-01…26 each have at least one story, except F-ONB-12 (signing tracking, P3) and F-ONB-15 (close the case, P3), which get stories when P3 starts. UC-ONB-01…18 all have stories. BR-ONB-15…19 are proposals in [PRD section 6](onboarding-prd.md#6-additional-business-rules-proposed).

## 5. Definition of Ready / Done

| | Condition |
|---|---|
| **Ready** | INVEST has no ⚠ in E and S (or the story is split) · related Blocking open questions are answered · Given–When–Then acceptance criteria exist, including errors and permissions · the page/drawer is in the IA · states and badge colors are in the [state contract](information-architecture.md#7-uiux-state-contract) |
| **Done** | All acceptance criteria pass · actions on cases, tickets, and documents are logged (BR-COM-03) · AI content has a label and Apply / Skip buttons (BR-COM-02) · empty, loading, and error states exist · keyboard and screen reader work · HR confirmed with sample data |

## 6. Icebox (after V1)

| ID | Story |
|---|---|
| US-ONB-35 | As HR, I want availability read directly from Outlook/Teams, so that calendars do not have to be updated in HRM. |
| US-ONB-36 | As a back-office lead, I want to assign and mark as done in Teams, so that I do not have to open the web app. |
| US-ONB-37 | As a new hire, I want to sign the contract with a digital signature on the portal, so that no paper signing is needed on day one. |
| US-ONB-38 | As the head of HR, I want to see the trend of preparation time by department, so that I can improve the process. |
| US-ONB-39 | As HR, I want processes generated from the weekly list of signed offers, so that I do not create batches by hand. |
