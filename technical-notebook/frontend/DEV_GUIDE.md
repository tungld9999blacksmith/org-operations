# DEV GUIDE — Frontend HRM (hrm-web)

Starting point for frontend developers: the index of guides and common tasks. Paths are relative to `hrm/technical-notebook/frontend/`. This set is the counterpart of [../DEV_GUIDE.md](../DEV_GUIDE.md) (backend).

## Table of contents

1. [Guide index](#1-guide-index)
2. [Install and run](#2-install-and-run)
3. [Add a new screen](#3-add-a-new-screen)
4. [Add a package](#4-add-a-package)
5. [Move a screen from mock to API](#5-move-a-screen-from-mock-to-api)
6. [Check before committing](#6-check-before-committing)

---

## 1. Guide index

| Document | Content |
|---|---|
| [guide/setup-and-commands.md](guide/setup-and-commands.md) | Requirements, `dev`/`build`/`lint`/`preview` commands, environment variables, proxy, running containers |
| [guide/project-structure.md](guide/project-structure.md) | Structure of `src/`, folder boundaries, where each kind of code goes |
| [guide/packages.md](guide/packages.md) | What each package is for, how it is used, and which packages are declared but not used yet |
| [guide/coding-conventions.md](guide/coding-conventions.md) | How to write code: TypeScript, React, naming, colour tokens, Vietnamese text, accessibility |
| [guide/api-integration.md](guide/api-integration.md) | Calling the backend: `http-client`, ProblemDetails, TanStack Query hooks, mock mode |
| [guide/testing-and-quality.md](guide/testing-and-quality.md) | Lint, type checks, test status, checklist |

UI rules (colors, tokens, ticket statuses, components, layout): [../../CLAUDE.md](../../CLAUDE.md) and [../../src/hrm-web/CLAUDE.md](../../src/hrm-web/CLAUDE.md). These two documents are the source of truth; the guides here do not copy them.

Architecture design: [ADR-001](../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) (React SPA) and [ADR-018](../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) (structure that mirrors the backend).

> Adding a new guide? Add a row to the table above and a link from [../README.md](../README.md).

---

## 2. Install and run

Details: [guide/setup-and-commands.md](guide/setup-and-commands.md).

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
npm install           # first time, or when package.json changes
npm run dev           # http://localhost:5173, proxies /api to hrm.api:5145
```

The backend must run first if `VITE_API_MODE=http`. The default is `mock` (sample data), which needs no backend.

---

## 3. Add a new screen

Example: the screen `P-ONB-XX` in the Onboarding module.

1. **Choose the folder**: `src/modules/onboarding/features/<feature-name>/presentation/<name>-page.tsx`. The feature name matches the function, in kebab-case. See [guide/project-structure.md](guide/project-structure.md).
2. **Write the page** as a React component with a named export `<Name>Page`. The page only calls hooks and renders; it does not call `fetch`.
3. **Declare the route** in `src/modules/onboarding/routes.ts` with `lazy: async () => ({ Component: ... })`, like the existing routes.
4. **Data**: at first take it from `mocks/` or a store (`services/`). When the API exists, replace it with a hook (section 5).
5. **Shared components** already exist in `src/shared/components/` and `src/shared/components/ui/`. Reuse them before writing new ones.
6. **Check**: `npm run lint`, `npx tsc -b`, open the screen in the browser in both mock and http modes.

Update the `docs/04-information-architecture.md` of the module if the new screen has a new code.

---

## 4. Add a package

1. First check in [guide/packages.md](guide/packages.md) whether a package already does this.
2. Install: `npm install <name>` (or `npm install -D <name>` if it is only used in development).
3. Use it in one feature first; do not move it to `shared/` until two places use it.
4. Update the table in `guide/packages.md`: purpose, where it is used, status.
5. Commit `package.json` and `package-lock.json` at the same time. The Docker build uses `npm ci`, so the lock file must match.

---

## 5. Move a screen from mock to API

Full process: [guide/api-integration.md](guide/api-integration.md). Summary:

1. Get the `operationId` and models from `openapi.yaml`. Generate models with `tools/api_sync` (never by hand): [../../tools/api_sync/README.md](../../tools/api_sync/README.md).
2. Write the call function in `modules/<module>/api/<resource>.api.ts` uses `http` from `shared/api/http-client.ts`.
3. Write the TanStack Query hook in `modules/<module>/hooks/` (`use<Resource>Query`, `use<OperationId>Mutation`).
4. In the page, replace the store calls with the hook; keep the page’s props and signature.
5. Handle errors with `ApiError` and `errorCode`, as described in the guide.
6. Run both modes `VITE_API_MODE=mock` and `http`.

---

## 6. Check before committing

```powershell
npm run lint
npx tsc -b
npm run build      # vite build needs Windows; see guide/setup-and-commands.md
```

Sections 2–6 of [guide/testing-and-quality.md](guide/testing-and-quality.md) have the full checklist (UI, accessibility, content).
