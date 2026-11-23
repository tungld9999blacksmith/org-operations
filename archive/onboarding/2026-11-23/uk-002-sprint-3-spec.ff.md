# Functional Specification — Chỉ định phụ trách và ticket thực hiện back-office

> Feature **FEAT-ONB-002**, Sprint 3 (I3 Assignment + ticket M3). Chi tiết HTTP: [API completeTicket](uk-002-sprint-3-spec.api.md); giao diện: [Frontend](uk-002-sprint-3-spec.fe.md); dữ liệu: [Entity](uk-002-sprint-3-spec.entity.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-ONB-002` (= F-ONB-03, 19, 21, 22, 23 trong [02-features](../02-features.md)) |
| Feature Name | Chỉ định phụ trách, ticket thực hiện, kết quả cần đạt |
| Document Version | `v1.0` |
| Status | `Draft` |
| Product / Project | HRM · Onboarding + Ticket M3 |
| Business Owner | Phòng Nhân sự |
| Author | Chủ dự án |
| Reviewer | Phòng Nhân sự, trưởng IT, trưởng Hành chính |
| Stakeholders | HR, IT, Hành chính, C&B, L&D, quản lý |
| Created Date | `2026-11-22` |
| Updated Date | `2026-11-22` |
| Related PRD | [onboarding-prd.md](../../onboarding-prd.md) |
| Related Frontend Spec | [uk-002-sprint-3-spec.fe.md](uk-002-sprint-3-spec.fe.md) |
| Related API Spec | [uk-002-sprint-3-spec.api.md](uk-002-sprint-3-spec.api.md) |
| Related Design / Figma | Prototype `prototype/module/backoffice.html`; React `ticket-inbox-page.tsx`, `owner-block.tsx`, `ticket-drawer.tsx` |
| Related GitHub Issue | Chưa tạo |

---

# 2. Feature Overview

## 2.1 Feature Description

HR chỉ định cho mỗi chặng một phòng ban hoặc một người cụ thể (xem lịch bận), rồi tạo ticket thực hiện theo mẫu, có thể kèm email. Người nhận chấp nhận hoặc từ chối có lý do; ticket gửi phòng thì trưởng bộ phận phân công. Bên được giao cập nhật tiến độ và đánh done từng kết quả cần đạt; ticket cấp phát chỉ xong khi có mã tài sản cho từng người, kết quả ghi vào Sổ cấp phát.

## 2.2 Business Objective

Back-office nhận việc rõ ràng, phản hồi sớm; HR biết ngay chặng nào chưa có người nhận (G1, G7). Sổ cấp phát đủ để offboarding thu hồi đúng (G5).

## 2.3 User Objective

- HR: biết chặng nào đã có người nhận, ai từ chối, vì sao.
- Back-office: một hộp ticket, biết hạn chấp nhận, hạn hoàn thành, yêu cầu theo từng người.

## 2.4 Business Value

Giảm nhắn tin rời rạc; không thiếu thiết bị ngày đầu; có bằng chứng ai làm gì lúc nào.

---

# 3. Scope

## 3.1 In Scope

- Chỉ định phòng/người, xem lịch bận, xác nhận khi chọn người đang bận (US-ONB-21).
- Tạo ticket tuỳ chỉnh từ mẫu, kèm email tuỳ chọn (US-ONB-24) — phần AI tổng hợp chỉ là gợi ý (Sprint 4).
- Chấp nhận / từ chối / phân công (US-ONB-22, 23); hạn chấp nhận (BR-ONB-17).
- Cập nhật tiến độ, hoàn thành ticket, mã tài sản, Sổ cấp phát (US-ONB-03, BR-ONB-05).
- Đánh done, mở lại kết quả cần đạt; người mới xác nhận phần của mình (US-ONB-25, 26).

## 3.2 Out of Scope

- Nhắc và leo thang khi quá hạn chấp nhận (job ở Sprint 4).
- Đồng bộ lịch Outlook/Teams (Q-28) — V1 lịch bận nhập trong HRM.
- Ticket phê duyệt (M3 chung, không thuộc onboarding).

---

# 4. Actors & Stakeholders

## 4.1 Actors

| Actor | Type | Responsibility |
| --- | --- | --- |
| HR (`ONB_HR`) | User | Chỉ định, tạo ticket, đánh done thay, mở lại kết quả |
| Người hỗ trợ (`SUPPORT_STAFF`) | User | Chấp nhận / từ chối ticket gửi đích danh, làm, hoàn thành |
| Trưởng bộ phận (`SUPPORT_LEAD`) | User | Phân công ticket gửi phòng |
| Quản lý, buddy | User | Nhận ticket chặng của mình (chặng hội nhập) |
| Người mới (`NEW_HIRE`) | User | Xác nhận kết quả giao "Người mới" |
| Ticket M3 | System | Lưu vòng đời ticket |

## 4.2 Stakeholders

| Stakeholder | Organization / Team | Interest / Responsibility |
| --- | --- | --- |
| Trưởng IT, Hành chính | Back-office | Phân bổ người trong phòng |
| Kế toán / Offboarding | HR | Sổ cấp phát chính xác |

---

# 5. User Story

## US-ONB-22

**As a** người hỗ trợ
**I want to** chấp nhận hoặc từ chối ticket kèm lý do
**So that** HR biết sớm để xử lý

### Additional User Stories

- `US-ONB-21`: chỉ định người theo lịch rảnh.
- `US-ONB-23`: trưởng bộ phận nhận ticket gửi phòng và phân công.
- `US-ONB-24`: ticket tuỳ chỉnh theo mẫu, kèm email.
- `US-ONB-25`: bên được giao đánh done từng kết quả.
- `US-ONB-26`: người mới xác nhận phần của mình.
- `US-ONB-03`: ghi mã tài sản khi hoàn thành ticket cấp phát.
- `US-ONB-02`: ticket back-office tự sinh khi phát hành (phần tạo ticket ở [FEAT-ONB-001](uk-001-sprint-2-spec.ff.md)).

---

# 6. Use Case

## UC-ONB-14 — Chỉ định phụ trách chặng (kèm UC-ONB-15, 03, 16)

### 6.1 Use Case Description

HR giao chặng; người nhận phản hồi; bên được giao thực hiện và đánh done.

### 6.2 Primary Actor

HR; người hỗ trợ.

### 6.3 Supporting Actors / Systems

- Ticket M3; Sổ cấp phát; Email (outbox).

### 6.4 Trigger

HR chọn phụ trách trên chặng, hoặc phát hành process có chặng đã chọn phụ trách.

### 6.5 Preconditions

- Process đã có chặng; người nhận có tài khoản HRM.

### 6.6 Postconditions

- Chặng có `ownerStatus` phản ánh ticket: `PENDING`/`SENT` → `ACCEPTED`/`DEPT_ASSIGNED`/`DECLINED`.
- Ticket hoàn thành ghi Sổ cấp phát (ticket cấp phát) và kết quả cần đạt của bên được giao.

---

# 7. User Flow

## 7.1 Main User Flow

```mermaid
flowchart TD
    A[HR chọn phụ trách chặng] --> B{Phòng hay người?}
    B -->|Người| C[Xem lịch bận, chọn, tạo ticket]
    B -->|Phòng| D[Tạo ticket gửi phòng]
    C --> E{Người nhận}
    E -->|Chấp nhận| F[ACCEPTED]
    E -->|Từ chối + lý do| G[DECLINED, HR được báo]
    D --> H[Trưởng bộ phận phân công]
    H --> F2[DEPT_ASSIGNED]
    F --> I[Làm, cập nhật tiến độ, đánh done kết quả]
    F2 --> I
    I --> J{Ticket cấp phát?}
    J -->|Có| K[Nhập mã tài sản từng người]
    J -->|Không| L[Hoàn thành]
    K --> L
    L --> M[Sổ cấp phát + kết quả cập nhật, HR thấy]
```

## 7.2 Flow Description

| Step | Actor | Action / Event | System Response | Result |
| --- | --- | --- | --- | --- |
| 1 | HR | Chọn người IT · Phạm Minh Khoa | Hiện lịch bận; nếu bận hỏi xác nhận | Chặng `PENDING` |
| 2 | HR | Tạo ticket "Thiết bị" | Mô tả từ mẫu + bảng cấu hình theo người; hạn chấp nhận 17:00 ngày làm việc kế tiếp | Ticket `PENDING` |
| 3 | Khoa | Chấp nhận | Ghi người, thời điểm | Chặng `ACCEPTED` |
| 4 | Khoa | Cập nhật tiến độ | Ghi lịch sử, hiện cho HR | — |
| 5 | Khoa | Nhập mã tài sản, hoàn thành | Kiểm đủ mã, ghi Sổ cấp phát, đánh done kết quả IT | Ticket `DONE` |

---

# 8. Screen / UI Flow

## 8.1 Screen Flow

```text
[P-ONB-03 khối Phụ trách] --> [M-ONB-04 xác nhận người bận] --> [D-ONB-03 Tạo ticket]
[P-ONB-09 Hộp ticket] --> [P-ONB-10 Chi tiết ticket] --> [Modal: từ chối | cập nhật | mã tài sản]
```

## 8.2 Screen List

| Screen ID | Screen Name | Purpose | Entry From | Exit To |
| --- | --- | --- | --- | --- |
| `P-ONB-03` | Soạn process (khối Phụ trách, kết quả) | Chỉ định, tạo ticket, đánh done thay | P-ONB-02 | D-ONB-03 |
| `D-ONB-03` | Drawer tạo ticket | Mẫu, mô tả, email, hạn chấp nhận | P-ONB-03 | P-ONB-03 |
| `P-ONB-09` | Hộp ticket | Danh sách Của tôi / Của phòng | Menu "Hộp ticket" | P-ONB-10 |
| `P-ONB-10` | Chi tiết ticket | Phản hồi, làm, hoàn thành | P-ONB-09 | Modal |

## 8.3 Screen / UI Reference

### P-ONB-09/10 — Hộp ticket

**Purpose** Một chỗ cho back-office xử lý ticket onboarding.

**Main UI** Tab Của tôi / Của phòng; lọc Cần phản hồi / Đang làm / Đã xong; thẻ ticket có badge trạng thái và badge thời gian; chi tiết có thời gian, địa điểm, hạn, mô tả HR, bảng theo người, kết quả cần đạt, lịch sử.

**Business Meaning** Mỗi ticket là một cam kết của bên back-office với một chặng.

**User Action** Chấp nhận, từ chối, phân công, cập nhật, đánh done kết quả, hoàn thành.

**System Behavior** Nút chỉ hiện khi đúng người, đúng trạng thái; hạn và trạng thái thời gian do backend tính.

**Design Reference** `ticket-inbox-page.tsx`.

---

# 9. Main Flow

## 9.1 Happy Path

1. HR chọn "Người cụ thể" cho chặng "Chuẩn bị thiết bị", chọn Phạm Minh Khoa (rảnh), tạo ticket theo mẫu "Thiết bị".
2. Khoa thấy ticket ở "Cần phản hồi", chấp nhận.
3. Khoa cập nhật "Đã nhận laptop từ kho, đang cài phần mềm".
4. Khoa đánh done kết quả "Cài đặt, bàn giao laptop", nhập mã TS-0412 cho người mới, bấm Hoàn thành.
5. Ticket `DONE`; Sổ cấp phát có dòng TS-0412; HR thấy chặng xanh.

---

# 10. Alternative Flow

## AF-001 — Ticket gửi phòng

**Condition** HR chọn "Phòng ban: IT".

**Flow** 1. Ticket `SENT` vào "Của phòng" của trưởng IT. 2. Trưởng IT chọn thành viên, bấm Phân công. 3. Ticket `DEPT_ASSIGNED`, vào "Của tôi" của người được phân công.

**Expected Result** Chặng hiện "Đã phân công · tên người".

## AF-002 — HR đánh done thay

**Condition** Bên được giao báo đã xong nhưng không thao tác.

**Flow** HR đánh done trên P-ONB-03; hệ thống ghi `onBehalf = true`.

**Expected Result** Kết quả xong, ghi rõ HR đánh thay.

---

# 11. Exception Flow

## EF-001 — Người nhận từ chối

**Condition** Người nhận bận, nghỉ phép.

**System Behavior** Bắt buộc lý do; chặng `DECLINED`; HR được báo (outbox).

**User Experience** HR thấy chặng "Cần xử lý" với lý do; chọn người khác.

**Recovery** Chỉ định lại, tạo ticket mới.

## EF-002 — Thiếu mã tài sản

**Condition** Ticket cấp phát, một người chưa có mã.

**System Behavior** Không hoàn thành (`ASSET_CODE_REQUIRED`).

**User Experience** Lỗi tại ô mã của người đó.

**Recovery** Nhập đủ rồi hoàn thành.

## EF-003 — Chọn người đang bận

**Condition** Người có lịch bận trùng khung giờ chặng.

**System Behavior** Yêu cầu xác nhận (`ASSIGNEE_BUSY` nếu thiếu `confirmBusy`).

**User Experience** Hộp xác nhận M-ONB-04 nêu lịch bận.

**Recovery** Chọn người khác hoặc xác nhận vẫn giao.

---

# 12. Business Rules

## BR-ONB-05 — Ticket cấp phát cần đủ kết quả

Chỉ hoàn thành khi có mã tài sản cho từng người; kết quả ghi Sổ cấp phát. **Priority** High

## BR-ONB-10 — Chỉ người bấm gửi

Email kèm ticket chỉ gửi khi HR bấm "Tạo ticket và gửi email". **Priority** High

## BR-ONB-15 — Ai được đánh done kết quả

Bên được giao, HR (ghi đánh thay), hoặc người mới (xác nhận phần của mình); chỉ HR mở lại. **Priority** High

## BR-ONB-17 — Hạn chấp nhận ticket

Ticket đích danh phải được chấp nhận trước 17:00 ngày làm việc kế tiếp (cấu hình). **Priority** Medium

## BR-ONB-18 — Bảng giá trị theo người

Ticket của chặng có biến thể luôn kèm bảng theo người. **Priority** High

---

# 13. State / Status

## 13.1 State List

| State | Meaning | Entry Condition | Exit Condition |
| --- | --- | --- | --- |
| `SENT` | Gửi phòng, chờ phân công | Ticket tới phòng | Phân công |
| `PENDING` | Gửi người, chờ chấp nhận | Ticket tới người | Chấp nhận / từ chối |
| `ACCEPTED` | Người nhận đã nhận | Chấp nhận | Hoàn thành |
| `DEPT_ASSIGNED` | Trưởng phòng đã phân công | Phân công | Hoàn thành |
| `DECLINED` | Bị từ chối | Từ chối có lý do | — (HR tạo ticket mới) |
| `DONE` | Hoàn thành | Hoàn thành hợp lệ | — |

## 13.2 State Transition

```mermaid
stateDiagram-v2
    [*] --> PENDING: ticket tới người
    [*] --> SENT: ticket tới phòng
    PENDING --> ACCEPTED: acceptTicket
    PENDING --> DECLINED: declineTicket
    SENT --> DEPT_ASSIGNED: dispatchTicket
    ACCEPTED --> DONE: completeTicket
    DEPT_ASSIGNED --> DONE: completeTicket
    DECLINED --> [*]
    DONE --> [*]
```

---

# 14. Data Requirements

## 14.1 Required Data

| Data | Type | Required | Description | Source |
| --- | --- | ---: | --- | --- |
| Phụ trách | phòng / người | Yes | `ownerMode`, `departmentId` / `userId` | HR |
| Lý do từ chối | `string` | Yes khi từ chối | ≤ 500 ký tự | Người nhận |
| Mã tài sản | `string` / người | Yes với ticket cấp phát | Theo quy ước kho (TS-xxxx) | IT, Hành chính |

## 14.2 Data Dependency

| Data / Entity | Why Needed | Read / Write | Owner |
| --- | --- | --- | --- |
| `onb_step` | Trạng thái phụ trách | Write | Onboarding |
| `tkt_ticket`, `tkt_ticket_history` | Vòng đời ticket | Write | Ticket M3 |
| `shared_asset_ledger` | Sổ cấp phát | Write | HRM |
| `onb_outcome` | Kết quả cần đạt | Write | Onboarding |

---

# 15. Business Error & Edge Cases

| Case ID | Scenario | Expected Business Behavior | User Outcome |
| --- | --- | --- | --- |
| `EDGE-001` | Phản hồi ticket đã đóng | Từ chối (`TICKET_ALREADY_CLOSED`) | Thông báo ticket đã đóng |
| `EDGE-002` | Hoàn thành khi còn kết quả của mình chưa done | Từ chối (`OUTCOMES_OPEN`) | Nút Hoàn thành khoá kèm giải thích |
| `EDGE-003` | Mã tài sản trùng giữa hai người | Từ chối (`VALIDATION_FAILED`) | Lỗi tại ô mã |
| `EDGE-004` | Người mới bị gỡ sau khi ticket gửi | Bảng theo người bỏ người đó; ticket thu hồi nếu đã cấp (BR-ONB-12, ngoài sprint) | — |

---

# 16. Permissions & Access

## 16.1 Access Matrix

| Role / Actor | View | Create | Update | Delete | Notes |
| --- | ---: | ---: | ---: | ---: | --- |
| `ONB_HR` | ✅ | ✅ ticket | ✅ chỉ định, đánh done thay, mở lại | ❌ | |
| `SUPPORT_STAFF` | ✅ ticket của mình | ❌ | ✅ chấp nhận, từ chối, làm | ❌ | Phạm vi `assigned` |
| `SUPPORT_LEAD` | ✅ ticket phòng | ❌ | ✅ phân công, làm | ❌ | Phạm vi `dept` |
| `NEW_HIRE` | ✅ kết quả của mình | ❌ | ✅ xác nhận | ❌ | Phạm vi `own` |

## 16.2 Business Authorization Rules

- Chỉ người nhận đích danh chấp nhận/từ chối; chỉ trưởng bộ phận phòng nhận phân công (AC-UC-ONB-14).
- Chỉ người được giao hoặc trưởng bộ phận hoàn thành ticket (AC-UC-ONB-03).

---

# 17. Acceptance Criteria

## AC-001 — Chấp nhận ticket

**Given** ticket `PENDING` gửi Khoa **When** Khoa chấp nhận **Then** ticket `ACCEPTED`, chặng `ACCEPTED`, lịch sử ghi Khoa và thời điểm.

## AC-002 — Từ chối cần lý do

**Given** ticket `PENDING` **When** từ chối không lý do **Then** `400`; có lý do **Then** chặng `DECLINED`, HR nhận thông báo.

## AC-003 — Hoàn thành ticket cấp phát

**Given** ticket cấp phát 3 người, đủ 3 mã **When** hoàn thành **Then** `DONE`, 3 dòng Sổ cấp phát, kết quả IT done; thiếu 1 mã **Then** `422 ASSET_CODE_REQUIRED`.

## AC-004 — Sai người

**Given** người không được giao **When** hoàn thành ticket **Then** `403 ACCESS_DENIED`.

## AC-005 — Đánh done thay

**Given** HR **When** đánh done kết quả của IT **Then** ghi `onBehalf = true`, người, thời điểm.

---

# 18. Non-functional Expectations

- Hộp ticket ≤ 2 s P95 (NFR-PERF-02); badge thời gian theo đồng hồ máy chủ (NFR-TIME-01).
- Audit mọi chuyển trạng thái ticket, Sổ cấp phát (NFR-AUD-01, 02).

---

# 19. Dependencies

- FEAT-ONB-001 (process, chặng, kết quả).
- `HRM.TicketManagement` đầy đủ vòng đời; `IStepTicketCallback` ở Onboarding.
- Bảng lịch bận nhập trong HRM (Q-28).

---

# 20. Assumptions

- Mỗi phòng back-office có đúng một trưởng bộ phận trong HRM.
- Mã tài sản do kho cấp, HRM không kiểm tra với hệ thống kho (Q-09).

---

# 21. Business Constraints

- Sổ cấp phát là nguồn chính cho thu hồi ở V1 (Q-09, mặc định).

---

# 22. Terminology / Glossary

| Term | Meaning |
| --- | --- |
| Ticket thực hiện | Việc giao cho back-office để hoàn thành một chặng |
| Hạn chấp nhận | Thời điểm người nhận phải phản hồi |
| Sổ cấp phát | Danh sách tài sản, tài khoản đã cấp cho một người |

### Important Terminology Rules

- "Chấp nhận" là nhận việc; "Hoàn thành" là xong việc. Không dùng "duyệt" cho ticket thực hiện.

---

# 23. Partner / Stakeholder Notes

## 23.1 Confirmed

- Nhận/từ chối/phân công, kết quả cần đạt, hạn chấp nhận (yêu cầu 18/11/2026).

## 23.2 Pending Confirmation

- Q-18: danh sách phòng back-office mỗi công ty con.
- Q-28: nguồn lịch bận.

---

# 24. Open Questions

| ID | Question |
| --- | --- |
| FF-ONB-002-Q1 | Ticket bị từ chối có tự huỷ để HR tạo mới, hay HR chỉ định lại trên cùng ticket? Spec chọn tạo mới (lịch sử rõ). |
| FF-ONB-002-Q2 | Q-29: người mới có được đánh done kết quả của bên khác? Spec: không, chỉ xác nhận phần của mình. |

---

# 25. Traceability

| Item | Reference |
| --- | --- |
| User stories | US-ONB-02, 03, 21, 22, 23, 24, 25, 26 |
| Use cases | UC-ONB-03, 14, 15, 16 |
| Acceptance criteria | AC-UC-ONB-03, 14, 15, 16 |
| Business rules | BR-ONB-05, 10, 15, 17, 18 |
| Screens | P-ONB-03, D-ONB-03, M-ONB-04, P-ONB-09, 10 |
| API | `listAssigneeAvailability`, `assignStep`, `createStepTicket`, `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeTicket`, `createOutcome`, `completeOutcome`, `reopenOutcome`, `acknowledgeOutcome` |

---

# 26. Related Documents

[UML sequence 3, 4, 5](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.2](../architecture/c4/04-code.md) · [master-traceability](../traceability/master-traceability.md)

---

# 27. Change Log

| Version | Date | Author | Change |
| --- | --- | --- | --- |
| v1.0 | 2026-11-22 | Chủ dự án | Bản đầu cho Sprint 3 |

---

# 28. Approval

| Role | Name | Decision | Date |
| --- | --- | --- | --- |
| Business Owner | Phòng Nhân sự | Pending | |
| Developer | Chủ dự án | Draft | 2026-11-22 |
