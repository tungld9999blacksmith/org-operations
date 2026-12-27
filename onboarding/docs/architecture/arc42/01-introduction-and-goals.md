# 1. Introduction and Goals

Summary; details in [01-scope.md](../../01-scope.md).

## 1.1 Requirements Overview

### Problem

HR coordinates 4–6 departments for each new hire by email, chat, and Excel; there is no shared plan by time and step, so delays show up only on day one. The back office receives scattered requests with no formal way to accept or decline them; the new hire does not know what to submit, where to go, or whom to meet.

### Business goal (V1)

- G1 New hires are ready on day one (≥ 95% have a laptop, account, and badge before 09:00 on D0).
- G4 No task is forgotten (≥ 90% done on time) and G7 know early who does not accept the work.
- G2, G3 Complete and correct documents, less manual entry; G8 plan a batch of 5 people in ≤ 30 minutes.

### Functional scope (mapped to feature catalog)

| ID | Capability |
| -- | ---------- |
| F-ONB-16, 17, 19, 03, 01 | Planning: process, step timeline, values per person, preparation checklist, templates |
| F-ONB-18, 20, 21, 04, 28 | Coordination: assignment, expected results, custom tickets, back-office tickets, ticket inbox |
| F-ONB-27, 13, 14 | Time: time status, tracking board, change of D0 |
| F-ONB-05, 06, 07, 08, 12 | Case, documents, letters, signing |
| F-ONB-24, 09, 10, 11 | Shared tracking, integration |
| F-ONB-26, 23 | AI support (drafting; the assistant waits for Q-27) |
| F-ONB-22, 15 | Document traceability, closing the case |

### Non-goals (V1)

Recruitment, automatic IT access provisioning, asset warehouse, Outlook/Teams calendar, digital signature, course content, probation review, AI that sends/approves/calculates by itself.

## 1.2 Quality Goals

| ID | Quality Goal | Why it matters |
| -- | ------------ | -------------- |
| QG-1 | Correct deadlines and statuses (time correctness) | Goals G1 and G4 depend on correct deadlines and a correct "Overdue" status; wrong times destroy trust |
| QG-2 | Security, authorization by scope | Personal documents, identity data; many parties outside HR use the system |
| QG-3 | Traceability (auditability) | Who did what and when, whether a document was written by a person or AI; supports Inspection M4 |
| QG-4 | Safe, controlled AI | AI only suggests; data is masked; the system works when AI fails |
| QG-5 | Easy to use for each role | Each party sees its own work; new hires use a phone |

## 1.3 Stakeholders

| Stakeholder | Concerns |
| ----------- | -------- |
| HR Onboarding (`ONB_HR`) | Plan quickly, know early what is late and who declined |
| HR Admin (`ONB_HR_ADMIN`) | Correct OCR, no identity field missed |
| New hire (`NEW_HIRE`) | Knows the next task, submits documents easily, data is protected |
| Manager, buddy | Knows what the new hire has received; integration plan |
| Support staff / lead | Clear requests with a deadline, formal accept/decline |
| Legal, DPO | Consent to data processing, retention period, where AI runs |
| Inspection (M4) | An audit log that cannot be changed |
| Developers / maintainers | Clear module boundaries, stack decided early |
