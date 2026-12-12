# Script điều khiển compose local

Thư mục `hrm/src/scripts/` có ba script, mỗi script có hai bản: PowerShell (`.ps1`, chạy trên Windows PowerShell 5.1 và PowerShell 7) và shell (`.sh`, chạy trên Git Bash). Hai bản có cùng tham số và cùng hành vi. Script này dựa trên `infra-stack` và `dev-stack` của EV Care, bỏ phần Railway, phần git hook và phần ghi log AI.

| Script | Việc làm | Chi tiết |
|---|---|---|
| `infra-stack` | Infrastructure: PostgreSQL, Redis, RedisInsight, Qdrant | Section 2 |
| `dev-stack` | Whole stack: infrastructure, backend, optional observability and frontend | Section 3 |
| `compose-build` | Validates configuration and builds images (backend, web) | Section 4 |
| `_common` | Shared functions (not run directly) | — |

## 1. Preparation

- Docker Desktop đang chạy. Các script kiểm tra trước và báo lỗi nếu daemon chưa sẵn sàng.
- Chạy từ `hrm\src` (PowerShell) hoặc `hrm/src` (Git Bash). Các script tự chuyển về thư mục của chúng, nên đường dẫn tương đối luôn đúng.
- PowerShell: nếu bị chặn khi chạy script, dùng `powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\dev-stack.ps1 up` hoặc đặt policy cho người dùng: `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`.
- Git Bash: cấp quyền thực thi nếu cần: `chmod +x scripts/*.sh`.

Cú pháp:

| | PowerShell | Git Bash |
|---|---|---|
| Hành động | `.\scripts\dev-stack.ps1 up` | `./scripts/dev-stack.sh up` |
| Tham số có tên | `-WithObservability -WithWeb -Build` | `--with-observability --with-web --build` |
| Bỏ xác nhận | `-Force` | `-f` hoặc `--force` |
| Help | `Get-Help .\scripts\dev-stack.ps1 -Full` | `./scripts/compose-build.sh --help` |

## 2. infra-stack: hạ tầng

Hạ tầng phải chạy đầu tiên: file `docker-compose.infra.yml` tạo network `hrm-net` mà các stack khác nối vào.

| Action | What to do |
|---|---|
| `up` (default) | Starts, warns if port 5432 or 6379 is held by another process, waits for PostgreSQL and Redis to be healthy |
| `wait` | Only waits for healthy, does not start |
| `down` | Stops and removes containers, keeps volumes |
| `ps` | Status |
| `logs` | Log realtime |
| `clean` | Deletes volumes as well. Asks for confirmation: type `YES`. Without confirmation nothing is deleted |

Tham số bổ sung: `-TimeoutSec` (PowerShell) hoặc `--timeout` (sh), mặc định 120 giây.

```powershell
.\scripts\infra-stack.ps1 up
.\scripts\infra-stack.ps1 down
```

```bash
./scripts/infra-stack.sh up
./scripts/infra-stack.sh clean --force   # MẤT DỮ LIỆU
```

## 3. dev-stack: toàn bộ stack

Thứ tự khi `up`: hạ tầng, backend (`docker-compose.yml` cộng `docker-compose.override.yml`), observability (nếu có cờ), frontend (nếu có cờ). Cuối cùng script chờ `http://127.0.0.1:5145/health` trả 200, tối đa 180 giây.

| Action | What to do |
|---|---|
| `up` | Starts the stacks. `-Build` rebuilds the backend image (and the frontend if `-WithWeb` is set) |
| `down` | Stops in reverse order, keeps volumes. Stops observability and frontend only if the matching flag is set |
| `restart` | Restart `hrm.api` |
| `ps` | Status of each stack |
| `logs` | Log `hrm.api` realtime |
| `clean` | Deletes volumes of every stack, asks for confirmation |

```powershell
.\scripts\dev-stack.ps1 up                              # hạ tầng + backend
.\scripts\dev-stack.ps1 up -WithObservability -WithWeb -Build
.\scripts\dev-stack.ps1 down -WithObservability -WithWeb
```

```bash
./scripts/dev-stack.sh up --with-observability --with-web
./scripts/dev-stack.sh restart
```

Note:

- Frontend trong container và `npm run dev` dùng cùng cổng 5173. Chỉ bật một trong hai.
- Backend tự áp migration khi khởi động ở Development. Xem [backend/guide/migrations.md](backend/guide/migrations.md).
- Nếu backend khởi động trước khi PostgreSQL sẵn sàng, container tự khởi động lại (`restart: on-failure`). Script chờ `/health` nên không cần làm gì thêm.

## 4. compose-build: kiểm tra và build

Mặc định chỉ kiểm tra (dry-run): validate cú pháp compose và in danh sách service sẽ build. Thêm `-Build` (hoặc `--build`) để build thật. Log build luôn được ghi vào `src/logs/compose-build-<thời gian>.log` (thư mục này đã nằm trong `.gitignore`).

| Target | Validate | Build |
|---|---|---|
| `backend` (default) | `docker-compose.yml` | `hrm.api` |
| `web` | `hrm-web/docker-compose.yml` | `hrm-web` |
| `all` | backend và web | backend và web |
| `infra` | `docker-compose.infra.yml` | none (validation only) |
| `observability` | `observability/docker-compose.yml` | none (validation only) |

```powershell
.\scripts\compose-build.ps1                              # dry-run backend
.\scripts\compose-build.ps1 -Target all -Build
.\scripts\compose-build.ps1 -Target backend -Build -NoCache
```

```bash
./scripts/compose-build.sh                               # dry-run backend
./scripts/compose-build.sh --target all --build
./scripts/compose-build.sh --target backend --build --no-cache --pull
```

Khi build lỗi, script in 50 dòng log cuối và thoát với mã lỗi của docker. Xem đầy đủ trong file log được in ra.

Cache: `.dockerignore` của `hrm/src` loại `scripts/`, `logs/`, `hrm-web/`, `Tests/` nên sửa script không làm vô hiệu cache của backend. Build backend khi không đổi code mất vài giây.

## 5. Thứ tự thường dùng

```text
Lần đầu / sau khi đổi Dockerfile:
  compose-build -Target all -Build
  infra-stack up
  dev-stack up -WithObservability -WithWeb

Hằng ngày:
  infra-stack up          (nếu chưa chạy)
  dev-stack up
  ... debug trong Visual Studio 2026 (profile http-infra) hoặc dùng container ...
  dev-stack down

Dọn dẹp (MẤT DỮ LIỆU):
  dev-stack clean
```

## 6. Incidents

| Symptom | Cause | How to handle |
|---|---|---|
| `Docker daemon is not running` | Docker Desktop is not open or the engine is not ready | Open Docker Desktop, wait for the engine, try again |
| `Port 5432 is held by 'postgres'` | PostgreSQL installed on Windows is running | Stop that service in `services.msc` |
| `Backend does not return 200 at /health after 180 seconds` | PostgreSQL or Redis is not healthy, or a migration failed | `dev-stack logs`; check `infra-stack ps` |
| Cảnh báo `volume ... was created for project "hrm"` | Volume tạo từ khi chỉ có một project `hrm`. Compose vẫn dùng đúng volume | Có thể bỏ qua |
| Script PowerShell báo `running scripts is disabled` | Execution policy | Xem mục 1 |
| Build `THẤT BẠI` | Lỗi trong Dockerfile hoặc code | Đọc 50 dòng cuối, hoặc mở file log |
| `Target không hợp lệ` (PowerShell) | `ValidateSet` rejects the value | Use one of the targets in section 4 |

## 7. Liên quan

- [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md): hạ tầng và kết nối.
- [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md): debug backend.
- [README.md](README.md): bốn môi trường và thứ tự khởi động.
