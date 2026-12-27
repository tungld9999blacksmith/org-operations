# M1 — Onboarding: PRD

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026
>
> Owner: @Tùng · Author: BA/HR (drafted with AI support)

[← Back to README](../README.md) · [Scope](scope.md) · [User stories](user-stories.md) · [INVEST](invest-requirements.md) · [Information architecture](information-architecture.md) · [Original requirements](01-requirements.md) · [Business rules](../requirements/business-rules.md)

## 1. Summary

Onboarding is organized by **process**: a timeline plan for one person, or for a batch of people with the same start date (D0). Everyone in a process goes through the same **steps** managed by HR; people differ only in department integration, equipment, logistics, and documents. Each step has a party in charge (a department or a named person) who accepts through a **ticket**, and has **expected results** assigned to each party. AI drafts, suggests, and warns; people send, approve, and confirm (AI-1…AI-5).

Problem, goals, non-goals, and the state of the prototype are in [scope.md](scope.md).

## 2. Feature layers

```mermaid
flowchart TB
    subgraph L6["L6 · Control and traceability"]
      F13["F-ONB-13 HR tracking board"]
      F22["F-ONB-22 Imported/exported documents"]
      F15["F-ONB-15 Close the case"]
    end
    subgraph L5["L5 · AI support"]
      F23["F-ONB-23 Data entry and planning assistant"]
      F26["F-ONB-26 Agent in checklist tasks"]
      F06["F-ONB-06 OCR, AI check"]
    end
    subgraph L4["L4 · Experience of the parties"]
      F05["F-ONB-05 New hire portal"]
      F24["F-ONB-24 Shared tracking screen"]
      F09["F-ONB-09…12 Orientation, integration, signing"]
    end
    subgraph L3["L3 · Case and documents"]
      F07["F-ONB-07 Paper copy check"]
      F08["F-ONB-08 Letters, reminders"]
    end
    subgraph L2["L2 · Coordination"]
      F18["F-ONB-18 Assign, accept/decline"]
      F21["F-ONB-21 Create a custom ticket"]
      F20["F-ONB-20 Expected results"]
      F04["F-ONB-04 Ticket back-office"]
    end
    subgraph L1["L1 · Planning (engine)"]
      F16["F-ONB-16 Process for one / several people"]
      F17["F-ONB-17 Step timeline"]
      F19["F-ONB-19 Values per person"]
      F03["F-ONB-03 Preparation checklist for several parties"]
      F01["F-ONB-01 Onboarding templates"]
    end
    L1 --> L2 --> L3 --> L4
    L5 -. "supports" .-> L1
    L5 -. "supports" .-> L2
    L5 -. "supports" .-> L3
    L2 --> L6
```

| Layer | Purpose | Features | Release |
|---|---|---|---|
| **L1 Planning** | Turn a batch of new hires into a plan with times, locations, and people in charge | F-ONB-01 Templates · F-ONB-02 Create a case · F-ONB-03 Preparation checklist for several parties · **F-ONB-16** Process for one / several people · **F-ONB-17** Step timeline (stepper) · **F-ONB-19** Values per person | P1 |
| **L2 Coordination** | Assign the right person, know early who accepts and who declines | F-ONB-04 Back-office tickets · F-ONB-14 Date change, no-show · **F-ONB-18** Assign a department / person by availability, accept/decline · **F-ONB-20** Expected results per step · **F-ONB-21** Create a custom ticket | P1 (F-ONB-14: P3) |
| **L3 Case, documents** | Complete, correct, and verified documents | F-ONB-07 Paper copy check · F-ONB-08 Letters, reminders · F-ONB-12 Signing tracking | P1–P3 |
| **L4 Experience of the parties** | Each party sees its own work | F-ONB-05 New hire portal · F-ONB-09 Orientation · F-ONB-10 Quiz · F-ONB-11 Department plan · **F-ONB-24** Shared tracking screen · **F-ONB-25** Q&A on the portal | P2–P3 |
| **L5 AI support** | Less manual entry, drafting, pointing out risks | F-ONB-06 OCR, AI check · **F-ONB-23** Data entry and planning assistant · **F-ONB-26** Agent in checklist tasks | P1 (drafting) · P2 |
| **L6 Control, traceability** | Know who does what and who created which document | F-ONB-13 Tracking board · F-ONB-15 Close the case · **F-ONB-22** Imported/exported documents | P1–P3 |

