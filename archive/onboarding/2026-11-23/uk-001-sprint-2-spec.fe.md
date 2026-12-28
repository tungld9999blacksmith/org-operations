# Frontend Technical Specification — Edit onboarding process (P-ONB-03)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) Prepare and publish a process |
| Screen | `P-ONB-03` Edit process (with `M-ONB-01` create process on `P-ONB-02`, `M-ONB-03` publish errors) |
| Route | `/onboarding/processes/:processId` |
| Version | `v1.0` |
| Author | Project owner |
| Status | `Draft` |
| Related PRD | [onboarding-prd.md](../../onboarding-prd.md) |
| Related User Flow | [04-information-architecture](../04-information-architecture.md) (TF US-ONB-18, 29) |
| Related API | [uk-001-sprint-2-spec.api.md](uk-001-sprint-2-spec.api.md), [openapi.yaml](../api/openapi.yaml) |
| Last Updated | `2026-11-22` |

Current state: the screen is built in React with sample data (`features/onboarding/pages/process-editor-page.tsx` → `features/process-engine/components/process-editor.tsx`). This spec describes how the real API is connected in Sprint 2.

---

# 2. Screen Overview

## 2.1 Purpose

HR prepares the whole onboarding plan of a batch on one screen and publishes it.

## 2.2 Entry Points

| Entry Point | Condition | Action |
| --- | --- | --- |
| P-ONB-02 Process list | Select a row | Opens `/onboarding/processes/{id}` |
| M-ONB-01 Create process | Created successfully | Navigates to the new process |
| P-ONB-04 Case | Press "Open process" | Opens the process of the case |

## 2.3 Exit Points

| Condition / Action | Destination |
| --- | --- |
| Breadcrumb "Process onboarding" | `/onboarding/processes` |
| Process does not exist (404) | Empty state "Process not found:" + link to the list |
| Not signed in | OIDC login, back to the previous route |

## 2.4 Preconditions

- The user has the role `ONB_HR` (edit) or `ONB_HR_ADMIN` (view only).

---

# 3. UI Structure

## 3.1 Layout

```text
┌ Header: breadcrumb · name (input) · status badge · type · D0 (date) · N working days left    ┐
│                                   [View as new hire] [Save draft] [Publish|Update]          │
├──────────────────────────────────────────────┬──────────────────────────────┤
│ Preparation checklist (collapsible, progress, overdue)│ Document library (import/export) │
│ Step timeline (stepper by group)              │ Assistant (hidden if Q-27 drops chat) │
│ Step details (form, assignee, outcomes)       │                                  │
└──────────────────────────────────────────────┴──────────────────────────────┘
```

## 3.2 Screen Layout Notes

- Grid `xl:grid-cols-[minmax(0,1fr)_360px]`; below `xl` the right column moves to the bottom.
- Exactly one primary button (violet): "Publish" (DRAFT) / "Update the" (RUNNING).

---

# 4. Component Specification

## 4.1 Process header

| Property | Value |
| --- | --- |
| Component | `ProcessEditor` header |
| Data Source | `GET /onboarding/processes/{id}` (`useProcess`) |
| Disabled When | The role is not `ONB_HR` |

### Behavior

- Rename: saved when you press "Save draft" (`updateProcess`, with `version`).
- Change D0: confirmation dialog "Move every open due date?" then call `changeProcessStartDate`.

### Validation

- D0 > today (server time returned in the header `Date`; the client only does a preliminary check).

### UI Error

- Error at the D0 field: "Select a date after today".

## 4.2 Step timeline

| Property | Value |
| --- | --- |
| Component | `StepTimeline` |
| Data Source | `process.steps[]` (already has `dueAt`, `timeStatus`, `ownerStatus`) |
| Visibility | Always |

### Behavior

- Groups Initial steps / Before the first day / First day / First week by `phase`, `dayOffset`.
- Step circle: color by `ownerStatus` (ok / waiting / needs attention) with a dot; "!" red when `timeStatus = OVERDUE`.
- Keyboard: `role=tablist`, left/right arrows, Home/End.

## 4.3 Step details

| Property | Value |
| --- | --- |
| Component | `StepDetails` |
| Data Source | the selected step |

### Behavior

- Edit the title, date (offset), start/end time, "Task with a deadline", location, new hire tasks → `updateStep` (debounce 600 ms or on blur; with `version` of the process).
- Turn on "values per person" → per-person value table → `setStepVariants`.
- Delete a step → confirmation dialog → `deleteStep` (DRAFT only).

### Validation

- A location is required before publishing (a yellow warning shows at the field when it is empty).
- End time > start time.

## 4.4 Prep checklist

| Property | Value |
| --- | --- |
| Component | `PrepChecklist` |
| Data Source | `process.prepTasks[]` |

### Behavior

- Add a task → `createPrepTask`; tick → `updatePrepTask {done:true}`; "Not applicable" opens the required reason input.

## 4.5 Publish button + M-ONB-03

| Property | Value |
| --- | --- |
| Component | `Button` + `Dialog` |
| Visibility | `ONB_HR` |

### Behavior

- Press → `publishProcess`. 422 → opens `M-ONB-03` that lists `violations[]`; selecting a row → selects the step `step:{id}` or opens the person drawer `person:{id}`.

---

# 5. User Interaction

## 5.1 Interaction Flow

```mermaid
sequenceDiagram
    actor HR
    participant UI as ProcessEditor
    participant Q as TanStack Query
    participant API as /api/v1
    HR->>UI: Open the page
    UI->>Q: useProcess(id)
    Q->>API: GET /onboarding/processes/{id}
    API-->>Q: ProcessDetail
    HR->>UI: Edit a step
    UI->>Q: useUpdateStep().mutate
    Q->>API: PUT .../steps/{stepId}
    API-->>Q: Step
    Q-->>UI: update the process cache
    HR->>UI: Publish
    UI->>Q: usePublishProcess().mutate
    Q->>API: POST .../publish
    alt 422
        API-->>UI: violations
        UI-->>HR: M-ONB-03
    else 200
        API-->>Q: ProcessDetail RUNNING
        UI-->>HR: Toast "Published"
    end
```

## 5.2 Interaction Table

| User action | UI response | API |
|---|---|---|
| Open the page | Skeleton, then content | `getProcess` |
| Edit a step field | Saves in the background, indicator "Saved" | `updateStep` |
| Add new hire | New hire drawer | `addProcessPeople` |
| Change D0 | Confirm, the timeline is redrawn | `changeProcessStartDate` |
| Publish | Button loading; toast or M-ONB-03 | `publishProcess` |

---

# 6. State Management

## 6.1 State Model

- Server data: TanStack Query, key `['onboarding','process',id]`.
- Local UI state: selected step (`selectedStepId`, kept in the URL `?step=`), open drawer, form draft.
- Remove `onbProcessStore` (mock) for this screen — TD-04.

## 6.2 State Fields

| Field | Source | Note |
|---|---|---|
| `process` | Query | Contains `version` |
| `selectedStepId` | URL search param | Default: the first open step |
| `dirty` | Form | Warn when leaving the page with unsaved changes |

---

# 7. API Integration

## 7.1 Load process

### Trigger

Mount route.

### Mapping

`ProcessDetail` → `Process` (UI types in `process-engine/types.ts`): `startDate → anchorDate`, `steps[].dayOffset → offset`, `ownerStatus` → `owner.state` (`PENDING`→`pending`, `SENT`→`sent`, …).

### Loading

Skeleton header + 6 step circles.

### Success

Display; select the step from the URL.

### Failure

404 → empty state; 403 → "No permission"; other errors → error MessageBar + "Retry".

## 7.2 Update step

### Trigger

Blur / debounce.

### Request Mapping

Send the whole `StepWrite` of the step (PUT) with `version` process (header `If-Match` or the field `version` per the contract).

### Success

Overwrite the step in the cache; update `version`.

### Failure

409 → MessageBar "The process has just been updated" + button "Upload again"; 400 → error at the field.

## 7.3 Publish

### Trigger

Press "Publish".

### Request Mapping

No body; header `Idempotency-Key` (a new UUID for each press).

### Success

Replace the cache with `ProcessDetail`; invalidate `['onboarding','processes']`; success toast.

### Failure

422 → M-ONB-03; 409 `CASE_ALREADY_OPEN` → MessageBar names the duplicate person; 403 → error toast.

---

# 8. Client-side Validation

## 8.1 Validation Rules

| Field | Rule | Message |
|---|---|---|
| Process name | 1–200 characters | "Enter the process name" |
| D0 | > today | "Select a date after today" |
| End time | > start time | "The end time must be after the start time" |
| Not applicable reason | required | "Enter a reason" |

## 8.2 Validation Timing

On blur and when saving/publishing. The client only supports UX; the backend is the source of truth.

---

# 9. Loading States

## 9.1 Initial Loading

### Condition

First query.

### UI

Skeleton; the breadcrumb is not blocked.

## 9.2 Submit Loading

### Condition

Publishing / changing D0.

### UI

The button shows the loading state and the primary button is locked; the other fields stay readable.

---

# 10. Empty States

## 10.1 Process without new hires

### Condition

`people.length = 0`.

### UI

The card "No new hires yet" in the New hire documents step + the button "Add new hire".

