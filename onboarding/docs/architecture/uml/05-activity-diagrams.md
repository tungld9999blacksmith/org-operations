# Activity Diagrams — Onboarding

> Design status: TARGET V1 · Implementation status: PARTIAL (A1 backend implemented; A2–A5 NOT STARTED)

Business activities with decisions and parallel work. Drawn as flowcharts because Mermaid has no activity syntax; the swimlane (who acts) is the first word of each node. Rules are referenced by ID, not restated; owners are [business-rules.md](../../requirements/business-rules.md) and the feature specs.

## A1. Build and publish a process (UC-ONB-13, FEAT-ONB-001)

```mermaid
flowchart TD
    start([HR starts]) --> create["HR: create process from a template (single or batch)"]
    create --> people["HR: add new hires (manual, Excel/CSV import, OCR)"]
    people --> steps["HR: edit steps, times, places, per-person values"]
    steps --> owners["HR: assign each step to a department or a person"]
    owners --> preview["HR: preview as the new hire (M-ONB-02)"]
    preview --> publish["HR: click Publish"]
    publish --> check{"API: BR-ONB-16 checks pass and no open case for the same email (BR-ONB-01)?"}
    check -- no --> errors["API: return the list of problems (M-ONB-03)"] --> steps
    check -- yes --> tx["API, one transaction: status RUNNING · one case per person (PREPARING) · tickets for steps with owners · due dates from D0 + working days · outbox events"]
    tx --> notify["Outbox dispatcher: notify owners (after commit)"]
    notify --> stop([End: process running])
```

## A2. Handle an execution ticket (UC-ONB-03, UC-ONB-14, FEAT-ONB-002)

```mermaid
flowchart TD
    start([Ticket created]) --> kind{"Sent to a person or a department?"}
    kind -- person --> decide{"Assignee: accept?"}
    kind -- department --> lead["Lead: pick a member (dispatchTicket)"] --> work
    decide -- no --> decline["Assignee: decline with reason"] --> hr["HR: reassign the step"] --> kind
    decide -- yes --> work["Assignee: do the work, post progress"]
    decide -- no answer --> esc["Job: escalate after the accept due time (BR-ONB-17)"] --> decide
    work --> prov{"Issuance ticket (PROVISION)?"}
    prov -- yes --> codes["Assignee: enter asset codes per new hire (BR-ONB-05)"] --> done
    prov -- no --> done["Assignee: complete ticket"]
    done --> tx["API, one transaction: ticket DONE · asset ledger rows · linked outcomes done"]
    tx --> stop([End])
```

## A3. Submit and review documents (UC-ONB-04, 05, 06, FEAT-ONB-004)

```mermaid
flowchart TD
    start([New hire opens portal]) --> consent{"Consent recorded? (BR-DOC-01)"}
    consent -- no --> give["New hire: read and agree"] --> upload
    consent -- yes --> upload["New hire: photo or upload each document"]
    upload --> ocr["System: OCR (≤ 15 s, else background — NFR-PERF-01)"]
    ocr --> fields["New hire: check and correct extracted values"]
    fields --> all{"Every required document uploaded?"}
    all -- no --> defer["New hire: give a due date for missing items (BR-DOC-07)"] --> submit
    all -- yes --> submit["New hire: submit"]
    submit --> review["HR Admin: review fields with confidence and flags"]
    review --> ok{"Unresolved flags?"}
    ok -- yes --> supp["HR Admin: request supplement"] --> upload
    ok -- no --> accept["HR Admin: accept (BR-DOC-04)"]
    accept --> day1["HR Admin, on day 1: check originals (BR-DOC-05, 06)"]
    day1 --> stop([End: ORIGINAL_VERIFIED])
```

## A4. Reminder and escalation round (background job)

Schedule and idempotency key: [arc42 §8.15](../arc42/08-crosscutting-concepts.md#815-background-jobs). Lock: [redis-usage §4.1](../../../../architecture/redis-usage.md#4-uses-by-module).

```mermaid
flowchart TD
    start([Every 15 min]) --> lock{"Job: Redis lock acquired?"}
    lock -- no --> skip([Skip round])
    lock -- yes --> query["Job: read open outcomes, prep tasks, tickets with due_at in the past"]
    query --> each{"For each item: threshold reached? (24 h, 48 h, D0 - 2 working days — BR-ONB-07)"}
    each -- no --> next
    each -- yes --> sent{"Already in shared_reminder_log for (item, threshold)?"}
    sent -- yes --> next
    sent -- no --> tx["Job, one transaction: write reminder log row + outbox event"]
    tx --> next{"More items?"}
    next -- yes --> each
    next -- no --> release["Job: release lock"] --> stop([End])
```

## A5. Remove a new hire who does not join (UC-ONB-11, BR-ONB-12)

```mermaid
flowchart TD
    start([HR: Remove a new hire]) --> reason["HR: enter reason (confirmation modal)"]
    reason --> tx["API, one transaction: person REMOVED · case CANCELLED · open tickets closed · return tickets for issued assets · outbox events"]
    tx --> par{{"After commit, in parallel"}}
    par --> n1["Outbox: notify ticket owners"]
    par --> n2["Outbox: revoke temporary portal account (NFR-SEC-04)"]
    par --> n3["Job (daily): delete or anonymise the candidate's data after the retention period (NFR-PDP-02, Q-07)"]
    n1 --> stop([End])
    n2 --> stop
    n3 --> stop
```
