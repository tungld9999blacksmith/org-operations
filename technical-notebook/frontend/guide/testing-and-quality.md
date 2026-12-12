# Kiểm thử và chất lượng frontend

Tài liệu này mô tả những gì đang được kiểm tự động, những gì chưa, và checklist trước khi commit.

## 1. Trạng thái

| Hạng mục | Có | Ghi chú |
|---|---|---|
| ESLint (`npm run lint`) | Có | Luật JavaScript, TypeScript, hook, Fast Refresh, ranh giới thư mục |
| Kiểm kiểu (`npx tsc -b`) | Có | Strict, không unused |
| Build (`npm run build`) | Có | `tsc -b` rồi `vite build` |
| Unit test | **Not yet** | No framework yet; `hrm-web/CLAUDE.md` says so |
| Component test | **Chưa** | |
| E2E | **Chưa** | Thư mục `tests/e2e/` ở gốc EV Care không có trong HRM |
| Kiểm truy cập tự động | **Chưa** | Chỉ có checklist thủ công (mục 4) |

Checked at the time of writing: `npx eslint .` and `npx tsc -b` both exit with code 0.

## 2. Kiểm trước khi commit

Chạy đúng thứ tự, từ `hrm/src/hrm-web`:

```powershell
npm run lint
npx tsc -b
npm run build
```

- `lint` lỗi: sửa theo thông báo. Chỉ tắt luật bằng `eslint-disable` có lý do ghi bên cạnh.
- `tsc` lỗi: sửa kiểu, không dùng `as any` để bỏ qua.
- `build` lỗi sau khi `tsc` pass: thường do import sai đường dẫn hoặc asset thiếu.

Nếu sửa `package.json`, kiểm thêm `npm ci` để chắc lock file khớp (cùng điều kiện Docker build dùng).

## 3. Kiểm bằng tay trên trình duyệt

Chạy `npm run dev`, mở `http://localhost:5173`. Kiểm ở **cả hai chế độ** nếu màn có gọi API (`VITE_API_MODE=mock` và `http`).

| Hạng mục | Kiểm |
|---|---|
| Navigation | Every route in `routes.ts` opens; an unknown route redirects to `/onboarding` |
| Lazy load | Chuyển trang lần đầu có tải chunk, không lỗi trong console |
| Form | Lỗi kiểm dữ liệu hiện ngay dưới trường, có thông báo cách sửa |
| Trạng thái rỗng | Danh sách không có dữ liệu có icon, tiêu đề, một câu và nút tạo mới |
| Lỗi API | Mô phỏng 409, 422, 500 (xem mục 5): thông báo đúng, không treo màn |
| Ngày giờ | `dd/mm/yyyy`, giờ 24h |
| Tiếng Việt | Không mất dấu, không có chuỗi tiếng Anh sót (trừ tên kỹ thuật) |
| Responsive | Kiểm ở 1280px và 1366px; bảng rộng cuộn trong khung riêng |

To switch mode and reopen: `VITE_API_MODE` is read at startup, so you must restart Vite.

## 4. Checklist truy cập

Theo mục 9 của CLAUDE.md:

- [ ] Mọi ô nhập có `label` gắn qua `id`.
- [ ] Mọi phần tử tương tác có `:focus-visible` nhìn thấy được (token đã cung cấp).
- [ ] Vùng bấm tối thiểu 36px chiều cao.
- [ ] Điều hướng bằng Tab theo thứ tự đọc; không có bẫy focus ngoài modal.
- [ ] Nút chỉ có icon có `aria-label`.
- [ ] Thông báo động nằm trong vùng `aria-live`.
- [ ] Trạng thái không chỉ bằng màu (có icon và chữ).
- [ ] Tương phản chữ tối thiểu 4.5:1 (kiểm bằng công cụ, không ước lượng bằng mắt).

## 5. Mô phỏng lỗi API

Khi chưa có test tự động, mô phỏng lỗi bằng cách:

- **Chế độ mock**: tạm sửa store trong `services/` để trả về trạng thái cần thử, rồi hoàn lại trước khi commit.
- **Chế độ http**: dùng dữ liệu thật ở backend, tạo tình huống bằng thao tác khác (ví dụ mở hai tab cùng sửa một process để có 409).
- **Trình duyệt**: DevTools → Network → "Block request URL" với `/api/v1/onboarding/processes/*` để thử lỗi mạng.

## 6. Thêm test (đề xuất, chưa cài)

Khi cần test tự động, đề xuất dùng Vitest và Testing Library, vì cùng hệ với Vite:

```powershell
npm install -D vitest @testing-library/react @testing-library/user-event jsdom
```

Chưa cài. Trước khi cài, ghi quyết định vào tài liệu này và thêm script `"test": "vitest run"` vào `package.json`. Ưu tiên test:

1. Hàm thuần trong `shared/lib/` (ngày, trạng thái thời gian, `normalize`).
2. Hook TanStack Query với `http` được mock.
3. Component có logic điều kiện (badge trạng thái, nút theo vai trò).

Không viết test cho từng pixel giao diện. Kiểm giao diện bằng mục 3.

## 7. Lỗi thường gặp khi kiểm

| Lỗi | Nguyên nhân | Cách xử lý |
|---|---|---|
| `react-hooks/exhaustive-deps` | Missing dependencies of `useEffect`/`useMemo` | Add the dependency; if intentional, move the function out of the effect |
| `react-refresh/only-export-components` | A component file also exports a constant or function | Move it to another file (see [coding-conventions.md](coding-conventions.md) section 3) |
| `no-restricted-imports` | Cross-module imports, or imports from `shared/` upward | Move the shared part down into `shared/` or call it through the API |
| `TS6133: … is declared but its value is never read` | `noUnusedLocals` | Delete the variable, or use `_` for an unused parameter |
| `TS1484: … is a type and must be imported using a type-only import` | `verbatimModuleSyntax` | Dùng `import type` |
| Build được nhưng màn trắng | Lỗi runtime | Mở console; kiểm import động trong `routes.ts` |
