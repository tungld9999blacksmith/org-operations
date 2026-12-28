# Frontend Technical Specification — Ticket inbox (P-ONB-09/10)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) |
| Screen | `P-ONB-09` Ticket inbox, `P-ONB-10` Ticket details; Assignee block on `P-ONB-03`, `D-ONB-03` Create ticket |
| Route | `/tickets`, `/tickets/:ticketId` |
| Version | `v1.0` |
| Status | `Draft` |
| Related API | [completeTicket](uk-002-sprint-3-spec.api.md), [openapi.yaml](../api/openapi.yaml) |
| Last Updated | `2026-11-22` |

Current state: `features/onboarding/pages/ticket-inbox-page.tsx` (mock), `process-engine/components/owner-block.tsx`, `ticket-drawer.tsx`.

---

# 2. Screen Overview

## 2.1 Purpose

The back office views, responds to, and completes onboarding tickets; HR assigns owners.

## 2.2 Entry Points

| Entry | Condition |
|---|---|
| Menu "Ticket inbox" | Role `SUPPORT_STAFF`, `SUPPORT_LEAD` |
| Link in the ticket email | Opens `/tickets/:id` (sign in first) |
| Assignee block P-ONB-03 | HR, selects the ticket code |

## 2.3 Exit Points

Breadcrumb to `/tickets`; a ticket out of scope → empty state.

## 2.4 Preconditions

Signed in; has at least one of the roles above or `ONB_HR`.

---

# 3. UI Structure

## 3.1 Layout

```text
┌ Tabs: Mine | Department (department lead)   Filter: Needs response · In progress · Done ┐
├──────────────── card list ─────────────────┬──────────── details ────────────────────┤
│ [status badge] [time badge] title          │ Time · location · accept by           │
│ process · due date                         │ HR description · Per-person table (asset codes) │
│                                            │ Required outcomes (checkbox)           │
│                                            │ History · [Accept][Decline][...]       │
└────────────────────────────────────────────┴──────────────────────────────────────┘
```

## 3.2 Screen Layout Notes

From `lg` two columns; below `lg` details open as a separate page `/tickets/:id`.

---

# 4. Component Specification

## 4.1 TicketList

| Property | Value |
|---|---|
| Data Source | `listMyTickets?scope=mine|dept&status=` (`useMyTickets`) |
| Visibility | Tab "Department" only with `SUPPORT_LEAD` |

### Behavior

Select a card → selects the ticket (URL `/tickets/:id`). The count on each filter comes from `meta.counts`.

## 4.2 TicketDetail actions

| Status | Viewer | Buttons |
|---|---|---|
| `PENDING` | recipient | Accept, Decline |
| `SENT` | department lead | Assign (select a member) |
| `ACCEPTED`/`DEPT_ASSIGNED` | assignee / department lead | Update progress, Complete |
| `DONE`/`DECLINED` | everyone | No buttons |

### Validation

- Decline: reason 1–500 characters.
- Complete `PROVISION`: one asset code input per person, no duplicates.

### UI Error

Error at the code input (by `violations[].target = person:{id}`).

## 4.3 OwnerBlock (P-ONB-03)

Select Department / Person; for Person: list `listAssigneeAvailability` (free/busy); selecting a busy person → M-ONB-04 → sends `assignStep { confirmBusy: true }`. "Create ticket" opens D-ONB-03 (`createStepTicket`, option `sendEmail`).

## 4.4 OutcomeList

Checkbox to mark as done (`completeOutcome`); HR also sees "Reopen" (`reopenOutcome`). Outcomes marked on behalf show "Marked by HR".

---

# 5. User Interaction

## 5.1 Interaction Flow

```mermaid
sequenceDiagram
    actor S as Support person
    participant UI as TicketDetail
    participant API as /api/v1
    S->>UI: Accept
    UI->>API: POST /tickets/execution/{id}/accept
    API-->>UI: ExecutionTicket ACCEPTED
    S->>UI: Tick an outcome
    UI->>API: POST /onboarding/outcomes/{id}/complete
    S->>UI: Enter codes, Complete
    UI->>API: POST /tickets/execution/{id}/complete
    alt 422
        API-->>UI: violations
        UI-->>S: Error at the code input or outcome
    else 200
        API-->>UI: DONE
        UI-->>S: Toast, card moves to "Done"
    end
```

## 5.2 Interaction Table

