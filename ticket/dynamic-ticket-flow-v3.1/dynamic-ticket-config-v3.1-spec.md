# Đặc tả cấu hình ticket động — Phiên bản 3.1

> Phiên bản tài liệu: 3.1 · 25/11/2026 · Trạng thái: Draft
> Nguồn ý tưởng: note `20.11.note.md`. Kế thừa: `dynamic-ticket-graph-config.md` (v2).
> Prototype đi kèm: thư mục `dynamic-ticket-flow-v3.1/`. Bản trước: `dynamic-ticket-config-v3-spec.md` (3.0).

## 0. Tóm tắt

Phiên bản 3 đổi trọng tâm từ "luồng duyệt" sang **"điều phối một bộ hồ sơ chung giữa nhiều bên"**:

- Mọi bên cùng làm việc trên **một Form chung**. Form chung đã được các bên thống nhất chính là **kết quả (artifact)** của ticket.
- Thông tin giữa các bước không truyền qua input/output của node. Mọi thứ được ghi vào **Context**, là một tài liệu JSON thay đổi theo thời gian.
- Có **2 kiểu cấu hình luồng**: **Task Flow** (đồ thị công việc, DAG) và **Actor Graph** (đồ thị các bên xử lý).
- Hệ thống **không quản lý dữ liệu của hệ thống khác**. Hệ thống chỉ ghi nhận, điều phối, và đọc/ghi sang bên ngoài qua **Input API**, **Action API** và **MCP**.
- Mỗi loại ticket có **danh sách version**. Chỉ version **Nháp** mới được sửa.

### Thay đổi trong 3.1 (25/11/2026)

| # | Thay đổi | Mục |
|---|---|---|
| 1 | **Action API luôn có chủ sở hữu**: một role, một người cụ thể, hoặc System | 10.5 |
| 2 | User Actor có thể là **một role** hoặc **một người cụ thể**; khi thêm actor, gắn được Action API mà role hoặc người đó sở hữu | 8.2 |
| 3 | **System là role mặc định** (`system`), luôn có trong mọi cấu hình, không xoá được, có tập Action API riêng | 8.1, 8.2 |
| 4 | Task và End chỉ gọi được Action API của actor sở hữu; lời gọi chạy bằng danh tính của chủ sở hữu | 12, 10.5 |
| 5 | Màn Kết nối thêm cột chủ sở hữu và danh tính khi chạy; thêm kiểm tra C14 khi phát hành | 10.4, 14 |

### Thay đổi so với v2

| Chủ đề | v2 | v3 |
|---|---|---|
| Truyền dữ liệu | Node có kết quả, cạnh có điều kiện | **Context** dùng chung, node ghi vào context |
| Kiểu đồ thị | Một kiểu, có Gate và cạnh trả về | **Task Flow** hoặc **Actor Graph**. Không có node điều kiện; điều kiện nằm trên logic đi ra của node |
| Vòng lặp | Cạnh backward, giới hạn số lần | Đồ thị cấu hình **bắt buộc là DAG**. "Trả về" là **hành động sửa lại** có giới hạn, không phải cạnh (mục 6.4) |
| Bên tham gia | Vai trò trong từng node | **Actor** khai báo riêng ở bước 2: User, Agent, Rule, System |
| Dữ liệu riêng | Quyền xem theo trường | Thêm **thông tin riêng của từng người**, mã hoá bằng khoá của người đó |
| Tích hợp | Node System | **Input API**, **Action API**, **MCP tool/resource**, có màn quản lý riêng |
| Ngôn ngữ mô tả | Biểu thức điều kiện tự do | Bộ khái niệm chuẩn: **Time, Stakeholder, Constraint, Expression, Decision** |
| Màn hình | Danh sách loại ticket → 6 bước | Loại ticket → **Danh sách version** → 7 bước (bước 1: Nguồn tạo ticket) |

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
| **Action API** | API **ghi**, làm thay đổi trạng thái hệ thống khác. Bắt buộc idempotency và cơ chế chịu lỗi. **Luôn có một chủ sở hữu** |
| **Chủ sở hữu Action API** | Role, người cụ thể, hoặc System sở hữu một Action API. Chỉ actor là chủ sở hữu mới gắn và gọi được; lời gọi chạy bằng danh tính của chủ sở hữu |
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
| P9 | **Mọi tác động ra hệ thống ngoài đều có chủ.** Action API luôn thuộc một role, một người, hoặc System; biết rõ ai chịu trách nhiệm cho mỗi lần ghi |

---

## 3. Phân cấp màn hình

```mermaid
flowchart LR
    A["L0 · Danh sách loại ticket"] --> B["L1 · Danh sách version<br/>của một loại ticket"]
    B -->|"Version Nháp: Chỉnh sửa"| C["L2 · Cấu hình 7 bước"]
    B -->|"Version khác: Xem"| D["L2 · Xem chỉ đọc"]
    B -->|"Tạo nháp từ version này"| C
    C --> S0["1 · Nguồn tạo ticket<br/>và ràng buộc tạo"]
    S0 --> S1["2 · Actor"]
    S1 --> S2["3 · Thông tin cơ bản,<br/>Read API và Form chung"]
    S2 --> S3["4 · Thông báo, kênh,<br/>sensor, subscription"]
    S3 --> S4["5 · Luồng xử lý"]
    S4 --> S5["6 · Mô phỏng"]
    S5 --> S6["7 · Tổng kết và phát hành"]
    E["Quản lý kết nối<br/>Input API · Action API · MCP"] -.-> S0
    E -.-> S2
    E -.-> S4
```

### 3.1 L1 — Danh sách version

| Trạng thái | Ý nghĩa | Thao tác |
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
  "meta":    { "ticketId": "LEAVE-2026-000123", "type": "LEAVE_ANNUAL", "configVersion": "3.0.0", "rev": 7,
               "start": { "source": "api:pm-system", "initiator": "app_pm", "requester": "u_102",
                          "at": "2026-11-20T08:05:00+07:00",
                          "checks": { "passed": 7, "warned": 0, "exception": false }, "tags": [] } },
  "input":   { "leave_type": "annual", "period": { "start": "2026-11-26", "end": "2026-11-28" },
               "external_ref": "PM-7781" },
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
| `meta`, `time` | Hệ thống | Mọi actor của ticket |
| `input` | Nguồn tạo (API, Webhook, tạo hộ), một lần khi tạo; không sửa về sau | Mọi actor; form chung đọc qua `{{context.input.x}}` |
| `actors` | Hệ thống, khi giải quyết role thành người | Mọi actor |
| `form` | Actor có quyền sửa trường ở task hiện tại | Theo quyền xem của từng trường |
| `system` | Input API | Theo khai báo của Input API |
| `tasks` | Engine, khi task kết thúc | Mọi actor (trường nhạy cảm bị che) |
| `agent` | Agent Actor | Actor được chỉ định xem |
| `private` | Chủ sở hữu | **Chỉ chủ sở hữu**, cùng Agent làm việc thay cho chính người đó |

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

| Thành phần | Mô tả |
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

| Thành phần | Mô tả |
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
| Điều kiện rẽ nhánh nằm ở | Cạnh (quyết định + điều kiện) | Bộ định tuyến của actor (`when`/`switch`) |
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

## 7. Nguồn tạo (Start) và End

### 7.1 Bước 1 — Nguồn tạo ticket

Bước đầu tiên của cấu hình. Trả lời: **ai hoặc hệ thống nào được tạo ticket**, **ai đứng tên**, **dữ liệu vào là gì**, và **điều kiện để được tạo**. Start node ở bước Luồng xử lý chỉ hiển thị lại các nguồn ở đây, không cấu hình lại.

#### 7.1.1 Các loại nguồn

| Nguồn | Giai đoạn | Khi dùng | Cấu hình chính |
|---|---|---|---|
| **Nhân viên tự tạo** | Bản đầu | Tạo qua Web, Mobile, Teams | Role được tạo, phạm vi, kênh. Teams: AI tách tin nhắn thành form nháp, người dùng xác nhận |
| **Nhân viên tạo hộ** | Bản đầu | HR Ops hoặc quản lý tạo thay | Role được tạo hộ và phạm vi (`hr_ops`: toàn công ty; `line_manager`: nhân viên mình quản lý); lý do bắt buộc; requester xác nhận trước khi chuyển duyệt (hết 2 ngày làm việc thì huỷ) |
| **API** | Bản đầu | Hệ thống ngoài chủ động tạo và nhận kết quả ngay | Ứng dụng gọi, endpoint, token và phạm vi, IP được phép, rate limit, `Idempotency-Key`; chế độ tạo ngay hoặc tạo nháp chờ requester xác nhận; trả 201 hoặc 422 |
| **Webhook** | Bản đầu | Hệ thống ngoài báo sự kiện | URL nhận, loại sự kiện, điều kiện lọc; chữ ký HMAC SHA-256, chống replay (lệch tối đa 5 phút), chống trùng theo `eventId`; trả 202 rồi tạo bất đồng bộ |
| Lịch | Giai đoạn sau | Tạo định kỳ, hàng loạt | Lịch chạy, tập đối tượng |
| Sự kiện nội bộ | Giai đoạn sau | Khi có tag, ví dụ `employee.onboarded` | Tag, điều kiện lọc |
| Ticket cha | Giai đoạn sau | Task của ticket khác tạo ra | Loại ticket cha, dữ liệu truyền xuống |

#### 7.1.2 Ba câu mỗi nguồn phải trả lời

| Câu hỏi | Cách cấu hình |
|---|---|
| Ai đứng tên (requester)? | Nhân viên tự tạo: người tạo. Tạo hộ: người được chọn. API, Webhook: biểu thức tra cứu từ dữ liệu vào, ví dụ `lookup_employee($.employeeId)`. Không tìm được: API trả 422, Webhook bỏ sự kiện và báo HR Ops |
| Dữ liệu vào là gì? | Khai báo cấu trúc dữ liệu vào (trường, kiểu, bắt buộc) và đích ghi trong `ctx.input`. Form chung điền sẵn qua `{{context.input.x}}`, nên nguồn không phụ thuộc vào form |
| Ghi nguồn gốc ở đâu? | `ctx.meta.start`: nguồn, người hoặc hệ thống khởi tạo (`initiator`), requester, thời điểm, kết quả kiểm tra, tag |

Drawer cấu hình nguồn có 4 tab: **Chung**, **Xác thực**, **Dữ liệu vào**, **Ràng buộc riêng**.

#### 7.1.3 Ràng buộc tạo ticket

Hai tầng: **ràng buộc chung** áp cho mọi nguồn, **ràng buộc riêng** áp cho một nguồn.

| Nhóm | Ví dụ |
|---|---|
| Kỹ thuật (API, Webhook) | Rate limit, IP được phép, chữ ký hợp lệ |
| Ai | `requester.employment_status in ["official", "probation"]` |
| Khi nào | `input.period.start > period_lock_date(time.now)` (kỳ công chưa chốt) |
| Giới hạn | `count_open(requester, "LEAVE_ANNUAL") < 3 and not overlaps(input.period, requester.open_leaves)` |
| Dữ liệu | `source.leave_balance.remaining >= 1 or input.leave_type = "unpaid"` |
| Riêng của nguồn | Tạo hộ: `initiator.id != requester.id`; API: mã tham chiếu chưa có ticket |

Mỗi ràng buộc gồm **biểu thức**, **thông báo khi vi phạm** và **hành động**:

| Hành động | Ý nghĩa |
|---|---|
| **Chặn** | Không tạo. Người dùng thấy thông báo; API trả 422 với mã `START_CONSTRAINT`; Webhook ghi nhật ký |
| **Cảnh báo, vẫn tạo** | Tạo ticket, hiện cảnh báo cho người tạo và người duyệt |
| **Tạo, duyệt ngoại lệ** | Tạo ticket, gắn tag `start.exception`. Rule ở Luồng xử lý đọc tag để chuyển nhánh duyệt khác (ví dụ nhân viên thử việc chuyển trưởng bộ phận) |

Thứ tự kiểm tra: Kỹ thuật → Ai → Khi nào → Giới hạn → Dữ liệu → Ràng buộc riêng. Dừng ở ràng buộc **Chặn** đầu tiên. Kết quả lưu ở `ctx.meta.start.checks`.

#### 7.1.4 Thử tạo

Ô "Thử tạo" trên màn: chọn nguồn, requester mẫu và dữ liệu mẫu; xem từng ràng buộc qua hay vi phạm, kết quả cuối, và `ctx.meta.start`, `ctx.input` sẽ được ghi. Mô phỏng (bước 6) cũng cho chọn nguồn tạo.

### 7.2 End

Mỗi End là một **trạng thái kết thúc** có tên và kết quả:

| End | Kết quả | Tác động mặc định |
|---|---|---|
| Hoàn thành / Đã duyệt | `completed` | Khoá form thành artifact, publish tag |
| Từ chối | `rejected` | Hoàn tài nguyên đã giữ |
| Huỷ | `cancelled` | Gọi Action API đảo ngược nếu có |
| Hết hạn | `expired` | Như Huỷ |
| Lỗi | `failed` | Báo HR Ops, giữ context để xử lý tay |

Một đồ thị có thể có nhiều End cùng kết quả, để vẽ cho gọn.

---

## 8. Actor (Bước 2)

### 8.1 Bốn loại actor

| Loại | Là gì | Ví dụ |
|---|---|---|
| **User Actor** | Một vị trí xử lý gắn với **một role** hoặc **một người cụ thể**. Có thể có nhiều actor cùng role, khác tên và id. Gắn được Action API mà role hoặc người đó sở hữu | `approver_l1` (role line_manager), `hr_lead` (người cụ thể: Phạm Thu Hà) |
| **Agent Actor** | AI-Agent với instruction và tool riêng | `risk_checker` |
| **Rule Actor** | Bảng quyết định hoặc biểu thức, chạy đơn định, không cần người | `balance_rule` |
| **System Actor** | **Role mặc định `system`**, luôn có trong mọi cấu hình, không xoá được. Sở hữu tập Action API của hệ thống, chạy bằng tài khoản dịch vụ hệ thống | `system` |

### 8.2 Drawer cấu hình chi tiết

**User Actor**

| Nhóm | Trường |
|---|---|
| Định danh | Tên hiển thị, id (`approver_l1`), mô tả |
| Actor là | **Một role** (người được xác định khi ticket chạy) hoặc **một người cụ thể** (ví dụ HR Lead Phạm Thu Hà) |
| Giải quyết người | Role; quan hệ với người khác trong ticket (quản lý của `requester`); phạm vi (pháp nhân, đơn vị); khi không tìm được thì dùng ai. Với người cụ thể: chọn người, người dự phòng |
| **Action API** | Danh sách Action API mà role (và người, nếu actor là người cụ thể) sở hữu; chọn cái dùng trong loại ticket này. Đổi role thì danh sách đổi theo (A7). Thời điểm gọi chọn ở bước Luồng xử lý |
| Uỷ quyền | Cho phép uỷ quyền không; thời hạn tối đa |
| Kênh làm việc | Web, Teams, email; có cho duyệt nhanh trên Teams không |
| Nguồn dữ liệu vào | Upload file (loại, dung lượng tối đa); Input API gắn với role; **API token cho hệ thống ngoài** gửi dữ liệu vào ticket thay mặt actor này |
| Thông tin riêng | Có bật không; loại dữ liệu cho phép (ghi chú, file) |
| Biến hiển thị | Các thuộc tính được lộ ra form: `{{approver_l1.Name}}`, `{{approver_l1.Title}}` |

**Agent Actor**

| Nhóm | Trường |
|---|---|
| Vai trò | Tên, mô tả, model, version prompt |
| Instruction | Prompt hệ thống; ví dụ đầu vào và đầu ra |
| Công cụ | MCP tool, MCP resource, Input API được dùng; danh sách cấm |
| Dữ liệu | Các nhánh context được đọc; có được đọc `private` của người mà agent chạy thay không |
| Kết quả | Schema JSON ghi vào `ctx.agent.<id>` |
| Quyền | `ADVISORY` (chỉ gợi ý) hoặc `ROUTE` (được chọn cạnh, nhưng không ở task phê duyệt) |
| Vận hành | Timeout, số lần thử lại, khi lỗi thì làm gì; giới hạn chi phí cho mỗi lần chạy |

**Rule Actor**

| Nhóm | Trường |
|---|---|
| Logic | Bảng quyết định (các cột điều kiện → cột kết quả) hoặc Expression |
| Kết quả | Khoá context được ghi; nhãn kết quả dùng để định tuyến |
| Kiểm thử | Bảng ca kiểm thử: đầu vào mẫu → kết quả mong đợi |

**System Actor (role mặc định)**

| Nhóm | Trường |
|---|---|
| Định danh | Id `system`, role `system`; chỉ đọc, không xoá |
| Action API | Danh sách Action API do System sở hữu (ví dụ `create_leave`, `cancel_leave`, `post_timesheet`); chọn những cái dùng trong loại ticket này; ánh xạ context sang tham số |
| Danh tính | Tài khoản dịch vụ hệ thống |
| Đảo ngược | Action API của System dùng khi ticket bị huỷ |
| Input API | Nguồn đọc của hệ thống |

---

## 9. Form chung (Bước 3)

> Cập nhật 20/11/2026: thứ tự bước là Nguồn tạo → Actor → Form chung, để form phân quyền trường theo actor và điền sẵn từ `ctx.input` của nguồn tạo.

### 9.1 Bố cục màn hình

| Vùng | Nội dung |
|---|---|
| Thông tin cơ bản | Tên, mã, mẫu số ticket |
| Nguồn dữ liệu đọc (Read API) | Danh sách nguồn đổ dữ liệu về form, đặt **trước** form |
| Bảng loại trường | Kéo thả vào box, hoặc bấm để thêm vào box đang chọn |
| Canvas form chung | Các box, mỗi box là lưới 6 cột; trường rộng 1/1, 1/2 hoặc 1/3. Kéo để đổi thứ tự trường và box. "Xem như" một task để kiểm tra quyền. Hoàn tác (Ctrl+Z) |
| JSON | Cấu hình form dạng JSON, cập nhật theo thao tác |
| Drawer cấu hình | Mở khi bấm trường, "Cấu hình box" hoặc "Style form" |

### 9.2 Nguồn dữ liệu đọc (Read API)

| Thuộc tính | Mô tả |
|---|---|
| Mã nguồn | Ví dụ `leave_balance`. Kết quả lưu ở `ctx.source.<mã>` |
| Input API | Chọn từ màn Kết nối API và MCP |
| Tham số | Lấy từ context, ví dụ `employeeId={{context.actors.requester.id}}` |
| Thời điểm gọi | **Một lần khi tạo ticket** (chụp, cố định) · **Mỗi lần mở form** (luôn mới, có cache ngắn) · **Mỗi lần lưu form** |

Trường có thể ghi đè thời điểm gọi của nguồn (mục 9.4, tab Dữ liệu).

### 9.3 Loại trường

| Nhóm | Loại | Ghi chú |
|---|---|---|
| Bố cục | Box | Nhóm trường; có thể thu gọn; có thể **lặp** (nhiều dòng) |
| Hiển thị và dữ liệu | Text tĩnh, Ảnh tĩnh | Hướng dẫn, ảnh minh hoạ |
| | Biến `{{role.Name}}` | Thuộc tính actor, điền khi ticket chạy |
| | Biến `{{context.x}}` | Đọc một giá trị trong context, ví dụ `{{context.form.days}}`, `{{context.agent.risk_checker.risk}}`. Không đọc được `ctx.private` |
| | Dữ liệu Read API | Lấy theo đường dẫn trong phản hồi, ví dụ `$.remaining` |
| | Trường tính toán | Biểu thức trên `form`, `source`, `system`, `tasks` |
| Nhập liệu | Input text, đoạn văn, số, ngày, khoảng ngày | |
| Lựa chọn | Radio, checkbox, dropdown, multi-select, chọn nhân viên | |
| Media | Ảnh, audio, video, PDF/DOCX, chữ ký | Luôn quét virus, kiểm tra định dạng thật |

Trường hiển thị và dữ liệu chỉ có quyền **Ẩn** hoặc **Xem**.

### 9.4 Drawer cấu hình trường

Năm tab. Nội dung tab Ràng buộc đổi theo loại trường.

**Chung** (mọi loại): tên trường, khoá trong context (`ctx.form.<key>`), icon trước tên trường, gợi ý dưới trường, placeholder, độ rộng (1/1, 1/2, 1/3). Ảnh mặc định cho Ảnh tĩnh và Upload ảnh.

**Ràng buộc**

| Loại | Cấu hình |
|---|---|
| Input text | Độ dài tối thiểu, tối đa; regex pattern và thông báo khi sai; chuẩn hoá (trim, in hoa) |
| Đoạn văn | Độ dài tối thiểu, tối đa; số dòng hiển thị |
| Số | Nhỏ nhất, lớn nhất, bước, đơn vị |
| Ngày, khoảng ngày | Sớm nhất sau ngày tạo N ngày; khoảng tối đa; chặn ngày nghỉ theo lịch làm việc |
| Radio, dropdown | Danh sách lựa chọn (nhãn, giá trị lưu, mặc định); nguồn lựa chọn tĩnh hoặc Read API; cho phép "Khác" |
| Checkbox, multi-select | Như trên, thêm số lựa chọn tối thiểu và tối đa |
| Chọn nhân viên | Phạm vi (cùng đơn vị, toàn công ty); loại trừ requester |
| Ảnh | Dung lượng tối đa, định dạng, số tệp, chiều rộng tối thiểu |
| Audio | Dung lượng, định dạng, thời lượng tối đa, cho phép ghi âm trực tiếp |
| Video | Dung lượng, định dạng, thời lượng tối đa |
| PDF, DOCX | Dung lượng, định dạng, số tệp |
| Chữ ký | Đóng dấu thời gian và tên người ký |

**Dữ liệu**

| Loại trường | Cấu hình |
|---|---|
| Trường nhập | Giá trị ban đầu: để trống, từ context, hoặc từ Read API (kèm thời điểm lấy). Giá trị lưu vào `ctx.form.<key>` |
| Dữ liệu Read API | Nguồn, đường dẫn, thời điểm lấy: theo nguồn, **một lần khi tạo ticket**, hoặc **mỗi lần mở form** |
| Trường tính toán | Biểu thức; thời điểm tính mặc định: **khi xem**, **khi tạo ticket** hoặc **mỗi lần lưu form**; có thể đặt riêng theo task (người xem) |
| Biến context, biến role | Biểu thức, định dạng, giá trị khi chưa có |

**Quyền**: ma trận task × actor với Ẩn, Xem, Sửa, Bắt buộc. Thêm hai dòng: người theo dõi và artifact sau khi kết thúc.

**Style**: CSS cho trường. Áp dụng tương tự cho box và toàn form (mục 9.6).

### 9.5 Cấu hình form dạng JSON

Form lưu thành một JSON đi cùng version cấu hình ticket.

```json
{
  "schema": "hrm.form/1",
  "formId": "LEAVE_ANNUAL.form",
  "configVersion": "3.0.0",
  "style": "padding: 16px; gap: 16px",
  "sources": [
    { "id": "leave_balance", "api": "leave_balance",
      "params": "employeeId={{context.actors.requester.id}}", "fetch": "on_create" }
  ],
  "boxes": [
    { "id": "b_leave", "title": "Nội dung nghỉ", "icon": "cal", "style": "",
      "collapsible": false, "repeat": false,
      "fields": [
        { "id": "f_period", "type": "daterange", "label": "Khoảng ngày nghỉ", "key": "period",
          "icon": "cal", "width": "half", "help": "Đăng ký trước ít nhất 3 ngày",
          "constraints": { "minFromCreatedDays": 3, "maxSpanDays": 30, "excludeWeekends": true },
          "source": { "kind": "input", "prefill": "none" },
          "perm": { "T1": "Bắt buộc", "T2": "Sửa", "T3": "Xem", "WATCH": "Xem", "END": "Xem" } },
        { "id": "f_after", "type": "computed", "label": "Phép còn lại sau khi nghỉ", "key": "remaining_after",
          "source": { "kind": "computed", "expr": "source.leave_balance.remaining - form.days",
                      "computeAt": "on_view", "byTask": { "T3": "on_create" } },
          "perm": { "T1": "Xem", "T2": "Xem", "T3": "Xem", "WATCH": "Ẩn", "END": "Xem" } }
      ] }
  ]
}
```

Ảnh mặc định lưu ở kho tệp; JSON chỉ giữ mã tệp.

### 9.6 Style cho form, box, trường

- Chỉ cho phép thuộc tính: `color`, `background`, `background-color`, `border*`, `border-radius`, `padding`, `margin`, `gap`, `font-size`, `font-weight`, `font-style`, `text-align`, `line-height`.
- Giá trị nên dùng token (`var(--bg2)`). Cấm `url()`, `expression`, `javascript:`, `@import`, ký tự `< > { } \`.
- Thuộc tính bị loại được báo ngay trong drawer ("Sẽ bị loại khi phát hành").

### 9.7 Form version khi ticket chạy (ghi chú cho màn Ticket management)

- Mỗi lần **bất kỳ ai trong luồng bấm Lưu form**, hệ thống tạo một snapshot: v1, v2, …
- Snapshot gồm: số version, người lưu, task, thời điểm, giá trị các trường, giá trị trường tính toán tại lúc lưu, giá trị Read API đã dùng.
- Nút **"Lịch sử form"** mở danh sách snapshot; xem lại một bản hoặc so sánh hai bản (trường thay đổi được đánh dấu).
- Snapshot chỉ hiện trường mà người xem có quyền ở task hiện tại. Thông tin riêng không vào snapshot.
- Snapshot không sửa, không xoá. Khi ticket kết thúc, snapshot cuối là artifact.

### 9.8 ADR-01 · Sinh HTML form phía máy chủ khi lưu và phát hành

| | |
|---|---|
| Bối cảnh | Form do quản trị tự cấu hình: tên, gợi ý, text tĩnh, CSS, ảnh. JSON có thể bị sửa ngoài giao diện. Dựng form trực tiếp từ JSON ở trình duyệt có nguy cơ XSS và chèn CSS |
| Quyết định | Khi lưu nháp và khi phát hành, máy chủ: (1) kiểm tra JSON theo schema `hrm.form/1`; (2) sanitize mọi chuỗi (escape HTML), CSS theo allowlist, biểu thức theo ngữ pháp DSL; (3) kiểm tra tệp đính kèm (định dạng thật, virus); (4) sinh **HTML tĩnh** của form và lưu kèm version. Client chỉ hiển thị HTML đã sinh và gắn hành vi bằng script chung của hệ thống |
| Hệ quả | An toàn khi chưa biết form có bị sửa hay không; form hiển thị nhanh; mọi thay đổi form phải qua lưu hoặc phát hành; cần bộ test cho trình sinh HTML |
| Phương án bị loại | Dựng form từ JSON ở client (rủi ro XSS); cho phép CSS tự do (rủi ro chèn nội dung, phá giao diện) |

---

## 10. Tích hợp: Input API, Action API, MCP

### 10.1 Input API (đọc)

| Phần cấu hình | Nội dung |
|---|---|
| Endpoint | Method `GET`/`POST`, URL có biến `{{ctx.actors.requester.id}}` |
| Xác thực | Không, API key, OAuth2 client credentials, mTLS; khoá lưu trong kho bí mật |
| Tham số | Query, header, body template, lấy giá trị từ context |
| Phản hồi | Ánh xạ JSONPath sang `ctx.system.*`; schema kiểm tra |
| Cache | Thời gian sống; có làm mới khi task bắt đầu không |
| Lỗi | Hết thời gian chờ thì dùng giá trị cũ hay chặn task |

### 10.2 Action API (ghi)

| Yêu cầu | Cấu hình |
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

Tab Action API có thêm cột **Chủ sở hữu** (System, Role, Người) và **Chạy với danh tính**, có bộ lọc theo loại chủ sở hữu. Khi đăng ký Action API mới, bắt buộc chọn chủ sở hữu.

### 10.5 Quyền sở hữu Action API

**Quy tắc**

| # | Quy tắc |
|---|---|
| A1 | Mỗi Action API có **đúng một chủ sở hữu**: một **role**, một **người cụ thể**, hoặc **System** (role mặc định) |
| A2 | Chỉ actor là chủ sở hữu mới **gắn** được Action API: actor theo role gắn Action API của role đó; actor là người cụ thể gắn Action API của role và của chính người đó; System gắn Action API của System |
| A3 | Action API chỉ được **gọi** ở task của actor sở hữu (khi actor ra quyết định) hoặc ở End (khi ticket kết thúc, dùng danh tính của actor đã tham gia ticket) |
| A4 | Lời gọi chạy bằng **danh tính của chủ sở hữu** (bảng dưới). Log ghi: Action API, chủ sở hữu, người thực hiện, ticket, task |
| A5 | **Agent và Rule không sở hữu** Action API (giữ nguyên tắc P7 và P6) |
| A6 | **System** luôn có trong mọi cấu hình, không xoá được. Node System chỉ gọi Action API của System |
| A7 | Đổi role của actor thì Action API không còn thuộc role mới sẽ bị gỡ, kèm cảnh báo |
| A8 | Người cụ thể nghỉ việc hoặc thu hồi uỷ quyền: Action API của người đó ngừng hoạt động; C14 chặn phát hành version mới cho tới khi thay |

**Danh tính khi chạy**

| Chủ sở hữu | Danh tính | Ví dụ |
|---|---|---|
| System | Tài khoản dịch vụ hệ thống | `create_leave`, `cancel_leave`, `post_timesheet` |
| Role, dữ liệu dùng chung | Tài khoản dịch vụ của role, giới hạn quyền theo role | `hris.adjust_balance` (hr_ops), `budget.reserve_cover` (head_of_unit) |
| Role, dữ liệu cá nhân | OAuth uỷ quyền của **người đang giữ actor** khi ticket chạy | `outlook.set_auto_reply` (employee), `pm.reassign_tasks` (line_manager) |
| Người cụ thể | OAuth uỷ quyền của chính người đó | `payroll.approve_exception` (Phạm Thu Hà) |

**Khi người giữ actor chưa kết nối OAuth** (cấu hình cho từng Action API): yêu cầu kết nối trước khi bấm quyết định; hoặc bỏ qua và ghi chú vào ticket. Không chuyển sang danh tính khác.

**Cấu hình mẫu**

```json
{
  "id": "pm.reassign_tasks",
  "owner": { "kind": "role", "ref": "line_manager" },
  "identity": "delegated_oauth_of_actor_holder",
  "method": "POST",
  "url": "https://pm.internal/assignments/reassign",
  "idempotencyKey": "{{ticket.id}}:{{task.id}}",
  "onMissingConsent": "require_before_decision"
}
```

```yaml
actors:
  - { id: approver_l1, kind: user, role: line_manager, actions: [pm.reassign_tasks] }
  - { id: hr_lead, kind: user, person: u_009, role: hr_ops, actions: [payroll.approve_exception] }
  - { id: system, kind: system, role: system, default: true,
      actions: [create_leave, cancel_leave, post_timesheet] }
tasks:
  - { id: T2, actor: approver_l1, on_decision: { approve: [pm.reassign_tasks] } }
ends:
  - { id: completed, on_end: [ { action: outlook.set_auto_reply, as: requester } ] }
```

---

## 11. Thông báo, kênh, sensor, subscription (Bước 4)

Giữ mô hình v2 (tag, subscription ACT/INFORM, sensor, hook), bổ sung:

| Bổ sung | Mô tả |
|---|---|
| **Kênh** | Khai báo một lần: Teams (channel hoặc chat), email, in-app, webhook. Có mẫu tin cho từng kênh |
| **Hook theo task** | Khi task hoàn thành; khi chuyển tiếp sang actor hoặc task kế; định kỳ khi task còn mở |
| **Biến trong mẫu tin** | `{{ticket.id}}`, `{{task.name}}`, `{{approver_l1.Name}}`, `{{form.start}}` |
| **Tôn trọng quyền** | Nội dung tin chỉ chứa trường mà người nhận có quyền xem |

---

## 12. Bước 5 — Cấu hình luồng xử lý

1. **Chọn kiểu đồ thị:** Task Flow hoặc Actor Graph. Đổi kiểu sau khi đã vẽ thì hệ thống chuyển đổi, cảnh báo phần không chuyển được.
2. **Canvas:**
   - **Kéo thả** actor từ danh sách bước 2 (Actor) (hoặc loại task từ bảng công cụ) vào canvas để tạo node.
   - Kéo từ **cổng ra** của node sang node khác để tạo cạnh.
   - Thả cạnh vào khoảng trống thì mở menu tạo node mới nối luôn.
   - Chọn nhiều node để căn chỉnh, gom nhóm; **tự sắp xếp** theo lớp topo.
   - Thu phóng, bản đồ thu nhỏ, hoàn tác/làm lại.
   - Kiểm tra trực tiếp: cạnh tạo chu trình bị từ chối ngay, kèm thông báo.
3. **Cột thuộc tính** khi chọn node hoặc cạnh:
   - **Task:** actor thực hiện; trường form và quyền; khoá context ghi ra; quyết định; **Action API khi quyết định** (chỉ chọn trong Action API của actor); SLA; hook.
   - **End:** Action API khi ticket kết thúc, chọn actor đã tham gia và Action API của actor đó.
   - **System:** chỉ Action API của role `system`.
   - **Định tuyến:** `when/then` hoặc `switch`, có thể soạn bằng hàng điều kiện hoặc chế độ biểu thức.
   - **Song song:** chọn nhiều cạnh ra cùng lúc; chế độ hội tụ: tất cả, bất kỳ, N trên M.
4. **Hook thông báo:** chọn kênh đã khai ở bước 4.

## 13. Bước 6 — Mô phỏng

| Vùng | Nội dung |
|---|---|
| Đồ thị | Đúng kiểu đã chọn; node đang xử lý được tô sáng; node đã qua có dấu kiểm |
| Stepper | Thứ tự topo, như người dùng thật sẽ thấy |
| Form chung | Theo quyền của actor đang được "đóng vai" |
| Context | JSON theo dõi trực tiếp; xem lại theo từng revision |
| Điều khiển | Chọn "đóng vai" actor; chọn quyết định; giả lập phản hồi API (2xx, 4xx, 5xx, hết giờ); tua thời gian để kích hoạt sensor |
| Nhật ký | Sự kiện, tag, thông báo đã gửi, lời gọi API giả lập |

## 14. Bước 7 — Tổng kết và phát hành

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
| C11 | Có ít nhất một nguồn tạo; nguồn API và Webhook có cách lấy requester |
| C12 | Webhook có xác thực chữ ký và chống trùng sự kiện |
| C13 | Mọi ràng buộc tạo có thông báo và hành động khi vi phạm |
| C14 | Mọi Action API được gắn và gọi bởi đúng actor chủ sở hữu; danh tính chạy (tài khoản dịch vụ, OAuth uỷ quyền) còn hiệu lực |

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
