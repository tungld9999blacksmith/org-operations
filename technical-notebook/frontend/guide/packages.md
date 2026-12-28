# Frontend packages: what they are for and how to use them

This document lists every package in `hrm/src/hrm-web/package.json`, where it is really used, and its status. The status comes from searching for imports in `src/` at the time of writing. Update this table when you add or remove a package.

Status:

- **In use**: imported in `src/`.
- **Declared, not used**: present in `package.json` but never imported. Do not use it until there is a concrete plan; if you drop it, remove it from `package.json`.

## 1. Dependency runtime

| Package | Version | Status | Purpose | How to use |
|---|---|---|---|---|
| `react` | ^19.3.1 | In use | UI library | Function components, hooks (`useState`, `useMemo`, `useSyncExternalStore`…) |
| `react-dom` | ^19.3.1 | In use | Renders into the DOM | `createRoot` in `main.tsx` |
| `react-router-dom` | ^7.18.5 | In use (14 files) | Routing | `createBrowserRouter`, `RouteObject[]`, `lazy` (see [project-structure.md](project-structure.md)) |
| `@tanstack/react-query` | ^5.108.0 | Partly | Server data: cache, retry, mutation | `QueryClientProvider` is configured in `app/providers.tsx`; **no** `useQuery` or `useMutation` exists yet |
| `@base-ui/react` | ^1.9.0 | In use (3 files) | Unstyled primitives (button, dialog…) | Base of the components in `shared/components/ui/` following shadcn `base-nova` |
| `class-variance-authority` | ^0.7.1 | In use | Component variants (`variant`, `size`) | `cva(...)` in `button.tsx` |
| `cn` | ^0.5.2 | In use (23 files) | Merges Tailwind classes | `import { cn } from "cn"` or `@/shared/lib/utils` |
| `lucide-react` | ^1.75.0 | In use (36 files) | Icons | `import { Check } from "lucide-react"`, size `size-4` or `size-5` |
| `tailwindcss` | ^4.3.5 | In use | Utility CSS | Classes in JSX; colour tokens from `styles/index.css` |
| `@tailwindcss/vite` | ^4.3.5 | In use | Tailwind plugin for Vite | Declared in `vite.config.ts` |
| `tw-animate-css` | ^1.4.0 | In use | Tailwind animation | Imported in `styles/index.css` |
| `shadcn` | ^4.23.0 | Tool | Generates shadcn components | `npx shadcn add <name>` (see section 3) |
| `@fontsource-variable/geist` | ^5.3.0 | **Not used yet** | Geist font | Not imported anywhere. HRM's real font follows the `--hrm-font` token (Segoe UI Variable) |
| `@hookform/resolvers` | ^7.0.7 | **Not used yet** | Connects Zod with React Hook Form | Used together with `react-hook-form` and `zod` |
| `react-hook-form` | ^7.92.0 | **Not used yet** | Forms | Planned for multi-field input forms |
| `zod` | ^4.6.7 | **Not used yet** | Schemas and data validation | Planned for form and API data validation |
| `@reduxjs/toolkit`, `react-redux` | ^2.14.0, ^9.3.1 | **Not used yet** | Global store | Currently uses `shared/lib/store.ts` (see section 4) |
| `@microsoft/signalr` | ^11.0.0 | **Not used yet** | Realtime (SignalR) | Planned for realtime updates in the tracker and ticket inbox |
| `@xyflow/react` | ^13.0.2 | **Not used yet** | Node–edge diagrams | Planned for process diagrams |
| `recharts` | ^3.11.0 | **Not used yet** | Charts | Planned for dashboards |

## 2. Development dependencies

| Package | Version | Purpose |
|---|---|---|
| `vite` | ^8.3.6 | Dev server, build |
| `@vitejs/plugin-react` | ^6.1.2 | React plugin for Vite |
| `typescript` | ~6.0.3 | Type checking, `tsc -b` |
| `@types/react`, `@types/react-dom` | ^19.3.0 | React types |
| `@types/node` | ^24.19.2 | Node types (for `vite.config.ts`) |
| `eslint` | ^10.14.0 | Lint |
| `@eslint/js` | ^10.0.1 | Basic JavaScript rules |
| `typescript-eslint` | ^8.72.1 | TypeScript rules |
| `eslint-plugin-react-hooks` | ^7.1.1 | Hook rules (`rules-of-hooks`, `exhaustive-deps`) |
| `eslint-plugin-react-refresh` | ^0.5.7 | Fast Refresh rules (only export components from component files) |
| `globals` | ^17.13.0 | Browser global variables for ESLint |

## 3. Add a shadcn component

`components.json` configures the style `base-nova`, base color `neutral`, icon `lucide`, alias `@/shared/components/ui`. Use the shadcn tool to generate the file, then check it:

```powershell
npx shadcn@latest add <component-name>
npm run lint
npx tsc -b
```

After generating, check that color classes in the component use HRM tokens (`bg-brand`, `text-fg1`…), not the shadcn default colors. See [coding-conventions.md](coding-conventions.md) section "Colors and tokens".

Note: `components.json` declares the alias `hooks: "@/shared/hooks"`, but this folder does not exist yet. Create it when there is a shared hook in `shared/`.

## 4. Mock store and TanStack Query

There are two ways to hold state, and they serve different purposes:

| Way | File | When |
|---|---|---|
| Store mock | `shared/lib/store.ts` (`createStore`) | Prototype data in `services/*.store.ts`. Read with `useStore()` through `useSyncExternalStore` |
| TanStack Query | `app/providers.tsx` (configured) | Data from the backend. The goal after the API is connected |

When you connect the API, replace the mock store with a TanStack Query hook but keep the hook signature in the page. Move one screen at a time, not a whole module. See [api-integration.md](api-integration.md).

The default query configuration is in `app/providers.tsx`: `retry: 2`, `staleTime: 30_000`, `refetchOnWindowFocus: false`; mutation `retry: false`. Mutations do not retry by themselves because data could be written twice.

## 5. Process for adding a package

1. Check this table for a package that already does the job.
2. Install: `npm install <name>`; dev-only: `npm install -D <name>`.
3. Use it in one feature first. Move it to `shared/` when two places need it.
4. Update this table in the same change.
5. Commit `package.json` and `package-lock.json` at the same time. The Docker build uses `npm ci`.
