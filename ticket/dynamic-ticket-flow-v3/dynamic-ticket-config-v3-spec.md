# Đặc tả cấu hình ticket động — Phiên bản 3

> Phiên bản tài liệu: 3.0 · 20/11/2026 · Trạng thái: Draft
> Nguồn ý tưởng: note `20.11.note.md`. Kế thừa: `dynamic-ticket-graph-config.md` (v2).
> Prototype đi kèm: thư mục `dynamic-ticket-flow-v3/`.

## 0. Summary

Phiên bản 3 đổi trọng tâm từ "luồng duyệt" sang **"điều phối một bộ hồ sơ chung giữa nhiều bên"**:

- Mọi bên cùng làm việc trên **một Form chung**. Form chung đã được các bên thống nhất chính là **kết quả (artifact)** của ticket.
- Thông tin giữa các bước không truyền qua input/output của node. Mọi thứ được ghi vào **Context**, là một tài liệu JSON thay đổi theo thời gian.
- Có **2 kiểu cấu hình luồng**: **Task Flow** (đồ thị công việc, DAG) và **Actor Graph** (đồ thị các bên xử lý).
- Hệ thống **không quản lý dữ liệu của hệ thống khác**. Hệ thống chỉ ghi nhận, điều phối, và đọc/ghi sang bên ngoài qua **Input API**, **Action API** và **MCP**.
- Mỗi loại ticket có **danh sách version**. Chỉ version **Nháp** mới được sửa.

### Thay đổi so với v2

| Chủ đề | v2 | v3 |
|---|---|---|
| Truyền dữ liệu | Node có kết quả, cạnh có điều kiện | **Context** dùng chung, node ghi vào context |
| Kiểu đồ thị | Một kiểu, có Gate và cạnh trả về | **Task Flow** hoặc **Actor Graph**. Không có node điều kiện; điều kiện nằm trên logic đi ra của node |
| Loop | Backward edge, limited number of times | The configured graph **must be a DAG**. "Return" is a **revise action** with a limit, not an edge (section 6.4) |
| Bên tham gia | Vai trò trong từng node | **Actor** khai báo riêng ở bước 2: User, Agent, Rule, System |
| Dữ liệu riêng | Quyền xem theo trường | Thêm **thông tin riêng của từng người**, mã hoá bằng khoá của người đó |
| Integration | System node | **Input API**, **Action API**, **MCP tool/resource**, with their own management screen |
| Ngôn ngữ mô tả | Biểu thức điều kiện tự do | Bộ khái niệm chuẩn: **Time, Stakeholder, Constraint, Expression, Decision** |
| Màn hình | Danh sách loại ticket → 6 bước | Loại ticket → **Danh sách version** → 6 bước |

---

## 1. Thuật ngữ

| Thuật ngữ | Định nghĩa |
|---|---|
| **Ticket Type** | Loại ticket, ví dụ "Nghỉ phép năm". Có nhiều version |
| **Config Version** | Một bản cấu hình của Ticket Type. Trạng thái: Nháp, Đang chạy, Cũ, Lưu trữ |
| **Ticket** | Một lần xử lý thật, ghim theo một Config Version |
| **Actor** | Bên xử lý trong mô hình, ánh xạ tới **role**, không tới một người cụ thể. Có 4 loại: User, Agent, Rule, System |
| **Task** | Một công việc mà một Actor phải làm trong ticket |
| **Form chung** | Bộ hồ sơ mà mọi bên cùng làm việc. Mỗi trường có quyền xem/sửa theo task |
| **Thông tin riêng** | Dữ liệu một người nhập để phục vụ quyết định của chính mình. Người khác không xem được |
| **Context** | Tài liệu JSON của ticket: form chung, dữ liệu từ hệ thống, kết quả từng task, thời gian. Có lịch sử theo thời gian |
| **Artifact** | Form chung ở trạng thái cuối, đã được các bên thống nhất, kèm mã băm |
| **Task Flow** | Kiểu cấu hình theo công việc: node là task, cạnh là quyết định chuyển sang task kế |
| **Actor Graph** | Kiểu cấu hình theo bên xử lý: node là actor, cạnh vào quyết định task, logic ra quyết định chuyển tiếp |
| **Constraint** | Mệnh đề ràng buộc dạng `X >= y` |
| **Expression** | Tổ hợp của nhiều constraint bằng `and`, `or`, `not` và hàm |
| **Decision** | Quy tắc "nếu điều kiện thì kết quả" (`when … then …`), hoặc `switch` |
| **Input API** | API chỉ **đọc** dữ liệu từ hệ thống khác vào context |
| **Action API** | API **ghi**, làm thay đổi trạng thái hệ thống khác. Bắt buộc idempotency và cơ chế chịu lỗi |
| **MCP tool / MCP resource** | Công cụ (ghi hoặc tính toán) và tài nguyên (đọc) theo chuẩn MCP, dùng cho Agent và System |
| **Tag, Subscription, Channel, Sensor, Hook** | Giữ như v2 |

---

## 2. Nguyên tắc thiết kế

| # | Nguyên tắc |
|---|---|
| P1 | **Hệ thống là nơi điều phối, không phải nơi sở hữu dữ liệu.** Dữ liệu của hệ thống khác chỉ được đọc vào context khi cần cho ticket. Nếu lưu thì phải mã hoá |
| P2 | **Cấu hình mô tả mô hình, không mô tả người.** Config chỉ có actor theo role. Người cụ thể được xác định khi ticket chạy |
| P3 | **Một nguồn sự thật cho mỗi ticket:** Context. Mọi task đọc và ghi qua context; mỗi lần ghi tạo một bản ghi lịch sử |
| P4 | **Kết quả là Form chung đã thống nhất.** Ticket kết thúc thì form chung được khoá thành artifact |
| P5 | **Không có vòng lặp vô hạn.** Đồ thị cấu hình là DAG; việc làm lại có giới hạn số lần |
| P6 | **Ngôn ngữ mô tả đơn định.** Cùng một context thì cùng một quyết định. Expression không có tác dụng phụ |
| P7 | **AI-Agent không tự quyết thay người** ở những task cần con người phê duyệt (giữ từ v1) |
| P8 | **Thông tin riêng là của người nhập.** Không ai khác đọc được, kể cả quản trị viên |

---

## 3. Phân cấp màn hình

```mermaid
flowchart LR
    A["L0 · Danh sách loại ticket"] --> B["L1 · Danh sách version<br/>của một loại ticket"]
    B -->|"Version Nháp: Chỉnh sửa"| C["L2 · Cấu hình 6 bước"]
    B -->|"Version khác: Xem"| D["L2 · Xem chỉ đọc"]
    B -->|"Tạo nháp từ version này"| C
    C --> S1["1 · Thông tin cơ bản<br/>và Form chung"]
    S1 --> S2["2 · Actor"]
    S2 --> S3["3 · Thông báo, kênh,<br/>sensor, subscription"]
    S3 --> S4["4 · Luồng xử lý"]
    S4 --> S5["5 · Mô phỏng"]
    S5 --> S6["6 · Tổng kết và phát hành"]
    E["Quản lý kết nối<br/>Input API · Action API · MCP"] -.-> S2
    E -.-> S4
```

### 3.1 L1 — Danh sách version

| Status | Meaning | Action |
|---|---|---|
| **Nháp** | Đang soạn, chưa dùng cho ticket thật | Chỉnh sửa, Mô phỏng, Phát hành, Xoá |
| **Đang chạy** | Ticket mới dùng version này | Xem, Tạo nháp từ version này, Ngừng |
| **Cũ** | Đã thay bằng version mới; ticket đang chạy theo nó vẫn tiếp tục | Xem, Tạo nháp từ version này |
| **Lưu trữ** | Không còn ticket nào chạy theo | Xem |

**Quy tắc:**
- Mỗi loại ticket có tối đa **một version Nháp** và **một version Đang chạy** cho mỗi pháp nhân.
- Version khác Nháp là **chỉ đọc**. Muốn sửa thì bấm "Tạo nháp từ version này".
- Màn hình hiển thị: số version, trạng thái, ngày hiệu lực, người soạn, người phát hành, số ticket đang chạy, tóm tắt thay đổi.

---

## 4. Context

### 4.1 Cấu trúc

Context là tài liệu JSON của một ticket. Mỗi lần ghi tạo một **revision** của context, có thời điểm và tác giả. Nhờ vậy **context thay đổi theo thời gian** và xem lại được ở bất kỳ thời điểm nào.

```json
{
  "meta":    { "ticketId": "LEAVE-2026-000123", "type": "LEAVE_ANNUAL", "configVersion": "3.0.0", "rev": 7 },
  "time":    { "createdAt": "2026-11-20T08:05:00+07:00", "now": "2026-11-21T10:00:00+07:00",
               "deadline": "2026-11-26T00:00:00+07:00" },
  "actors":  { "requester": { "id": "u_102", "name": "Nguyễn Văn An", "role": "employee" },
               "approver_l1": { "id": "u_045", "name": "Trần Thị Bình", "role": "line_manager" } },
  "form":    { "leave_type": "annual", "start": "2026-11-26", "end": "2026-11-28",
               "days": 3, "reason": "Việc gia đình", "handover_to": "u_118" },
  "system":  { "leave_balance": 9, "team_absent_same_day": 1 },
  "tasks":   { "t_manager_review": { "status": "done", "decision": "approve", "by": "u_045",
                                     "at": "2026-11-20T16:40:00+07:00", "note": "OK" } },
  "agent":   { "a_risk_check": { "risk": "low", "reasons": ["Không trùng lịch dự án"] } },
  "private": { "u_045": "enc:v1:…" }
}
```

| Nhánh | Ai ghi | Ai đọc |
|---|---|---|
| `meta`, `time` | System | Every actor on the ticket |
| `actors` | System, when resolving a role into a person | Every actor |
| `form` | Actor who can edit fields in the current task | According to each field's view permission |
| `system` | API input | As declared by the API input |
| `tasks` | Engine, when a task ends | Every actor (sensitive fields masked) |
| `agent` | Agent Actor | Actor assigned to view |
| `private` | Owner | **Owner only**, together with the Agent acting on that person's behalf |

### 4.2 Thông tin riêng

- **Mục đích:** người xử lý ghi chú, đính kèm, đánh giá để tự mình ra quyết định. Ví dụ quản lý ghi "đã trao đổi miệng với An về bàn giao".
- **Mã hoá:**
  - Mỗi ticket có một khoá dữ liệu (DEK).
  - Phần riêng của mỗi người được mã hoá bằng một khoá con, khoá con này lại được bọc bằng khoá của người đó (KEK).
  - Quản trị viên không giải mã được.
- **Được dùng trong quyết định như thế nào:**
  - Chỉ chính người đó dùng được.
  - Agent chỉ đọc được khi chạy **thay cho chính người đó** và người đó bật quyền.
  - Rule Actor **không** đọc thông tin riêng, vì quy tắc phải giải thích được với mọi bên.
- **Lưu vết:** chỉ ghi "người X đã cập nhật thông tin riêng lúc T", không ghi nội dung.
- **Câu hỏi mở:** người nghỉ việc thì phần riêng của họ xử lý thế nào: xoá, hay chuyển cho người kế nhiệm?

### 4.3 Artifact

Khi ticket tới End, `form` được khoá và xuất thành artifact gồm:
- JSON đóng băng của form chung.
- Bản PDF đọc được.
- Mã băm SHA-256.
- Danh sách xác nhận của từng bên: ai, quyết định gì, lúc nào.

Artifact là thứ đem đi đối soát và kiểm tra. Context đầy đủ được giữ theo chính sách lưu trữ.

---

## 5. Ngôn ngữ mô tả luồng

Mục tiêu: mô tả luồng công việc thật bằng một bộ khái niệm chung, **đơn định** như một ngôn ngữ truy vấn. HR thấy giao diện điền ô; engine lưu thành biểu thức.

| Khái niệm | Mô tả | Ví dụ |
|---|---|---|
| **Time** | Thời lượng và ràng buộc thời gian của sự kiện, task, ticket | `task.duration <= 24h (working)`, `form.start >= time.created + 3d` |
| **Stakeholder** | Bên tham gia: User theo role, System, AI-Agent, Rule | `actor approver_l1: role line_manager of requester` |
| **Constraint** | Mệnh đề đơn: `<toán hạng> <phép so sánh> <toán hạng>` | `system.leave_balance >= form.days` |
| **Expression** | Tổ hợp constraint bằng `and`, `or`, `not`, ngoặc, hàm | `form.days > 5 and not actors.requester.is_manager` |
| **Decision** | Ánh xạ điều kiện thành kết quả: `when … then …`, hoặc `switch` | xem dưới |

**Phép so sánh:** `= != > >= < <= in not_in contains exists between matches`

**Hàm** (thuần, không tác dụng phụ): `count`, `sum`, `min`, `max`, `len`, `now`, `working_days(a, b)`, `role_of(user)`, `manager_of(user)`, `has_tag`

**Biến:** `ctx.form.*`, `ctx.system.*`, `ctx.tasks.<id>.*`, `ctx.agent.<id>.*`, `ctx.time.*`, `{{role.Name}}` (tên người đang giữ role trong ticket này)

```text
decision route_after_manager:
  when tasks.t_manager_review.decision = "reject"                  then end_rejected
  when tasks.t_manager_review.decision = "approve" and form.days > 5 then t_head_review
  when tasks.t_manager_review.decision = "approve"                 then s_apply_leave
  else                                                                  t_manager_review   # không xảy ra, báo lỗi cấu hình

switch form.leave_type:
  case "maternity"  -> t_hr_review
  case "unpaid"     -> t_hr_review if form.days > 14 else s_apply_leave
  default           -> s_apply_leave
```

**Quy tắc ngôn ngữ:**
- Mỗi Decision phải có nhánh `else` hoặc `default`.
- Kiểu dữ liệu được kiểm tra khi lưu cấu hình. Ví dụ không cho so sánh ngày với số.
- Biểu thức không được đọc `ctx.private`.

---

## 6. Hai kiểu cấu hình luồng

### 6.1 Task Flow

| Component | Description |
|---|---|
| **Task Node** | Một công việc. Gồm: actor thực hiện; các trường form được sửa và bắt buộc; các khoá context mà task ghi ra; các quyết định cho phép; SLA; hook |
| **Task Edge** | Cạnh có hướng, gắn với một **quyết định** của task nguồn, có thể kèm điều kiện. Đi tới task kế |
| **Task Graph** | DAG. Có Start, End, và nhánh song song (một task có nhiều cạnh đi ra cùng lúc, hội tụ ở một task chờ đủ) |
| **Chọn task kế** | Người xử lý chọn quyết định. Điều kiện trên cạnh lọc ra các lựa chọn hợp lệ |

**Hiển thị khi xử lý ticket thật:**
- Màn xử lý là một **stepper** theo **thứ tự topo** của DAG. Mỗi bước là một task kèm người xử lý.
- Phía trên có một **hàng điều hướng thu gọn của DAG**, để người dùng nhảy xem từng task, kể cả task ở nhánh song song.
- Mọi người tham gia xem được các bước và kết quả, theo quyền xem từng trường.
- Bước ở nhánh **không được chọn** hiển thị mờ, ghi "Bỏ qua".

```mermaid
flowchart LR
    S(("Start<br/>Nhân viên")) --> T1["T1 · Nhân viên điền đơn"]
    T1 --> R1["R1 · Rule: kiểm tra số dư"]
    R1 -->|"đủ"| T2["T2 · Quản lý duyệt"]
    R1 -->|"thiếu"| E0(("End · Từ chối tự động"))
    T2 -->|"Duyệt, days > 5"| T3["T3 · Trưởng BP duyệt"]
    T2 -->|"Duyệt"| SY["SY · System: trừ phép"]
    T2 -->|"Từ chối"| E1(("End · Từ chối"))
    T3 -->|"Duyệt"| SY
    T3 -->|"Từ chối"| E1
    SY --> E2(("End · Hoàn thành"))
```

### 6.2 Actor Graph

| Component | Description |
|---|---|
| **Node** | Một **actor**: User (theo role), Agent, Rule, System. Không có node điều kiện |
| **Cạnh vào** | Mỗi cạnh vào một actor xác định **task mà actor đó làm** khi được chuyển tới bằng cạnh này. Một actor có thể có nhiều cạnh vào, tức là nhiều task khác nhau. Ví dụ "Quản lý" nhận cạnh từ Nhân viên (duyệt đơn mới) và từ Trưởng BP (xem lại theo góp ý) |
| **Logic đi ra** | Mỗi actor có một **bộ định tuyến**: `when/then` hoặc `switch` trên các trường của task vừa làm. Kết quả là cạnh đi ra được chọn |
| **Ghi context** | Giống Task Flow: task trên cạnh vào khai báo trường được sửa và khoá context được ghi |

```mermaid
flowchart LR
    S(("Start")) -->|"tạo đơn"| EMP["Nhân viên<br/>User · employee"]
    EMP -->|"nộp đơn"| RULE["Rule kiểm tra<br/>Rule"]
    RULE -->|"switch hợp lệ"| MGR["Quản lý<br/>User · line_manager"]
    RULE -->|"không hợp lệ"| END0(("End · Từ chối"))
    MGR -->|"days > 5"| HEAD["Trưởng BP<br/>User · head_of_unit"]
    MGR -->|"days ≤ 5"| SYS["Hệ thống nghỉ phép<br/>System"]
    MGR -->|"reject"| END1(("End · Từ chối"))
    HEAD -->|"approve"| SYS
    HEAD -->|"reject"| END1
    AG["Agent kiểm tra rủi ro<br/>Agent"] -.->|"ghi ctx.agent"| MGR
    SYS --> END2(("End · Hoàn thành"))
```

### 6.3 Khi nào dùng kiểu nào

| Tiêu chí | Task Flow | Actor Graph |
|---|---|---|
| Người cấu hình nghĩ theo | **Công việc**: làm gì trước, gì sau | **Bên tham gia**: ai chuyển cho ai |
| Hợp với | Quy trình nhiều bước, cùng một người làm nhiều task (onboarding, hợp đồng) | Quy trình duyệt nhiều cấp, ít task cho mỗi người (nghỉ phép, OT) |
| Branching conditions live in | Edges (decision + condition) | The actor's router (`when`/`switch`) |
| Hiển thị khi chạy | Stepper theo thứ tự topo | Stepper theo thứ tự topo **của đồ thị task đã trải ra** |
| Chuyển đổi qua lại | Engine trải Actor Graph thành Task Flow để chạy (mỗi cặp *cạnh vào → actor* thành một task) | |

**Đề xuất:** engine chỉ có **một mô hình chạy là Task Flow**. Actor Graph là **cách nhìn và cách cấu hình**, được biên dịch sang Task Flow khi lưu. Như vậy chỉ cần một engine, một bộ quy tắc kiểm tra và một màn mô phỏng.

### 6.4 Ràng buộc DAG và việc "trả về làm lại"

Note yêu cầu **không có vòng lặp vô hạn** và đồ thị là **DAG**. Nhưng thực tế người duyệt vẫn cần "trả về để bổ sung". Cách giải quyết:

| Cách | Mô tả | Kết luận |
|---|---|---|
| Cạnh quay ngược | Tạo chu trình trong đồ thị | ❌ Vi phạm DAG |
| **Hành động Sửa lại (rework)** | Quyết định có sẵn ở mọi task duyệt: chọn một task **đã hoàn thành** trước đó để mở lại. Tạo **revision** mới của ticket. Tối đa N lần cho mỗi task | ✅ Đề xuất |

- Về mặt cấu hình, đồ thị vẫn là DAG. Kiểm tra chu trình bằng thuật toán sắp xếp topo khi lưu.
- Về mặt chạy, mỗi lần sửa lại là một vòng có đếm. Vượt N lần thì ticket chuyển sang task dự phòng, ví dụ HR Ops, hoặc End "Hết lượt sửa".
- Trên stepper, task được mở lại hiển thị "Lần 2", "Lần 3".

---

## 7. Start và End

### 7.1 Các loại Start

| Loại | Mô tả | Ví dụ |
|---|---|---|
| **User** | Người có role được phép tạo ticket | Nhân viên tạo đơn nghỉ |
| **Trigger (webhook)** | Hệ thống ngoài gọi API tạo ticket, có token riêng | Máy chấm công báo thiếu công |
| **Lịch (Schedule)** *(đề xuất)* | Tạo theo lịch, có thể hàng loạt theo danh sách | Rà soát quyền truy cập mỗi quý |
| **Sự kiện nội bộ (Tag)** *(đề xuất)* | Tạo khi có một tag được publish | `employee.resigned` tạo ticket Offboarding |
| **Ticket cha (Sub-ticket)** *(đề xuất)* | Một task của ticket khác gọi tạo | Tuyển dụng tạo ticket Onboarding |
| **Kênh tin nhắn** *(đề xuất)* | Teams, email, chatbot; AI tách thông tin thành form nháp | Nhắn Teams "mai nghỉ phép" |
| **Phát hiện bởi Agent/Rule** *(đề xuất)* | Quy tắc hoặc agent quét dữ liệu và tạo ticket | Thanh tra phát hiện vi phạm chấm công |

### 7.2 End

Mỗi End là một **trạng thái kết thúc** có tên và kết quả:

| End | Kết quả | Tác động mặc định |
|---|---|---|
| Hoàn thành / Đã duyệt | `completed` | Khoá form thành artifact, publish tag |
| Reject | `rejected` | Release the reserved resources |
| Huỷ | `cancelled` | Gọi Action API đảo ngược nếu có |
| Hết hạn | `expired` | Như Huỷ |
| Lỗi | `failed` | Báo HR Ops, giữ context để xử lý tay |

Một đồ thị có thể có nhiều End cùng kết quả, để vẽ cho gọn.

---

## 8. Actor (Bước 2)

### 8.1 Bốn loại actor

| Loại | Là gì | Ví dụ |
|---|---|---|
| **User Actor** | Một vị trí xử lý gắn với role. **Có thể có nhiều actor cùng role**, khác tên và id | `approver_l1` (role line_manager), `approver_l2` (role line_manager của người duyệt cấp 1) |
| **Agent Actor** | AI-Agent với instruction và tool riêng | `risk_checker` |
| **Rule Actor** | Bảng quyết định hoặc biểu thức, chạy đơn định, không cần người | `balance_rule` |
| **System Actor** | Đại diện một hệ thống ngoài, làm việc qua Action API / Input API | `leave_system`, `timesheet` |

### 8.2 Drawer cấu hình chi tiết

**User Actor**

| Group | Field |
|---|---|
| Identity | Display name, id (`approver_l1`), description |
| Giải quyết người | Role; quan hệ với người khác trong ticket (quản lý của `requester`); phạm vi (pháp nhân, đơn vị); khi không tìm được thì dùng ai |
| Delegation | Whether delegation is allowed; maximum period |
| Kênh làm việc | Web, Teams, email; có cho duyệt nhanh trên Teams không |
| Nguồn dữ liệu vào | Upload file (loại, dung lượng tối đa); Input API gắn với role; **API token cho hệ thống ngoài** gửi dữ liệu vào ticket thay mặt actor này |
| Thông tin riêng | Có bật không; loại dữ liệu cho phép (ghi chú, file) |
| Biến hiển thị | Các thuộc tính được lộ ra form: `{{approver_l1.Name}}`, `{{approver_l1.Title}}` |

**Agent Actor**

| Group | Field |
|---|---|
| Role | Name, description, model, prompt version |
| Instruction | Prompt hệ thống; ví dụ đầu vào và đầu ra |
| Công cụ | MCP tool, MCP resource, Input API được dùng; danh sách cấm |
| Dữ liệu | Các nhánh context được đọc; có được đọc `private` của người mà agent chạy thay không |
| Kết quả | Schema JSON ghi vào `ctx.agent.<id>` |
| Quyền | `ADVISORY` (chỉ gợi ý) hoặc `ROUTE` (được chọn cạnh, nhưng không ở task phê duyệt) |
| Operations | Timeout, number of retries, what to do on failure; cost limit per run |

**Rule Actor**

| Group | Field |
|---|---|
| Logic | Bảng quyết định (các cột điều kiện → cột kết quả) hoặc Expression |
| Kết quả | Khoá context được ghi; nhãn kết quả dùng để định tuyến |
| Kiểm thử | Bảng ca kiểm thử: đầu vào mẫu → kết quả mong đợi |

**System Actor**

| Group | Field |
|---|---|
| Kết nối | Chọn từ màn Quản lý kết nối |
| Hành động | Danh sách Action API được gọi; ánh xạ context sang tham số |
| Reverse | API action used when a ticket is cancelled |

---

## 9. Form chung

### 9.1 Loại trường

| Nhóm | Loại |
|---|---|
| Hiển thị | Text tĩnh (hướng dẫn), tiêu đề |
| Nhập | Input text, textarea, số, ngày, khoảng ngày, giờ |
| Lựa chọn | Radio, checkbox, dropdown, multi-choice |
| File | Images, audio, video, PDF, DOCX…; type and size limits; virus scan on upload |
| Nhóm | **Box**: gom nhiều trường thành một khối; box có thể lặp (nhiều dòng) |
| Biến | `{{role.Name}}` và các thuộc tính khác của actor, điền khi ticket chạy |
| Calculation | Read-only field from an expression, for example `working_days(form.start, form.end)` |

### 9.2 Quyền theo trường và theo task

Mỗi trường có một ma trận **actor × task** với các mức: **Ẩn**, **Xem**, **Sửa**, **Bắt buộc**. Cấu hình ở bước 4, trên từng task.

| Trường | T1 Nhân viên | T2 Quản lý | T3 Trưởng BP | Watcher |
|---|---|---|---|---|
| Khoảng ngày | Bắt buộc | Sửa (duyệt một phần) | Xem | Xem |
| Lý do | Bắt buộc | Xem | Xem | Ẩn |
| Giấy tờ y tế | Sửa | Ẩn | Ẩn | Ẩn |
| Manager's comment | Hidden | Required | View | Hidden |

---

## 10. Tích hợp: Input API, Action API, MCP

### 10.1 Input API (đọc)

| Phần cấu hình | Nội dung |
|---|---|
| Endpoint | Method `GET`/`POST`, URL có biến `{{ctx.actors.requester.id}}` |
| Authentication | None, API key, OAuth2 client credentials, mTLS; keys kept in the secret store |
| Tham số | Query, header, body template, lấy giá trị từ context |
| Phản hồi | Ánh xạ JSONPath sang `ctx.system.*`; schema kiểm tra |
| Cache | Thời gian sống; có làm mới khi task bắt đầu không |
| Lỗi | Hết thời gian chờ thì dùng giá trị cũ hay chặn task |

### 10.2 Action API (ghi)

| Requirement | Configuration |
|---|---|
| **Idempotency key** | Mặc định `{ticketId}:{taskId}:{attempt_group}`, gửi qua header `Idempotency-Key` |
| **Thử lại** | Exponential backoff có jitter: 1 giây, 2 giây, 4 giây… tối đa N lần |
| **Rate limit** | Số lời gọi mỗi giây cho mỗi kết nối |
| **Circuit breaker** | Mở mạch khi tỷ lệ lỗi vượt X% trong cửa sổ Y giây; nửa mở sau Z giây |
| **Timeout** | Kết nối và đọc |
| **Trạng thái theo HTTP** | Xem bảng dưới |
| **Ghi log** | Mỗi lời gọi: thời điểm, URL, mã trạng thái, thời gian, idempotency key, request/response đã che dữ liệu nhạy cảm |
| **Đảo ngược** | Action API tương ứng để hoàn tác khi ticket bị huỷ |

| Mã HTTP | Trạng thái action | Xử lý |
|---|---|---|
| 2xx | Thành công | Ghi phản hồi vào context, đi tiếp |
| 202 | Đang xử lý | Chờ callback hoặc hỏi lại theo chu kỳ |
| 400, 422 | Lỗi nghiệp vụ | Không thử lại; chuyển task xử lý lỗi |
| 401, 403 | Lỗi xác thực | Không thử lại; báo quản trị kết nối |
| 404 | Không tìm thấy | Không thử lại; lỗi cấu hình hoặc dữ liệu |
| 409 | Xung đột, đã làm rồi | Coi là thành công nếu khớp idempotency key |
| 408, 429 | Quá tải, quá giờ | Thử lại theo `Retry-After` hoặc backoff |
| 5xx | Lỗi hệ thống ngoài | Thử lại; hết lượt thì End Lỗi hoặc task dự phòng |

### 10.3 MCP tool và MCP resource

- Đăng ký **MCP server** (URL, cách xác thực). Hệ thống tự liệt kê tool và resource.
- Chọn những tool và resource được phép dùng, và actor nào được dùng.
- Tool có tác dụng phụ được coi như Action API: phải có idempotency và ghi log.

### 10.4 Màn Quản lý kết nối

Một màn dùng chung cho mọi loại ticket, gồm 4 tab: **Input API · Action API · MCP · Token gọi vào**. Mỗi kết nối có: trạng thái sức khoẻ, lần gọi gần nhất, tỷ lệ lỗi, trạng thái circuit breaker, các loại ticket đang dùng.

---

## 11. Thông báo, kênh, sensor, subscription (Bước 3)

Giữ mô hình v2 (tag, subscription ACT/INFORM, sensor, hook), bổ sung:

| Bổ sung | Mô tả |
|---|---|
| **Kênh** | Khai báo một lần: Teams (channel hoặc chat), email, in-app, webhook. Có mẫu tin cho từng kênh |
| **Hook theo task** | Khi task hoàn thành; khi chuyển tiếp sang actor hoặc task kế; định kỳ khi task còn mở |
| **Biến trong mẫu tin** | `{{ticket.id}}`, `{{task.name}}`, `{{approver_l1.Name}}`, `{{form.start}}` |
| **Tôn trọng quyền** | Nội dung tin chỉ chứa trường mà người nhận có quyền xem |

---

## 12. Bước 4 — Cấu hình luồng xử lý

1. **Chọn kiểu đồ thị:** Task Flow hoặc Actor Graph. Đổi kiểu sau khi đã vẽ thì hệ thống chuyển đổi, cảnh báo phần không chuyển được.
2. **Canvas:**
   - **Kéo thả** actor từ danh sách bước 2 (hoặc loại task từ bảng công cụ) vào canvas để tạo node.
   - Kéo từ **cổng ra** của node sang node khác để tạo cạnh.
   - Thả cạnh vào khoảng trống thì mở menu tạo node mới nối luôn.
   - Chọn nhiều node để căn chỉnh, gom nhóm; **tự sắp xếp** theo lớp topo.
   - Thu phóng, bản đồ thu nhỏ, hoàn tác/làm lại.
   - Kiểm tra trực tiếp: cạnh tạo chu trình bị từ chối ngay, kèm thông báo.
3. **Cột thuộc tính** khi chọn node hoặc cạnh:
   - **Task:** actor thực hiện; trường form và quyền; khoá context ghi ra; quyết định; SLA; hook.
   - **Định tuyến:** `when/then` hoặc `switch`, có thể soạn bằng hàng điều kiện hoặc chế độ biểu thức.
   - **Song song:** chọn nhiều cạnh ra cùng lúc; chế độ hội tụ: tất cả, bất kỳ, N trên M.
4. **Hook thông báo:** chọn kênh đã khai ở bước 3.

## 13. Bước 5 — Mô phỏng

| Area | Content |
|---|---|
| Graph | Correct type as chosen; the node being processed is highlighted; nodes already passed show a check mark |
| Stepper | Thứ tự topo, như người dùng thật sẽ thấy |
| Form chung | Theo quyền của actor đang được "đóng vai" |
| Context | JSON theo dõi trực tiếp; xem lại theo từng revision |
| Controls | Choose to "act as" an actor; choose a decision; simulate API responses (2xx, 4xx, 5xx, timeout); fast-forward time to trigger sensors |
| Nhật ký | Sự kiện, tag, thông báo đã gửi, lời gọi API giả lập |

## 14. Bước 6 — Tổng kết và phát hành

- Hiển thị toàn bộ cấu hình theo từng bước, có liên kết quay lại sửa.
- Chạy **kiểm tra bắt buộc**:

| # | Quy tắc |
|---|---|
| C1 | Đồ thị là DAG (sắp xếp topo thành công) |
| C2 | Mọi node đi tới được ít nhất một End; có đúng một hoặc nhiều Start hợp lệ |
| C3 | Mọi Decision có `else`/`default`; mọi quyết định của task gắn với cạnh |
| C4 | Mọi task có actor; mọi User Actor giải quyết được người trong ca mô phỏng |
| C5 | Trường bắt buộc ở task nào thì actor của task đó có quyền Sửa |
| C6 | Không có đường tới End "Hoàn thành" của task phê duyệt mà chỉ qua Agent |
| C7 | Mọi Action API có idempotency key và chính sách thử lại; kết nối đang khoẻ |
| C8 | Không biểu thức nào đọc `ctx.private` |
| C9 | Hành động "Sửa lại" có giới hạn N |
| C10 | Đã mô phỏng ít nhất 3 ca chạy đến End |

- Chọn ngày hiệu lực và chính sách cho ticket đang chạy (giữ version cũ hoặc chuyển sang).
- Nút **Phát hành**. Thay đổi cấu hình cũng phải được duyệt (người soạn khác người phát hành).

---

## 15. Câu hỏi mở

- [ ] Actor Graph có được biên dịch sang Task Flow để chạy chung một engine như đề xuất ở mục 6.3 không?
- [ ] "Sửa lại" có phải là cách duy nhất để quay lại, hay vẫn cần cạnh quay ngược trong một số trường hợp đặc biệt?
- [ ] Thông tin riêng của người nghỉ việc: xoá hay chuyển cho người kế nhiệm?
- [ ] Context của ticket chứa dữ liệu từ hệ thống ngoài được lưu bao lâu? Có lưu bản sao không, hay chỉ lưu tham chiếu?
- [ ] Ai được đăng ký kết nối API và MCP: chỉ quản trị IT, hay cả HR?
- [ ] Một loại ticket có cho nhiều version Đang chạy song song cho các pháp nhân khác nhau không?
