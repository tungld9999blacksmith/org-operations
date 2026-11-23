# API Technical Specification — `publishProcess`

Feature: [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) · Entity: [ENT-ONB-001](uk-001-sprint-2-spec.entity.md) · Contract: [openapi.yaml](../api/openapi.yaml) (`operationId: publishProcess`) · Sprint 2

## 1. Overview

### 1.1 API Name

Phát hành process onboarding.

### 1.2 Purpose

Kiểm điều kiện phát hành (BR-ONB-16), chuyển process `DRAFT → RUNNING`, mở một hồ sơ cho mỗi người mới (BR-ONB-01), tính hạn cho mọi việc (BR-ONB-20) và gửi ticket còn lại kèm bảng giá trị theo người (BR-ONB-18).

### 1.3 Endpoint

```http
POST /api/v1/onboarding/processes/{processId}/publish
```

### 1.4 HTTP Method

| Property       | Value                   |
| -------------- | ----------------------- |
| Method         | `POST`                  |
| Endpoint       | `/api/v1/onboarding/processes/{processId}/publish` |
| Authentication | Required (Bearer JWT, ADR-016) |
| Authorization  | Required (`ONB_HR`)     |

### 1.5 Scope

- Trong phạm vi: kiểm tra, đổi trạng thái, mở hồ sơ, tính hạn, tạo ticket còn lại, ghi audit, xếp thông báo vào outbox.
- Ngoài phạm vi: gửi email thực tế (job outbox), chấp nhận ticket (Sprint 3).

---

# 2. Authentication & Authorization

## 2.1 Authentication

- Header `Authorization: Bearer <access_token>` do IdP cấp (OIDC); thiếu hoặc hết hạn → `401 AUTH_INVALID_CREDENTIALS`.

## 2.2 Allowed Roles

| Role              | Access    |
| ----------------- | --------- |
| `ONB_HR`          | ✅ Allowed |
| `ONB_HR_ADMIN`    | ❌ Denied (403) |
| Vai trò khác      | ❌ Denied (403) |
| Anonymous         | ❌ Denied (401) |

## 2.3 Authorization Rules

- `AuthorizationBehavior` đọc `x-roles: [ONB_HR]` (gắn bằng `[RequireRoles(Role.OnbHr)]` trên command).
- Process ngoài phạm vi dữ liệu của người gọi (khác pháp nhân khi có nhiều pháp nhân — Q-20) trả `404 RESOURCE_NOT_FOUND`.

---

# 3. Request

## 3.1 Request Overview

Không có body. `processId` trong path.

### Request Headers

| Field           | Type     | Required | Description          |
| --------------- | -------- | -------: | -------------------- |
| `Authorization` | `string` |      Yes | Bearer access token  |
| `Idempotency-Key` | `string` | No | UUID; khuyến nghị khi client tự retry (mục 13) |

### Path Parameters

| Field | Type | Required | Description | Constraints |
|---|---|---:|---|---|
| `processId` | `int64` | Yes | Id process | > 0 |

## 3.2 Request Fields

Không có.

## 3.3 Field Technical Specification

### `processId`

| Property   | Value     |
| ---------- | --------- |
| Type       | `integer` (`int64`) |
| Required   | Yes       |
| Nullable   | No        |
| Format     | Số nguyên dương |
| Default    | None      |

---

# 4. Request Validation

| Validation        | Rule                        | Error             |
| ----------------- | --------------------------- | ----------------- |
| Path hợp lệ | `processId` là số nguyên dương | `400 VALIDATION_FAILED` |
| Tồn tại | Process tồn tại, chưa xoá mềm, trong phạm vi | `404 RESOURCE_NOT_FOUND` |
| Trạng thái | `status = DRAFT` | `409 BUSINESS_CONFLICT` |
| Người mới | ≥ 1 người `ACTIVE` đủ họ tên, chức danh, phòng ban | `422 PUBLISH_VALIDATION_FAILED` (BR-ONB-16) |
| Địa điểm | Mọi chặng chưa xoá có `location` (trừ chặng "Hồ sơ người mới") | `422 PUBLISH_VALIDATION_FAILED` |
| Chặng bị từ chối | Không chặng nào `owner_status = DECLINED` | `422 PUBLISH_VALIDATION_FAILED` |
| Hồ sơ mở | Không người nào có `onb_case` đang mở ở process khác | `409 CASE_ALREADY_OPEN` (BR-ONB-01) |

---

# 5. Internal Processing

## 5.1 Processing Flow

```mermaid
flowchart TD
    A[Request] --> B[AuthorizationBehavior: ONB_HR]
    B --> C[ValidationBehavior: processId]
    C --> D[TransactionBehavior: BEGIN]
    D --> E[Load aggregate FOR UPDATE]
    E --> F{DRAFT?}
    F -->|No| X1[409]
    F -->|Yes| G[PublishChecker BR-ONB-16]
    G -->|Vi phạm| X2[422 + violations]
    G -->|OK| H{Hồ sơ mở ở process khác?}
    H -->|Có| X3[409 CASE_ALREADY_OPEN]
    H -->|Không| I[Publish: RUNNING, publishedAt, tính dueAt]
    I --> J[Mở OnboardingCase từng người]
    J --> K[ITicketGateway: ticket còn lại + bảng theo người]
    K --> L[SaveChanges: audit, outbox]
    L --> M[COMMIT]
    M --> N[200 ProcessDetail]
```

## 5.2 Processing Steps

### Step 1 — Authenticate & authorize

JWT hợp lệ; `ICurrentActor` có vai trò `ONB_HR`.

### Step 2 — Load aggregate

`IOnboardingProcessRepository.GetForUpdateAsync(processId)` tải process, người, chặng, kết quả, biến thể, việc chuẩn bị; `SELECT … FOR UPDATE` trên `onb_process` để chặn phát hành đồng thời.

### Step 3 — Check rules

`OnboardingProcess.Publish(PublishChecker, IClock)` gom mọi vi phạm BR-ONB-16 một lần (không dừng ở lỗi đầu). Truy vấn `HasOpenCaseAsync` cho từng email.

### Step 4 — Change state & due dates

`status = RUNNING`, `published_at = now`; `RecalculateDueDates` cho mọi chặng, kết quả, việc chuẩn bị chưa xong.

### Step 5 — Open cases

`OnboardingCase.Open(person)` cho mỗi người `ACTIVE`: `status = PREPARING`.

### Step 6 — Create remaining tickets

Với mỗi chặng có phụ trách (`owner_mode` khác null), chưa có `ticket_id`, chưa `DECLINED`: `ITicketGateway.CreateForStepAsync` với tiêu đề, mô tả từ mẫu ticket, `acceptDueAt` (17:00 ngày làm việc kế tiếp, BR-ONB-17), `dueAt` của chặng, bảng giá trị theo người nếu `has_variants`. Ghi `ticket_id`, `owner_status = PENDING` (người) / `SENT` (phòng).

### Step 7 — Persist

`SaveChanges`: `AuditInterceptor` ghi `PROCESS_PUBLISHED`, `CASE_CREATED` × n, `TICKET_CREATED` × m; outbox `ProcessPublished` để báo back-office và gửi lời mời cổng người mới.

### Step 8 — Respond

Đọc lại `ProcessDetail` qua `IOnboardingReadDb` (sau commit) kèm `timeStatus`.

---

# 6. Database / Entity Interaction

## 6.1 Entities Used

| Entity | Table | Access |
|---|---|---|
| `OnboardingProcess` | `onb_process` | Read + Update |
| `ProcessPerson` | `onb_process_person` | Read |
| `ProcessStep`, `Outcome`, `StepVariant`, `PrepTask` | `onb_step`, `onb_outcome`, `onb_step_variant`, `onb_prep_task` | Read + Update `due_at`, `ticket_id`, `owner_status` |
| `OnboardingCase` | `onb_case` | Insert; Read (kiểm hồ sơ mở) |
| `ExecutionTicket` | `tkt_ticket` | Insert (qua `ITicketGateway`) |
| Audit, outbox | `shared_audit_log`, `shared_outbox` | Insert |

## 6.2 Read Data

### `onb_case` (kiểm BR-ONB-01)

```sql
SELECT 1 FROM hrm.onb_case c
JOIN hrm.onb_process_person p ON p.id = c.process_person_id
WHERE lower(p.email) = lower(@email) AND c.status NOT IN ('CLOSED','CANCELLED')
  AND p.process_id <> @processId
LIMIT 1;
```

## 6.3 Write Data

### Update `onb_process`

`status = 'RUNNING'`, `published_at = now()`, `version = version + 1`, `updated_by`, `updated_at` — `WHERE id = @id AND version = @expectedVersion`.

### Insert `onb_case`

