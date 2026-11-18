# Kênh Microsoft Teams cho ticket: tạo, duyệt, thực hiện

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Về Xử lý ticket](README.md) · [← Về README](../README.md)

Tài liệu này bổ sung **kênh Teams** cho nền tảng ticket. Nó không đổi nghiệp vụ trong [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md): loại ticket, business rule, luồng duyệt và phân quyền giữ nguyên. Teams chỉ là **một nơi khác để thao tác**, cùng backend, cùng rule và cùng audit log với web.

Mã định danh dùng tiền tố `TEAMS` để không trùng với `UC-01…`, `US-01…`, `BR-01…` của spec ticket.

## 1. Bối cảnh và điểm phải chốt trước

| Nguồn | Nội dung | Ảnh hưởng tới Teams |
|---|---|---|
| Họp 15/11, mục 2 | Bỏ assistant chat; "tạo ticket qua chat" chuyển sang làm bằng form | Không làm bot nói chuyện tự do. Tạo ticket trên Teams phải là **form** (Adaptive Card hoặc tab) |
| BR-COM-04 | Không có assistant chat. Mọi thao tác qua form và màn hình nghiệp vụ | Cần sửa câu chữ: "form" gồm cả form trên Teams. Xem Q-21 |
| Brainstorm v1, UC-14, NFR-05 | Duyệt nhanh trên điện thoại hoặc từ email, vì quản lý hay vắng máy tính | Teams là lời giải trực tiếp cho UC-14 |
| Brainstorm v1, UC-22, BR-T16 | HR tạo ticket thay nhân viên; nhân viên xác nhận trong 3 ngày làm việc | Nhân viên có Teams thì xác nhận trên Teams thay cho OTP |
| Brainstorm v1, BR-T15 | Ticket nhạy cảm không duyệt qua link email; phải đăng nhập và xác thực lại | Áp dụng tương tự cho card Teams |
| ticket/README.md, T-01 | Ticket thực hiện của back-office: Nhận → Đang làm → Hoàn thành / Trả về | Back-office nhận và đóng việc trên Teams |

**Đề xuất cách hiểu:** Teams là **kênh form và thông báo**, không phải chat AI. Không có ô gõ câu tự do để tạo ticket. AI chỉ xuất hiện như trên web: gợi ý trong form và tóm tắt cho người duyệt, có nhãn "AI gợi ý".

## 2. Phạm vi

| | In-scope V1 | Out-of-scope V1 |
|---|---|---|
| **Tạo ticket** | Nghỉ (4 loại), đăng ký OT, giải trình công bằng card form. Yêu cầu tuyển dụng mở tab web nhúng trong Teams (form dài, có JD) | Tạo ticket bằng câu nói tự do; tạo ticket trong group chat hoặc channel |
| **Tạo thay** | HR tạo thay trên web hoặc tab; nhân viên xác nhận trên Teams | Tổ trưởng tạo thay (để sau, theo cấu hình) |
| **Duyệt** | Quản lý, Trưởng BP, Giám đốc, HR, C&B, Tài chính: Duyệt / Từ chối / Yêu cầu bổ sung trên card cá nhân | Duyệt hàng loạt trên card (xem Q-24); duyệt một phần, mời ý kiến (làm trên web) |
| **Đồng thuận trước** | Nhân viên đồng ý OT do quản lý đăng ký cho team (US-07) | Đồng nghiệp đồng ý đổi ca |
| **Thực hiện** | Back-office: Nhận, Hoàn thành (nhập kết quả bắt buộc), Trả về | Gán lại việc giữa người trong hàng đợi |
| **Thông báo** | Ticket mới, chuyển bước, kết quả, nhắc 24 giờ, leo thang 48 giờ, card tự cập nhật trạng thái | Thông báo vào channel của phòng ban |
| **Người dùng** | Nhân viên có tài khoản Microsoft 365 / Entra ID | Tài khoản khách (guest), người không có giấy phép Teams (dùng HR tạo thay) |

## 3. Actor