### New features (added from prototype v2)

F-ONB-01…15 keep their definitions in [01-requirements.md](01-requirements.md#4-features).

| ID | Feature | Description | Layer | Release | Prototype |
|---|---|---|---|---|---|
| F-ONB-16 | Onboarding process | Create a plan for one person or a batch with the same D0; enter the batch name and the job title and department of each person; status Draft → Running → Completed | L1 | P1 | v2 · Onboarding processes |
| F-ONB-17 | Step timeline | A step has start/end times or a deadline, a location, what the new hire must do, and documents; groups Before day one / Day one / First week; numbered horizontal stepper | L1 | P1 | v2 · stepper |
| F-ONB-18 | Assign the party in charge | Send a ticket to a department (which assigns its own people) or choose a named person by availability; the recipient accepts or declines with a reason | L2 | P1 | v2 · In charge block |
| F-ONB-19 | Values per person | A step that has "values per person" turned on has its own value table: equipment, logistics, documents, department | L1 | P1 | v2 · table per person |
| F-ONB-20 | Expected results | Each step has a list of results, each assigned to one party; the assigned party, HR, or the new hire marks it as done; who and when are recorded; results assigned to "New hire" are tracked per person | L2 | P1 | v2 · Expected results block |
| F-ONB-21 | Create a custom ticket | Drawer: recipient, acceptance deadline, sending method (ticket only / ticket with email), description from a template or AI summary, with expected results, table per person, documents | L2 | P1 | v2 · ticket drawer |
| F-ONB-22 | Imported/exported documents | Imported tab (source, steps that use it) and Exported tab (tickets, emails, AI content; records the creator and whether AI was used) | L6 | P2 | v2 · right column |
| F-ONB-23 | Data entry and planning assistant | Import new hires from eHiring, Excel, OCR, or a pasted list; link sources; check schedule conflicts, move times, add steps, summarize; every change waits until HR clicks Apply | L5 | P2 · waits for Q-27 | v2 · right chat |
| F-ONB-24 | Shared tracking screen | HR, new hire, back office, and manager see the progress by phase, pinned key information, and discussion channels | L4 | P2 | tracker |
| F-ONB-25 | Q&A on the new hire portal | The new hire asks about the schedule, location, and contacts; answers come from the process data | L4 | Proposed · waits for Q-27 | newhire |
| F-ONB-26 | Agent in checklist tasks | In the task drawer: `/soan`, `/tomtat`, `/viecnho`, `/email` or the button "Ask the agent"; results have an Apply button | L5 | P1 | v2 · checklist drawer |

## 3. User stories by layer

Story details and acceptance criteria are in [user-stories.md](user-stories.md); the INVEST assessment is in [invest-requirements.md](invest-requirements.md).

| Layer | User stories |
|---|---|
| L1 Planning | US-ONB-01, 18, 20, 27, 34 |
| L2 Coordination | US-ONB-02, 03, 15, 16, 21, 22, 23, 24, 25, 26, 29 |
| L3 Case, documents | US-ONB-07, 08, 09, 10 |
| L4 Experience of the parties | US-ONB-04, 05, 06, 11, 12, 13, 14, 17, 31, 32 |
| L5 AI support | US-ONB-19, 30, 33 (and the AI part of US-ONB-24) |
| L6 Control, traceability | US-ONB-04, 28 |

## 4. Use cases

UC-ONB-01…12 are unchanged in [01-requirements.md](01-requirements.md#5-use-cases). UC-ONB-02 (create a case) is carried out through UC-ONB-13: a process creates one case per person (BR-ONB-01).

| ID | Use case | Main actor | Main flow | Exceptions | Role of AI |
|---|---|---|---|---|---|
| UC-ONB-13 | Plan and publish an onboarding process | HR | Choose one / several people → enter the batch name, D0, list → the system generates steps from the template → HR adjusts steps, assignment, values per person → Publish: check → send the remaining tickets → open the new hire portal → create a case per person | Job title, department, or location missing; step declined: publishing is blocked and errors are listed | Checks conflicts, summarizes the plan |
| UC-ONB-14 | Assign the party in charge of a step | HR, support person, department lead | Choose a department → ticket to the queue → the lead assigns a person; **or** find a person → see availability → send the ticket → the recipient accepts / declines | Person busy: warning before sending · Declined: the step becomes "Needs action", HR chooses another person · Acceptance overdue: remind, escalate | Suggests free people |
| UC-ONB-15 | Create a custom ticket | HR | Click create ticket → prefilled drawer → choose the sending method → description from a template or AI summary → choose attachments → (email) enter recipients, subject, body → Create | Subject or description missing, invalid email: blocked, the field is shown | Writes the description and email; labelled, HR edits before sending |
| UC-ONB-16 | Track and confirm expected results | Assigned party, HR, new hire | The assigned party marks as done → person, role, and time are recorded; for results of the new hire, each person confirms | HR acts for someone: recorded as "on behalf" · Undo done: HR reopens, logged · Assigned party changed: the done status is cleared when it changes between "New hire" and another party | — |
| UC-ONB-17 | Import new hires from a source | HR | Choose a source (eHiring, Excel, OCR, pasted list) → the system extracts → HR selects → Add to the process | Low-confidence field: left empty and marked (BR-DOC-02) · Person already exists: skipped and reported | OCR, extraction, confidence marking |
| UC-ONB-18 | Discuss on the shared tracking screen | HR, new hire, back office, manager | Open the tracking screen → see the phase and the tasks by party → send a message in the shared or internal channel → pin key information | The new hire does not see the internal channel | Summarizes the discussion |

## 5. User flow

### 5.1 Onboarding lifecycle

```mermaid
flowchart LR
    A["Candidate accepts the offer"] --> B["UC-ONB-13<br/>HR creates a process"]
    B --> C["Publish"]
    C --> D["Ticket to a department<br/>or a named person"]
    C --> E["Open the new hire portal"]
    C --> F["Case per person"]
    D --> G{"Accept?"}
    G -- "Declined" --> H["HR assigns again"] --> D
    G -- "Accepted" --> I["Do the work,<br/>mark results as done"]
    E --> J["Submit documents, OCR"]
    I --> K{"D-1: ready?"}
    J --> K
    K -- "Not yet" --> L["Warn, escalate"] --> K
    K -- "Yes" --> M["D0: day one by the timeline"]
    M --> N["First week, integration"] --> O["Close the case →<br/>probation review"]
```

### 5.2 HR plans and publishes a process (UC-ONB-13)

```mermaid
flowchart TD
    S["Process onboarding"] --> T{"One person<br/>or several?"}
    T --> U["Enter the batch name, D0,<br/>new hires"]
    U --> V["Editor: steps from the template"]
    V --> W["Import more people<br/>(eHiring, Excel, OCR)"]
    V --> X["Adjust steps: time, location,<br/>new hire tasks, documents"]
    V --> Y["Turn on values per person"]
    V --> Z["Assign parties in charge,<br/>create tickets"]
    V --> AA["Preparation checklist:<br/>assign, notes, agent"]
    W & X & Y & Z & AA --> AB["View as new hire"]
    AB --> AC{"Publish:<br/>errors left?"}
    AC -- "Yes" --> AD["List of errors"] --> V
    AC -- "No" --> AE["Send the remaining tickets,<br/>open the portal, create cases"]
```

### 5.3 Assign a named person and get a response (UC-ONB-14, UC-ONB-15)

```mermaid
sequenceDiagram
    actor HR
    participant H as HRM
    actor P as Support person
    HR->>H: Find a person, see availability
    H-->>HR: List of people, free/busy
    HR->>H: Choose a person → open the ticket drawer
    HR->>H: Description from a template or "Ask AI to summarize"
    H-->>HR: Draft with the AI label
    HR->>H: Edit, click Create ticket (with email if chosen)
    H->>P: Ticket + notification
    alt Accepts
        P->>H: Accept
        H-->>HR: Step "Accepted"
    else Declines
        P->>H: Decline, reason
        H-->>HR: Step "Needs action", suggest another person
    else Overdue
        H->>P: Remind
        H-->>HR: Leo thang
    end
```

### 5.4 Expected results (UC-ONB-16)

```mermaid
stateDiagram-v2
    [*] --> ChuaXong: Result created, assigned to one party
    ChuaXong --> Xong: The assigned party marks as done
    ChuaXong --> Xong: HR marks as done (recorded as "HR")
    ChuaXong --> Xong: The new hire confirms receipt
    Xong --> ChuaXong: HR reopens (logged)
    state "Assigned to the new hire" as NM {
      [*] --> TungNguoi: Each person confirms
      TungNguoi --> DuNguoi: Everyone has confirmed
    }
    ChuaXong --> NM: who = New hire
    NM --> Xong: All people
```

### 5.5 The new hire submits documents (UC-ONB-04, 05)

```mermaid
flowchart LR
    A["Receive the invitation letter<br/>(HR clicks send)"] --> B["Sign in to the portal"]
    B --> C["Consent to data processing<br/>BR-DOC-01"]
    C --> D["Upload each document"]
    D --> E["OCR + AI check"]
    E --> F["The new hire checks, corrects"]
    F --> G["Submit"]
    G --> H["HR Admin reviews<br/>low-confidence and identity fields"]
    H --> I{"Mismatch flags left?"}
    I -- "Yes" --> J["Request more information"] --> D
    I -- "No" --> K["Accepted"] --> L["D0: verify originals"]
```

### 5.6 Change the start date, person does not join (UC-ONB-11)

```mermaid
flowchart TD
    A["HR changes D0 of the process"] --> B["Every open step and deadline<br/>moves with it (BR-ONB-03)"]
    B --> C["People in charge are notified;<br/>busy at the new time: warning"]
    D["A new hire does not join"] --> E["Remove the person from the process<br/>(record the reason)"]
    E --> F["Close open tickets;<br/>recovery tickets for issued items (BR-ONB-12)"]
```

## 6. Additional business rules (proposed)

Moved into [business-rules.md](../requirements/business-rules.md) when decided.

| ID | Rule | Source |
|---|---|---|
| BR-ONB-15 | An expected result is marked as done by the assigned party, HR, or the new hire (for items the new hire received). Person, role, and time are always recorded; HR acting for someone else is stated | Q-29 |
| BR-ONB-16 | A process is published only when at least one new hire has a full name, job title, and department; every step has a location; no step is declined | UC-ONB-13 |
| BR-ONB-17 | A ticket to a named person must be accepted before the deadline (default 17:00 on the next working day, configurable). When it passes, a reminder is sent, then HR is informed | UC-ONB-14 |
| BR-ONB-18 | The values that "values per person" are entered by HR or taken from the template of the position; the ticket of that step always includes the table of values per person | F-ONB-19 |
| BR-ONB-19 | An exported document records the creator and the flag "contains AI"; AI content enters Exported only when HR sends it or clicks Apply | BR-COM-02 |

## 7. Metrics and measurement

| Goal | How it is measured in the system |
|---|---|
| G1 | Time when the result "Hand over the laptop", "Create an account" was done compared with 09:00 on D0 |
| G4 | Expected results done before the step deadline / all results |
| G7 | Steps whose party in charge is Accepted at D-3 / all steps |
| G8 | Time from creating the process to publishing (log) |
| G3 | OCR fields left unchanged / all OCR fields (BR-DOC-11) |

## 8. Dependencies and risks of M1

| # | Dependency / risk | Impact | Mitigation |
|---|---|---|---|
| R-ONB-01 | No reliable source of availability (Q-28) | The wrong person is assigned | V1 enters calendars in HRM; the recipient can still decline |
| R-ONB-02 | The back office does not respond to tickets | It is not known whether the step is accepted | BR-ONB-17 reminds and escalates; report by department |
| R-ONB-03 | The assistant chat contradicts the decision of the meeting of 15/11 (Q-27) | F-ONB-23, 25 must be dropped | Every assistant feature has an alternative with buttons and forms |
| R-ONB-04 | The new hire marks as done for the party in charge | Wrong done status | Allow only "confirm receipt"; the party in charge must still finish its own part (Q-29) |
