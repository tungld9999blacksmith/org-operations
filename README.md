# HRM — HR management business group

> Design status: TARGET V1
>
> Implementation status: NOT STARTED
>
> Updated: 17/11/2026 · Document status: Draft 0.1

This is the entry file. All documents of the "HR management business" group are listed here.

## Product mind-map

A vertical map, read from **HRM** outwards to both sides: **module → use case → feature / user story**. Each module branch opens its document when clicked (when the SVG file is opened directly).

![Product mind-map — HRM](product-mindmap.svg)

[Open the SVG map](product-mindmap.svg) · Data sources: [onboarding](onboarding/01-requirements.md), [offboarding](offboarding/01-requirements.md), [ticket](ticket/README.md), [infringement](infringement/README.md).

Figures in the map: 4 modules, 29 use cases, 51 user stories, 27 features (`F-ONB-*` and `F-OFB-*`). Dashed branches are features without their own use case; decide which use case they belong to or add a new one.

## 1. What the group contains

| # | Module | One-line description | Document status |
|---|---|---|---|
| M1 | **Onboarding** | Receiving new employees: documents, multi-party checklist, back-office tickets, orientation, department induction | New — Draft 0.1 |
| M2 | **Offboarding** | Leaving: handover of work and assets, access revocation, debt confirmation, paperwork, settlement | New — Draft 0.1 |
| M3 | **Ticket handling** | Approval tickets (leave, overtime & attendance, recruitment) and the shared approval platform | Spec v2.0 exists; the documents here only connect to it |
| M4 | **Violations, attendance explanations (Inspection)** | Internal inspection of process violations | UC-08 v0.1 exists; the documents here only connect to it |

## 2. Document list

### Group level

| Document | Content | Read when |
|---|---|---|
| [00-overview.md](00-overview.md) | Summary: source of requirements, how the 4 modules connect, shared platform, AI roles | Needed for the overall picture |
| [01-prd.md](01-prd.md) | PRD of the group: problem, goals, metrics, users, scope, roadmap, risks | Presentation, scope sign-off |
| [requirements/business-rules.md](requirements/business-rules.md) | Business rules `BR-ONB-*`, `BR-OFB-*`, `BR-DOC-*`, `BR-COM-*` and their basis | Writing AC, design, tests |
| [requirements/non-functional-requirements.md](requirements/non-functional-requirements.md) | NFRs: security, personal data, AI, performance, audit | Architecture design |
| [open-questions.md](open-questions.md) | Open questions and assumptions to settle | Before each meeting |

### M1 — Onboarding

| Document | Content |
|---|---|
| [onboarding/README.md](onboarding/README.md) · [docs/](onboarding/docs/) | **Document set based on the template** (`docs-templates`), steps 1–4: scope, features, use cases, INVEST, acceptance criteria, business rules, NFR, information architecture, screenshots, C4 C1–C3, arc42, data model, ER, OpenAPI (61 operations). Reuses the F/UC/US/BR-ONB codes; adds US-ONB-40, 41, BR-ONB-20 (time status) |
| [onboarding/scope.md](onboarding/scope.md) | Problem, top-down breakdown (vision → goals → capabilities → features), V1 goals, non-goals, prototype status and gaps against requirements |
| [onboarding/onboarding-prd.md](onboarding/onboarding-prd.md) | PRD: 6 feature layers (F-ONB-01…26), user stories by layer, use cases (new UC-ONB-13…18), user flow diagram, proposed business rules BR-ONB-15…19 |
| [onboarding/user-stories.md](onboarding/user-stories.md) | 34 user stories (US-ONB-01…34): narrative, acceptance criteria `AC-ONB-xx.y` Given–When–Then, links to F/UC/pages, INVEST conclusion |
| [onboarding/invest-requirements.md](onboarding/invest-requirements.md) | MoSCoW backlog + story points, detailed INVEST checks, story splitting options, traceability matrix US → F → UC → AC → BR → page, DoR/DoD, icebox |
| [onboarding/information-architecture.md](onboarding/information-architecture.md) | Sitemap (P/D/M-ONB-*), screen hierarchy, information objects, permission matrix, main task flows, UI/UX state contract |
| [onboarding/01-requirements.md](onboarding/01-requirements.md) | Scope, actors, phases, features `F-ONB-*`, use cases `UC-ONB-*`, user stories `US-ONB-*` with acceptance criteria, status, permissions |
| [onboarding/02-checklist-catalog.md](onboarding/02-checklist-catalog.md) | Onboarding task catalogue by party (HR, back-office, managers, new hires), deadlines, outputs, tickets generated |
| [onboarding/03-ocr-ai-check.md](onboarding/03-ocr-ai-check.md) | Specification of OCR and AI document checking: document types, extracted fields, confidence thresholds, hard-copy vs soft-copy cross-check |
| [onboarding/prototype/onboarding-hr.html](onboarding/prototype/onboarding-hr.html) | **v1** · HR-side UI prototype: overview, case details (checklist, documents, mail, history), create case, OCR document check, orientation, onboarding templates |
| [onboarding/prototype/onboarding-hr-v2.html](onboarding/prototype/onboarding-hr-v2.html) | **v2** · Replaces the case-creation screen with onboarding Process: list (one person, several people) and a 3/6/3 editor with input chat, checklist with drawer and /agent command, step timeline assigning a department or a buddy with accept/decline tickets, per-person differences, document library, planning assistant |
| [onboarding/prototype/onboarding-tracker.html](onboarding/prototype/onboarding-tracker.html) | Shared tracking screen for HR, new hires, back-office, managers: 6-stage stepper, tasks by party, pinned key information, common and internal channels |
| [onboarding/prototype/onboarding-newhire.html](onboarding/prototype/onboarding-newhire.html) | New-hire portal: tasks, navigation cards to document submission, personal information, policies, schedule, journey, contacts, contracts, assessments; onboarding question chat window |
| [onboarding/prototype/module/index.html](onboarding/prototype/module/index.html) · [zip](onboarding/prototype/hrm-onboarding-module.zip) | **Role-based onboarding module** (latest version): dropdown of 8 roles (HR Onboarding, HR Admin, New hire, Manager, IT, Admin, C&B, L&D), each role has its own screen tabs; HR v2 + time status (On track / Due soon / Overdue / Done late), shared tracking, new-hire portal with "Next task", back-office ticket inbox (accept/decline, assign within department, mark outcomes done, asset code) |

### M2 — Offboarding

| Document | Content |
|---|---|
| [offboarding/README.md](offboarding/README.md) · [docs/](offboarding/docs/) | **Document set based on the template**, steps 1–4 (same as Onboarding; OpenAPI 53 operations). The 7 pending design decisions are recorded as `D-OFB-01…07` (OPEN, outside the backlog) |
| [offboarding/01-requirements.md](offboarding/01-requirements.md) | Scope, actors, flows, features `F-OFB-*`, use cases `UC-OFB-*`, user stories `US-OFB-*`, handover and clearance checklists |
| [offboarding/prototype/offboarding-hr.html](offboarding/prototype/offboarding-hr.html) | HR-side prototype, same engine as onboarding v2: case list by LWD (one person, several people, by reason for leaving) and editor with preparation checklist, step stepper by LWD, outcomes assigned to each party, create-ticket drawer (recovery template, account locking, clearance or AI summary, with email), leaver drawer (notice period BR-OFB-01), imported/exported documents, closing cases per BR-OFB-15 |
| [offboarding/prototype/offboarding-employee.html](offboarding/prototype/offboarding-employee.html) | Leaving portal for the leaver: tasks before LWD, work handover (add, edit, send to recipient, AI suggests items being held from Jira/Teams/Outlook), assets and accounts, clearance, exit interview, last-day schedule, documents, settlement; leaving assistant (Q&A, drafts, routes to C&B/HR) |
| [offboarding/prototype/offboarding-handover.html](offboarding/prototype/offboarding-handover.html) | Handover screen for the recipient: each item confirmed / questioned / returned, AI summary and suggested questions, handover session with calendar check, permissions to be transferred, confirmation of full receipt to the manager; handover assistant (risks, 30-day onboarding plan) |
| [offboarding/prototype/offboarding-tracker.html](offboarding/prototype/offboarding-tracker.html) | Overall progress by role (HR, leaver, recipient, manager, IT, Admin, Accounting, C&B): 6 stages, progress updates in %, completion with outcome, clearance records outstanding amounts, key information for the last day, common / internal channels, hides debt, settlement and exit interview from people without permission |
| [offboarding/prototype/module/index.html](offboarding/prototype/module/index.html) | **Role-based offboarding module** (latest version): dropdown of 8 roles (HR, Leaver, Handover recipient, Manager, IT, Admin, Accounting, C&B), each role has its own screen tabs; time status (On track / Due soon / Overdue / Done late) calculated by code. The 7 pending design decisions are not yet applied |