| Actor | Loại | Làm gì trên Teams |
|---|---|---|
| Nhân viên | Chính | Tạo ticket, theo dõi, huỷ, bổ sung; đồng ý OT; xác nhận ticket HR tạo thay |
| Người duyệt (Quản lý, Trưởng BP, GĐ, HR, C&B, Tài chính) | Chính | Duyệt, từ chối, yêu cầu bổ sung ticket đang chờ mình |
| HR | Chính | Tạo ticket thay nhân viên; duyệt bước HR |
| Back-office (IT, Hành chính, C&B, Kế toán) | Chính | Nhận và hoàn thành ticket thực hiện |
| IT Admin Microsoft 365 | Hỗ trợ | Phê duyệt app, cài app cho người dùng, cấp quyền Graph |
| HRM Teams Bot | Hệ thống | Gửi card, nhận thao tác, cập nhật card |
| Scheduler | Hệ thống | Nhắc 24 giờ, leo thang 48 giờ |
| AI-Agent | Hỗ trợ | Gợi ý trong form, tóm tắt cho người duyệt (AI-1…AI-5) |

## 4. Feature

| ID | Feature | Mô tả |
|---|---|---|
| F-TEAMS-01 | App HRM trên Teams | Gồm bot cá nhân (chat 1:1) và tab cá nhân nhúng web HRM, đăng nhập một lần (SSO) |
| F-TEAMS-02 | Liên kết danh tính | Ánh xạ tài khoản Entra ID ↔ mã nhân viên HRM; không khớp thì không cho thao tác |
| F-TEAMS-03 | Card tạo ticket | Form trên card cho nghỉ, OT, giải trình công; hiển thị số ngày bị trừ, số dư, người duyệt dự kiến trước khi gửi |
| F-TEAMS-04 | Card duyệt | Card chỉ hiện nút cho người của bước hiện tại; người khác thấy bản chỉ đọc |
| F-TEAMS-05 | Card đồng thuận | Nhân viên đồng ý hoặc không đồng ý làm OT |
| F-TEAMS-06 | Card xác nhận tạo thay | Nhân viên xác nhận ticket HR tạo thay |
| F-TEAMS-07 | Card việc back-office | Nhận, Hoàn thành (kết quả bắt buộc), Trả về (lý do bắt buộc) |
| F-TEAMS-08 | Đồng bộ trạng thái | Ticket xử lý ở web thì card trên Teams cập nhật; ngược lại cũng vậy |
| F-TEAMS-09 | Nhắc hạn trên Teams | Nhắc và leo thang theo SLA của nền tảng ticket |
| F-TEAMS-10 | Cài đặt thông báo | Người dùng chọn nhận trên Teams, email hoặc cả hai (in-app luôn bật) |

## 5. Use case

### 5.1 Sơ đồ

```mermaid
flowchart LR
    NV["Nhân viên"]
    ND["Người duyệt<br/>(QL, TBP, GĐ, HR, C&B, TC)"]
    HR["HR"]
    BO["Back-office"]
    ADM["IT Admin M365"]
    SCH["Scheduler"]
    AI["AI-Agent"]

    subgraph TEAMS["Kênh Teams của HRM Ticket"]
        U1(["UC-TEAMS-01 Cài app, liên kết tài khoản"])
        U2(["UC-TEAMS-02 Tạo ticket trên Teams"])
        U3(["UC-TEAMS-03 Xác nhận ticket HR tạo thay"])
        U4(["UC-TEAMS-04 Duyệt ticket trên Teams"])
        U5(["UC-TEAMS-05 Đồng ý OT trên Teams"])
        U6(["UC-TEAMS-06 Nhận và hoàn thành việc back-office"])
        U7(["UC-TEAMS-07 Nhắc hạn, leo thang qua Teams"])
    end

    ADM --- U1
    NV --- U2
    NV --- U3
    HR --- U3
    ND --- U4
    HR --- U4
    NV --- U5
    BO --- U6
    SCH --- U7
    U2 -.- AI
    U4 -.- AI
```

### 5.2 Đặc tả

| UC | Actor chính | Luồng chính (rút gọn) | Ngoại lệ | Vai trò AI |
|---|---|---|---|---|
| **UC-TEAMS-01 Cài app, liên kết tài khoản** | IT Admin | Phê duyệt app trong kho app của tổ chức → cài cho nhóm người dùng → lần đầu mở, hệ thống ánh xạ Entra ID với mã nhân viên | Không tìm thấy nhân viên khớp: báo "Tài khoản chưa liên kết với hồ sơ nhân sự, liên hệ HR" và chặn thao tác · Nhân viên chặn bot: chỉ nhận email và in-app | — |
| **UC-TEAMS-02 Tạo ticket trên Teams** | Nhân viên | Mở chat với bot → chọn "Tạo ticket" → chọn loại → điền card → hệ thống kiểm tra rule và hiện số ngày/giờ bị trừ, số dư, người duyệt dự kiến → Gửi → card đổi sang "Chờ duyệt" | Vi phạm BR-02, 03, 05, trùng ngày: card hiện lỗi tại trường, không gửi · Loại cần form dài (tuyển dụng) hoặc đính kèm nhiều file: mở tab web · Kỳ công đã chốt (BR-07): không cho gửi | Gợi ý loại nghỉ phù hợp, cảnh báo sắp chạm trần OT; nhãn "AI gợi ý", nút Áp dụng / Bỏ qua |
| **UC-TEAMS-03 Xác nhận ticket HR tạo thay** | Nhân viên, HR | HR tạo thay trên web → nhân viên nhận card "HR tạo thay cho bạn" → Xác nhận hoặc Không đúng → ticket vào luồng duyệt | Quá 3 ngày làm việc không xác nhận: tự huỷ, báo HR (BR-T16) · Nhân viên không có Teams: dùng OTP | — |
| **UC-TEAMS-04 Duyệt ticket trên Teams** | Người của bước hiện tại | Nhận card → xem tóm tắt, bối cảnh (lịch nghỉ team, OT tháng/năm, định biên) → Duyệt / Từ chối (lý do) / Yêu cầu bổ sung (nội dung) → hệ thống kiểm tra lại rồi chuyển bước → card cập nhật cho mọi người liên quan | Ticket đã được xử lý ở web hoặc đã huỷ: card báo "Đã xử lý bởi … lúc …", không thực hiện · Duyệt làm vượt trần OT: chặn · Ticket nhạy cảm: nút "Mở để duyệt" thay cho nút Duyệt (BR-TEAMS-04) | Tóm tắt ticket và bối cảnh; gắn cờ bất thường. Không có nút duyệt thay |
| **UC-TEAMS-05 Đồng ý OT trên Teams** | Nhân viên | Quản lý đăng ký OT cho team → mỗi người nhận card → Đồng ý hoặc Không đồng ý → ticket của người đồng ý vào bước Quản lý duyệt | Không phản hồi trước giờ bắt đầu OT: ticket huỷ · Người vượt trần: không nhận card, quản lý thấy lý do loại | — |
| **UC-TEAMS-06 Nhận và hoàn thành việc back-office** | Back-office | Hàng đợi bộ phận nhận card việc mới → một người bấm Nhận → card của người khác chuyển "Đã có người nhận" → Hoàn thành (nhập kết quả bắt buộc) hoặc Trả về (lý do) | Hai người bấm Nhận cùng lúc: người đến trước được nhận · Việc có giờ hẹn (T-05): nút Hoàn thành chỉ mở từ giờ hẹn | — |
| **UC-TEAMS-07 Nhắc hạn, leo thang qua Teams** | Scheduler | Quá 24 giờ: gửi nhắc vào chat với người duyệt · Quá 48 giờ: chuyển cấp trên, gửi card mới cho cấp trên, card cũ thành chỉ đọc | Người duyệt có uỷ quyền đang hiệu lực: card gửi người được uỷ quyền | — |

### 5.3 Luồng tạo và duyệt ticket nghỉ trên Teams

```mermaid
sequenceDiagram
    actor NV as Nhân viên
    participant BOT as HRM Teams Bot
    participant SYS as HRM Backend
    actor QL as Quản lý
    actor HR as HR

    NV->>BOT: Tạo ticket → Nghỉ phép năm
    BOT->>SYS: Lấy số dư, lịch, người duyệt (quyền của NV)
    SYS-->>BOT: Còn 5 ngày; người duyệt: QL
    BOT-->>NV: Card form (có gợi ý AI nếu có)
    NV->>BOT: Điền ngày, bấm Gửi
    BOT->>SYS: Tạo ticket (kênh = Teams)
    SYS->>SYS: Kiểm tra BR-02/03, ghi audit log
    SYS-->>BOT: Ticket #L-1024 Chờ duyệt
    BOT-->>NV: Card cập nhật: Chờ duyệt, người giữ: QL
    SYS->>BOT: Gửi card duyệt cho QL
    BOT-->>QL: Card duyệt + tóm tắt AI
    QL->>BOT: Duyệt
    BOT->>SYS: Duyệt #L-1024 (kiểm tra lại trạng thái, quyền, rule)
    alt Thai sản / không lương > 14 ngày
        SYS->>BOT: Card duyệt cho HR
        BOT-->>HR: Card chỉ có nút "Mở để duyệt" (nhạy cảm)
        HR->>SYS: Duyệt trên tab web, xác thực lại
    end
    SYS-->>BOT: Đã duyệt
    BOT-->>NV: Card cập nhật: Đã duyệt, đã trừ số dư
    BOT-->>QL: Card của QL chuyển chỉ đọc
```

### 5.4 Trạng thái card duyệt

```mermaid
stateDiagram-v2
    [*] --> CoNut: Gửi cho người của bước hiện tại
    CoNut --> DaXuLy: Bấm Duyệt / Từ chối / Yêu cầu bổ sung
    CoNut --> ChiDoc: Ticket đã xử lý ở web hoặc kênh khác
    CoNut --> ChiDoc: Leo thang 48 giờ, chuyển cấp trên
    CoNut --> ChiDoc: Người gửi huỷ ticket
    DaXuLy --> [*]
    ChiDoc --> [*]
```

`CoNut` = card có nút thao tác · `DaXuLy` = hiện kết quả người này vừa làm · `ChiDoc` = chỉ hiện trạng thái hiện tại và người đang giữ.

## 6. User story (I.N.V.E.S.T)

### Epic TEAMS-A — Nền tảng kênh Teams

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-01 | Là **IT Admin**, tôi muốn cài app HRM cho toàn bộ nhân viên một lần để họ không phải tự tìm và cài | Given app đã được duyệt trong kho app của tổ chức, When tôi chọn nhóm "Toàn công ty", Then app được cài cho mọi người trong nhóm và bot gửi lời chào. Người đã chặn bot không bị cài lại | Đạt |
| US-TEAMS-02 | Là **nhân viên**, tôi muốn mở app HRM trên Teams mà không phải đăng nhập lại | Given tôi đã đăng nhập Teams, When mở tab hoặc chat với bot, Then thấy đúng dữ liệu của mình. Given tài khoản Teams không khớp hồ sơ nhân sự, Then thấy "Tài khoản chưa liên kết với hồ sơ nhân sự, liên hệ HR" và không thao tác được | Đạt |
| US-TEAMS-03 | Là **nhân viên**, tôi muốn chọn nhận thông báo trên Teams, email hay cả hai để không bị làm phiền hai lần | Given tôi chọn "Chỉ Teams", Then không nhận email cho các sự kiện ticket, trừ khi gửi Teams thất bại thì hệ thống gửi email thay | Đạt |

### Epic TEAMS-B — Tạo ticket trên Teams

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-04 | Là **nhân viên**, tôi muốn tạo đơn nghỉ ngay trên Teams để không phải mở web | Given còn 5 ngày phép, When chọn thứ Sáu → thứ Hai trên card, Then card hiện "2 ngày, còn 3 ngày" và người duyệt dự kiến trước khi tôi bấm Gửi. Given còn 1 ngày, When xin 2 ngày, Then card báo lỗi tại ô ngày và không gửi. Rule giống hệt web (US-01…03) | I: cần US-01…03 |
| US-TEAMS-05 | Là **nhân viên**, tôi muốn đăng ký OT trên Teams và thấy số giờ còn được làm | Given đã OT 38 giờ trong tháng, When đăng ký 3 giờ, Then card báo "Còn 2 giờ trong tháng" và không gửi. Bắt buộc tích "Tôi đồng ý làm thêm giờ" | I: cần US-06 |
| US-TEAMS-06 | Là **nhân viên**, tôi muốn giải trình ngày thiếu chấm công từ card nhắc trên Teams | Given ngày 05/11 chỉ có giờ vào, Then tôi nhận card nhắc kèm nháp giải trình gắn nhãn "AI gợi ý"; tôi sửa và bấm Gửi. Given kỳ công tháng 10 đã chốt, Then card chỉ đọc (BR-07) | I: cần US-09 |
| US-TEAMS-07 | Là **nhân viên**, tôi muốn theo dõi và huỷ ticket của mình trên Teams | Given ticket đang Chờ duyệt, When bấm Huỷ và xác nhận, Then ticket chuyển Đã huỷ, số dư tạm giữ được hoàn, card của người duyệt chuyển chỉ đọc | Đạt |
| US-TEAMS-08 | Là **trưởng bộ phận**, tôi muốn bắt đầu yêu cầu tuyển dụng từ Teams | When chọn "Yêu cầu tuyển dụng", Then Teams mở tab web với form UC-04 (JD, định biên, ngân sách), không dùng card | I: cần US-11 |

### Epic TEAMS-C — Duyệt và thực hiện trên Teams

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-09 | Là **quản lý**, tôi muốn duyệt đơn nghỉ ngay trên Teams kèm lịch nghỉ của team để không phải mở web | Given đơn chờ tôi duyệt, Then card hiện người gửi, ngày, số ngày, số người còn lại trong team và một dòng tóm tắt "AI gợi ý". When bấm Duyệt, Then ticket chuyển bước trong ≤ 3 giây, card của người gửi cập nhật. When bấm Từ chối mà để trống lý do, Then không cho gửi | I: cần US-05 |
| US-TEAMS-10 | Là **người duyệt**, tôi không muốn duyệt nhầm ticket đã được xử lý ở nơi khác | Given ticket đã được tôi duyệt trên web, When bấm Duyệt trên card cũ, Then card hiện "Đã duyệt bởi bạn lúc 09:12, 18/11/2026 trên Web" và không ghi thêm thao tác | Đạt |
| US-TEAMS-11 | Là **HR**, tôi muốn ticket nhạy cảm không duyệt được ngay trên card để giấy tờ y tế không lộ trên Teams | Given ticket thai sản có giấy tờ y tế, Then card chỉ hiện loại ticket, người gửi, khoảng ngày và nút "Mở để duyệt". When bấm, Then mở tab web và yêu cầu xác thực lại trước khi xem giấy tờ (BR-T15) | Đạt |
| US-TEAMS-12 | Là **Tài chính / Giám đốc**, tôi muốn duyệt yêu cầu tuyển dụng trên Teams với tóm tắt 3 dòng | Given yêu cầu ngoài định biên ở bước Tài chính, Then card hiện lý do, chênh lệch định biên, chi phí ước tính (số do code tính) và cảnh báo nếu trùng yêu cầu đang mở | I: cần US-13, 14 |
| US-TEAMS-13 | Là **nhân viên**, tôi muốn đồng ý hoặc từ chối OT mà quản lý đăng ký cho tôi ngay trên Teams | Given quản lý đăng ký OT cho 5 người, Then mỗi người nhận một card. When tôi bấm Không đồng ý, Then ticket của tôi huỷ và quản lý được báo. Không phản hồi trước giờ bắt đầu OT thì ticket huỷ | I: cần US-07 |
| US-TEAMS-14 | Là **nhân viên**, tôi muốn xác nhận ticket HR tạo thay trên Teams thay vì nhận OTP | Given HR tạo đơn nghỉ thay tôi, Then tôi nhận card "HR tạo thay cho bạn". When Xác nhận, Then đơn vào luồng duyệt, lịch sử ghi "HR tạo thay, nhân viên xác nhận trên Teams". Quá 3 ngày làm việc thì tự huỷ (BR-T16) | Đạt |
| US-TEAMS-15 | Là **nhân viên IT**, tôi muốn nhận và đóng việc cấp tài khoản trên Teams | Given ticket thực hiện mới vào hàng đợi IT, Then mọi người trong hàng đợi nhận card. When tôi bấm Nhận, Then card của người khác hiện "Đã nhận bởi …". When bấm Hoàn thành mà bỏ trống tên tài khoản, Then không cho gửi (T-04) | I: cần T-01 |
| US-TEAMS-16 | Là **người duyệt**, tôi muốn được nhắc trên Teams khi ticket sắp quá hạn | Given ticket chờ tôi 24 giờ làm việc, Then nhận tin nhắc kèm card. Given 48 giờ, Then ticket chuyển cấp trên của tôi, card của tôi chuyển chỉ đọc và ghi "Đã chuyển cấp trên do quá hạn" | Đạt |

