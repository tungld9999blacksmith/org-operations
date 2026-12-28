# Dynamic Ticket Graph Config — design

> Document version: 1.0 · 17/11/2026 · Status: Draft
> Replaces the linear approval flow (Steps) in `03-dynamic-ticket-brainstorm.md` with a **directed graph**.

## 0. Summary

| # | Requirement | Solution |
|---|---|---|
| 1 | Gates and conditions required before the next step | **Gate** node + **conditions on edges** (edge guard) |
| 2 | Graph-shaped configuration; the approver chooses to move on or return | **Directed graph**. Each decision of a Human node is tied to one edge: **forward** (move on) or **backward** (return to a node already passed) |
| 3 | Time configuration and ticket versioning | **Config version** (template) + **Ticket revision** (real ticket). A ticket pins the config version at submission |
| 4 | AI-Agent nodes by role, with their own instruction and tools | **Agent** node: role, instruction, list of callable tools, result type, limited decision rights |
| 5 | Tags as pub/sub (Kafka-style) | Each event is **published** to a **topic** by tag. A **subscription** chooses the consumer and mode: **process** or **notify only** |
| 6 | Sensor sends a notification after a period of time | **Sensor** node/hook: monitors time or a condition; when reached, notifies, reassigns, or publishes a tag |
| 7 | Send notifications within the approval flow | **Notification hook** on nodes and edges: on entry, on exit, when a decision is made |

---

## 1. Conceptual model

```mermaid
classDiagram
    class TicketType {
        code, name
    }
    class ConfigVersion {
        version (2.1.0)
        status: Draft / Published / Deprecated
        effective from - to
        policy for running tickets
    }
    class Graph {
        start node
        end nodes
    }
    class Node {
        id, type
        role / assignee
        SLA, field ACL
        hooks: on_enter, on_exit
    }
    class Edge {
        from, to
        direction: forward / backward
        triggering decision
        condition (guard)
        tags publish
    }
    class Topic {
        tag (leave.approved)
    }
    class Subscription {
        consumer: role / person / group / channel
        mode: ACT / INFORM
        channel: Teams, email, app
    }
    class Sensor {
        type: time / condition / schedule
        action
    }
    class Ticket {
        ticket number
        config version (pinned)
        revision
        token: current node
    }
    class Event {
        who, what, when
        tags
    }
    TicketType "1" --> "*" ConfigVersion
    ConfigVersion "1" --> "1" Graph
    Graph "1" --> "*" Node
    Graph "1" --> "*" Edge
    Node "1" --> "*" Sensor
    Edge "*" --> "*" Topic : publish
    Node "*" --> "*" Topic : publish
    Topic "1" --> "*" Subscription
    Ticket "*" --> "1" ConfigVersion
    Ticket "1" --> "*" Event
    Event "*" --> "*" Topic
```

**Operating principle:** each ticket has a **token**, its current position on the graph. When a node completes, the engine checks the outgoing edges in priority order, picks the edge whose decision and condition match, and moves the token to the target node. Every transition produces an **Event**. The event is published to **topics** by tag, and registered consumers receive it.

---

## 2. Node types

| Type | Symbol | Handled by | Output | Used for |
|---|---|---|---|---|
| **Start** | ● | Creator | Ticket submitted | The only entry point |
| **Human** | ▭ | One person by role | **Decisions** defined by the config | Approve, review, perform |
| **Agent** | ⬡ | AI-Agent by role | Structured result + suggestion | Checks, summarises, classifies, drafts |
| **Gate** | ◇ | System | Open or closed | Condition to move to the next step; merges parallel branches |
| **System** | ▣ | System | Success / error | Deducts balance, writes timesheet, calls API |
| **Wait** | ⧗ | System | Wait ends / overdue | Waits for documents, waits until the effective date |
| **Parallel** | ⫽ | System | Splits into several tokens | Several parties handle it at the same time |
| **End** | ◉ | — | Final result: Approved / Rejected / Cancelled / Expired | End point |

