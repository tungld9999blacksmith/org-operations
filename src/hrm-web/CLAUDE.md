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
- Đây là frontend React (Vite, TypeScript) của HRM. Backend là .NET, nằm cạnh trong `hrm/src/` (`HRM.slnx`, `HRM.Api`, `HRM.Web` là Blazor, `HRM.AppHost` cho Aspire). Hạ tầng PostgreSQL 18 và Redis chạy qua `hrm/src/docker-compose.yml`.
- Tài liệu nghiệp vụ và yêu cầu nằm ở `hrm/` (`01-prd.md`, `requirements/`, `onboarding/`, `offboarding/`, `ticket/`, `infringement/`). Đọc các file này trước khi thiết kế màn hình mới.

## Kiến trúc frontend

- Entry: `src/main.tsx` render `App` trong `StrictMode`. `src/App.tsx` vẫn là trang mẫu của Vite, chưa phải màn hình HRM.
- Alias import: `@/` trỏ tới `src/`. Được khai báo ở ba nơi, phải giữ đồng bộ: `tsconfig.json`, `tsconfig.app.json` (`paths`) và `vite.config.ts` (`resolve.alias`). `components.json` (shadcn) cũng dùng alias này.
- UI dùng shadcn/ui kiểu `base-nova`, nền `@base-ui/react`, biến thể qua `class-variance-authority`. Component nằm trong `src/components/ui/` (đã có `button`, `card`, `dialog`, `table`). `cn()` được export từ `src/lib/utils.ts`, nơi đây lấy từ package npm `cn`.
- Tailwind v4 qua plugin `@tailwindcss/vite`; không có `tailwind.config`. Toàn bộ theme nằm trong `src/index.css`, gồm `@import "tailwindcss"`, `tw-animate-css`, `shadcn/tailwind.css` và font Geist.
- Dependency đã khai báo nhưng chưa thấy dùng trong `src/`: `@reduxjs/toolkit`/`react-redux`, `react-router-dom`, `@tanstack/react-query`, `@microsoft/signalr`, `@xyflow/react` (workflow designer), `recharts` (dashboard), `react-hook-form` + `zod`, `lucide-react`. Khi bắt đầu dùng, đặt provider và cấu hình ở một chỗ tập trung (`main.tsx` hoặc thư mục riêng) thay vì rải rác.

## Thiết kế UI

Quy tắc màu, token, trạng thái ticket và component nằm ở `../../../CLAUDE.md` và `../../../design/ui-ux/CLAUDE.md` (thư mục gốc `human-resource/`). Không sao chép lại vào đây. Hai file đó mâu thuẫn về bảng màu: file gốc nói màu đỏ VSF, còn `design/ui-ux/CLAUDE.md` nói ứng dụng HRM dùng violet/sapphire và thay thế bảng đỏ. Hiện `src/index.css` vẫn chứa biến mặc định của shadcn (oklch), chưa có token HRM.
