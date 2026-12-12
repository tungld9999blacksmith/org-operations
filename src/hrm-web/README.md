# hrm-web — Frontend React của HRM

React 19 + TypeScript + Vite, Tailwind v4, shadcn (base-nova), React Router 7, TanStack Query. Cấu trúc đối xứng với backend (ADR-018, theo Strata): mỗi module nghiệp vụ một thư mục trong `modules/`, cùng tên với `hrm/src/Modules/`.

## Lệnh

| Lệnh | Việc |
|---|---|
| `npm run dev` | Vite dev server (proxy `/api` → hrm-api, xem `vite.config.ts`) |
| `npm run build` | `tsc -b` then `vite build` (Docker copies `dist/` into the `wwwroot` of hrm-api) |
| `npm run lint` | ESLint, including folder boundary rules |

## Cấu trúc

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
│   └── journey-tracker/         # màn theo dõi chung
└── modules/                     # matches hrm/src/Modules
    ├── onboarding/
    ├── offboarding/
    └── tickets/                 # hộp ticket back-office; Tab Teams (features/teams-tab)
```

Mỗi module:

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
    ├── presentation/            # trang, component của feature
    └── hooks/ | components/ …   # chỉ khi feature cần riêng
```

## Quy tắc

- `shared/` không import `modules/`, `layout/`, `app/`. `layout/` không import `modules/`.
- Module không import module khác; dùng `shared/` hoặc gọi API. Feature không import feature khác trong cùng module — phần dùng chung đưa lên `modules/<module>/` (api, models, hooks, config).
- Trang chỉ gọi hook; hook quyết định mock hay HTTP. Không gọi `fetch` trong component.
- Quyền, hạn, trạng thái thời gian do backend quyết định; frontend chỉ ẩn/hiện.
- Màu, font chỉ từ token trong `styles/index.css`.

ESLint (`eslint.config.js`) chặn import sai ranh giới bằng `no-restricted-imports`. Alias `@/` → `src/` (khai báo ở `tsconfig.json`, `tsconfig.app.json`, `vite.config.ts`, `components.json`).

## Telemetry (giai đoạn sau)

Trình duyệt gửi trace OTLP/HTTP tới collector `http://localhost:4318` (CORS đã mở cho 5173, 5145) bằng OpenTelemetry Web SDK — thêm package khi bắt đầu.
