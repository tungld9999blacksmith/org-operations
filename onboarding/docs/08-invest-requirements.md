# INVEST Requirements — HRM · Onboarding V1

> Design status: TARGET V1

Each requirement is small enough to implement and test independently. Cross-cutting authentication, authorization, validation, auditing, time-status calculation, and error handling are acceptance constraints, not hidden features.

The detailed stories (context, story-level Given/When/Then `AC-ONB-xx.y`) stay in [user-stories.md](../user-stories.md). This document is the standard backlog of the template; each story points to exactly one `AC-UC-ONB-xx` in [06-acceptance-criteria.md](06-acceptance-criteria.md).

## INVEST checklist

| Principle | Application in this backlog |
|---|---|
| Independent | The process engine (US-ONB-18) is the base; the other stories depend only on the engine or on one other story, stated in the Dependencies column. Execution tickets use the M3 platform |
| Negotiable | Thresholds (Due soon, 24/48-hour reminders, OCR confidence, acceptance deadline) are configuration; a story fixes only the behavior |
| Valuable | Each story is linked to a goal G1–G8 or to a control risk |
| Estimable | Fibonacci story points; 8 SP stories have a proposed split |
| Small | No story > 8 SP; an 8 SP story is split when it enters a sprint |
| Testable | Each story has observable acceptance criteria with API error codes |

## Product backlog

Value = MoSCoW · story point · phase.

| ID | User story | Value | Dependencies | Acceptance criteria |
|---|---|---|---|---|
| US-ONB-01 | As HR, I want steps and tasks generated from a template for the position, so that I do not start from scratch. | Must · 5 · P1 | None | AC-UC-ONB-01 |
| US-ONB-02 | As HR, I want back-office tickets created automatically when I publish, so that the departments receive their work at the same time. | Must · 5 · P1 | US-ONB-18 | AC-UC-ONB-13 |
| US-ONB-03 | As IT staff, I want to record the asset code when I complete an equipment ticket, so that offboarding recovers the right item. | Must · 3 · P1 | US-ONB-02 | AC-UC-ONB-03 |
| US-ONB-04 | As HR, I want to know the D-1 readiness of each person, so that I can act before day one. | Must · 5 · P1 | US-ONB-02, 25 | AC-UC-ONB-10 |
| US-ONB-05 | As a new hire, I want to see the day-one information on the portal, so that I know where to go, whom to meet, and what to bring. | Should · 3 · P2 | US-ONB-29 | AC-UC-ONB-07 |
| US-ONB-06 | As a new hire, I want to submit digital copies of my documents, so that I do not have to bring everything on day one. | Should · 8 · P2 | US-ONB-05 | AC-UC-ONB-04 |
| US-ONB-07 | As HR Admin, I want fields prefilled by OCR, so that I type less. | Should · 8 · P2 | US-ONB-06 | AC-UC-ONB-05 |
| US-ONB-08 | As HR Admin, I want warnings about mismatches between documents, so that I do not accept a wrong case. | Should · 5 · P2 | US-ONB-07 | AC-UC-ONB-05 |
| US-ONB-09 | As HR Admin, I want to mark the original as verified, so that there is evidence that the documents are genuine. | Should · 3 · P2 | US-ONB-06 | AC-UC-ONB-06 |
| US-ONB-10 | As HR, I want letters prepared from the process data and to click send myself, so that sending is fast but controlled. | Must · 5 · P1 | US-ONB-01 | AC-UC-ONB-07 |
| US-ONB-11 | As a manager, I want a template for the department integration plan, so that the new hire has a clear path. | Could · 5 · P3 | None | AC-UC-ONB-09 |
| US-ONB-12 | As a new hire, I want to see my integration plan, so that I know what I need to achieve. | Could · 3 · P3 | US-ONB-11, 05 | AC-UC-ONB-09 |
| US-ONB-13 | As HR/L&D, I want to take attendance at the orientation and assign the quiz, so that I can track the integration. | Could · 5 · P3 | None | AC-UC-ONB-08 |
| US-ONB-14 | As a new hire, I want to take the quiz on the portal, so that I can finish my integration. | Could · 5 · P3 | US-ONB-13 | AC-UC-ONB-08 |
| US-ONB-15 | As HR, I want late work to be reminded and escalated automatically, so that I do not have to chase people. | Must · 5 · P1 | US-ONB-02 | AC-UC-ONB-10 |
| US-ONB-16 | As HR, I want to remove a person who does not join and recover what was issued, so that no asset or permission is lost. | Should · 5 · P3 | US-ONB-02 | AC-UC-ONB-11 |
| US-ONB-17 | As a new hire, I want to read and confirm the policies, so that the company has evidence that I read them. | Should · 3 · P2 | US-ONB-05 | AC-UC-ONB-04 |
| US-ONB-18 | As HR, I want one process for the whole batch of new hires with the same D0, so that I do not repeat the work for each person. | Must · 5 · P1 | None | AC-UC-ONB-13 |
| US-ONB-19 | As HR, I want to import new hires from eHiring, Excel, and OCR, so that I do not type the data again. | Should · 8 · P2 | US-ONB-18 | AC-UC-ONB-17 |
| US-ONB-20 | As HR, I want steps with values per person, so that the ticket states the right equipment, size, and department for each person. | Must · 5 · P1 | US-ONB-18 | AC-UC-ONB-13 |
| US-ONB-21 | As HR, I want to assign a named person by availability, so that schedules do not conflict. | Must · 8 · P1 | US-ONB-18 | AC-UC-ONB-14 |
| US-ONB-22 | As a support person, I want to accept a ticket or decline it with a reason, so that HR knows early. | Must · 5 · P1 | US-ONB-21, M3 | AC-UC-ONB-14 |
| US-ONB-23 | As a department lead, I want to receive tickets sent to my department and assign them, so that the department organizes its own people. | Must · 3 · P1 | US-ONB-18, M3 | AC-UC-ONB-14 |
| US-ONB-24 | As HR, I want to create a custom ticket from a template or an AI summary, with an email if needed, so that work is assigned clearly. | Must · 8 · P1 | US-ONB-21 or 23 | AC-UC-ONB-15 |
| US-ONB-25 | As the assigned party, I want to mark each expected result as done, so that HR sees the real progress. | Must · 5 · P1 | US-ONB-18 | AC-UC-ONB-16 |
| US-ONB-26 | As a new hire, I want to confirm my own part (received the laptop, attended), so that the results are recorded completely. | Should · 3 · P2 | US-ONB-25, 05 | AC-UC-ONB-16 |
| US-ONB-27 | As HR, I want to assign the tasks of the preparation checklist to people, so that it is clear who does what. | Must · 3 · P1 | US-ONB-18 | AC-UC-ONB-13 |
| US-ONB-28 | As HR, I want to see the exported documents and who created them (a person or AI), so that I can trace them. | Should · 3 · P2 | US-ONB-24 | AC-UC-ONB-15 |
| US-ONB-29 | As HR, I want a check for errors when I publish a process, so that I do not publish an incomplete plan. | Must · 5 · P1 | US-ONB-18, 21 | AC-UC-ONB-13 |
| US-ONB-30 | As HR, I want an assistant that checks conflicts and makes proposals, so that planning errors are found early. | Could · 5 · P2 | US-ONB-18, Q-27 | AC-UC-ONB-13 |
| US-ONB-31 | As the parties involved, we want to discuss on the shared tracking screen, so that messages are not scattered. | Should · 5 · P2 | US-ONB-29 | AC-UC-ONB-18 |
| US-ONB-32 | As a new hire, I want to ask questions on the portal. | Won't (V1) · 5 | US-ONB-05, Q-27 | AC-UC-ONB-18 |
| US-ONB-33 | As HR, I want the agent to help with checklist tasks (draft, summarize, split, email), so that preparation is faster. | Should · 3 · P1 | US-ONB-27 | AC-UC-ONB-13 |
| US-ONB-34 | As HR, I want to change D0 of a process and have all deadlines move, so that I do not edit each step by hand. | Must · 3 · P1 | US-ONB-18 | AC-UC-ONB-11 |
| US-ONB-40 | As HR, I want to close a case when the conditions are met and create a reminder for the probation review, so that onboarding ends on time. | Could · 3 · P3 | US-ONB-25 | AC-UC-ONB-12 |
| US-ONB-41 | As HR and as a party in charge, I want each step, task, and ticket to show its time status (On time, Due soon, Overdue, Done late), so that I know what to handle first. | Must · 5 · P1 | US-ONB-18, 25 | AC-UC-ONB-10 |

US-ONB-35…39 are in the icebox (Outlook/Teams calendar, actions in Teams, digital signature, trend reports, process created from an offer) — see [invest-requirements.md](../invest-requirements.md#6-icebox-after-v1).

V1 total: Must 17 stories / 83 SP · Should 12 / 57 · Could 6 / 26 · Won't 1 / 5.

## Per-story INVEST review

`PASS` means the current design provides enough information for planning and acceptance. It does not claim that implementation or tests already exist.

| Story | I | N | V | E | S | T | Notes |
|---|---|---|---|---|---|---|---|
| US-ONB-01 | PASS | PASS | PASS | PASS | PASS | PASS | The templates may be entered by hand in P1 |
| US-ONB-02 | PASS | PASS | PASS | PASS | PASS | PASS | Needs the engine (18) |
| US-ONB-03 | PASS | PASS | PASS | PASS | PASS | PASS | The Asset ledger is the main source (Q-09) |
| US-ONB-04 | PASS | PASS | PASS | PASS | PASS | PASS | D-1 conditions in section 7 of the checklist catalog |
| US-ONB-05 | PASS | PASS | PASS | PASS | PASS | PASS | Temporary account NFR-SEC-04 |
| US-ONB-06 | PASS | PASS | PASS | OPEN | OPEN | PASS | Split (a) consent + upload, (b) view/correct extracted data. Waiting for Q-04, Q-15 |
| US-ONB-07 | PASS | PASS | PASS | OPEN | OPEN | PASS | Split (a) high-confidence fields, (b) review below the threshold. Threshold waits for Q-06 |
| US-ONB-08 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-09 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-10 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-11 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-12 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-13 | PASS | PASS | PASS | OPEN | PASS | PASS | LMS not decided (Q-16); manual recording is possible |
| US-ONB-14 | PASS | PASS | PASS | OPEN | PASS | PASS | Same as 13 |
| US-ONB-15 | PASS | PASS | PASS | PASS | PASS | PASS | The hour thresholds are configuration |
| US-ONB-16 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-17 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-18 | PASS | PASS | PASS | PASS | PASS | PASS | Prototype exists |
| US-ONB-19 | PASS | PASS | PASS | OPEN | OPEN | PASS | Split: paste/Excel · eHiring (Q-02) · OCR of CVs (Q-15) |
| US-ONB-20 | PASS | PASS | PASS | PASS | PASS | PASS | HR must confirm the kinds of values |
| US-ONB-21 | PASS | PASS | PASS | OPEN | OPEN | PASS | Split: department · person + availability · handling a decline. Calendar source Q-28 |
| US-ONB-22 | PASS | PASS | PASS | PASS | PASS | PASS | The screen for receiving tickets belongs to M3 |
| US-ONB-23 | PASS | PASS | PASS | OPEN | PASS | PASS | Queue per subsidiary (Q-18) |
| US-ONB-24 | PASS | PASS | PASS | PASS | OPEN | PASS | Split: drawer + template · AI summary · with email |
| US-ONB-25 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-26 | PASS | OPEN | PASS | PASS | PASS | PASS | Which results a new hire may confirm (Q-29) |
| US-ONB-27 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-28 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-29 | PASS | PASS | PASS | PASS | PASS | PASS | BR-ONB-16 |
| US-ONB-30 | PASS | OPEN | OPEN | PASS | PASS | PASS | Depends on Q-27; without a chat, use the button "Check plan" |
| US-ONB-31 | PASS | OPEN | PASS | PASS | PASS | PASS | Write permission of the back office in the shared channel is not decided |
| US-ONB-32 | PASS | OPEN | FAIL | OPEN | PASS | PASS | Contradicts BR-COM-04 |
| US-ONB-33 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-34 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-40 | PASS | PASS | PASS | PASS | PASS | PASS | BR-ONB-14 |
| US-ONB-41 | PASS | OPEN | PASS | PASS | PASS | PASS | Threshold "Due soon" not decided (BR-ONB-20) |

## Cross-cutting acceptance constraints

- Fixed set of roles: `ONB_HR`, `ONB_HR_ADMIN`, `NEW_HIRE`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`.
- The backend enforces permissions by role and data scope; showing or hiding things in the UI only helps the user.
- Deadlines, working days, time status, and readiness are calculated by the backend; AI does not calculate figures (AI-2).
- AI content is labelled and takes effect only when the user clicks Apply / Send; it is logged (BR-COM-02, NFR-AI-01).
- Errors follow Problem Details (`application/problem+json`) with standard `errorCode` .
- Document files: encrypted at rest, every view is logged (NFR-SEC-01, 03); only PDF, JPG, PNG.

**Related:** [Use cases](03-use-cases.md) · [Acceptance criteria](06-acceptance-criteria.md) · [API contract](api/openapi.yaml)
