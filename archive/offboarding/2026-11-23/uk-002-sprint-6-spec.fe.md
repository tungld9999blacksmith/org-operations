# Frontend Technical Specification — Accept handover (P-OFB-07)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-OFB-002](uk-002-sprint-6-spec.ff.md) |
| Screen | `P-OFB-07` Accept handover; the preparation part is in the Handover tab of `P-OFB-06` |
| Route | `/handover` (inbox), `/my-offboarding?tab=handover` (preparation) |
| Version / Status | `v1.0` / `Draft` — waiting for D-OFB-04 for the details/link column |
| Related API | [respondHandoverItem](uk-002-sprint-6-spec.api.md) |
| Last Updated | `2026-11-22` |

Current state: `features/offboarding/pages/handover-page.tsx` (mock). Target: `features/handover/`.

---

# 2. Screen Overview

| Item | Value |
|---|---|
| Purpose | The recipient views the assigned items, responds to each item, and books a handover session |
| Entry | Menu "Receive handover" (shown when there are items), notification email |
| Preconditions | At least one item has been sent to the user |

---

# 3. UI Structure

```text
┌ Title: Accept handover · filter: Needs response | Questioned | Accepted ┐
├ Grouped by leaver: name · LWD · N days left · [Book handover session]  ┤
│  Item: [kind icon] title · status badge · time badge                  │
│            details / link (if allowed)                               │
│            [Confirm] [Question] [Return]                             │
│  Booked handover sessions                                            │
└──────────────────────────────────────────────────────────────────────┘
```

---

# 4. Component Specification

## 4.1 HandoverInbox

Data: `getMyHandoverInbox` → grouped by leaver.

## 4.2 HandoverItemRow

| Status | Buttons |
|---|---|
| `SENT` | Confirm, Question, Return |
| `QUESTIONED` / `RETURNED` | No buttons; shows the question/reason and "Waiting for the leaver" |
| `ACCEPTED` | No buttons; "Accepted at …" |

- "Ask back", "Return" opens an inline input (no modal), required, 1–1000 characters.
- `details`/`link` `null` → the details block is not shown (D-OFB-04). Links open in a new tab, `rel="noopener noreferrer"`.

## 4.3 ScheduleSessionDialog

Select start/end time, location, topic; shows the busy slots of both sides (`listAssigneeAvailability`); send `scheduleHandoverSession`.

---

# 5. User Interaction

```mermaid
sequenceDiagram
    actor R as Recipient
    participant UI as HandoverItemRow
    participant API as /api/v1
    R->>UI: Question + content
    UI->>API: POST /offboarding/handover/{id}/response
    alt 200
        API-->>UI: HandoverItem QUESTIONED
        UI-->>R: Row updated, toast "Question sent"
    else 409
        API-->>UI: BUSINESS_CONFLICT
        UI-->>R: "The item has just changed" + reload
    end
```

| Action | API |
|---|---|
| Open the page | `getMyHandoverInbox` |
| Confirm / Question / Return | `respondHandoverItem` |
| Book a session | `scheduleHandoverSession` |

---

# 6. State Management

Query `['handover','inbox']`; mutation succeeds → update the element in the cache (no optimistic update — server confirmation is needed). The input content stays in the local state of the row.

---

# 7. API Integration

| API | Success | Failure |
|---|---|---|
| `respondHandoverItem` | Replace the item in the cache; toast | 400 at the input; 403 toast; 409 MessageBar + reload |
| `scheduleHandoverSession` | Add the session to the group | 400 at the field; 409 `ASSIGNEE_BUSY` if the backend returns it → ask for confirmation |

---

# 8. Client-side Validation

| Field | Rule | Message |
|---|---|---|
| Question/return content | 1–1000 | "Enter the content" |
| End time | > start | "The end time must be after the start time" |

---

# 9–10. Loading / Empty

Skeleton with 3 groups. No items → "You have no handover items assigned".

---

# 11. Error States

| errorCode | UI |
|---|---|
| `VALIDATION_FAILED` | At the input |
| `ACCESS_DENIED` | Toast "You are not the recipient of this item" |
| `RESOURCE_NOT_FOUND` | Remove the row, toast |
| `BUSINESS_CONFLICT` | MessageBar + Reload |

---

# 13. Navigation

| Route | Page |
|---|---|
| `/handover` | `HandoverPage` |
| `/my-offboarding` | `LeaverPortalPage` (Handover tab) |

---

# 14. Permission

The menu shows only when the user has items (claim/endpoint `me` returns `isHandoverReceiver`). The manager views them through the tracker, not this page.

---

# 15. Responsive

Full mobile support (recipients often respond on their phone): one column, buttons stacked.

---

# 16. Accessibility

Badge with icon + text; inputs have labels; results are announced through `aria-live`.

---

# 18. Acceptance Criteria

- **AC-01** An item `SENT` has 3 buttons; press Confirm → "Accepted", the buttons disappear.
- **AC-02** Empty question → the send button is disabled.
- **AC-03** `details`/`link` null → no details block, no error.
- **AC-04** Mobile 375 px: all actions available without horizontal scrolling.

---

# 19. Technical Notes

```text
features/handover/
├── api/queries.ts     useMyHandoverInbox
├── api/mutations.ts   useRespondHandoverItem, useScheduleHandoverSession
├── components/handover-item-row.tsx, schedule-session-dialog.tsx
└── pages/handover-page.tsx
```

---

# 20. Open Questions

| ID | Question |
|---|---|
| D-OFB-04 | Show the details/link, or only the title + code? |
| FE-OFB-002-Q1 | Is there an endpoint `me` returns `isHandoverReceiver` to show the menu? Proposal: add it to `GET /me`. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |
