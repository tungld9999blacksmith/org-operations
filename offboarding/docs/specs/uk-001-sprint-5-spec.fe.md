# Frontend Technical Specification — Soạn hồ sơ offboarding (P-OFB-02)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-OFB-001](uk-001-sprint-5-spec.ff.md) |
| Screen | `P-OFB-02` Soạn hồ sơ; `M-OFB-01` Tạo hồ sơ (trên `P-OFB-01`); `M-OFB-02` Đổi LWD; `M-OFB-03` Lỗi phát hành |
| Route | `/offboarding/cases/:caseId?step=` |
| Version / Status | `v1.0` / `Draft` |
| Related API | [changeLastWorkingDay](uk-001-sprint-5-spec.api.md), [openapi.yaml](../api/openapi.yaml) |
| Last Updated | `2026-11-22` |

Hiện trạng: `features/offboarding/pages/case-editor-page.tsx` → `process-engine/components/process-editor.tsx` với `offboarding-config.ts` (mock). Spec này nối API.

---

# 2. Screen Overview

| Item | Value |
|---|---|
| Purpose | HR lập, phát hành và theo dõi hồ sơ nghỉ việc quanh LWD |
| Entry | P-OFB-01 (dòng / sau tạo), link từ đơn nghỉ đã duyệt |
| Exit | Breadcrumb `/offboarding`; 404 → empty state |
| Preconditions | `OFB_HR` |

---

# 3. UI Structure

```text
┌ Header: tên · badge trạng thái · lý do nghỉ · LWD [Đổi] · còn N ngày làm việc · Hạn thanh toán [tag] ┐
│                                                       [Lưu nháp] [Phát hành] [Đóng hồ sơ]          │
├ Người nghỉ (bảng: tên, HĐ, LWD sớm nhất, nguồn, cảnh báo thời hạn) ─────────────┬ Thư viện tài liệu │
├ Timeline chặng: Trước LWD · Ngày LWD · Sau LWD                                  │ Tóm tắt thu hồi    │
├ Chi tiết chặng: phụ trách, ticket, kết quả, danh sách thu hồi / tài khoản cần khoá│                    │
└─────────────────────────────────────────────────────────────────────────────────┴───────────────────┘
```

Dùng chung `ProcessEditor` (engine) với cấu hình Offboarding: nhãn mốc "LWD", nhóm chặng theo offset âm/dương.

---

# 4. Component Specification

## 4.1 Header LWD

| Property | Value |
|---|---|
| Data | `case.lastWorkingDay`, `workingDaysToLwd`, `paymentDueDate`, `status` |
| "Đổi" | Hiện ở `DRAFT`, `RUNNING` |

## 4.2 PaymentDueTag (`components/payment-due-tag.tsx`)

| Condition (từ backend `paymentTimeStatus` hoặc tính hiển thị từ ngày backend trả) | UI |
|---|---|
| Còn > 3 ngày làm việc | Neutral "Hạn thanh toán 20/01" |
| ≤ 3 | Warning "Sắp đến hạn thanh toán" |
| Quá | Danger "Quá hạn thanh toán" |

Không tự tính ngày làm việc ở client — dùng số backend trả (BR-OFB-17). Nếu openapi chưa có `paymentTimeStatus`, thêm vào `CaseSummary` (FE-OFB-001-Q1).

## 4.3 M-OFB-02 Đổi LWD

- DatePicker (min = hôm nay), checkbox "Đã thoả thuận LWD sớm hơn thời hạn báo trước" (chỉ hiện khi ngày < max `earliestLwd` của người nghỉ — kiểm sơ bộ client).
- Ghi chú ảnh hưởng: "Các hạn chưa xong, giờ khoá tài khoản và hạn thanh toán sẽ tính lại."
- Xác nhận → `changeLastWorkingDay`.
- Sau thành công, nếu `busyAssignees.length > 0` → MessageBar warning liệt kê người bận, link tới chặng.

## 4.4 LeaverTable

Cột cảnh báo: LWD < `earliestLwd` → badge "Chưa đủ thời hạn báo trước"; có thoả thuận → "Đã thoả thuận".

## 4.5 Recovery list (trong chi tiết chặng thu hồi)

Danh sách từ `listReturnItems`; tình trạng `GOOD`/`DAMAGED`/`MISSING` chỉ đọc với HR (ghi ở hộp ticket, US-OFB-25).

---

# 5. User Interaction

```mermaid
sequenceDiagram
    actor HR
    participant UI as P-OFB-02
    participant API as /api/v1
    HR->>UI: Đổi LWD
    UI->>UI: M-OFB-02
    HR->>UI: Xác nhận
    UI->>API: POST /offboarding/cases/{id}/lwd
    alt 422 NOTICE_PERIOD_NOT_MET
        API-->>UI: violations
        UI-->>HR: Lỗi trong modal, nêu người, gợi ý tick thoả thuận
    else 200
        API-->>UI: LwdChangeResult
        UI-->>HR: Header, timeline cập nhật, cảnh báo người bận
    end
```

| Action | API |
|---|---|
| Mở trang | `getOffboarding` |
| Đổi LWD | `changeLastWorkingDay` |
| Thêm người nghỉ | `addLeavers` |
| Phát hành | `publishOffboarding` |
| Sửa chặng, phụ trách, ticket | API engine dùng chung (Steps, Outcomes) |

---

# 6. State Management

Query `['offboarding','case',id]`; thành công `changeLastWorkingDay` → `setQueryData(result.case)`, invalidate `['offboarding','cases']` và `['tickets']`. UI cục bộ: modal, `?step=`.

---

# 7. API Integration

| API | Loading | Success | Failure |
|---|---|---|---|
| `getOffboarding` | Skeleton | Render | 404 empty, 403 "Không có quyền" |
| `changeLastWorkingDay` | Nút modal loading | Đóng modal, toast "Đã đổi LWD" | 400 tại trường; 409 MessageBar + Tải lại; 422 trong modal |
| `publishOffboarding` | Nút loading | Toast | 422 → M-OFB-03 |

Request đổi LWD gửi kèm `version` hiện có trong cache.

---

# 8. Client-side Validation

| Field | Rule | Message |
|---|---|---|
| LWD | ≥ hôm nay | "Chọn ngày từ hôm nay trở đi" |
| Thoả thuận | Bắt buộc tick khi ngày < LWD sớm nhất | "Cần xác nhận đã thoả thuận" (cảnh báo; backend quyết định) |

---

# 9–10. Loading / Empty

Skeleton header + timeline. Chưa có người nghỉ → thẻ "Thêm người nghỉ" (DRAFT).

---

# 11. Error States

| errorCode | UI |
|---|---|
| `VALIDATION_FAILED` | Tại trường |
| `ACCESS_DENIED` | Toast |
| `RESOURCE_NOT_FOUND` | Empty state |
| `BUSINESS_CONFLICT` | MessageBar + Tải lại |
| `NOTICE_PERIOD_NOT_MET` | Trong M-OFB-02, liệt kê người |
| `CASE_ALREADY_OPEN` | M-OFB-01: lỗi tại người nghỉ |
| `PUBLISH_VALIDATION_FAILED` | M-OFB-03 |

---

# 12. Error Handling

Giữ ngày đã chọn khi lỗi; GET retry 2 lần; mutation không tự retry.

---

# 13. Navigation

| Route | Page |
|---|---|
| `/offboarding` | `CaseListPage` (P-OFB-01) |
| `/offboarding/cases/:caseId` | `CaseEditorPage` (P-OFB-02) |

---

# 14. Permission

`OFB_HR` toàn quyền; vai trò khác bị `RequireRole` chặn.

---

# 15. Responsive

Như P-ONB-03: desktop hai cột từ `xl`; tablet một cột; mobile thông báo dùng máy tính.

---

# 16. Accessibility

Tag hạn thanh toán có icon + chữ; modal focus trap; DatePicker nhập bằng bàn phím.

---

# 17. Analytics

Không.

---

# 18. Acceptance Criteria

- **AC-01** Đổi LWD hợp lệ → header (LWD, còn N ngày, hạn thanh toán) và nhãn ngày các chặng đổi theo backend, không reload trang.
- **AC-02** 422 → modal giữ mở, hiện tên người chưa đủ thời hạn.
- **AC-03** Có người phụ trách bận → MessageBar liệt kê, bấm tên mở chặng.
- **AC-04** Hồ sơ `AWAITING_SETTLEMENT` → nút "Đổi" ẩn.

---

# 19. Technical Notes

```text
features/offboarding/
├── api/queries.ts      useOffboarding, useOffboardings, useReturnItems
├── api/mutations.ts    useCreateOffboarding, useChangeLastWorkingDay, usePublishOffboarding, useAddLeavers
├── components/payment-due-tag.tsx, change-lwd-dialog.tsx, leaver-table.tsx
├── mappers.ts          CaseDetail ↔ Process (engine), LWD = anchorDate
└── pages/case-editor-page.tsx
```

---

# 20. Open Questions

| ID | Question |
|---|---|
| FE-OFB-001-Q1 | Thêm `paymentTimeStatus` (TimeInfo) vào `CaseSummary` để client không tự tính? Đề xuất: có. |

---

# 21. Related Documents

[FEAT-OFB-001](uk-001-sprint-5-spec.ff.md) · [07-folder-structure](../07-folder-structure.md) · [04-information-architecture](../04-information-architecture.md)

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |
