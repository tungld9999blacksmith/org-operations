# Call the backend from the frontend

This document describes how the frontend calls `/api/v1`, handles errors, and moves a screen from sample data to the real API. The API contract is `openapi.yaml` (the source of truth); TypeScript models must be generated from it.

> Status: the HTTP layer exists (`shared/api/http-client.ts`, `problem-details.ts`). There are no API functions, TanStack Query hooks, or generated models in `modules/`yet. The whole prototype currently runs on the mock store. Section 6 describes the remaining work.

## 1. Two modes

| `VITE_API_MODE` | Data source | When |
|---|---|---|
| `mock` (default) | `modules/<m>/mocks/` through `services/*.store.ts` | Build the UI before the backend exists |
| `http` | Backend `/api/v1` | Integration checks, real environment |

Read in `src/config/api.config.ts`:

```ts
export const API_CONFIG = {
  baseUrl: import.meta.env.VITE_API_BASE_URL ?? "/api/v1",
  mode: (import.meta.env.VITE_API_MODE ?? "mock") as "mock" | "http",
} as const
```

Pages do not branch on `mode`. The hook decides the data source, so pages do not change when the mode changes.

## 2. `http`: shared call function

`src/shared/api/http-client.ts` is the only place that calls `fetch` for the API:

```ts
export async function http<T>(path: string, options: RequestOptions = {}): Promise<T>
```

- `path` starts with `/`, appended after `API_CONFIG.baseUrl`: `http<Process>("/onboarding/processes/1")`.
- `body` is an object, passed through `JSON.stringify` and sets `Content-Type: application/json`.
- `idempotencyKey` sends the header `Idempotency-Key` for actions that may be sent again (openapi, publish section).
- On success it returns JSON, or `undefined` for `204`.
- On failure it throws `ApiError`, mang `ProblemDetails` from the server.

The Bearer token is not attached yet because OIDC does not exist (ADR-016). When it does, add it in `headers` in `http-client.ts`, in one place only.

## 3. Errors: `ProblemDetails` and `ApiError`

The backend returns `application/problem+json` (xem [../../../backend/guide/api.md](../../backend/guide/api.md)):

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process not eligible for publishing",
  "status": 422,
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "traceId": "00-83804babb140d0680b952d5716da27b4-c7fd6d0c58ab8015-01",
  "violations": [{ "rule": "BR-ONB-16", "target": "step:1", "message": "Step \"Receive laptop\" has no location." }]
}
```

`src/shared/api/problem-details.ts` defines the type `ProblemDetails` and the class `ApiError`:

```ts
const err = caught instanceof ApiError ? caught : null
if (err?.errorCode === "BUSINESS_CONFLICT") { /* reload, then tell the user */ }
if (err?.status === 422) { /* show err.problem.violations */ }
```

Handle errors by `errorCode`, not by `detail` (the string can change):

| Code | HTTP | Frontend handling |
|---|---|---|
| `VALIDATION_FAILED` | 400 | Attach the error to the field by `errors[field name]` (`aria-invalid="true"`, error caption below) |
| `AUTH_INVALID_CREDENTIALS` | 401 | Redirect to the sign-in page (when OIDC exists) |
| `ACCESS_DENIED` | 403 | Shows a not-enough-permission message; hides related buttons |
| `RESOURCE_NOT_FOUND` | 404 | "Not found" page, or back to the list |
| `BUSINESS_CONFLICT` | 409 | Reload the data, show "the data has changed", state what to do |
| `CASE_ALREADY_OPEN` | 409 | Names the email and the process that holds the case |
| `PUBLISH_VALIDATION_FAILED` | 422 | List `violations[]`, pointing to the step or new hire |
| `INTERNAL_SERVER_ERROR` | 500 | General message with the `traceId` |

User messages are written in English in the frontend; do not use the raw `detail` from the server as the final message when `detail` does not say what the user should do.

Show a toast (`useToast`) for short messages, or `MessageBar` for errors tied to an area of the page.

## 4. Hook TanStack Query

TanStack Query is configured in `app/providers.tsx` (`QueryClientProvider`). Hook naming:

- Read: `use<Resource>Query` (for example `useProcessQuery(processId)`).
- Ghi: `use<OperationId>Mutation` (for example `usePublishProcessMutation`).

Read sample (will be in `modules/onboarding/hooks/`):

```ts
export function useProcessQuery(processId: number) {
  return useQuery({
    queryKey: ["onboarding", "process", processId],
    queryFn: () => getProcess(processId),
    enabled: processId > 0,
  })
}
```

Sample for writing and refreshing data:

```ts
export function usePublishProcessMutation(processId: number) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: () => publishProcess(processId),
    onSuccess: () => qc.invalidateQueries({ queryKey: ["onboarding", "process", processId] }),
  })
}
```

Rules:

- `queryKey` starts with the module, then the resource, then the id. This way `invalidateQueries` refreshes the right scope.
- `mutation` does not retry by default (`retry: false`). A write could be sent twice if it retried by itself.
- A write sends the `version` it read, so that the backend can check the optimistic lock. On `409`, refresh the data.
- Do not call `setState` from server data; let TanStack Query manage the cache.
- `staleTime` defaults to 30 seconds. Do not lower it to 0 for every query.

## 5. Models: generated, not written by hand

Models that match the backend are generated from `openapi.yaml` (ADR-003, CLAUDE.md section 12). The tool `tools/api_sync` reads `/openapi/v1.json` of the running API:

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm
python tools\api_sync\api_sync.py check     # which DTOs changed
python tools\api_sync\api_sync.py sync      # generate TypeScript into hrm-web
```

Output: `src/shared/api/generated/api-models.ts`. In `modules/<m>/models/`:

- `*.api.model.ts`: types that match the API. Import from `@/shared/api/generated/api-models` and re-export with clear names, never edited by hand.
- `*.dto.model.ts`: UI types, mapped from the API. They contain no logic.

Status: the folder `shared/api/generated/` **has no** files yet. Update this section when they are generated. Do not write DTO types by hand in place of the generation step.

Sample data for tests is generated with `api_sync mock` and a fixed seed (see [../../DEV_GUIDE.md](../../DEV_GUIDE.md) section 7).

## 6. Move a screen to the API

Steps for one screen; do not move a whole module at once:

1. Find the `operationId` of the screen in `openapi.yaml`. Write it in the comment at the top of the hook.
2. Generate the models (section 5). Check that `check` and `sync` has no errors.
3. Write the call function in `modules/<m>/api/<resource>.api.ts`, one function per operationId, using `http`:

   ```ts
   export const getProcess = (processId: number) => http<ProcessDetail>(`/onboarding/processes/${processId}`)
   ```

4. Write the hook in `modules/<m>/hooks/` (section 4).
5. In the page, replace `onbProcessStore.useStore()` with the hook. Keep the page’s props (see `shared/lib/store.ts`: "keep the hook signature in the page").
6. Take the matching sample data out of the path, but keep the file `mocks/` until both modes work well.
7. Run `VITE_API_MODE=http` and compare with `mock`.
8. When every screen of `services/` is moved, delete `services/` and `mocks/` (TD-04).

## 7. Environment variables and URL

- `VITE_API_BASE_URL` defaults to `/api/v1` (same origin). Do not put an absolute backend URL in the code.
- In dev, Vite proxies `/api` to the backend (see [setup-and-commands.md](setup-and-commands.md) section 4).
- In a container, nginx proxies `/api/` to `hrm.api:8080`.

Do not put a real backend address in `VITE_*`. This variable goes into the bundle.

## 8. Notes

- There is no automatic retry in `http`. Queries retry 2 times by the TanStack Query configuration; mutations do not retry.
- Requests are not canceled on navigation yet. Use `signal` of `fetch` through `RequestOptions` when needed (the type already accepts `RequestInit`).
- There is no automatic Idempotency-Key. Send it by hand for actions that need it, for example publish.
- Displayed times and due dates come from the server (`dueAt`, `timeStatus`). Do not recalculate time status in the UI, except in the prototype (`shared/lib/time-status.ts`).
