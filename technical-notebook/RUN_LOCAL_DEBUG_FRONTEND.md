# Chạy frontend (hrm-web) local

Frontend là ứng dụng React + Vite + TypeScript, nằm ở `hrm/src/hrm-web`. Có hai cách chạy: dev server có HMR (khuyến nghị khi sửa giao diện), hoặc container nginx (giống môi trường triển khai).

> Frontend là React, không phải Blazor. Quy tắc UI và cấu trúc: `hrm/src/hrm-web/README.md` và `hrm/src/hrm-web/CLAUDE.md`.

## 1. Preparation

- Node.js 22 LTS: `node --version`.
- Cài gói (chỉ khi lần đầu hoặc khi `package.json` đổi):

  ```powershell
  cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
  npm install
  ```

- Backend đã chạy ở cổng 5145 (xem [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md)), nếu muốn dữ liệu thật.

## 2. Cách A — dev server (khuyến nghị)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
npm run dev
```

Mở http://localhost:5173.

- Vite proxy `/api` sang `http://localhost:5145` (mặc định trong `vite.config.ts`). Khi chạy qua Aspire, proxy đọc biến `services__hrm-api__http__0`.
- Mặc định `VITE_API_MODE` là `mock` (dữ liệu mẫu trong `modules/<module>/mocks`). Muốn gọi API thật, tạo `.env.local` trong `hrm-web`:

  ```text
  VITE_API_MODE=http
  VITE_API_BASE_URL=/api/v1
  ```

  Biến `VITE_*` đóng gói vào bundle, nên không đặt bí mật ở đây. Tệp `.env.local` không được commit (đã có trong `.gitignore`).

Sau khi đổi `.env.local`, dừng và chạy lại `npm run dev`. Vite không nạp lại biến này khi đang chạy.

### Kiểm tra kiểu và lint

```powershell
npx tsc -b
npx eslint .
npm run build
```

`npm run build` tạo `dist/`. Chạy `npm run preview` để xem bản build.

## 3. Cách B — container nginx

Giống môi trường triển khai: SPA đã build, nginx phục vụ và chuyển `/api` sang `hrm.api`. Yêu cầu backend chạy trong container (`hrm/src/docker-compose.yml`) và hạ tầng (`docker-compose.infra.yml`) đã chạy, vì nginx gọi `hrm.api` qua `hrm-net`.

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
docker compose up -d --build
```

Mở http://localhost:5173. Build trong container dùng `VITE_API_MODE=http`, nên dữ liệu đi qua API thật.

Kiểm tra proxy:

```powershell
curl -i http://localhost:5173/api/v1/onboarding/processes -H "X-Dev-User-Id: 1" -H "X-Dev-Roles: ONB_HR"
```

Correct when it returns `200` (or a business-error JSON from the API), not the SPA's HTML.

Dừng: `docker compose down` trong `hrm\src\hrm-web`.

## 4. Lưu ý

- The container and `npm run dev` both use port 5173. Run only one of them.
- Nếu sửa `nginx.conf`, rebuild: `docker compose up -d --build`.
- Hot reload không áp dụng cho container. Sửa code frontend thì chạy cách A.
- Khi `npm install` cài lại `node_modules` trên Windows sau khi build trong Linux, Vite có thể báo thiếu binding native. Xoá `node_modules` rồi `npm install` trên Windows.

## 5. Sự cố

| Symptom | Cause | How to handle |
|---|---|---|
| `Failed to resolve import "…"` | New package not installed | `npm install`, then restart Vite |
| Trang trắng, lỗi CORS trên `/api` | Gọi API trực tiếp từ domain khác | Dùng proxy `/api` của Vite (cách A) hoặc nginx (cách B) |
| `/api` returns HTML instead of JSON | Backend is not running or the proxy is wrong | Check `http://localhost:5145/health`; for method B check `docker compose logs hrm-web` |
| Container báo `host not found` khi gọi `/api` | Backend chưa chạy trong `hrm-net` | Chạy `docker compose up -d` trong `hrm\src`; nginx tự phân giải lại khi backend lên |
| Dữ liệu mẫu thay vì dữ liệu thật | `VITE_API_MODE=mock` | Đặt `VITE_API_MODE=http` trong `.env.local` và khởi động lại Vite |
| `docker compose up` fails with `npm ci` | `package-lock.json` does not match `package.json` | Run `npm install` on your machine, then commit `package-lock.json` |