Sensor and Notification are **not nodes**. They are **hooks attached to nodes or edges**, because they do not change the token's position. The only exception: the "reassign" or "expire" action of a Sensor.

---

## 3. Human node and decisions (requirement 2)

Each Human node is **one person, with one role**. That person can only choose the decisions present in the config. **Each decision must be tied to exactly one outgoing edge.**

| Decision | Direction | Edge to | Example |
|---|---|---|---|
| Approve | forward | Next node | Manager → Department head |
| Partially approve | forward | Next node, with the edited data | Approve 2 of 3 days |
| Forward to someone else | forward | "Ask for opinion" node, then return | Ask the project manager |
| Request more information | **backward** | A node **already passed** that the config specifies | Returns to the employee |
| Return to previous step | **backward** | The node immediately before | Department head returns to manager |
| Reject | forward | End (Rejected) | Ends |

**Rules for backward edges**

- A backward edge may point only to a node **already on the ticket's path** (an ancestor). It must not point to a branch that has not run.
- There must be a **limit on the number of returns** (for example at most 3 per pair of nodes). Beyond the limit, pass to HR Ops.
- When a node receives the item back and finishes, the config chooses **re-run from the start** or **jump straight back to the node that returned it** (`resume: origin`).
- Each return creates a new **revision** of the ticket (section 7).

**Configuration of a Human node**

| Field | Example |
|---|---|
| Assignee | `line_manager_of(subject)`; fallback `manager_of(assignee)` |
| Allowed decisions | Approve, Partially approve, Request more information, Reject |
| Reason required for | Reject, Request more information |
| Field permissions | Reason: view · Medical documents: hidden · Number of days: edit (when partially approving) |
| SLA | Reminder after 24 working hours; escalate to the manager after 48 hours |
| Handling channel | Web, Teams (approval card), email |
| AI support at node | Summarises the team calendar; flags risk (suggestions only) |

---

## 4. Gate and conditions (requirement 1)

There are **two ways** to set conditions. Use both for different purposes:

| Method | Where to place it | Use when |
|---|---|---|
| **Edge guard** | Each edge has a condition expression | Simple branching: `days > 5` goes to the department head |
| **Gate node** | A separate node that groups several conditions | Must **hold** until all conditions are met: documents present **and** HR confirmed **and** the pay period is not locked |

**Gate node has 3 modes**

| Mode | Meaning | Example |
|---|---|---|
| `ALL` | All conditions must be true to open the gate | Documents submitted **and** balance sufficient |
| `ANY` | One true condition opens the gate | Manager **or** the delegated approver has approved |
| `JOIN` | Waits until N of M parallel branches arrive | 2/2 people approve together (IT and Security) |

**When the Gate is not open:**
- Kept as is and re-checked when the data changes (event `ticket.updated`).
- When overdue, the Gate's sensor handles it (section 6).

**Condition language:** simple expressions on ticket fields and system data, for example `form.days > 5 && subject.contract_type != "COLLABORATOR"`. The HR interface is a row-based condition builder: *field · comparison · value*.

**Edge evaluation order:** each edge has a `priority`. The engine takes the **first** matching edge. A `default` edge is required so the token is never stuck.

---

## 5. Agent node (requirement 4)

Each Agent node is an **AI-Agent with its own role**: its own instruction, its own tools, its own result type.

| Field | Meaning | Example: "Agent checks leave request" |
|---|---|---|
| Role | Agent role | `leave_checker` |
| Instruction | Guidance (prompt) | "Check team calendar conflicts, project risk, and document validity. Do not decide approval." |
| Allowed tools | Allowlist | `get_team_calendar`, `get_project_deadlines`, `read_leave_balance`, `ocr_document` |
| Banned tools | Denylist, always applied | `approve_ticket`, `update_balance`, `send_external_email` |
| Data permission | Runs with whose permissions | Permissions of the next node (Manager); medical data masked |
| Result (schema) | Structured data | `{risk: low/medium/high, reasons[], summary, suggested_decision}` |
| Decision permission | What the agent may do with the token | `ADVISORY`: suggestions only · `ROUTE`: may choose an edge that is **not an approval** |
| Timeout, error | When the agent fails or runs over time | Skip, pass the token to the next node, label "AI could not run" |
| Model, prompt version | To review later | Recorded in the Event |

**Safety rules (required when publishing)**

1. An agent **must not** have an edge leading straight to `End (Approved)`. Every path to approval must pass through at least one Human node.
2. An agent in `ROUTE` mode may only branch between **check and classify** paths. For example, high risk adds an HR step; low risk takes the normal flow.
3. The agent's result is shown to the approver at the next node with the label **"AI suggestion"**.
4. Every tool call is logged.

**Example agents by role**

| Role | Instruction (summary) | Tools |
|---|---|---|
| `leave_checker` | Checks calendar conflicts, project risk | `get_team_calendar`, `get_project_deadlines` |
| `doc_verifier` | Reads documents, compares dates on the paper with leave dates | `ocr_document` |
| `ot_anomaly` | Detects overtime that is abnormal compared with history | `get_ot_history`, `get_timesheet` |
| `jd_writer` | Drafts a JD for a recruitment request | `get_jd_templates`, `get_role_profile` |

---

## 6. Tags, topics and subscriptions (requirement 5)

Works like Kafka: **producers** (nodes, edges, sensors) publish **events** to **topics** by tag. **Consumers** subscribe to topics and choose a receive mode.

```mermaid
flowchart LR
    subgraph Producers
        N1["Manager node<br/>Approve decision"]
        S1["Sensor<br/>over 48 hours"]
        A1["Agent<br/>high risk"]
    end
    subgraph Topics
        T1(["leave.approved"])
        T2(["ticket.sla.breached"])
        T3(["leave.risk.high"])
    end
    subgraph Consumers
        C1["HR Ops<br/>ACT: record"]
        C2["Handover recipient<br/>INFORM"]
        C3["Manager's manager<br/>ACT: handle on their behalf"]
        C4["Teams channel #hr-alerts<br/>INFORM"]
    end
    N1 --> T1
    S1 --> T2
    A1 --> T3
    T1 --> C1
    T1 --> C2
    T2 --> C3
    T2 --> C4
    T3 --> C4
```

**Tag naming:** `<domain>.<object>.<event>`, for example `leave.approved`, `ot.cap.near`, `ticket.returned`, `ticket.sla.breached`, `recruit.budget.over`. There are 2 types:

- **System tag:** generated automatically for every ticket, such as `ticket.created`, `ticket.state.changed`, `ticket.closed`.
- **Custom tag:** HR attaches it to a node, edge or decision, for example `hr.timesheet.update`.

**Subscription**

| Field | Value |
|---|---|
| Topic | `leave.approved` (wildcards allowed: `leave.*`) |
| Filter | `ticket.legal_entity == "VN01"` |
| Consumer | Role (`hr_ops`), specific person, group, or channel (Teams channel, webhook) |
| Mode | **ACT**: creates a task in the inbox, must be confirmed as handled, has its own SLA · **INFORM**: sends a notification only |
| Channel | Teams, email, in-app, webhook |
| Grouping | Send immediately / group by hour / end-of-day summary |
| Reminders off | Outside working hours, public holidays |

**Delivery guarantee**

- **At least once:** the consumer must be idempotent by `event_id`.
- **ACT consumer does not confirm within the SLA:** publish `subscription.task.overdue` to escalate to the manager.
- **Subscription scope:** tied to a **config version** (defined in the template), or **global** (HR registers it for every ticket type).

---

## 7. Sensor (requirement 6) and Notification hook (requirement 7)

### 7.1 Sensor

A sensor watches a condition; when the condition is met, it performs the action.

| Sensor type | Triggered when | Example |
|---|---|---|
| **Time in node** | Token stays at a node longer than X working hours | Manager has not approved after 24 hours |
| **Ticket time milestone** | Before or after a milestone | 1 day before the leave start date and still not approved |
| **Data condition** | Expression becomes true | Documents not submitted after 30 days |
| **Recurring schedule** | Cron-based | 17:00 every Friday, send the list of pending tickets |

| Action | Example |
|---|---|
| `notify(person, template)` | Reminds the manager |
| `publish(tag)` | Publishes `ticket.sla.breached` for subscriptions to handle |
| `reassign(person)` | Moves the ticket to the manager |
| `transition(edge)` | Moves the token to End (Expired) |
| `repeat(period, max n times)` | Reminds again every 24 hours, at most 3 times |

**Common configuration for every sensor:**
- Calculated in **working hours** or **calendar hours**.
- **Working calendar** per legal entity.
- **Time zone** of the recipient.
- **Quiet hours.**

### 7.2 Notification hook

Attached directly to a node or edge in the approval flow; no topic needs to be created.

| Hook | When | Example |
|---|---|---|
| `on_enter(node)` | Token enters the node | Notify the manager of a new request |
| `on_exit(node)` | Token leaves the node | Notify the employee "Manager has handled it" |
| `on_decision(node, decision)` | When a decision is chosen | When "Request more information": notify the employee with the reason |
| `on_edge(edge)` | When passing an edge | When taking the edge "leave > 5 days": notify the project manager |

**When to use a hook, when to use a tag:** hooks are for **people inside the flow** (sender, approver). Tags and subscriptions are for **outside the flow**, parties who want to follow many ticket types (HR Ops, C&B, reporting channels).

---

## 8. Time and versions (requirement 3)

### 8.1 Version of the config (template)

| Field | Meaning |
|---|---|
| `version` | Format `MAJOR.MINOR.PATCH`. **MAJOR:** changes the graph structure (adds or removes nodes, edges) · **MINOR:** changes conditions, SLA, subscriptions · **PATCH:** text fixes, notification templates |
| Status | Draft, Published, Deprecated, Retired |
| `effective_from`, `effective_to` | Period in which the version is used for **new tickets** |
| `in_flight_policy` | Running tickets: `KEEP` (keep the old version) or `MIGRATE` (move to the new version, with a mapping table from old nodes to new nodes) |
| Creator, approver | Config changes must also be approved (HR drafts, HR Lead approves) |

### 8.2 Version of the real ticket

Each ticket records:

| Field | Example |
|---|---|
| Ticket number | `LEAVE-2026-000123` |
| Pinned config version | `LEAVE_ANNUAL@2.1.0` |
| **Revision** | Increases each time the content is edited: resubmitted after being returned, partially approved, edited after approval |
| Path | List of nodes passed, including returns |

Shown on the ticket: `LEAVE-2026-000123 · v2.1.0 · rev 3`. Each revision stores a **snapshot of the form data**, so the approver can compare rev 2 with rev 3.

### 8.3 Time in config

| Level | Configuration |
|---|---|
| Ticket | Event time type (date range, hours…), overall ticket deadline, advance notice, allow sending backdated |
| Node | Processing SLA, working hours or calendar hours |
| Sensor | Trigger milestone, repeat period |
| Subscription | How messages are grouped, quiet hours |
| Common | Working calendar, public holidays per legal entity, time zone |

---

## 9. Example: annual leave ticket as a graph

