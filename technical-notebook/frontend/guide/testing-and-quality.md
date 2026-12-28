# Frontend testing and quality

This document describes what is checked automatically, what is not, and the checklist before committing.

## 1. Status

| Item | Present | Notes |
|---|---|---|
| ESLint (`npm run lint`) | Yes | Rules for JavaScript, TypeScript, hooks, Fast Refresh, folder boundaries |
| Type check (`npx tsc -b`) | Yes | Strict, no unused |
| Build (`npm run build`) | Yes | `tsc -b` then `vite build` |
| Unit test | **Not yet** | No framework yet; `hrm-web/CLAUDE.md` says so |
| Component test | **No** | |
| E2E | **No** | The folder `tests/e2e/` at the EV Care root does not exist in HRM |
| Automated accessibility check | **No** | Only a manual checklist (section 4) |

Checked at the time of writing: `npx eslint .` and `npx tsc -b` both exit with code 0.

## 2. Check before committing

Run in this order, from `hrm/src/hrm-web`:

```powershell
npm run lint
npx tsc -b
npm run build
```

- `lint` errors: fix them by the message. Turn a rule off only with `eslint-disable` and a reason written next to it.
- `tsc` errors: fix the type; do not use `as any` to skip them.
- `build` fails after `tsc` passes: usually a wrong import path or a missing asset.

If you edited `package.json`, also check `npm ci` to be sure that the lock file matches (the same condition the Docker build uses).

## 3. Manual check in the browser

Run `npm run dev`, open `http://localhost:5173`. Check **both modes** if the screen calls the API (`VITE_API_MODE=mock` and `http`).

| Item | Check |
|---|---|
| Navigation | Every route in `routes.ts` opens; an unknown route redirects to `/onboarding` |
| Lazy load | The first navigation loads a chunk, with no console errors |
| Form | Validation errors appear right below the field and say how to fix them |
| Empty state | A list without data has an icon, title, one sentence, and a create button |
| API error | Simulate 409, 422, 500 (see section 5): correct message, the screen does not freeze |
| Date and time | `dd/mm/yyyy`, 24-hour time |
| Language | No Vietnamese strings left (except people’s names); names keep their diacritics |
| Responsive | Check at 1280px and 1366px; wide tables scroll in their own container |

To switch mode and reopen: `VITE_API_MODE` is read at startup, so you must restart Vite.

## 4. Accessibility checklist

From section 9 of CLAUDE.md:

- [ ] Every input has a `label` linked by `id`.
- [ ] Every interactive element has a visible `:focus-visible` state (provided by the tokens).
- [ ] Interactive targets are at least 36px high.
- [ ] Tab navigation follows the reading order; there is no focus trap outside modals.
- [ ] Icon-only buttons have an `aria-label`.
- [ ] Dynamic messages are in a region with `aria-live`.
- [ ] Status is not shown by color alone (icon and text are present).
- [ ] Text contrast is at least 4.5:1 (checked with a tool, not by eye).

## 5. Simulate API errors

While there are no automated tests, simulate errors as follows:

- **Mock mode**: temporarily edit the store in `services/` to return the state you need, then revert it before committing.
- **Http mode**: use real backend data and create the situation with another action (for example edit one process in two tabs to get a 409).
- **Browser**: DevTools → Network → "Block request URL" with `/api/v1/onboarding/processes/*` to try a network error.

## 6. Add tests (proposed, not installed)

When automated tests are needed, Vitest and Testing Library are proposed because they fit Vite:

```powershell
npm install -D vitest @testing-library/react @testing-library/user-event jsdom
```

Not installed. Before installing, record the decision in this document and add a script `"test": "vitest run"` to `package.json`. Test first:

1. Pure functions in `shared/lib/` (dates, time status, `normalize`).
2. TanStack Query hooks with a mocked `http` function.
3. Components with conditional logic (status badge, buttons by role).

Do not write tests for every pixel of the UI. Check the UI with section 3.

## 7. Common errors when checking

| Error | Cause | How to fix |
|---|---|---|
| `react-hooks/exhaustive-deps` | Missing dependencies of `useEffect`/`useMemo` | Add the dependency; if intentional, move the function out of the effect |
| `react-refresh/only-export-components` | A component file also exports a constant or function | Move it to another file (see [coding-conventions.md](coding-conventions.md) section 3) |
| `no-restricted-imports` | Cross-module imports, or imports from `shared/` upward | Move the shared part down into `shared/` or call it through the API |
| `TS6133: … is declared but its value is never read` | `noUnusedLocals` | Delete the variable, or use `_` for an unused parameter |
| `TS1484: … is a type and must be imported using a type-only import` | `verbatimModuleSyntax` | Use `import type` |
| The build passes but the screen is blank | Runtime error | Open the console; check the dynamic imports in `routes.ts` |
