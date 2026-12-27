# Frontend folder structure and boundaries

`hrm-web` mirrors the backend (ADR-018): each business module has one folder in `modules/`, with the same name as in `hrm/src/Modules/`. Shared code is in `shared/`. ESLint checks the boundaries automatically.

## 1. Directory tree

```text
hrm-web/
├── index.html                    # minimal HTML, mounts #root
├── vite.config.ts                # alias @, proxy /api, port
├── tsconfig.json                 # root, references app and node
├── tsconfig.app.json             # config for src/ (strict, noUnusedLocals, verbatimModuleSyntax)
├── eslint.config.js              # lint + boundary rules (no-restricted-imports)
├── components.json               # shadcn config (style base-nova, aliases)
├── Dockerfile, nginx.conf        # image container
└── src/
    ├── main.tsx                  # entry point: imports CSS, renders <App/> in StrictMode
    ├── app/                      # application startup
    │   ├── app.tsx               # App: AppProviders + RouterProvider
    │   ├── providers.tsx         # QueryClientProvider (TanStack Query), ToastProvider
    │   └── router.tsx            # createBrowserRouter; combines the module routes
    ├── config/                   # configuration: api.config.ts, roles.config.ts, demo-clock.config.ts
    ├── layout/
    │   └── shell/app-shell.tsx   # 48px header, sidebar by module and role, <Outlet/>
    ├── styles/
    │   └── index.css             # color tokens (CSS variables), Tailwind v4, hrm-* classes
    ├── shared/                   # shared code, knows no module
    │   ├── api/                  # http-client.ts, problem-details.ts (ApiError)
    │   ├── components/
    │   │   ├── ui/               # shadcn: button, card, dialog, field, sheet, table
    │   │   ├── primitives.tsx    # PageHeader, Page, Panel, MessageBar, AiSuggestion, Segmented, TabBar, Avatar, EmptyState, ProgressBar, KeyValue, SectionLabel
    │   │   ├── status-badge.tsx, time-status-badge.tsx
    │   │   ├── toast.tsx         # ToastProvider, useToast
    │   │   └── assistant-chat.tsx
    │   ├── lib/                  # dates.ts, time-status.ts, store.ts, utils.ts (cn)
    │   ├── process-engine/       # process engine shared by Onboarding and Offboarding (matches HRM.ProcessKernel)
    │   └── journey-tracker/      # shared tracking screen
    └── modules/
        ├── onboarding/           # matches hrm/src/Modules/Onboarding
        ├── offboarding/          # matches hrm/src/Modules/Offboarding
        └── tickets/              # matches hrm/src/Modules/TicketManagement; ticket inbox, Teams tab
```

## 2. One module

Every module has the same layout:

```text
modules/<module>/
├── routes.ts                     # RouteObject[] lazy-loaded; merged into the root router
├── api/                          # API call functions per resource, one function per operationId
├── models/                       # *.api.model.ts (generated from OpenAPI), *.dto.model.ts (UI types)
├── hooks/                        # hook TanStack Query: use<Resource>Query, use<OperationId>Mutation
├── config/                       # module configuration: statuses, process, tracker
├── services/                     # mock store (temporary, delete once the API exists)
├── mocks/                        # sample data (VITE_API_MODE=mock)
└── features/<feature>/
    ├── presentation/             # pages and components of the feature
    └── components/ | hooks/      # only when the feature needs its own
```

Current state: `onboarding` has all of `features/`, `config/`, `mocks/`, `services/`. The folders `api/`, `hooks/`, `models/` only have a README description, no code files yet. See [api-integration.md](api-integration.md).

## 3. Boundaries

ESLint blocks wrong imports with `no-restricted-imports`:

| From | Must not be imported | Recorded |
|---|---|---|
| `shared/**` | `@/modules/*`, `@/layout/*`, `@/app/*` | Shared; knows nothing of the above |
| `layout/**` | `@/modules/*`, `@/app/*` | |
| `modules/<A>/**` | `@/modules/<B>/*` | A module does not import another module |
| `modules/<A>/**` | `@/app/*` | |

Within a module, a feature does not import another feature. Code shared by two features moves up to `modules/<module>/` (api, models, hooks, config) or `shared/`.

Pages only call hooks. A hook decides whether data comes from mock or HTTP. Do not call `fetch` in a component: `fetch` is only in `shared/api/http-client.ts`.

Permissions and time status are decided by the backend. The frontend only shows or hides by role; it does not calculate permissions or due dates.

## 4. Where each kind of code goes

| Kind | Where | Example |
|---|---|---|
| Page (screen) | `modules/<m>/features/<f>/presentation/<name>-page.tsx` | `onboarding-dashboard-page.tsx` |
| Component used in one feature only | `modules/<m>/features/<f>/components/` | |
| Component used in several modules | `shared/components/` | `status-badge.tsx` |
| Primitive UI component (shadcn) | `shared/components/ui/` | `button.tsx` |
| Pure utility function (no React) | `shared/lib/` | `dates.ts` |
| HTTP call | `shared/api/http-client.ts`, then `modules/<m>/api/` | |
| Server data hook | `modules/<m>/hooks/` | `use<Resource>Query` |
| Business configuration | `modules/<m>/config/` | `status.config.ts` |
| Sample data | `modules/<m>/mocks/` | `case.data.ts` |
| Store mock | `modules/<m>/services/` | `process.store.ts` |
| Global tokens and CSS classes | `styles/index.css` | |

## 5. Naming

| Type | Convention | Example |
|---|---|---|
| Page file | kebab-case, ends with `-page.tsx` | `process-editor-page.tsx` |
| Page function | PascalCase, ends with `Page` | `OnboardingDashboardPage` |
| Feature folder | kebab-case, by function | `document-review`, `new-hire-portal` |
| Hook | `use` + PascalCase | `useToast`, `useProcessQuery` |
| File API | `<resource>.api.ts` | `processes.api.ts` |
| Model OpenAPI | `<resource>.api.model.ts` | `process.api.model.ts` |
| Model UI | `<resource>.dto.model.ts` | `process.dto.model.ts` |
| Route path | kebab-case, matches the screen code if any | `onboarding/processes/:processId` |

The screen code (`P-ONB-01`, `P-OFB-xx`) is written in the comment at the top of the page, taken from `docs/04-information-architecture.md` of the module.

## 6. Mapping to the backend

| Backend | Frontend |
|---|---|
| `Modules/Onboarding` | `modules/onboarding` |
| `Modules/TicketManagement` | `modules/tickets` |
| `Shared/HRM.ProcessKernel` (engine process) | `shared/process-engine` |
| `openapi.yaml` (contract) | `models/*.api.model.ts` (generated) |

Route paths and `operationId` names match `openapi.yaml`. See [../../backend/guide/api.md](../../backend/guide/api.md).