### Action

Opens the add person drawer.

---

# 11. Error States

## 11.1 General Error

Error MessageBar at the top of the page with `detail` from ProblemDetails and the code `traceId` collapsed.

## 11.2 Error Mapping

| HTTP / errorCode | UI |
|---|---|
| 400 `VALIDATION_FAILED` | Error at the field by `errors` |
| 403 `ACCESS_DENIED` | Toast "You do not have permission for this action" |
| 404 `RESOURCE_NOT_FOUND` | Empty state |
| 409 `BUSINESS_CONFLICT` | MessageBar + "Upload again" |
| 409 `CASE_ALREADY_OPEN` | MessageBar names the person and the open process |
| 422 `PUBLISH_VALIDATION_FAILED` | M-ONB-03 |
| 500 | MessageBar + `traceId` |

---

# 12. Error Handling

## 12.1 Field-level Error

Shown below the field, `aria-invalid`, focus the first invalid field.

## 12.2 Screen-level Error

MessageBar; the data being entered is not lost.

## 12.3 Retry Behavior

GET queries retry twice on network/5xx errors; mutations do not retry automatically.

---

# 13. Navigation

## 13.1 Routes

| Route | Page |
|---|---|
| `/onboarding/processes` | `ProcessListPage` |
| `/onboarding/processes/:processId` | `OnbProcessEditorPage` |

## 13.2 Navigation Rules

### Success

Stay on the page after publishing.

### Authentication Required

Redirect to OIDC, keep `returnUrl`.

### Back Action

Unsaved changes → ask for confirmation.

---

# 14. Permission / Visibility

## 14.1 Role-based Behavior

| Role | Behavior |
|---|---|
| `ONB_HR` | Full access to the screen |
| `ONB_HR_ADMIN` | View only; Publish and Save draft are hidden; fields are read-only (except new hire information) |
| Other | The route is blocked by `RequireRole` → EmptyState "No permission" |

---

# 15. Responsive / Device Behavior

## Mobile

Editing on a phone is not supported (HR screen); show a message to use a computer.

## Tablet

One column; the timeline scrolls horizontally.

## Desktop

Two columns from `xl` (≥ 1280 px).

---

# 16. Accessibility

- Every status shows an icon + text (NFR-ACC-001).
- The stepper uses `role=tablist`, visible focus (sapphire).
- Dialogs have a title, a focus trap, and close with Esc.

---

# 17. Analytics / Tracking

No user analytics are collected in V1; only server logs.

---

# 18. Acceptance Criteria

## AC-01 — Publish successfully

**Given** a valid DRAFT process **When** Publish is pressed **Then** the badge changes to "Running", the button becomes "Update the", a success toast shows, and the process list is updated on return.

## AC-02 — Publish with errors

**Given** a step without a location **When** Publish is pressed **Then** M-ONB-03 shows the error; selecting it goes to the step and focuses the Location field.

## AC-03 — Change D0

**Given** a RUNNING process **When** D0 is changed and confirmed **Then** the step date labels and the time badges update to the data returned by the backend.

## AC-04 — View only

**Given** `ONB_HR_ADMIN` **When** the screen opens **Then** the Publish and Save draft buttons are not visible.

---

# 19. Technical Notes

## Frontend Stack

React 19, TypeScript, Vite, Tailwind v4, shadcn (base-ui), React Router 7, TanStack Query, zod (ADR-001).

## Component Structure

```text
features/process-engine/
├── api/queries.ts       useProcess
├── api/mutations.ts     useUpdateProcess, useChangeProcessStartDate, usePublishProcess,
│                        useCreateStep, useUpdateStep, useDeleteStep, useSetStepVariants,
│                        useCreatePrepTask, useUpdatePrepTask
├── components/process-editor.tsx (exists) …
└── mappers.ts           ProcessDetail ↔ Process (UI)
features/onboarding/pages/process-editor-page.tsx
```

## Implementation Notes

- Request/response types are imported from `services/api-types.ts` (generated from OpenAPI).
- `ProcessConfig` of Onboarding stays the same; `update(fn)` currently is replaced by specific mutations.

---

# 20. Open Questions

| ID | Question |
|---|---|
| FE-ONB-001-Q1 | Keep the Assistant block in the right column (Q-27)? If dropped, replace it with the button "Check the plan". |
| FE-ONB-001-Q2 | Auto-save each field or save only when pressing "Save draft"? The spec chooses auto-save for steps and manual save for name/D0. |

---

# 21. Related Documents

[FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) · [API publishProcess](uk-001-sprint-2-spec.api.md) · [07-folder-structure](../07-folder-structure.md) · [04-information-architecture](../04-information-architecture.md)

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |
