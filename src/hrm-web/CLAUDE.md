# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Lệnh thường dùng

Chạy trong thư mục `hrm/src/hrm-web` (dùng npm, có `package-lock.json`):

- `npm install` — cài dependency
- `npm run dev` — dev server Vite có HMR
- `npm run build` — `tsc -b` rồi `vite build`; dùng để kiểm tra kiểu trước khi commit
- `npm run lint` — ESLint cho toàn bộ project
- `npm run preview` — xem bản build

Chưa có script test và chưa có framework test trong `package.json`. Không có lệnh chạy một test đơn lẻ để ghi lại; nếu thêm test, cập nhật mục này.

## Vị trí trong repo

- Git repo nằm ở `hrm/` (không phải `hrm-web/`). Lệnh `git` chạy từ `hrm/` hoặc thư mục con đều hoạt động.
- Đây là frontend React (Vite, TypeScript) của HRM. Backend là .NET, nằm cạnh trong `hrm/src/` (`HRM.slnx`; `Host/HRM.Api`, `Host/HRM.AppHost`, `Shared/`, `Platform/`, `Modules/`, `Tests/` — xem `hrm/src/README.md`). Hạ tầng PostgreSQL 18, Redis, Qdrant và stack quan sát chạy qua `hrm/src/docker-compose.yml`.
- Tài liệu nghiệp vụ và yêu cầu nằm ở `hrm/` (`01-prd.md`, `requirements/`, `onboarding/`, `offboarding/`, `ticket/`, `infringement/`). Đọc các file này trước khi thiết kế màn hình mới.

## Kiến trúc frontend

Cấu trúc và quy tắc ranh giới: xem [README.md](README.md) (ADR-018, theo kiến trúc Strata). Tóm tắt:

- Entry `src/main.tsx` → `app/app.tsx` (`AppProviders`: TanStack Query + toast, `RouterProvider`). Router gốc `app/router.tsx` ghép `modules/<module>/routes.ts` (lazy-load).
- `config/` (api, roles, demo-clock), `styles/index.css` (token HRM), `layout/shell/app-shell.tsx`.
- `shared/`: `components/ui` (shadcn), `components` (badge, primitives, toast, assistant-chat), `lib` (dates, time-status, store mock, `cn`), `api` (http-client, ProblemDetails), `process-engine` (engine dùng chung ONB/OFB qua `ProcessConfig`, ADR-009), `journey-tracker`.
- `modules/onboarding`, `modules/offboarding`, `modules/tickets` khớp `hrm/src/Modules`. Mỗi module: `routes.ts`, `api/`, `models/`, `hooks/`, `config/`, `services/` (store mock), `mocks/` (dữ liệu prototype ver-2), `features/<feature>/presentation/`.
- Luật import (ESLint `no-restricted-imports`): `shared/` không import `modules/`, `layout/`, `app/`; module không import module khác.
- Dữ liệu hiện là mock (`shared/lib/store.ts`, `useSyncExternalStore`); khi nối API thay bằng hook TanStack Query trong `modules/<module>/hooks`, giữ nguyên props của trang. Đồng hồ demo ở `config/demo-clock.config.ts`; mục tiêu V1 hạn và trạng thái thời gian lấy từ server.
- Alias `@/` → `src/`, khai báo ở `tsconfig.json`, `tsconfig.app.json`, `vite.config.ts`; `components.json` (shadcn) trỏ `ui` → `@/shared/components/ui`, css → `src/styles/index.css`.
- UI: shadcn `base-nova` trên `@base-ui/react`, Tailwind v4 qua `@tailwindcss/vite` (không có `tailwind.config`). Đã dùng: `react-router-dom`, `lucide-react`, `@tanstack/react-query`. Đã khai báo nhưng chưa dùng: `@reduxjs/toolkit`/`react-redux`, `@microsoft/signalr`, `@xyflow/react`, `recharts`, `react-hook-form` + `zod`.
- `node_modules` cài trên Windows: `vite build` không chạy được trong VM Linux (thiếu binding rolldown); kiểm tra bằng `npx tsc -b` và `npx eslint .`, build trên Windows.

## API model và dữ liệu test

- Không viết tay type TypeScript cho DTO của backend. Sinh bằng `tools/api_sync` theo `../../CLAUDE.md` mục 12.
- Type sinh ra nằm ở `src/shared/api/generated/api-models.ts`. Không sửa tay file này và thư mục `.api-sync/` của nó.
- Import type từ `@/shared/api/generated/api-models` trong `modules/<module>/api/*.api.ts`, không import trực tiếp trong component.
- Dữ liệu test cho backend không ghi vào `src/shared/api/generated/mocks`; xem mục 12.2 trong `../../CLAUDE.md`.

## Thiết kế UI

Quy tắc màu, token, trạng thái ticket và component nằm ở `../../../CLAUDE.md` và `../../../design/ui-ux/CLAUDE.md` (thư mục gốc `human-resource/`). Không sao chép lại vào đây. Hai file đó mâu thuẫn về bảng màu: file gốc nói màu đỏ VSF, còn `design/ui-ux/CLAUDE.md` nói ứng dụng HRM dùng violet/sapphire và thay thế bảng đỏ. `src/index.css` theo `design/ui-ux/CLAUDE.md` (violet/sapphire); biến shadcn được ánh xạ sang token HRM.
