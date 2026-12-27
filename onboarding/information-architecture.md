# M1 — Onboarding: Information architecture

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Back to README](../README.md) · [Scope](scope.md) · [PRD](onboarding-prd.md) · [User stories](user-stories.md) · [INVEST](invest-requirements.md) · [Design system](../design-system/README.md)

This document describes the information structure, screens, permissions, and UI states. It does not cover the detailed data model, the API, or the C4 architecture.

## 1. Principles of information organization

1. **The process is the main axis, the person the secondary one.** HR works on a process (one batch, one D0); each new hire has a separate case but differs only in steps that have "values per person".
2. **Time first, department second.** Steps are ordered by time (Before day one → Day one → First week), not by department. The department is an attribute "in charge" of the step.
3. **Every item has an owner.** Every step, preparation task, and expected result shows the assigned person or department; nothing is without an owner.
4. **Status is visible at every level.** Process → step (stepper color) → result (x/y) → person. Status always has text, not only color (NFR-UX-04).
5. **Details open in place.** New hire details, preparation tasks, and ticket creation open in drawers on the editor; the user does not leave the current screen.
6. **AI is a suggestion layer.** All AI content has a label and Apply / Skip buttons; AI does not send or approve for a person (AI-1).
7. **Each party has its own space.** HR (web), back office (ticket inbox), manager (new hires of the team), new hire (portal); all meet on the shared tracking screen.

## 2. Sitemap

Codes: `P` page · `D` drawer · `M` modal. The routes are a proposal for the frontend.

```text
HR Onboarding / HR Admin (web)
├── /onboarding ..................................... P-ONB-01 Overview (tracking board, D-1 readiness)
├── /onboarding/processes?status= ................... P-ONB-02 Process list
│   └── modal ....................................... M-ONB-01 Create a process (one person / several people)
├── /onboarding/processes/:id?step= ................. P-ONB-03 Process editor
│   ├── drawer ...................................... D-ONB-01 Preparation task (notes, documents, agent)
│   ├── drawer ...................................... D-ONB-02 New hire (view, edit details)
│   ├── drawer ...................................... D-ONB-03 Create a ticket (template, AI, email)
│   ├── modal ....................................... M-ONB-02 View as new hire
│   ├── modal ....................................... M-ONB-03 Publish / list of errors
│   ├── modal ....................................... M-ONB-04 Confirm the choice of a busy person
│   └── modal ....................................... M-ONB-05 View an exported document
├── /onboarding/cases/:id?tab=checklist|docs|mail|log  P-ONB-04 Case of one new hire
├── /onboarding/review .............................. P-ONB-05 Document review queue              (HR Admin)
├── /onboarding/review/:caseId ...................... P-ONB-06 Document review, OCR, verification (HR Admin)
├── /onboarding/sessions ............................ P-ONB-07 Orientation, training              (HR, L&D)
└── /onboarding/templates, /:id ..................... P-ONB-08 Onboarding templates

Back office, support people (use the M3 ticket platform)
├── /tickets?box=mine|dept .......................... P-ONB-09 My ticket inbox / department inbox
└── /tickets/:id .................................... P-ONB-10 Execution ticket details

Shared by several parties
└── /onboarding/track/:caseId?channel=common|internal  P-ONB-11 Shared tracking screen

New hire (portal, temporary account)
├── /portal ......................................... P-ONB-12 Portal home (tasks, navigation cards)
├── /portal/documents ............................... P-ONB-13 Submit documents
├── /portal/profile ................................. P-ONB-14 Personal information
├── /portal/policies ................................ P-ONB-15 Policies to read
├── /portal/schedule ................................ P-ONB-16 Schedule, journey
├── /portal/contracts ............................... P-ONB-17 Contract, papers to sign
└── /portal/assessments ............................. P-ONB-18 Quiz

Direct manager
├── /team/onboarding ................................ P-ONB-20 New hires of the team
└── /team/onboarding/:caseId/plan ................... P-ONB-19 Integration plan

System: /403 No permission · /404 Not found
```

## 3. Screen hierarchy and navigation

```mermaid
flowchart TB
    P01["P-ONB-01 Overview"] --> P02["P-ONB-02 Process list"]
    P01 --> P04["P-ONB-04 New hire case"]
    P02 -->|"Create"| M01["M-ONB-01 Create a process"]
    M01 --> P03["P-ONB-03 Process editor"]
    P02 -->|"open a row"| P03
    P03 --> D01["D-ONB-01 Preparation task"]
    P03 --> D02["D-ONB-02 New hire"]
    P03 --> D03["D-ONB-03 Create a ticket"]
    P03 --> M02["M-ONB-02 View as new hire"]
    P03 --> M03["M-ONB-03 Publish"]
    M03 -->|"publish"| P04
    M03 -->|"publish"| P12["P-ONB-12 New hire portal"]
    D03 -->|"ticket"| P09["P-ONB-09 Ticket inbox"]
    P09 --> P10["P-ONB-10 Ticket details"]
    P04 --> P11["P-ONB-11 Shared tracking"]
    P05["P-ONB-05 Document queue"] --> P06["P-ONB-06 Document review"]
    P04 -->|"Documents tab"| P06
    P12 --> P13["P-ONB-13 Submit documents"] & P15["P-ONB-15 Policy"] & P16["P-ONB-16 Schedule"] & P17["P-ONB-17 Contract"] & P18["P-ONB-18 Quiz"]
    P12 --> P11
    P20["P-ONB-20 Team"] --> P19["P-ONB-19 Integration plan"]
    P20 --> P11
```

### 3.1 HR application frame

| Region | Content | Notes |
|---|---|---|
| Top bar | HRM logo · module name · today’s date · light/dark switch · user | 48px high |
| Sidebar | Onboarding group (Overview, Onboarding processes, Document review, Orientation, Templates) · Other modules group | Open: 3/12 of the width; compact: icons only, 64px. Opening P-ONB-03 compacts it, unless the user has chosen otherwise |
| Content | Breadcrumb · title · page actions · page body | |

### 3.2 Layout of P-ONB-03 Process editor

```text
┌ Header: breadcrumb · process name · status · meta (type, D0, number of people, updated) · [View as new hire] [Save draft] [Publish]
├──────────────────────────── Middle (remaining) ─────────────────────────────┬──── Right (3/12) ────────┐
│ Preparation checklist (dropdown) — next task · progress · x/y               │ Documents (toggle, 1/3)  │
│   open: task list + assignees · add a task                                  │   tabs Imported/Exported │
├─────────────────────────────────────────────────────────────────────────────┤──────────────────────────┤
│ Step timeline — total steps · tickets accepted · color legend               │ Onboarding assistant     │
│ Horizontal stepper: [Start][Before day one][Day one · Tue 01/12][Week 1] +  │   quick suggestions      │
│ Content of one step (own scroll): Expected results · step information ·     │   input, file, link      │
│   values per person · in charge · documents · ‹ Previous  Next ›            │                          │
└─────────────────────────────────────────────────────────────────────────────┴──────────────────────────┘
```

When Documents is closed, the chat takes its place. Below 1280px: two columns become one, chat at least 420px high (prototype).

## 4. Information objects

Conceptual level, used to organize the screens. The detailed data model is made in the backend design step.

| Object | Contains | Belongs to | Shown on |
|---|---|---|---|
| **Process** | Code, batch name, type (one / several people), D0, status, creator, updated | — | P-ONB-02, 03 |
| **New hire / Case** | Full name, job title, department, manager, buddy, contact, contract type, source, notes | Process | D-ONB-02, P-ONB-04, portal |
| **Step** | Name, day relative to D0, time or deadline, location, what the new hire must do, documents, values per person | Process | Stepper, P-ONB-03 |
| **Value per person** | Value of one step for one person (equipment, size, documents, department) | Step × New hire | Table in the step, D-ONB-02, ticket |
| **In charge** | Kind (department / person), department, person, acceptance status, reason for declining | Step | In charge block, stepper |
| **Ticket** | Code, subject, description, recipient, acceptance deadline, sending method, email, attachments, author | Step | D-ONB-03, P-ONB-09, 10 |
| **Expected result** | Content, assigned party, done status (who, role, when), confirmation per person | Step | Expected results block, P-ONB-10, portal |
| **Preparation task** | Content, assignee, done/open, related step, notes, documents, subtasks | Process | Checklist, D-ONB-01 |
| **Imported document** | Name, type, source, steps that use it | Process | Imported tab |
| **Exported document** | Type (ticket, email, AI content), name, creator, AI flag, time, step, content | Process | Exported tab, M-ONB-05 |
| **Personal document** | Type, photo, OCR result, confidence, flags, status, original verification | Case | P-ONB-06, 13 |
| **Message** | Channel (shared / internal), sender, content, pin | Case | P-ONB-11 |

## 5. Permission matrix

✓ allowed · 👁 view only · Own only one’s own · — no permission. The AI-Agent runs with the permissions of the current user (NFR-AI-06).

| Screen / action | New hire | Manager | Buddy | HR Onboarding | HR Admin | C&B | Support person / Back office | Back-office lead | L&D | AI-Agent |
|---|---|---|---|---|---|---|---|---|---|---|
| P-ONB-01 Overview | — | — | — | ✓ | 👁 | — | — | — | — | — |
| P-ONB-02 Process list | — | — | — | ✓ | 👁 | — | — | — | 👁 | — |
| Create, edit, publish, change D0 of a process | — | — | — | ✓ | — | — | — | — | — | Proposes |
| Add / edit / remove a new hire (D-ONB-02) | — | — | — | ✓ | ✓ edit contact | — | — | — | — | Extracts |
| Turn on values per person, enter values | — | — | — | ✓ | — | — | — | — | — | Suggests |
| Assign a department / person, create a ticket (D-ONB-03) | — | — | — | ✓ | — | — | — | — | — | Drafts |
| Accept / decline a ticket to a named person | — | ✓ Own | — | — | — | ✓ Own | ✓ Own | — | ✓ Own | **No** |
| Assign a department ticket | — | — | — | — | — | ✓ own department | — | ✓ own department | — | **No** |
| Mark an expected result as done | Own (tasks of the new hire, confirm receipt) | ✓ assigned | ✓ assigned | ✓ all results | ✓ assigned | ✓ assigned | ✓ assigned | ✓ own department | ✓ assigned | **No** |
| Reopen a done result | — | — | — | ✓ | — | — | — | — | — | — |
| Preparation checklist: add, assign, check off | Own (assigned tasks) | Own | — | ✓ | Own | Own | Own | — | Own | `/viecnho` proposes |
| Agent in a task (`/soan /tomtat /viecnho /email`) | — | — | — | ✓ | — | — | — | — | — | Drafts |
| Onboarding assistant (chat) | — | — | — | ✓ (waits for Q-27) | — | — | — | — | — | Proposes |
| Imported documents: add, link to a step | — | — | — | ✓ | ✓ | — | — | — | — | — |
| Exported documents: view | — | — | — | ✓ | ✓ | — | Own tickets | — | — | — |
| M-ONB-02 View as new hire | — | — | — | ✓ | — | — | — | — | — | — |
| P-ONB-04 New hire case | — | Own employees (no document photos) | Accompanied person (limited) | ✓ | ✓ | C&B part | — | — | — | By permission |
| P-ONB-05, 06 Review, confirm documents | — | — | — | 👁 | ✓ | Documents C&B needs | — | — | — | OCR, suggestions; does **not** confirm |
| P-ONB-09, 10 Ticket inbox, details | — | Own tickets | — | 👁 tickets of own processes | — | C&B tickets | Own tickets | Tickets of own department | Own tickets | — |
| P-ONB-11 Shared tracking: view | Own | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | — |
| P-ONB-11 Shared channel: send messages | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | Not decided | Not decided | ✓ | — |
| P-ONB-11 Internal channel | — | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | — |
| P-ONB-11 Pin messages | — | — | — | ✓ | — | — | — | — | — | — |
| P-ONB-12…18 New hire portal | Own | — | — | View on behalf (logged) | — | — | — | — | — | Q&A (waits for Q-27) |
| P-ONB-19, 20 Integration plan | 👁 | ✓ | 👁 | 👁 | — | — | — | — | — | Drafts |
| P-ONB-07 Orientation, attendance | — | — | — | ✓ | — | — | — | — | ✓ | — |
| P-ONB-08 Onboarding templates | — | — | — | ✓ | — | — | — | — | — | Suggests |

Managers do not see photos of personal documents, health certificates, or résumés. Every view of a document photo is logged (NFR-SEC-03).

## 6. Main task flows

| Flow | User | Steps | Screens | Stories |
|---|---|---|---|---|
| **TF-ONB-01** Plan an onboarding batch for several people | HR | Onboarding processes → "Onboarding for several people" → enter the batch name, D0, list → editor → import more from Excel through the assistant → turn on values per person in the equipment and logistics steps → View as new hire → Publish | P-ONB-02 → M-ONB-01 → P-ONB-03 → M-ONB-02 → M-ONB-03 | 18, 19, 20, 29 |
| **TF-ONB-02** Assign a person by availability | HR | Step → In charge → "Choose a named person" → search → see free/busy → (busy: confirm) → ticket drawer → Create | P-ONB-03 → M-ONB-04 → D-ONB-03 | 21, 24 |
| **TF-ONB-03** Handle a declined step | HR | Stepper shows an orange number → open the step → read the reason → "Choose another person" → TF-ONB-02 | P-ONB-03 | 21, 22 |
| **TF-ONB-04** Create a ticket with an email | HR | Ticket drawer → "Ticket and email" → "Ask AI to summarize" → edit → check the email recipients → Create → the ticket and email enter Exported | D-ONB-03 → Exported tab | 24, 28 |
| **TF-ONB-05** Receive and complete a ticket | Back office | Ticket inbox → open → Accept (named person) or assign (department) → do the work → mark each result as done → enter the asset code → Complete | P-ONB-09 → P-ONB-10 | 03, 22, 23, 25 |
| **TF-ONB-06** The new hire prepares before day one | New hire | Invitation letter → portal → data consent → submit documents → read policies → see the schedule, "For you only" → confirm own tasks | P-ONB-12 → 13 → 15 → 16 | 05, 06, 17, 26 |
| **TF-ONB-07** Check D-1 readiness | HR | Overview → filter "Not ready" → open the case → see open tasks and results and who holds them → remind or reassign | P-ONB-01 → P-ONB-04 → P-ONB-03 | 04, 15, 25 |
| **TF-ONB-08** Change the start date | HR | Editor → change D0 in the header → steps move with it → warning about busy people → assign again → Update the plan | P-ONB-03 → M-ONB-03 | 34, 21 |
| **TF-ONB-09** Prepare a task with the agent | HR | Checklist → open a task → `/tomtat` document → `/viecnho` split the task → assign people | D-ONB-01 | 27, 33 |
| **TF-ONB-10** Review documents | HR Admin | Queue → open a case → confirm identity fields → resolve mismatch flags → accept → verify originals on D0 | P-ONB-05 → P-ONB-06 | 07, 08, 09 |

## 7. UI/UX state contract

The contract between design and development: every screen and component must have all the states below and use the exact labels and badge classes of the [design system](../design-system/README.md).

### 7.1 Screen states

| State | Display | Applies to |
|---|---|---|
| Loading | Skeleton with the real layout (fading pulse, no gradient); AI shows "Drafting…" | Every page, drawer, chat |
| Empty | One sentence + the next action. Example P-ONB-02: "No processes yet. Choose a type above to create one." Exported documents: "Tickets, emails, and AI-written content appear here after they are sent or applied." | Lists, tabs, tables |
| Partial | Data exists but is incomplete: the new hire card shows "Job title missing"; a step without a location shows "No location yet" | Cards, steps |
| Input error | Red border, message below the field, focus on the first field with an error; the modal/drawer stays open | Forms, drawers, modals |
| System error | Short message, reference code, retry button; entered data is kept | Sending tickets, publishing, file upload |
| Blocked action | A list of reasons (M-ONB-03) instead of a disabled button without explanation | Publishing, closing a case |
| Read-only | Completed process: all fields are locked, Publish is hidden; documents and the log can still be viewed | P-ONB-03 |
| No permission | 403 page; inside a page: the block is hidden, not shown as locked | Every page |
| AI | Block "AI suggestion" in sapphire, label, Apply / Skip buttons; once applied it becomes a confirmation line | Chat, task drawer, ticket drawer |
| Simulated (prototype only) | Link "Simulate: …" | The other side of tickets and results |

### 7.2 Business states and their display

**Process**

| Code | Label | Badge | Moves to | Who |
|---|---|---|---|---|
| `draft` | Draft | `hrm-badge--draft` | `running` (Publish) | HR |
| `running` | Running | `hrm-badge--processing` | `done` | HR, when every case is closed |
| `done` | Completed | `hrm-badge--done` | — | — |

**Party in charge of a step** (stepper: border and colored dot)

| Code | Label on the step | Badge | Stepper color | Moves to | Who |
|---|---|---|---|---|---|
| `none` | Not assigned | `draft` | Orange · Needs action | `sent`, `pending` | HR |
| `sent` | Sent to the department, waiting for assignment | `pending` | Sapphire · Waiting for a response | `deptAssigned` | Department lead |
| `deptAssigned` | Assigned · name | `approved` | Green · Accepted | — | — |
| `pending` | Waiting for name to accept | `pending` | Sapphire · Waiting for a response | `accepted`, `declined` | Recipient |
| `accepted` | name accepted | `approved` | Green | — | — |
| `declined` | name declined + reason | `rejected` | Orange · Needs action | `pending`, `sent` | HR assigns again |

Step New hire case: green when everyone has a full name, job title, and department; orange when something is missing.

**Expected results**

