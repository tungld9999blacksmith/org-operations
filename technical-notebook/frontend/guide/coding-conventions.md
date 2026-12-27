# Frontend coding conventions

This document contains the conventions for TypeScript and React code in `hrm/src/hrm-web`. UI rules (colors, tokens, ticket statuses, components, layout) are in [../../../CLAUDE.md](../../../CLAUDE.md) and [../../../src/hrm-web/CLAUDE.md](../../../src/hrm-web/CLAUDE.md); this document does not repeat them.

Principle: code must be accepted by ESLint and `tsc -b` . Run `npm run lint` and `npx tsc -b` before committing.

## 1. TypeScript

- **Strict mode**: `tsconfig.app.json` turns on `noUnusedLocals`, `noUnusedParameters`, `noFallthroughCasesInSwitch`, `erasableSyntaxOnly`. Do not use `any`; use `unknown` and then narrow the type.
- **Explicit type imports**: `verbatimModuleSyntax` is on, so an import used only as a type must be written `import type`.

  ```ts
  import type { Process, Step } from "@/shared/process-engine/types"
  ```

- **Do not use TypeScript enums** (`erasableSyntaxOnly`). Use a union of strings or an object `as const`.

  ```ts
  export type TimeStatus = "ON_TRACK" | "DUE_SOON" | "OVERDUE" | "DONE_ON_TIME" | "DONE_LATE"
  ```

  Values match the names in the API (SNAKE_UPPER), see [../../backend/guide/api.md](../../backend/guide/api.md).

- **Do not cast to hide an error**: `as` is used only with a reason and a short comment. Narrow the type instead when possible.
- **Non-null `!`**: only when you are sure (for example `document.getElementById("root")!` in `main.tsx`). Use an explicit check elsewhere.
- **Import paths**: use the alias `@/` (points to `src/`) for every internal import. Do not use `../../..`.

## 2. Import order

Group in this order, separated by a blank line:

1. External libraries: `react`, `react-router-dom`, `lucide-react`, `cn`…
2. Internal aliases `@/…`: component, hook, lib, config, mocks.
3. Type imports (`import type`) go in their matching group.

Real example, from `onboarding-dashboard-page.tsx`:

```ts
import * as React from "react"
import { Link, useNavigate } from "react-router-dom"
import { AlertTriangle, Check, Plus, Search } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { PageHeader } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"
```

## 3. Component React

- **Components are functions** with named exports. Do not use `React.FC`; declare the props type directly.

  ```tsx
  export function StatusBadge({ status }: { status: CaseState }) {
    return <span className="…">{label(status)}</span>
  }
  ```

- **One main component per file**, unless the helper components are internal and very small.
- **A file only exports components** (rule `react-refresh/only-export-components`). Constants, utility functions, and hooks go in other files. If another export is unavoidable, add `// eslint-disable-next-line react-refresh/only-export-components` right above that line, as `toast.tsx` does for `useToast`.
- **Props**: use meaningful names; use `children` for nested content; use `className` to accept extra classes, merged with `cn`.
- **Hooks go at the top of the component**, never in an `if`, a loop, or after a `return`. ESLint `react-hooks` checks this.
- **`useEffect` sparingly**: derived data is calculated during render, not kept in state. Events belong in handlers.
- **Lists**: `key` is a stable id, not the array index when the list can be reordered.

## 4. Naming

| Item | Convention | Example |
|---|---|---|
| Variable, function | camelCase | `fmtDate`, `caseStats` |
| Component, type, interface | PascalCase | `PageHeader`, `ProcessDetail` |
| Module constant | UPPER_SNAKE | `SOON_WORKING_DAYS`, `API_CONFIG` |
| Status value (string enum) | UPPER_SNAKE matching the API | `"ON_TRACK"` |
| Variable `boolean` | prefix `is`, `has`, `can`, `show` | `isOpen`, `showAi` |
| Event handler | `handle` + action | `handleSubmit` |
| File | kebab-case | `process-editor-page.tsx` |

One-letter variables (`d`, `s`) are only for short expressions (callback `map`, `filter`). Use full names elsewhere.

## 5. Colors and tokens

Do not write hex codes in components. Every color comes from a token in `styles/index.css`, used through the mapped Tailwind class.

| Use | Class | Variable |
|---|---|---|
| Page background, card background | `bg-bg2`, `bg-bg1` | `--bg1…4` |
| Primary and secondary text | `text-fg1`, `text-fg2`, `text-fg3` | `--fg1…3` |
| Divider border | `border-stroke2` | `--stroke2` |
| Input border, outline button | `border-stroke1` | `--stroke1` |
| Primary action (violet) | `bg-brand`, `hover:bg-brand-hover` | `--brand` |
| Selected item | `bg-brand-bg2`, `text-brand-fg` | `--brand-bg2`, `--brand-fg` |
| Information, AI, focus (sapphire) | `text-sapphire-fg`, `bg-sapphire-tint` | `--sapphire-*` |
| Success | `text-ok-fg`, `bg-ok-bg` | `--ok-*` |
| Warning | `text-warn-fg`, `bg-warn-bg` | `--warn-*` |
| Error | `text-err-fg`, `bg-err-bg`, `border-err-bd` | `--err-*` |

Quick rules (full version in CLAUDE.md):

- Violet is the primary action: only one primary button per screen. Other actions use `variant="outline"` or `"ghost"`.
- Errors use `err`, never violet or sapphire.
- Status is never shown by color alone: always with icon and text.

Text size follows the class `hrm-*` in `index.css`: `hrm-title2`, `hrm-title3`, `hrm-subtitle1`, `hrm-subtitle2`, `hrm-caption`. Do not set an arbitrary `text-[13px]` value.

## 6. Language

- Every displayed string is in English, in sentence case. People’s names keep their Vietnamese spelling, so fonts and search must support diacritics.
- Short sentences that start with a verb: "Submit for approval", "Reject", "Request more information".
- Error messages say what to do: "Select an end date after the start date."
- Dates `dd/mm/yyyy`, 24-hour time: use `fmtDate`, `fmtTime`, `fmtDayMonth` in `shared/lib/dates.ts`. Do not build date strings yourself.
- Numbers in tables and calendars: `font-variant-numeric: tabular-nums` (Tailwind class `tabular-nums`).
- No lorem ipsum. Sample data must follow HR workflows.

## 7. Accessibility (a11y)

- Every input has a `label` linked by `htmlFor`/`id`.
- Icon-only buttons must have an `aria-label`.
- Interactive targets are at least 36px high.
- Every interactive element has a visible focus state (`focus-visible`).
- Dynamic messages use a `aria-live`region, as in `ToastProvider` does.
- Keyboard navigation works in reading order.

## 8. Boundaries and data

- Do not `fetch` in a component. Use a hook (see [api-integration.md](api-integration.md)).
- Do not decide permissions or due dates in the frontend. Read them from the API (`timeStatus`, the caller’s permissions).
- Do not put secrets in `VITE_*`: these variables go into the bundle and can be read.
- Do not store personal data in `localStorage` or console logs. See [../../../backend/guide/security-pii.md](../../backend/guide/security-pii.md).

## 9. Error strings and handling

- An API error is an `ApiError` (`shared/api/problem-details.ts`). Use the `errorCode` to decide the message; do not match the string `detail`.
- A 422 error has `violations[]`: show each violation near the right field or step.
- A 409 error `BUSINESS_CONFLICT` (optimistic lock): reload the data, then tell the user.
- A 500 error: general message with the `traceId` for lookup.

Details and examples are in [api-integration.md](api-integration.md).

## 10. Comments

- Write comments in English.
- Write **why**, not **what**. A good name replaces a comment that describes an action.
- Mark items waiting for a decision with the code (Q-xx, TD-xx) used in the project documents.
