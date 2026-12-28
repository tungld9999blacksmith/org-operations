# Frontend installation, commands, and environment configuration

This document describes how to run `hrm/src/hrm-web` on a Windows machine: commands, environment variables, proxy, and running in a container.

## 1. Requirements

| Component | Version | Notes |
|---|---|---|
| Node.js | 22 LTS | The Dockerfile uses `node:22-alpine`. Check that: `node --version` |
| npm | bundled with Node | The repo has `package-lock.json`; use `npm`, not yarn or pnpm |
| Operating system | Windows | `vite build` works well on Windows. A Linux build needs a reinstall of `node_modules` for the right platform (see section 7) |

Location: `hrm/src/hrm-web`. This folder is in the git repo `hrm`.

## 2. Commands

| Command | What it does | Notes |
|---|---|---|
| `npm install` | Installs dependencies from `package-lock.json` | First time and whenever `package.json` changes |
| `npm run dev` | Vite dev server, HMR, port 5173 | Proxies `/api` to `http://localhost:5145` |
| `npm run build` | `tsc -b` then `vite build` | Outputs the `dist/` folder |
| `npm run lint` | ESLint for the whole project | Includes folder boundary rules |
| `npm run preview` | Serves the built `dist/` | Used to check the build |
| `npx tsc -b` | Type check only | Faster than `build` |

There is no test command yet. See [testing-and-quality.md](testing-and-quality.md).

## 3. Environment variables

Vite reads variables with the prefix `VITE_` from `.env`, `.env.local` and `.env.<mode>` in `hrm-web/`. Every variable `VITE_*` is bundled, so **never** put secrets here.

| Variable | Default in code | Meaning |
|---|---|---|
| `VITE_API_MODE` | `mock` | `mock`: sample data in `modules/<module>/mocks`. `http`: calls the backend |
| `VITE_API_BASE_URL` | `/api/v1` | URL prefix of the API. Read in `src/config/api.config.ts` |
| `PORT` | `5173` | Dev server port (read only in `vite.config.ts`) |
| `services__hrm-api__http__0` | none | Variable provided by Aspire when running through AppHost; `vite.config.ts` uses it as the proxy target |

Create `.env.local` for local changes (not committed, already in `.gitignore`):

```text
VITE_API_MODE=http
VITE_API_BASE_URL=/api/v1
```

Vite only reads `.env` at startup. After a change, stop and run `npm run dev`.

## 4. Proxy dev

`vite.config.ts` forwards every request to `/api` to the target:

1. `services__hrm-api__https__0` if set (AppHost, HTTPS);
2. `services__hrm-api__http__0` if set (AppHost, HTTP);
3. `http://localhost:5145` (default, when the backend runs in Visual Studio or `dotnet run`).

Thanks to the proxy, the frontend calls `/api/v1/...` on the same origin, so no CORS is needed. Check:

```powershell
curl -i http://localhost:5173/api/v1/onboarding/processes -H "X-Dev-User-Id: 1" -H "X-Dev-Roles: ONB_HR"
```

Correct when it returns JSON from the backend (200 or a business error). If it returns HTML, the proxy cannot reach the backend.

## 5. Run in a container

`hrm-web/Dockerfile` has two stages:

| Stage | Base | What it does |
|---|---|---|
| `build` | `node:22-alpine` | `npm ci`, `npm run build` with `VITE_API_MODE=http`, `VITE_API_BASE_URL=/api/v1` |
| `final` | `nginxinc/nginx-unprivileged:1.27-alpine` | Serves `dist/`, proxies `/api` to `hrm.api:8080`, supports websocket |

Build and run (from `hrm/src/hrm-web`, after the infrastructure and backend are running):

```powershell
docker compose up -d --build
```

Open `http://localhost:5173`. The published port is only on `127.0.0.1`. See [../../local-scripts.md](../../local-scripts.md) to use the script `dev-stack -WithWeb` instead of the command above.

Note:

- The container and `npm run dev` both use port 5173. Run only one of them.
- The container build runs `npm ci` on Linux and downloads the dependencies for Linux, so it does not hit the Windows binding error.
- After editing `nginx.conf` , rebuild the image.
- The container has no hot reload.

nginx configuration details: `hrm-web/nginx.conf`. The part `/api/` uses a variable so that nginx does not fail when the backend is not running at startup; `resolver 127.0.0.11` is the internal DNS of Docker.

## 6. Build and check the build

```powershell
npm run build
npm run preview          # open http://localhost:4173
```

`npm run build` runs `tsc -b` first. If a type is wrong, the build stops at once and does not create `dist/`.

## 7. When `node_modules` fails

| Symptom | Cause | How to handle |
|---|---|---|
| `Failed to resolve import "…"` | New package not installed | `npm install`, then run `npm run dev` again (Vite remembers the previous error) |
| `Cannot find module @rolldown/binding-…` or similar | `node_modules` installed on another OS | Delete `node_modules`, run `npm install` on the current machine |
| `npm ci` fails in Docker | `package-lock.json` does not match `package.json` | Run `npm install` locally, commit the lock file |
| `npm install` changes many lines in the lock file | Different npm version | Use the same npm 10+ with Node 22; if it only changes `peer` flags, revert with `git checkout -- package-lock.json` |
| Vite reports port 5173 is busy | The `hrm-web` container is running | `docker compose down` in `hrm-web`, or change `PORT` |
| Blank page after the build | Asset path or runtime error | Open the browser console; check `npm run preview` |

## 8. Related

- [project-structure.md](project-structure.md): folder structure.
- [api-integration.md](api-integration.md): how the variable `VITE_API_MODE` affects API calls.
- [../../RUN_LOCAL_DEBUG_FRONTEND.md](../../RUN_LOCAL_DEBUG_FRONTEND.md): run the frontend with the local backend.
