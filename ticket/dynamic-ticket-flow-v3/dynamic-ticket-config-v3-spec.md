# Dynamic ticket configuration specification — Version 3

> Document version: 3.0 · 20/11/2026 · Status: Draft
> Source of the ideas: note `20.11.note.md`. Builds on: `dynamic-ticket-graph-config.md` (v2).
> Accompanying prototype: folder `dynamic-ticket-flow-v3/`.

## 0. Summary

Version 3 moves the focus from "approval flow" to **"coordinating one shared case file between several parties"**:

- All parties work on **one Shared form**. The shared form that the parties have agreed on is the **result (artifact)** of the ticket.
- Information between steps does not travel through node input/output. Everything is written to the **Context**, a JSON document that changes over time.
- There are **2 types of flow configuration**: **Task Flow** (a graph of work, a DAG) and **Actor Graph** (a graph of the handling parties).
- The system **does not manage other systems’ data**. It only records, coordinates, and reads/writes externally through **Input API**, **Action API** and **MCP**.
- Each ticket type has a **version list**. Only a **Draft** version can be edited.

### Changes from v2

| Topic | v2 | v3 |
|---|---|---|
| Passing data | Nodes have results, edges have conditions | Shared **Context**, nodes write to the context |
| Graph type | One type, with Gates and return edges | **Task Flow** or **Actor Graph**. No condition nodes; conditions live in the node’s exit logic |
| Loop | Backward edge, limited number of times | The configured graph **must be a DAG**. "Return" is a **revise action** with a limit, not an edge (section 6.4) |
| Participants | Roles inside each node | **Actors** declared separately in step 2: User, Agent, Rule, System |
| Private data | View permission by field | Adds **private information per person**, encrypted with that person’s key |
| Integration | System node | **Input API**, **Action API**, **MCP tool/resource**, with their own management screen |
| Description language | Free-form condition expressions | Standard concepts: **Time, Stakeholder, Constraint, Expression, Decision** |
| Screens | Ticket type list → 6 steps | Ticket type → **Version list** → 6 steps |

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
| **Action API** | An API that **writes** and changes the state of another system. Idempotency and fault tolerance are required |
| **MCP tool / MCP resource** | Tools (write or compute) and resources (read) following the MCP standard, used by Agent and System |
| **Tag, Subscription, Channel, Sensor, Hook** | Same as v2 |

---

## 2. Design principles

| # | Principle |
|---|---|
| P1 | **The system coordinates; it does not own data.** Data from other systems is read into the context only when the ticket needs it. If it is stored, it must be encrypted |
| P2 | **The configuration describes the model, not people.** The config only has actors by role. Specific people are determined when the ticket runs |
| P3 | **One source of truth per ticket:** the Context. Every task reads and writes through the context; each write creates a history record |
| P4 | **The result is the agreed Shared form.** When the ticket ends, the shared form is locked as an artifact |
| P5 | **No infinite loops.** The configuration graph is a DAG; rework has a limited count |
| P6 | **The description language is deterministic.** The same context gives the same decision. Expressions have no side effects |
| P7 | **The AI Agent never decides for people** in tasks that need human approval (kept from v1) |
| P8 | **Private information belongs to the person who entered it.** Nobody else can read it, including administrators |

---

## 3. Screen hierarchy

```mermaid
flowchart LR
    A["L0 · Ticket type list"] --> B["L1 · Version list<br/>of one ticket type"]
    B -->|"Draft version: Edit"| C["L2 · 6-step configuration"]
    B -->|"Other versions: View"| D["L2 · Read-only view"]
    B -->|"Create a draft from this version"| C
    C --> S1["1 · Basic information<br/>and Shared form"]
    S1 --> S2["2 · Actor"]
    S2 --> S3["3 · Notifications, channels,<br/>sensor, subscription"]
    S3 --> S4["4 · Processing flow"]
    S4 --> S5["5 · Simulation"]
    S5 --> S6["6 · Review and publish"]
    E["Connection management<br/>Input API · Action API · MCP"] -.-> S2
    E -.-> S4
```

### 3.1 L1 — Version list

| Status | Meaning | Action |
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

The Context is the JSON document of one ticket. Each write creates a **revision** of the context, with a time and an author. As a result, the **context changes over time** and can be reviewed at any point in time.

```json
{
  "meta":    { "ticketId": "LEAVE-2026-000123", "type": "LEAVE_ANNUAL", "configVersion": "3.0.0", "rev": 7 },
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
  "private": { "u_045": "enc:v1:…" }
}
```

| Branch | Written by | Read by |
|---|---|---|
| `meta`, `time` | System | Every actor on the ticket |
| `actors` | System, when resolving a role into a person | Every actor |
| `form` | Actor who can edit fields in the current task | According to each field's view permission |
| `system` | API input | As declared by the API input |
| `tasks` | Engine, when a task ends | Every actor (sensitive fields masked) |
| `agent` | Agent Actor | Actor assigned to view |
| `private` | Owner | **Owner only**, together with the Agent acting on that person's behalf |

### 4.2 Private information

- **Purpose:** the handler takes notes, attaches files and records assessments to make their own decision. For example, the manager notes "talked to An in person about the handover".
- **Encryption:**
  - Each ticket has one data key (DEK).
  - Each person’s private part is encrypted with a subkey, which is wrapped with that person’s key (KEK).
  - Administrators cannot decrypt it.
- **How it is used in decisions:**
  - Only that person can use it.
  - An Agent can read it only when it runs **on behalf of that person** and that person has granted permission.
  - A Rule Actor does **not** read private information, because rules must be explainable to every party.
- **Audit trail:** only records "person X updated private information at T", never the content.
- **Open question:** when someone leaves, what happens to their private part: delete it, or pass it to the successor?

### 4.3 Artifact

When the ticket reaches End, `form` is locked and exported as an artifact containing:
- The frozen JSON of the shared form.
- A readable PDF.
- A SHA-256 hash.
- The confirmations of each party: who, what decision, when.

The artifact is what gets reconciled and audited. The full context is kept under the retention policy.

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
| **Choosing the next task** | The handler picks a decision. Conditions on the edges filter the valid choices |

**Display when handling a real ticket:**
- The handling screen is a **stepper** in the **topological order** of the DAG. Each step is a task with its handler.
- Above it is a **compact navigation row of the DAG**, so users can jump to any task, including those in parallel branches.
- Every participant can see the steps and results, subject to the view permission of each field.
- Steps in a branch that was **not chosen** are dimmed and marked "Skipped".

```mermaid
flowchart LR
    S(("Start<br/>Employee")) --> T1["T1 · Employee fills in the request"]
    T1 --> R1["R1 · Rule: check the balance"]
    R1 -->|"enough"| T2["T2 · Manager approves"]
    R1 -->|"insufficient"| E0(("End · Auto rejected"))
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
| **Node** | An **actor**: User (by role), Agent, Rule, System. No condition nodes |
| **Incoming edge** | Each edge into an actor defines the **task that actor does** when reached through that edge. An actor can have several incoming edges, meaning several different tasks. For example "Manager" has an edge from Employee (approve a new request) and from Department lead (review again based on feedback) |
| **Exit logic** | Each actor has a **router**: `when/then` or `switch` on the fields of the task just done. The result is the chosen outgoing edge |
| **Writing context** | Same as Task Flow: the task on the incoming edge declares which fields can be edited and which context keys are written |

```mermaid
flowchart LR
    S(("Start")) -->|"create request"| EMP["Employee<br/>User · employee"]
    EMP -->|"submit request"| RULE["Rule check<br/>Rule"]
    RULE -->|"switch valid"| MGR["Manager<br/>User · line_manager"]
    RULE -->|"invalid"| END0(("End · Rejected"))
    MGR -->|"days > 5"| HEAD["Department lead<br/>User · head_of_unit"]
    MGR -->|"days ≤ 5"| SYS["Leave system<br/>System"]
    MGR -->|"reject"| END1(("End · Rejected"))
    HEAD -->|"approve"| SYS
    HEAD -->|"reject"| END1
    AG["Risk check agent<br/>Agent"] -.->|"writes ctx.agent"| MGR
    SYS --> END2(("End · Completed"))
