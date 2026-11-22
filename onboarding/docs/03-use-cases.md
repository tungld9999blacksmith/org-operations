# Actors, roles, use cases

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY

Product name: **HRM · Onboarding**.

## Actors / roles

| Role | Display name in UI | Ghi chú |
|---|---|---|
| `ONB_HR` | HR Onboarding | Lập, phát hành, điều phối process |
| `ONB_HR_ADMIN` | HR Admin | Kiểm tra giấy tờ, OCR, đối chiếu bản gốc |
| `NEW_HIRE` | Người mới | Tài khoản tạm trên cổng, chỉ dữ liệu của mình |
| `LINE_MANAGER` | Quản lý trực tiếp | Người mới của team mình |
| `BUDDY` | Buddy | Người được kèm |
| `SUPPORT_STAFF` | IT · Hành chính · An ninh · C&B · L&D | Người nhận ticket thực hiện; phạm vi theo phòng |
| `SUPPORT_LEAD` | Trưởng bộ phận | Phân công ticket gửi phòng |
| AI-Agent | "Gợi ý của AI" | Không phải vai trò; chạy với quyền người đang dùng (NFR-AI-06) |

## Role × feature matrix

| Feature / action | HR | HR Admin | Người mới | Quản lý | Buddy | Support staff | Support lead |
|---|---|---|---|---|---|---|---|
| Mẫu onboarding | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Tạo, sửa, phát hành, đổi D0 process | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Chỉ định phụ trách, tạo ticket | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Chấp nhận / từ chối ticket gửi đích danh | ✗ | ✗ | ✗ | own | ✗ | own | own |
| Phân công ticket gửi phòng | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | own dept |
| Đánh done kết quả cần đạt | ✓ mọi kết quả | assigned | own (xác nhận đã nhận) | assigned | assigned | assigned | own dept |
| Mở lại kết quả đã done | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Checklist chuẩn bị | ✓ | assigned | assigned | assigned | ✗ | assigned | ✗ |
| Nộp giấy tờ | on behalf (log) | on behalf (log) | own | ✗ | ✗ | ✗ | ✗ |
| Xem ảnh giấy tờ | ✓ | ✓ | own | ✗ | ✗ | C&B: giấy tờ C&B cần | ✗ |
| Xác nhận trường định danh, đối chiếu bản gốc | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Gửi thư onboarding | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Theo dõi chung: xem | ✓ | ✓ | own | team | mentee | ✓ case có ticket | ✓ case có ticket |
| Theo dõi chung: kênh nội bộ | ✓ | ✓ | ✗ | ✓ | ✓ | ✓ | ✓ |
| Kế hoạch hội nhập | view | ✗ | view | ✓ | view | ✗ | ✗ |
| Đóng hồ sơ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |

Quản lý **không** xem ảnh giấy tờ cá nhân, giấy khám sức khoẻ, lý lịch của người mới.

## Use Case Diagram

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR Onboarding"])
        adm(["HR Admin"])
        nh(["Người mới"])
        mg(["Quản lý / Buddy"])
        so(["Support staff / lead"])
    end
    subgraph system["HRM · Onboarding — System Boundary"]
        direction LR
        hrC["<b>HR Onboarding</b><br/><br/>UC-ONB-01 Mẫu · UC-ONB-13 Lập, phát hành process<br/>UC-ONB-14 Chỉ định · UC-ONB-15 Tạo ticket<br/>UC-ONB-07 Gửi thư · UC-ONB-10 Theo dõi<br/>UC-ONB-11 Đổi ngày, huỷ · UC-ONB-12 Đóng<br/>UC-ONB-17 Nhập người mới · UC-ONB-08 Định hướng"]
        admC["<b>HR Admin</b><br/><br/>UC-ONB-05 Kiểm tra hồ sơ<br/>UC-ONB-06 Đối chiếu bản cứng"]
        nhC["<b>Người mới</b><br/><br/>UC-ONB-04 Nộp hồ sơ<br/>UC-ONB-16 Xác nhận phần của mình<br/>UC-ONB-18 Trao đổi kênh chung"]
        mgC["<b>Quản lý / Buddy</b><br/><br/>UC-ONB-09 Kế hoạch hội nhập<br/>UC-ONB-16 Đánh done · UC-ONB-18 Trao đổi"]
        soC["<b>Support staff / lead</b><br/><br/>UC-ONB-03 Thực hiện ticket<br/>UC-ONB-14 Chấp nhận, từ chối, phân công<br/>UC-ONB-16 Đánh done · UC-ONB-18 Trao đổi"]
    end
    hr --> hrC
    adm --> admC
    nh --> nhC
    mg --> mgC
    so --> soC
    classDef actor fill:#666,color:#fff,stroke:#333
    class hr,adm,nh,mg,so actor
```

### Shared rules and constraints

```mermaid
flowchart LR
    auth["Authenticate Session"]:::shared
    authorize["Check Role + Data Scope"]:::shared
    own["Verify Case / Ticket Ownership"]:::rule
    validate["Validate Input"]:::shared
    time["Compute Due + Time Status"]:::rule
    audit["Write Audit Log"]:::shared
    ai["Label AI Output, wait for Apply"]:::rule

    write["Write use cases<br/>(UC-ONB-13…16)"] --> auth
    write --> authorize
    write --> validate
    write --> time
    write --> audit
    restricted["UC-ONB-04, 14, 16"] --> own
    assist["AI draft / suggest"] --> ai

    classDef shared fill:#1168bd,color:#fff,stroke:#0b4884
    classDef rule fill:#e8f1fc,color:#123,stroke:#3a7bd5
```

Mọi thao tác ghi đều xác thực, kiểm tra vai trò và phạm vi dữ liệu (Own / Team / Dept / All), validate, ghi audit (BR-COM-03). Hạn và trạng thái thời gian do backend tính (BR-ONB-03, BR-ONB-20). Nội dung AI có nhãn, chỉ có hiệu lực khi người dùng bấm Áp dụng hoặc Gửi (BR-COM-02).

## Use cases

### UC-ONB-01 Quản lý mẫu onboarding

- **Actor:** HR Onboarding
- **Preconditions:** có quyền quản lý mẫu
- **Main flow:** tạo mẫu → thêm chặng, đầu việc (bên phụ trách, ngày theo D, bắt buộc/tuỳ chọn, có sinh ticket không) → đặt ngày hiệu lực → lưu
- **Alternative:** process đang chạy → giữ mẫu cũ (BR-ONB-02)
- **AI:** gợi ý đầu việc còn thiếu so với mẫu cùng nhóm vị trí
- **Permission:** `onboarding.template.manage`
- **Result:** mẫu có phiên bản mới, áp dụng cho process tạo sau ngày hiệu lực

### UC-ONB-02 Khởi tạo hồ sơ onboarding

- **Actor:** hệ thống (khi phát hành process)
- **Preconditions:** process qua kiểm tra phát hành
- **Main flow:** thực hiện trong UC-ONB-13: mỗi người mới sinh đúng một hồ sơ (BR-ONB-01)
- **Alternative:** người mới đã có hồ sơ mở → chặn, báo HR
- **Permission:** `onboarding.process.publish`
- **Result:** hồ sơ ở trạng thái Đang chuẩn bị

### UC-ONB-03 Thực hiện ticket back-office

- **Actor:** Support staff (IT, Hành chính, An ninh, C&B, L&D)
- **Preconditions:** ticket đã được nhận (chấp nhận hoặc phân công)
- **Main flow:** mở ticket → thực hiện → đánh done kết quả → nhập kết quả (mã tài sản, tên tài khoản) → hoàn thành → ghi Sổ cấp phát
- **Alternative:** không thực hiện được → cập nhật tiến độ, trả về kèm lý do; HR quyết
- **Permission:** `ticket.execution.work` (own / dept)
- **Result:** ticket Hoàn thành; Sổ cấp phát có bản ghi (BR-ONB-05)

### UC-ONB-04 Người mới nộp hồ sơ

- **Actor:** Người mới
- **Preconditions:** process đã phát hành, có tài khoản tạm
- **Main flow:** vào cổng → đồng ý xử lý dữ liệu (BR-DOC-01) → tải từng giấy tờ → OCR → xem, sửa → gửi
- **Alternative:** ảnh mờ, sai loại → tải lại · chọn "bổ sung sau" với giấy tờ được phép nợ (BR-DOC-07)
- **AI:** OCR, phân loại, gợi ý giá trị
- **Permission:** `portal.documents.submit` (own)
- **Result:** giấy tờ Đã nộp, vào hàng đợi HR Admin

### UC-ONB-05 HR Admin kiểm tra hồ sơ

- **Actor:** HR Admin
- **Main flow:** mở hàng đợi → xem trường, cờ → xác nhận trường định danh, trường tin cậy thấp → chấp nhận hoặc yêu cầu bổ sung từng giấy tờ
- **Alternative:** còn cờ bất nhất → không cho chấp nhận (BR-DOC-04)
- **AI:** chỉ ra bất nhất, thiếu, hết hạn; không dùng từ "giả mạo" (BR-DOC-08)
- **Permission:** `onboarding.documents.review`
- **Result:** giấy tờ Đã chấp nhận hoặc Cần bổ sung; lưu giá trị OCR gốc và giá trị cuối (BR-DOC-11)

### UC-ONB-06 Đối chiếu bản cứng

- **Actor:** HR Admin
- **Main flow:** D0 nhận bản gốc → đối chiếu → đánh dấu "Đã đối chiếu bản gốc" → ghi "Đã trả bản gốc"
- **Alternative:** khác bản mềm → quét lại, chạy lại OCR, ghi chênh lệch
- **Permission:** `onboarding.documents.verifyOriginal`
- **Result:** giấy tờ Đã đối chiếu bản gốc (BR-DOC-05, 06)

### UC-ONB-07 Gửi thông tin onboarding

- **Actor:** HR Onboarding
- **Main flow:** chọn mẫu thư → hệ thống điền dữ liệu → AI chỉnh giọng văn (tuỳ chọn) → HR sửa → bấm gửi; lịch nhắc tự chạy
- **Alternative:** thiếu địa điểm, người đón → không cho gửi
- **Permission:** `onboarding.mail.send`
- **Result:** thư gửi, vào tài liệu Đã export (BR-ONB-10, 19)

### UC-ONB-08 Định hướng, đào tạo hội nhập

- **Actor:** HR Onboarding, L&D
- **Main flow:** tạo buổi → gán người mới → điểm danh → gán bài thu hoạch → ghi kết quả
- **Alternative:** vắng → xếp buổi sau · không đạt → làm lại (BR-ONB-13)
- **Permission:** `onboarding.session.manage`
- **Result:** điểm danh, kết quả bài thu hoạch gắn vào hồ sơ

### UC-ONB-09 Kế hoạch hội nhập phòng ban

- **Actor:** Quản lý trực tiếp, Buddy
- **Main flow:** nhận việc → chọn buddy → lập kế hoạch từ mẫu phòng ban → thực hiện → check-in D+7, D+30, D+60
- **Alternative:** chưa lập trước D-1 → nhắc, leo thang trưởng phòng
- **AI:** soạn nháp lộ trình 30-60-90
- **Permission:** `onboarding.integrationPlan.manage` (team)
- **Result:** người mới thấy lộ trình trên cổng

### UC-ONB-10 Theo dõi và can thiệp

- **Actor:** HR Onboarding
- **Main flow:** mở tổng quan → lọc Quá hạn / Sắp đến hạn / Chưa sẵn sàng D-1 → mở process → nhắc, giao lại, leo thang
- **Alternative:** quá ngưỡng → hệ thống tự nhắc người giữ, báo trưởng bộ phận (BR-ONB-07)
- **AI:** tóm tắt rủi ro từng process; không tính trạng thái
- **Permission:** `onboarding.process.read`
- **Result:** việc quá hạn có người xử lý; log nhắc

### UC-ONB-11 Đổi ngày, huỷ onboarding

- **Actor:** HR Onboarding
- **Main flow:** đổi D0 → mọi hạn chưa xong dời theo → báo người phụ trách → cảnh báo người bận ở lịch mới
- **Alternative:** người mới không nhận việc → gỡ khỏi process (ghi lý do) → đóng ticket mở → sinh ticket thu hồi cho thứ đã cấp (BR-ONB-12)
- **Permission:** `onboarding.process.write`
- **Result:** lịch mới hoặc hồ sơ Đã huỷ khi ticket thu hồi xong

### UC-ONB-12 Đóng hồ sơ

- **Actor:** HR Onboarding
- **Main flow:** kiểm tra điều kiện → đóng → tạo nhắc đánh giá thử việc
- **Alternative:** còn việc bắt buộc, giấy tờ thiếu → không cho đóng, liệt kê lý do (BR-ONB-14)
- **Permission:** `onboarding.case.close`
- **Result:** hồ sơ Đã đóng; process Hoàn tất khi mọi hồ sơ đóng

### UC-ONB-13 Lập và phát hành process

- **Actor:** HR Onboarding
- **Preconditions:** có mẫu hiệu lực
- **Main flow:** chọn một người / nhiều người → nhập tên đợt, D0, danh sách → hệ thống sinh chặng từ mẫu → HR chỉnh chặng, khác nhau theo người, checklist chuẩn bị → chỉ định → Xem như người mới → Phát hành: kiểm tra → gửi ticket còn lại → mở cổng → tạo hồ sơ
- **Alternative:** thiếu chức danh, phòng ban, địa điểm; chặng bị từ chối → không phát hành, liệt kê lỗi (BR-ONB-16)
- **AI:** kiểm tra xung đột, tóm tắt kế hoạch (đề xuất, chờ Áp dụng)
- **Permission:** `onboarding.process.publish`
- **Result:** process Đang chạy

### UC-ONB-14 Chỉ định phụ trách chặng

- **Actor:** HR Onboarding; Support staff / lead; Quản lý (khi được giao)
- **Main flow:** chọn phòng ban → ticket vào hàng đợi → trưởng bộ phận phân công; **hoặc** tìm người → xem lịch rảnh → gửi ticket → người nhận chấp nhận / từ chối
- **Alternative:** người bận → cảnh báo trước khi gửi · từ chối → chặng "Cần xử lý" · quá hạn chấp nhận → nhắc, báo HR (BR-ONB-17)
- **AI:** gợi ý người rảnh
- **Permission:** `onboarding.step.assign` · `ticket.execution.respond` · `ticket.execution.dispatch`
- **Result:** chặng "Đã có người nhận"

### UC-ONB-15 Tạo ticket tuỳ chỉnh

- **Actor:** HR Onboarding
- **Main flow:** bấm tạo ticket → drawer điền sẵn → chọn cách gửi → mô tả theo mẫu hoặc AI tổng hợp → chọn đính kèm → (email) người nhận, tiêu đề, nội dung → Tạo
- **Alternative:** thiếu tiêu đề, mô tả, email sai → chặn, chỉ ô lỗi
- **AI:** soạn mô tả, email; có nhãn
- **Permission:** `onboarding.ticket.create`
- **Result:** ticket (và email) tạo; ghi vào Đã export kèm người tạo, cờ AI

### UC-ONB-16 Theo dõi và xác nhận kết quả cần đạt

- **Actor:** bên được giao, HR, người mới
- **Main flow:** bên được giao đánh done → ghi người, vai trò, thời điểm; việc của người mới: từng người tự xác nhận
- **Alternative:** HR đánh thay → ghi "đánh thay" · HR mở lại → ghi log · đổi bên được giao giữa "Người mới" và bên khác → xoá trạng thái done
- **Permission:** `onboarding.outcome.complete` (assigned / own / all)
- **Result:** chặng xong khi mọi kết quả xong; trạng thái thời gian Xong đúng hạn / Xong trễ

### UC-ONB-17 Nhập người mới từ nguồn

- **Actor:** HR Onboarding
- **Main flow:** chọn nguồn (eHiring, Excel, OCR, dán danh sách) → trích xuất → HR tích chọn → thêm vào process
- **Alternative:** trường tin cậy thấp → để trống, đánh dấu (BR-DOC-02) · trùng người → bỏ qua, báo
- **Permission:** `onboarding.process.write`
- **Result:** người mới thêm vào process, ghi nguồn

### UC-ONB-18 Trao đổi trên màn theo dõi chung

- **Actor:** HR, người mới, support, quản lý
- **Main flow:** mở màn theo dõi → xem giai đoạn, việc theo bên → gửi tin ở kênh chung hoặc nội bộ → HR ghim thông tin chính
- **Alternative:** người mới không thấy kênh nội bộ
- **Permission:** `onboarding.track.read` · `onboarding.track.post`
- **Result:** tin nhắn lưu theo hồ sơ, có audit

#### Hỏi đáp và trợ lý trên cổng người mới

**Status:** OPEN (Q-27)

BR-COM-04 (họp 15/11) quy định không có assistant chat. Prototype đang có chat trên cổng và trợ lý trong màn soạn. Chưa có yêu cầu chính thức về AI-agent hỗ trợ người mới; cần HR chốt giữ hay thay bằng FAQ có tìm kiếm.
