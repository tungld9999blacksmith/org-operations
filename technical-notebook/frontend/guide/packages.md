# Package frontend: dùng để làm gì và dùng thế nào

Tài liệu này liệt kê mọi package trong `hrm/src/hrm-web/package.json`, nơi chúng được dùng thật, và trạng thái. Trạng thái lấy từ việc tìm import trong `src/` tại thời điểm viết. Khi thêm hoặc bỏ package, cập nhật bảng này.

Trạng thái:

- **Đang dùng**: có import trong `src/`.
- **Khai báo, chưa dùng**: có trong `package.json` nhưng chưa có import. Đừng dùng cho đến khi có kế hoạch cụ thể; nếu bỏ, xoá khỏi `package.json`.

## 1. Dependency runtime

| Package | Phiên bản | Trạng thái | Dùng để | Dùng thế nào |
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

## 2. Dependency phát triển

| Package | Phiên bản | Dùng để |
|---|---|---|
| `vite` | ^8.3.6 | Dev server, build |
| `@vitejs/plugin-react` | ^6.1.2 | Plugin React cho Vite |
| `typescript` | ~6.0.3 | Type checking, `tsc -b` |
| `@types/react`, `@types/react-dom` | ^19.3.0 | React types |
| `@types/node` | ^24.19.2 | Node types (for `vite.config.ts`) |
| `eslint` | ^10.14.0 | Lint |
| `@eslint/js` | ^10.0.1 | Basic JavaScript rules |
| `typescript-eslint` | ^8.72.1 | TypeScript rules |
| `eslint-plugin-react-hooks` | ^7.1.1 | Hook rules (`rules-of-hooks`, `exhaustive-deps`) |
| `eslint-plugin-react-refresh` | ^0.5.7 | Fast Refresh rules (only export components from component files) |
| `globals` | ^17.13.0 | Browser global variables for ESLint |

## 3. Thêm component shadcn

`components.json` cấu hình style `base-nova`, base color `neutral`, icon `lucide`, alias `@/shared/components/ui`. Dùng công cụ của shadcn để sinh file, rồi kiểm lại:

```powershell
npx shadcn@latest add <tên-component>
npm run lint
npx tsc -b
```

Sau khi sinh, kiểm: class màu trong component phải dùng token của HRM (`bg-brand`, `text-fg1`…), không để màu mặc định của shadcn. Xem [coding-conventions.md](coding-conventions.md) mục "Màu và token".

Lưu ý: `components.json` khai báo alias `hooks: "@/shared/hooks"`, nhưng thư mục này chưa tồn tại. Tạo khi có hook dùng chung ở `shared/`.

## 4. Store mock và TanStack Query

Hiện có hai cách giữ trạng thái, và chúng khác nhau về mục đích:

| Cách | File | Khi nào |
|---|---|---|
| Store mock | `shared/lib/store.ts` (`createStore`) | Dữ liệu prototype trong `services/*.store.ts`. Đọc bằng `useStore()` qua `useSyncExternalStore` |
| TanStack Query | `app/providers.tsx` (đã cấu hình) | Dữ liệu từ backend. Mục tiêu sau khi nối API |

Khi nối API, thay store mock bằng hook TanStack Query nhưng giữ nguyên chữ ký hook ở trang. Mỗi màn chuyển một lần, không chuyển cả module. Xem [api-integration.md](api-integration.md).

Cấu hình mặc định của query trong `app/providers.tsx`: `retry: 2`, `staleTime: 30_000`, `refetchOnWindowFocus: false`; mutation `retry: false`. Mutation không tự retry vì có thể ghi trùng dữ liệu.

## 5. Quy trình thêm package mới

1. Tìm trong bảng này xem đã có package làm được việc đó chưa.
2. Cài: `npm install <tên>`; dev-only: `npm install -D <tên>`.
3. Dùng ở một feature trước. Chuyển lên `shared/` khi hai nơi cùng cần.
4. Cập nhật bảng này trong cùng thay đổi.
5. Commit `package.json` và `package-lock.json` cùng lúc. Docker build dùng `npm ci`.
