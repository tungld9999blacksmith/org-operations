# Gọi backend từ frontend

Tài liệu này mô tả cách frontend gọi `/api/v1`, xử lý lỗi, và cách chuyển một màn từ dữ liệu mẫu sang API thật. Hợp đồng API là `openapi.yaml` (nguồn sự thật); model TypeScript phải sinh từ đó.

> Trạng thái: lớp HTTP đã có (`shared/api/http-client.ts`, `problem-details.ts`). Chưa có hàm gọi API nào, hook TanStack Query nào hay model sinh tự động nào trong `modules/`. Toàn bộ prototype hiện chạy trên store mock. Mục 6 mô tả việc còn lại.

## 1. Hai chế độ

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

Trang không rẽ nhánh theo `mode`. Hook quyết định nguồn dữ liệu. Nhờ đó trang không đổi khi chuyển chế độ.

## 2. `http`: hàm gọi chung

`src/shared/api/http-client.ts` là nơi duy nhất gọi `fetch` cho API:

```ts
export async function http<T>(path: string, options: RequestOptions = {}): Promise<T>
```

- `path` bắt đầu bằng `/`, nối sau `API_CONFIG.baseUrl`: `http<Process>("/onboarding/processes/1")`.
- `body` là object, được `JSON.stringify` và đặt `Content-Type: application/json`.
- `idempotencyKey` gửi header `Idempotency-Key` cho thao tác có thể bị gửi lại (openapi, mục publish).
- Thành công trả JSON, hoặc `undefined` khi `204`.
- Thất bại ném `ApiError`, mang `ProblemDetails` của server.

Token Bearer chưa gắn vì OIDC chưa có (ADR-016). Khi có, thêm vào `headers` trong `http-client.ts`, một chỗ duy nhất.

## 3. Lỗi: `ProblemDetails` và `ApiError`

Backend trả `application/problem+json` (xem [../../../backend/guide/api.md](../../backend/guide/api.md)):

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process not eligible for publishing",
  "status": 422,
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "traceId": "00-83804babb140d0680b952d5716da27b4-c7fd6d0c58ab8015-01",
  "violations": [{ "rule": "BR-ONB-16", "target": "step:1", "message": "Chặng \"Nhận máy tính\" chưa có địa điểm." }]
}
```

`src/shared/api/problem-details.ts` định nghĩa kiểu `ProblemDetails` và lớp `ApiError`:

```ts
const err = caught instanceof ApiError ? caught : null
if (err?.errorCode === "BUSINESS_CONFLICT") { /* tải lại rồi báo người dùng */ }
if (err?.status === 422) { /* hiển thị err.problem.violations */ }
```

Quy tắc xử lý theo `errorCode`, không theo `detail` (chuỗi có thể đổi):

| Mã | HTTP | Xử lý ở frontend |
|---|---|---|
| `VALIDATION_FAILED` | 400 | Attach the error to the field by `errors[field name]` (`aria-invalid="true"`, error caption below) |
| `AUTH_INVALID_CREDENTIALS` | 401 | Redirect to the sign-in page (when OIDC exists) |
| `ACCESS_DENIED` | 403 | Shows a not-enough-permission message; hides related buttons |
| `RESOURCE_NOT_FOUND` | 404 | "Not found" page, or back to the list |
| `BUSINESS_CONFLICT` | 409 | Reload the data, show "the data has changed", state what to do |
| `CASE_ALREADY_OPEN` | 409 | Names the email and the process that holds the case |
| `PUBLISH_VALIDATION_FAILED` | 422 | List `violations[]`, pointing to the step or new hire |
| `INTERNAL_SERVER_ERROR` | 500 | Thông báo chung kèm `traceId` |

Thông báo tiếng Việt viết ở frontend, không lấy nguyên `detail` của server làm thông báo cuối cùng khi `detail` chưa phải tiếng Việt chuẩn.

Hiển thị bằng toast (`useToast`) cho thông báo ngắn, hoặc `MessageBar` cho lỗi gắn với một khu vực trên trang.

## 4. Hook TanStack Query

TanStack Query đã được cấu hình trong `app/providers.tsx` (`QueryClientProvider`). Quy ước đặt tên hook:

- Đọc: `use<Resource>Query` (ví dụ `useProcessQuery(processId)`).
- Ghi: `use<OperationId>Mutation` (ví dụ `usePublishProcessMutation`).

Mẫu đọc (sẽ đặt ở `modules/onboarding/hooks/`):

```ts
export function useProcessQuery(processId: number) {
  return useQuery({
    queryKey: ["onboarding", "process", processId],
    queryFn: () => getProcess(processId),
    enabled: processId > 0,
  })
}
```

Mẫu ghi và làm mới dữ liệu:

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

- `queryKey` bắt đầu bằng module, rồi resource, rồi id. Nhờ đó `invalidateQueries` làm mới đúng phạm vi.
- `mutation` mặc định không retry (`retry: false`). Thao tác ghi có thể bị gửi trùng nếu tự retry.
- Thao tác ghi gửi `version` đã đọc để backend kiểm khoá lạc quan. Khi nhận `409`, làm mới dữ liệu.
- Không gọi `setState` từ dữ liệu server; để TanStack Query quản lý cache.
- `staleTime` mặc định 30 giây. Đừng hạ xuống 0 cho mọi query.

## 5. Model: sinh, không viết tay

Model khớp backend sinh từ `openapi.yaml` (ADR-003, CLAUDE.md mục 12). Công cụ `tools/api_sync` đọc `/openapi/v1.json` của API đang chạy:

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm
python tools\api_sync\api_sync.py check     # DTO nào đổi
python tools\api_sync\api_sync.py sync      # sinh TypeScript vào hrm-web
```

Output: `src/shared/api/generated/api-models.ts`. In `modules/<m>/models/`:

- `*.api.model.ts`: kiểu khớp API. Import từ `@/shared/api/generated/api-models` và re-export có tên rõ, không sửa tay.
- `*.dto.model.ts`: kiểu UI, map từ API. Không chứa logic.

Trạng thái: thư mục `shared/api/generated/` **chưa có** file nào. Khi sinh xong, cập nhật mục này. Không viết kiểu DTO bằng tay để thay cho bước sinh.

Dữ liệu mẫu cho test sinh bằng `api_sync mock` với seed cố định (xem [../../DEV_GUIDE.md](../../DEV_GUIDE.md) mục 7).

## 6. Chuyển một màn sang API

Thứ tự cho một màn, không chuyển cả module một lúc:

1. Xác định `operationId` của màn trong `openapi.yaml`. Ghi vào comment đầu hook.
2. Sinh model (mục 5). Kiểm `check` và `sync` không lỗi.
3. Viết hàm gọi trong `modules/<m>/api/<resource>.api.ts`, một hàm một operationId, dùng `http`:

   ```ts
   export const getProcess = (processId: number) => http<ProcessDetail>(`/onboarding/processes/${processId}`)
   ```

4. Viết hook trong `modules/<m>/hooks/` (mục 4).
5. Trong trang, thay `onbProcessStore.useStore()` bằng hook. Giữ nguyên props của trang (xem `shared/lib/store.ts`: "giữ nguyên chữ ký hook ở page").
6. Đưa dữ liệu mẫu tương ứng ra khỏi đường đi, nhưng giữ file `mocks/` đến khi cả hai chế độ chạy tốt.
7. Chạy `VITE_API_MODE=http` và so sánh với `mock`.
8. Khi mọi màn của `services/` đã chuyển, xoá `services/` và `mocks/` (TD-04).

## 7. Biến môi trường và URL

- `VITE_API_BASE_URL` mặc định `/api/v1` (cùng origin). Không đặt URL tuyệt đối của backend trong code.
- Ở dev, Vite proxy `/api` sang backend (xem [../setup-and-commands.md](setup-and-commands.md) mục 4).
- Ở container, nginx proxy `/api/` sang `hrm.api:8080`.

Không đặt địa chỉ backend thật vào `VITE_*`. Biến này đi vào bundle.

## 8. Lưu ý

- Chưa có retry tự động trong `http`. Query retry 2 lần theo cấu hình TanStack Query; mutation không retry.
- Chưa có hủy request khi chuyển trang. Dùng `signal` của `fetch` qua `RequestOptions` khi cần (kiểu đã nhận `RequestInit`).
- Chưa có Idempotency-Key tự động. Gửi thủ công cho thao tác cần, ví dụ publish.
- Thời điểm và hạn hiển thị lấy từ server (`dueAt`, `timeStatus`). Không tự tính lại trạng thái thời gian trong UI trừ khi là prototype (`shared/lib/time-status.ts`).
