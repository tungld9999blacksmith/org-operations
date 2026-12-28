# M3 — Ticket handling: connection to the HR management business group

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md)

This document does **not** rewrite the ticket spec. Sources: [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) (final version) and [01-brainstorm-v1.md](../../Ai-Ticket-Agent/01-brainstorm-v1.md).

## 1. Summary of ticket spec v2.0

| Item | Content |
|---|---|
| Scope | 3 use cases: leave tickets · overtime and attendance · recruitment requests |
| Use case | UC-01…UC-07 |
| User story | US-01…US-14 |
| Business rule | BR-01…BR-08 |
| Shared platform | Configurable approval flow · shared approval inbox · reminder at 24 hours, escalation at 48 hours · delegation · audit log |
| AI principles | AI-1…AI-5: AI drafts, does not send, does not approve; figures are calculated by code; runs with the user’s permissions; labeled and logged; masks sensitive data |

## 2. What Onboarding and Offboarding reuse

| Ticket platform component | Used for |
|---|---|
| Configurable approval flow | Approving resignation requests (UC-OFB-01) |
| Shared work inbox, assignment by department | Back-office execution tickets |
| Reminder at 24 hours, escalation at 48 hours | Every onboarding and offboarding task (BR-ONB-07) |
| Delegation | Manager absent during onboarding |
| Audit log | Every action on a case |
| AI principles AI-1…AI-5 | The whole group |

## 3. Additions needed in the ticket platform

Spec v2.0 only has **approval tickets** (request – approve). Onboarding/Offboarding also need **execution tickets** (assign – do – confirm), matching UC-34 "Accept and complete work after approval" in brainstorm v1, section 13.3.

| # | Addition | Description |
|---|---|---|
| T-01 | Type "execution ticket" | No approval step. Status: New → Accepted → In progress → Completed / Returned. Assigned to a **department queue**, one assignee |
| T-02 | Child tickets belong to a case | The ticket is linked to an onboarding/offboarding case; when the case is cancelled, child tickets are closed with it |
| T-03 | Due by milestone | The due date is calculated from D0 or LWD; when the milestone changes, the due date changes |
| T-04 | Required result fields | For example asset ID, account name, card number; written to the Asset ledger |
| T-05 | Execute at a scheduled time | An account lock ticket can only be carried out at the specified time |
| T-06 | New approval tickets | Resignation request; (later) end-of-probation review, candidate no-show report — already in brainstorm v1, sections 10.1, 10.2 |

List of execution tickets: see [Onboarding task catalog](../onboarding/02-checklist-catalog.md) (rows with "Ticket") and [Offboarding checklist](../offboarding/01-requirements.md#8-template-checklist).

## 4. Differences to settle

| # | Difference | Between | Proposal |
|---|---|---|---|
| L-01 | Creating tickets from a sentence (US-04, flow 4.3) | Spec v2.0 (11/11) ↔ Meeting 15/11: "ticket creation by chat is replaced by forms" | Drop sentence input; keep AI suggestions **in the form** (suggest the leave type, fill in from attached documents). Tùng must confirm (Q-10) |
| L-02 | Status names | CLAUDE.md has 6 ticket statuses; execution tickets need "Accepted", "Completed", "Returned" | Extend the status table before building the UI |
| L-03 | Scope "3 agreed use cases" | Spec v2.0 ↔ this group adds resignation requests and execution tickets | Recorded as a scope extension for a later version of the ticket spec |

## 5. Microsoft Teams channel

[teams-channel.md](teams-channel.md): create tickets, approve, consent to overtime, confirm tickets HR created on someone’s behalf and accept back-office work directly in Teams. Contains UC-TEAMS-01…07, US-TEAMS-01…16, BR-TEAMS-01…11. Teams is a channel for forms and notifications, not an AI chat; Q-21 must be settled.

## 6. Prototype

[prototype/ticket-management.html](prototype/ticket-management.html): open it directly in a browser, no installation needed. Built with the design set `design/ui-ux` (Fluent 2, violet and sapphire).

| Screen | Visible to | Based on |
|---|---|---|
| My tickets | Every role | Leave balance, monthly/yearly overtime; status filter; detail drawer, cancel ticket |
| Create ticket | Every role (recruitment: Manager only) | UC-01…04, US-01…03, 06, 09, 11…13; BR-01…05, 07, 08; AI suggestions in the form (L-01) |
| Approval inbox | Manager | UC-05, US-05, 10; bulk approval, AI flags, rejection requires a reason |
| Department task | IT | T-01…T-05: Accept → Start → Complete (result required) / Return |
| Close attendance period | C&B | UC-07, BR-09, BR-10 |

Change the role with the "View as role" box in the header; the moon button switches light/dark mode. Data is sample data and is not saved when the page reloads.
