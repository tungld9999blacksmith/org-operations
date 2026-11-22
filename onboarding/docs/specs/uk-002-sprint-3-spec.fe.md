# Frontend Technical Specification — Hộp ticket (P-ONB-09/10)

## 1. Document Information

| Field | Value |
| --- | --- |
| Feature | [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) |
| Screen | `P-ONB-09` Hộp ticket, `P-ONB-10` Chi tiết ticket; khối Phụ trách trên `P-ONB-03`, `D-ONB-03` Tạo ticket |
| Route | `/tickets`, `/tickets/:ticketId` |
| Version | `v1.0` |
| Status | `Draft` |
| Related API | [completeTicket](uk-002-sprint-3-spec.api.md), [openapi.yaml](../api/openapi.yaml) |
| Last Updated | `2026-11-22` |

Hiện trạng: `features/onboarding/pages/ticket-inbox-page.tsx` (mock), `process-engine/components/owner-block.tsx`, `ticket-drawer.tsx`.

---

# 2. Screen Overview

## 2.1 Purpose

Back-office xem, phản hồi và hoàn thành ticket onboarding; HR chỉ định phụ trách.

## 2.2 Entry Points

| Entry | Condition |
|---|---|
| Menu "Hộp ticket" | Vai trò `SUPPORT_STAFF`, `SUPPORT_LEAD` |
| Link trong email ticket | Mở `/tickets/:id` (đăng nhập trước) |
| Khối Phụ trách P-ONB-03 | HR, bấm mã ticket |

## 2.3 Exit Points

Breadcrumb về `/tickets`; ticket ngoài phạm vi → empty state.

## 2.4 Preconditions

Đăng nhập; có ít nhất một vai trò ở trên hoặc `ONB_HR`.

---

# 3. UI Structure

## 3.1 Layout

```text
┌ Tabs: Của tôi | Của phòng (trưởng bộ phận)   Lọc: Cần phản hồi · Đang làm · Đã xong ┐
├──────────────── danh sách thẻ ─────────────┬──────────── chi tiết ────────────────┤
│ [badge trạng thái] [badge thời gian] tiêu đề│ Thời gian · địa điểm · hạn chấp nhận │
│ process · hạn                              │ Mô tả HR · Bảng theo người (mã TS)     │
│                                            │ Kết quả cần đạt (checkbox)             │
│                                            │ Lịch sử · [Chấp nhận][Từ chối][...]    │
└────────────────────────────────────────────┴──────────────────────────────────────┘
```

## 3.2 Screen Layout Notes

Trên `lg` hai cột; dưới `lg` chi tiết mở thành trang riêng `/tickets/:id`.

---

# 4. Component Specification

## 4.1 TicketList

| Property | Value |
|---|---|
| Data Source | `listMyTickets?scope=mine|dept&status=` (`useMyTickets`) |
| Visibility | Tab "Của phòng" chỉ với `SUPPORT_LEAD` |

### Behavior

Bấm thẻ → chọn ticket (URL `/tickets/:id`). Đếm số ở mỗi bộ lọc từ `meta.counts`.

## 4.2 TicketDetail actions

| Status | Người xem | Nút |
|---|---|---|
| `PENDING` | người nhận | Chấp nhận, Từ chối |
| `SENT` | trưởng phòng | Phân công (chọn thành viên) |
| `ACCEPTED`/`DEPT_ASSIGNED` | người được giao / trưởng phòng | Cập nhật tiến độ, Hoàn thành |
| `DONE`/`DECLINED` | mọi người | Không nút |

### Validation

- Từ chối: lý do 1–500 ký tự.
- Hoàn thành `PROVISION`: ô mã tài sản mỗi người, không trùng.

### UI Error

Lỗi tại ô mã (theo `violations[].target = person:{id}`).

## 4.3 OwnerBlock (P-ONB-03)

Chọn Phòng / Người; khi Người: danh sách `listAssigneeAvailability` (rảnh/bận); chọn người bận → M-ONB-04 → gửi `assignStep { confirmBusy: true }`. "Tạo ticket" mở D-ONB-03 (`createStepTicket`, tuỳ chọn `sendEmail`).

## 4.4 OutcomeList

Checkbox đánh done (`completeOutcome`); HR thấy thêm "Mở lại" (`reopenOutcome`). Kết quả đánh thay hiện "HR đánh thay".

---

# 5. User Interaction

## 5.1 Interaction Flow

```mermaid
sequenceDiagram
    actor S as Người hỗ trợ
    participant UI as TicketDetail
    participant API as /api/v1
    S->>UI: Chấp nhận
    UI->>API: POST /tickets/execution/{id}/accept
    API-->>UI: ExecutionTicket ACCEPTED
    S->>UI: Tick kết quả
    UI->>API: POST /onboarding/outcomes/{id}/complete
    S->>UI: Nhập mã, Hoàn thành
    UI->>API: POST /tickets/execution/{id}/complete
    alt 422
        API-->>UI: violations
        UI-->>S: Lỗi tại ô mã hoặc kết quả
    else 200
        API-->>UI: DONE
        UI-->>S: Toast, thẻ sang "Đã xong"
    end
```

## 5.2 Interaction Table

| Action | API | UI |
|---|---|---|
| Chấp nhận | `acceptTicket` | Badge đổi, toast |
| Từ chối | `declineTicket` | Dialog lý do |
| Phân công | `dispatchTicket` | Select thành viên |
| Cập nhật | `postTicketProgress` | Ghi vào lịch sử |
| Hoàn thành | `completeTicket` | Dialog mã TS nếu cấp phát |

---

# 6. State Management

- Query keys: `['tickets', scope, status]`, `['tickets', id]`.
- Mutation thành công: `setQueryData` ticket, invalidate danh sách; nếu xem từ P-ONB-03 thì invalidate `['onboarding','process',processId]`.
- Trạng thái dialog cục bộ.

---

# 7. API Integration

## 7.1 Load

`listMyTickets` khi mount/đổi tab; chi tiết lấy từ phần tử danh sách (openapi chưa có `getTicket`; thêm nếu cần mở trực tiếp từ link email — FE-ONB-002-Q2). Loading: skeleton thẻ. Lỗi: MessageBar + Thử lại.

## 7.2 Complete

Request `{ assetCodes, note }`, header `Idempotency-Key`. 422 → map `violations`; 409 → "Ticket đã thay đổi" + tải lại.

---

# 8. Client-side Validation

| Field | Rule | Message |
|---|---|---|
| Lý do từ chối | 1–500 | "Nhập lý do từ chối" |
| Mã tài sản | `^[A-Z0-9-]{1,50}$`, không trùng | "Mã không hợp lệ" / "Mã bị trùng" |
| Tiến độ | 1–1000 | "Nhập nội dung" |

---

# 9. Loading States

Danh sách: skeleton 5 thẻ. Nút đang gửi: loading, khoá các nút hành động khác của ticket.

---

# 10. Empty States

| Condition | UI |
|---|---|
| Không có ticket ở bộ lọc | "Không có ticket nào cần phản hồi" |
| Chưa chọn ticket (desktop) | "Chọn một ticket để xem" |

---

# 11. Error States

| HTTP / errorCode | UI |
|---|---|
| 400 `VALIDATION_FAILED` | Lỗi tại trường |
| 403 `ACCESS_DENIED` | Toast "Bạn không được giao ticket này" |
| 404 | Empty state |
| 409 `TICKET_ALREADY_CLOSED` | MessageBar, tải lại |
| 422 `ASSET_CODE_REQUIRED` | Lỗi tại ô mã |
| 422 `OUTCOMES_OPEN` | MessageBar liệt kê kết quả chưa xong |
| 409 `ASSIGNEE_BUSY` (OwnerBlock) | Mở M-ONB-04 |

---

# 12. Error Handling

Giữ dữ liệu đã nhập khi lỗi; GET retry 2 lần; mutation không tự retry.

---

# 13. Navigation

| Route | Page |
|---|---|
| `/tickets` | `TicketInboxPage` |
| `/tickets/:ticketId` | `TicketInboxPage` (đã chọn) |

---

# 14. Permission / Visibility

| Role | Behavior |
|---|---|
| `SUPPORT_STAFF` | Tab Của tôi |
| `SUPPORT_LEAD` | Thêm tab Của phòng, Phân công |
| `ONB_HR` | Xem chi tiết ticket từ process; không nút Chấp nhận/Hoàn thành |

---

# 15. Responsive / Device Behavior

Mobile: danh sách → trang chi tiết; nút hành động dính đáy. Desktop: hai cột.

---

# 16. Accessibility

Badge có icon + chữ; dialog focus trap; danh sách là `listbox` có điều hướng phím.

---

# 17. Analytics / Tracking

Không.

---

# 18. Acceptance Criteria

- **AC-01** Người nhận thấy ticket mới ở "Cần phản hồi" kèm hạn chấp nhận.
- **AC-02** Từ chối không lý do: nút xác nhận khoá.
- **AC-03** Hoàn thành cấp phát thiếu mã: lỗi tại ô của đúng người.
- **AC-04** Trưởng phòng phân công: ticket chuyển sang "Của tôi" của người được chọn.

---

# 19. Technical Notes

```text
features/tickets/            (mới, tách khỏi onboarding vì Offboarding dùng chung)
├── api/queries.ts     useMyTickets, useTicket
├── api/mutations.ts   useAcceptTicket, useDeclineTicket, useDispatchTicket,
│                      usePostTicketProgress, useCompleteTicket
├── components/ticket-card.tsx, ticket-detail.tsx, complete-dialog.tsx
└── pages/ticket-inbox-page.tsx  (chuyển từ features/onboarding)
```

---

# 20. Open Questions

| ID | Question |
|---|---|
| FE-ONB-002-Q2 | Thêm `GET /tickets/execution/{ticketId}` cho link email? Đề xuất: có. |
| FE-ONB-002-Q1 | Thông báo trong app (chuông) hay chỉ email cho ticket mới? V1: email + đếm badge menu. |

---

# 21. Related Documents

[FEAT-ONB-002](uk-002-sprint-3-spec.ff.md) · [ENT-TKT-001](uk-002-sprint-3-spec.entity.md) · [07-folder-structure](../07-folder-structure.md)

---

# 22. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |
