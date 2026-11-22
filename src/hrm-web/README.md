# hrm-web — Frontend React của HRM

React 19 + TypeScript + Vite, Tailwind v4, shadcn (base-nova), React Router 7, TanStack Query. Cấu trúc đối xứng với backend (ADR-018, theo Strata): mỗi module nghiệp vụ một thư mục trong `modules/`, cùng tên với `hrm/src/Modules/`.

## Lệnh

| Lệnh | Việc |
|---|---|
| `npm run dev` | Vite dev server (proxy `/api` → hrm-api, xem `vite.config.ts`) |
| `npm run build` | `tsc -b` rồi `vite build` (Docker copy `dist/` vào `wwwroot` của hrm-api) |
| `npm run lint` | ESLint, gồm luật ranh giới thư mục |

## Cấu trúc

```text
src/
├── main.tsx                     # điểm vào
├── app/                         # khởi động: app.tsx, providers.tsx (TanStack Query, toast), router.tsx (ghép route các module)
├── config/                      # api.config.ts (VITE_API_MODE, base URL), roles.config.ts, demo-clock.config.ts (bỏ khi có API)
├── styles/index.css             # token HRM, Tailwind v4, lớp hrm-*
├── layout/shell/app-shell.tsx   # header, menu theo vai trò, "Xem với vai trò"
├── shared/                      # dùng chung, không biết module nào
│   ├── components/ui/           # shadcn: button, card, dialog, field, sheet, table
│   ├── components/              # status-badge, time-status-badge, primitives, toast, assistant-chat
│   ├── lib/                     # dates, time-status, store (mock), utils (cn)
│   ├── api/                     # http-client (fetch + ProblemDetails → ApiError), problem-details
│   ├── process-engine/          # engine process dùng chung Onboarding/Offboarding (khớp HRM.ProcessKernel)
│   └── journey-tracker/         # màn theo dõi chung
└── modules/                     # khớp hrm/src/Modules
    ├── onboarding/
    ├── offboarding/
    └── tickets/                 # hộp ticket back-office; Tab Teams (features/teams-tab)
```

Mỗi module:

```text
modules/<module>/
├── routes.ts                    # RouteObject[] lazy-load, router gốc ghép vào
├── api/                         # gọi /api/v1 theo resource, một hàm = một operationId
├── models/                      # *.api.model.ts (sinh từ openapi.yaml) · *.dto.model.ts (UI)
├── hooks/                       # TanStack Query: use<Resource>Query, use<OperationId>Mutation
├── config/                      # cấu hình module (ProcessConfig, trạng thái, tracker)
├── services/                    # store mock tạm thời (TD-04)
├── mocks/                       # dữ liệu prototype (VITE_API_MODE=mock)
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