```mermaid
flowchart TD
    S(("Start<br/>Employee submits")) --> AG{{"Agent leave_checker<br/>ADVISORY"}}
    AG --> G1{"Gate: ALL<br/>enough balance · no overlap · pay period not locked"}
    G1 -- "open" --> M["Human: Manager"]
    G1 -- "closed" --> S
    M -- "Approve, days ≤ 5" --> SYS["System: deduct leave, write timesheet"]
    M -- "Approve, days > 5" --> H["Human: Department head"]
    M -. "Request more information (backward)" .-> S
    M -- "Reject" --> ER(("End: Rejected"))
    H -- "Approve" --> SYS
    H -. "Return to Manager (backward)" .-> M
    H -- "Reject" --> ER
    SYS -- "OK" --> EA(("End: Approved"))
    SYS -- "Error" --> OPS["Human: HR Ops"]
    OPS --> EA
```

Hooks, sensors and tags attached to this graph:

| Attached to | Type | Configuration |
|---|---|---|
| Node Manager | Sensor | After 24 working hours: remind the manager · after 48 hours: `reassign(manager_of(Manager))` + publish `ticket.sla.breached` |
| Node Manager | Hook `on_decision(Request more information)` | Notify the employee with the reason |
| Edge Manager → Department head | Hook `on_edge` | Notify the project manager (INFORM) |
| Ticket | Time-milestone sensor | 1 day before the leave date and not yet at End: notify manager and employee |
| End (Approved) | Tag | `leave.approved` → HR Ops (ACT: check the timesheet), handover recipient (INFORM), team's Teams channel (INFORM) |
| Agent | Tag | `leave.risk.high` when risk is high → department head (INFORM) |

Token lifecycle when it is returned once:

```mermaid
sequenceDiagram
    participant NV as Employee
    participant AG as Agent
    participant M as Manager
    participant H as Department head
    participant BUS as Topic bus
    NV->>AG: Submit (rev 1, config 2.1.0)
    AG-->>M: AI suggestion: medium risk
    M->>H: Approve (days = 7)
    H-->>M: Return to Manager: "Who covers task X?"
    M-->>NV: Request more information from the handover recipient
    NV->>AG: Resubmit (rev 2)
    AG-->>M: AI suggestion: low risk
    M->>H: Approve
    H->>BUS: Approve → publish leave.approved
    BUS-->>NV: INFORM: request approved
```

---

## 10. Sample configuration (YAML)

```yaml
ticket_type: LEAVE_ANNUAL
version: 2.1.0
status: draft
effective_from: 2027-01-01
in_flight_policy: KEEP
calendar: legal_entity_working_calendar
timezone: recipient

nodes:
  - { id: start, type: start }
  - id: checker
    type: agent
    role: leave_checker
    instruction: "Check team calendar conflicts and project risk. Do not decide approval."
    tools: [get_team_calendar, get_project_deadlines, read_leave_balance]
    deny_tools: [approve_ticket, update_balance]
    output_schema: { risk: enum[low, medium, high], reasons: list, summary: text }
    authority: ADVISORY
    timeout: 60s
    on_error: skip
  - id: gate_valid
    type: gate
    mode: ALL
    conditions: ["balance.enough", "!overlap", "!period.locked"]
  - id: manager
    type: human
    assignee: line_manager_of(subject)
    decisions: [approve, partial_approve, request_info, reject]
    require_reason: [request_info, reject]
    field_acl: { reason: view, medical_doc: hidden, days: edit }
    sla: { remind_after: 24h, escalate_after: 48h, basis: working_hours }
    sensors:
      - { after: 24h, do: notify(assignee, tpl.remind) }
      - { after: 48h, do: [reassign(manager_of(assignee)), publish(ticket.sla.breached)] }
    hooks:
      on_decision.request_info: notify(subject, tpl.need_info)
  - id: head
    type: human
    assignee: head_of_unit(subject)
    decisions: [approve, return_to_manager, reject]
    max_returns: 3
  - { id: apply, type: system, actions: [deduct_balance, write_timesheet] }
  - { id: hr_ops, type: human, assignee: pool(hr_ops), decisions: [done] }
  - { id: end_ok, type: end, outcome: approved, publish: [leave.approved] }
  - { id: end_rej, type: end, outcome: rejected, publish: [leave.rejected] }

edges:
  - { from: start, to: checker }
  - { from: checker, to: gate_valid }
  - { from: gate_valid, to: manager, when: open }
  - { from: gate_valid, to: start, when: closed, direction: backward }
  - { from: manager, to: head, on: approve, guard: "form.days > 5", priority: 1 }
  - { from: manager, to: apply, on: approve, default: true, priority: 2 }
  - { from: manager, to: start, on: request_info, direction: backward, resume: origin }
  - { from: manager, to: end_rej, on: reject }
  - { from: head, to: apply, on: approve }
  - { from: head, to: manager, on: return_to_manager, direction: backward }
  - { from: head, to: end_rej, on: reject }
  - { from: apply, to: end_ok, on: success }
  - { from: apply, to: hr_ops, on: error }
  - { from: hr_ops, to: end_ok, on: done }
  - from: manager
    to: head
    hooks: { on_edge: notify(project_manager_of(subject), tpl.fyi) }

ticket_sensors:
  - { before: form.start_date - 1d, if: "!state.closed", do: notify([assignee, subject], tpl.urgent) }

subscriptions:
  - { topic: leave.approved, consumer: role(hr_ops), mode: ACT, sla: 8h, channel: [inapp] }
  - { topic: leave.approved, consumer: field(handover_to), mode: INFORM, channel: [teams] }
  - { topic: ticket.sla.breached, consumer: channel(teams:#hr-alerts), mode: INFORM, digest: hourly }
  - { topic: leave.risk.high, consumer: role(head_of_unit), mode: INFORM }
```

---

## 11. Checks required before publishing the config

| # | Rule | Reason |
|---|---|---|
| V1 | Exactly one Start; every node can reach at least one End | No ticket gets stuck |
| V2 | Each decision of a Human node is tied to exactly one edge | Approvers never click into a dead end |
| V3 | Every node has a `default` edge or guards that cover every case | Tokens never get stuck |
| V4 | Backward edges point only to ancestor nodes and have `max_returns` | Prevents infinite loops |
| V5 | No path to `End (Approved)` that skips a Human node | AI does not approve on its own |
| V6 | An agent has no tool on the system's banned list | Safety |
| V7 | Every ACT subscription has a live consumer and an SLA | No orphaned tasks |
| V8 | A Human node with required fields gives that person access to those fields | No blind approvals |
| V9 | Sensors have a repeat limit | Avoids notification spam |
| V10 | Simulate at least 3 scenarios (straight through, returned, overdue) to End | Test before real use |

---

## 12. Impact on the configuration UI

| Screen | Change from the current prototype |
|---|---|
| Approval flow | Changes from a list of steps to a **graph canvas**: drag-and-drop nodes, connect edges, backward edges shown dashed |
| Node properties | Tabs: Assignee · Decisions and edges · Field permissions · SLA and Sensor · Notification hooks · Tag. Agent nodes also have Instruction · Tools · Result |
| Edge properties | Triggering decision, guard, priority, direction, `on_edge` hook, tag |
| New screens: Tag and Subscription | Tag catalogue, subscription list by topic, ACT/INFORM mode |
| Simulation | Run the token step by step on the graph; choose the decision at each node; view events and recipients |
| Version | Compare two versions of the graph (nodes added, removed, changed) and choose `in_flight_policy` |

---

## 13. Open questions

- [ ] Should agents get `ROUTE` mode, or only `ADVISORY` in the early phase?
- [ ] When a running ticket is `MIGRATE`d to a new version, who approves the node mapping table?
- [ ] Should the topic bus use real Kafka, or an outbox table in the database for the early phase?
- [ ] Can people outside the flow (INFORM consumers) open ticket details, or only see the notification content?
- [ ] What is the default `max_returns` limit? Who takes over when it is exceeded?
- [ ] Can subsidiary HR create their own tags and subscriptions, or only group HR?
