# Functional Specification — Hồ sơ offboarding theo LWD

> Feature **FEAT-OFB-001**, Sprint 5. API: [changeLastWorkingDay](uk-001-sprint-5-spec.api.md) · Entity: [ENT-OFB-001](uk-001-sprint-5-spec.entity.md) · FE: [P-OFB-02](uk-001-sprint-5-spec.fe.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-OFB-001` (= F-OFB-02, 11, 13, 19 trong [02-features](../02-features.md)) |
| Feature Name | Tạo, phát hành hồ sơ offboarding; đổi LWD; hạn thanh toán |
| Document Version | `v1.0` |
| Status | `Draft` |
| Business Owner | Phòng Nhân sự |
| Author | Chủ dự án |
| Reviewer | HR, IT, Kế toán, Pháp chế (Q-14) |
| Created / Updated | `2026-11-22` |
| Related PRD | [01-requirements.md](../../01-requirements.md) |
| Related Design | Prototype ver-2 `offboarding.html`; React `case-editor-page.tsx` |

---

# 2. Feature Overview

## 2.1 Feature Description

HR tạo hồ sơ cho một người hoặc một đợt cùng LWD; chặng sinh theo lý do nghỉ từ mẫu; danh sách thu hồi lấy từ Sổ cấp phát. HR chỉ định phụ trách, phát hành. Khi LWD đổi, mọi hạn chưa xong, giờ khoá tài khoản và hạn thanh toán (LWD + 14 ngày làm việc) tính lại.

## 2.2 Business Objective

Không lập tay, không sót tài sản/quyền, không trễ hạn thanh toán luật định (G2, G3, G5).

## 2.3 User Objective

HR thấy toàn bộ việc trước/sau LWD trên một màn, kèm trạng thái thời gian.

## 2.4 Business Value

Giảm rủi ro an toàn thông tin (quyền còn mở sau LWD) và rủi ro pháp lý (BR-OFB-10).

---

# 3. Scope

## 3.1 In Scope

- Tạo hồ sơ SINGLE/BATCH từ đơn đã duyệt hoặc nhập tay (US-OFB-14).
- Danh sách thu hồi từ Sổ cấp phát (US-OFB-03); ticket khoá tài khoản theo LWD (US-OFB-06).
- Chỉ định, ticket theo mẫu, kết quả cần đạt (US-OFB-15, 16) — dùng chung engine và M3.
- Trạng thái thời gian (US-OFB-21), đổi LWD (US-OFB-22), hạn thanh toán (US-OFB-10).
- Ghi nhận tài sản trả lại (US-OFB-25).

## 3.2 Out of Scope

- Đơn nghỉ việc và duyệt (Sprint 8), quyết toán (Sprint 8), giấy tờ (Sprint 8), exit interview (Sprint 8+).
- Bàn giao (FEAT-OFB-002, Sprint 6), đóng hồ sơ (Sprint 6).

---

# 4. Actors & Stakeholders

| Actor | Responsibility |
| --- | --- |
| HR (`OFB_HR`) | Tạo, phát hành, đổi LWD |
| IT, Hành chính (`SUPPORT_STAFF`, `SUPPORT_LEAD`) | Nhận ticket thu hồi, khoá tài khoản |
| Kế toán | Theo dõi hạn thanh toán |
| Quản lý trực tiếp | Nhận thông báo LWD |
| Hệ thống | Tính LWD sớm nhất, hạn, trạng thái thời gian |

---

# 5. User Story

## US-OFB-22

**As a** HR **I want to** đổi LWD và mọi hạn, giờ khoá, hạn thanh toán tính lại **So that** không sửa tay.

### Additional User Stories

US-OFB-03, 06, 10, 14, 15, 16, 21, 25.

---

# 6. Use Case

## UC-OFB-10 / UC-OFB-15 — Tạo hồ sơ, đổi LWD

### 6.1 Description

HR tạo và phát hành hồ sơ; khi người nghỉ và công ty thoả thuận ngày khác, HR đổi LWD.

### 6.4 Trigger

Đơn nghỉ được duyệt; hoặc HR cần đổi ngày.

### 6.5 Preconditions

Người nghỉ có hợp đồng trong HRM (để tính LWD sớm nhất).

### 6.6 Postconditions

Hồ sơ `RUNNING`; ticket back-office đã gửi; hạn đúng theo LWD.

---

# 7. User Flow

```mermaid
flowchart TD
    A[HR: Tạo hồ sơ] --> B[Chọn người nghỉ, lý do, LWD]
    B --> C{LWD >= LWD sớm nhất?}
    C -->|Không, chưa thoả thuận| C1[Cảnh báo, chọn ngày khác hoặc đánh dấu thoả thuận]
    C -->|Có| D[Sinh chặng theo lý do + danh sách thu hồi]
    D --> E[Chỉ định phụ trách, phát hành]
    E --> F[RUNNING: ticket gửi, hạn thanh toán = LWD + 14 ngày làm việc]
    F --> G{Đổi LWD?}
    G -->|Có| H[Tính lại hạn, giờ khoá, hạn thanh toán; báo người phụ trách bận]
    H --> F
```

---

# 8. Screen / UI Flow

| Screen ID | Name | Purpose |
|---|---|---|
| `P-OFB-01` | Danh sách hồ sơ | Lọc theo trạng thái, LWD, hạn thanh toán |
| `M-OFB-01` | Tạo hồ sơ | Loại, lý do, LWD, người nghỉ |
| `P-OFB-02` | Soạn hồ sơ | Header LWD + hạn thanh toán; chặng; thu hồi; phụ trách |
| `M-OFB-02` | Đổi LWD | Ngày mới, thoả thuận sớm hơn, xem trước ảnh hưởng |
| `M-OFB-03` | Lỗi phát hành | `violations[]` |

---

# 9. Main Flow

1. HR tạo hồ sơ SINGLE, lý do RESIGNATION, LWD 31/12, chọn Nguyễn Văn A (HĐ không xác định thời hạn, nộp đơn 10/11 → LWD sớm nhất 25/12).
2. Hệ thống sinh chặng từ mẫu "Nghỉ việc", lấy 2 tài sản + 3 tài khoản từ Sổ cấp phát.
3. HR chỉ định IT, Hành chính; phát hành. Hạn thanh toán 20/01 hiển thị ở header.
4. A xin nghỉ sớm 27/12 (≥ 25/12) → HR đổi LWD; mọi hạn dời; ticket khoá tài khoản dời giờ thực hiện; IT nhận thông báo.

---

# 10. Alternative Flow

## AF-001 — LWD sớm hơn thời hạn báo trước có thoả thuận

HR đánh dấu `agreedEarlier`, hệ thống ghi người và thời điểm; không chặn.

## AF-002 — Thử việc

`contractType = PROBATION`: LWD sớm nhất = ngày nộp (BR-OFB-02).

---

# 11. Exception Flow

| ID | Condition | Behavior |
|---|---|---|
| EF-001 | LWD < LWD sớm nhất, không thoả thuận | `422 NOTICE_PERIOD_NOT_MET` |
| EF-002 | LWD trong quá khứ | `400 VALIDATION_FAILED` |
| EF-003 | Hồ sơ đã đóng/huỷ | `409 BUSINESS_CONFLICT` |
| EF-004 | Người nghỉ đã có hồ sơ mở | `409 CASE_ALREADY_OPEN` |
| EF-005 | Người phụ trách bận ở lịch mới | Thành công, trả `busyAssignees[]` để HR xử lý |

---

# 12. Business Rules

BR-OFB-01, 02 (LWD sớm nhất) · BR-OFB-05 (thu hồi từ Sổ cấp phát) · BR-OFB-06 (khoá quyền chậm nhất cuối ngày LWD) · BR-OFB-10 (thanh toán 14 ngày làm việc, cảnh báo còn 3 ngày) · BR-OFB-17 (trạng thái thời gian do hệ thống tính) · BR-OFB-19 (điều kiện phát hành) — [business-rules](../requirements/business-rules.md).

---

# 13. State / Status

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> RUNNING: publishOffboarding
    DRAFT --> CANCELLED
    RUNNING --> AWAITING_SETTLEMENT: qua LWD, việc trước LWD xong
    RUNNING --> CANCELLED: rút đơn
    AWAITING_SETTLEMENT --> CLOSED: đủ điều kiện (BR-OFB-15)
    AWAITING_SETTLEMENT --> CLOSED_WITH_OUTSTANDING: đóng có tồn đọng
```

Đổi LWD được ở `DRAFT`, `RUNNING`; không được ở `AWAITING_SETTLEMENT` trở đi (FF-OFB-001-Q1).

---

# 14. Data Requirements

| Data | Required | Source |
|---|---|---|
| Lý do nghỉ (`reasonCode`) | Yes | HR |
| LWD | Yes | Đơn đã duyệt / HR |
| Loại hợp đồng, ngày nộp | Yes | Hồ sơ nhân sự |
| Sổ cấp phát | Yes | Onboarding / kê khai |

---

# 15. Business Error & Edge Cases

| Case | Behavior |
|---|---|
| Đợt BATCH có người LWD sớm nhất khác nhau | Kiểm từng người; `violations[]` nêu người vi phạm |
| LWD rơi vào ngày nghỉ | Cho phép; hạn thanh toán đếm từ LWD theo lịch làm việc |
| Dời LWD qua ngày giờ khoá đã thực hiện | Ticket khoá đã DONE giữ nguyên; HR được cảnh báo |
| Nghỉ ngay (ABANDONMENT, COMPANY_TERMINATION) | Giờ khoá = ngay khi phát hành (BR-OFB-06) |

---

# 16. Permissions & Access

| Role | View | Create | Update |
|---|---|---|---|
| `OFB_HR` | ✅ | ✅ | ✅ |
| `LINE_MANAGER` | Theo dõi (tracker) | ❌ | ❌ |
| `LEAVER` | Cổng của mình | ❌ | ❌ |

---

# 17. Acceptance Criteria

- **AC-001** (AC-UC-OFB-15) Đổi LWD hợp lệ → hạn chặng chưa xong, giờ khoá, hạn thanh toán tính lại; phản hồi có `busyAssignees`.
- **AC-002** LWD sớm hơn LWD sớm nhất, không thoả thuận → `422 NOTICE_PERIOD_NOT_MET`.
- **AC-003** Hồ sơ đóng → `409`.
- **AC-004** (AC-UC-OFB-14) Header hiện hạn thanh toán; còn ≤ 3 ngày làm việc → "Sắp đến hạn".
- **AC-005** (AC-UC-OFB-02) Phát hành → danh sách thu hồi khớp Sổ cấp phát của người nghỉ.

---

# 18. Non-functional Expectations

NFR-TIME-01 (đồng hồ máy chủ, lịch làm việc), NFR-AUD-01 (audit đổi LWD: giá trị cũ, mới, người, lý do).

---

# 19. Dependencies

Engine process dùng chung (Onboarding S2), Ticket M3 (S3), Sổ cấp phát, `IBusinessCalendar`.

---

# 20. Assumptions

Lịch nghỉ lễ được nhập trước trong HRM; giờ khoá mặc định 18:00 ngày LWD (cấu hình).

---

# 21. Business Constraints

Căn cứ BLLĐ 2019 Đ.35, 48 cần Pháp chế xác nhận (Q-14).

---

# 22. Glossary

| Term | Meaning |
|---|---|
| LWD | Ngày làm việc cuối cùng |
| LWD sớm nhất | Ngày nộp + thời hạn báo trước theo loại hợp đồng |
| Hạn thanh toán | LWD + 14 ngày làm việc |

---

# 23. Partner Notes

Confirmed: hồ sơ theo LWD, giao back-office như onboarding (D-OFB-02). Pending: D-OFB-08 ngưỡng "Sắp đến hạn".

---

# 24. Open Questions

| ID | Question |
|---|---|
| FF-OFB-001-Q1 | Cho đổi LWD sau khi đã qua LWD (AWAITING_SETTLEMENT)? Spec: không. |
| FF-OFB-001-Q2 | Đổi LWD có cần lý do bắt buộc? Spec: tuỳ chọn, ghi audit. |

---

# 25. Traceability

| Item | Reference |
|---|---|
| US | US-OFB-03, 06, 10, 14, 15, 16, 21, 22, 25 |
| UC / AC | UC-OFB-02, 04, 05, 10, 11, 12, 14, 15 |
| API | `createOffboarding`, `getOffboarding`, `changeLastWorkingDay`, `publishOffboarding`, `addLeavers`, `listReturnItems`, `recordAssetReturn`, `listAccessRevocations` |

---

# 26. Related Documents

[UML sequence](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md) · [master-traceability](../traceability/master-traceability.md)

---

# 27. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |

---

# 28. Approval

| Role | Decision | Date |
|---|---|---|
| Business Owner | Pending | |
| Developer | Draft | 2026-11-22 |
