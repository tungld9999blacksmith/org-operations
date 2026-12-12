# Cấu trúc thư mục và ranh giới frontend

`hrm-web` tổ chức đối xứng với backend (ADR-018): mỗi module nghiệp vụ một thư mục trong `modules/`, cùng tên với `hrm/src/Modules/`. Phần dùng chung nằm trong `shared/`. Ranh giới được kiểm tự động bằng ESLint.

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
    ├── main.tsx                  # điểm vào: import CSS, render <App/> trong StrictMode
    ├── app/                      # khởi động ứng dụng
    │   ├── app.tsx               # App: AppProviders + RouterProvider
    │   ├── providers.tsx         # QueryClientProvider (TanStack Query), ToastProvider
    │   └── router.tsx            # createBrowserRouter; ghép route của các module
    ├── config/                   # cấu hình: api.config.ts, roles.config.ts, demo-clock.config.ts
    ├── layout/
    │   └── shell/app-shell.tsx   # header 48px, sidebar theo module và vai trò, <Outlet/>
    ├── styles/
    │   └── index.css             # token màu (CSS variables), Tailwind v4, lớp hrm-*
    ├── shared/                   # dùng chung, không biết module nào
    │   ├── api/                  # http-client.ts, problem-details.ts (ApiError)
    │   ├── components/
    │   │   ├── ui/               # shadcn: button, card, dialog, field, sheet, table
    │   │   ├── primitives.tsx    # PageHeader, Page, Panel, MessageBar, AiSuggestion, Segmented, TabBar, Avatar, EmptyState, ProgressBar, KeyValue, SectionLabel
    │   │   ├── status-badge.tsx, time-status-badge.tsx
    │   │   ├── toast.tsx         # ToastProvider, useToast
    │   │   └── assistant-chat.tsx
    │   ├── lib/                  # dates.ts, time-status.ts, store.ts, utils.ts (cn)
    │   ├── process-engine/       # engine process dùng chung Onboarding và Offboarding (khớp HRM.ProcessKernel)
    │   └── journey-tracker/      # màn theo dõi chung
    └── modules/
        ├── onboarding/           # khớp hrm/src/Modules/Onboarding
        ├── offboarding/          # khớp hrm/src/Modules/Offboarding
        └── tickets/              # khớp hrm/src/Modules/TicketManagement; hộp ticket, tab Teams
```

## 2. Một module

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
    ├── presentation/             # trang và component của feature
    └── components/ | hooks/      # chỉ khi feature cần riêng
```

Hiện trạng: `onboarding` có đủ `features/`, `config/`, `mocks/`, `services/`. Các thư mục `api/`, `hooks/`, `models/` mới có README mô tả, chưa có file code. Xem [api-integration.md](api-integration.md).

## 3. Ranh giới

ESLint chặn các import sai bằng `no-restricted-imports`:

| From | Must not be imported | Recorded |
|---|---|---|
| `shared/**` | `@/modules/*`, `@/layout/*`, `@/app/*` | Shared; knows nothing of the above |
| `layout/**` | `@/modules/*`, `@/app/*` | |
| `modules/<A>/**` | `@/modules/<B>/*` | Module không import module khác |
| `modules/<A>/**` | `@/app/*` | |

Trong một module, feature không import feature khác. Phần dùng chung của hai feature đưa lên `modules/<module>/` (api, models, hooks, config) hoặc `shared/`.

Trang chỉ gọi hook. Hook quyết định dữ liệu đến từ mock hay HTTP. Không gọi `fetch` trong component: `fetch` chỉ nằm trong `shared/api/http-client.ts`.

Quyền và trạng thái thời gian do backend quyết định. Frontend chỉ ẩn/hiện theo vai trò, không tự tính quyền hay hạn.

## 4. Nơi đặt từng loại code

| Loại | Đặt ở đâu | Ví dụ |
|---|---|---|
| Trang (màn hình) | `modules/<m>/features/<f>/presentation/<tên>-page.tsx` | `onboarding-dashboard-page.tsx` |
| Component chỉ dùng trong một feature | `modules/<m>/features/<f>/components/` | |
| Component dùng ở nhiều module | `shared/components/` | `status-badge.tsx` |
| Component giao diện nguyên thủy (shadcn) | `shared/components/ui/` | `button.tsx` |
| Hàm tiện ích thuần (không React) | `shared/lib/` | `dates.ts` |
| Gọi HTTP | `shared/api/http-client.ts`, sau đó `modules/<m>/api/` | |
| Hook dữ liệu server | `modules/<m>/hooks/` | `use<Resource>Query` |
| Cấu hình nghiệp vụ | `modules/<m>/config/` | `status.config.ts` |
| Dữ liệu mẫu | `modules/<m>/mocks/` | `case.data.ts` |
| Store mock | `modules/<m>/services/` | `process.store.ts` |
| Token và lớp CSS toàn cục | `styles/index.css` | |

## 5. Đặt tên

| Type | Convention | Example |
|---|---|---|
| File trang | kebab-case, kết thúc `-page.tsx` | `process-editor-page.tsx` |
| Hàm trang | PascalCase, kết thúc `Page` | `OnboardingDashboardPage` |
| Thư mục feature | kebab-case, theo chức năng | `document-review`, `new-hire-portal` |
| Hook | `use` + PascalCase | `useToast`, `useProcessQuery` |
| File API | `<resource>.api.ts` | `processes.api.ts` |
| Model OpenAPI | `<resource>.api.model.ts` | `process.api.model.ts` |
| Model UI | `<resource>.dto.model.ts` | `process.dto.model.ts` |
| Route path | kebab-case, khớp mã màn nếu có | `onboarding/processes/:processId` |

Mã màn (`P-ONB-01`, `P-OFB-xx`) ghi trong comment đầu trang, lấy từ `docs/04-information-architecture.md` của module.

## 6. Liên hệ với backend

| Backend | Frontend |
|---|---|
| `Modules/Onboarding` | `modules/onboarding` |
| `Modules/TicketManagement` | `modules/tickets` |
| `Shared/HRM.ProcessKernel` (engine process) | `shared/process-engine` |
| `openapi.yaml` (contract) | `models/*.api.model.ts` (generated) |

Route paths and `operationId` names match `openapi.yaml`. See [../../backend/guide/api.md](../../backend/guide/api.md).
