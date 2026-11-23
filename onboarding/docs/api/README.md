# HRM · Onboarding API Documentation

> Design status: TARGET V1
>
> Implementation status: PARTIAL — backend has the 15 process-setup operations (sprint 2, FEAT-ONB-001) in `hrm/src/Modules/Onboarding`; all other operations are contract only. See `hrm/src/RUNNING_LOCAL_BACKEND.MD` §8.

## Overview

This is the API contract for HRM · Onboarding. The contract is defined in `openapi.yaml` and is the source of truth for HTTP paths, methods, request and response bodies, authentication, errors, and role access.

`openapi.yaml` được sinh từ một mô tả gọn để giữ nhất quán (61 operation, 54 path); sửa ở mô tả rồi sinh lại, không sửa tay từng dòng.

## API scope

- Templates — mẫu onboarding
- Processes, Steps — process, người mới, chặng, khác nhau theo người, phát hành, đổi D0
- Assignment, Outcomes, Preparation — chỉ định, lịch rảnh, ticket tuỳ chỉnh, kết quả cần đạt, checklist chuẩn bị
- Execution tickets — phần nền tảng ticket M3 mà Onboarding dùng
- Tracking — bảng theo dõi, hồ sơ, trạng thái thời gian, kênh theo dõi chung, đóng hồ sơ
- Documents review, Portal — giấy tờ, OCR, đối chiếu; cổng người mới
- Mail, Library, Integration, AI

## Base URLs

- Relative: `/api/v1`
- Local: `http://localhost:5000/api/v1`
- Production URL: not defined yet

## Authentication

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Nhân viên lấy token từ SSO công ty (OIDC). Người mới dùng tài khoản tạm của cổng; token chỉ có vai trò `NEW_HIRE` và một `caseId`, hết hiệu lực khi có tài khoản chính thức hoặc hồ sơ huỷ (NFR-SEC-04). Không có operation public. Thời hạn token, refresh theo cấu hình SSO.

## Content types

- `application/json` — request/response thông thường
- `application/problem+json` — error responses
- `multipart/form-data` — tải giấy tờ, nhập danh sách người mới, tài liệu import

## Dates, times and time status

- Dates use `YYYY-MM-DD`; date-times use ISO 8601 UTC; client hiển thị theo `Asia/Ho_Chi_Minh`.
- Mọi chặng, kết quả cần đạt, việc chuẩn bị, ticket trả `dueAt` và `timeStatus` (`ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE`). Hai trường này **chỉ đọc**, do backend tính (ADR-006, BR-ONB-20). Lọc bằng `?timeStatus=OVERDUE`.
- `dayOffset` là số ngày làm việc so với D0, theo lịch làm việc của công ty.

## Pagination

- `page` is one-based; default `1`.
- `pageSize` defaults to `20`; maximum `100`.
- Paginated responses contain `items` and `meta` (`page`, `pageSize`, `totalItems`, `totalPages`).

## Roles and authorization

- `ONB_HR` — HR Onboarding
- `ONB_HR_ADMIN` — HR Admin
- `NEW_HIRE` — Người mới
- `LINE_MANAGER` — Quản lý trực tiếp
- `BUDDY` — Buddy
- `SUPPORT_STAFF` — IT, Hành chính, An ninh, C&B, L&D
- `SUPPORT_LEAD` — Trưởng bộ phận

`x-roles` liệt kê vai trò được gọi operation. `x-scope` ghi phạm vi dữ liệu: `own` (của chính mình), `team`, `mentee`, `assigned` (được giao), `dept`, `all`. Đối tượng ngoài phạm vi trả `404` để không lộ sự tồn tại.

## Errors

Errors use RFC 7807-compatible Problem Details (`application/problem+json`).

Primary `errorCode` values:

- `AUTH_INVALID_CREDENTIALS`
- `ACCESS_DENIED`
- `VALIDATION_FAILED`
- `RESOURCE_NOT_FOUND`
- `BUSINESS_CONFLICT`
- `INTERNAL_SERVER_ERROR`
- `PUBLISH_VALIDATION_FAILED` (422, BR-ONB-16) · `CASE_ALREADY_OPEN` (BR-ONB-01)
- `ASSIGNEE_BUSY` (409) · `TICKET_ALREADY_CLOSED` (409)
- `ASSET_CODE_REQUIRED`, `OUTCOMES_OPEN` (422, BR-ONB-05)
- `CONSENT_REQUIRED` (409, BR-DOC-01) · `UNRESOLVED_FLAGS` (422, BR-DOC-04)
- `MISSING_FIRST_DAY_INFO` (422) · `CLOSE_CONDITIONS_NOT_MET` (422, BR-ONB-14)

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process cannot be published",
  "status": 422,
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "detail": "2 lỗi cần sửa trước khi phát hành",
  "traceId": "00-4bf92f35-01",
  "violations": [
    { "rule": "BR-ONB-16", "target": "step:812", "message": "Chặng chưa có địa điểm" },
    { "rule": "BR-ONB-16", "target": "step:815", "message": "Chặng đang bị từ chối" }
  ]
}
```

## Sample cURL: list processes with overdue steps

```bash
curl "http://localhost:5000/api/v1/onboarding/processes?status=RUNNING&timeStatus=OVERDUE&page=1&pageSize=20" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Sample cURL: create a batch process

```bash
curl -X POST http://localhost:5000/api/v1/onboarding/processes \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"type":"BATCH","name":"Đợt 01/12/2026 · Khối Công nghệ","startDate":"2026-12-01","templateId":12,
       "people":[{"fullName":"Nguyễn Hoàng Nam","jobTitle":"Kỹ sư phần mềm","departmentId":31,"source":"MANUAL"}]}'
```

## Sample cURL: decline an execution ticket

```bash
curl -X POST http://localhost:5000/api/v1/tickets/execution/4097/decline \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"reason":"Nghỉ phép ngày 01/12/2026"}'
```

## View and validate

```bash
npx @redocly/cli lint docs/api/openapi.yaml
npx @redocly/cli bundle docs/api/openapi.yaml
```

## AI policy

**Status:** ACCEPTED

- `requestAiSuggestion` chỉ tạo gợi ý `PENDING`; không đổi dữ liệu nghiệp vụ.
- `applyAiSuggestion` ghi dữ liệu qua component sở hữu, với quyền người gọi; ghi log AI và audit.
- Nội dung AI trong ticket, email mang `aiGenerated=true` và vào Đã export khi người dùng tạo/gửi (BR-ONB-19).

## Assignment policy

**Status:** ACCEPTED (nguồn lịch rảnh OPEN — Q-28)

- `assignStep` với người đang bận trả `409 ASSIGNEE_BUSY` trừ khi `confirmBusy=true`.
- Hạn chấp nhận mặc định 17:00 ngày làm việc kế tiếp; quá hạn thì nhắc, sau đó báo HR (BR-ONB-17).

## Implementation status

Partial. Backend có 15 operation process setup (createProcess … publishProcess); 46 operation còn lại chỉ có contract. Chưa lint bằng Redocly trong CI; đã kiểm tra nội bộ: mọi `$ref` phân giải được, `operationId` không trùng, tham số path khớp.
