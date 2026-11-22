# Frontend Technical Specification — Soạn process onboarding (P-ONB-03)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) Lập và phát hành process |
| Screen | `P-ONB-03` Soạn process (kèm `M-ONB-01` tạo process trên `P-ONB-02`, `M-ONB-03` lỗi phát hành) |
| Route | `/onboarding/processes/:processId` |
| Version | `v1.0` |
| Author | Chủ dự án |
| Status | `Draft` |
| Related PRD | [onboarding-prd.md](../../onboarding-prd.md) |
| Related User Flow | [04-information-architecture](../04-information-architecture.md) (TF US-ONB-18, 29) |
| Related API | [uk-001-sprint-2-spec.api.md](uk-001-sprint-2-spec.api.md), [openapi.yaml](../api/openapi.yaml) |
| Last Updated | `2026-11-22` |

Hiện trạng: màn đã dựng bằng React với dữ liệu mẫu (`features/onboarding/pages/process-editor-page.tsx` → `features/process-engine/components/process-editor.tsx`). Spec này mô tả việc nối API thật ở Sprint 2.

---

# 2. Screen Overview

## 2.1 Purpose

HR lập toàn bộ kế hoạch onboarding cho một đợt trên một màn và phát hành.

## 2.2 Entry Points

| Entry Point | Condition | Action |
| --- | --- | --- |
| P-ONB-02 Danh sách process | Bấm một dòng | Mở `/onboarding/processes/{id}` |
| M-ONB-01 Tạo process | Tạo thành công | Điều hướng tới process mới |
| P-ONB-04 Hồ sơ | Bấm "Mở process" | Mở process của hồ sơ |

## 2.3 Exit Points

| Condition / Action | Destination |
| --- | --- |
| Breadcrumb "Process onboarding" | `/onboarding/processes` |
| Process không tồn tại (404) | Empty state "Không tìm thấy process" + link danh sách |
| Chưa đăng nhập | OIDC login, quay lại route cũ |

## 2.4 Preconditions

- Người dùng có vai trò `ONB_HR` (sửa) hoặc `ONB_HR_ADMIN` (chỉ xem).

---

# 3. UI Structure

## 3.1 Layout

```text
┌ Header: breadcrumb · tên (input) · badge trạng thái · loại · D0 (date) · còn N ngày làm việc ┐
│                                   [Xem như người mới] [Lưu nháp] [Phát hành|Cập nhật]       │
├──────────────────────────────────────────────┬──────────────────────────────┤
│ Checklist chuẩn bị (thu gọn, tiến độ, quá hạn)│ Thư viện tài liệu (import/export)│
│ Timeline các chặng (stepper theo nhóm)        │ Trợ lý (ẩn nếu Q-27 bỏ chat)     │
│ Chi tiết chặng (form, phụ trách, kết quả)     │                                  │
└──────────────────────────────────────────────┴──────────────────────────────┘
```

## 3.2 Screen Layout Notes

- Lưới `xl:grid-cols-[minmax(0,1fr)_360px]`; dưới `xl` cột phải xuống dưới.
- Một nút chính duy nhất (violet): "Phát hành" (DRAFT) / "Cập nhật" (RUNNING).

---

# 4. Component Specification

## 4.1 Process header

| Property | Value |
| --- | --- |
| Component | `ProcessEditor` header |
| Data Source | `GET /onboarding/processes/{id}` (`useProcess`) |
| Disabled When | Vai trò không phải `ONB_HR` |

### Behavior

- Đổi tên: lưu khi bấm "Lưu nháp" (`updateProcess`, kèm `version`).
- Đổi D0: hộp xác nhận "Dời mọi hạn chưa xong?" rồi gọi `changeProcessStartDate`.

### Validation

- D0 > hôm nay (giờ máy chủ trả qua header `Date`; client chỉ kiểm sơ bộ).

### UI Error

- Lỗi tại trường D0: "Chọn ngày sau hôm nay".

## 4.2 Step timeline

| Property | Value |
| --- | --- |
| Component | `StepTimeline` |
| Data Source | `process.steps[]` (đã có `dueAt`, `timeStatus`, `ownerStatus`) |
| Visibility | Luôn |

### Behavior

- Nhóm Bước đầu / Trước ngày đầu / Ngày đầu / Tuần đầu theo `phase`, `dayOffset`.
- Vòng tròn chặng: màu theo `ownerStatus` (ok / chờ / cần xử lý) kèm chấm; "!" đỏ khi `timeStatus = OVERDUE`.
- Bàn phím: `role=tablist`, mũi tên trái/phải, Home/End.

## 4.3 Step details

| Property | Value |
| --- | --- |
| Component | `StepDetails` |
| Data Source | chặng đang chọn |

### Behavior

- Sửa tiêu đề, ngày (offset), giờ bắt đầu/kết thúc, "Việc có hạn", địa điểm, việc người mới làm → `updateStep` (debounce 600 ms hoặc khi rời trường; kèm `version` của process).
- Bật "khác nhau theo người" → bảng giá trị theo người → `setStepVariants`.
- Xoá chặng → hộp xác nhận → `deleteStep` (chỉ DRAFT).

### Validation

- Địa điểm bắt buộc trước khi phát hành (hiện cảnh báo vàng tại trường khi trống).
- Giờ kết thúc > giờ bắt đầu.

## 4.4 Prep checklist

| Property | Value |
| --- | --- |
| Component | `PrepChecklist` |
| Data Source | `process.prepTasks[]` |

### Behavior

- Thêm việc → `createPrepTask`; tick → `updatePrepTask {done:true}`; "Không áp dụng" mở ô lý do bắt buộc.

## 4.5 Publish button + M-ONB-03

| Property | Value |
| --- | --- |
| Component | `Button` + `Dialog` |
| Visibility | `ONB_HR` |

### Behavior

- Bấm → `publishProcess`. 422 → mở `M-ONB-03` liệt kê `violations[]`; bấm một dòng → chọn chặng `step:{id}` hoặc mở drawer người `person:{id}`.

---

# 5. User Interaction

## 5.1 Interaction Flow

```mermaid
sequenceDiagram
    actor HR
    participant UI as ProcessEditor
    participant Q as TanStack Query
    participant API as /api/v1
    HR->>UI: Mở trang
    UI->>Q: useProcess(id)
    Q->>API: GET /onboarding/processes/{id}
    API-->>Q: ProcessDetail
    HR->>UI: Sửa chặng
    UI->>Q: useUpdateStep().mutate
    Q->>API: PUT .../steps/{stepId}
    API-->>Q: Step
    Q-->>UI: cập nhật cache process
    HR->>UI: Phát hành
    UI->>Q: usePublishProcess().mutate
    Q->>API: POST .../publish
    alt 422
        API-->>UI: violations
        UI-->>HR: M-ONB-03
    else 200
        API-->>Q: ProcessDetail RUNNING
        UI-->>HR: Toast "Đã phát hành"
    end
```

## 5.2 Interaction Table

| User action | UI response | API |
|---|---|---|
| Mở trang | Skeleton rồi nội dung | `getProcess` |
| Sửa trường chặng | Lưu ngầm, chỉ báo "Đã lưu" | `updateStep` |
| Thêm người mới | Drawer người mới | `addProcessPeople` |
| Đổi D0 | Xác nhận, timeline vẽ lại | `changeProcessStartDate` |
| Phát hành | Nút loading; toast hoặc M-ONB-03 | `publishProcess` |

---

# 6. State Management

## 6.1 State Model

- Dữ liệu server: TanStack Query, key `['onboarding','process',id]`.
- Trạng thái UI cục bộ: chặng đang chọn (`selectedStepId`, giữ trên URL `?step=`), drawer đang mở, bản nháp form.
- Bỏ `onbProcessStore` (mock) cho màn này — TD-04.

## 6.2 State Fields

| Field | Source | Note |
|---|---|---|
| `process` | Query | Gồm `version` |
| `selectedStepId` | URL search param | Mặc định chặng đầu chưa xong |
| `dirty` | Form | Cảnh báo khi rời trang có thay đổi chưa lưu |

---

# 7. API Integration

## 7.1 Load process

### Trigger

Mount route.

### Mapping

`ProcessDetail` → `Process` (type UI ở `process-engine/types.ts`): `startDate → anchorDate`, `steps[].dayOffset → offset`, `ownerStatus` → `owner.state` (`PENDING`→`pending`, `SENT`→`sent`, …).

### Loading

Skeleton header + 6 vòng chặng.

### Success

Hiển thị; chọn chặng theo URL.

### Failure

404 → empty state; 403 → "Không có quyền"; lỗi khác → MessageBar error + "Thử lại".

## 7.2 Update step

### Trigger

Rời trường / debounce.

### Request Mapping

Gửi toàn bộ `StepWrite` của chặng (PUT) kèm `version` process (header `If-Match` hoặc trường `version` theo hợp đồng).

### Success

Ghi đè chặng trong cache; cập nhật `version`.

### Failure

409 → MessageBar "Process vừa được cập nhật" + nút "Tải lại"; 400 → lỗi tại trường.

## 7.3 Publish

### Trigger

Bấm "Phát hành".

### Request Mapping

Không body; header `Idempotency-Key` (UUID mới mỗi lần bấm).

### Success

Thay cache bằng `ProcessDetail`; invalidate `['onboarding','processes']`; toast thành công.

### Failure

422 → M-ONB-03; 409 `CASE_ALREADY_OPEN` → MessageBar nêu người trùng; 403 → toast lỗi.

---

# 8. Client-side Validation

## 8.1 Validation Rules

| Field | Rule | Message |
|---|---|---|
| Tên process | 1–200 ký tự | "Nhập tên process" |
| D0 | > hôm nay | "Chọn ngày sau hôm nay" |
| Giờ kết thúc | > giờ bắt đầu | "Giờ kết thúc phải sau giờ bắt đầu" |
| Lý do Không áp dụng | bắt buộc | "Nhập lý do" |

## 8.2 Validation Timing

Khi rời trường và khi bấm lưu/phát hành. Client chỉ hỗ trợ UX; backend là nguồn quyết định.

---

# 9. Loading States

## 9.1 Initial Loading

### Condition

Query lần đầu.

### UI

Skeleton; không chặn breadcrumb.

## 9.2 Submit Loading

### Condition

Đang phát hành / đổi D0.

### UI

Nút ở trạng thái loading, khoá nút chính; các trường khác vẫn đọc được.

---

# 10. Empty States

## 10.1 Process chưa có người mới

### Condition

`people.length = 0`.

### UI

Thẻ "Chưa có người mới" trong chặng Hồ sơ người mới + nút "Thêm người mới".

### Action

Mở drawer thêm người.

---

# 11. Error States

## 11.1 General Error

MessageBar error đầu trang với `detail` từ ProblemDetails và mã `traceId` thu gọn.

## 11.2 Error Mapping

| HTTP / errorCode | UI |
|---|---|
| 400 `VALIDATION_FAILED` | Lỗi tại trường theo `errors` |
| 403 `ACCESS_DENIED` | Toast "Bạn không có quyền thao tác này" |
| 404 `RESOURCE_NOT_FOUND` | Empty state |
| 409 `BUSINESS_CONFLICT` | MessageBar + "Tải lại" |
| 409 `CASE_ALREADY_OPEN` | MessageBar nêu người, process đang mở |
| 422 `PUBLISH_VALIDATION_FAILED` | M-ONB-03 |
| 500 | MessageBar + `traceId` |

---

# 12. Error Handling

## 12.1 Field-level Error

Hiển thị dưới trường, `aria-invalid`, focus trường lỗi đầu tiên.

## 12.2 Screen-level Error

MessageBar; không mất dữ liệu đang nhập.

## 12.3 Retry Behavior

Query GET retry 2 lần với lỗi mạng/5xx; mutation không tự retry.

---

# 13. Navigation

## 13.1 Routes

