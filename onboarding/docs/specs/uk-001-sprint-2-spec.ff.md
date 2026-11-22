# Functional Specification — Lập và phát hành process onboarding

> Tài liệu đặc tả chức năng cho feature **FEAT-ONB-001**, Sprint 2 (I2 Onboarding process).
>
> **Nguyên tắc:** mô tả feature phải hoạt động thế nào về mặt nghiệp vụ. Chi tiết HTTP ở [API spec](uk-001-sprint-2-spec.api.md), giao diện ở [Frontend spec](uk-001-sprint-2-spec.fe.md), dữ liệu ở [Entity spec](uk-001-sprint-2-spec.entity.md).

---

# 1. Document Information

| Field | Value |
| --- | --- |
| Feature ID | `FEAT-ONB-001` (= F-ONB-01, 02, 18, 20, 27, 29, 34 trong [02-features](../02-features.md)) |
| Feature Name | Lập và phát hành process onboarding |
| Document Version | `v1.0` |
| Status | `Draft` |
| Product / Project | HRM · Onboarding |
| Business Owner | Phòng Nhân sự (HR Onboarding) |
| Author | Chủ dự án (một người phát triển) |
| Reviewer | Phòng Nhân sự |
| Stakeholders | HR, HR Admin, back-office (IT, Hành chính, C&B, L&D), quản lý trực tiếp |
| Created Date | `2026-11-22` |
| Updated Date | `2026-11-22` |
| Related PRD | [onboarding-prd.md](../../onboarding-prd.md) |
| Related Frontend Spec | [uk-001-sprint-2-spec.fe.md](uk-001-sprint-2-spec.fe.md) |
| Related API Spec | [uk-001-sprint-2-spec.api.md](uk-001-sprint-2-spec.api.md) |
| Related Design / Figma | Prototype ver-2 `prototype/module/hr.html`; React `hrm-web/src/features/onboarding/pages/process-editor-page.tsx` |
| Related GitHub Issue | Chưa tạo |

---

# 2. Feature Overview

## 2.1 Feature Description

HR tạo một process onboarding cho một người hoặc một đợt nhiều người cùng ngày đi làm (D0). Chặng và kết quả cần đạt sinh từ mẫu có hiệu lực; HR chỉnh chặng (giờ, địa điểm, việc người mới làm), bật giá trị "khác nhau theo người", giao việc trong checklist chuẩn bị, rồi phát hành. Phát hành kiểm điều kiện, mở hồ sơ cho từng người, gửi ticket còn lại và tính hạn cho mọi việc.

## 2.2 Business Objective

Giảm việc lập kế hoạch lặp lại cho từng người mới (G8) và bảo đảm mọi bên nhận việc cùng lúc, có hạn rõ ràng (G1, G7).

## 2.3 User Objective

HR có một kế hoạch onboarding đầy đủ, đúng D0, được phát hành một lần cho cả đợt và biết ngay chặng nào thiếu thông tin.

## 2.4 Business Value

- Một đợt 10 người chỉ lập một lần thay vì mười lần.
- Hạn tính tự động theo ngày làm việc, đổi D0 không phải sửa tay.
- Không phát hành kế hoạch thiếu người, thiếu địa điểm, hoặc có chặng bị từ chối.

---

# 3. Scope

## 3.1 In Scope

- Tạo process một người hoặc nhiều người từ mẫu (US-ONB-01, 18).
- Thêm, sửa, xoá chặng; bật giá trị khác nhau theo người (US-ONB-20).
- Checklist chuẩn bị: thêm việc, giao người, đánh done, Không áp dụng có lý do (US-ONB-27).
- Đổi D0 và dời mọi hạn chưa xong (US-ONB-34).
- Phát hành có kiểm tra (US-ONB-29), mở hồ sơ từng người (US-ONB-02 phần mở hồ sơ).
- Trạng thái thời gian trên chặng, kết quả, việc chuẩn bị (US-ONB-41 phần hiển thị).

## 3.2 Out of Scope

- Chỉ định người theo lịch rảnh, tạo ticket tuỳ chỉnh, chấp nhận/từ chối ticket — [FEAT-ONB-002](uk-002-sprint-3-spec.ff.md).
- Nhập người mới từ eHiring, Excel, OCR (US-ONB-19, P2).
- Trợ lý AI kiểm tra xung đột (US-ONB-30, chờ Q-27) và agent checklist ([AI-ONB-001](aa-001-sprint-4-spec.agent.md)).
- Nhắc và leo thang tự động (US-ONB-15, Sprint 4).

---

# 4. Actors & Stakeholders

## 4.1 Actors

| Actor | Type | Responsibility |
| --- | --- | --- |
| HR Onboarding (`ONB_HR`) | User | Tạo, soạn, đổi D0, phát hành process |
| HR Admin (`ONB_HR_ADMIN`) | User | Xem process; sửa thông tin người mới |
| Người được giao việc chuẩn bị | User | Đánh done việc chuẩn bị của mình |
| HRM backend | System | Sinh chặng từ mẫu, tính hạn, kiểm tra phát hành, mở hồ sơ |
| Nền tảng ticket M3 | System | Nhận ticket của chặng khi phát hành |

## 4.2 Stakeholders

| Stakeholder | Organization / Team | Interest / Responsibility |
| --- | --- | --- |
| Trưởng phòng Nhân sự | HR | Kế hoạch đúng, đủ, đúng hạn |
| Back-office | IT, Hành chính, C&B, L&D | Nhận việc rõ ràng, đủ thời gian chuẩn bị |
| Quản lý trực tiếp | Phòng ban của người mới | Người mới sẵn sàng ngày đầu |

---

# 5. User Story

## US-ONB-18

**As a** HR
**I want to** tạo một process cho cả đợt người mới cùng D0
**So that** không phải làm lặp từng người

### Additional User Stories

- `US-ONB-01`: chặng và đầu việc sinh từ mẫu theo vị trí.
- `US-ONB-20`: chặng có giá trị khác nhau theo người (thiết bị, size, phòng ban).
- `US-ONB-27`: giao việc trong checklist chuẩn bị cho từng người.
- `US-ONB-29`: phát hành process có kiểm tra lỗi.
- `US-ONB-34`: đổi D0 và mọi hạn dời theo.
- `US-ONB-41`: mỗi chặng, việc hiện trạng thái thời gian.

---

# 6. Use Case

## UC-ONB-13 — Lập và phát hành process

### 6.1 Use Case Description

HR lập kế hoạch onboarding theo timeline cho một hoặc nhiều người mới và phát hành để các bên bắt đầu làm.

### 6.2 Primary Actor

HR Onboarding.

### 6.3 Supporting Actors / Systems

- Nền tảng ticket M3.
- Lịch làm việc công ty (`shared_work_calendar`).

### 6.4 Trigger

Có người mới nhận offer và có ngày đi làm.

### 6.5 Preconditions

- HR đăng nhập với vai trò `ONB_HR`.
- Có ít nhất một mẫu onboarding có hiệu lực.
- D0 sau hôm nay.

### 6.6 Postconditions

- Process ở `RUNNING`, có `publishedAt`.
- Mỗi người mới có đúng một hồ sơ `onb_case` ở `PREPARING`.
- Mọi chặng, kết quả, việc chuẩn bị có `dueAt`.
- Chặng có phụ trách nhưng chưa có ticket được gửi ticket kèm bảng giá trị theo người.

---

# 7. User Flow

## 7.1 Main User Flow

```mermaid
flowchart TD
    A[Danh sách process P-ONB-02] --> B[Chọn Một người / Nhiều người]
    B --> C[M-ONB-01: tên, D0]
    C --> D[Hệ thống sinh chặng từ mẫu]
    D --> E[P-ONB-03: thêm người mới, chỉnh chặng, checklist]
    E --> F{Bấm Phát hành}
    F -->|Có lỗi| G[Hộp thoại liệt kê lỗi, trỏ tới chặng]
    G --> E
    F -->|Hợp lệ| H[Process RUNNING, hồ sơ mở, ticket gửi]
```

## 7.2 Flow Description

| Step | Actor | Action / Event | System Response | Result |
| --- | --- | --- | --- | --- |
| 1 | HR | Chọn kiểu process, nhập tên và D0 | Kiểm D0 sau hôm nay; chọn mẫu có hiệu lực | Process `DRAFT` có chặng từ mẫu |
| 2 | HR | Thêm người mới (họ tên, chức danh, phòng ban, quản lý) | Lưu người, gán vào chặng "Hồ sơ người mới" | Người ở `ACTIVE` |
| 3 | HR | Sửa chặng, bật giá trị theo người | Tính lại `dueAt` của chặng | Chặng cập nhật |
| 4 | HR | Thêm, giao việc chuẩn bị | Tính `dueAt` theo offset | Việc có hạn, người giữ |
| 5 | HR | Bấm Phát hành | Kiểm BR-ONB-16, mở hồ sơ, gửi ticket | `RUNNING` hoặc danh sách lỗi |

---

# 8. Screen / UI Flow

## 8.1 Screen Flow

```text
[P-ONB-02 Danh sách process]
    |
    +--> [M-ONB-01 Tạo process] --> [P-ONB-03 Soạn process]
                                        |
                                        +--> [M-ONB-03 Lỗi phát hành]
                                        +--> [Xem như người mới (preview)]
```

## 8.2 Screen List

| Screen ID | Screen Name | Purpose | Entry From | Exit To |
| --- | --- | --- | --- | --- |
| `P-ONB-02` | Danh sách process | Xem, lọc, tạo process | Menu "Process onboarding" | `M-ONB-01`, `P-ONB-03` |
| `M-ONB-01` | Tạo process | Nhập tên, D0 | `P-ONB-02` | `P-ONB-03` |
| `P-ONB-03` | Soạn process | Người mới, chặng, checklist, phát hành | `P-ONB-02`, `M-ONB-01` | `M-ONB-03`, `P-ONB-02` |
| `M-ONB-03` | Lỗi phát hành | Liệt kê lỗi BR-ONB-16 | `P-ONB-03` | `P-ONB-03` (chặng lỗi) |

## 8.3 Screen / UI Reference

### P-ONB-03 — Soạn process

**Purpose** Lập đủ kế hoạch trước khi phát hành.

**Main UI** Header (tên, trạng thái, loại, D0, số ngày làm việc còn lại, Xem như người mới, Lưu nháp, Phát hành); Checklist chuẩn bị; Timeline các chặng (stepper theo nhóm Bước đầu / Trước ngày đầu / Ngày đầu / Tuần đầu); chi tiết chặng; Thư viện tài liệu.

**Business Meaning** Một màn là toàn bộ kế hoạch của đợt; mỗi chặng là một mốc có hạn và người chịu trách nhiệm.

**User Action** Sửa chặng, thêm người, giao việc, đổi D0, phát hành.

**System Behavior** Hạn và trạng thái thời gian do backend trả về; nút Phát hành chỉ có ở `DRAFT`, ở `RUNNING` là "Cập nhật".

**Design Reference** React `process-editor.tsx`; prototype `hr.html` ver-2.

---

# 9. Main Flow

## 9.1 Happy Path

1. HR mở P-ONB-02, chọn "Onboarding nhiều người", nhập "Đợt 01/12/2026 · Khối Công nghệ", D0 01/12/2026.
2. Hệ thống tạo process `DRAFT`, sinh 11 chặng và 9 việc chuẩn bị từ mẫu "Khối Công nghệ · Hà Nội" phiên bản hiệu lực.
3. HR thêm 3 người mới, bật "khác nhau theo người" cho chặng "Chuẩn bị thiết bị" và nhập cấu hình máy từng người.
4. HR kiểm mọi chặng có địa điểm, bấm Phát hành.
5. Process `RUNNING`; mỗi người có một hồ sơ; ticket thiết bị kèm bảng cấu hình gửi IT.

---

# 10. Alternative Flow

## AF-001 — Đổi D0 sau khi đã phát hành

**Condition** Người mới dời ngày đi làm.

**Flow**

1. HR đổi ngày ở header P-ONB-03.
2. Hệ thống dời mọi hạn chưa xong theo ngày làm việc; hạn đã xong giữ nguyên.
3. Ticket đang mở được dời hạn; các bên nhận thông báo.

**Expected Result** Timeline và trạng thái thời gian hiển thị theo D0 mới.

## AF-002 — Process một người

**Condition** HR chọn "Onboarding một người".

**Flow** Như happy path nhưng chỉ cho thêm một người; không có cột giá trị theo người.

**Expected Result** Process `SINGLE` `RUNNING` với một hồ sơ.

---

# 11. Exception Flow

## EF-001 — Phát hành khi chưa đủ điều kiện

**Condition** Không có người mới hợp lệ, chặng thiếu địa điểm, hoặc chặng đang bị từ chối.

**System Behavior** Không đổi trạng thái; trả danh sách lỗi theo BR-ONB-16, mỗi lỗi gắn chặng hoặc người.

**User Experience** Hộp thoại M-ONB-03 liệt kê lỗi; bấm một lỗi đưa tới chặng tương ứng.

**Recovery** Sửa rồi bấm Phát hành lại.

## EF-002 — Người mới đã có hồ sơ mở ở process khác

**Condition** Cùng người (theo email) đang có hồ sơ onboarding mở.

**System Behavior** Từ chối phát hành với `CASE_ALREADY_OPEN` (BR-ONB-01).

**User Experience** Thông báo tên người và process đang mở.

**Recovery** Gỡ người khỏi một trong hai process.

## EF-003 — Hai người cùng sửa

**Condition** Process đã bị người khác lưu sau khi HR mở.

**System Behavior** Từ chối lưu (lệch `version`).

**User Experience** Thông báo "Process vừa được cập nhật, tải lại để tiếp tục".

**Recovery** Tải lại, áp lại thay đổi.

---

# 12. Business Rules

## BR-ONB-01 — Một hồ sơ mở cho mỗi người mới

**Rule** Mỗi người mới có đúng một hồ sơ onboarding đang mở. **Condition** Khi phát hành. **Expected Behavior** Từ chối nếu đã có hồ sơ mở. **Priority** High

## BR-ONB-02 — Mẫu theo ngày hiệu lực

**Rule** Chặng sinh từ mẫu có hiệu lực tại ngày tạo process; đổi mẫu không ảnh hưởng process đang chạy. **Priority** High

## BR-ONB-03 — Hạn theo ngày làm việc so với D0

**Rule** Hạn tính theo ngày làm việc so với D0; đổi D0 thì hạn chưa xong dời theo. **Priority** High

## BR-ONB-04 — Không áp dụng phải có lý do

**Rule** Việc chuẩn bị bắt buộc chỉ chuyển "Không áp dụng" khi có lý do. **Priority** Medium

## BR-ONB-16 — Điều kiện phát hành

**Rule** Có ít nhất một người mới đủ họ tên, chức danh, phòng ban; mọi chặng có địa điểm; không chặng nào đang bị từ chối. **Priority** High

## BR-ONB-18 — Bảng giá trị theo người đi kèm ticket

**Rule** Ticket của chặng có "khác nhau theo người" luôn kèm bảng giá trị theo người. **Priority** High

## BR-ONB-20 — Trạng thái thời gian do hệ thống tính

**Rule** Chặng, kết quả, việc chuẩn bị có `dueAt` và trạng thái Đúng hạn / Sắp đến hạn / Quá hạn / Xong đúng hạn / Xong trễ do backend tính. **Priority** High

---

# 13. State / Status

## 13.1 State List

| State | Meaning | Entry Condition | Exit Condition |
| --- | --- | --- | --- |
| `DRAFT` | Nháp, chỉ HR thấy | Tạo process | Phát hành thành công |
| `RUNNING` | Đang chạy, các bên làm việc | Phát hành | Mọi hồ sơ đóng hoặc huỷ |
| `DONE` | Hoàn tất | Mọi hồ sơ `CLOSED` / `CANCELLED` | — |

## 13.2 State Transition

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> RUNNING: publishProcess (BR-ONB-16 đạt)
    RUNNING --> RUNNING: changeProcessStartDate, sửa chặng
    RUNNING --> DONE: mọi hồ sơ đóng
    DONE --> [*]
```

---

# 14. Data Requirements

## 14.1 Required Data

| Data | Type | Required | Description | Source |
| --- | --- | ---: | --- | --- |
| Tên process | `string` | Yes | Tối đa 200 ký tự | HR |
| Loại | `enum` | Yes | `SINGLE`, `BATCH` | HR |
| D0 | `date` | Yes | Sau hôm nay | HR |
| Người mới: họ tên, email, chức danh, phòng ban, quản lý | `string`, `id` | Yes (khi phát hành) | Thông tin tối thiểu BR-ONB-16 | HR |
| Chặng: tiêu đề, ngày (offset), giờ, địa điểm, việc người mới làm | mixed | Yes (địa điểm khi phát hành) | Một mốc trong timeline | Mẫu / HR |

## 14.2 Data Dependency

| Data / Entity | Why Needed | Read / Write | Owner |
| --- | --- | --- | --- |
| `onb_template` | Sinh chặng | Read | Onboarding |
| `shared_work_calendar` | Tính hạn ngày làm việc | Read | HRM |
| `onb_process`, `onb_step`, `onb_outcome`, `onb_prep_task` | Kế hoạch | Write | Onboarding |
| `onb_case` | Hồ sơ từng người | Write | Onboarding |
| `tkt_ticket` | Ticket còn lại khi phát hành | Write (qua M3) | Ticket M3 |

---

# 15. Business Error & Edge Cases

| Case ID | Scenario | Expected Business Behavior | User Outcome |
| --- | --- | --- | --- |
| `EDGE-001` | D0 rơi vào ngày nghỉ | Cho phép nhưng cảnh báo; hạn D-x vẫn tính theo ngày làm việc | Thấy cảnh báo cạnh D0 |
| `EDGE-002` | Mẫu đổi phiên bản sau khi tạo process | Process giữ chặng đã sinh | Không thay đổi |
| `EDGE-003` | Xoá chặng đã có ticket | Không cho xoá ở `RUNNING`; chỉ xoá mềm ở `DRAFT` | Thông báo phải huỷ ticket trước |
| `EDGE-004` | D0 mới làm hạn của việc đã quá hạn thành còn hạn | Tính lại theo D0 mới, trạng thái thời gian đổi theo | Badge cập nhật |
| `EDGE-005` | Đợt 0 người mới | Không phát hành được | Lỗi BR-ONB-16 |

---

# 16. Permissions & Access

## 16.1 Access Matrix

| Role / Actor | View | Create | Update | Delete | Notes |
| --- | ---: | ---: | ---: | ---: | --- |
| `ONB_HR` | ✅ | ✅ | ✅ | ✅ (chặng ở DRAFT) | Phát hành, đổi D0 |
| `ONB_HR_ADMIN` | ✅ | ❌ | Chỉ thông tin người mới | ❌ | |
| `SUPPORT_STAFF`, `LINE_MANAGER`, `NEW_HIRE` | ❌ màn soạn | ❌ | Việc chuẩn bị được giao | ❌ | Qua `updatePrepTask` |

## 16.2 Business Authorization Rules

- Chỉ `ONB_HR` gọi `createProcess`, `updateProcess`, `createStep`, `updateStep`, `setStepVariants`, `createPrepTask`, `publishProcess`, `changeProcessStartDate` (AC-UC-ONB-13).
- Người được giao việc chuẩn bị chỉ đổi trạng thái việc của mình.

---

# 17. Acceptance Criteria

## AC-001 — Phát hành thành công

**Given** process `DRAFT` có 3 người đủ họ tên, chức danh, phòng ban và mọi chặng có địa điểm
**When** HR phát hành
**Then** process `RUNNING`, có 3 hồ sơ `PREPARING`, chặng có phụ trách chưa có ticket được gửi ticket kèm bảng theo người, mọi việc có `dueAt`.

## AC-002 — Phát hành bị chặn

**Given** một chặng thiếu địa điểm và một chặng đang bị từ chối
**When** HR phát hành
**Then** trả `422 PUBLISH_VALIDATION_FAILED` với 2 vi phạm BR-ONB-16; process vẫn `DRAFT`.

## AC-003 — Đổi D0

**Given** process `RUNNING`, D0 01/12/2026, một kết quả đã xong
**When** HR đổi D0 sang 08/12/2026
**Then** mọi hạn chưa xong dời 5 ngày làm việc; kết quả đã xong giữ `completedAt`; ticket mở được dời hạn.

## AC-004 — Không áp dụng cần lý do

**Given** việc chuẩn bị bắt buộc
**When** chuyển "Không áp dụng" không có lý do
**Then** trả `400 VALIDATION_FAILED`.

## AC-005 — Phân quyền

**Given** người dùng `ONB_HR_ADMIN`
**When** gọi `publishProcess`
**Then** trả `403 ACCESS_DENIED`.

---

# 18. Non-functional Expectations

- Phát hành process 10 người, 12 chặng ≤ 5 s (NFR-PERF-03).
- Danh sách process ≤ 2 s P95 với 500 process (NFR-PERF-02).
- `timeStatus` theo đồng hồ máy chủ, sai lệch ≤ 1 phút (NFR-TIME-01).
- Mọi thay đổi ghi audit (NFR-AUD-01).

---

# 19. Dependencies

- Sprint 1 Foundation: auth, pipeline, `HrmDbContext`, `DueDateCalculator`, `TimeStatusCalculator`.
- `HRM.TicketManagement` tối thiểu có `ITicketGateway.CreateForStepAsync` (ticket ở trạng thái `SENT`/`PENDING`); vòng đời ticket đầy đủ ở Sprint 3.
- Dữ liệu mẫu onboarding seed theo [checklist catalog](../../02-checklist-catalog.md).

---

# 20. Assumptions

- Lịch làm việc năm hiện tại đã nhập.
- Người mới nhập tay ở Sprint 2 (nhập từ nguồn là P2).
- Giờ hạn mặc định cho chặng chỉ có hạn là 17:30 (cấu hình).

---

# 21. Business Constraints

- Hạn theo ngày làm việc, không theo ngày lịch (BR-ONB-03).
- Hợp đồng phải ký trước khi làm việc (BR-ONB-08) — chặng "Ký hợp đồng" bắt buộc có trong mẫu.

---

# 22. Terminology / Glossary

| Term | Meaning |
| --- | --- |
| Process | Kế hoạch onboarding cho một người hoặc một đợt cùng D0 |
| Chặng | Một mốc trong timeline có hạn, địa điểm, phụ trách |
| D0 | Ngày đi làm đầu tiên |
| Kết quả cần đạt | Đầu ra kiểm tra được của một chặng, giao cho một bên |
| Hồ sơ | Bản theo dõi onboarding của một người (`onb_case`) |

### Important Terminology Rules

- Dùng "process" cho kế hoạch, "hồ sơ" cho từng người; không dùng lẫn.
- "Phát hành" là chuyển `DRAFT` → `RUNNING`; "Cập nhật" là lưu khi đã chạy.

---

# 23. Partner / Stakeholder Notes

## 23.1 Confirmed

- Một process cho nhiều người cùng D0 (yêu cầu 18/11/2026).
- Hạn và quá hạn do hệ thống kiểm tra (ADR-006).

## 23.2 Pending Confirmation

- Các mốc D-7, D-5, D-2 trong mẫu có đúng thực tế (Q-03).
- Ngưỡng "Sắp đến hạn" (đang dùng 1 ngày làm việc hoặc 2 giờ).

---

# 24. Open Questions

| ID | Question | Owner |
| --- | --- | --- |
| FF-ONB-001-Q1 | D0 rơi ngày nghỉ: chặn hay chỉ cảnh báo? Đang chọn cảnh báo. | HR |
| FF-ONB-001-Q2 | Q-03 — số ngày chuẩn bị tối thiểu để cảnh báo khi tạo process | HR, back-office |

---

# 25. Traceability

| Item | Reference |
| --- | --- |
| User stories | US-ONB-01, 18, 20, 27, 29, 34, 41 |
| Use case | UC-ONB-13, 11 (đổi D0), 02 (mở hồ sơ) |
| Acceptance criteria | AC-UC-ONB-13, 11, 01 |
| Business rules | BR-ONB-01, 02, 03, 04, 16, 18, 20 |
| Screens | P-ONB-02, 03, M-ONB-01, 03 |
| API | `listTemplates`, `createProcess`, `getProcess`, `updateProcess`, `addProcessPeople`, `updateProcessPerson`, `createStep`, `updateStep`, `deleteStep`, `setStepVariants`, `createPrepTask`, `updatePrepTask`, `changeProcessStartDate`, `publishProcess` |
| Matrix | [master-traceability](../traceability/master-traceability.md) |

---

# 26. Related Documents

- [03-use-cases](../03-use-cases.md) · [06-acceptance-criteria](../06-acceptance-criteria.md) · [business-rules](../requirements/business-rules.md)
- [UML sequence 1, 2](../architecture/uml/02-sequence-diagrams.md) · [C4 L4.1](../architecture/c4/04-code.md)

---

# 27. Change Log

| Version | Date | Author | Change |
| --- | --- | --- | --- |
| v1.0 | 2026-11-22 | Chủ dự án | Bản đầu cho Sprint 2 |

---

# 28. Approval

| Role | Name | Decision | Date |
| --- | --- | --- | --- |
| Business Owner | Phòng Nhân sự | Pending | |
| Developer | Chủ dự án | Draft | 2026-11-22 |