## 7. Business rule

| ID | Quy tắc | Lý do |
|---|---|---|
| BR-TEAMS-01 | Teams chỉ là kênh. Mọi kiểm tra rule, tính số ngày/giờ, tìm người duyệt do HRM backend làm. Card không tự tính | AI-2; một nguồn sự thật |
| BR-TEAMS-02 | Mỗi thao tác trên card được kiểm tra lại tại thời điểm bấm: trạng thái ticket, quyền ở bước hiện tại, rule (ví dụ trần OT). Card cũ không được dùng để thao tác | Tránh duyệt trùng, duyệt sai trạng thái |
| BR-TEAMS-03 | Nút thao tác chỉ hiện cho người của bước hiện tại (hoặc người được uỷ quyền). Người khác thấy card chỉ đọc | BR-01; least privilege |
| BR-TEAMS-04 | Ticket nhạy cảm (thai sản và nghỉ có giấy tờ y tế, kỷ luật, lương) không duyệt trên card; card chỉ có nút "Mở để duyệt", mở tab web và xác thực lại | BR-T15; AI-5 |
| BR-TEAMS-05 | Card và tin nhắn không chứa dữ liệu y tế, lương, số định danh. Tóm tắt AI trên card dùng dữ liệu đã che | AI-5; NFR-PDP-04 |
| BR-TEAMS-06 | Bot chỉ hoạt động trong chat 1:1 (personal). Không gửi card duyệt hay nội dung ticket vào group chat hoặc channel | Riêng tư |
| BR-TEAMS-07 | Từ chối bắt buộc nhập lý do; Yêu cầu bổ sung bắt buộc nhập nội dung cần bổ sung | UC-05 |
| BR-TEAMS-08 | Audit log ghi thêm kênh thao tác (Web / Teams / Email) và mã tin nhắn Teams | FR-COM-07; Thanh tra |
| BR-TEAMS-09 | Gửi Teams thất bại (bot bị chặn, chưa cài app, Teams lỗi) thì gửi email và in-app thay. Không ticket nào chỉ dựa vào Teams để báo người duyệt | Không treo ticket quá 48 giờ |
| BR-TEAMS-10 | Không tạo ticket bằng câu nói tự do trên Teams. Mọi ticket tạo bằng form (card hoặc tab) | Họp 15/11 mục 2; BR-COM-04 |
| BR-TEAMS-11 | Tài khoản Teams phải ánh xạ được tới đúng một hồ sơ nhân viên đang làm việc. Nhân viên đã nghỉ việc thì mất quyền thao tác trên Teams ngay khi khoá tài khoản | Bảo mật; offboarding |

## 8. Phân quyền bổ sung

Không có quyền mới. Teams kế thừa nguyên bảng phân quyền của spec ticket mục 5.

| Chức năng trên Teams | Ai | Phạm vi |
|---|---|---|
| Tạo, huỷ, theo dõi ticket | Mọi nhân viên đã liên kết | Own |
| Thấy nút duyệt trên card | Người của bước hiện tại, người được uỷ quyền | Step |
| Xem card chỉ đọc | Người gửi, người đã duyệt các bước trước | Own / Step đã qua |
| Nhận việc back-office | Thành viên hàng đợi bộ phận | Hàng đợi của mình |
| Cài app, cấp quyền Graph | IT Admin M365 | Không xem nội dung ticket |
| Bot | Không có quyền riêng; mọi thao tác chạy với danh tính người bấm | AI-3, NFR-AI-06 |

## 9. Non-functional requirement bổ sung

| ID | Yêu cầu |
|---|---|
| NFR-TEAMS-01 | Bấm nút trên card nhận phản hồi trong ≤ 3 giây (đề xuất); quá thời gian thì card hiện "Đang xử lý" rồi tự cập nhật |
| NFR-TEAMS-02 | Card cập nhật trạng thái cho mọi người liên quan trong ≤ 10 giây sau khi ticket đổi trạng thái ở bất kỳ kênh nào (đề xuất) |
| NFR-TEAMS-03 | Card hiển thị đúng trên Teams desktop, web và điện thoại; giao diện tiếng Việt, ngày `dd/mm/yyyy`, giờ 24h |
| NFR-TEAMS-04 | Trạng thái trên card dùng đúng tên và màu trong CLAUDE.md mục 3, luôn có chữ |
| NFR-TEAMS-05 | Token và secret của bot lưu trong kho bí mật; không ghi nội dung card vào log ứng dụng |

## 10. Ghi chú kỹ thuật (để đội kỹ thuật kiểm chứng)

| Chủ đề | Ghi chú |
|---|---|
| Card có nút theo người xem | Teams hỗ trợ Universal Actions: dùng `Action.Execute` và thuộc tính `refresh.userIds` để mỗi người thấy một bản card riêng (người duyệt thấy nút, người khác chỉ đọc). Giới hạn: tối đa 60 người thấy bản riêng trên một card — đủ cho card 1:1 |
| Cập nhật card khi trạng thái đổi | Bot sửa (edit) tin nhắn đã gửi để mọi người thấy trạng thái mới; đây là cơ chế chuẩn của mẫu "up-to-date cards" |
| Gửi tin chủ động | Bot chỉ gửi được khi app đã cài cho người dùng. Cài hàng loạt qua Microsoft Graph cần app nằm trong kho app của tổ chức và quyền `TeamsAppInstallation.ReadWriteSelfForUser.All` |
| Activity feed | Thông báo activity feed của Graph chỉ là chữ, không có card; dùng làm thông báo phụ, không thay card duyệt |
| Codebase hiện tại | `HRM.Api` đã tham chiếu thư viện `Microsoft.Graph`; cần thêm Bot (Teams SDK / Bot Framework) và manifest app |
| Microsoft Approvals có sẵn | Không đề xuất dùng: luồng duyệt, rule và DoA nằm ở HRM; Approvals không biết BR-01…08 (xem Q-26) |

Nguồn: Microsoft Learn — [Up to date cards](https://learn.microsoft.com/en-us/microsoftteams/platform/task-modules-and-cards/cards/universal-actions-for-adaptive-cards/up-to-date-views), [User specific views](https://learn.microsoft.com/microsoftteams/platform/task-modules-and-cards/cards/universal-actions-for-adaptive-cards/user-specific-views), [Proactive installation](https://learn.microsoft.com/en-us/microsoftteams/platform/graph-api/proactive-bots-and-messages/graph-proactive-bots-and-messages), [Send proactive messages](https://learn.microsoft.com/en-ie/MicrosoftTeams/platform/bots/how-to/conversations/send-proactive-messages).

## 11. Tài liệu hiện có cần sửa theo

| Tài liệu | Mục | Sửa gì |
|---|---|---|
| [requirements/business-rules.md](../requirements/business-rules.md) | BR-COM-04 | "Không có assistant chat. Mọi thao tác qua form và màn hình nghiệp vụ, **trên web hoặc trên Teams**" (sau khi chốt Q-21) |
| [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) | Sơ đồ ngữ cảnh mục 1 | Thêm "Microsoft Teams" cạnh "Email / Thông báo" |
| [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) | US-04 | Không dùng câu nói tự do trên Teams (BR-TEAMS-10); vẫn chờ Q-10 |
| [requirements/non-functional-requirements.md](../requirements/non-functional-requirements.md) | NFR-INT-02 | Thêm Teams vào dịch vụ thông báo dùng chung |
| [open-questions.md](../open-questions.md) | — | Đã thêm Q-21…Q-26 |
