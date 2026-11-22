# HRM · Offboarding API Documentation

> Design status: TARGET V1
>
> Implementation status: CONTRACT ONLY (chưa có backend)

## Overview

This is the API contract for HRM · Offboarding. The contract is defined in `openapi.yaml` and is the source of truth for HTTP paths, methods, request and response bodies, authentication, errors, and role access.

`openapi.yaml` sinh từ một mô tả gọn (53 operation, 48 path). Operation dùng chung không lặp lại ở đây; xem [Onboarding API](../../../onboarding/docs/api/openapi.yaml):

- Ticket thực hiện: `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeTicket`
- Lịch rảnh: `listAssigneeAvailability`
- AI: `requestAiSuggestion`, `applyAiSuggestion`

## API scope

- Resignations — đơn nghỉ việc, LWD sớm nhất, duyệt, rút đơn
- Cases, Steps, Outcomes — hồ sơ theo LWD, chặng, chỉ định, ticket, kết quả cần đạt, checklist, đổi LWD, đóng
- Handover — hạng mục, phản hồi của người nhận, buổi chuyển giao, xác nhận của quản lý
- Recovery — trả tài sản, khoá tài khoản, chuyển tiếp email
- Clearance & Settlement — clearance, đầu vào quyết toán, giấy tờ
- Exit interview, Tracking, Portal, Library

## Base URLs

- Relative: `/api/v1`
- Local: `http://localhost:5000/api/v1`
- Production URL: not defined yet

## Authentication

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Token SSO công ty. Sau LWD tài khoản người nghỉ bị khoá; cách người nghỉ truy cập `getMyOffboarding` sau LWD (tài khoản tạm qua email cá nhân) đang OPEN (NFR-SEC-06). Không có operation public.

## Content types

- `application/json` — request/response thông thường
- `application/problem+json` — error responses
- `multipart/form-data` — bản đã ký (`recordDocumentSigned`)

## Dates, times, money and time status

- Dates `YYYY-MM-DD`; date-times ISO 8601 UTC.
- `lastWorkingDay` là mốc của mọi hạn; `lwdOffset` là số ngày làm việc so với LWD.
- `paymentDueDate` = LWD + 14 ngày làm việc (BR-OFB-10), chỉ đọc.
- Số tiền là số nguyên VND.
- `dueAt`, `timeStatus` chỉ đọc, do backend tính (BR-OFB-17). Với `LEAVER`, việc quá hạn của bên khác có `displayLabel = "Đang chậm"`.

## Pagination

- `page` is one-based; default `1`.
- `pageSize` defaults to `20`; maximum `100`.
- Paginated responses contain `items` and `meta` (`page`, `pageSize`, `totalItems`, `totalPages`).

## Roles and authorization

- `OFB_HR` — HR / HRBP
- `LEAVER` — Người nghỉ
- `LINE_MANAGER` — Quản lý trực tiếp
- `APPROVER` — Trưởng phòng / Giám đốc
- `HANDOVER_RECEIVER` — Người nhận bàn giao
- `CB_STAFF` — C&B
- `SUPPORT_STAFF` — IT, Hành chính, An ninh, Kế toán, L&D
- `SUPPORT_LEAD` — Trưởng bộ phận

`x-roles`, `x-scope` như Onboarding; thêm `step` (người duyệt ở bước hiện tại) và `per role` (phản hồi đi qua Privacy Filter). Đối tượng ngoài phạm vi trả `404`.

## Privacy policy

**Status:** ACCEPTED

- Công nợ, đầu vào quyết toán: chỉ `CB_STAFF`, `OFB_HR`; `LEAVER` thấy phần của mình sau khi C&B khoá bảng.
- Exit interview: `LEAVER` ghi của mình; `OFB_HR` chỉ xem báo cáo tổng hợp, nhóm < 5 gộp; `LINE_MANAGER` không truy cập (BR-OFB-16).
- Kênh `INTERNAL` và tin có `privacy_tag` không trả cho `LEAVER`, `HANDOVER_RECEIVER`.

## Errors

Errors use RFC 7807-compatible Problem Details (`application/problem+json`).

Primary `errorCode` values:

- `AUTH_INVALID_CREDENTIALS`
- `ACCESS_DENIED` (gồm tự duyệt đơn của mình, BR-OFB-03)
- `VALIDATION_FAILED`
- `RESOURCE_NOT_FOUND`
- `BUSINESS_CONFLICT`
- `INTERNAL_SERVER_ERROR`
- `NOTICE_PERIOD_NOT_MET` (422, BR-OFB-01) · `CASE_ALREADY_OPEN` (409)
- `PUBLISH_VALIDATION_FAILED` (422, BR-OFB-19) · `CLOSE_CONDITIONS_NOT_MET` (422, BR-OFB-15)
- `HANDOVER_ITEMS_OPEN` (422) · `CLEARANCE_INCOMPLETE` (422, BR-OFB-08)
- `ASSIGNEE_BUSY` (409)

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Notice period not met",
  "status": 422,
  "errorCode": "NOTICE_PERIOD_NOT_MET",
  "detail": "LWD sớm nhất là 15/01/2027 (HĐ không xác định thời hạn, báo trước 45 ngày)",
  "traceId": "00-7a1c-02",
  "violations": [{ "rule": "BR-OFB-01", "target": "desiredLwd", "message": "Cần thoả thuận với công ty" }]
}
```

## Sample cURL: earliest LWD

```bash
curl "http://localhost:5000/api/v1/resignations/earliest-lwd?employeeId=1043&desiredDate=2026-12-15" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Sample cURL: change LWD

```bash
curl -X POST http://localhost:5000/api/v1/offboarding/cases/2612001/lwd \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"lastWorkingDay":"2026-12-20","version":7}'
```

## Sample cURL: submit clearance with outstanding amount

```bash
curl -X POST http://localhost:5000/api/v1/offboarding/clearances/88 \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"result":"OUTSTANDING","amount":3000000,"basis":"Tạm ứng TU-1123 chưa hoàn","evidenceFileId":5521}'
```

## View and validate

```bash
npx @redocly/cli lint docs/api/openapi.yaml
npx @redocly/cli bundle docs/api/openapi.yaml
```

## Pending decisions affecting the contract

**Status:** OPEN

- D-OFB-01: `createResignationRequest` có thể nhận `initiatedBy=MANAGER`.
- D-OFB-03: `recordDocumentSigned` bắt buộc tệp bản đã ký.
- D-OFB-04: bỏ `details`, `link` khỏi `HandoverItemWrite`.
- D-OFB-05: `sendSettlementInput` gọi Payroll API thay vì xuất file; thêm form chính sách phép.
- D-OFB-06: `recordAssetReturn` bắt buộc bằng chứng hai bên.

## Implementation status

Contract-only. Đã kiểm tra nội bộ: mọi `$ref` phân giải được, `operationId` không trùng (kể cả với Onboarding), tham số path khớp.
