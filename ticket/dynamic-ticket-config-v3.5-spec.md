# Dynamic ticket configuration specification — Version 3.5

> Document version: 3.5 · 27/11/2026 · Status: Draft
> Source of the ideas: note `20.11.note.md`. Builds on: `dynamic-ticket-graph-config.md` (v2).
> Accompanying prototype: `dynamic-ticket-flow-v3.5/`. Previous version: `dynamic-ticket-config-v3.4-spec.md`.

## 0. Summary

Version 3 moves the focus from "approval flow" to **"coordinating one shared case file between several parties"**:

- All parties work on **one Shared form**. The shared form that the parties have agreed on is the **result (artifact)** of the ticket.
- Information between steps does not travel through node input/output. Everything is written to the **Context**, a JSON document that changes over time.
- There are **2 types of flow configuration**: **Task Flow** (a graph of work, a DAG) and **Actor Graph** (a graph of the handling parties).
- The system **does not manage other systems’ data**. It only records, coordinates, and reads/writes externally through **Input API**, **Action API** and **MCP**.
- Each ticket type has a **version list**. Only a **Draft** version can be edited.

### Changes in 3.5 (27/11/2026)

| # | Change | Section |
|---|---|---|
| 1 | **Each ticket type uses only one graph type**. The first time you open the Processing flow step, you choose Task Flow or Actor Graph. Changing the type deletes the current graph | 6.3, 12.1 |
| 2 | **A notification template only defines**: content, parameter sources (inject), attachments, sender (subject), channels (Email, Teams, Slack, SMS, In-app…). **It does not contain recipients** | 11.1 |
| 3 | **Recipients and timing** are chosen where the template is used: the node’s **Notifications** tab (step 5), hook, subscription, sensor. A recipient can be **anyone**, not only an actor in the ticket | 11.4, 12.6 |
| 4 | On the Notifications screen, Channels, Hooks, Subscriptions and Sensors are all edited in a **drawer** | 11.5 |
| 5 | Checks C23, C24 rewritten; C26 added | 14 |

### Changes in 3.4 (26/11/2026)

| # | Change | Section |
|---|---|---|
| 1 | **Notification template**: the final send configuration, with sender, content, channel, recipients, parameters and attachments. Hooks, sensors and subscriptions reuse templates | 11 |
| 2 | **File data in the context**: images, video, audio and documents are kept in the file store and **referenced** from the context | 4.5 |
| 3 | **Private context per actor** (replaces "private information"): each actor’s own store of data and documents, filled by upload or Input API | 4.2, 8.2 |
| 4 | The ticket running screen has the actor’s **Private store** | 16 |
| 5 | Checks C23–C25 added | 14 |

### Changes in 3.3 (26/11/2026)

| # | Change | Section |
|---|---|---|
| 1 | **The properties column in the Processing flow step has 3 tabs**: Overview, Work form (User Actor only), Branching | 12.2 |
| 2 | **Work form** (previously called task fields): the tab only shows a preview; press "Edit work form" to open the drag-and-drop form builder drawer, like the Shared form | 12.3, 8.4 |
| 3 | **Nodes have an alias**, used for branching and in code | 12.2 |
| 4 | **2 ways to branch**: UI (one field from the work form, shared form, context, or Action API result of the session) or **C# code** (a decision function that receives all the data) | 12.4, 12.5 |
| 5 | Branching is configured **starting from the target node**, then choosing values; enums allow several values, mutually exclusive; numbers use ranges or values; **conflict checks between branches**, **merging duplicates within a branch** | 12.4 |
| 6 | Checks C20–C22 added | 14 |

### Changes in 3.2 (25/11/2026)

| # | Change | Section |
|---|---|---|
| 1 | **Context has a history by step counter**: each key keeps a log `step → (actor, task, value)`; actors only see the latest value | 4.1, 4.4 |
| 2 | **Rule Actors come in 2 kinds**: Lambda Expression (expression tree, configured in the UI) and Method (written in C#). Rules have a **return type**, which is used for branching | 8.3, ADR-02 |
| 3 | **Map Rule results** to tasks (Task Flow) or actors (Actor Graph) by enum value, number range or value set; an **Other** branch is required | 6.6 |
| 4 | **Actor Graph allows two-way edges and cycles**, in exchange for a required **continue condition** and **step limit**. Task Flow is still a DAG | 2 (P5), 6.2, 6.4 |
| 5 | **Edges** have a name, direction and condition; click an edge to see its details | 6.5 |
| 6 | **Task fields** for User and Agent Actors, with a **Submit** button; branch by task field, shared form or context | 8.4 |
| 7 | **Action APIs in a task come in 2 kinds**: Hook on submit and Action button. An Agent can attach Hook Action APIs of the subject it runs on behalf of | 10.5 (A5), 10.6 |
| 8 | Notes for the **Ticket running screen**; checks C15–C19 added | 16, 14 |

### Changes in 3.1 (25/11/2026)

| # | Change | Section |
|---|---|---|
| 1 | **An Action API always has an owner**: a role, a specific person, or System | 10.5 |
| 2 | A User Actor can be **a role** or **a specific person**; when adding an actor, you can attach the Action APIs owned by that role or person | 8.2 |
| 3 | **System is a default role** (`system`), always present in every configuration, cannot be deleted, and has its own set of Action APIs | 8.1, 8.2 |
| 4 | Task and End can only call Action APIs of the owning actor; calls run with the owner’s identity | 12, 10.5 |
| 5 | The Connections screen gains owner and runtime identity columns; check C14 added at publishing | 10.4, 14 |

### Changes from v2

| Topic | v2 | v3 |
|---|---|---|
| Passing data | Nodes have results, edges have conditions | Shared **Context**, nodes write to the context |
| Graph type | One type, with Gates and return edges | **Task Flow** or **Actor Graph**. No condition nodes; conditions live in the node’s exit logic |
| Loops | Backward edges with a limited count | The configuration graph **must be a DAG**. "Returned" is a limited **rework action**, not an edge (section 6.4) |
| Participants | Roles inside each node | **Actors** declared separately in step 2: User, Agent, Rule, System |
| Private data | View permission by field | Adds **private information per person**, encrypted with that person’s key |
| Integration | System node | **Input API**, **Action API**, **MCP tool/resource**, with a separate management screen |
| Description language | Free-form condition expressions | Standard concepts: **Time, Stakeholder, Constraint, Expression, Decision** |
| Screens | Ticket type list → 6 steps | Ticket type → **Version list** → 7 steps (step 1: Ticket sources) |

---

## 1. Terms

| Term | Definition |
|---|---|
| **Ticket Type** | A type of ticket, for example "Annual leave". Has several versions |
| **Config Version** | One configuration of a Ticket Type. Status: Draft, Running, Old, Archived |
| **Ticket** | One real run, pinned to one Config Version |
| **Actor** | A handling party in the model, mapped to a **role**, not to a specific person. 4 kinds: User, Agent, Rule, System |
| **Task** | A piece of work that an Actor must do in the ticket |
| **Shared form** | The file that all parties work on. Each field has view/edit permission by task |
| **Private information** | Data a person enters to support their own decision. Others cannot see it |
| **Context** | The JSON document of the ticket: shared form, system data, result of each task, times. Has a history over time |
| **Artifact** | The shared form in its final state, agreed by the parties, with a hash |
| **Task Flow** | Configuration by work: nodes are tasks, edges are decisions that move to the next task |
| **Actor Graph** | Configuration by handling party: nodes are actors, the incoming edge decides the task, the exit logic decides the next move |
| **Constraint** | A constraint clause of the form `X >= y` |
| **Expression** | A combination of several constraints using `and`, `or`, `not` and functions |
| **Decision** | A rule "if condition then result" (`when … then …`), or `switch` |
| **Input API** | An API that only **reads** data from another system into the context |
| **Action API** | An API that **writes** and changes the state of another system. Idempotency and fault tolerance are required. **Always has one owner** |
| **Action API owner** | The role, specific person, or System that owns an Action API. Only the owning actor can attach and call it; calls run with the owner’s identity |
| **MCP tool / MCP resource** | Tools (write or compute) and resources (read) following the MCP standard, used by Agent and System |
| **Tag, Subscription, Channel, Sensor, Hook** | Same as v2 |
| **Step counter** | The ticket’s counter, increased by 1 on every move between tasks or actors. A logical clock that marks the context history |
| **Lambda Expression Rule** | A Rule Actor configured as an expression tree, no code needed |
| **Method Rule** | A Rule Actor written in C#, running in a sandbox |
| **Return type** | The type of the value a Rule Actor returns: `void`, `bool`, `enum`, `string`, `int`, `decimal`, `struct`. Used for branching |
| **Task fields** | Data the handler enters for their own task only (different from the shared form), sent with the Submit button |
| **Edge** | Connects two nodes, with a name, direction and condition. Actor Graph allows two-way edges |
| **Work form** | The handler’s own form in a task (previously called task fields). Built in a drawer like the Shared form |
| **Notification template** | The final send configuration: sender, content with parameters, channel, recipients, attachments |
| **File reference** | A value in the context that points to a file (image, video, audio, document) in the file store |
| **Private context (private store)** | One actor’s own store of data and documents in the ticket |
| **Alias** | A short, unique name of a node (`manager_review`), used for branching and in code |
| **Decision function** | C# code `Route(RouteInput)` that returns the alias of the next node |
| **Hook on submit / Action button** | Two ways to use an Action API in a task: called automatically on Submit, or the user presses a separate button with a confirmation |

---

## 2. Design principles

| # | Principle |
|---|---|
| P1 | **The system coordinates; it does not own data.** Data from other systems is read into the context only when the ticket needs it. If it is stored, it must be encrypted |
| P2 | **The configuration describes the model, not people.** The config only has actors by role. Specific people are determined when the ticket runs |
| P3 | **One source of truth per ticket:** the Context. Every task reads and writes through the context. **Nothing is overwritten**: each write adds a history row by step counter; actors read the latest value |
| P4 | **The result is the agreed Shared form.** When the ticket ends, the shared form is locked as an artifact |
| P5 | **No infinite loops.** Task Flow is a DAG with limited rework. Actor Graph may have loops but requires a continue condition and a step limit |
| P6 | **The description language is deterministic.** The same context gives the same decision. Expressions and Rules (including C# Methods) have no side effects |
| P7 | **The AI Agent never decides for people** in tasks that need human approval (kept from v1) |
| P8 | **Private information belongs to the person who entered it.** Nobody else can read it, including administrators |
| P9 | **Every external effect has an owner.** An Action API always belongs to a role, a person, or System; it is clear who is responsible for each write |

---

## 3. Screen hierarchy

```mermaid
flowchart LR
    A["L0 · Ticket type list"] --> B["L1 · Version list<br/>of one ticket type"]
    B -->|"Draft version: Edit"| C["L2 · 7-step configuration"]
    B -->|"Other versions: View"| D["L2 · Read-only view"]
    B -->|"Create a draft from this version"| C
    C --> S0["1 · Ticket sources<br/>and creation constraints"]
    S0 --> S1["2 · Actor"]
    S1 --> S2["3 · Basic information,<br/>Read API and Shared form"]
    S2 --> S3["4 · Notifications, channels,<br/>sensor, subscription"]
    S3 --> S4["5 · Processing flow"]
    S4 --> S5["6 · Simulation"]
    S5 --> S6["7 · Review and publish"]
    E["Connection management<br/>Input API · Action API · MCP"] -.-> S0
    E -.-> S2
    E -.-> S4
```

### 3.1 L1 — Version list

| Status | Meaning | Actions |
|---|---|---|
| **Draft** | Being edited, not used for real tickets | Edit, Simulate, Publish, Delete |
| **Running** | New tickets use this version | View, Create a draft from this version, Stop |
| **Old** | Replaced by a newer version; tickets already running on it continue | View, Create a draft from this version |
| **Archived** | No tickets run on it anymore | View |

**Rules:**
- Each ticket type has at most **one Draft version** and **one Running version** per legal entity.
- Versions other than Draft are **read-only**. To edit, press "Create a draft from this version".
- The screen shows: version number, status, effective date, editor, publisher, number of running tickets, change summary.

---

## 4. Context

### 4.1 Structure

The Context is the shared data set of one ticket. Every actor reads and writes through the context. The Context is **not an ordinary dictionary**: when an actor writes a key, the old value is **not overwritten** but kept in that key’s history, marked with the **step counter** (section 4.4). Actors only see the **latest value** of each key, as in the example below.

**Actor’s view (latest values):**

```json
{
  "meta":    { "ticketId": "LEAVE-2026-000123", "type": "LEAVE_ANNUAL", "configVersion": "3.0.0", "rev": 7, "step": 9,
               "start": { "source": "api:pm-system", "initiator": "app_pm", "requester": "u_102",
                          "at": "2026-11-20T08:05:00+07:00",
                          "checks": { "passed": 7, "warned": 0, "exception": false }, "tags": [] } },
  "input":   { "leave_type": "annual", "period": { "start": "2026-11-26", "end": "2026-11-28" },
               "external_ref": "PM-7781" },
  "time":    { "createdAt": "2026-11-20T08:05:00+07:00", "now": "2026-11-21T10:00:00+07:00",
               "deadline": "2026-11-26T00:00:00+07:00" },
  "actors":  { "requester": { "id": "u_102", "name": "Nguyễn Văn An", "role": "employee" },
               "approver_l1": { "id": "u_045", "name": "Trần Thị Bình", "role": "line_manager" } },
  "form":    { "leave_type": "annual", "start": "2026-11-26", "end": "2026-11-28",
               "days": 3, "reason": "Family matters", "handover_to": "u_118" },
  "system":  { "leave_balance": 9, "team_absent_same_day": 1 },
  "tasks":   { "t_manager_review": { "status": "done", "decision": "approve", "by": "u_045",
                                     "at": "2026-11-20T16:40:00+07:00", "note": "OK" } },
  "agent":   { "a_risk_check": { "risk": "low", "reasons": ["No conflict with the project schedule"] } },
  "rules":   { "balance_rule": { "result": "Valid" } },
  "files":   { "form.handover_doc": { "$file": "f_7c21", "kind": "doc", "name": "handover-minutes.pdf" } },
  "private": { "approver_l1": "enc:v1:…" }
}
```

| Branch | Written by | Read by |
|---|---|---|
| `meta`, `time` | System | Every actor of the ticket |
| `input` | Creation source (API, Webhook, on behalf), once at creation; not edited afterwards | Every actor; the shared form reads it through `{{context.input.x}}` |
| `actors` | System, when roles are resolved to people | Every actor |
| `form` | Actor with edit permission on the field in the current task | According to each field’s view permission |
| `system` | Input API | As declared by the Input API |
| `tasks` | Engine, when a task ends | Every actor (sensitive fields are masked) |
| `agent` | Agent Actor | Actors designated to view it |
| `rules` | Engine, writes the value returned by the Rule Actor | Every actor; used for branching |
| `files` | Combined view of file references; the files are in the file store (section 4.5) | According to the permission of the key holding the file |
| `private` | Owner: upload, Input API, manual entry (section 4.2) | **Only the owner**, plus an Agent working on behalf of that same person |

### 4.2 Actor’s private context

> Updated 3.4: replaces "private information". Each actor has a **private context** (private store) in the ticket.

| Item | Rule |
|---|---|
| What it is | The working data store of **a single actor**: notes, calculated values, documents, images, audio… for that actor’s own work |
| Structure | Same as the shared context: key → value, **with history by step** (section 4.4). A value can be JSON or a **file reference** (section 4.5) |
| Entering data | **Upload** on the ticket running screen; **Input APIs** granted to the actor (for example the manager’s project calendar); manual notes |
| Who can read | Only the owner. An Agent can read it only when running **on behalf of that person** and with that person’s permission. Rules, branching expressions and notification templates do **not** read it |
| Moving to the shared context | Only when the owner presses **"Share to ticket"** on an item: the system copies it to a shared key (for example `form.attachments`), recording who shared it and at which step. Never automatic |
| Encryption | One data key (DEK) per ticket; each person’s private part is encrypted with a subkey, wrapped with that person’s key (KEK). Administrators cannot decrypt it |
| Limits | Configured per actor: allowed file types, maximum size per file and in total, retention after the ticket ends |
| Audit trail | Only records "actor X updated the private store at T, key K", never the content |
| Open question | When someone leaves, what happens to their private store: delete it, or pass it to the successor? |

```text
private.approver_l1 = {
  "note.handover_talk": { 3: ("approver_l1", "T2", "Talked to An in person about the handover") },
  "file.project_plan":  { 3: ("approver_l1", "T2", file_ref("doc", "ke-hoach-du-an.pdf")) },
  "import.deadlines":   { 3: ("approver_l1", "T2", { "source": "input-api:project_deadlines", "items": 4 }) }
}
```

### 4.3 Artifact

When the ticket reaches End, `form` is locked and exported as an artifact containing:
- The frozen JSON of the shared form.
- A readable PDF.
- A SHA-256 hash.
- The confirmations of each party: who, what decision, when.

The artifact is what gets reconciled and audited. The full context is kept under the retention policy.

### 4.4 Internal storage: history by step counter

The **step counter** is the ticket’s counter. It starts at 0 on creation and **increases by 1 on every move**: from one task to another (Task Flow), from one actor to another (Actor Graph), or when a task is reopened (Rework). Two parallel branches also get two different steps, because the counter follows the actual order of moves. The step counter acts as the ticket’s logical clock. The current value can be read through `ctx.step`.

Each key in the context is stored internally as an **update log**:

- **Key** of the log: the step counter at write time.
- **Value** of the log: the tuple `(actor_id, task_id, value)`. `task_id` exists only when the configuration is a Task Flow; with an Actor Graph it is `null` or the id of the incoming edge.

```text
"form.days": {
    1: ("requester",   "T1",  3),
    4: ("approver_l1", "T2",  2),      # manager changes the number of days
},
"rules.balance_rule.result": {
    2: ("balance_rule", "R1", "Valid"),
    6: ("balance_rule", "R1", "Valid")   # runs again after the requester resubmits
},
"tasks.T2.decision": {
    4: ("approver_l1", "T2", "approve")
}
```

| Operation | Meaning |
|---|---|
| `get(key)` | The value at the highest step. The only operation actors, forms and expressions use by default |
| `history(key)` | The whole log of the key, in step order |
| `at(key, step)` | The value at a step (the value at the highest step ≤ that step) |
| `put(key, value)` | Adds a row to the log at the current step. There is no edit or delete operation |

**Rules:**
- Within one step, if the same actor writes a key several times, the last write of that step is kept.
- Two parallel branches **cannot write the same key** (check C19 at publishing).
- The branch `private` is not in this store; it is still encrypted separately per person (section 4.2).
- A form version (section 9.7) is a snapshot of the keys `form.*` at the step where the user pressed Save.
- A Method Rule can read `history` and `at` to calculate from history (for example, how many times the manager has requested more information).

### 4.5 File data in the context

Shared and private contexts can contain **files**. Files are not inside the context JSON; the context only holds a **file reference**. Files are kept in the file store, encrypted, and scanned for viruses on receipt.

| Type | Formats | Example use |
|---|---|---|
| `image` | png, jpg, webp, heic | Photo of a medical certificate, site photo |
| `video` | mp4, mov | Handover instruction video |
| `audio` | mp3, m4a, wav | Recorded explanation |
| `doc` | pdf, docx, xlsx, pptx | Handover minutes, project plan |

**File reference:**

```json
"form.handover_doc": {
  "$file": "f_7c21",
  "kind": "doc",
  "name": "handover-minutes.pdf",
  "mime": "application/pdf",
  "size": 482113,
  "sha256": "9b1e…",
  "uploadedBy": "requester",
  "step": 1,
  "scan": "clean"
}
```

| Rule | Description |
|---|---|
| History | Replacing a file adds a new row by step (section 4.4); the old version can still be viewed |
| Permission | Follows the key holding the reference: shared form fields by field permission; private context only for the owner |
| Where used | Shown on forms; attached to notification templates (section 11.3); passed to Action APIs (as an expiring download link) |
| Not used | Rules and expressions can only read file **attributes** (`kind`, `size`, `name`), not the content |
| Artifact | When the ticket ends, files referenced from `form` are locked with the artifact, with hashes |

---

## 5. Flow description language

Goal: describe real workflows with one shared set of concepts, **deterministic** like a query language. HR sees a fill-in interface; the engine stores expressions.

| Concept | Description | Example |
|---|---|---|
| **Time** | Durations and time constraints of events, tasks and tickets | `task.duration <= 24h (working)`, `form.start >= time.created + 3d` |
| **Stakeholder** | Participants: User by role, System, AI Agent, Rule | `actor approver_l1: role line_manager of requester` |
| **Constraint** | A single clause: `<operand> <comparison> <operand>` | `system.leave_balance >= form.days` |
| **Expression** | A combination of constraints using `and`, `or`, `not`, parentheses and functions | `form.days > 5 and not actors.requester.is_manager` |
| **Decision** | Maps conditions to results: `when … then …`, or `switch` | see below |

**Comparisons:** `= != > >= < <= in not_in contains exists between matches`

**Functions** (pure, no side effects): `count`, `sum`, `min`, `max`, `len`, `now`, `working_days(a, b)`, `role_of(user)`, `manager_of(user)`, `has_tag`

**Variables:** `ctx.form.*`, `ctx.system.*`, `ctx.tasks.<id>.*`, `ctx.agent.<id>.*`, `ctx.time.*`, `{{role.Name}}` (name of the person holding the role in this ticket)

```text
decision route_after_manager:
  when tasks.t_manager_review.decision = "reject"                  then end_rejected
  when tasks.t_manager_review.decision = "approve" and form.days > 5 then t_head_review
  when tasks.t_manager_review.decision = "approve"                 then s_apply_leave
  else                                                                  t_manager_review   # cannot happen, report a configuration error

switch form.leave_type:
  case "maternity"  -> t_hr_review
  case "unpaid"     -> t_hr_review if form.days > 14 else s_apply_leave
  default           -> s_apply_leave
```

**Language rules:**
- Every Decision must have a branch `else` or `default`.
- Data types are checked when the configuration is saved. For example, a date cannot be compared with a number.
- Expressions cannot read `ctx.private`.

---

## 6. Two types of flow configuration

### 6.1 Task Flow

| Component | Description |
|---|---|
| **Task Node** | One piece of work. Contains: the actor; form fields that are editable and required; context keys the task writes; allowed decisions; SLA; hooks |
| **Task Edge** | A directed edge tied to a **decision** of the source task, with an optional condition. Leads to the next task |
| **Task Graph** | A DAG. Has Start, End, and parallel branches (one task has several edges leaving at the same time, converging at a task that waits for all) |
| **Choosing the next task** | By the task’s decision source: Rule result, task field, user’s choice, or shared form/context (section 6.6). If nothing matches, the **Other** branch is taken |

**Display when handling a real ticket:**
- The handling screen is a **stepper** in the **topological order** of the DAG. Each step is a task with its handler.
- Above it is a **compact navigation row of the DAG**, so users can jump to any task, including those in parallel branches.
- Every participant can see the steps and results, subject to the view permission of each field.
- Steps in a branch that was **not chosen** are dimmed and marked "Skipped".

```mermaid
flowchart LR
    S(("Start<br/>Employee")) --> T1["T1 · Employee fills in the request"]
    T1 --> R1["R1 · Rule balance_rule<br/>returns an enum"]
    R1 -->|"Valid"| T2["T2 · Manager approves"]
    R1 -->|"Other"| E0(("End · Auto rejected"))
    T2 -->|"Approve, days > 5"| T3["T3 · Department lead approves"]
    T2 -->|"Approve"| SY["SY · System: deduct leave"]
    T2 -->|"Reject"| E1(("End · Rejected"))
    T3 -->|"Approve"| SY
    T3 -->|"Reject"| E1
    SY --> E2(("End · Completed"))
```

### 6.2 Actor Graph

| Component | Description |
|---|---|
| **Node** | An **actor**: User (by role or a specific person), Agent, Rule, System. No condition nodes |
| **Incoming edge** | Each edge into an actor defines the **task that actor does** when reached through that edge. An actor can have several incoming edges, meaning several different tasks |
| **Two-way edge** | Allowed in Actor Graph, for example Manager ⇄ Employee (request more information, resubmit). Each direction has its own name and condition |
| **Exit logic** | Each actor has a **router** based on a Rule result, task field, shared form or context (section 6.6) |
| **Continue condition** | An expression on the context, checked **before every move**. If false, the flow goes to the designated stop node (End) |
| **Step limit** | The maximum number of steps of a ticket. When reached, the flow goes to End "Limit exceeded" |

```mermaid
flowchart LR
    S(("Start")) -->|"e1 · create request"| EMP["Employee<br/>User · employee"]
    EMP -->|"e2 · submit request"| RULE["balance_rule<br/>Rule · enum"]
    RULE -->|"e3 · Valid"| MGR["Manager<br/>User · line_manager"]
    RULE -->|"Other"| END0(("End · Auto rejected"))
    MGR <-->|"e4 · request more information / resubmit"| EMP
    MGR -->|"e5 · days > 5"| HEAD["Department lead<br/>User · head_of_unit"]
    MGR -->|"e6 · approve"| SYS["system<br/>System"]
    MGR -->|"e7 · reject"| END1(("End · Rejected"))
    HEAD -->|"e8 · approve"| SYS
    HEAD -->|"e9 · reject"| END1
    SYS --> END2(("End · Completed"))
```

Continue condition of the example: `count(history("tasks.MGR.decision"), "need_info") < 3 and ctx.step < 30`. If false, go to End "Closed, too many requests for information".

**Runtime display:** an Actor Graph can have loops, so the ticket running screen shows a **timeline by step counter** (each step is one handling turn) instead of topological order.

### 6.3 When to use which type

| Criterion | Task Flow | Actor Graph |
|---|---|---|
| The configurator thinks in terms of | **Work**: what comes first, what comes next | **Participants**: who passes to whom |
| Good for | Multi-step processes where one person does several tasks (onboarding, contracts) | Multi-level approvals with few tasks per person (leave, overtime) |
| Branching conditions live in | Edges (decision + condition) | The actor’s router (`when`/`switch`) |
| Loops | No (DAG); redo work with Rework | Yes, continue condition and step limit required |
| Runtime display | Stepper in topological order | Timeline by step counter |

**Proposal (updated 3.2):** the engine runs **one state machine model with a step counter**. Task Flow is the special case without cycles and runs as is. Actor Graph runs directly on the state machine, with a continue condition and a step limit. Both types share the context, the checker and the simulation screen.

**Rule (updated 3.5): each ticket type uses only one graph type.**
- The first time you open the Processing flow step, a **type selection box** appears: Task Flow or Actor Graph, with a description and when to use it. You cannot draw until you choose.
- After you choose, the top bar only shows the chosen type and a **Change graph type** button. Changing the type needs confirmation and **deletes the current graph** (nodes, edges, branching, notifications attached to nodes); the actors’ work forms are kept. Only possible while the version is a Draft.
- The graph type is stored with the configuration version; simulation and tickets run on that type.

### 6.4 Loops: DAG in Task Flow, limited loops in Actor Graph

| Type | Loop rule |
|---|---|
| **Task Flow** | Must be a DAG. Returning for rework uses the **Rework action**: reopen a finished task, at most N times, creating a new revision. Cycles are checked with a topological sort when saving |
| **Actor Graph** | Two-way edges and cycles are allowed. A **continue condition** and a **step limit** are required. Every cycle must have at least one edge leaving the loop towards End. Without these two conditions it cannot be saved |

Both approaches satisfy principle P5: no infinite loops.

### 6.5 Edges

| Property | Description |
|---|---|
| Id | Generated (`e4`) |
| **Name** | Entered by the configurator when connecting two nodes, for example "request more information". The name appears on the canvas, in the log and on the ticket running screen |
| From, To | Source node and target node |
| **Direction** | One-way. Actor Graph also allows **two-way**: stored as two linked edges, each direction with its own name and condition |
| Condition | A value mapped from a Rule result, a task field value, or an expression on the context (section 6.6) |
| Priority | Evaluation order when several edges match |
| Hook | Notification when the edge is taken |

**Canvas actions:**
- Drag from a node’s output port to the target node, or turn on "Connect edge" mode and click the two nodes in turn. A small box appears to enter the name, direction and condition.
- **Click an edge** to open its details in the properties column: from which node to which node, name, direction, branching condition, priority, hooks.
- Below the canvas is an **edge list** (name, from, to, condition); click a row to select the edge on the canvas.

### 6.6 Branching

> Updated 3.3: the detailed configuration UI is in sections 12.4 (UI) and 12.5 (C# code).

Each node has a **decision source** and a **mapping table** from values to the next node.

| Decision source | Use when | Example |
|---|---|---|
| **Rule Actor result** | The node is a Rule | `balance_rule` returns `Valid` → Manager |
| **Task field** | A User or Agent enters a choice in the task | Buttons "Approve / Reject / Request more information" |
| **User picks the next actor** | Task field of type "Choose next actor" | "Forward to: Department lead or HR Lead" |
| **Shared form or context** | The user does not have to choose anything else | `form.days > 5` → Department lead |

**Mapping table by value type:**

| Type | How to map | Example |
|---|---|---|
| `bool` | True → node A; False → node B | `true` → Manager |
| `enum` | Each value (or group of values) → one node | `Valid` → Manager; `NeedsHrConfirm` → HR Lead |
| `int`, `decimal` | **Range** `[a, b)` or **value set** `{1, 2, 3}` → node. Ranges cannot overlap | `[0, 0.3)` → Manager; `[0.3, 0.7)` → Department lead; `[0.7, 1]` → HR Lead |
| `string` | Equals, in set, matches pattern → node | `in {"annual", "sick"}` → Manager |
| `struct` | Choose one field of the struct, then map by that field’s type | `result.risk` |
| `void` | A single outgoing edge | — |
| **Other** | Required. Every value that matches no row → one node, End by default | Other → End "Auto rejected" |

**Task Flow:** maps to a **task node** or **End**.
**Actor Graph:** maps to an **actor** or **End**. Before following the mapping, the engine checks the graph’s **continue condition** (section 6.2); each actor can also have its own condition. The Rule result is written to `rules.<id>.result` **by step counter**, so a Rule that runs several times in a loop keeps the result of each run.

---

## 7. Creation sources (Start) and End

### 7.1 Step 1 — Ticket sources

The first configuration step. It answers: **which person or system can create the ticket**, **in whose name**, **what the input data is**, and **under which conditions**. The Start node in the Processing flow step only displays the sources defined here and is not configured again.

#### 7.1.1 Source types

| Source | Phase | When used | Main configuration |
|---|---|---|---|
| **Employee creates their own** | First release | Created on Web, Mobile, Teams | Roles allowed to create, scope, channels. Teams: AI splits the message into a draft form, the user confirms |
| **Employee creates on behalf** | First release | HR Ops or a manager creates it for someone else | Roles allowed to create on behalf and their scope (`hr_ops`: whole company; `line_manager`: employees they manage); reason required; the requester confirms before it goes to approval (cancelled after 2 working days) |
| **API** | First release | An external system creates the ticket and gets the result immediately | Calling application, endpoint, token and scope, allowed IPs, rate limit, `Idempotency-Key`; create immediately or create a draft awaiting requester confirmation; returns 201 or 422 |
| **Webhook** | First release | An external system reports an event | Receiving URL, event type, filter condition; HMAC SHA-256 signature, replay protection (at most 5 minutes of skew), deduplication by `eventId`; returns 202, then creates asynchronously |
| Schedule | Later phase | Periodic, bulk creation | Schedule, target set |
| Internal event | Later phase | When a tag appears, for example `employee.onboarded` | Tag, filter condition |
| Parent ticket | Later phase | Created by a task of another ticket | Parent ticket type, data passed down |

#### 7.1.2 Three questions every source must answer

| Question | How to configure |
|---|---|
| In whose name (requester)? | Employee creates their own: the creator. On behalf: the selected person. API, Webhook: a lookup expression on the input data, for example `lookup_employee($.employeeId)`. If not found: the API returns 422, the Webhook drops the event and notifies HR Ops |
| What is the input data? | Declare the input structure (field, type, required) and the target in `ctx.input`. The shared form is pre-filled through `{{context.input.x}}`, so sources do not depend on the form |
| Where is the origin recorded? | `ctx.meta.start`: source, initiating person or system (`initiator`), requester, time, check results, tags |

The source configuration drawer has 4 tabs: **General**, **Authentication**, **Input data**, **Source constraints**.

#### 7.1.3 Ticket creation constraints

Two levels: **shared constraints** apply to every source, **source constraints** apply to one source.

| Group | Example |
|---|---|
| Technical (API, Webhook) | Rate limit, allowed IPs, valid signature |
| Ai | `requester.employment_status in ["official", "probation"]` |
| When | `input.period.start > period_lock_date(time.now)` (attendance period not closed) |
| Limits | `count_open(requester, "LEAVE_ANNUAL") < 3 and not overlaps(input.period, requester.open_leaves)` |
| Data | `source.leave_balance.remaining >= 1 or input.leave_type = "unpaid"` |
| Source-specific | On behalf: `initiator.id != requester.id`; API: the reference ID has no ticket yet |

Each constraint consists of an **expression**, a **violation message** and an **action**:

| Action | Meaning |
|---|---|
| **Block** | Not created. The user sees the message; the API returns 422 with code `START_CONSTRAINT`; the Webhook writes a log entry |
| **Warn, still create** | Creates the ticket and shows a warning to the creator and the approver |
| **Create, exception approval** | Creates the ticket and adds the tag `start.exception`. A Rule in the Processing flow reads the tag to route to another approval branch (for example, employees on probation go to the department lead) |

Check order: Technical → Who → When → Limits → Data → Source constraints. Stops at the first **Block** constraint. Results are saved in `ctx.meta.start.checks`.

#### 7.1.4 Test creation

The "Test creation" box on the screen: choose a source, a sample requester and sample data; see which constraints pass or fail, the final result, and `ctx.meta.start`, `ctx.input` that will be written. Simulation (step 6) also lets you choose the creation source.

### 7.2 End

Each End is an **end state** with a name and a result:

| End | Result | Default effect |
|---|---|---|
| Completed / Approved | `completed` | Lock the form as an artifact, publish tags |
| Rejected | `rejected` | Release held resources |
| Cancelled | `cancelled` | Call the reversing Action API if there is one |
| Expired | `expired` | Same as Cancelled |
| Error | `failed` | Notify HR Ops, keep the context for manual handling |

A graph can have several Ends with the same result, to keep the drawing tidy.

---

## 8. Actors (Step 2)

### 8.1 Four kinds of actor

| Kind | What it is | Example |
|---|---|---|
| **User Actor** | A handling position tied to **a role** or **a specific person**. There can be several actors with the same role but different names and ids. Can attach Action APIs owned by that role or person | `approver_l1` (role line_manager), `hr_lead` (specific person: Phạm Thu Hà) |
| **Agent Actor** | An AI Agent with its own instructions and tools | `risk_checker` |
| **Rule Actor** | A deterministic function, no person needed: **Lambda Expression** (expression tree) or **Method** (C#). Has a return type for branching (section 8.3) | `balance_rule` |
| **System Actor** | **Default role `system`**, always present in every configuration, cannot be deleted. Owns the system’s set of Action APIs and runs with the system service account | `system` |

### 8.2 Detailed configuration drawer

**User Actor**

| Group | Fields |
|---|---|
| Task fields, branching | Configured per task in the Processing flow step (section 8.4) |
| Identity | Display name, id (`approver_l1`), description |
| The actor is | **A role** (the person is determined when the ticket runs) or **a specific person** (for example HR Lead Phạm Thu Hà) |
| Resolving the person | Role; relation to another person in the ticket (manager of `requester`); scope (legal entity, unit); who to use when nobody is found. For a specific person: choose the person and a backup |
| **Action API** | The list of Action APIs owned by the role (and by the person, if the actor is a specific person); choose which ones this ticket type uses. Changing the role changes the list (A7). When they are called is chosen in the Processing flow step |
| Delegation | Whether delegation is allowed; maximum duration |
| Work channels | Web, Teams, email; whether quick approval in Teams is allowed |
| Input data sources | File upload (types, maximum size); Input APIs tied to the role; **API token for external systems** to send data into the ticket on behalf of this actor |
| **Private store (private context)** | On/off; allowed file types (images, video, audio, documents); maximum size per file and in total; **Input APIs that can fill the private store**; allow "Share to ticket"; retention after the end |
| Display variables | Attributes exposed to the form: `{{approver_l1.Name}}`, `{{approver_l1.Title}}` |

**Agent Actor**

| Group | Fields |
|---|---|
| Role | Name, description, model, prompt version |
| Instruction | System prompt; input and output examples |
| Tools | MCP tools, MCP resources and Input APIs it can use; deny list |
| Data | Context branches it can read; whether it can read `private` of the person the agent runs on behalf of |
| Result | JSON schema written to `ctx.agent.<id>` |
| Permission | `ADVISORY` (suggestions only) or `ROUTE` (can choose an edge, but not in approval tasks) |
| Operation | Timeout, retries, what to do on error; cost limit per run |
| Task fields | Fields filled from the agent’s result (section 8.4) |
| Action API | Hook type only, from the subject the agent runs on behalf of (section 10.6) |
| Runs on behalf of | System or a User Actor; decides the identity used to call Action APIs |

**Rule Actor**: see section 8.3.

**System Actor (default role)**

| Group | Fields |
|---|---|
| Identity | Id `system`, role `system`; read-only, cannot be deleted |
| Action API | The list of Action APIs owned by System (for example `create_leave`, `cancel_leave`, `post_timesheet`); choose which ones this ticket type uses; map context to parameters |
| Runtime identity | System service account |
| Reversal | System Action API used when the ticket is cancelled |
| Input API | The system’s read sources |

### 8.3 Rule Actor

A Rule Actor is a **function**: it reads the context (latest values, and history if needed), has **no input of its own**, has **no side effects**, and **returns one value**. The engine writes the returned value to `rules.<id>.result` at the current step. The return type decides how branching works in the Processing flow step (section 6.6).

#### 8.3.1 Two kinds of Rule Actor

| Kind | Use when | Configured with |
|---|---|---|
| **Lambda Expression** | The logic is one expression: comparison, combined conditions, simple calculation, choosing a value by case | An **expression tree** UI, no code needed |
| **Method** | You need to iterate over data, create intermediate variables, loop, call complex functions or read context history | **C#** written in the editor, running in a sandbox (ADR-02) |

#### 8.3.2 Return type

Chosen **before** writing the logic. The editor changes with the return type.

| Type | Extra declaration | Used for branching |
|---|---|---|
| `void` | — | No branching; only one outgoing edge. Used when the Rule only checks and reports errors |
| `bool` | — | True / False |
| `enum` | Enum name and value list, for example `BalanceResult { Valid, InsufficientBalance, NeedsHrConfirm }` | Each value → one node |
| `string` | Maximum length (optional) | Equals, in set, matches pattern |
| `int` | Valid range (optional) | Range, value set |
| `decimal` | Number of decimal places | Range |
| `struct` | List of fields, each with one of the types above, for example `{ risk: decimal, level: enum, reason: string }` | Choose one field to branch on; the other fields are saved to the context for later tasks |

#### 8.3.3 Lambda Expression: expression tree UI

Drawer layout (wider than a normal drawer, about 720 px):

```text
┌ Rule Actor: balance_rule ─────────────────────────────────────────────┐
│ Kind:  [Lambda Expression] [Method C#]                                │
│ Return type: [enum ▾]  BalanceResult { Valid, InsufficientBalance, NeedsHrConfirm } │
├───────────────────────────────────────────────────────────────────────┤
│ Cases (checked from top to bottom, first match wins)                  │
│ 1 ┌ ALL true ────────────────────────────────────────┐ → [Valid ▾]    │
│   │ [ctx.system.leave_balance] [≥] [ctx.form.days]   │                │
│   │ [ctx.form.days]            [≤] [10]              │                │
│   │ + Condition   + Group                            │                │
│   └──────────────────────────────────────────────────┘                │
│ 2 ┌ ANY true ────────────────────────────────────────┐ → [NeedsHrConfirm]│
│   │ [ctx.form.days] [>] [10]                         │                │
│   │ [ctx.form.leave_type] [=] ["unpaid"]             │                │
│   └──────────────────────────────────────────────────┘                │
│ Default                                              → [InsufficientBalance ▾]  │
├───────────────────────────────────────────────────────────────────────┤
│ View as text:                                                         │
│ ctx => (bal >= days && days <= 10) ? Valid                            │
│      : (days > 10 || type == "unpaid") ? NeedsHrConfirm : InsufficientBalance     │
├───────────────────────────────────────────────────────────────────────┤
│ Test run: sample context [Case 1 ▾]  → Result: Valid ✓ (expected Valid) │
└───────────────────────────────────────────────────────────────────────┘
```

**Editor by return type:**

| Return type | Editor |
|---|---|
| `bool` | **One condition tree**. The root is a Group (All true / Any true / Not), containing comparisons or subgroups |
| `enum` | An ordered **list of cases**. Each case is a condition tree → one enum value. The last row, **Default**, is required |
| `int`, `decimal` | **Calculation tree**: operands (context fields, constants, functions) joined by operators. A list of cases can be added to return different values by condition |
| `string` | A string template with variables, or a list of cases → string |
| `struct` | Each field of the struct has its own editor by field type |
| `void` | One condition tree "must be true"; if false, the Rule reports an error with the configured message |

**Node types in the tree:**

| Node | Meaning | UI |
|---|---|---|
| **Logic group** | `AndAlso`, `OrElse`, `Not` | A frame with the title "All true / Any true / Not", containing child nodes; change the type from a menu |
| **Comparison** (BinaryExpression) | Left side, operator, right side | 3 boxes: choose a field, choose an operator (`= ≠ > ≥ < ≤ in ∉ within range contains matches pattern`), enter the right side |
| **Arithmetic** | `+ − × ÷ %`, `min`, `max`, `round` | Nested blocks with visible parentheses |
| **Function** | `working_days`, `count`, `sum`, `len`, `now`, `has_tag`, `history_count` | Choose a function, fill in the parameters |
| **Operand** | Context field, constant, `ctx.step` | A tree-style field picker (`form`, `system`, `tasks`, `rules`…), or a box to enter a constant |
| **Condition** | `if … then … else` | Used in calculation trees |

**The right side of a comparison** can be 1 of 3: a **fixed value**, **another field**, or an **expression**. The fixed value input changes with the type of the left side:

| Left side type | Value input |
|---|---|
| `bool` | True / False switch |
| Number | Number box, with a unit if the field has one |
| Date | Pick a date dd/mm/yyyy, or a relative point (`today + 3 days`) |
| Enum or choice field | Dropdown of valid values |
| String | Text box; with "in" it is a list of values |

**Editing support:** drag and drop to reorder cases and nodes; type checks as you choose (for example, a date cannot be compared with a number); read-only lambda text view; a **test case table** (sample context → expected result) that runs in the drawer.

**Stored as JSON (expression tree):**

```json
{
  "kind": "lambda",
  "returns": { "type": "enum", "name": "BalanceResult", "values": ["Valid", "InsufficientBalance", "NeedsHrConfirm"] },
  "cases": [
    { "when": { "op": "and", "args": [
        { "op": ">=", "left": { "field": "system.leave_balance" }, "right": { "field": "form.days" } },
        { "op": "<=", "left": { "field": "form.days" }, "right": { "const": 10 } } ] },
      "then": "Valid" },
    { "when": { "op": "or", "args": [
        { "op": ">", "left": { "field": "form.days" }, "right": { "const": 10 } },
        { "op": "=", "left": { "field": "form.leave_type" }, "right": { "const": "unpaid" } } ] },
      "then": "NeedsHrConfirm" }
  ],
  "default": "InsufficientBalance"
}
```

#### 8.3.4 Method Rule Actor (C#)

The code editor has highlighting, completion and immediate compile errors. The function signature is generated from the chosen return type; the configurator only writes the function body.

```csharp
// Generated from the return type: struct RiskResult { decimal Risk; RiskLevel Level; string Reason; }
public sealed class RiskScoreRule : IRule<RiskResult>
{
    public RiskResult Run(IRuleContext ctx)
    {
        var period   = ctx.Get<DateRange>("form.period");
        var absences = ctx.Get<List<Absence>>("system.team_absences");
        var needInfo = ctx.History<string>("tasks.MGR.decision").Count(x => x.Value == "need_info");

        decimal risk = 0m;
        foreach (var day in period.WorkingDays(ctx.Calendar))
        {
            var absentSameDay = absences.Count(a => a.Covers(day));
            if (absentSameDay >= 2) risk += 0.15m;
        }
        risk += needInfo * 0.1m;
        risk = Math.Min(risk, 1m);

        var level = risk >= 0.7m ? RiskLevel.High : risk >= 0.3m ? RiskLevel.Medium : RiskLevel.Low;
        return new RiskResult(risk, level, $"{absences.Count} people absent at the same time; {needInfo} requests for more information");
    }
}
```

| Item | Rule |
|---|---|
| APIs allowed | `ctx.Get<T>(key)`, `ctx.History<T>(key)`, `ctx.At<T>(key, step)`, `ctx.Step`, `ctx.Now`, `ctx.Calendar`; LINQ; `System.Math`; basic data types; DSL functions (`WorkingDays`…) |
| Not allowed | Reading/writing files, network, reflection, threads, `DateTime.Now`, `Random`, static variables, calling Action APIs, reading `ctx.private` |
| Runtime limits | Time 200 ms, memory 32 MB, maximum number of statements; beyond that the Rule fails |
| When the Rule fails | Follow the "On error" branch as configured (default End "System error") and write a log entry |
| Testing | A test case table is required, at least 3 cases, run on save and on publish |
| Version | Code is stored with the configuration version; view differences between two versions |

#### 8.3.5 Configuring a Rule Actor in the drawer

| Group | Fields |
|---|---|
| Identity | Name, id, description |
| Kind | Lambda Expression or Method (C#) |
| Return type | Type, enum or struct declaration |
| Logic | Expression tree or C# code |
| Result | Written to `rules.<id>.result` by step (fixed, cannot be changed) |
| On error | The node to go to when the Rule fails or times out |
| Testing | Case table: sample context → expected result; Test run button |

### 8.4 Work form (task fields) and branching for User Actors and Agent Actors

> Updated 3.3: "task fields" are now called the **Work form**, configured in the Work form tab (section 12.3); branching is configured in the Branching tab (sections 12.4, 12.5).


**Task fields** are data the handler enters **for their own task only** (unlike the shared form used by every party). The configurator chooses which fields appear in which task.

| Field type | Example |
|---|---|
| Text, paragraph | Approver’s note |
| Number, date | Number of approved days |
| Radio, dropdown, multi-select | Priority |
| **Confirmation checkbox** | "I confirm that the handover is complete" |
| **Button group** | "Approve / Reject / Request more information". Pressing a button selects the value and submits |
| **Choose next actor** | "Forward to: Department lead / HR Lead". The list comes from the node’s outgoing edges |
| File | Handover minutes |

**The Submit button on the ticket running screen.** On Submit, in this order:
1. Check required fields and constraints.
2. Run the task’s **Hook Action APIs** (section 10.6). If a hook fails, block or continue the submission as configured.
3. Write the task fields to `tasks.<task_id>.<field>` and the edited shared form fields to `form.*`, at the current step.
4. Evaluate branching (section 6.6), check the continue condition (Actor Graph).
5. Increase the step counter and move to the next node.

**Agent Actors** use the same mechanism: the agent’s task fields are filled from its result (output schema); the agent "submits" automatically when it finishes. An ADVISORY agent cannot be the decision source of an approval task (P7).

**Branching examples by business case:**

| Situation | Task field | Mapping |
|---|---|---|
| Manager approves | Button group `decision`: Approve, Reject, Request more information | `approve` → (by `form.days`) Department lead or System; `reject` → End Rejected; `need_info` → Employee |
| Manager picks the next approver | Choose next actor `next`: Department lead, HR Lead | Goes to the chosen actor |
| Handover recipient confirms | Checkbox `confirmed` | Ticked → continue; not ticked → End "Closed" |
| Nothing to enter | — | Branch on the shared form: `form.days > 5` → Department lead, Other → System |

### 8.5 ADR-02 · Method Rules run C# in a sandbox

| | |
|---|---|
| Context | Some rules need loops, intermediate variables and context history; an expression tree is not enough. Code written by administrators may be slow, non-deterministic, or access resources without permission |
| Decision | Written in C#; compiled on the server when saved (Roslyn); runs in a separate sandbox with a list of allowed APIs (8.3.4) and limits on time, memory and statements; reads the context only through `IRuleContext`; no side effects; test cases required |
| Consequences | Powerful enough for complex rules while keeping P6 (deterministic); needs sandbox infrastructure and code review at publishing |
| Rejected options | Free scripting (security risk); expression trees only (not enough for complex business rules) |

---

## 9. Shared form (Step 3)

> Updated 20/11/2026: the step order is Sources → Actors → Shared form, so that the form can set field permissions by actor and pre-fill from `ctx.input` of the creation source.

### 9.1 Screen layout

| Area | Content |
|---|---|
| Basic information | Name, code, ticket number pattern |
| Read data sources (Read API) | The list of sources that feed the form, placed **before** the form |
| Field type palette | Drag into a box, or click to add to the selected box |
| Shared form canvas | Boxes, each a 6-column grid; fields are 1/1, 1/2 or 1/3 wide. Drag to reorder fields and boxes. "View as" a task to check permissions. Undo (Ctrl+Z) |
| JSON | The form configuration as JSON, updated with each action |
| Configuration drawer | Opens when you click a field, "Configure box" or "Style form" |

### 9.2 Read data sources (Read API)

| Property | Description |
|---|---|
| Source code | For example `leave_balance`. The result is saved in `ctx.source.<code>` |
| Input API | Chosen from the API and MCP Connections screen |
| Parameters | Taken from the context, for example `employeeId={{context.actors.requester.id}}` |
| When called | **Once when the ticket is created** (snapshot, fixed) · **Each time the form opens** (always fresh, short cache) · **Each time the form is saved** |

A field can override the call timing of its source (section 9.4, Data tab).

### 9.3 Field types

| Group | Type | Notes |
|---|---|---|
| Layout | Box | Groups fields; collapsible; can **repeat** (several rows) |
| Display and data | Static text, Static image | Instructions, illustrations |
| | Variable `{{role.Name}}` | Actor attributes, filled when the ticket runs |
| | Variable `{{context.x}}` | Reads one value in the context, for example `{{context.form.days}}`, `{{context.agent.risk_checker.risk}}`. Cannot read `ctx.private` |
| | Read API data | Taken by path from the response, for example `$.remaining` |
| | Calculated field | An expression on `form`, `source`, `system`, `tasks` |
| Input | Text input, paragraph, number, date, date range | |
| Choice | Radio, checkbox, dropdown, multi-select, employee picker | |
| Media | Image, audio, video, PDF/DOCX, signature | Always scanned for viruses, real format checked |

Display and data fields only have the **Hidden** or **View** permission.

### 9.4 Field configuration drawer

Five tabs. The Constraints tab changes with the field type.

**General** (every type): field name, context key (`ctx.form.<key>`), icon before the field name, hint below the field, placeholder, width (1/1, 1/2, 1/3). Default image for Static image and Image upload.

**Constraints**

| Type | Configuration |
|---|---|
| Text input | Minimum and maximum length; regex pattern and error message; normalization (trim, uppercase) |
| Paragraph | Minimum and maximum length; number of visible lines |
| Number | Minimum, maximum, step, unit |
| Date, date range | Earliest N days after the creation date; maximum range; block days off by work calendar |
| Radio, dropdown | Option list (label, stored value, default); static or Read API option source; allow "Other" |
| Checkbox, multi-select | Same as above, plus minimum and maximum number of options |
| Employee picker | Scope (same unit, whole company); exclude the requester |
| Image | Maximum size, formats, number of files, minimum width |
| Audio | Size, formats, maximum duration, allow direct recording |
| Video | Size, formats, maximum duration |
| PDF, DOCX | Size, formats, number of files |
| Signature | Stamps the time and the signer’s name |

**Data**

| Field type | Configuration |
|---|---|
| Input field | Initial value: empty, from context, or from a Read API (with timing). The value is saved to `ctx.form.<key>` |
| Read API data | Source, path, timing: same as the source, **once when the ticket is created**, or **each time the form opens** |
| Calculated field | Expression; default calculation time: **on view**, **on ticket creation** or **each time the form is saved**; can be set separately by task (viewer) |
| Context variable, role variable | Expression, format, value when not available |

**Permissions**: a task × actor matrix with Hidden, View, Edit, Required. Two extra rows: followers, and the artifact after the end.

**Style**: CSS for the field. Works the same way for boxes and the whole form (section 9.6).

### 9.5 Form configuration as JSON

The form is saved as one JSON together with the ticket configuration version.

```json
{
  "schema": "hrm.form/1",
  "formId": "LEAVE_ANNUAL.form",
  "configVersion": "3.0.0",
  "style": "padding: 16px; gap: 16px",
  "sources": [
    { "id": "leave_balance", "api": "leave_balance",
      "params": "employeeId={{context.actors.requester.id}}", "fetch": "on_create" }
  ],
  "boxes": [
    { "id": "b_leave", "title": "Leave details", "icon": "cal", "style": "",
      "collapsible": false, "repeat": false,
      "fields": [
        { "id": "f_period", "type": "daterange", "label": "Leave dates", "key": "period",
          "icon": "cal", "width": "half", "help": "Request at least 3 days in advance",
          "constraints": { "minFromCreatedDays": 3, "maxSpanDays": 30, "excludeWeekends": true },
          "source": { "kind": "input", "prefill": "none" },
          "perm": { "T1": "Required", "T2": "Edit", "T3": "View", "WATCH": "View", "END": "View" } },
        { "id": "f_after", "type": "computed", "label": "Leave remaining after this request", "key": "remaining_after",
          "source": { "kind": "computed", "expr": "source.leave_balance.remaining - form.days",
                      "computeAt": "on_view", "byTask": { "T3": "on_create" } },
          "perm": { "T1": "View", "T2": "View", "T3": "View", "WATCH": "Hidden", "END": "View" } }
      ] }
  ]
}
```

Default images are kept in the file store; the JSON only holds the file ID.

### 9.6 Styles for forms, boxes and fields

- Only these properties are allowed: `color`, `background`, `background-color`, `border*`, `border-radius`, `padding`, `margin`, `gap`, `font-size`, `font-weight`, `font-style`, `text-align`, `line-height`.
- Values should use tokens (`var(--bg2)`). Not allowed: `url()`, `expression`, `javascript:`, `@import`, the characters `< > { } \`.
- Removed properties are reported in the drawer immediately ("Will be removed at publishing").

### 9.7 Form versions while a ticket runs (note for the Ticket management screen)

- Each time **anyone in the flow presses Save form**, the system creates a snapshot: v1, v2, …
- A snapshot contains: version number, who saved it, task, time, field values, calculated field values at save time, Read API values used.
- The button **"Form history"** opens the snapshot list; view one version or compare two (changed fields are highlighted).
- A snapshot only shows fields the viewer has permission to see in the current task. Private information is not included in snapshots.
- Snapshots cannot be edited or deleted. When the ticket ends, the last snapshot is the artifact.

### 9.8 ADR-01 · Generate form HTML on the server when saving and publishing

| | |
|---|---|
| Context | Forms are configured by administrators: names, hints, static text, CSS, images. The JSON may be edited outside the UI. Building the form directly from JSON in the browser risks XSS and CSS injection |
| Decision | When saving a draft and when publishing, the server: (1) validates the JSON against the schema `hrm.form/1`; (2) sanitizes every string (HTML escape), CSS by allowlist, expressions by the DSL grammar; (3) checks attached files (real format, viruses); (4) generates **static HTML** of the form and stores it with the version. The client only displays the generated HTML and attaches behavior with the system’s shared script |
| Consequences | Safe even when it is unknown whether the form was tampered with; the form displays quickly; every form change must go through saving or publishing; the HTML generator needs a test suite |
| Rejected options | Building the form from JSON on the client (XSS risk); allowing free CSS (content injection, broken layout) |

---

## 10. Integration: Input API, Action API, MCP

### 10.1 Input API (read)

| Configuration part | Content |
|---|---|
| Endpoint | Method `GET`/`POST`, URL with variables `{{ctx.actors.requester.id}}` |
| Authentication | None, API key, OAuth2 client credentials, mTLS; keys kept in the secret store |
| Parameters | Query, header, body template, with values from the context |
| Response | JSONPath mapping to `ctx.system.*`; validation schema |
| Cache | Time to live; whether to refresh when the task starts |
| Errors | On timeout, use the old value or block the task |

### 10.2 Action API (write)

| Requirement | Configuration |
|---|---|
| **Idempotency key** | Default `{ticketId}:{taskId}:{attempt_group}`, sent in the header `Idempotency-Key` |
| **Retry** | Exponential backoff with jitter: 1 second, 2 seconds, 4 seconds… at most N times |
| **Rate limit** | Calls per second per connection |
| **Circuit breaker** | Opens when the error rate exceeds X% within a window of Y seconds; half-opens after Z seconds |
| **Timeout** | Connect and read |
| **Status by HTTP code** | See the table below |
| **Logging** | Each call: time, URL, status code, duration, idempotency key, request/response with sensitive data masked |
| **Reversal** | The matching Action API that undoes the change when the ticket is cancelled |

| HTTP code | Action status | Handling |
|---|---|---|
| 2xx | Success | Write the response to the context, continue |
| 202 | In progress | Wait for a callback or poll periodically |
| 400, 422 | Business error | No retry; go to the error handling task |
| 401, 403 | Authentication error | No retry; notify the connection administrator |
| 404 | Not found | No retry; configuration or data error |
| 409 | Conflict, already done | Treated as success if the idempotency key matches |
| 408, 429 | Overloaded, timed out | Retry following `Retry-After` or backoff |
| 5xx | External system error | Retry; when attempts run out, go to End Error or a fallback task |

### 10.3 MCP tools and MCP resources

- Register an **MCP server** (URL, authentication method). The system lists its tools and resources automatically.
- Choose which tools and resources are allowed, and which actors can use them.
- A tool with side effects is treated as an Action API: idempotency and logging are required.

### 10.4 Connection management screen

One screen shared by every ticket type, with 4 tabs: **Input API · Action API · MCP · Inbound tokens**. Each connection has: health status, last call, error rate, circuit breaker status, ticket types using it.

The Action API tab also has the columns **Owner** (System, Role, Person) and **Runs as**, with a filter by owner type. An owner is required when registering a new Action API.

### 10.5 Action API ownership

**Rules**

| # | Rule |
|---|---|
| A1 | Each Action API has **exactly one owner**: a **role**, a **specific person**, or **System** (default role) |
| A2 | Only the owning actor can **attach** an Action API: an actor by role attaches that role’s Action APIs; an actor that is a specific person attaches the Action APIs of the role and of that person; System attaches System’s Action APIs |
| A3 | An Action API can only be **called** in a task of the owning actor (Hook on submit or Action button, section 10.6) or at End (when the ticket ends, with the identity of an actor who took part in the ticket) |
| A4 | Calls run with the **owner’s identity** (table below). The log records: Action API, owner, person who acted, ticket, task |
| A5 | **Rules do not use** Action APIs (P6). **Agents do not own** them, but can attach Hook Action APIs of the subject the agent runs on behalf of (updated 3.2, section 10.6) |
| A6 | **System** is always present in every configuration and cannot be deleted. A System node only calls System’s Action APIs |
| A7 | When an actor’s role changes, Action APIs that do not belong to the new role are removed, with a warning |
| A8 | When a specific person leaves or revokes the delegation: that person’s Action APIs stop working; C14 blocks publishing a new version until they are replaced |

**Runtime identity**

| Owner | Identity | Example |
|---|---|---|
| System | System service account | `create_leave`, `cancel_leave`, `post_timesheet` |
| Role, shared data | The role’s service account, with permissions limited by role | `hris.adjust_balance` (hr_ops), `budget.reserve_cover` (head_of_unit) |
| Role, personal data | Delegated OAuth of the **person holding the actor** when the ticket runs | `outlook.set_auto_reply` (employee), `pm.reassign_tasks` (line_manager) |
| Specific person | That person’s own delegated OAuth | `payroll.approve_exception` (Phạm Thu Hà) |

**When the person holding the actor has not connected OAuth** (configured per Action API): require the connection before pressing a decision; or skip it and add a note to the ticket. Never switch to another identity.

**Sample configuration**

```json
{
  "id": "pm.reassign_tasks",
  "owner": { "kind": "role", "ref": "line_manager" },
  "identity": "delegated_oauth_of_actor_holder",
  "method": "POST",
  "url": "https://pm.internal/assignments/reassign",
  "idempotencyKey": "{{ticket.id}}:{{task.id}}",
  "onMissingConsent": "require_before_decision"
}
```

```yaml
actors:
  - { id: approver_l1, kind: user, role: line_manager, actions: [pm.reassign_tasks] }
  - { id: hr_lead, kind: user, person: u_009, role: hr_ops, actions: [payroll.approve_exception] }
  - { id: system, kind: system, role: system, default: true,
      actions: [create_leave, cancel_leave, post_timesheet] }
tasks:
  - { id: T2, actor: approver_l1, on_decision: { approve: [pm.reassign_tasks] } }
ends:
  - { id: completed, on_end: [ { action: outlook.set_auto_reply, as: requester } ] }
```

### 10.6 Using Action APIs in a task: Hooks and Action buttons

Applies to User Actors and Agent Actors. An Action API can be an API or an MCP tool with side effects. The ownership rules (10.5) still apply.

| | **Kind 1 · Hook on submit** | **Kind 2 · Action button** |
|---|---|---|
| When it runs | Automatically when the user presses **Submit**, before moving on | When the user **presses a separate button** on the work screen |
| What the user sees | A notice next to the Submit button: "On submit, the system will call …" | The button states its effect; pressing it shows a **confirmation box** naming the external system that will change |
| Result | The response can be saved to the context (JSONPath mapping → key) | Shown immediately in the **Actions area** of the work screen: success / failure, or text from the response; can be saved to the context |
| On error | Configurable: block the submission, or submit anyway and record a warning | Shows the error next to the button; it can be pressed again (same idempotency key) |
| Used by Agents | Yes | No (agents have no UI) |
| Example | After approval, call `pm.reassign_tasks` to reassign the work | Button "Post the absence notice to the team channel" (`teams.post_absence`), showing "Posted at 10:05" |

**Action button configuration:**

| Field | Example |
|---|---|
| Action API | `teams.post_absence` (role line_manager) |
| Button label | "Post absence notice" |
| Effect description | "Posts a message to the team’s Teams channel. All members will see it." |
| Confirmation box | Required for every action button |
| Result display | Success/failure; text from `$.message` |
| Save to context | `tasks.MGR.absence_post` (optional) |
| Required before Submit | Yes / No |
| Maximum presses | 1 |

**Agents and Action APIs (amends A5 of 3.1):** an Agent does not own Action APIs, but can attach **Hook** Action APIs of the subject the agent **runs on behalf of** (System or a User Actor). Calls use that subject’s identity. An Agent cannot call an Action API on an approval path before a person has approved (P7).

---

## 11. Notifications, channels, sensors, subscriptions (Step 4)

Keeps the v2 model (tag, ACT/INFORM subscription, sensor, hook). Since 3.4 every outgoing message comes from a **notification template**. Version 3.5 separates them clearly: **the template defines what is sent, in whose name and through which channel**; **the place that uses the template defines who receives it and when**.

### 11.1 What a Notification template is

| Component | Part of the template | Example |
|---|---|---|
| **Sender (subject)** | Yes | System, User Actor `approver_l1`, Agent Actor `risk_checker` |
| **Content** | Yes | Title, content with parameters `{{…}}` |
| **Parameter sources (inject)** | Yes | Shared context, sender, recipient, ticket and actor information (section 11.2) |
| **Attachments** | Yes | Files from the shared context (section 11.3) |
| **Available channels** | Yes | Email, Teams, Slack, SMS, In-app notification; extensible (Zalo, webhook…) by declaring a channel |
| Recipients | **No** | Chosen where the template is used (section 11.4) |
| Timing | **No** | Chosen where the template is used |

**The sender decides the displayed identity:**

| Sender | Displayed as | Notes |
|---|---|---|
| System | "HRM · System" | Default |
| User Actor | Name of the person holding the actor | Email, Teams and Slack are sent **on behalf of** that person: delegated OAuth is needed (section 10.5); without it, the message is sent as System and says "on behalf of" |
| Agent Actor | "AI assistant · risk_checker", always labeled **AI** | An Agent does not send on behalf of people |

**By channel:**

| Channel | Content | Attachments |
|---|---|---|
| Email | Title and content | Files, 10 MB in total; larger files are sent as expiring download links |
| Teams, Slack | Message card, button "Open ticket" | Download link |
| In-app | Title, short content | Download link |
| SMS | Plain text; over 160 characters is split into several messages | No attachments |

### 11.2 Parameters in templates

| Group | Example | Notes |
|---|---|---|
| Ticket | `{{ticket.id}}`, `{{ticket.type}}`, `{{ticket.url}}`, `{{ticket.step}}` | |
| Sender | `{{sender.Name}}`, `{{sender.Title}}`, `{{sender.Email}}` | Follows the template’s sender |
| Recipient | `{{recipient.Name}}` | Each recipient gets their own copy |
| Actor | `{{requester.Name}}`, `{{approver_l1.Name}}` | |
| Context | `{{context.form.days}}`, `{{context.tasks.T2.note}}`, `{{context.rules.balance_rule.result}}` | Latest value at send time |
| Format | `{{context.form.period.start \| date}}` → dd/mm/yyyy; `\| number`; `\| default:"—"` | |

**Rules:**
- **Respect permissions:** when a parameter points to a field that a recipient **cannot view**, the copy sent to that person shows "—" instead (section 11.4). The template warns about parameters that may be hidden; the place using it warns about specific recipients (C24).
- Do **not** use the private context (`private`) in templates.
- A template with an unknown parameter cannot be saved (C23).

### 11.3 File attachments

- Choose from **file reference** keys in the shared context (section 4.5), for example `form.handover_doc`, `tasks.T2.signed_minutes`.
- Email: attaches files (10 MB in total at most); larger files are sent as an **expiring download link** (7 days). Teams and in-app: always a link.
- A recipient who cannot view the field holding the file does not receive that file.

### 11.4 Using a template: recipients and timing

Templates are used in 4 places. Each place chooses the **template**, the **recipients**, and **when to send**:

| Where used | When to send | Configured in |
|---|---|---|
| **Node notification** (hook) | When the task starts; when the handler presses Submit; when moving to the next node; periodically while the task is open; when the SLA is exceeded; when the ticket ends at the node | The node’s **Notifications tab** in step 5 (section 12.6), and the Hook table in step 4. Both show the same data |
| Subscription | When a tag appears (pub/sub) | Step 4 |
| Sensor | When a time or data condition is met | Step 4 |

**Recipients can be:**

| Type | Example | Notes |
|---|---|---|
| Actor in ticket | `requester`, `approver_l1` | Sees content with the actor’s permissions in the current task |
| Relation to a person in the ticket | The requester’s manager; the handover recipient (`form.handover_to`) | Resolved to a person when sending |
| Role | `payroll`, `hr_ops` | Everyone holding the role within the ticket’s legal entity |
| Specific person | Vũ Thị Hạnh · HR Ops | May not take part in the ticket |
| Group channel | Teams #hr-leave, Slack #ops-leave | Sends one message to the channel |

**Recipients’ view permissions:**
- Recipients who are **not actors** (relations, roles, specific people, group channels) see content with the **"Followers"** permission of the shared form (step 3).
- When a parameter points to a field hidden from a recipient, the copy sent to that person shows "—"; a hidden file is not sent.
- The configuration screen warns as soon as you choose a non-actor recipient and the template has parameters that may be hidden.

**Channel for this message:** choose from the channels the template supports (unsupported channels are locked).

**Stored as JSON:**

```json
{
  "template": {
    "id": "tpl_approved", "name": "Request approved notice",
    "sender": { "kind": "user", "actor": "approver_l1" },
    "channels": ["teams", "email"],
    "subject": "Leave request {{ticket.id}} has been approved",
    "body": "Hello {{recipient.Name}}, {{sender.Name}} approved the leave request {{context.form.days}} days from {{context.form.period.start | date}}.",
    "attachments": ["form.handover_doc"]
  },
  "hook": {
    "node": "T2", "event": "submit", "condition": "tasks.T2.decision = \"approve\"",
    "template": "tpl_approved", "channels": ["teams"],
    "recipients": [
      { "kind": "actor", "ref": "requester" },
      { "kind": "relation", "ref": "form.handover_to" },
      { "kind": "role", "ref": "payroll" },
      { "kind": "user", "ref": "u_311" }
    ]
  }
}
```

### 11.5 Configuration screen (step 4)

Each area is a table; **Add** and **Edit** both open a **drawer** on the right.

| Area | Drawer contents |
|---|---|
| **Notification templates** | Name, code; sender; channels; title, content, parameter picker; attachments; checks; **preview with a sample recipient** (an actor, a person outside the ticket) per channel. No recipient field |
| **Channels** | Name, type (Email, Teams, Slack, In-app, SMS, Webhook), connection (secrets kept in the secret store), quiet hours, rate limit, on/off, **Send test** |
| **Notification hooks** | Attached to node/task, when, interval (if periodic), condition, template, channel for this message, **recipients** |
| **Subscription** | Tag (wildcards allowed), filter, ACT mode (with SLA) or INFORM mode (digest), template, recipients |
| **Sensor** | Type, attached to, trigger, action, **repeat limit** (required), template, recipients |

The drawer reports errors immediately and locks the Save button when: there is no recipient, no channel is chosen, a parameter does not exist or uses the private context, or a sensor repeats without a limit.

---

## 12. Step 5 — Processing flow configuration

### 12.1 Screen layout

| Area | Content |
|---|---|
| First visit | **Graph type selection box**: Task Flow or Actor Graph (section 6.3). The canvas is not shown until you choose |
| Top bar | The chosen graph type and the **Change graph type** button (confirm, deletes the graph); **Connect edge** button; **Actor Graph settings** button (Actor Graph only) |
| Left column | Actors from step 2 and special nodes (Start, End), dragged onto the canvas |
| Canvas | The graph; click a node for its properties; click an edge for its properties (section 6.5). Below the canvas is the edge list |
| **Properties column** | Split into **tabs** by node type (section 12.2). Each tab covers one group of work, with clear section titles |

**Canvas actions** as in 3.2: drag and drop actors to create nodes; named edges; Task Flow refuses edges that create a cycle; Actor Graph allows them but requires a continue condition; auto-arrange, zoom, undo.

### 12.2 Properties column: tabs by node type

The top of the column always shows: node type, name, **alias**. The tab "Branching" has a count of errors or warnings so the configurator notices them immediately.

| Node type | Tabs |
|---|---|
| User Actor / human Task | **Overview** · **Work form** · **Branching** · **Notifications** |
| Agent Actor | Overview · Work form (filled from the agent’s result, view only) · Notifications |
| Rule Actor | Overview · Branching (fixed source: Rule result) · Notifications |
| System | Overview · Branching (source: result of the System Action API) · Notifications |
| Start, End | One page, no tabs |
| Edge | One page: name, from, to, direction, condition, priority |

**Overview tab**

| Item | Content |
|---|---|
| Identity | Display name, Id (read-only), **Alias** (lowercase letters, digits, `_`; unique in the graph) |
| Actor and task | Actor; incoming edges (matching tasks); convergence of parallel branches |
| Session Action APIs | List of Hooks on submit and Action buttons (section 10.6). Their results can be used in the Branching tab |
| SLA and notifications | Reminders, escalation; notification hooks |
| Rule / System | Rule kind, return type, where the result is written; System Action API, identity, idempotency, retries |

### 12.3 Work form tab

The **Work form** is the handler’s own form in this task (section 8.4). It is built like the Shared form (step 3).

| Area | Content |
|---|---|
| Tab (outside) | **Preview only** of the form as the handler will see it, with the Submit button; number of fields; where it is saved `tasks.<id>.*`; the **Edit work form** button. Below is a summary of Shared form permissions in this task, with a link to step 3 |
| **Edit drawer** (wide) | 3 columns: **Field types** (click or drag in) · **Form fields** (drag to reorder, click to edit, delete) and **Properties** of the selected field · live **Preview** |
| Save | "Save work form" updates the tab and the list of fields available in the Branching tab. "Cancel" discards the changes |

Field properties: name, key, type, required, hint; options (stored value, label) for radio, dropdown, multi-select, button group, choose next actor; minimum, maximum and decimals for number fields.

Field types that can be used as a **branching value in the UI** (marked ⑂ in the field type palette):

| Field type | Value type when branching |
|---|---|
| Button group, Radio, Dropdown, Choose next actor | `enum` (the stored values of the options) |
| Number | `int` or `decimal` |
| Confirmation checkbox | `bool` |
| Text | `string` |
| Paragraph, Date, Multi-select, File, Static text | Not available in the UI; available in C# code |

If a field used for branching is deleted or its key changes, the Branching tab reports the error "the decision field no longer exists".

### 12.4 Branching tab — configure in the UI

**Step 1 · Choose the decision value.** Only **one field**, chosen with two dropdowns, **Source** and **Field**:

| Source | Example field | When the value is taken |
|---|---|---|
| Work form | `decision`, `approved_days` | When the user presses **Submit** (end of session) |
| Shared form | `days`, `leave_type`, `remaining_after` | Latest value at Submit |
| Context | `rules.balance_rule.result`, `agent.risk_checker.score`, `ctx.step` | Latest value at Submit |
| Session Action API result | `pm.reassign_tasks.status`, `pm.reassign_tasks.moved`, `teams.post_absence.ok` | Results of Hooks and Action buttons in the session that just ended |
| Rule result (Rule node) | `rules.<id>.result` | When the Rule finishes |

After choosing, the screen shows the **value type** (`enum`, `bool`, `int`, `decimal`, `string`) and the value domain (for numbers). To combine several fields, use C# code (section 12.5).

**Step 2 · Create branches, starting from the target node.** For each branch:
1. Choose the **target node** first (shown as `alias · name`). Each target node has only one branch.
2. Set the **edge name**.
3. Choose the **values** that lead to that node, by type:

| Type | How to choose | Exclusion rule |
|---|---|---|
| `enum` | Choose **one or more** values (chips) | Values already used in another branch are **locked**, marked "branch N" |
| `bool` | True / False | Same as enum |
| `int`, `decimal` | Add several rows, each a **Range** `[a, b]`, `[a, b)`, `(a, b]`, `(a, b)` or a **Value** `= v` | No value can lead to two branches |
| `string` | List of equal strings | A string can be in only one branch |

**Live checks in the UI (before saving):**

| Situation | Display | Handling |
|---|---|---|
| Value or range **conflict between two branches** | Red error on **both** branches, showing the overlap, for example "Conflicts with branch 2 at [4, 5]" | Must be fixed before saving (C20) |
| **Duplicates within one branch** | Yellow warning | The button **"Merge overlapping ranges"** normalizes them into separate ranges |
| Empty range (`a > b`, or `(a, a)`) | Error | Fix the value |
| Outside the value domain | Warning | — |
| Decimal in an integer field | Error | — |
| Branch without a value | Warning | — |
| Two branches with the same target node | Error: merge the values into one branch | — |

**Step 3 · Other and On error branches.** **Other** is required and lists the **unmapped values** (remaining enum values, or empty number ranges in the domain). Rule and System nodes also have **On error**.

**Step 4 · Test.** Enter a value and the screen shows which node it leads to (which branch, or Other).

**Stored as JSON:**

```json
{
  "node": "MGR", "alias": "manager_review",
  "route": {
    "mode": "ui",
    "source": "task", "field": "approved_days", "type": "int", "domain": [0, 30],
    "branches": [
      { "to": "apply_leave", "edge": "Normal approval",
        "match": [ { "range": [1, 5], "incl": [true, true] } ] },
      { "to": "head_review", "edge": "Needs Department lead",
        "match": [ { "range": [6, 30], "incl": [true, true] } ] },
      { "to": "rejected", "edge": "No days approved", "match": [ { "eq": 0 } ] }
    ],
    "otherwise": "rejected"
  }
}
```

### 12.5 Branching tab — configure with C# code

Use this when the decision needs **several fields**, intermediate calculation, or data transformation first. The function receives **all session data** and returns the **alias or id** of the next node.

```csharp
public RouteResult Route(RouteInput input)
// input.TaskForm : work form of this task
// input.Form     : shared form (latest values)
// input.Actions  : session Action API results (Hook, Button): Status, Http, Body
// input.Ctx      : read-only context · Get, History, At · input.Step
{
    var decision = input.TaskForm.Get<string>("decision");
    var days     = input.TaskForm.Get<int?>("approved_days") ?? input.Form.Get<int>("days");
    var reassign = input.Actions["pm.reassign_tasks"];

    if (decision == "reject")    return Route.To("rejected");
    if (decision == "need_info") return Route.To("requester_fill");

    if (days > 5 || reassign.Status != "success")
        return Route.To("head_review").With("reason", $"days={days}, reassign={reassign.Status}");

    return Route.To("apply_leave").With("approved_days", days);
}
```

| Item | Rule |
|---|### 12.6 Notifications tab

Available on every node (User, Agent, Rule, System). Lists the notifications attached to the node: when to send, template, recipients, channel, condition. **Add notification** and **Edit** open the same Hook drawer as step 4 (section 11.5), with the node pre-filled. Sensors attached to the node appear at the end of the tab and are edited in step 4.

---|
| Input | `TaskForm`, `Form`, `Actions`, `Ctx`, `Step` — read-only |
| Output | `Route.To(alias or id)`; optional `.With(key, value)` writes the calculated value to `tasks.<id>.route` (by step) |
| Checks on save | Compiles; every `Route.To(...)` must point to an alias/id that has **an outgoing edge** from this node; no forbidden APIs (same as Method Rule, ADR-02); no Action API calls inside the decision function |
| On runtime error | Unknown alias returned, exception thrown, over 200 ms: take the **On error** branch (default End "System error") |
| Support | List of aliases that can be returned; button "Restore template"; test cases as in Method Rule |

**Which one to choose:** the UI for most cases (one field, easy to read, automatic conflict checks); C# code when conditions must be combined. Switching from the UI to code keeps the old configuration until you save.

## 13. Step 6 — Simulation

| Area | Content |
|---|---|
| Graph | The chosen type; the node being handled is highlighted; passed nodes have a check mark |
| Stepper | Task Flow: topological order. Actor Graph: timeline by step counter |
| Task fields | Enter data as a real user, press Submit; try action buttons and see the result |
| Shared form | With the permissions of the actor being "played" |
| Context | Two modes: **latest values** (actor’s view) and **history by step** (internal log of each key) |
| Controls | Choose to "played" an actor; choose a decision; simulate API responses (2xx, 4xx, 5xx, timeout); fast-forward time to trigger sensors |
| Log | Events, tags, notifications sent, simulated API calls |

## 14. Step 7 — Review and publish

- Shows the whole configuration step by step, with links back to edit.
- Runs the **mandatory checks**:

| # | Rule |
|---|---|
| C1 | A Task Flow is a DAG (topological sort succeeds). An Actor Graph with loops must have a continue condition, a step limit, and an edge from each loop to End |
| C2 | Every node can reach at least one End; there are one or more valid Starts |
| C3 | Every Decision has `else`/`default`; every task decision is tied to an edge |
| C4 | Every task has an actor; every User Actor resolves to a person in the simulation case |
| C5 | If a field is required in a task, that task’s actor has Edit permission |
| C6 | No path reaches End "Completed" of an approval task through Agents only |
| C7 | Every Action API has an idempotency key and a retry policy; the connection is healthy |
| C8 | No expression reads `ctx.private` |
| C9 | The action "Rework" has a limit N |
| C10 | At least 3 cases have been simulated to an End |
| C11 | There is at least one creation source; API and Webhook sources have a way to find the requester |
| C12 | Webhooks verify signatures and deduplicate events |
| C13 | Every creation constraint has a message and an action on violation |
| C14 | Every Action API is attached and called by its owning actor; the runtime identity (service account, delegated OAuth) is still valid |
| C15 | Every branching node has an **Other** branch; Rules have an **On error** branch |
| C16 | The mapping table matches the return type: every enum value is mapped or falls into Other; number ranges do not overlap |
| C17 | Method Rules compile, use no forbidden APIs and pass enough test cases (at least 3) |
| C18 | Every edge has a name; every Action button has a confirmation box |
| C19 | Two parallel branches do not write the same context key |
| C20 | UI branching: no value leads to two branches; no empty ranges; the decision field still exists and has the right type |
| C21 | Aliases are unique in the graph; C# code only returns aliases/ids with an outgoing edge from the node, compiles, and uses no forbidden APIs |
| C22 | Each target node has only one branch; every branch has at least one value |
| C23 | Every notification template has a sender and at least one channel; every parameter exists; no parameter points to `private` |
| C24 | Every hook, subscription and sensor has a template and at least one recipient; parameters hidden from a recipient are clearly reported (the copy shows "—"instead); the sending channel is one the template supports; repeating sensors have a limit |
| C25 | The actor’s private store limits file types and sizes; Input APIs that fill the private store belong to that actor’s permissions |
| C26 | The ticket type has exactly one chosen graph type; the graph matches the type (a Task Flow has no loops) |

- Choose the effective date and the policy for running tickets (keep the old version or move to the new one).
- The **Publish** button. Configuration changes must be approved too (the editor is not the publisher).

---

## 15. Open questions

- [ ] Is it accepted that the engine uses one state machine with a step counter for both graph types (section 6.3)?
- [ ] What is the default step limit of an Actor Graph (proposed 30)?
- [ ] C# sandbox infrastructure (Roslyn in a separate process or a separate service)? Who reviews Method Rule code before publishing?
- [ ] How long is context history kept after the ticket ends?
- [ ] "Rework" the only way to go back, or are backward edges still needed in some special cases?
- [ ] Private information of people who leave: delete it or pass it to the successor?
- [ ] How long is ticket context containing external data kept? Is a copy stored, or only a reference?
- [ ] Who can register API and MCP connections: only IT administrators, or HR too?
- [ ] Can a ticket type have several Running versions in parallel for different legal entities?

---

## 16. Notes for the Ticket running screen (not built yet; use when designing the ticket handling screen)

| Area | Content |
|---|---|
| Progress bar | Task Flow: stepper in topological order. Actor Graph: **timeline by step counter**, each step showing the actor and the edge taken |
| Shared form | With the viewer’s permissions; the Save button creates a form version (9.7); button "Form history" |
| **Task fields** | Fields of the current task; decision button group; choose next actor |
| **Actions area** | Action buttons (10.6), each with a status: not pressed, running, success with text, failed with an error and a retry button |
| **Submit button** | A notice listing the Hooks that will run; pressing Submit runs the 5-step process in 8.4 |
| Context history | For administrators and authorized people: view the log of each key by step (who, which task, what value) |
| **Private store** | List of private context items (notes, files, imported data); buttons **Upload**, **Import from Input API**, **Note**; each item has a **Share to ticket** button; preview images and PDFs, play audio |
| Files in the form | Preview images and PDFs; play video and audio; version history by step |
| Log | Action API calls (person who acted, owner, result), moves, **notifications sent (template, sender, recipient, channel)** |

