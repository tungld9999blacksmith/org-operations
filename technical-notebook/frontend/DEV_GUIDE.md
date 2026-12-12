# DEV GUIDE — Frontend HRM (hrm-web)

Starting point for frontend developers: the index of guides and common tasks. Paths are relative to `hrm/technical-notebook/frontend/`. This set is the counterpart of [../DEV_GUIDE.md](../DEV_GUIDE.md) (backend).

## Table of contents

1. [Mục lục hướng dẫn](#1-mục-lục-hướng-dẫn)
2. [Cài đặt và chạy](#2-cài-đặt-và-chạy)
3. [Thêm một màn hình mới](#3-thêm-một-màn-hình-mới)
4. [Thêm một package](#4-thêm-một-package)
5. [Chuyển một màn từ mock sang API](#5-chuyển-một-màn-từ-mock-sang-api)
6. [Kiểm tra trước khi commit](#6-kiểm-tra-trước-khi-commit)

---

## 1. Mục lục hướng dẫn

| Document | Content |
|---|---|
| [guide/setup-and-commands.md](guide/setup-and-commands.md) | Requirements, `dev`/`build`/`lint`/`preview` commands, environment variables, proxy, running containers |
| [guide/project-structure.md](guide/project-structure.md) | Structure of `src/`, folder boundaries, where each kind of code goes |
| [guide/packages.md](guide/packages.md) | What each package is for, how it is used, and which packages are declared but not used yet |
| [guide/coding-conventions.md](guide/coding-conventions.md) | How to write code: TypeScript, React, naming, colour tokens, Vietnamese text, accessibility |
| [guide/api-integration.md](guide/api-integration.md) | Calling the backend: `http-client`, ProblemDetails, TanStack Query hooks, mock mode |
| [guide/testing-and-quality.md](guide/testing-and-quality.md) | Lint, type checks, test status, checklist |

Quy tắc giao diện (màu, token, trạng thái ticket, component, layout): [../../../CLAUDE.md](../../../CLAUDE.md) và [../../../hrm/src/hrm-web/CLAUDE.md](../../src/hrm-web/CLAUDE.md). Hai tài liệu này là nguồn sự thật; guide ở đây không sao chép lại.

Thiết kế kiến trúc: [ADR-001](../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) (React SPA) và [ADR-018](../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) (cấu trúc đối xứng với backend).

> Thêm hướng dẫn mới? Thêm một dòng vào bảng trên và một liên kết từ [../README.md](../README.md).

---

## 2. Cài đặt và chạy

Chi tiết: [guide/setup-and-commands.md](guide/setup-and-commands.md).

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
npm install           # lần đầu, hoặc khi package.json đổi
npm run dev           # http://localhost:5173, proxy /api tới hrm.api:5145
```

Backend cần chạy trước nếu `VITE_API_MODE=http`. Mặc định `mock` (dữ liệu mẫu), không cần backend.

---

## 3. Thêm một màn hình mới

Ví dụ: màn `P-ONB-XX` thuộc module Onboarding.

1. **Chọn thư mục**: `src/modules/onboarding/features/<tên-feature>/presentation/<tên>-page.tsx`. Tên feature khớp chức năng, kebab-case. Xem [guide/project-structure.md](guide/project-structure.md).
2. **Viết trang** là component React, export có tên `<Tên>Page`. Trang chỉ gọi hook và render; không gọi `fetch`.
3. **Khai báo route** trong `src/modules/onboarding/routes.ts` bằng `lazy: async () => ({ Component: ... })`, như các route hiện có.
4. **Dữ liệu**: lúc đầu lấy từ `mocks/` hoặc store (`services/`). Khi có API, thay bằng hook (mục 5).
5. **Component dùng chung** đã có trong `src/shared/components/` và `src/shared/components/ui/`. Dùng lại trước khi viết mới.
6. **Kiểm**: `npm run lint`, `npx tsc -b`, mở màn trong trình duyệt ở cả hai chế độ mock và http.

Cập nhật `docs/04-information-architecture.md` của module nếu màn mới có mã mới.

---

## 4. Thêm một package

1. Kiểm trước trong [guide/packages.md](guide/packages.md) xem đã có package làm việc đó chưa.
2. Cài: `npm install <tên>` (hoặc `npm install -D <tên>` nếu chỉ dùng khi phát triển).
3. Dùng trong một feature trước, không đưa vào `shared/` cho đến khi hai nơi cùng dùng.
4. Cập nhật bảng trong `guide/packages.md`: mục đích, nơi dùng, trạng thái.
5. Commit `package.json` và `package-lock.json` cùng lúc. Docker build dùng `npm ci`, nên lock file phải khớp.

---

## 5. Chuyển một màn từ mock sang API

Quy trình đầy đủ: [guide/api-integration.md](guide/api-integration.md). Tóm tắt:

1. Lấy `operationId` và model từ `openapi.yaml`. Sinh model bằng `tools/api_sync` (không viết tay): [../../tools/api_sync/README.md](../../tools/api_sync/README.md).
2. Viết hàm gọi trong `modules/<module>/api/<resource>.api.ts` dùng `http` từ `shared/api/http-client.ts`.
3. Viết hook TanStack Query trong `modules/<module>/hooks/` (`use<Resource>Query`, `use<OperationId>Mutation`).
4. Trong trang, thay lời gọi store bằng hook, giữ nguyên props và chữ ký của trang.
5. Xử lý lỗi bằng `ApiError` và `errorCode`, như mô tả trong guide.
6. Chạy cả hai chế độ `VITE_API_MODE=mock` và `http`.

---

## 6. Kiểm tra trước khi commit

```powershell
npm run lint
npx tsc -b
npm run build      # cần Windows để chạy vite build; xem guide/setup-and-commands.md
```

Mục 2–6 của [guide/testing-and-quality.md](guide/testing-and-quality.md) có checklist đầy đủ (giao diện, truy cập, tiếng Việt).
