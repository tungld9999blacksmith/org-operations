# Cài đặt, lệnh và cấu hình môi trường frontend

Tài liệu này mô tả cách chạy `hrm/src/hrm-web` trên máy Windows: lệnh, biến môi trường, proxy và chạy trong container.

## 1. Yêu cầu

| Component | Version | Notes |
|---|---|---|
| Node.js | 22 LTS | Dockerfile dùng `node:22-alpine`. Kiểm tra: `node --version` |
| npm | bundled with Node | The repo has `package-lock.json`; use `npm`, not yarn or pnpm |
| Hệ điều hành | Windows | `vite build` chạy ổn trên Windows. Build trong Linux cần cài lại `node_modules` đúng nền tảng (xem mục 7) |

Vị trí: `hrm/src/hrm-web`. Thư mục này nằm trong git repo `hrm`.

## 2. Lệnh

| Lệnh | Việc làm | Ghi chú |
|---|---|---|
| `npm install` | Installs dependencies from `package-lock.json` | First time and whenever `package.json` changes |
| `npm run dev` | Vite dev server, HMR, port 5173 | Proxies `/api` to `http://localhost:5145` |
| `npm run build` | `tsc -b` then `vite build` | Outputs the `dist/` folder |
| `npm run lint` | ESLint for the whole project | Includes folder boundary rules |
| `npm run preview` | Serves the built `dist/` | Used to check the build |
| `npx tsc -b` | Type check only | Faster than `build` |

Chưa có lệnh test. Xem [testing-and-quality.md](testing-and-quality.md).

## 3. Biến môi trường

Vite đọc biến có tiền tố `VITE_` từ `.env`, `.env.local` và `.env.<mode>` trong `hrm-web/`. Mọi biến `VITE_*` được đóng gói vào bundle, nên **không** đặt bí mật ở đây.

| Biến | Mặc định trong code | Ý nghĩa |
|---|---|---|
| `VITE_API_MODE` | `mock` | `mock`: sample data in `modules/<module>/mocks`. `http`: calls the backend |
| `VITE_API_BASE_URL` | `/api/v1` | URL prefix of the API. Read in `src/config/api.config.ts` |
| `PORT` | `5173` | Dev server port (read only in `vite.config.ts`) |
| `services__hrm-api__http__0` | none | Variable provided by Aspire when running through AppHost; `vite.config.ts` uses it as the proxy target |

Tạo `.env.local` để đổi cục bộ (không commit, đã có trong `.gitignore`):

```text
VITE_API_MODE=http
VITE_API_BASE_URL=/api/v1
```

Vite chỉ đọc `.env` khi khởi động. Sau khi đổi, dừng và chạy lại `npm run dev`.

## 4. Proxy dev

`vite.config.ts` chuyển mọi request `/api` sang đích:

1. `services__hrm-api__https__0` nếu có (AppHost, HTTPS);
2. `services__hrm-api__http__0` nếu có (AppHost, HTTP);
3. `http://localhost:5145` (mặc định, khi chạy backend bằng Visual Studio hoặc `dotnet run`).

Nhờ proxy, frontend gọi `/api/v1/...` cùng origin, không cần CORS. Kiểm tra:

```powershell
curl -i http://localhost:5173/api/v1/onboarding/processes -H "X-Dev-User-Id: 1" -H "X-Dev-Roles: ONB_HR"
```

Correct when it returns JSON from the backend (200 or a business error). If it returns HTML, the proxy cannot reach the backend.

## 5. Chạy trong container

`hrm-web/Dockerfile` có hai stage:

| Stage | Base | Việc làm |
|---|---|---|
| `build` | `node:22-alpine` | `npm ci`, `npm run build` with `VITE_API_MODE=http`, `VITE_API_BASE_URL=/api/v1` |
| `final` | `nginxinc/nginx-unprivileged:1.27-alpine` | Serves `dist/`, proxies `/api` to `hrm.api:8080`, supports websocket |

Build và chạy (từ `hrm/src/hrm-web`, sau khi hạ tầng và backend đã chạy):

```powershell
docker compose up -d --build
```

Mở `http://localhost:5173`. Cổng publish chỉ có trên `127.0.0.1`. Xem [../../local-scripts.md](../../local-scripts.md) để dùng script `dev-stack -WithWeb` thay cho lệnh trên.

Note:

- The container and `npm run dev` both use port 5173. Run only one of them.
- Build trong container chạy `npm ci` trên Linux và tải lại dependency cho Linux, nên không bị lỗi binding của Windows.
- Sửa `nginx.conf` thì phải build lại image.
- Container không có hot reload.

Chi tiết cấu hình nginx: `hrm-web/nginx.conf`. Phần `/api/` dùng biến để nginx không lỗi khi backend chưa chạy lúc khởi động; `resolver 127.0.0.11` là DNS nội bộ của Docker.

## 6. Build và kiểm bản build

```powershell
npm run build
npm run preview          # mở http://localhost:4173
```

`npm run build` chạy `tsc -b` trước. Nếu kiểu lỗi, build dừng ngay, không tạo `dist/`.

## 7. Khi `node_modules` lỗi

| Symptom | Cause | How to handle |
|---|---|---|
| `Failed to resolve import "…"` | New package not installed | `npm install`, then run `npm run dev` again (Vite remembers the previous error) |
| `Cannot find module @rolldown/binding-…` or similar | `node_modules` installed on another OS | Delete `node_modules`, run `npm install` on the current machine |
| `npm ci` fails in Docker | `package-lock.json` does not match `package.json` | Run `npm install` locally, commit the lock file |
| `npm install` changes many lines in the lock file | Different npm version | Use the same npm 10+ with Node 22; if it only changes `peer` flags, revert with `git checkout -- package-lock.json` |
| Vite reports port 5173 is busy | The `hrm-web` container is running | `docker compose down` in `hrm-web`, or change `PORT` |
| Trang trắng sau khi build | Đường dẫn asset hoặc lỗi runtime | Mở console trình duyệt; kiểm `npm run preview` |

## 8. Liên quan

- [project-structure.md](project-structure.md): cấu trúc thư mục.
- [api-integration.md](api-integration.md): biến `VITE_API_MODE` ảnh hưởng tới gọi API thế nào.
- [../../RUN_LOCAL_DEBUG_FRONTEND.md](../../RUN_LOCAL_DEBUG_FRONTEND.md): chạy frontend cùng backend local.
