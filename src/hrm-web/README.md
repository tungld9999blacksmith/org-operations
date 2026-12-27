# hrm-web — HRM React frontend

React 19 + TypeScript + Vite, Tailwind v4, shadcn (base-nova), React Router 7, TanStack Query. The structure mirrors the backend (ADR-018, following Strata): one folder per business module in `modules/`, with the same name as `hrm/src/Modules/`.

## Commands

| Command | Purpose |
|---|---|
| `npm run dev` | Vite dev server (proxy `/api` → hrm-api, see `vite.config.ts`) |
| `npm run build` | `tsc -b` then `vite build` (Docker copies `dist/` into the `wwwroot` of hrm-api) |
| `npm run lint` | ESLint, including folder boundary rules |

## Structure

```text
src/
├── main.tsx                     # entry point
├── app/                         # bootstrap: app.tsx, providers.tsx (TanStack Query, toast), router.tsx (merges module routes)
├── config/                      # api.config.ts (VITE_API_MODE, base URL), roles.config.ts, demo-clock.config.ts (remove once the API exists)
├── styles/index.css             # HRM tokens, Tailwind v4, hrm-* classes
├── layout/shell/app-shell.tsx   # header, role-based menu, "View as role"
├── shared/                      # shared code, knows no module
│   ├── components/ui/           # shadcn: button, card, dialog, field, sheet, table
│   ├── components/              # status-badge, time-status-badge, primitives, toast, assistant-chat
│   ├── lib/                     # dates, time-status, store (mock), utils (cn)
│   ├── api/                     # http-client (fetch + ProblemDetails → ApiError), problem-details
│   ├── process-engine/          # process engine shared by Onboarding/Offboarding (matches HRM.ProcessKernel)
│   └── journey-tracker/         # shared tracking screen
└── modules/                     # matches hrm/src/Modules
    ├── onboarding/
    ├── offboarding/
    └── tickets/                 # back-office ticket inbox; Teams Tab (features/teams-tab)
```

Each module:

```text
modules/<module>/
├── routes.ts                    # RouteObject[] lazy-loaded, merged into the root router
├── api/                         # calls /api/v1 per resource, one function = one operationId
├── models/                      # *.api.model.ts (generated from openapi.yaml) · *.dto.model.ts (UI)
├── hooks/                       # TanStack Query: use<Resource>Query, use<OperationId>Mutation
├── config/                      # module configuration (ProcessConfig, statuses, tracker)
├── services/                    # temporary mock store (TD-04)
├── mocks/                       # prototype data (VITE_API_MODE=mock)
└── features/<feature>/
    ├── presentation/            # pages and components of the feature
    └── hooks/ | components/ …   # only when the feature needs its own
```

## Rules

- `shared/` does not import `modules/`, `layout/`, `app/`. `layout/` does not import `modules/`.
- A module does not import another module; use `shared/` or call the API. A feature does not import another feature of the same module — shared parts move up to `modules/<module>/` (api, models, hooks, config).
- Pages only call hooks; hooks decide between mock and HTTP. Do not call `fetch` in components.
- Permissions, deadlines and time status are decided by the backend; the frontend only shows/hides.
- Colors and fonts come only from the tokens in `styles/index.css`.

ESLint (`eslint.config.js`) blocks imports that cross boundaries with `no-restricted-imports`. Alias `@/` → `src/` (declared in `tsconfig.json`, `tsconfig.app.json`, `vite.config.ts`, `components.json`).

## Telemetry (later phase)

The browser sends OTLP/HTTP traces to the collector `http://localhost:4318` (CORS is open for 5173, 5145) with the OpenTelemetry Web SDK — add the package when work starts.