### M3 — Ticket handling

| Document | Content |
|---|---|
| [ticket/README.md](ticket/README.md) · [prototype](ticket/prototype/ticket-management.html) | Summary of the ticket spec, the platform part reused by Onboarding/Offboarding, new ticket types to add, deviations from the 15/11 meeting minutes |
| [ticket/teams-channel.md](ticket/teams-channel.md) | Microsoft Teams channel: create, approve, and execute tickets in Teams (`UC-TEAMS-*`, `US-TEAMS-*`, `BR-TEAMS-*`) |
| [../Ai-Ticket-Agent/02-spec-v2.md](../Ai-Ticket-Agent/02-spec-v2.md) | **Origin** — HRM Approval Ticket spec v2.0 (UC-01…07, US-01…14, BR-01…08, AI-1…5) |
| [../Ai-Ticket-Agent/01-brainstorm-v1.md](../Ai-Ticket-Agent/01-brainstorm-v1.md) | Brainstorm v1: ticket catalogue by employee lifecycle (section 10), approvers (section 9) |

### M4 — Violations, attendance explanations

| Document | Content |
|---|---|
| [infringement/README.md](infringement/README.md) | Summary of UC-08, links to tickets and to Onboarding/Offboarding |
| [infringement/uc-08-infringement-handling.md](infringement/uc-08-infringement-handling.md) | **Origin** — UC-08 Inspection: handling violations (US-T01…07, BR-09…13) |

### Design system

| Document | Content |
|---|---|
| [design-system/README.md](design-system/README.md) | Guide: tokens, list of components and classes, how to embed |
| [design-system/index.html](design-system/index.html) | Showcase of all colours, type and components, with light/dark mode |
| `design-system/tokens.css` · `components.css` · `icons.svg` · `tokens.json` | File used when coding |

### Source documents and conventions

| Document | Role |
|---|---|
| [../ai-in-hr-mindmap-doc.svg](../ai-in-hr-mindmap-doc.svg) | Mindmap "AI in HR" |
| [Meeting summary – AI direction for the HR application](<../Tóm tắt buổi họp – Định hướng AI cho ứng dụng HR.md>) | Minutes of the 15/11/2026 meeting |
| [../CLAUDE.md](../CLAUDE.md) | VSF HRM UI design rules (apply when building prototypes) |
| [../TEMPLATE-GUIDE.md](../TEMPLATE-GUIDE.md) | Identifier scheme and the 7 documentation steps |

## 3. Identifier conventions

IDs carry a module prefix so that they do not clash with the ticket spec (`UC-01…`, `US-01…`, `BR-01…`) and UC-08 (`US-T…`).

| Prefix | Object | Example |
|---|---|---|
| `F-ONB-`, `F-OFB-` | Feature | `F-ONB-06` |
| `UC-ONB-`, `UC-OFB-` | Use case | `UC-OFB-03` |
| `US-ONB-`, `US-OFB-` | User story | `US-ONB-09` |
| `BR-ONB-`, `BR-OFB-`, `BR-DOC-`, `BR-COM-` | Business rule | `BR-DOC-02` |
| `NFR-<GROUP>-` | Non-functional requirement | `NFR-SEC-01` |
| `Q-` | Open question | `Q-07` |
| `F-TEAMS-`, `UC-TEAMS-`, `US-TEAMS-`, `BR-TEAMS-`, `NFR-TEAMS-` | Microsoft Teams channel for tickets | `UC-TEAMS-04` |

## 4. Progress through the 7 documentation steps

- [x] Step 1 — Requirements (draft for Onboarding, Offboarding)
- [ ] Step 2 — Information architecture, UI/UX
- [ ] Step 3 — C4 + arc42 architecture
- [ ] Step 4 — Database + API contract
- [ ] Step 5 — Source code folder structure
- [ ] Step 6 — Detailed design
- [ ] Step 7 — Ready for implementation + traceability
