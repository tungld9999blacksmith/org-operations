# Tài liệu API: OpenAPI, file .http và hợp đồng

HRM sinh tài liệu OpenAPI bằng `Microsoft.AspNetCore.OpenApi`. Khác với FastAPI của EV Care, **HRM không cài Swagger UI hay Scalar**: runtime chỉ phục vụ file JSON. Tài liệu này thay thế bài "Swagger UI" của EV Care.

## 1. Các nguồn tài liệu

| Nguồn | Vị trí | Dùng để |
|---|---|---|
| OpenAPI runtime | `http://localhost:5145/openapi/v1.json` (chỉ Development) | Sinh TypeScript (`tools/api_sync`), import vào Postman |
| Hợp đồng gốc | [openapi.yaml](../../../onboarding/docs/api/openapi.yaml) | Nguồn sự thật cho path, body, mã lỗi, vai trò |
| Mô tả API | [onboarding/docs/api/README.md](../../../onboarding/docs/api/README.md) | Định dạng lỗi, phân trang, mã lỗi, chính sách AI |
| File request mẫu | [HRM.Api.http](../../../src/Host/HRM.Api/HRM.Api.http) | Gửi nhanh từ Visual Studio 2026 |
| Endpoint Explorer | Visual Studio 2026 → Endpoints Explorer | Liệt kê route đang chạy |

Hợp đồng gốc và runtime có thể lệch nhau. Chưa có bước CI so khớp; khi thêm endpoint, sửa cả hai.

## 2. Bật và đọc OpenAPI

```powershell
# API đang chạy ở Development
curl http://localhost:5145/openapi/v1.json -o openapi.json
```

Trong `Program.cs`: `if (app.Environment.IsDevelopment()) app.MapOpenApi();`. Ở môi trường khác, endpoint không tồn tại (không phải lỗi).

Tên operation trong JSON là `operationId` đã đặt bằng `.WithName(...)`. Ví dụ `publishProcess`, `createStep`. Mỗi endpoint có `WithTags("Processes")` để nhóm.

## 3. Gọi thử từ Visual Studio 2026

File `Host/HRM.Api/HRM.Api.http`:

```http
@HRM.Api_HostAddress = http://localhost:5145

GET {{HRM.Api_HostAddress}}/health

###

GET {{HRM.Api_HostAddress}}/openapi/v1.json
Accept: application/json
```

Thêm request theo mẫu sau. Header giả lập bắt buộc cho các endpoint Onboarding:

```http
GET {{HRM.Api_HostAddress}}/api/v1/onboarding/processes?page=1&pageSize=20
X-Dev-User-Id: 1
X-Dev-Roles: ONB_HR
```

Mở file, bấm **Send Request** phía trên mỗi khối. Kết quả hiện ngay bên cạnh.

## 4. Xác thực

| Môi trường | Cách đăng nhập |
|---|---|
| Development | Header `X-Dev-User-Id` và `X-Dev-Roles` (xem [testing-onboarding-api.md](testing-onboarding-api.md)) |
| Staging, production | JWT từ OIDC; cấu hình `Authentication:Authority`, `Authentication:Audience` (ADR-016) |

Không có nút "Authorize" như Swagger UI. Token gửi thủ công qua header `Authorization: Bearer <token>`.

## 5. Định dạng lỗi

Mọi endpoint đều trả Problem Details (`application/problem+json`), không dùng envelope `{"error": {...}}` như EV Care:

```json
{
  "type": "https://hrm.example/problems/conflict",
  "title": "Trạng thái không cho phép thao tác",
  "status": 409,
  "detail": "Process đã được phát hành.",
  "errorCode": "BUSINESS_CONFLICT",
  "traceId": "00-9c1d-03"
}
```

Chi tiết các `errorCode` và ánh xạ HTTP ở [api.md](api.md) mục "Lỗi".

Header `traceId` lấy từ `Activity.Current` khi có OpenTelemetry. Gửi `traceId` cho người hỗ trợ để tra trên Grafana ([observability](../../observability/observability-usage.md)).

## 6. Sinh TypeScript cho frontend

Frontend không viết tay model. Công cụ `tools/api_sync` đọc `/openapi/v1.json` và sinh `hrm-web/src/shared/api/generated/api-models.ts`. Quy trình ở [CLAUDE.md](../../../CLAUDE.md) mục 12.1 và [DEV_GUIDE.md](../../DEV_GUIDE.md) mục 6.

## 7. Thêm tài liệu cho endpoint mới

- Đặt `.WithName(operationId)` khớp với `openapi.yaml`.
- Đặt `.WithTags(...)`.
- Mô tả summary và response bằng `.Produces<T>(...)` và `.ProducesProblem(...)` khi cần. Đây là phần còn thiếu trong code hiện tại.
- Cập nhật `openapi.yaml` trong cùng thay đổi.