```

### 6.3 When to use which type

| Criterion | Task Flow | Actor Graph |
|---|---|---|
| The configurator thinks in terms of | **Work**: what comes first, what comes next | **Participants**: who passes to whom |
| Good for | Multi-step processes where one person does several tasks (onboarding, contracts) | Multi-level approvals with few tasks per person (leave, overtime) |
| Branching conditions live in | Edges (decision + condition) | The actor's router (`when`/`switch`) |
| Runtime display | Stepper in topological order | Stepper in topological order **of the unfolded task graph** |
| Conversion | The engine unfolds the Actor Graph into a Task Flow to run it (each *incoming edge → actor* pair becomes a task) | |

**Proposal:** the engine has only **one execution model, Task Flow**. Actor Graph is **a view and a way to configure**, compiled to Task Flow when saved. This way only one engine, one rule checker and one simulation screen are needed.

### 6.4 DAG constraint and "return for rework"

The note requires **no infinite loops** and a **DAG** graph. In practice, however, approvers still need to "return for additions". How to resolve this:

| Approach | Description | Conclusion |
|---|---|---|
| Backward edge | Creates a cycle in the graph | ❌ Violates the DAG |
| **Rework action** | A decision available in every approval task: pick a **completed** earlier task to reopen. Creates a new **revision** of the ticket. At most N times per task | ✅ Proposed |

- In the configuration, the graph is still a DAG. Cycles are checked with a topological sort when saving.
- At runtime, each rework is a counted round. Beyond N times the ticket moves to a fallback task, for example HR Ops, or End "Rework limit reached".
- On the stepper, a reopened task shows "Round 2", "Round 3".

---

## 7. Start and End

### 7.1 Start types

| Type | Description | Example |
|---|---|---|
| **User** | A person whose role may create tickets | An employee creates a leave request |
| **Trigger (webhook)** | An external system calls the API to create a ticket, with its own token | The time clock reports missing hours |
| **Schedule** *(proposed)* | Created on a schedule, possibly in bulk from a list | Quarterly access review |
| **Internal event (Tag)** *(proposed)* | Created when a tag is published | `employee.resigned` creates an Offboarding ticket |
| **Parent ticket (Sub-ticket)** *(proposed)* | Created by a call from another ticket’s task | Recruitment creates an Onboarding ticket |
| **Message channel** *(proposed)* | Teams, email, chatbot; AI extracts the information into a draft form | A Teams message "taking leave tomorrow" |
| **Detected by Agent/Rule** *(proposed)* | A rule or agent scans data and creates a ticket | Inspection finds an attendance violation |

### 7.2 End

Each End is an **end state** with a name and a result:

| End | Result | Default effect |
|---|---|---|
| Completed / Approved | `completed` | Lock the form as an artifact, publish tags |
| Reject | `rejected` | Release the reserved resources |
| Cancelled | `cancelled` | Call the reversing Action API if there is one |
| Expired | `expired` | Same as Cancelled |
| Error | `failed` | Notify HR Ops, keep the context for manual handling |

A graph can have several Ends with the same result, to keep the drawing tidy.

---

## 8. Actors (Step 2)

### 8.1 Four kinds of actor

| Kind | What it is | Example |
|---|---|---|
| **User Actor** | A handling position tied to a role. **There can be several actors with the same role** but different names and ids | `approver_l1` (role line_manager), `approver_l2` (role line_manager of the level 1 approver) |
| **Agent Actor** | An AI Agent with its own instructions and tools | `risk_checker` |
| **Rule Actor** | A decision table or expression, runs deterministically, no person needed | `balance_rule` |
| **System Actor** | Represents an external system, working through Action API / Input API | `leave_system`, `timesheet` |

### 8.2 Detailed configuration drawer

**User Actor**

| Group | Field |
|---|---|
| Identity | Display name, id (`approver_l1`), description |
| Resolving the person | Role; relation to another person in the ticket (manager of `requester`); scope (legal entity, unit); who to use when nobody is found |
| Delegation | Whether delegation is allowed; maximum period |
| Work channels | Web, Teams, email; whether quick approval in Teams is allowed |
| Input data sources | File upload (types, maximum size); Input APIs tied to the role; **API token for external systems** to send data into the ticket on behalf of this actor |
| Private information | Whether it is enabled; allowed data types (notes, files) |
| Display variables | Attributes exposed to the form: `{{approver_l1.Name}}`, `{{approver_l1.Title}}` |

**Agent Actor**

| Group | Field |
|---|---|
| Role | Name, description, model, prompt version |
| Instruction | System prompt; input and output examples |
| Tools | MCP tools, MCP resources and Input APIs it can use; deny list |
| Data | Context branches it can read; whether it can read `private` of the person the agent runs on behalf of |
| Result | JSON schema written to `ctx.agent.<id>` |
| Permission | `ADVISORY` (suggestions only) or `ROUTE` (can choose an edge, but not in approval tasks) |
| Operations | Timeout, number of retries, what to do on failure; cost limit per run |

**Rule Actor**

| Group | Field |
|---|---|
| Logic | A decision table (condition columns → result column) or an Expression |
| Result | Context keys written; result label used for routing |
| Testing | Test case table: sample input → expected result |

**System Actor**

| Group | Field |
|---|---|
| Connection | Chosen from the Connection management screen |
| Actions | List of Action APIs called; map context to parameters |
| Reverse | API action used when a ticket is cancelled |

---

## 9. Shared form

### 9.1 Field types

| Group | Type |
|---|---|
| Display | Static text (instructions), heading |
| Input | Text input, textarea, number, date, date range, time |
| Choice | Radio, checkbox, dropdown, multi-choice |
| File | Images, audio, video, PDF, DOCX…; type and size limits; virus scan on upload |
| Group | **Box**: groups several fields into a block; a box can repeat (several rows) |
| Variable | `{{role.Name}}` and other actor attributes, filled when the ticket runs |
| Calculation | Read-only field from an expression, for example `working_days(form.start, form.end)` |

### 9.2 Permissions by field and task

Each field has an **actor × task** matrix with the levels: **Hidden**, **View**, **Edit**, **Required**. Configured in step 4, on each task.

| Field | T1 Employee | T2 Manager | T3 Department lead | Watcher |
|---|---|---|---|---|
| Date range | Required | Edit (partial approval) | View | View |
| Reason | Required | View | View | Hidden |
| Medical documents | Edit | Hidden | Hidden | Hidden |
| Manager's comment | Hidden | Required | View | Hidden |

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

---

## 11. Notifications, channels, sensors, subscriptions (Step 3)

Keeps the v2 model (tag, ACT/INFORM subscription, sensor, hook) and adds:

| Addition | Description |
|---|---|
| **Channel** | Declared once: Teams (channel or chat), email, in-app, webhook. Each channel has message templates |
| **Task hook** | When a task completes; when moving to the next actor or task; periodically while the task is open |
| **Variables in message templates** | `{{ticket.id}}`, `{{task.name}}`, `{{approver_l1.Name}}`, `{{form.start}}` |
| **Respect permissions** | The message only contains fields the recipient can view |

---

## 12. Step 4 — Processing flow configuration

1. **Choose the graph type:** Task Flow or Actor Graph. If you change the type after drawing, the system converts it and warns about parts that cannot be converted.
2. **Canvas:**
   - **Drag and drop** actors from the step 2 list (or task types from the toolbox) onto the canvas to create nodes.
   - Drag from a node’s **output port** to another node to create an edge.
   - Dropping an edge on empty space opens a menu to create a connected node.
   - Select several nodes to align or group them; **auto-arrange** by topological layer.
   - Zoom, minimap, undo/redo.
   - Live checks: an edge that creates a cycle is refused immediately, with a message.
3. **Properties column** when a node or edge is selected:
   - **Task:** actor; form fields and permissions; context keys written; decisions; SLA; hooks.
   - **Routing:** `when/then` or `switch`, written with condition rows or in expression mode.
   - **Parallel:** choose several outgoing edges at once; convergence mode: all, any, N of M.
4. **Notification hooks:** choose a channel declared in step 3.

## 13. Step 5 — Simulation

| Area | Content |
|---|---|
| Graph | Correct type as chosen; the node being processed is highlighted; nodes already passed show a check mark |
| Stepper | Topological order, as a real user would see it |
| Shared form | With the permissions of the actor being "played" |
| Context | Live JSON view; can be reviewed by revision |
| Controls | Choose to "act as" an actor; choose a decision; simulate API responses (2xx, 4xx, 5xx, timeout); fast-forward time to trigger sensors |
| Log | Events, tags, notifications sent, simulated API calls |

## 14. Step 6 — Review and publish

- Shows the whole configuration step by step, with links back to edit.
- Runs the **mandatory checks**:

| # | Rule |
|---|---|
| C1 | The graph is a DAG (topological sort succeeds) |
| C2 | Every node can reach at least one End; there are one or more valid Starts |
| C3 | Every Decision has `else`/`default`; every task decision is tied to an edge |
| C4 | Every task has an actor; every User Actor resolves to a person in the simulation case |
| C5 | If a field is required in a task, that task’s actor has Edit permission |
| C6 | No path reaches End "Completed" of an approval task through Agents only |
| C7 | Every Action API has an idempotency key and a retry policy; the connection is healthy |
| C8 | No expression reads `ctx.private` |
| C9 | The action "Rework" has a limit N |
| C10 | At least 3 cases have been simulated to an End |

- Choose the effective date and the policy for running tickets (keep the old version or move to the new one).
- The **Publish** button. Configuration changes must be approved too (the editor is not the publisher).

---

## 15. Open questions

- [ ] Should Actor Graph be compiled to Task Flow so both run on one engine, as proposed in section 6.3?
- [ ] "Rework" the only way to go back, or are backward edges still needed in some special cases?
- [ ] Private information of people who leave: delete it or pass it to the successor?
- [ ] How long is ticket context containing external data kept? Is a copy stored, or only a reference?
- [ ] Who can register API and MCP connections: only IT administrators, or HR too?
- [ ] Can a ticket type have several Running versions in parallel for different legal entities?