| Action | API | UI |
|---|---|---|
| Accept | `acceptTicket` | Badge changes, toast |
| Rejected | `declineTicket` | Reason dialog |
| Assign | `dispatchTicket` | Member select |
| Update | `postTicketProgress` | Written to the history |
| Complete | `completeTicket` | Asset code dialog for issuing tickets |

---

# 6. State Management

- Query keys: `['tickets', scope, status]`, `['tickets', id]`.
- Mutation succeeds: `setQueryData` ticket, invalidate the list; when viewed from P-ONB-03, invalidate `['onboarding','process',processId]`.
- Local dialog state.

---

# 7. API Integration

## 7.1 Load

`listMyTickets` on mount/tab change; the details come from the list element (openapi does not have `getTicket`; add it if direct opening from the email link is needed — FE-ONB-002-Q2). Loading: card skeletons. Error: MessageBar + Try again.

## 7.2 Complete

Request `{ assetCodes, note }`, header `Idempotency-Key`. 422 → map `violations`; 409 → "The ticket has changed" + reload.

---

# 8. Client-side Validation

| Field | Rule | Message |
|---|---|---|
| Decline reason | 1–500 | "Enter a decline reason" |
| Asset code | `^[A-Z0-9-]{1,50}$`, no duplicates | "Invalid code" / "Duplicate code" |
| Progress | 1–1000 | "Enter the content" |

---

# 9. Loading States

List: 5 skeleton cards. Button being sent: loading, the other action buttons of the ticket are locked.

---

# 10. Empty States

| Condition | UI |
|---|---|
| No tickets in the filter | "No tickets need a response" |
| No ticket selected (desktop) | "Select a ticket to view" |

---

# 11. Error States

| HTTP / errorCode | UI |
|---|---|
| 400 `VALIDATION_FAILED` | Error at the field |
| 403 `ACCESS_DENIED` | Toast "You are not assigned to this ticket" |
| 404 | Empty state |
| 409 `TICKET_ALREADY_CLOSED` | MessageBar, reload |
| 422 `ASSET_CODE_REQUIRED` | Error at the code input |
| 422 `OUTCOMES_OPEN` | MessageBar lists the open outcomes |
| 409 `ASSIGNEE_BUSY` (OwnerBlock) | Opens M-ONB-04 |

---

# 12. Error Handling

Keep the entered data on error; GET retries twice; mutations do not retry automatically.

---

# 13. Navigation

| Route | Page |
|---|---|
| `/tickets` | `TicketInboxPage` |
| `/tickets/:ticketId` | `TicketInboxPage` (selected) |

---

# 14. Permission / Visibility

| Role | Behavior |
|---|---|
| `SUPPORT_STAFF` | Mine tab |
| `SUPPORT_LEAD` | Adds the Department tab, Assign |
| `ONB_HR` | View ticket details from the process; no Accept/Complete buttons |

---

# 15. Responsive / Device Behavior

Mobile: list → details page; the action buttons stick to the bottom. Desktop: two columns.

---

# 16. Accessibility

Badges have an icon + text; dialog focus trap; the list is a `listbox` with keyboard navigation.

---

# 17. Analytics / Tracking

None.

---

# 18. Acceptance Criteria

- **AC-01** The recipient sees the new ticket in "Needs response" with the accept-by time.
- **AC-02** Decline without a reason: the confirm button is disabled.
- **AC-03** Completing an issuing ticket with a missing code: error at the input of the right person.
- **AC-04** The department lead assigns: the ticket moves to "Mine" of the selected person.

---

# 19. Technical Notes

```text
features/tickets/            (new, split from onboarding because Offboarding shares it)
├── api/queries.ts     useMyTickets, useTicket
├── api/mutations.ts   useAcceptTicket, useDeclineTicket, useDispatchTicket,
│                      usePostTicketProgress, useCompleteTicket
├── components/ticket-card.tsx, ticket-detail.tsx, complete-dialog.tsx
└── pages/ticket-inbox-page.tsx  (moved from features/onboarding)
```

---

# 20. Open Questions

| ID | Question |
|---|---|
| FE-ONB-002-Q2 | Add `GET /tickets/execution/{ticketId}` for the email link? Proposal: yes. |
| FE-ONB-002-Q1 | In-app notification (bell) or only email for new tickets? V1: email + a menu badge count. |

---

# 21. Related Documents

[FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) · [ENT-TKT-001](uk-002-sprint-3-spec.entity.md) · [07-folder-structure](../07-folder-structure.md)

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |
