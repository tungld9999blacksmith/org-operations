# Frontend Technical Specification — Edit offboarding case (P-OFB-02)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md) |
| Screen | `P-OFB-02` Edit case; `M-OFB-01` Create case (on `P-OFB-01`); `M-OFB-02` Change LWD; `M-OFB-03` Publish errors |
| Route | `/offboarding/cases/:caseId?step=` |
| Version / Status | `v1.0` / `Draft` |
| Related API | [changeLastWorkingDay](uk-001-sprint-5-spec.api.md), [openapi.yaml](../api/openapi.yaml) |
| Last Updated | `2026-11-22` |

Current state: `features/offboarding/pages/case-editor-page.tsx` → `process-engine/components/process-editor.tsx` with `offboarding-config.ts` (mock). This spec connects the API.

---

# 2. Screen Overview

| Item | Value |
|---|---|
| Purpose | HR prepares, publishes, and tracks a leaving case around the LWD |
| Entry | P-OFB-01 (row / after creation), link from an approved leaving request |
| Exit | Breadcrumb `/offboarding`; 404 → empty state |
| Preconditions | `OFB_HR` |

---

# 3. UI Structure

```text
┌ Header: name · status badge · leaving reason · LWD [Change] · N working days left · Payment due [tag] ┐
│                                                       [Save draft] [Publish] [Close case]             │
├ Leavers (table: name, contract, earliest LWD, source, notice warning) ───────────┬ Document library   │
├ Step timeline: Before LWD · LWD · After LWD                                     │ Recovery summary   │
├ Step details: assignee, ticket, outcomes, recovery list / accounts to lock      │                    │
└─────────────────────────────────────────────────────────────────────────────────┴───────────────────┘
```

Share `ProcessEditor` (engine) with the Offboarding configuration: anchor label "LWD", step groups by negative/positive offset.

---

# 4. Component Specification

## 4.1 Header LWD

| Property | Value |
|---|---|
| Data | `case.lastWorkingDay`, `workingDaysToLwd`, `paymentDueDate`, `status` |
| "Change" | Shown in `DRAFT`, `RUNNING` |

## 4.2 PaymentDueTag (`components/payment-due-tag.tsx`)

| Condition (from backend `paymentTimeStatus` or calculated for display from the date the backend returns) | UI |
|---|---|
| More than > 3 working days left | Neutral "Payment due 20/01" |
| ≤ 3 | Warning "Payment due soon" |
| Past | Danger "Payment overdue" |

Do not calculate working days on the client — use the number the backend returns (BR-OFB-17). If openapi does not have `paymentTimeStatus`, add it to `CaseSummary` (FE-OFB-001-Q1).

## 4.3 M-OFB-02 Change LWD

- DatePicker (min = today), checkbox "An LWD earlier than the notice period has been agreed" (shown only when the date < max `earliestLwd` of the leaver — preliminary client check).
- Impact note: "Open due dates, the account lock time, and the payment due date will be recalculated."
- Confirm → `changeLastWorkingDay`.
- After success, if `busyAssignees.length > 0` → a warning MessageBar lists the busy people with links to the steps.

## 4.4 LeaverTable

Warning column: LWD < `earliestLwd` → badge "Notice period not met"; with an agreement → "Agreed".

## 4.5 Recovery list (in the recovery step details)

List from `listReturnItems`; condition `GOOD`/`DAMAGED`/`MISSING` read-only for HR (recorded in the ticket inbox, US-OFB-25).

---

# 5. User Interaction

```mermaid
sequenceDiagram
    actor HR
    participant UI as P-OFB-02
    participant API as /api/v1
    HR->>UI: Change LWD
    UI->>UI: M-OFB-02
    HR->>UI: Confirm
    UI->>API: POST /offboarding/cases/{id}/lwd
    alt 422 NOTICE_PERIOD_NOT_MET
        API-->>UI: violations
        UI-->>HR: Error in the modal, names the person, suggests ticking the agreement
    else 200
        API-->>UI: LwdChangeResult
        UI-->>HR: Header and timeline updated, busy people warning
    end
```

| Action | API |
|---|---|
| Open the page | `getOffboarding` |
No processes yet. Choose a type above to create one. `changeLastWorkingDay` |
| Add leaver | `addLeavers` |
| Publish | `publishOffboarding` |
| Edit steps, assignees, tickets | Shared engine APIs (Steps, Outcomes) |

---

# 6. State Management

Query `['offboarding','case',id]`; on success `changeLastWorkingDay` → `setQueryData(result.case)`, invalidate `['offboarding','cases']` and `['tickets']`. Local UI: modal, `?step=`.

---

# 7. API Integration

| API | Loading | Success | Failure |
|---|---|---|---|
| `getOffboarding` | Skeleton | Render | 404 empty, 403 "No permission" |
| `changeLastWorkingDay` | Modal button loading | Close the modal, toast "LWD changed" | 400 at the field; 409 MessageBar + Reload; 422 in the modal |
| `publishOffboarding` | Button loading | Toast | 422 → M-OFB-03 |

The LWD change request includes the `version` currently in the cache.

---

# 8. Client-side Validation

| Field | Rule | Message |
|---|---|---|
| LWD | ≥ today | "Select today or a later date" |
| Agreement | Must be ticked when the date < earliest LWD | "Confirm that this was agreed" (warning; the backend decides) |

---

# 9–10. Loading / Empty

Skeleton header + timeline. No leaver yet → card "Add leaver" (DRAFT).

---

# 11. Error States

| errorCode | UI |
|---|---|
| `VALIDATION_FAILED` | At the field |
| `ACCESS_DENIED` | Toast |
| `RESOURCE_NOT_FOUND` | Empty state |
| `BUSINESS_CONFLICT` | MessageBar + Reload |
| `NOTICE_PERIOD_NOT_MET` | In M-OFB-02, lists the people |
| `CASE_ALREADY_OPEN` | M-OFB-01: error at the leaver |
| `PUBLISH_VALIDATION_FAILED` | M-OFB-03 |

---

# 12. Error Handling

Keep the selected date on error; GET retries twice; mutations do not retry automatically.

---

# 13. Navigation

| Route | Page |
|---|---|
| `/offboarding` | `CaseListPage` (P-OFB-01) |
| `/offboarding/cases/:caseId` | `CaseEditorPage` (P-OFB-02) |

---

# 14. Permission

`OFB_HR` has full access; other roles are blocked by `RequireRole` .

---

# 15. Responsive

Same as P-ONB-03: desktop has two columns from `xl`; tablet one column; mobile shows a message to use a computer.

---

# 16. Accessibility

The payment due tag has an icon + text; modal focus trap; the DatePicker accepts keyboard input.

---

# 17. Analytics

None.

---

# 18. Acceptance Criteria

- **AC-01** Valid LWD change → the header (LWD, N days left, payment due date) and the step date labels change to the backend values without a page reload.
- **AC-02** 422 → the modal stays open and shows who has not met the notice period.
- **AC-03** An assignee is busy → a MessageBar lists them; selecting a name opens the step.
- **AC-04** Case `AWAITING_SETTLEMENT` → the button "Change" is hidden.

---

# 19. Technical Notes

```text
features/offboarding/
├── api/queries.ts      useOffboarding, useOffboardings, useReturnItems
├── api/mutations.ts    useCreateOffboarding, useChangeLastWorkingDay, usePublishOffboarding, useAddLeavers
├── components/payment-due-tag.tsx, change-lwd-dialog.tsx, leaver-table.tsx
├── mappers.ts          CaseDetail ↔ Process (engine), LWD = anchorDate
└── pages/case-editor-page.tsx
```

---

# 20. Open Questions

| ID | Question |
|---|---|
| FE-OFB-001-Q1 | Add `paymentTimeStatus` (TimeInfo) to `CaseSummary` so that the client does not calculate it? Proposal: yes. |

---

# 21. Related Documents

[FEAT-OFB-001](uk-001-sprint-5-spec.ff.md) · [07-folder-structure](../07-folder-structure.md) · [04-information-architecture](../04-information-architecture.md)

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |
