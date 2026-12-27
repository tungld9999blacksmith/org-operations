# Run the frontend (hrm-web) locally

The frontend is a React + Vite + TypeScript application in `hrm/src/hrm-web`. There are two ways to run it: the dev server with HMR (recommended when editing the UI), or the nginx container (like the deployment environment).

> The frontend is React, not Blazor. UI rules and structure: `hrm/src/hrm-web/README.md` and `hrm/src/hrm-web/CLAUDE.md`.

## 1. Preparation

- Node.js 22 LTS: `node --version`.
- Install packages (only the first time or when `package.json` changes):

  ```powershell
  cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
  npm install
  ```

- The backend is running on port 5145 (see [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md)) if you want real data.

## 2. Option A — dev server (recommended)

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
npm run dev
```

Open http://localhost:5173.

- Vite proxy `/api` to `http://localhost:5145` (default in `vite.config.ts`). When run through Aspire, the proxy reads the variable `services__hrm-api__http__0`.
- The default `VITE_API_MODE` is `mock` (sample data in `modules/<module>/mocks`). To call the real API, create `.env.local` in `hrm-web`:

  ```text
  VITE_API_MODE=http
  VITE_API_BASE_URL=/api/v1
  ```

  Variables `VITE_*` are bundled, so do not put secrets here. The file `.env.local` is not committed (already in `.gitignore`).

After changing `.env.local`, stop and run `npm run dev`again. Vite does not reload this variable while running.

### Type check and lint

```powershell
npx tsc -b
npx eslint .
npm run build
```

`npm run build` creates `dist/`. Run `npm run preview` to view the build.

## 3. Option B — nginx container

Like the deployment environment: a built SPA, served by nginx, which forwards `/api` to `hrm.api`. The backend must be running in a container (`hrm/src/docker-compose.yml`) and the infrastructure (`docker-compose.infra.yml`) must be running, because nginx calls `hrm.api` through `hrm-net`.

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src\hrm-web
docker compose up -d --build
```

Open http://localhost:5173. The container build uses `VITE_API_MODE=http`, so data goes through the real API.

Check the proxy:

```powershell
curl -i http://localhost:5173/api/v1/onboarding/processes -H "X-Dev-User-Id: 1" -H "X-Dev-Roles: ONB_HR"
```

Correct when it returns `200` (or a business-error JSON from the API), not the SPA's HTML.

Stop: `docker compose down` in `hrm\src\hrm-web`.

## 4. Notes

- The container and `npm run dev` both use port 5173. Run only one of them.
- If you edit `nginx.conf`, rebuild: `docker compose up -d --build`.
- Hot reload does not apply to containers. When you edit frontend code, use option A.
- When `npm install` reinstalls `node_modules` on Windows after a Linux build, Vite may report a missing native binding. Delete `node_modules` then `npm install` on Windows.

## 5. Troubleshooting

| Symptom | Cause | How to handle |
|---|---|---|
| `Failed to resolve import "…"` | New package not installed | `npm install`, then restart Vite |
| Blank page, CORS error on `/api` | Calling the API directly from another domain | Use the proxy `/api` of Vite (option A) or nginx (option B) |
| `/api` returns HTML instead of JSON | Backend is not running or the proxy is wrong | Check `http://localhost:5145/health`; for method B check `docker compose logs hrm-web` |
| The container reports `host not found` when calling `/api` | The backend is not running in `hrm-net` | Run `docker compose up -d` in `hrm\src`; nginx resolves the name again when the backend is up |
| Sample data instead of real data | `VITE_API_MODE=mock` | Set `VITE_API_MODE=http` in `.env.local` and restart Vite |
| `docker compose up` fails with `npm ci` | `package-lock.json` does not match `package.json` | Run `npm install` on your machine, then commit `package-lock.json` |
