# Functional Specification — Bàn giao công việc

> Feature **FEAT-OFB-002**, Sprint 6. API: [respondHandoverItem](uk-002-sprint-6-spec.api.md) · Entity: [ENT-OFB-002](uk-002-sprint-6-spec.entity.md) · FE: [P-OFB-07](uk-002-sprint-6-spec.fe.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-OFB-002` (= F-OFB-03, 17) |
| Feature Name | Danh mục bàn giao, người nhận xác nhận / hỏi lại / trả lại, buổi chuyển giao, quản lý xác nhận hoàn tất |
| Version / Status | `v1.0` / `Draft` — nội dung hạng mục phụ thuộc **D-OFB-04** |
| Business Owner | Phòng Nhân sự |
| Reviewer | HR, quản lý các phòng, Bảo mật thông tin |
| Created / Updated | `2026-11-22` |
| Related Design | React `leaver-portal-page.tsx` (lập), `handover-page.tsx` (nhận) |

---

# 2. Feature Overview

## 2.1 Description

Người nghỉ (hoặc quản lý lập thay) lập danh mục hạng mục bàn giao, chọn người nhận từng hạng mục, gửi. Người nhận xác nhận, hỏi lại hoặc trả lại từng hạng mục; có thể đặt buổi chuyển giao. Khi mọi hạng mục "Đã nhận", quản lý xác nhận bàn giao hoàn tất — điều kiện đóng hồ sơ (BR-OFB-15).

## 2.2 Business Objective

Không mất việc khi người nghỉ đi (G4); có bằng chứng bàn giao.

## 2.3 User Value

Người nhận chỉ nhận khi đủ; quản lý biết chính xác phần nào còn thiếu.

---

# 3. Scope

## 3.1 In Scope

US-OFB-05, 18, 19, 20 (phần bàn giao), 04 (danh sách việc trên cổng), 08, 23, 24 theo sprint plan — spec này đi sâu phần bàn giao (US-OFB-05, 18, 19).

## 3.2 Out of Scope

- Gợi ý hạng mục từ Jira/Teams/Outlook (D-OFB-04 có thể bỏ).
- Chuyển quyền hệ thống tự động.

---

# 4. Actors

| Actor | Responsibility |
|---|---|
| Người nghỉ (`LEAVER`) | Lập, sửa, gửi hạng mục; trả lời câu hỏi |
| Quản lý (`LINE_MANAGER`) | Lập thay, xác nhận hoàn tất |
| Người nhận (`HANDOVER_RECEIVER`) | Xác nhận / hỏi lại / trả lại; đặt buổi |
| HR | Theo dõi |

`HANDOVER_RECEIVER` là vai trò phát sinh: người dùng có ít nhất một hạng mục được gửi tới.

---

# 5. User Story

## US-OFB-05

**As a** người nhận bàn giao **I want to** xác nhận, hỏi lại hoặc trả lại từng hạng mục **So that** chỉ nhận khi đủ.

Additional: US-OFB-18 (lập, gửi), US-OFB-19 (buổi chuyển giao, báo nhận đủ).

---

# 6. Use Case — UC-OFB-03 Bàn giao công việc

| Item | Value |
|---|---|
| Trigger | Hồ sơ `RUNNING`; chặng bàn giao mở |
| Preconditions | Người nhận có tài khoản HRM, đang làm việc |
| Postconditions | Mọi hạng mục `ACCEPTED`; `ofb_handover_completion` có xác nhận của quản lý |

---

# 7. User Flow

```mermaid
flowchart TD
    A[Người nghỉ lập hạng mục] --> B[Chọn người nhận từng hạng mục]
    B --> C[Gửi: DRAFT -> SENT]
    C --> D{Người nhận}
    D -->|Xác nhận| E[ACCEPTED]
    D -->|Hỏi lại + câu hỏi| F[QUESTIONED]
    D -->|Trả lại + lý do| G[RETURNED]
    F --> H[Người nghỉ trả lời / sửa, gửi lại]
    G --> H
    H --> C
    E --> I{Mọi hạng mục ACCEPTED?}
    I -->|Có| J[Quản lý xác nhận hoàn tất]
    I -->|Chưa| K[Chờ]
```

---

# 8. Screens

| Screen | Purpose |
|---|---|
| `P-OFB-06` Cổng nghỉ việc — tab Bàn giao | Lập, gửi, xem phản hồi |
| `P-OFB-07` Nhận bàn giao | Danh sách hạng mục của tôi theo người nghỉ, phản hồi, đặt buổi |
| `P-OFB-08` Tracker | Quản lý xem, xác nhận hoàn tất |

---

# 9. Main Flow

1. A lập 4 hạng mục: dự án X (PROJECT) → B; tài liệu quy trình (DOCUMENT) → B; đầu mối khách hàng (CONTACT) → C; quyền admin Jira (ADMIN_RIGHT) → C. Gửi.
2. B xác nhận 1 hạng mục, hỏi lại hạng mục tài liệu "Bản mới nhất ở đâu?".
3. A trả lời, gửi lại; B xác nhận.
4. C đặt buổi chuyển giao 15/12 14:00 (kiểm lịch), sau buổi xác nhận cả hai.
5. Quản lý thấy 4/4 "Đã nhận", bấm Xác nhận hoàn tất.

---

# 10. Alternative Flow

- **AF-001** Quản lý lập thay khi người nghỉ không thao tác (nghỉ ngay, ABANDONMENT).
- **AF-002** Đổi người nhận: chỉ khi hạng mục `DRAFT`, `QUESTIONED`, `RETURNED`.

---

# 11. Exception Flow

| Condition | Behavior |
|---|---|
| Hỏi lại / trả lại không nội dung | `400 VALIDATION_FAILED` |
| Người không phải người nhận phản hồi | `403 ACCESS_DENIED` |
| Phản hồi hạng mục không ở `SENT` | `409 BUSINESS_CONFLICT` |
| Xác nhận hoàn tất khi còn hạng mục chưa `ACCEPTED` | `422 HANDOVER_ITEMS_OPEN` |
| Hồ sơ đã đóng | `409 BUSINESS_CONFLICT` |

---

# 12. Business Rules

- **BR-HO-01** Chỉ người nhận của hạng mục phản hồi (AC-UC-OFB-03).
- **BR-HO-02** QUESTION, RETURN bắt buộc nội dung 1–1000 ký tự.
- **BR-HO-03** Quản lý chỉ xác nhận hoàn tất khi mọi hạng mục `ACCEPTED`.
- **BR-OFB-15** Bàn giao hoàn tất là một điều kiện đóng hồ sơ.
- **D-OFB-04 (OPEN)** Nếu chốt bảo mật: API không nhận/không trả `details`, `link`; HRM chỉ ghi kết quả.

---

# 13. State / Status

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> SENT: sendHandoverItems
    SENT --> ACCEPTED: CONFIRM
    SENT --> QUESTIONED: QUESTION
    SENT --> RETURNED: RETURN
    QUESTIONED --> SENT: gửi lại
    RETURNED --> SENT: gửi lại
    ACCEPTED --> [*]
```

---

# 14. Data Requirements

| Data | Required | Note |
|---|---|---|
| Loại hạng mục `kind` | Yes | PROJECT, DOCUMENT, CONTACT, ADMIN_RIGHT, OTHER |
| Tiêu đề | Yes | ≤ 200 |
| Người nhận | Yes | Nhân viên đang làm, khác người nghỉ |
| Chi tiết, link | No | Chờ D-OFB-04 |
| Hạn | No | Mặc định LWD − 2 ngày làm việc |

---

# 15. Edge Cases

| Case | Behavior |
|---|---|
| Người nhận cũng đang có hồ sơ offboarding | Cảnh báo khi chọn; không chặn |
| LWD đổi | Hạn hạng mục chưa `ACCEPTED` dời theo |
| Người nhận nghỉ phép | Người nghỉ đổi người nhận sau khi người nhận trả lại |

---

# 16. Permissions

| Role | View | Create/Update | Respond | Confirm complete |
|---|---|---|---|---|
| `LEAVER` | Của mình | ✅ | ❌ | ❌ |
| `LINE_MANAGER` | Nhóm | ✅ lập thay | ❌ | ✅ |
| `HANDOVER_RECEIVER` | Hạng mục gửi tới mình | ❌ | ✅ | ❌ |
| `OFB_HR` | Tất cả | ❌ | ❌ | ❌ |

---

# 17. Acceptance Criteria

- **AC-001** Người nhận CONFIRM hạng mục `SENT` → `ACCEPTED`, ghi người, thời điểm; người nghỉ, quản lý thấy.
- **AC-002** QUESTION không có `text` → `400`.
- **AC-003** Người khác gọi respond → `403`.
- **AC-004** Quản lý xác nhận khi còn hạng mục `QUESTIONED` → `422 HANDOVER_ITEMS_OPEN`.

---

# 18. Non-functional

Audit mọi phản hồi; thông báo qua outbox ≤ 1 phút; P95 hộp nhận ≤ 2 s.

---

# 19–21. Dependencies, Assumptions, Constraints

FEAT-OFB-001; lịch bận (Q-28); D-OFB-04 có thể làm bỏ hai trường — thiết kế để bỏ được bằng cấu hình `Handover:AllowDetails`.

---

# 22. Glossary

| Term | Meaning |
|---|---|
| Hạng mục bàn giao | Một việc, tài liệu, đầu mối hoặc quyền chuyển cho người nhận |
| Buổi chuyển giao | Cuộc gặp để chuyển giao, có giờ và địa điểm |

---

# 24. Open Questions

| ID | Question |
|---|---|
| D-OFB-04 | Giữ link hay chỉ mã; có hiện tên hạng mục; bỏ gợi ý Jira/Teams/Outlook? |
| FF-OFB-002-Q1 | Hạng mục `ACCEPTED` có được mở lại? Spec: không ở V1. |

---

# 25. Traceability

| Item | Reference |
|---|---|
| US | US-OFB-05, 18, 19 |
| AC | AC-UC-OFB-03 |
| API | `listHandoverItems`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`, `respondHandoverItem`, `scheduleHandoverSession`, `confirmHandoverComplete`, `getMyHandoverInbox` |

---

# 27. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |

---

# 28. Approval

| Role | Decision | Date |
|---|---|---|
| Business Owner | Pending (D-OFB-04) | |
| Developer | Draft | 2026-11-22 |
