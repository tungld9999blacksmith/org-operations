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
| ticket/README.md, T-01 | Back-office execution ticket: Accept → In progress → Completed / Returned | Back-office accepts and closes the work in Teams |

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

| UC | Main actor | Main flow (summary) | Exceptions | AI role |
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
| US-TEAMS-01 | As an **IT admin**, I want to install the HRM app for all employees once, so they do not have to find and install it themselves | Given the app is approved in the organisation's app catalogue, When I select the "Whole company" group, Then the app is installed for everyone in the group and the bot sends a greeting. People who blocked the bot are not reinstalled | Pass |
| US-TEAMS-02 | As an **employee**, I want to open the HRM app in Teams without signing in again | Given I am signed in to Teams, When I open the tab or chat with the bot, Then I see my own data. Given the Teams account does not match an HR record, Then I see "This account is not linked to an HR record, contact HR" and cannot act | Pass |
| US-TEAMS-03 | As an **employee**, I want to choose notifications via Teams, email or both, so I am not disturbed twice | Given I choose "Teams only", Then I receive no email for ticket events, except that the system sends email instead if Teams delivery fails | Pass |

### Epic TEAMS-B — Tạo ticket trên Teams

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-04 | As an **employee**, I want to create a leave request in Teams so I do not need to open the web | Given I have 5 leave days, When I pick Friday → Monday on the card, Then the card shows "2 days, 3 left" and the expected approver before I click Submit. Given 1 day left, When I request 2 days, Then the card shows an error at the date field and does not submit. The rules are identical to the web (US-01…03) | I: needs US-01…03 |
| US-TEAMS-05 | As an **employee**, I want to register overtime in Teams and see the hours I still may work | Given I have 38 OT hours this month, When I register 3 hours, Then the card reports "2 hours left this month" and does not submit. The "I agree to work overtime" box is required | I: needs US-06 |
| US-TEAMS-06 | As an **employee**, I want to explain a missing timesheet day from a reminder card in Teams | Given 05/11 only has a check-in time, Then I receive a reminder card with a draft explanation labelled "AI suggestion"; I edit it and click Submit. Given the October pay period is locked, Then the card is read-only (BR-07) | I: needs US-09 |
| US-TEAMS-07 | As an **employee**, I want to track and cancel my tickets in Teams | Given a ticket is Pending approval, When I click Cancel and confirm, Then the ticket becomes Cancelled, the held balance is restored, and the approver's card becomes read-only | Pass |
| US-TEAMS-08 | Là **trưởng bộ phận**, tôi muốn bắt đầu yêu cầu tuyển dụng từ Teams | When chọn "Yêu cầu tuyển dụng", Then Teams mở tab web với form UC-04 (JD, định biên, ngân sách), không dùng card | I: cần US-11 |

### Epic TEAMS-C — Duyệt và thực hiện trên Teams

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-TEAMS-09 | As a **manager**, I want to approve leave requests directly in Teams with the team's leave calendar, so I do not need to open the web | Given a request awaits my approval, Then the card shows the submitter, dates, number of days, how many team members remain and a one-line "AI suggestion" summary. When I click Approve, Then the ticket moves to the next step within ≤ 3 seconds and the submitter's card updates. When I click Reject with an empty reason, Then submission is blocked | I: needs US-05 |
| US-TEAMS-10 | As an **approver**, I do not want to approve a ticket by mistake when it was already handled elsewhere | Given I approved the ticket on the web, When I click Approve on the old card, Then the card shows "Approved by you at 09:12, 18/11/2026 on Web" and no further action is recorded | Pass |
| US-TEAMS-11 | As **HR**, I want sensitive tickets not to be approvable directly on the card, so medical documents are not exposed in Teams | Given a maternity ticket with medical documents, Then the card shows only the ticket type, submitter, date range and an "Open to approve" button. When clicked, Then the web tab opens and requires re-authentication before documents are viewed (BR-T15) | Pass |
| US-TEAMS-12 | As **Finance / Director**, I want to approve recruitment requests in Teams with a three-line summary | Given a request outside headcount reaches the Finance step, Then the card shows the reason, the headcount variance, estimated cost (figure computed by code) and a warning if it duplicates an open request | I: needs US-13, 14 |
| US-TEAMS-13 | As an **employee**, I want to accept or decline overtime that my manager registered for me, directly in Teams | Given a manager registers OT for 5 people, Then each receives a card. When I click Decline, Then my ticket is cancelled and the manager is notified. No response before the OT start time cancels the ticket | I: needs US-07 |
| US-TEAMS-14 | As an **employee**, I want to confirm a ticket HR created on my behalf in Teams instead of receiving an OTP | Given HR creates a leave request for me, Then I receive the card "HR created this for you". When I confirm, Then the request enters the approval flow, and history records "Created by HR, confirmed by employee in Teams". After 3 working days it is cancelled automatically (BR-T16) | Pass |
| US-TEAMS-15 | As an **IT staff member**, I want to accept and close account-provisioning work in Teams | Given a new execution ticket enters the IT queue, Then everyone in the queue receives the card. When I click Accept, Then others' cards show "Accepted by …". When I click Complete with the account name empty, Then submission is blocked (T-04) | I: needs T-01 |
| US-TEAMS-16 | As an **approver**, I want a Teams reminder when a ticket is about to become overdue | Given the ticket has waited for me 24 working hours, Then I receive a reminder with the card. Given 48 hours, Then the ticket moves to my manager, my card becomes read-only and shows "Escalated to manager due to overdue" | Pass |

## 7. Business rule

| ID | Rule | Reason |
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
| Create, cancel, track tickets | All linked employees | Own |
| Thấy nút duyệt trên card | Người của bước hiện tại, người được uỷ quyền | Step |
| View read-only card | Submitter, approvers of previous steps | Own / Step already passed |
| Nhận việc back-office | Thành viên hàng đợi bộ phận | Hàng đợi của mình |
| Cài app, cấp quyền Graph | IT Admin M365 | Không xem nội dung ticket |
| Bot | Không có quyền riêng; mọi thao tác chạy với danh tính người bấm | AI-3, NFR-AI-06 |

## 9. Non-functional requirement bổ sung

| ID | Requirement |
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

| Document | Section | What to change |
|---|---|---|
| [requirements/business-rules.md](../requirements/business-rules.md) | BR-COM-04 | "No chat assistant. Every action goes through forms and business screens, **on the web or in Teams**" (after Q-21 was settled) |
| [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) | Context diagram in section 1 | Add "Microsoft Teams" next to "Email / Notifications" |
| [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) | US-04 | Free-text messages in Teams are not used (BR-TEAMS-10); still waiting on Q-10 |
| [requirements/non-functional-requirements.md](../requirements/non-functional-requirements.md) | NFR-INT-02 | Add Teams to the shared notification service |
| [open-questions.md](../open-questions.md) | — | Q-21…Q-26 added |
