# Frontend Technical Specification — Nhận bàn giao (P-OFB-07)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-OFB-002](uk-002-sprint-6-spec.ff.md) |
| Screen | `P-OFB-07` Nhận bàn giao; phần lập ở tab Bàn giao của `P-OFB-06` |
| Route | `/handover` (hộp nhận), `/my-offboarding?tab=handover` (lập) |
| Version / Status | `v1.0` / `Draft` — chờ D-OFB-04 cho cột chi tiết/link |
| Related API | [respondHandoverItem](uk-002-sprint-6-spec.api.md) |
| Last Updated | `2026-11-22` |

Hiện trạng: `features/offboarding/pages/handover-page.tsx` (mock). Đích: `features/handover/`.

---

# 2. Screen Overview

| Item | Value |
|---|---|
| Purpose | Người nhận xem hạng mục được giao, phản hồi từng hạng mục, đặt buổi chuyển giao |
| Entry | Menu "Nhận bàn giao" (hiện khi có hạng mục), email thông báo |
| Preconditions | Có ít nhất một hạng mục gửi tới mình |

---

# 3. UI Structure

```text
┌ Tiêu đề: Nhận bàn giao · bộ lọc: Cần phản hồi | Đang hỏi | Đã nhận ┐
├ Nhóm theo người nghỉ: tên · LWD · còn N ngày · [Đặt buổi chuyển giao] ┤
│  Hạng mục: [icon kind] tiêu đề · badge trạng thái · badge thời gian   │
│            chi tiết / link (nếu cho phép)                            │
│            [Xác nhận] [Hỏi lại] [Trả lại]                            │
│  Buổi chuyển giao đã đặt                                             │
└──────────────────────────────────────────────────────────────────────┘
```

---

# 4. Component Specification

## 4.1 HandoverInbox

Data: `getMyHandoverInbox` → nhóm theo người nghỉ.

## 4.2 HandoverItemRow

| Status | Nút |
|---|---|
| `SENT` | Xác nhận, Hỏi lại, Trả lại |
| `QUESTIONED` / `RETURNED` | Không nút; hiện câu hỏi/lý do và "Đang chờ người nghỉ" |
| `ACCEPTED` | Không nút; "Đã nhận lúc …" |

- "Hỏi lại", "Trả lại" mở ô nhập trong dòng (không modal), bắt buộc 1–1000 ký tự.
- `details`/`link` `null` → không hiện khối chi tiết (D-OFB-04). Link mở tab mới, `rel="noopener noreferrer"`.

## 4.3 ScheduleSessionDialog

Chọn giờ bắt đầu/kết thúc, địa điểm, chủ đề; hiện lịch bận của hai bên (`listAssigneeAvailability`); gửi `scheduleHandoverSession`.

---

# 5. User Interaction

```mermaid
sequenceDiagram
    actor R as Người nhận
    participant UI as HandoverItemRow
    participant API as /api/v1
    R->>UI: Hỏi lại + nội dung
    UI->>API: POST /offboarding/handover/{id}/response
    alt 200
        API-->>UI: HandoverItem QUESTIONED
        UI-->>R: Dòng cập nhật, toast "Đã gửi câu hỏi"
    else 409
        API-->>UI: BUSINESS_CONFLICT
        UI-->>R: "Hạng mục vừa thay đổi" + tải lại
    end
```

| Action | API |
|---|---|
| Mở trang | `getMyHandoverInbox` |
| Xác nhận / Hỏi lại / Trả lại | `respondHandoverItem` |
| Đặt buổi | `scheduleHandoverSession` |

---

# 6. State Management

Query `['handover','inbox']`; mutation thành công → cập nhật phần tử trong cache (optimistic không dùng — cần xác nhận server). Ô nhập nội dung giữ trong state cục bộ của dòng.

---

# 7. API Integration

| API | Success | Failure |
|---|---|---|
| `respondHandoverItem` | Thay item trong cache; toast | 400 tại ô nhập; 403 toast; 409 MessageBar + tải lại |
| `scheduleHandoverSession` | Thêm buổi vào nhóm | 400 tại trường; 409 `ASSIGNEE_BUSY` nếu backend trả → hỏi xác nhận |

---

# 8. Client-side Validation

| Field | Rule | Message |
|---|---|---|
| Nội dung hỏi/trả | 1–1000 | "Nhập nội dung" |
| Giờ kết thúc | > bắt đầu | "Giờ kết thúc phải sau giờ bắt đầu" |

---

# 9–10. Loading / Empty

Skeleton 3 nhóm. Không có hạng mục → "Bạn chưa được giao hạng mục bàn giao nào".

---

# 11. Error States

| errorCode | UI |
|---|---|
| `VALIDATION_FAILED` | Tại ô nhập |
| `ACCESS_DENIED` | Toast "Bạn không phải người nhận hạng mục này" |
| `RESOURCE_NOT_FOUND` | Bỏ dòng, toast |
| `BUSINESS_CONFLICT` | MessageBar + Tải lại |

---

# 13. Navigation

| Route | Page |
|---|---|
| `/handover` | `HandoverPage` |
| `/my-offboarding` | `LeaverPortalPage` (tab Bàn giao) |

---

# 14. Permission

Chỉ hiện menu khi người dùng có hạng mục (claim/endpoint `me` trả `isHandoverReceiver`). Quản lý xem qua tracker, không qua trang này.

---

# 15. Responsive

Hỗ trợ mobile đầy đủ (người nhận thường phản hồi trên điện thoại): một cột, nút xếp dọc.

---

# 16. Accessibility

Badge icon + chữ; ô nhập có label; thông báo kết quả qua `aria-live`.

---

# 18. Acceptance Criteria

- **AC-01** Hạng mục `SENT` có 3 nút; bấm Xác nhận → "Đã nhận", nút biến mất.
- **AC-02** Hỏi lại trống → nút gửi khoá.
- **AC-03** `details`/`link` null → không có khối chi tiết, không lỗi.
- **AC-04** Mobile 375 px: thao tác đủ không cuộn ngang.

---

# 19. Technical Notes

```text
features/handover/
├── api/queries.ts     useMyHandoverInbox
├── api/mutations.ts   useRespondHandoverItem, useScheduleHandoverSession
├── components/handover-item-row.tsx, schedule-session-dialog.tsx
└── pages/handover-page.tsx
```

---

# 20. Open Questions

| ID | Question |
|---|---|
| D-OFB-04 | Hiển thị chi tiết/link hay chỉ tiêu đề + mã. |
| FE-OFB-002-Q1 | Có endpoint `me` trả `isHandoverReceiver` để hiện menu? Đề xuất thêm vào `GET /me`. |

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |
