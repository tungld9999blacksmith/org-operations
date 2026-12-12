# Test thủ công API Onboarding qua HTTP

Tài liệu này thay thế bài "test module qua Swagger + mock EV system" của EV Care. Ở HRM không có Swagger UI, không có mock hãng xe và không có Firebase Emulator. Test bằng HTTP thật, với header giả lập đóng vai người dùng (ADR-016 chưa xong, xem [security-pii.md](security-pii.md) mục 6).

Mục đích: kiểm luồng nghiệp vụ đầu-cuối trên API đang chạy, với database thật. Đây là test thủ công, bổ trợ cho [testing.md](testing.md) (unit) và cho `IntegrationTests` khi có.

## 1. Preparation

1. Hạ tầng đang chạy ([RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md)).
2. API đang chạy, một trong ba cách:
   - Visual Studio 2026, profile `http-infra`, cổng 5145;
   - `dotnet run --project Host\HRM.Api --launch-profile http-infra`;
   - container: `docker compose up -d` trong `hrm/src`, cổng 5145.
3. Kiểm tra:

   ```powershell
   curl http://localhost:5145/health        # 200
   ```

   Nếu `503`, PostgreSQL hoặc Redis chưa sẵn sàng.

## 2. Đóng vai người dùng

In `Development`, three headers determine the caller:

| Header | Giá trị ví dụ | Ý nghĩa |
|---|---|---|
| `X-Dev-User-Id` | `1` | User id, positive number. Missing or invalid → `401` |
| `X-Dev-Roles` | `ONB_HR` | `ONB_HR`: read and write. `ONB_HR_ADMIN`: read only |
| `Content-Type` | `application/json; charset=utf-8` | Required when there is a body; `charset` keeps Vietnamese text intact |

Bảng quyền thao tác:

| Thao tác | `ONB_HR` | `ONB_HR_ADMIN` | Không có header |
|---|---|---|---|
| Read (GET) | 200 | 200 | 401 |
| Ghi (POST, PATCH, PUT, DELETE) | 2xx | 403 `ACCESS_DENIED` | 401 |

## 3. Gửi request trên Windows

PowerShell 5.1 và 7 đều dùng được. Tiếng Việt cần gửi dưới dạng byte UTF-8, nếu không dấu bị lệch:

```powershell
$base = "http://localhost:5145/api/v1/onboarding"
$hr   = @{ "X-Dev-User-Id" = "1"; "X-Dev-Roles" = "ONB_HR" }

function Send-Json($method, $url, $body) {
    $json  = $body | ConvertTo-Json -Depth 6
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($json)
    Invoke-RestMethod -Method $method -Uri $url -Headers $hr `
        -ContentType "application/json; charset=utf-8" -Body $bytes
}
```

Gọi thử lỗi (cần dùng `Invoke-WebRequest` để xem status code):

```powershell
try { Invoke-RestMethod -Uri "$base/processes" -Headers @{} } catch { $_.Exception.Response.StatusCode.value__ }   # 401
```

Với curl trong Git Bash, dùng file JSON để giữ UTF-8:

```bash
curl -s -w "\n[%{http_code}]\n" -X POST "$BASE/processes" \
  -H "X-Dev-User-Id: 1" -H "X-Dev-Roles: ONB_HR" \
  -H "Content-Type: application/json; charset=utf-8" \
  --data-binary @create-process.json
```

## 4. Luồng kiểm thử

Mỗi bước ghi mã trả về mong đợi. Bước nào không khớp là lỗi cần báo.

### 4.1 Tạo và đọc process

| # | Action | Expected |
|---|---|---|
| 1 | `POST /processes` với `type=BATCH`, `startDate` sau hôm nay, một người mới đủ thông tin | `201`, `status = DRAFT`, `code` dạng `PRC-yymm-nnn` |
| 2 | `GET /processes?page=1&pageSize=5` | `200`, có `items` và `meta` |
| 3 | `GET /processes/{id}` | `200`, `people` có một phần tử |
| 4 | `PATCH /processes/{id}` với `version` cũ (ví dụ 999) | `409 BUSINESS_CONFLICT` |
| 5 | `PATCH /processes/{id}` với `version` đúng | `200`, `version` tăng |

Body mẫu bước 1:

```json
{
  "type": "BATCH",
  "name": "Đợt 01/12/2026 · Khối Công nghệ",
  "startDate": "2026-12-01",
  "people": [
    { "fullName": "Nguyễn Hoàng Nam", "email": "nam.nguyen@example.vn", "jobTitle": "Kỹ sư phần mềm", "departmentId": 31, "source": "MANUAL" }
  ]
}
```

### 4.2 Người mới và chặng

| # | Action | Expected |
|---|---|---|
| 6 | `POST /processes/{id}/people` với người thứ hai | `200`, `added` có một phần tử |
| 7 | `POST /processes/{id}/people` với email trùng người thứ nhất | `400 VALIDATION_FAILED`, `errors` theo `people[0].email` |
| 8 | `POST /processes/{id}/steps` không có `location` | `201`, `location = null` |
| 9 | `POST /processes/{id}/steps` với `startTime = "11am"` | `400`, thông báo `StartTime phải có dạng HH:mm` |
| 10 | `PUT /processes/{id}/steps/999999` | `404 RESOURCE_NOT_FOUND` |
| 11 | `PUT /processes/{id}/steps/{stepId}` với `location` | `200`, `location` có giá trị |

Body chặng:

```json
{
  "title": "Nhận máy tính, đổi mật khẩu lần đầu",
  "phase": "DAY1",
  "dayOffset": 0,
  "startTime": "11:00",
  "endTime": "11:30",
  "location": "Tầng 5 · Quầy IT"
}
```

### 4.3 Giá trị theo người và việc chuẩn bị

| # | Action | Expected |
|---|---|---|
| 12 | `PUT /processes/{id}/steps/{stepId}/variants` với `kind = DEVICE` | `200`, `hasVariants = true` |
| 13 | `POST /processes/{id}/prep-tasks` với `dueOffset = -1` | `201`, có `dueAt` và `timeStatus` |
| 14 | `PATCH /prep-tasks/{id}` với `notApplicableReason = ""` | `400`, `errors.notApplicableReason` |
| 15 | `PATCH /prep-tasks/{id}` với `notApplicableReason = "Dùng máy mượn"` | `200`, `done = true` |

### 4.4 Phát hành (BR-ONB-16, BR-ONB-01)

| # | Action | Expected |
|---|---|---|
| 16 | `POST /processes/{id}/publish` khi chặng thiếu địa điểm | `422 PUBLISH_VALIDATION_FAILED`, `violations[]` có `rule = BR-ONB-16` |
| 17 | Sửa chặng cho đủ địa điểm, rồi publish | `200`, `status = RUNNING` |
| 18 | Publish lần nữa | `409 BUSINESS_CONFLICT` |
| 19 | `POST /processes/{id}/start-date` với ngày mới | `200`, các `dueAt` dời theo |
| 20 | Tạo process thứ hai với cùng email, thêm chặng có địa điểm, publish | `409 CASE_ALREADY_OPEN`, `errors.email` |

### 4.5 Phân quyền và rule sau phát hành

| # | Action | Expected |
|---|---|---|
| 21 | `GET /processes/{id}` với `ONB_HR_ADMIN` | `200` |
| 22 | `POST /processes` với `ONB_HR_ADMIN` | `403 ACCESS_DENIED` |
| 23 | `POST /processes/{id}/people/{personId}/remove` sau phát hành | `409` (gỡ sau phát hành chưa hỗ trợ, BR-ONB-12) |
| 24 | `GET /processes` không có header | `401` |

Ngày 2026-11-23, các bước 1–6, 8–24 đã chạy trên hạ tầng thật và khớp mong đợi. Bước 7 (email trùng khi thêm người mới) chưa chạy trên hạ tầng thật; bước 24 (không có header) đã kiểm riêng và trả `401`.

## 5. Kiểm tra trong database

Sau mỗi luồng, kiểm dữ liệu thật:

```powershell
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm -c "select id, code, status, start_date from hrm.onb_process order by id;"
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm -c "select process_id, status from hrm.onb_case;"
```

Trạng thái trong DB dùng tên C# (`Running`, `Preparing`), không phải `RUNNING`. Xem [database.md](database.md).

## 6. Khi kết quả không khớp

| Triệu chứng | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| `401` even with headers | Missing `X-Dev-User-Id`, or not in Development | Check `ASPNETCORE_ENVIRONMENT`, `Authentication:DevHeader:Enabled` |
| `400` with garbled Vietnamese | Sent without `charset=utf-8` | Use `--data-binary @file` or `[Encoding]::UTF8.GetBytes` |
| `500` | PostgreSQL stopped or migration not applied | See the API log; check `docker compose -f docker-compose.infra.yml ps` |
| `409` at step 4 | stale `version` | Reload the process and get the new `version` |
| Bước 20 không ra `409` | Process thứ nhất chưa phát hành, hoặc email khác | Kiểm bước 17 đã `RUNNING` và email giống nhau |

## 7. Ghi lại kết quả

Khi test xong, ghi vào một file cùng thư mục với backend guide hoặc vào mục ghi chú của phiên làm việc: ngày, phiên bản commit, bước nào lỗi và `traceId` (nếu có). `traceId` dùng để tìm trace trên Grafana ([observability](../../observability/observability-usage.md)).