| State | Display |
|---|---|
| Open (assigned to another party) | Empty checkbox · "Waiting for {party} to mark as done" |
| Done | Checked, text struck through · "Done · {person} ({role}) · {time}" |
| Assigned to the new hire | Person icon · strip of names, people who confirmed have ✓ and a green border |
| Reopened | Back to "Open", the log records who reopened it |

**Preparation tasks:** Open / Done (checked, struck through). Assignee label: sapphire; "New hire": violet.

**Execution tickets** (M3): Sent → Accepted / Assigned → In progress → Completed; branches: Declined, Returned, Overdue (`hrm-badge--overdue`). The color for execution tickets is not decided (DS-01).

**Personal documents:** Not submitted (`draft`) → Submitted (`new`) → More information needed (`returned`) / Accepted (`approved`) → Original verified (`done`). Flags "Mismatch" (`violation`), "Check against the original" (never use the word "forged", BR-DOC-08).

**Exported documents:** type `TK` ticket · `EML` email · `AI` AI content; the creator line has an AI icon when AI was involved.

### 7.3 Component contract

| Component | Contract |
|---|---|
| **Step stepper** | One number per step; grouped as Start / Before day one / Day one · weekday date / First week; the label below the number is the time or "due D-x". When a step is selected, its number is filled with violet and the content appears below with its own scroll. `role="tablist"`, keys ←/→/Home/End. The button "+" at the end adds a step |
| **Checklist dropdown** | Collapsed: next task, progress, x/y. Open: scrolling list up to 220px, add-task form with content + assignee. `aria-expanded` on the button |
| **Drawer** | Opens from the right, 560–640px wide, with a scrim. Esc, the close button, and clicking the scrim close it. Open: focus on the first field; close: focus returns to the button that opened it. Changes are saved only with the main button (Save, Create ticket) |
| **Modal** | Title, description, body, buttons. Dangerous actions use a red button and require a reason. It does not close while there are errors |
| **Documents block** | Imported / Exported tabs with counts. Open, it takes 1/3 of the right column and scrolls when long; closed, the chat takes its place |
| **Assistant chat** | One thread for data entry and plan changes. Quick suggestions in one horizontally scrolling line. Enter sends, Shift+Enter adds a line. Extraction results are a table with checkboxes + an Add button; proposals have Apply / Skip |
| **New hire card** | Basic information only: avatar, full name, job title · department, manager · source, missing-data warning. Click opens D-ONB-02 |
| **Toast** | Result of the action in one sentence with the name of the object ("Created TK-4101 for IT."); errors use the error style; no sensitive personal data |
| **Badge** | Always has text; class by table 7.2 |

### 7.4 Content conventions

| Item | Convention |
|---|---|
| Date, time | `dd/mm/yyyy`, 24h; relative days D-x, D0, D+x; weekdays abbreviated Mon…Sun |
| Terms | Process (plan of a batch) · Step · In charge · Expected result · Preparation task · Values per person · Imported / Exported · New hire |
| AI label | "AI suggestion", "Summarized by AI, check before sending", creator "Written by AI · {HR} sent by" |
| Error text | Says what to do: "Enter a job title.", "Choose a start date after today." |
| Proper names | Keep the names of people and departments as in the case; do not abbreviate departments except IT, C&B, L&D |

### 7.5 Accessibility

- Every control works with the keyboard; the focus order follows the reading layout.
- Focus is visible (2px outline); the outline is never removed, except on headings that receive focus from code.
- Every input has a label (also when the label is hidden); icon-only buttons have `aria-label` and a tooltip.
- The chat message area `aria-live="polite"`; drawer, modal `role="dialog"` + `aria-modal`.
- Contrast follows the tokens of the design system; state is never shown by color alone.

## 8. Mapping of pages ↔ prototype

| Page | Prototype | Notes |
|---|---|---|
| P-ONB-01, 04, 05, 06, 07, 08 | [onboarding-hr.html](prototype/onboarding-hr.html) (v1) | Not moved to the v2 layout yet |
| P-ONB-02, 03, D-ONB-01…03, M-ONB-01…05 | [onboarding-hr-v2.html](prototype/onboarding-hr-v2.html) | Current version |
| P-ONB-11 | [onboarding-tracker.html](prototype/onboarding-tracker.html) | |
| P-ONB-12…18 | [onboarding-newhire.html](prototype/onboarding-newhire.html) | One combined page with navigation cards |
| P-ONB-09, 10 | [ticket-management.html](../ticket/prototype/ticket-management.html) | Belongs to M3; no execution ticket type yet |
| P-ONB-19, 20 | — | Not built |
