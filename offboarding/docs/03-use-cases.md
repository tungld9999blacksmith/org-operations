# Actors, roles, use cases

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY

Product name: **HRM · Offboarding**.

## Actors / roles

| Role | Display name in UI | Ghi chú |
|---|---|---|
| `OFB_HR` | HR / HRBP | Lập, phát hành, điều phối, exit interview, giấy tờ, đóng hồ sơ |
| `LEAVER` | Người nghỉ | Chỉ dữ liệu của mình; tài khoản bị khoá cuối ngày LWD, sau đó xem qua email / tài khoản tạm (OPEN) |
| `LINE_MANAGER` | Quản lý trực tiếp | Duyệt đơn bước 1, chỉ định người nhận, xác nhận bàn giao hoàn tất |
| `APPROVER` | Trưởng phòng / Giám đốc | Duyệt đơn theo cấp |
| `HANDOVER_RECEIVER` | Người nhận bàn giao | Chỉ phần bàn giao được giao cho mình |
| `CB_STAFF` | C&B | Công, phép, BHXH, đầu vào quyết toán, quyết định chấm dứt |
| `SUPPORT_STAFF` | IT · Hành chính · An ninh · Kế toán · L&D | Ticket thu hồi, khoá tài khoản, clearance |
| `SUPPORT_LEAD` | Trưởng bộ phận | Phân công ticket gửi phòng |
| AI-Agent | "Gợi ý của AI" | Không phải vai trò; chạy với quyền người đang dùng |

## Role × feature matrix

| Feature / action | HR | Người nghỉ | Quản lý | Approver | Người nhận | C&B | Support | Support lead |
|---|---|---|---|---|---|---|---|---|
| Gửi, rút đơn | create on behalf | own | ✗ (OPEN D-OFB-01) | ✗ | ✗ | ✗ | ✗ | ✗ |
| Duyệt đơn | step | ✗ | step | step | ✗ | ✗ | ✗ | ✗ |
| Lập, phát hành, đổi LWD hồ sơ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Chỉ định, tạo ticket | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Chấp nhận / từ chối / phân công ticket | ✗ | ✗ | own | ✗ | ✗ | own | own | own dept |
| Lập danh mục bàn giao | view | own | on behalf | ✗ | ✗ | ✗ | ✗ | ✗ |
| Xác nhận hạng mục bàn giao | view | ✗ | ✗ | ✗ | own items | ✗ | ✗ | ✗ |
| Xác nhận bàn giao hoàn tất | view | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Ghi tình trạng tài sản trả | view | own (OPEN D-OFB-06) | ✗ | ✗ | ✗ | ✗ | assigned | own dept |
| Clearance | view | view own | ✗ | ✗ | ✗ | ✓ | assigned | own dept |
| Đầu vào quyết toán | view | own (sau khi chốt) | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Lý do nghỉ, exit interview | ✓ | own | lý do trên đơn | ✗ | ✗ | ✗ | ✗ | ✗ |
| Tiến độ chung: xem | ✓ | own (không thấy kênh nội bộ) | ✓ | ✗ | phần bàn giao | ✓ | ✓ | ✓ |
| Đóng hồ sơ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |

Quản lý **không** xem nội dung exit interview của nhân viên mình (BR-OFB-16). Người không có quyền không thấy công nợ, quyết toán, exit interview trên màn tiến độ chung.

## Use Case Diagram

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR / HRBP"])
        lv(["Người nghỉ"])
        mg(["Quản lý / Approver"])
        rc(["Người nhận bàn giao"])
        bo(["C&B · IT · Hành chính · Kế toán · L&D"])
    end
    subgraph system["HRM · Offboarding — System Boundary"]
        direction LR
        hrC["<b>HR</b><br/><br/>UC-OFB-10 Lập, phát hành hồ sơ · UC-OFB-11 Chỉ định, ticket<br/>UC-OFB-14 Theo dõi quá hạn · UC-OFB-15 Đổi LWD<br/>UC-OFB-07 Giấy tờ · UC-OFB-08 Exit interview · UC-OFB-09 Đóng"]
        lvC["<b>Người nghỉ</b><br/><br/>UC-OFB-01 Gửi, rút đơn · UC-OFB-03 Lập bàn giao<br/>UC-OFB-04 Trả tài sản · UC-OFB-13 Tiến độ"]
        mgC["<b>Quản lý / Approver</b><br/><br/>UC-OFB-01 Duyệt · UC-OFB-03 Chỉ định người nhận,<br/>xác nhận hoàn tất · UC-OFB-13"]
        rcC["<b>Người nhận</b><br/><br/>UC-OFB-03 Xác nhận / hỏi lại / trả lại"]
        boC["<b>Back-office</b><br/><br/>UC-OFB-04 Thu tài sản · UC-OFB-05 Khoá tài khoản<br/>UC-OFB-06 Clearance · UC-OFB-07 Quyết toán · UC-OFB-12"]
    end
    hr --> hrC
    lv --> lvC
    mg --> mgC
    rc --> rcC
    bo --> boC
    classDef actor fill:#666,color:#fff,stroke:#333
    class hr,lv,mg,rc,bo actor
```

### Shared rules and constraints

```mermaid
flowchart LR
    auth["Authenticate Session"]:::shared
    authorize["Check Role + Data Scope"]:::shared
    own["Verify Leaver / Receiver / Ticket Ownership"]:::rule
    priv["Hide debts, settlement, exit interview<br/>from roles without permission"]:::rule
    validate["Validate Input"]:::shared
    time["Compute Due from LWD + Time Status"]:::rule
    audit["Write Audit Log"]:::shared

    write["Write use cases"] --> auth
    write --> authorize
    write --> validate
    write --> time
    write --> audit
    restricted["UC-OFB-03, 04, 06, 12"] --> own
    read["UC-OFB-13 Tiến độ chung"] --> priv

    classDef shared fill:#1168bd,color:#fff,stroke:#0b4884
    classDef rule fill:#e8f1fc,color:#123,stroke:#3a7bd5
```

Mọi thao tác ghi đều xác thực, kiểm tra vai trò và phạm vi, validate, ghi audit (BR-COM-03). Hạn tính từ LWD theo ngày làm việc; trạng thái thời gian do backend tính (BR-OFB-17). Thông tin công nợ, quyết toán, exit interview chỉ trả cho vai trò có quyền.

## Use cases

### UC-OFB-01 Gửi và duyệt đơn nghỉ việc

- **Actor:** Người nghỉ; Quản lý, Approver, HR
- **Preconditions:** người nghỉ có hợp đồng đang hiệu lực
- **Main flow:** chọn lý do, ngày mong muốn → hệ thống hiện LWD sớm nhất theo loại hợp đồng → gửi → Quản lý → Trưởng phòng → HR chốt LWD
- **Alternative:** ngày sớm hơn thời hạn báo trước → ghi "cần thoả thuận" · thử việc → không cần báo trước (BR-OFB-02) · rút đơn trước LWD → cần công ty đồng ý, huỷ hồ sơ (BR-OFB-04)
- **AI:** tóm tắt cho người duyệt: việc đang giữ, tài sản, cam kết
- **Permission:** `offboarding.resignation.submit` (own) · `offboarding.resignation.decide` (step)
- **Result:** đơn được duyệt, LWD chốt; sinh yêu cầu tạo hồ sơ cho HR

#### Đề xuất nghỉ do quản lý tạo

**Status:** OPEN (D-OFB-01)

Đề xuất: ngoài đơn của nhân viên, quản lý được tạo ticket đề xuất nghỉ (không đạt thử việc, tự ý bỏ việc). Cần chốt người nghỉ thấy đề xuất từ lúc nào.

### UC-OFB-02 Khởi tạo hồ sơ offboarding

- **Actor:** HR
- **Main flow:** thực hiện trong UC-OFB-10: đơn đã duyệt hoặc HR tạo → chọn mẫu theo lý do → nạp Sổ cấp phát thành hạng mục thu hồi (BR-OFB-05)
- **Alternative:** Sổ cấp phát trống → HR và quản lý kê khai bổ sung (ghi người thêm)
- **AI:** gợi ý hạng mục có thể bị sót theo vị trí
- **Permission:** `offboarding.case.write`
- **Result:** hồ sơ Nháp có danh sách thu hồi đủ

### UC-OFB-03 Bàn giao công việc

- **Actor:** Người nghỉ, Người nhận, Quản lý
- **Main flow:** quản lý chỉ định người nhận → người nghỉ lập danh mục, gửi → người nhận xác nhận / hỏi lại / trả lại từng hạng mục → buổi chuyển giao → quản lý xác nhận hoàn tất
- **Alternative:** chưa có người nhận → quản lý tạm nhận · người nghỉ không hợp tác → quản lý lập thay
- **AI:** soạn nháp danh mục; tóm tắt; gợi ý câu hỏi cho người nhận
- **Permission:** `offboarding.handover.write` (own) · `offboarding.handover.respond` (own items) · `offboarding.handover.complete` (manager)
- **Result:** bàn giao hoàn tất, có xác nhận của quản lý

#### Bảo mật nội dung bàn giao

**Status:** OPEN (D-OFB-04)

Đề xuất: HRM chỉ lưu mã hạng mục và kết quả xác nhận; nội dung, link dự án nằm ở hệ thống dự án; người nhận tự xác minh. Ảnh hưởng: bỏ gợi ý từ Jira/Teams/Outlook, bỏ link trong hạng mục.

### UC-OFB-04 Hoàn trả tài sản

- **Actor:** Người nghỉ, IT, Hành chính, An ninh
- **Main flow:** ticket theo từng tài sản → bên nhận kiểm tra, ghi tình trạng → cập nhật Sổ cấp phát
- **Alternative:** thiếu, hỏng → ghi nhận, chuyển Kế toán; hệ thống không tự tính bồi thường (BR-OFB-14)
- **Permission:** `offboarding.return.record` (assigned)
- **Result:** hạng mục Sổ cấp phát có ngày trả và tình trạng

**Status bằng chứng hai bên:** OPEN (D-OFB-06).

### UC-OFB-05 Thu hồi quyền truy cập

- **Actor:** IT, An ninh
- **Main flow:** hệ thống tạo ticket có giờ thực hiện cuối ngày LWD → IT khoá → xác nhận
- **Alternative:** nghỉ ngay → thu hồi tức thì · giữ email chuyển tiếp → quản lý đề nghị, có thời hạn, ghi log (BR-OFB-07) · sau LWD còn tài khoản mở → cảnh báo HR và trưởng bộ phận IT (BR-OFB-06)
- **AI:** chỉ ra quyền chưa nằm trong Sổ cấp phát nhưng có dấu vết trong ticket cũ
- **Permission:** `offboarding.access.complete` (assigned)
- **Result:** mọi tài khoản khoá; chuyển tiếp (nếu có) có ngày hết hạn

### UC-OFB-06 Clearance

- **Actor:** Kế toán, L&D, Hành chính, IT
- **Main flow:** mỗi bộ phận nhận yêu cầu → xác nhận "không tồn" hoặc ghi khoản tồn kèm căn cứ
- **Alternative:** quá hạn không trả lời → leo thang; **không** tự coi là "không tồn" (BR-OFB-08)
- **Permission:** `offboarding.clearance.submit` (assigned dept)
- **Result:** khoản tồn vào đầu vào quyết toán

### UC-OFB-07 Quyết toán và giấy tờ

- **Actor:** C&B, HR
- **Main flow:** code gom đầu vào → C&B kiểm tra → chuyển Payroll (file ở V1) → HR phát hành giấy tờ, trả giấy tờ gốc
- **Alternative:** khoản khấu trừ đang tranh chấp → tách riêng, không chặn phần còn lại (BR-OFB-09)
- **AI:** soạn nháp văn bản; giải thích con số; không tính
- **Permission:** `offboarding.settlement.send` (C&B) · `offboarding.document.issue` (HR)
- **Result:** đầu vào quyết toán gửi trước hạn LWD + 14 ngày làm việc (BR-OFB-10)

**Status Payroll API và form chính sách:** OPEN (D-OFB-05). **Bản cứng có chữ ký:** OPEN (D-OFB-03).

### UC-OFB-08 Exit interview

- **Actor:** HR, người nghỉ
- **Main flow:** gửi bộ câu hỏi → phỏng vấn hoặc người nghỉ tự điền → ghi nhận
- **Alternative:** người nghỉ từ chối → ghi nhận, không chặn
- **AI:** tổng hợp xu hướng ẩn danh, đủ cỡ mẫu
- **Permission:** `offboarding.exitInterview.record` · `offboarding.exitInterview.report`
- **Result:** báo cáo tổng hợp; nhóm < 5 người không hiện riêng (BR-OFB-16)

### UC-OFB-09 Đóng hồ sơ

- **Actor:** HR
- **Main flow:** kiểm tra điều kiện BR-OFB-15 → đóng → chuyển trạng thái nhân viên
- **Alternative:** còn tồn đọng → "Đóng có tồn đọng", ghi khoản tồn và người theo dõi
- **Permission:** `offboarding.case.close`
- **Result:** hồ sơ Đã đóng / Đóng có tồn đọng

### UC-OFB-10 Lập và phát hành hồ sơ theo LWD

- **Actor:** HR
- **Main flow:** chọn một người / nhiều người → lý do, LWD, người nghỉ (từ đơn đã duyệt, Excel, nhập tay) → hệ thống sinh chặng từ mẫu theo lý do, nạp Sổ cấp phát → HR chỉnh chặng, checklist, chỉ định → Xem như người nghỉ → Phát hành
- **Alternative:** LWD sớm hơn LWD sớm nhất mà không có thoả thuận; chặng thiếu địa điểm hoặc bị từ chối → không phát hành, liệt kê lỗi (BR-OFB-19)
- **Permission:** `offboarding.case.publish`
- **Result:** hồ sơ Đang chạy; ticket gửi; cổng nghỉ việc và màn nhận bàn giao mở

### UC-OFB-11 Chỉ định phụ trách, tạo ticket

- **Actor:** HR; Support staff / lead; C&B; Quản lý
- **Main flow:** như UC-ONB-14, 15: phòng ban hoặc người theo lịch rảnh → drawer ticket (mẫu thu hồi, khoá tài khoản, clearance, chung; hoặc AI tổng hợp; kèm email) → người nhận chấp nhận / từ chối / phân công
- **Alternative:** từ chối → chặng "Cần xử lý"; quá hạn chấp nhận → nhắc, báo HR (BR-OFB-20)
- **Permission:** `offboarding.step.assign` · `ticket.execution.respond` · `ticket.execution.dispatch`
- **Result:** chặng có người nhận; ticket vào Đã export

### UC-OFB-12 Kết quả cần đạt

- **Actor:** bên được giao, HR, người nghỉ (việc của mình)
- **Main flow:** đánh done → ghi người, vai trò, thời điểm (BR-OFB-18)
- **Alternative:** HR đánh thay, mở lại có log
- **Permission:** `offboarding.outcome.complete`
- **Result:** chặng xong khi mọi kết quả xong

### UC-OFB-13 Tiến độ chung, trao đổi

- **Actor:** mọi bên trong hồ sơ
- **Main flow:** mở màn tiến độ → xem 6 giai đoạn, việc của mình → cập nhật % tiến độ, hoàn thành có kết quả → trao đổi ở kênh chung / nội bộ
- **Alternative:** người nghỉ, người nhận không thấy kênh nội bộ và thông tin công nợ, quyết toán, exit interview
- **Permission:** `offboarding.track.read` · `offboarding.track.post`
- **Result:** tiến độ, tin nhắn lưu theo hồ sơ, có audit

### UC-OFB-14 Theo dõi quá hạn và can thiệp

- **Actor:** HR
- **Main flow:** danh sách hồ sơ lọc Quá hạn / LWD gần → mở hồ sơ → chặng có "!" → nhắc, giao lại, leo thang
- **Alternative:** tài khoản còn mở sau LWD → cảnh báo ngay (BR-OFB-06); còn 3 ngày tới hạn thanh toán → cảnh báo (BR-OFB-10)
- **Permission:** `offboarding.case.read`
- **Result:** việc quá hạn có người xử lý

### UC-OFB-15 Đổi LWD

- **Actor:** HR
- **Main flow:** đổi LWD → kiểm tra thời hạn báo trước → mọi hạn chưa xong, giờ khoá tài khoản, hạn thanh toán tính lại → báo người phụ trách
- **Alternative:** LWD sớm hơn LWD sớm nhất → cần ghi thoả thuận; LWD trong quá khứ → chặn
- **Permission:** `offboarding.case.write`
- **Result:** lịch mới; ticket khoá tài khoản đổi giờ, IT được báo