Một dòng / người `ACTIVE`: `process_person_id`, `status = 'PREPARING'`.

## 6.4 Database Transaction

Một transaction (`TransactionBehavior`, mức Read Committed + `FOR UPDATE` trên process). Không gọi HTTP ngoài trong transaction; email đi qua outbox sau commit. Lỗi ở bất kỳ bước nào → rollback toàn bộ (không có process `RUNNING` mà thiếu hồ sơ).

---

# 7. Business Logic

### Rule 1 — Điều kiện phát hành (BR-ONB-16)

Gom mọi vi phạm; mỗi vi phạm có `rule`, `target` (`person:{id}` / `step:{id}`), `message` tiếng Việt.

### Rule 2 — Một hồ sơ mở (BR-ONB-01)

So theo email (không phân biệt hoa thường). Có hồ sơ mở ở process khác → 409, không mở thêm.

### Rule 3 — Ticket kèm bảng theo người (BR-ONB-18)

Chặng `has_variants` gửi ticket có bảng `{ name, jobTitle, value }` cho từng người; người thiếu giá trị dùng mặc định của mẫu.

---

# 8. Error Handling

## 8.1 Error Response Standard

`application/problem+json` theo [api/README](../api/README.md#errors): `type`, `title`, `status`, `errorCode`, `detail`, `traceId`; 422 thêm `violations[]`.

## 8.2 Error Cases

| Case | HTTP | `errorCode` |
|---|---|---|
| Token thiếu / sai | 401 | `AUTH_INVALID_CREDENTIALS` |
| Không phải `ONB_HR` | 403 | `ACCESS_DENIED` |
| Process không tồn tại / ngoài phạm vi | 404 | `RESOURCE_NOT_FOUND` |
| Không ở `DRAFT`; phát hành đồng thời | 409 | `BUSINESS_CONFLICT` |
| Người đã có hồ sơ mở | 409 | `CASE_ALREADY_OPEN` |
| Vi phạm BR-ONB-16 | 422 | `PUBLISH_VALIDATION_FAILED` |
| Lỗi không lường trước | 500 | `INTERNAL_SERVER_ERROR` |

---

# 9. HTTP Status Codes

| Status | Meaning |
|---|---|
| `200` | Đã phát hành, trả `ProcessDetail` |
| `401`, `403`, `404`, `409`, `422`, `500` | Như mục 8 |

---

# 10. Response

## 10.1 Success Response

### HTTP Status

`200 OK`

### Response Body

Schema `ProcessDetail` (= `ProcessSummary` + `people`, `steps`, `prepTasks`, `version`).

---

# 11. Response Fields

| Field | Type | Description |
|---|---|---|
| `id`, `code`, `name`, `type`, `startDate` | | Như khi tạo |
| `status` | `ProcessStatus` | `RUNNING` |
| `peopleCount`, `stepCount` | `int` | |
| `acceptedTickets`, `totalTickets` | `int` | Sau phát hành `acceptedTickets` thường bằng số chặng HR tự phụ trách |
| `overdueSteps` | `int` | Thường 0 |
| `steps[].ownerStatus` | `OwnerStatus` | `PENDING` / `SENT` / `ACCEPTED` |
| `steps[].dueAt`, `steps[].timeStatus` | `TimeInfo` | Tính khi đọc |
| `version` | `int` | Dùng cho lần sửa tiếp theo |

## 11.1 Response Field Details

### `status`

`RUNNING` khi thành công. Client đổi nút "Phát hành" thành "Cập nhật".

---

# 12. Error Response Examples

## 12.1 Business rule

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process cannot be published",
  "status": 422,
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "detail": "2 lỗi cần sửa trước khi phát hành",
  "traceId": "00-4bf92f35-01",
  "violations": [
    { "rule": "BR-ONB-16", "target": "step:812", "message": "Chặng \"Nhận thiết bị\" chưa có địa điểm" },
    { "rule": "BR-ONB-16", "target": "step:815", "message": "Chặng \"Ký hợp đồng\" đang bị từ chối" }
  ]
}
```

## 12.2 Unauthorized

`401` · `AUTH_INVALID_CREDENTIALS`.

## 12.3 Forbidden

`403` · `ACCESS_DENIED` · detail "Chỉ HR Onboarding được phát hành process".

## 12.4 Conflict

```json
{ "type": "https://hrm.example/problems/conflict", "title": "Case already open", "status": 409,
  "errorCode": "CASE_ALREADY_OPEN", "detail": "Phạm Thu Trang đang có hồ sơ mở ở PRC-2611-014", "traceId": "00-9c1d-03" }
```

---

# 13. Idempotency

- Gọi lại khi process đã `RUNNING` trả `409 BUSINESS_CONFLICT`, không tạo hồ sơ hay ticket mới — thao tác an toàn khi lặp.
- Nếu có `Idempotency-Key` và lần trước thành công (lưu 24 giờ ở Redis), trả lại `200` với cùng body thay vì 409.

---

# 14. Concurrency / Race Condition

- `SELECT … FOR UPDATE` trên `onb_process` + kiểm `version` khi cập nhật: hai yêu cầu phát hành đồng thời chỉ một thành công, yêu cầu kia nhận 409.
- Kiểm BR-ONB-01 và insert `onb_case` trong cùng transaction; index một phần duy nhất trên `onb_case(process_person_id)` chặn trùng nếu hai process cùng phát hành một người.

---

# 15. External Dependencies

| Dependency | Usage | Failure |
|---|---|---|
| `ITicketGateway` (M3, cùng DB) | Tạo ticket | Lỗi → rollback, 500 |
| Outbox → Email/Teams | Thông báo sau commit | Không ảnh hưởng phản hồi; job thử lại |

---

# 16. Observability

## Logging

- Information: `ProcessPublished {ProcessId} {PeopleCount} {TicketCount} {ElapsedMs}`.
- Warning: `PublishRejected {ProcessId} {ViolationCount}`.
- Không log email, họ tên.

## Metrics

- `hrm_onboarding_publish_duration_ms` (histogram), `hrm_onboarding_publish_total{result}`.

---

# 17. Performance Requirements

- ≤ 5 s cho 10 người, 12 chặng (NFR-PERF-03); mục tiêu thực tế < 1 s.
- Tải aggregate bằng `AsSplitQuery`; insert ticket theo lô trong cùng `SaveChanges`.

---

# 18. Retry & Timeout

## Timeout

Request timeout 30 s ở Kestrel; command timeout DB 15 s.

## Retry

Không tự retry phía server. Client chỉ retry khi lỗi mạng, kèm `Idempotency-Key`.

---

# 19. Versioning

`/api/v1`. Thay đổi phá vỡ (đổi trường bắt buộc) → `/api/v2`; thêm trường tuỳ chọn không đổi version.

---

# 20. Example Request

```bash
curl -X POST "http://localhost:5000/api/v1/onboarding/processes/1201/publish" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Idempotency-Key: 6f1c2a8e-5b7d-4e1f-9a0b-3c2d1e0f9a8b"
```

---

# 21. Example Success Response

```json
{
  "id": 1201, "code": "PRC-2612-001", "name": "Đợt 01/12/2026 · Khối Công nghệ", "type": "BATCH",
  "startDate": "2026-12-01", "status": "RUNNING", "peopleCount": 3, "stepCount": 11,
  "acceptedTickets": 2, "totalTickets": 10, "overdueSteps": 0, "updatedAt": "2026-11-22T09:15:04Z",
  "people": [{ "id": 501, "fullName": "Nguyễn Hoàng Nam", "jobTitle": "Kỹ sư phần mềm" }],
  "steps": [{ "id": 812, "title": "Nhận thiết bị, đổi mật khẩu lần đầu", "phase": "DAY1", "dayOffset": 0,
              "startTime": "11:00", "endTime": "11:30", "ownerStatus": "SENT",
              "dueAt": "2026-12-01T04:30:00Z", "timeStatus": "ON_TRACK" }],
  "prepTasks": [],
  "version": 5
}
```

---

# 22. Example Error Response

Xem mục 12.1.

---

# 23. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |

---

# 24. Open Questions

| ID | Question |
|---|---|
| API-ONB-001-Q1 | Có cho phát hành khi D0 rơi ngày nghỉ? Đang cho, chỉ cảnh báo ở UI (FF-ONB-001-Q1). |
| API-ONB-001-Q2 | Mã lỗi riêng cho phát hành khi process đã chạy, thay cho `BUSINESS_CONFLICT`? Đang dùng mã chung theo api/README. |

---

# 25. References

[AC-UC-ONB-13](../06-acceptance-criteria.md) · [BR-ONB-01, 16, 18, 20](../requirements/business-rules.md) · [UML sequence 1](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md)