| Route | Page |
|---|---|
| `/onboarding/processes` | `ProcessListPage` |
| `/onboarding/processes/:processId` | `OnbProcessEditorPage` |

## 13.2 Navigation Rules

### Success

Ở lại trang sau phát hành.

### Authentication Required

Chuyển OIDC, giữ `returnUrl`.

### Back Action

Có thay đổi chưa lưu → hỏi xác nhận.

---

# 14. Permission / Visibility

## 14.1 Role-based Behavior

| Role | Behavior |
|---|---|
| `ONB_HR` | Toàn quyền trên màn |
| `ONB_HR_ADMIN` | Chỉ xem; ẩn Phát hành, Lưu nháp; trường chỉ đọc (trừ thông tin người mới) |
| Khác | Route bị chặn bởi `RequireRole` → EmptyState "Không có quyền" |

---

# 15. Responsive / Device Behavior

## Mobile

Không hỗ trợ soạn trên điện thoại (màn HR); hiển thị thông báo dùng máy tính.

## Tablet

Một cột; timeline cuộn ngang.

## Desktop

Hai cột từ `xl` (≥ 1280 px).

---

# 16. Accessibility

- Mọi trạng thái hiện icon + chữ (NFR-ACC-001).
- Stepper dùng `role=tablist`, focus nhìn thấy (sapphire).
- Dialog có tiêu đề, focus trap, Esc đóng.

---

# 17. Analytics / Tracking

Không thu analytics người dùng ở V1; chỉ log phía server.

---

# 18. Acceptance Criteria

## AC-01 — Phát hành thành công

**Given** process DRAFT hợp lệ **When** bấm Phát hành **Then** badge chuyển "Đang chạy", nút thành "Cập nhật", toast thành công, danh sách process cập nhật khi quay lại.

## AC-02 — Phát hành có lỗi

**Given** một chặng thiếu địa điểm **When** bấm Phát hành **Then** M-ONB-03 hiện lỗi; bấm lỗi đưa tới chặng và focus trường Địa điểm.

## AC-03 — Đổi D0

**Given** process RUNNING **When** đổi D0 và xác nhận **Then** nhãn ngày các chặng và badge thời gian cập nhật theo dữ liệu backend trả về.

## AC-04 — Chỉ xem

**Given** `ONB_HR_ADMIN` **When** mở màn **Then** không thấy nút Phát hành, Lưu nháp.

---

# 19. Technical Notes

## Frontend Stack

React 19, TypeScript, Vite, Tailwind v4, shadcn (base-ui), React Router 7, TanStack Query, zod (ADR-001).

## Component Structure

```text
features/process-engine/
├── api/queries.ts       useProcess
├── api/mutations.ts     useUpdateProcess, useChangeProcessStartDate, usePublishProcess,
│                        useCreateStep, useUpdateStep, useDeleteStep, useSetStepVariants,
│                        useCreatePrepTask, useUpdatePrepTask
├── components/process-editor.tsx (đã có) …
└── mappers.ts           ProcessDetail ↔ Process (UI)
features/onboarding/pages/process-editor-page.tsx
```

## Implementation Notes

- Kiểu request/response import từ `services/api-types.ts` (sinh từ OpenAPI).
- `ProcessConfig` của Onboarding giữ nguyên; `update(fn)` hiện tại được thay bằng các mutation cụ thể.

---

# 20. Open Questions

| ID | Question |
|---|---|
| FE-ONB-001-Q1 | Giữ khối Trợ lý ở cột phải (Q-27)? Nếu bỏ, thay bằng nút "Kiểm tra kế hoạch". |
| FE-ONB-001-Q2 | Tự lưu từng trường hay chỉ lưu khi bấm "Lưu nháp"? Spec chọn tự lưu chặng, lưu tay tên/D0. |

---

# 21. Related Documents

[FEAT-ONB-001](uk-001-sprint-2-spec.ff.md) · [API publishProcess](uk-001-sprint-2-spec.api.md) · [07-folder-structure](../07-folder-structure.md) · [04-information-architecture](../04-information-architecture.md)

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |
