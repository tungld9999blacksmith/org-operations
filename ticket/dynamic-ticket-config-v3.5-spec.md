# Đặc tả cấu hình ticket động — Phiên bản 3.5

> Phiên bản tài liệu: 3.5 · 27/11/2026 · Trạng thái: Draft
> Nguồn ý tưởng: note `20.11.note.md`. Kế thừa: `dynamic-ticket-graph-config.md` (v2).
> Prototype đi kèm: `dynamic-ticket-flow-v3.5/`. Bản trước: `dynamic-ticket-config-v3.4-spec.md`.

## 0. Tóm tắt

Phiên bản 3 đổi trọng tâm từ "luồng duyệt" sang **"điều phối một bộ hồ sơ chung giữa nhiều bên"**:

- Mọi bên cùng làm việc trên **một Form chung**. Form chung đã được các bên thống nhất chính là **kết quả (artifact)** của ticket.
- Thông tin giữa các bước không truyền qua input/output của node. Mọi thứ được ghi vào **Context**, là một tài liệu JSON thay đổi theo thời gian.
- Có **2 kiểu cấu hình luồng**: **Task Flow** (đồ thị công việc, DAG) và **Actor Graph** (đồ thị các bên xử lý).
- Hệ thống **không quản lý dữ liệu của hệ thống khác**. Hệ thống chỉ ghi nhận, điều phối, và đọc/ghi sang bên ngoài qua **Input API**, **Action API** và **MCP**.
- Mỗi loại ticket có **danh sách version**. Chỉ version **Nháp** mới được sửa.

### Thay đổi trong 3.5 (27/11/2026)

| # | Thay đổi | Mục |
|---|---|---|
| 1 | **Mỗi loại ticket chỉ dùng một kiểu đồ thị**. Lần đầu vào bước Luồng xử lý, người cấu hình chọn Task Flow hoặc Actor Graph. Đổi kiểu thì xoá đồ thị hiện tại | 6.3, 12.1 |
| 2 | **Mẫu thông báo chỉ quy định**: nội dung, nguồn tham số (inject), đính kèm, người gửi (chủ thể), kênh (Email, Teams, Slack, SMS, Trong hệ thống…). **Không chứa người nhận** | 11.1 |
| 3 | **Người nhận và thời điểm gửi** chọn ở nơi dùng mẫu: tab **Thông báo** của node (bước 5), hook, subscription, sensor. Người nhận có thể là **bất kỳ ai**, không chỉ actor trong ticket | 11.4, 12.6 |
| 4 | Màn Thông báo: Kênh, Hook, Subscription, Sensor đều sửa bằng **drawer** | 11.5 |
| 5 | Kiểm tra C23, C24 viết lại; thêm C26 | 14 |

### Thay đổi trong 3.4 (26/11/2026)

| # | Thay đổi | Mục |
|---|---|---|
| 1 | **Mẫu thông báo (Notification)**: cấu hình gửi thông tin cuối cùng gồm người gửi, nội dung, kênh, người nhận, tham số, tệp đính kèm. Hook, sensor, subscription dùng lại mẫu | 11 |
| 2 | **Dữ liệu tệp trong context**: ảnh, video, audio, tài liệu được lưu ở kho tệp và **tham chiếu** từ context | 4.5 |
| 3 | **Context riêng của từng actor** (thay cho "thông tin riêng"): kho dữ liệu và tài liệu của riêng actor, nhập bằng upload hoặc Input API | 4.2, 8.2 |
| 4 | Màn ticket running có **Kho riêng** của actor | 16 |
| 5 | Thêm kiểm tra C23–C25 | 14 |

### Thay đổi trong 3.3 (26/11/2026)

| # | Thay đổi | Mục |
|---|---|---|
| 1 | **Cột thuộc tính ở bước Luồng xử lý chia 3 tab**: Tổng quan, Form làm việc (chỉ User Actor), Rẽ nhánh | 12.2 |
| 2 | **Form làm việc** (trước gọi là trường tác vụ): tab chỉ hiện bản xem trước; bấm "Chỉnh sửa form làm việc" mở drawer dựng form kéo thả, như Form chung | 12.3, 8.4 |
| 3 | **Node có alias**, dùng để rẽ nhánh và trong code | 12.2 |
| 4 | **Rẽ nhánh 2 cách**: Giao diện (một trường từ form làm việc, form chung, context, kết quả Action API của phiên) hoặc **Code C#** (hàm quyết định nhận đủ dữ liệu) | 12.4, 12.5 |
| 5 | Cấu hình rẽ nhánh **đi từ node đích**, rồi chọn giá trị; enum chọn nhiều, loại trừ lẫn nhau; số chọn khoảng hoặc giá trị; **kiểm tra xung đột giữa các nhánh**, **gộp trùng lặp trong một nhánh** | 12.4 |
| 6 | Thêm kiểm tra C20–C22 | 14 |

### Thay đổi trong 3.2 (25/11/2026)

| # | Thay đổi | Mục |
|---|---|---|
| 1 | **Context có lịch sử theo step-counter**: mỗi khoá lưu nhật ký `step → (actor, task, giá trị)`; actor chỉ thấy giá trị mới nhất | 4.1, 4.4 |
| 2 | **Rule Actor có 2 loại**: Lambda Expression (cây biểu thức, cấu hình bằng giao diện) và Method (viết C#). Rule có **kiểu trả về**; kiểu này dùng để rẽ nhánh | 8.3, ADR-02 |
| 3 | **Ánh xạ kết quả Rule** sang task (Task Flow) hoặc actor (Actor Graph) theo giá trị enum, khoảng số, tập giá trị; bắt buộc nhánh **Khác** | 6.6 |
| 4 | **Actor Graph cho phép cạnh hai chiều và chu trình**, đổi lại bắt buộc **điều kiện tiếp tục** và **giới hạn step**. Task Flow vẫn là DAG | 2 (P5), 6.2, 6.4 |
| 5 | **Cạnh** có tên, hướng, điều kiện; bấm vào cạnh để xem chi tiết | 6.5 |
| 6 | **Trường tác vụ** cho User và Agent Actor, nút **Gửi**; rẽ nhánh theo trường tác vụ, form chung hoặc context | 8.4 |
| 7 | **Action API trong task có 2 loại**: Hook khi gửi và Nút hành động. Agent được gắn Action API dạng Hook của chủ thể mà agent chạy thay | 10.5 (A5), 10.6 |
| 8 | Ghi chú cho **màn Ticket running**; thêm kiểm tra C15–C19 | 16, 14 |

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
| **Step-counter** | Bộ đếm của ticket, tăng 1 mỗi lần chuyển tiếp giữa task hoặc giữa actor. Là đồng hồ logic để đánh dấu lịch sử context |
| **Lambda Expression Rule** | Rule Actor cấu hình bằng cây biểu thức, không cần viết code |
| **Method Rule** | Rule Actor viết bằng C#, chạy trong sandbox |
| **Kiểu trả về** | Kiểu giá trị Rule Actor trả ra: `void`, `bool`, `enum`, `string`, `int`, `decimal`, `struct`. Dùng để rẽ nhánh |
| **Trường tác vụ** | Dữ liệu người xử lý nhập cho riêng task của mình (khác form chung), gửi bằng nút Gửi |
| **Cạnh** | Nối hai node, có tên, hướng, điều kiện. Actor Graph cho phép cạnh hai chiều |
| **Form làm việc** | Form riêng của người xử lý ở một task (trước gọi là trường tác vụ). Dựng bằng drawer như Form chung |
| **Mẫu thông báo (Notification)** | Cấu hình gửi thông tin cuối cùng: người gửi, nội dung có tham số, kênh, người nhận, đính kèm |
| **Tham chiếu tệp** | Giá trị trong context trỏ tới một tệp (ảnh, video, audio, tài liệu) ở kho tệp |
| **Context riêng (kho riêng)** | Kho dữ liệu và tài liệu của riêng một actor trong ticket |
| **Alias** | Tên ngắn, duy nhất của node (`manager_review`), dùng để rẽ nhánh và trong code |
| **Hàm quyết định** | Code C# `Route(RouteInput)` trả về alias của node kế |
| **Hook khi gửi / Nút hành động** | Hai cách dùng Action API trong task: tự gọi khi bấm Gửi, hoặc người dùng bấm nút riêng có xác nhận |

---

## 2. Nguyên tắc thiết kế

| # | Nguyên tắc |
|---|---|
| P1 | **Hệ thống là nơi điều phối, không phải nơi sở hữu dữ liệu.** Dữ liệu của hệ thống khác chỉ được đọc vào context khi cần cho ticket. Nếu lưu thì phải mã hoá |
| P2 | **Cấu hình mô tả mô hình, không mô tả người.** Config chỉ có actor theo role. Người cụ thể được xác định khi ticket chạy |
| P3 | **Một nguồn sự thật cho mỗi ticket:** Context. Mọi task đọc và ghi qua context. **Không ghi đè**: mỗi lần ghi thêm một dòng lịch sử theo step-counter; actor đọc giá trị mới nhất |
| P4 | **Kết quả là Form chung đã thống nhất.** Ticket kết thúc thì form chung được khoá thành artifact |
| P5 | **Không có vòng lặp vô hạn.** Task Flow là DAG, làm lại có giới hạn số lần. Actor Graph được có vòng nhưng bắt buộc có điều kiện tiếp tục và giới hạn step |
| P6 | **Ngôn ngữ mô tả đơn định.** Cùng một context thì cùng một quyết định. Expression và Rule (kể cả Method C#) không có tác dụng phụ |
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

Context là bộ dữ liệu dùng chung của một ticket. Mọi actor đọc và ghi qua context. Context **không phải một dictionary thông thường**: khi một actor ghi một khoá, giá trị cũ **không bị ghi đè** mà được giữ lại trong lịch sử của khoá đó, đánh dấu theo **step-counter** (mục 4.4). Actor chỉ nhìn thấy **giá trị mới nhất** của mỗi khoá, như ví dụ dưới.

**Góc nhìn của actor (giá trị mới nhất):**

```json
{
  "meta":    { "ticketId": "LEAVE-2026-000123", "type": "LEAVE_ANNUAL", "configVersion": "3.0.0", "rev": 7, "step": 9,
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
  "rules":   { "balance_rule": { "result": "HopLe" } },
  "files":   { "form.handover_doc": { "$file": "f_7c21", "kind": "doc", "name": "bien-ban-ban-giao.pdf" } },
  "private": { "approver_l1": "enc:v1:…" }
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
| `rules` | Engine, ghi kết quả trả về của Rule Actor | Mọi actor; dùng để rẽ nhánh |
| `files` | Hiển thị gộp các tham chiếu tệp; tệp nằm ở kho tệp (mục 4.5) | Theo quyền của khoá chứa tệp |
| `private` | Chủ sở hữu: upload, Input API, ghi tay (mục 4.2) | **Chỉ chủ sở hữu**, cùng Agent làm việc thay cho chính người đó |

### 4.2 Context riêng của actor

> Cập nhật 3.4: thay cho "thông tin riêng". Mỗi actor có một **context riêng** (kho riêng) trong ticket.

| Hạng mục | Quy định |
|---|---|
| Là gì | Kho dữ liệu làm việc của **riêng một actor**: ghi chú, giá trị tính toán, tài liệu, ảnh, audio… phục vụ việc của chính actor đó |
| Cấu trúc | Giống context chung: khoá → giá trị, **có lịch sử theo step** (mục 4.4). Giá trị có thể là JSON hoặc **tham chiếu tệp** (mục 4.5) |
| Nhập dữ liệu | **Upload** trên màn ticket running; **Input API** được cấp cho actor (ví dụ lịch dự án của quản lý); ghi tay ghi chú |
| Ai đọc | Chỉ chủ sở hữu. Agent chỉ đọc khi chạy **thay cho chính người đó** và người đó bật quyền. Rule, biểu thức rẽ nhánh, mẫu thông báo **không** đọc |
| Đưa sang context chung | Chỉ khi chủ sở hữu bấm **"Chia sẻ vào ticket"** một mục: hệ thống sao chép sang khoá chung (ví dụ `form.attachments`), ghi rõ ai chia sẻ, step nào. Không tự động |
| Mã hoá | Mỗi ticket một khoá dữ liệu (DEK); phần riêng của mỗi người mã hoá bằng khoá con, khoá con bọc bằng khoá của người đó (KEK). Quản trị viên không giải mã được |
| Giới hạn | Cấu hình theo actor: loại tệp cho phép, dung lượng tối đa mỗi tệp và tổng, thời gian giữ sau khi ticket kết thúc |
| Lưu vết | Chỉ ghi "actor X cập nhật kho riêng lúc T, khoá K", không ghi nội dung |
| Câu hỏi mở | Người nghỉ việc thì kho riêng xử lý thế nào: xoá, hay chuyển cho người kế nhiệm? |

```text
private.approver_l1 = {
  "note.handover_talk": { 3: ("approver_l1", "T2", "Đã trao đổi miệng với An về bàn giao") },
  "file.project_plan":  { 3: ("approver_l1", "T2", file_ref("doc", "ke-hoach-du-an.pdf")) },
  "import.deadlines":   { 3: ("approver_l1", "T2", { "source": "input-api:project_deadlines", "items": 4 }) }
}
```

### 4.3 Artifact

Khi ticket tới End, `form` được khoá và xuất thành artifact gồm:
- JSON đóng băng của form chung.
- Bản PDF đọc được.
- Mã băm SHA-256.
- Danh sách xác nhận của từng bên: ai, quyết định gì, lúc nào.

Artifact là thứ đem đi đối soát và kiểm tra. Context đầy đủ được giữ theo chính sách lưu trữ.

### 4.4 Lưu trữ nội bộ: lịch sử theo step-counter

**Step-counter** là bộ đếm của ticket, bắt đầu từ 0 khi tạo và **tăng 1 mỗi lần chuyển tiếp**: từ task này sang task khác (Task Flow), từ actor này sang actor khác (Actor Graph), hoặc khi mở lại task (Sửa lại). Hai nhánh song song cũng nhận hai step khác nhau, vì bộ đếm tăng theo thứ tự chuyển tiếp thực tế. Step-counter đóng vai trò đồng hồ logic của ticket. Giá trị hiện tại đọc được qua `ctx.step`.

Mỗi khoá trong context được lưu nội bộ là một **nhật ký cập nhật**:

- **Khoá** của nhật ký: step-counter tại lúc ghi.
- **Giá trị** của nhật ký: bộ `(actor_id, task_id, value)`. `task_id` chỉ có khi cấu hình là Task Flow; với Actor Graph là `null` hoặc id của cạnh vào.

```text
"form.days": {
    1: ("requester",   "T1",  3),
    4: ("approver_l1", "T2",  2),      # quản lý sửa số ngày
},
"rules.balance_rule.result": {
    2: ("balance_rule", "R1", "HopLe"),
    6: ("balance_rule", "R1", "HopLe")   # chạy lại sau khi requester gửi lại
},
"tasks.T2.decision": {
    4: ("approver_l1", "T2", "approve")
}
```

| Thao tác | Ý nghĩa |
|---|---|
| `get(key)` | Giá trị ở step lớn nhất. Đây là thao tác duy nhất actor, form, biểu thức dùng mặc định |
| `history(key)` | Toàn bộ nhật ký của khoá, theo thứ tự step |
| `at(key, step)` | Giá trị tại một step (giá trị ở step lớn nhất ≤ step đó) |
| `put(key, value)` | Thêm một dòng vào nhật ký tại step hiện tại. Không có thao tác sửa hay xoá |

**Quy tắc:**
- Trong cùng một step, cùng actor ghi một khoá nhiều lần thì giữ lần ghi cuối của step đó.
- Hai nhánh song song **không được ghi cùng một khoá** (kiểm tra C19 khi phát hành).
- Nhánh `private` không nằm trong kho này; vẫn mã hoá riêng theo người (mục 4.2).
- Form version (mục 9.7) là ảnh chụp các khoá `form.*` tại step mà người dùng bấm Lưu.
- Method Rule đọc được `history` và `at` để tính toán theo lịch sử (ví dụ số lần quản lý đã yêu cầu bổ sung).

### 4.5 Dữ liệu tệp trong context

Context chung và context riêng có thể chứa **tệp**. Tệp không nằm trong JSON của context; context chỉ giữ **tham chiếu tệp**. Tệp được lưu ở kho tệp, mã hoá, quét virus khi nhận.

| Loại | Định dạng | Ví dụ dùng |
|---|---|---|
| `image` | png, jpg, webp, heic | Ảnh giấy khám bệnh, ảnh hiện trường |
| `video` | mp4, mov | Video hướng dẫn bàn giao |
| `audio` | mp3, m4a, wav | Ghi âm giải trình |
| `doc` | pdf, docx, xlsx, pptx | Biên bản bàn giao, kế hoạch dự án |

**Tham chiếu tệp:**

```json
"form.handover_doc": {
  "$file": "f_7c21",
  "kind": "doc",
  "name": "bien-ban-ban-giao.pdf",
  "mime": "application/pdf",
  "size": 482113,
  "sha256": "9b1e…",
  "uploadedBy": "requester",
  "step": 1,
  "scan": "clean"
}
```

| Quy tắc | Mô tả |
|---|---|
| Lịch sử | Thay tệp là thêm một dòng mới theo step (mục 4.4); bản cũ vẫn xem được |
| Quyền | Theo quyền của khoá chứa tham chiếu: trường form chung theo quyền trường; context riêng chỉ chủ sở hữu |
| Dùng ở đâu | Hiển thị trên form; đính kèm mẫu thông báo (mục 11.3); truyền cho Action API (gửi link tải có hạn) |
| Không dùng | Rule và biểu thức chỉ đọc được **thuộc tính** tệp (`kind`, `size`, `name`), không đọc nội dung |
| Artifact | Khi ticket kết thúc, các tệp được tham chiếu từ `form` được khoá cùng artifact, kèm mã băm |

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
| **Chọn task kế** | Theo nguồn quyết định của task: kết quả Rule, trường tác vụ, người dùng chọn, hoặc form chung/context (mục 6.6). Không khớp thì đi nhánh **Khác** |

**Hiển thị khi xử lý ticket thật:**
- Màn xử lý là một **stepper** theo **thứ tự topo** của DAG. Mỗi bước là một task kèm người xử lý.
- Phía trên có một **hàng điều hướng thu gọn của DAG**, để người dùng nhảy xem từng task, kể cả task ở nhánh song song.
- Mọi người tham gia xem được các bước và kết quả, theo quyền xem từng trường.
- Bước ở nhánh **không được chọn** hiển thị mờ, ghi "Bỏ qua".

```mermaid
flowchart LR
    S(("Start<br/>Nhân viên")) --> T1["T1 · Nhân viên điền đơn"]
    T1 --> R1["R1 · Rule balance_rule<br/>trả về enum"]
    R1 -->|"HopLe"| T2["T2 · Quản lý duyệt"]
    R1 -->|"Khác"| E0(("End · Từ chối tự động"))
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
| **Node** | Một **actor**: User (theo role hoặc người cụ thể), Agent, Rule, System. Không có node điều kiện |
| **Cạnh vào** | Mỗi cạnh vào một actor xác định **task mà actor đó làm** khi được chuyển tới bằng cạnh này. Một actor có thể có nhiều cạnh vào, tức là nhiều task khác nhau |
| **Cạnh hai chiều** | Được phép trong Actor Graph, ví dụ Quản lý ⇄ Nhân viên (yêu cầu bổ sung, gửi lại). Mỗi chiều có tên và điều kiện riêng |
| **Logic đi ra** | Mỗi actor có một **bộ định tuyến** dựa trên kết quả Rule, trường tác vụ, form chung hoặc context (mục 6.6) |
| **Điều kiện tiếp tục** | Biểu thức trên context, kiểm tra **trước mỗi lần chuyển tiếp**. Sai thì đi tới node dừng (End) đã chỉ định |
| **Giới hạn step** | Số step tối đa của ticket. Chạm giới hạn thì đi tới End "Vượt giới hạn" |

```mermaid
flowchart LR
    S(("Start")) -->|"e1 · tạo đơn"| EMP["Nhân viên<br/>User · employee"]
    EMP -->|"e2 · nộp đơn"| RULE["balance_rule<br/>Rule · enum"]
    RULE -->|"e3 · HopLe"| MGR["Quản lý<br/>User · line_manager"]
    RULE -->|"Khác"| END0(("End · Từ chối tự động"))
    MGR <-->|"e4 · yêu cầu bổ sung / gửi lại"| EMP
    MGR -->|"e5 · days > 5"| HEAD["Trưởng BP<br/>User · head_of_unit"]
    MGR -->|"e6 · duyệt"| SYS["system<br/>System"]
    MGR -->|"e7 · từ chối"| END1(("End · Từ chối"))
    HEAD -->|"e8 · duyệt"| SYS
    HEAD -->|"e9 · từ chối"| END1
    SYS --> END2(("End · Hoàn thành"))
```

Điều kiện tiếp tục của ví dụ: `count(history("tasks.MGR.decision"), "need_info") < 3 and ctx.step < 30`. Sai thì đi tới End "Đóng, quá số lần bổ sung".

**Hiển thị khi chạy:** Actor Graph có thể có vòng, nên màn ticket running hiển thị **dòng thời gian theo step-counter** (mỗi step là một lượt xử lý), không dùng thứ tự topo.

### 6.3 Khi nào dùng kiểu nào

| Tiêu chí | Task Flow | Actor Graph |
|---|---|---|
| Người cấu hình nghĩ theo | **Công việc**: làm gì trước, gì sau | **Bên tham gia**: ai chuyển cho ai |
| Hợp với | Quy trình nhiều bước, cùng một người làm nhiều task (onboarding, hợp đồng) | Quy trình duyệt nhiều cấp, ít task cho mỗi người (nghỉ phép, OT) |
| Điều kiện rẽ nhánh nằm ở | Cạnh (quyết định + điều kiện) | Bộ định tuyến của actor (`when`/`switch`) |
| Vòng lặp | Không (DAG), làm lại bằng Sửa lại | Có, bắt buộc điều kiện tiếp tục và giới hạn step |
| Hiển thị khi chạy | Stepper theo thứ tự topo | Dòng thời gian theo step-counter |

**Đề xuất (cập nhật 3.2):** engine chạy **một mô hình máy trạng thái có step-counter**. Task Flow là trường hợp đặc biệt không có chu trình, chạy được ngay. Actor Graph chạy trực tiếp trên máy trạng thái, có thêm điều kiện tiếp tục và giới hạn step. Hai kiểu dùng chung context, bộ kiểm tra, màn mô phỏng.

**Quy tắc (cập nhật 3.5): mỗi loại ticket chỉ dùng một kiểu đồ thị.**
- Lần đầu vào bước Luồng xử lý, màn hiện **hộp chọn kiểu**: Task Flow hoặc Actor Graph, kèm mô tả và trường hợp nên dùng. Chưa chọn thì chưa vẽ được.
- Sau khi chọn, thanh trên chỉ hiện kiểu đã chọn và nút **Đổi kiểu đồ thị**. Đổi kiểu cần xác nhận và **xoá đồ thị hiện tại** (node, cạnh, rẽ nhánh, thông báo gắn với node); form làm việc của actor được giữ. Chỉ đổi được khi version là Nháp.
- Kiểu đồ thị lưu cùng version cấu hình; mô phỏng và ticket chạy theo đúng kiểu đó.

### 6.4 Vòng lặp: DAG ở Task Flow, vòng có giới hạn ở Actor Graph

| Kiểu | Quy tắc vòng lặp |
|---|---|
| **Task Flow** | Bắt buộc DAG. Trả về làm lại bằng **hành động Sửa lại**: mở lại một task đã xong, tối đa N lần, tạo revision mới. Kiểm tra chu trình bằng sắp xếp topo khi lưu |
| **Actor Graph** | Cho phép cạnh hai chiều và chu trình. Bắt buộc có **điều kiện tiếp tục** và **giới hạn step**. Mỗi chu trình phải có ít nhất một cạnh ra khỏi vòng tới End. Không có hai điều kiện này thì không lưu được |

Cả hai cách đều thoả nguyên tắc P5: không có vòng lặp vô hạn.

### 6.5 Cạnh

| Thuộc tính | Mô tả |
|---|---|
| Id | Tự sinh (`e4`) |
| **Tên** | Người cấu hình nhập ngay khi nối hai node, ví dụ "yêu cầu bổ sung". Tên hiện trên canvas, trong nhật ký và trên màn ticket running |
| Từ, Đến | Node nguồn và node đích |
| **Hướng** | Một chiều. Riêng Actor Graph cho phép **hai chiều**: lưu thành hai cạnh liên kết, mỗi chiều có tên và điều kiện riêng |
| Điều kiện | Giá trị ánh xạ từ kết quả Rule, giá trị trường tác vụ, hoặc biểu thức trên context (mục 6.6) |
| Ưu tiên | Thứ tự xét khi nhiều cạnh cùng khớp |
| Hook | Thông báo khi đi qua cạnh |

**Thao tác trên canvas:**
- Kéo từ cổng ra của node sang node đích, hoặc bật chế độ "Nối cạnh" rồi bấm lần lượt hai node. Hộp nhỏ hiện ra để nhập tên, chọn hướng, chọn điều kiện.
- **Bấm vào một cạnh** để mở chi tiết ở cột thuộc tính: từ node nào đến node nào, tên, hướng, điều kiện rẽ nhánh, ưu tiên, hook.
- Dưới canvas có **bảng danh sách cạnh** (tên, từ, đến, điều kiện), bấm một dòng thì chọn cạnh trên canvas.

### 6.6 Rẽ nhánh

> Cập nhật 3.3: giao diện cấu hình chi tiết ở mục 12.4 (giao diện) và 12.5 (Code C#).

Mỗi node có một **nguồn quyết định** và một **bảng ánh xạ** từ giá trị sang node kế.

| Nguồn quyết định | Dùng khi | Ví dụ |
|---|---|---|
| **Kết quả Rule Actor** | Node là Rule | `balance_rule` trả `HopLe` → Quản lý |
| **Trường tác vụ** | User hoặc Agent nhập lựa chọn ở task | Nút "Duyệt / Từ chối / Yêu cầu bổ sung" |
| **Người dùng chọn actor kế** | Trường tác vụ kiểu "Chọn actor kế" | "Chuyển cho: Trưởng BP hoặc HR Lead" |
| **Form chung hoặc context** | Không cần người dùng chọn gì thêm | `form.days > 5` → Trưởng BP |

**Bảng ánh xạ theo kiểu giá trị:**

| Kiểu | Cách ánh xạ | Ví dụ |
|---|---|---|
| `bool` | Đúng → node A; Sai → node B | `true` → Quản lý |
| `enum` | Mỗi giá trị (hoặc nhóm giá trị) → một node | `HopLe` → Quản lý; `CanHRXacNhan` → HR Lead |
| `int`, `decimal` | **Khoảng** `[a, b)` hoặc **tập giá trị** `{1, 2, 3}` → node. Khoảng không được chồng lấn | `[0, 0.3)` → Quản lý; `[0.3, 0.7)` → Trưởng BP; `[0.7, 1]` → HR Lead |
| `string` | Bằng, thuộc tập, khớp mẫu → node | `in {"annual", "sick"}` → Quản lý |
| `struct` | Chọn một trường của struct, rồi ánh xạ theo kiểu của trường đó | `result.risk` |
| `void` | Một cạnh ra duy nhất | — |
| **Khác** | Bắt buộc. Mọi giá trị không khớp dòng nào → một node, mặc định End | Khác → End "Từ chối tự động" |

**Task Flow:** ánh xạ tới **task node** hoặc **End**.
**Actor Graph:** ánh xạ tới **actor** hoặc **End**. Trước khi đi theo ánh xạ, engine kiểm tra **điều kiện tiếp tục** của đồ thị (mục 6.2); có thể đặt thêm điều kiện riêng cho từng actor. Kết quả của Rule được ghi vào `rules.<id>.result` **theo step-counter**, nên một Rule chạy nhiều lần trong vòng vẫn giữ được kết quả của từng lần.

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
| **Rule Actor** | Hàm đơn định, không cần người: **Lambda Expression** (cây biểu thức) hoặc **Method** (C#). Có kiểu trả về để rẽ nhánh (mục 8.3) | `balance_rule` |
| **System Actor** | **Role mặc định `system`**, luôn có trong mọi cấu hình, không xoá được. Sở hữu tập Action API của hệ thống, chạy bằng tài khoản dịch vụ hệ thống | `system` |

### 8.2 Drawer cấu hình chi tiết

**User Actor**

| Nhóm | Trường |
|---|---|
| Trường tác vụ, rẽ nhánh | Cấu hình theo task ở bước Luồng xử lý (mục 8.4) |
| Định danh | Tên hiển thị, id (`approver_l1`), mô tả |
| Actor là | **Một role** (người được xác định khi ticket chạy) hoặc **một người cụ thể** (ví dụ HR Lead Phạm Thu Hà) |
| Giải quyết người | Role; quan hệ với người khác trong ticket (quản lý của `requester`); phạm vi (pháp nhân, đơn vị); khi không tìm được thì dùng ai. Với người cụ thể: chọn người, người dự phòng |
| **Action API** | Danh sách Action API mà role (và người, nếu actor là người cụ thể) sở hữu; chọn cái dùng trong loại ticket này. Đổi role thì danh sách đổi theo (A7). Thời điểm gọi chọn ở bước Luồng xử lý |
| Uỷ quyền | Cho phép uỷ quyền không; thời hạn tối đa |
| Kênh làm việc | Web, Teams, email; có cho duyệt nhanh trên Teams không |
| Nguồn dữ liệu vào | Upload file (loại, dung lượng tối đa); Input API gắn với role; **API token cho hệ thống ngoài** gửi dữ liệu vào ticket thay mặt actor này |
| **Kho riêng (context riêng)** | Bật/tắt; loại tệp cho phép (ảnh, video, audio, tài liệu); dung lượng tối đa mỗi tệp và tổng; **Input API được nhập vào kho riêng**; cho phép "Chia sẻ vào ticket"; thời gian giữ sau khi kết thúc |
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
| Trường tác vụ | Trường được điền từ kết quả agent (mục 8.4) |
| Action API | Chỉ dạng Hook, của chủ thể agent chạy thay (mục 10.6) |
| Chạy thay | System hoặc một User Actor; quyết định danh tính khi gọi Action API |

**Rule Actor**: xem mục 8.3.

**System Actor (role mặc định)**

| Nhóm | Trường |
|---|---|
| Định danh | Id `system`, role `system`; chỉ đọc, không xoá |
| Action API | Danh sách Action API do System sở hữu (ví dụ `create_leave`, `cancel_leave`, `post_timesheet`); chọn những cái dùng trong loại ticket này; ánh xạ context sang tham số |
| Danh tính | Tài khoản dịch vụ hệ thống |
| Đảo ngược | Action API của System dùng khi ticket bị huỷ |
| Input API | Nguồn đọc của hệ thống |

### 8.3 Rule Actor

Rule Actor là một **hàm**: đọc context (giá trị mới nhất, có thể đọc lịch sử), **không có input riêng**, **không có tác dụng phụ**, và **trả về một giá trị**. Engine ghi giá trị trả về vào `rules.<id>.result` tại step hiện tại. Kiểu trả về quyết định cách rẽ nhánh ở bước Luồng xử lý (mục 6.6).

#### 8.3.1 Hai loại Rule Actor

| Loại | Dùng khi | Cấu hình bằng |
|---|---|---|
| **Lambda Expression** | Logic là một biểu thức: so sánh, kết hợp điều kiện, tính toán đơn giản, chọn giá trị theo trường hợp | Giao diện **cây biểu thức**, không cần viết code |
| **Method** | Cần duyệt dữ liệu, tạo biến trung gian, vòng lặp, gọi hàm phức tạp, đọc lịch sử context | Viết **C#** trong editor, chạy trong sandbox (ADR-02) |

#### 8.3.2 Kiểu trả về

Chọn **trước** khi soạn logic. Giao diện soạn đổi theo kiểu trả về.

| Kiểu | Khai báo thêm | Dùng để rẽ nhánh |
|---|---|---|
| `void` | — | Không rẽ nhánh; chỉ có một cạnh ra. Dùng khi Rule chỉ để kiểm tra và báo lỗi |
| `bool` | — | Đúng / Sai |
| `enum` | Tên enum và danh sách giá trị, ví dụ `KetQuaSoDu { HopLe, ThieuSoDu, CanHRXacNhan }` | Mỗi giá trị → một node |
| `string` | Độ dài tối đa (tuỳ chọn) | Bằng, thuộc tập, khớp mẫu |
| `int` | Khoảng hợp lệ (tuỳ chọn) | Khoảng, tập giá trị |
| `decimal` | Số chữ số thập phân | Khoảng |
| `struct` | Danh sách trường, mỗi trường một kiểu ở trên, ví dụ `{ risk: decimal, level: enum, reason: string }` | Chọn một trường để rẽ nhánh; các trường khác lưu vào context để task sau dùng |

#### 8.3.3 Lambda Expression: giao diện cây biểu thức

Bố cục drawer (rộng hơn drawer thường, khoảng 720 px):

```text
┌ Rule Actor: balance_rule ─────────────────────────────────────────────┐
│ Loại:  [Lambda Expression] [Method C#]                                │
│ Kiểu trả về: [enum ▾]  KetQuaSoDu { HopLe, ThieuSoDu, CanHRXacNhan } │
├───────────────────────────────────────────────────────────────────────┤
│ Trường hợp (xét từ trên xuống, khớp dòng đầu tiên)                    │
│ 1 ┌ TẤT CẢ đúng ─────────────────────────────────────┐ → [HopLe ▾]    │
│   │ [ctx.system.leave_balance] [≥] [ctx.form.days]   │                │
│   │ [ctx.form.days]            [≤] [10]              │                │
│   │ + Điều kiện   + Nhóm                             │                │
│   └──────────────────────────────────────────────────┘                │
│ 2 ┌ MỘT TRONG đúng ──────────────────────────────────┐ → [CanHRXacNhan]│
│   │ [ctx.form.days] [>] [10]                         │                │
│   │ [ctx.form.leave_type] [=] ["unpaid"]             │                │
│   └──────────────────────────────────────────────────┘                │
│ Mặc định                                             → [ThieuSoDu ▾]  │
├───────────────────────────────────────────────────────────────────────┤
│ Xem dạng text:                                                        │
│ ctx => (bal >= days && days <= 10) ? HopLe                            │
│      : (days > 10 || type == "unpaid") ? CanHRXacNhan : ThieuSoDu     │
├───────────────────────────────────────────────────────────────────────┤
│ Chạy thử: context mẫu [Ca 1 ▾]  → Kết quả: HopLe ✓ (mong đợi HopLe)   │
└───────────────────────────────────────────────────────────────────────┘
```

**Editor theo kiểu trả về:**

| Kiểu trả về | Giao diện soạn |
|---|---|
| `bool` | **Một cây điều kiện**. Gốc là Nhóm (Tất cả đúng / Một trong đúng / Không đúng), bên trong là các điều kiện so sánh hoặc nhóm con |
| `enum` | **Danh sách trường hợp** có thứ tự. Mỗi trường hợp là một cây điều kiện → một giá trị enum. Dòng cuối **Mặc định** bắt buộc |
| `int`, `decimal` | **Cây tính toán**: toán hạng (trường context, hằng số, hàm) nối bằng phép toán. Có thể thêm danh sách trường hợp để trả giá trị khác nhau theo điều kiện |
| `string` | Mẫu chuỗi có chèn biến, hoặc danh sách trường hợp → chuỗi |
| `struct` | Mỗi trường của struct có một editor riêng theo kiểu của trường |
| `void` | Một cây điều kiện "phải đúng"; sai thì Rule báo lỗi kèm thông báo đã cấu hình |

**Các loại node trong cây:**

| Node | Ý nghĩa | Giao diện |
|---|---|---|
| **Nhóm logic** | `AndAlso`, `OrElse`, `Not` | Khung có tiêu đề "Tất cả đúng / Một trong đúng / Không đúng", chứa node con; đổi loại bằng menu |
| **So sánh** (BinaryExpression) | Vế trái, phép so sánh, vế phải | 3 ô: chọn trường, chọn phép (`= ≠ > ≥ < ≤ thuộc ∉ trong khoảng chứa khớp mẫu`), nhập vế phải |
| **Số học** | `+ − × ÷ %`, `min`, `max`, `round` | Khối lồng nhau, có ngoặc hiển thị rõ |
| **Hàm** | `working_days`, `count`, `sum`, `len`, `now`, `has_tag`, `history_count` | Chọn hàm, điền tham số |
| **Toán hạng** | Trường context, hằng số, `ctx.step` | Ô chọn trường dạng cây (`form`, `system`, `tasks`, `rules`…), hoặc ô nhập hằng số |
| **Điều kiện** | `if … then … else` | Dùng trong cây tính toán |

**Vế phải của so sánh** được chọn 1 trong 3: **giá trị cố định**, **trường khác**, hoặc **biểu thức**. Ô nhập giá trị cố định đổi theo kiểu của vế trái:

| Kiểu vế trái | Ô nhập giá trị |
|---|---|
| `bool` | Công tắc Đúng / Sai |
| Số | Ô số, có đơn vị nếu trường có đơn vị |
| Ngày | Chọn ngày dd/mm/yyyy, hoặc mốc tương đối (`hôm nay + 3 ngày`) |
| Enum hoặc trường lựa chọn | Dropdown các giá trị hợp lệ |
| Chuỗi | Ô văn bản; với "thuộc" là danh sách nhiều giá trị |

**Hỗ trợ khi soạn:** kéo thả để đổi thứ tự trường hợp và node; kiểm tra kiểu ngay khi chọn (ví dụ không cho so sánh ngày với số); xem dạng text lambda chỉ đọc; **bảng ca kiểm thử** (context mẫu → kết quả mong đợi) chạy được ngay trong drawer.

**Lưu dạng JSON (cây biểu thức):**

```json
{
  "kind": "lambda",
  "returns": { "type": "enum", "name": "KetQuaSoDu", "values": ["HopLe", "ThieuSoDu", "CanHRXacNhan"] },
  "cases": [
    { "when": { "op": "and", "args": [
        { "op": ">=", "left": { "field": "system.leave_balance" }, "right": { "field": "form.days" } },
        { "op": "<=", "left": { "field": "form.days" }, "right": { "const": 10 } } ] },
      "then": "HopLe" },
    { "when": { "op": "or", "args": [
        { "op": ">", "left": { "field": "form.days" }, "right": { "const": 10 } },
        { "op": "=", "left": { "field": "form.leave_type" }, "right": { "const": "unpaid" } } ] },
      "then": "CanHRXacNhan" }
  ],
  "default": "ThieuSoDu"
}
```

#### 8.3.4 Method Rule Actor (C#)

Editor code có tô màu, gợi ý, báo lỗi biên dịch ngay. Chữ ký hàm được sinh từ kiểu trả về đã chọn; người cấu hình chỉ viết thân hàm.

```csharp
// Sinh tự động từ kiểu trả về: struct RiskResult { decimal Risk; RiskLevel Level; string Reason; }
public sealed class RiskScoreRule : IRule<RiskResult>
{
    public RiskResult Run(IRuleContext ctx)
    {
        var period   = ctx.Get<DateRange>("form.period");
        var absences = ctx.Get<List<Absence>>("system.team_absences");
        var needInfo = ctx.History<string>("tasks.MGR.decision").Count(x => x.Value == "need_info");

        decimal risk = 0m;
        foreach (var day in period.WorkingDays(ctx.Calendar))
        {
            var absentSameDay = absences.Count(a => a.Covers(day));
            if (absentSameDay >= 2) risk += 0.15m;
        }
        risk += needInfo * 0.1m;
        risk = Math.Min(risk, 1m);

        var level = risk >= 0.7m ? RiskLevel.High : risk >= 0.3m ? RiskLevel.Medium : RiskLevel.Low;
        return new RiskResult(risk, level, $"{absences.Count} người vắng trùng; {needInfo} lần bổ sung");
    }
}
```

| Hạng mục | Quy định |
|---|---|
| API được dùng | `ctx.Get<T>(key)`, `ctx.History<T>(key)`, `ctx.At<T>(key, step)`, `ctx.Step`, `ctx.Now`, `ctx.Calendar`; LINQ; `System.Math`; kiểu dữ liệu cơ bản; các hàm DSL (`WorkingDays`…) |
| Bị cấm | Đọc/ghi file, mạng, reflection, luồng, `DateTime.Now`, `Random`, biến static, gọi Action API, đọc `ctx.private` |
| Giới hạn chạy | Thời gian 200 ms, bộ nhớ 32 MB, số câu lệnh tối đa; vượt thì Rule lỗi |
| Khi Rule lỗi | Đi theo nhánh "Khi lỗi" đã cấu hình (mặc định End "Lỗi hệ thống") và ghi log |
| Kiểm thử | Bảng ca kiểm thử bắt buộc, tối thiểu 3 ca, chạy khi lưu và khi phát hành |
| Version | Code lưu cùng version cấu hình; xem khác biệt giữa hai version |

#### 8.3.5 Cấu hình Rule Actor trong drawer

| Nhóm | Trường |
|---|---|
| Định danh | Tên, id, mô tả |
| Loại | Lambda Expression hoặc Method (C#) |
| Kiểu trả về | Kiểu, khai báo enum hoặc struct |
| Logic | Cây biểu thức hoặc code C# |
| Kết quả | Ghi vào `rules.<id>.result` theo step (cố định, không đổi được) |
| Khi lỗi | Node đi tới khi Rule lỗi hoặc quá giờ |
| Kiểm thử | Bảng ca: context mẫu → kết quả mong đợi; nút Chạy thử |

### 8.4 Form làm việc (trường tác vụ) và rẽ nhánh của User Actor và Agent Actor

> Cập nhật 3.3: "trường tác vụ" gọi là **Form làm việc**, cấu hình ở tab Form làm việc (mục 12.3); rẽ nhánh cấu hình ở tab Rẽ nhánh (mục 12.4, 12.5).


**Trường tác vụ** là dữ liệu người xử lý nhập **cho riêng task của mình** (khác với form chung dùng cho mọi bên). Người cấu hình chọn trường nào xuất hiện ở task nào.

| Loại trường | Ví dụ |
|---|---|
| Văn bản, đoạn văn | Ghi chú của người duyệt |
| Số, ngày | Số ngày được duyệt |
| Radio, dropdown, multi-select | Mức độ ưu tiên |
| **Checkbox xác nhận** | "Tôi xác nhận đã bàn giao xong" |
| **Nhóm nút** | "Duyệt / Từ chối / Yêu cầu bổ sung". Bấm một nút là chọn giá trị và gửi luôn |
| **Chọn actor kế** | "Chuyển cho: Trưởng BP / HR Lead". Danh sách lấy từ các cạnh ra của node |
| File | Biên bản bàn giao |

**Nút Gửi trên màn ticket running.** Khi bấm Gửi, theo thứ tự:
1. Kiểm tra trường bắt buộc và ràng buộc.
2. Chạy các **Action API dạng Hook** của task (mục 10.6). Hook lỗi thì chặn gửi hoặc vẫn gửi, theo cấu hình.
3. Ghi trường tác vụ vào `tasks.<task_id>.<field>` và các trường form chung đã sửa vào `form.*`, tại step hiện tại.
4. Đánh giá rẽ nhánh (mục 6.6), kiểm tra điều kiện tiếp tục (Actor Graph).
5. Tăng step-counter, chuyển tới node kế.

**Agent Actor** dùng cùng cơ chế: trường tác vụ của agent được điền từ kết quả agent (schema đầu ra); agent "gửi" tự động khi chạy xong. Agent ADVISORY không được là nguồn quyết định của task phê duyệt (P7).

**Ví dụ cấu hình rẽ nhánh theo nghiệp vụ:**

| Tình huống | Trường tác vụ | Ánh xạ |
|---|---|---|
| Quản lý duyệt | Nhóm nút `decision`: Duyệt, Từ chối, Yêu cầu bổ sung | `approve` → (theo `form.days`) Trưởng BP hoặc System; `reject` → End Từ chối; `need_info` → Nhân viên |
| Quản lý tự chọn người duyệt tiếp | Chọn actor kế `next`: Trưởng BP, HR Lead | Đi tới actor được chọn |
| Người nhận bàn giao xác nhận | Checkbox `confirmed` | Đã tick → đi tiếp; không tick → End "Đóng" |
| Không cần nhập gì | — | Rẽ nhánh theo form chung: `form.days > 5` → Trưởng BP, Khác → System |

### 8.5 ADR-02 · Method Rule chạy C# trong sandbox

| | |
|---|---|
| Bối cảnh | Một số rule cần vòng lặp, biến trung gian, đọc lịch sử context; cây biểu thức không đủ. Code do quản trị viết có thể chậm, không đơn định, hoặc truy cập tài nguyên trái phép |
| Quyết định | Viết bằng C#; biên dịch phía máy chủ khi lưu (Roslyn); chạy trong sandbox riêng với danh sách API cho phép (8.3.4), giới hạn thời gian, bộ nhớ, số câu lệnh; chỉ đọc context qua `IRuleContext`; không có tác dụng phụ; bắt buộc ca kiểm thử |
| Hệ quả | Đủ mạnh cho rule phức tạp, vẫn giữ P6 (đơn định); cần hạ tầng sandbox và cơ chế review code khi phát hành |
| Phương án bị loại | Cho phép script tự do (rủi ro bảo mật); chỉ dùng cây biểu thức (không đủ cho nghiệp vụ phức tạp) |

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
| A3 | Action API chỉ được **gọi** ở task của actor sở hữu (Hook khi gửi hoặc Nút hành động, mục 10.6) hoặc ở End (khi ticket kết thúc, dùng danh tính của actor đã tham gia ticket) |
| A4 | Lời gọi chạy bằng **danh tính của chủ sở hữu** (bảng dưới). Log ghi: Action API, chủ sở hữu, người thực hiện, ticket, task |
| A5 | **Rule không dùng** Action API (P6). **Agent không sở hữu**, nhưng được gắn Action API dạng Hook của chủ thể agent chạy thay (cập nhật 3.2, mục 10.6) |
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

### 10.6 Dùng Action API trong task: Hook và Nút hành động

Áp dụng cho User Actor và Agent Actor. Action API có thể là API hoặc MCP tool có tác dụng phụ. Quy tắc chủ sở hữu (10.5) giữ nguyên.

| | **Loại 1 · Hook khi gửi** | **Loại 2 · Nút hành động** |
|---|---|---|
| Khi nào chạy | Tự động khi người dùng bấm **Gửi**, trước khi chuyển tiếp | Khi người dùng **bấm một nút riêng** trong màn công việc |
| Người dùng biết gì | Dòng thông báo cạnh nút Gửi: "Khi gửi, hệ thống sẽ gọi …" | Nút ghi rõ tác động; bấm thì hiện **hộp xác nhận** nêu hệ thống ngoài sẽ bị thay đổi |
| Kết quả | Có thể lưu phản hồi vào context (ánh xạ JSONPath → khoá) | Hiển thị ngay trong **khu Hành động** của màn công việc: thành công / thất bại, hoặc văn bản lấy từ phản hồi; có thể lưu vào context |
| Khi lỗi | Cấu hình: chặn gửi, hoặc vẫn gửi và ghi cảnh báo | Hiện lỗi cạnh nút; cho bấm lại (cùng idempotency key) |
| Dùng cho Agent | Có | Không (agent không có giao diện) |
| Ví dụ | Duyệt xong thì gọi `pm.reassign_tasks` để phân công lại việc | Nút "Đăng thông báo vắng mặt lên kênh team" (`teams.post_absence`), hiện "Đã đăng lúc 10:05" |

**Cấu hình Nút hành động:**

| Trường | Ví dụ |
|---|---|
| Action API | `teams.post_absence` (role line_manager) |
| Nhãn nút | "Đăng thông báo vắng mặt" |
| Mô tả tác động | "Đăng tin lên kênh Teams của team. Mọi thành viên sẽ thấy." |
| Hộp xác nhận | Bắt buộc với mọi nút hành động |
| Hiển thị kết quả | Thành công/thất bại; văn bản từ `$.message` |
| Lưu vào context | `tasks.MGR.absence_post` (tuỳ chọn) |
| Bắt buộc trước khi Gửi | Có / Không |
| Số lần bấm tối đa | 1 |

**Agent và Action API (sửa A5 của 3.1):** Agent không sở hữu Action API, nhưng được gắn Action API dạng **Hook** của chủ thể mà agent **chạy thay** (System hoặc một User Actor). Lời gọi dùng danh tính của chủ thể đó. Agent không được gọi Action API trên đường phê duyệt nếu chưa có người duyệt (P7).

---

## 11. Thông báo, kênh, sensor, subscription (Bước 4)

Giữ mô hình v2 (tag, subscription ACT/INFORM, sensor, hook). Từ 3.4 mọi tin gửi đi đều từ một **mẫu thông báo**. Bản 3.5 tách rõ: **mẫu quy định gửi gì, ai đứng tên gửi, qua kênh nào**; **nơi dùng mẫu quy định gửi cho ai và khi nào**.

### 11.1 Mẫu thông báo (Notification) là gì

| Thành phần | Thuộc về mẫu | Ví dụ |
|---|---|---|
| **Người gửi (chủ thể)** | Có | System, User Actor `approver_l1`, Agent Actor `risk_checker` |
| **Nội dung** | Có | Tiêu đề, nội dung có tham số `{{…}}` |
| **Nguồn tham số (inject)** | Có | Context chung, thông tin người gửi, người nhận, ticket, actor (mục 11.2) |
| **Đính kèm** | Có | Tệp từ context chung (mục 11.3) |
| **Kênh có thể gửi** | Có | Email, Teams, Slack, SMS, Thông báo trong hệ thống; mở rộng được (Zalo, webhook…) khi khai báo kênh |
| Người nhận | **Không** | Chọn ở nơi dùng mẫu (mục 11.4) |
| Thời điểm gửi | **Không** | Chọn ở nơi dùng mẫu |

**Người gửi quyết định danh tính hiển thị:**

| Người gửi | Hiển thị | Ghi chú |
|---|---|---|
| System | "HRM · Hệ thống" | Mặc định |
| User Actor | Tên người giữ actor | Email, Teams, Slack gửi **thay mặt** người đó: cần OAuth uỷ quyền (mục 10.5); thiếu thì gửi bằng System và ghi "thay mặt" |
| Agent Actor | "Trợ lý AI · risk_checker", luôn có nhãn **AI** | Agent không gửi thay mặt người |

**Theo kênh:**

| Kênh | Nội dung | Đính kèm |
|---|---|---|
| Email | Tiêu đề và nội dung | Tệp, tổng tối đa 10 MB; lớn hơn thì gửi link tải có hạn |
| Teams, Slack | Thẻ tin, nút "Mở ticket" | Link tải |
| Trong hệ thống | Tiêu đề, nội dung ngắn | Link tải |
| SMS | Văn bản thuần; quá 160 ký tự sẽ tách tin | Không đính kèm |

### 11.2 Tham số trong mẫu

| Nhóm | Ví dụ | Ghi chú |
|---|---|---|
| Ticket | `{{ticket.id}}`, `{{ticket.type}}`, `{{ticket.url}}`, `{{ticket.step}}` | |
| Người gửi | `{{sender.Name}}`, `{{sender.Title}}`, `{{sender.Email}}` | Theo người gửi của mẫu |
| Người nhận | `{{recipient.Name}}` | Mỗi người nhận một bản riêng |
| Actor | `{{requester.Name}}`, `{{approver_l1.Name}}` | |
| Context | `{{context.form.days}}`, `{{context.tasks.T2.note}}`, `{{context.rules.balance_rule.result}}` | Giá trị mới nhất tại lúc gửi |
| Định dạng | `{{context.form.period.start \| date}}` → dd/mm/yyyy; `\| number`; `\| default:"—"` | |

**Quy tắc:**
- **Tôn trọng quyền:** tham số trỏ tới trường mà một người nhận **không có quyền xem** thì bản gửi cho người đó thay bằng "—" (mục 11.4). Mẫu cảnh báo các tham số có thể bị ẩn; nơi dùng mẫu cảnh báo theo người nhận cụ thể (C24).
- **Không** dùng context riêng (`private`) trong mẫu.
- Tham số không tồn tại thì không lưu được mẫu (C23).

### 11.3 Đính kèm tệp

- Chọn từ các khoá **tham chiếu tệp** trong context chung (mục 4.5), ví dụ `form.handover_doc`, `tasks.T2.signed_minutes`.
- Email: đính kèm tệp (tối đa 10 MB tổng), lớn hơn thì gửi **link tải có hạn** (7 ngày). Teams và in-app: luôn gửi link.
- Người nhận không có quyền xem trường chứa tệp thì không nhận tệp đó.

### 11.4 Dùng mẫu: người nhận và thời điểm gửi

Mẫu được dùng ở 4 nơi. Mỗi nơi chọn **mẫu**, **người nhận**, và **khi nào gửi**:

| Nơi dùng | Khi nào gửi | Cấu hình ở |
|---|---|---|
| **Thông báo của node** (hook) | Khi bắt đầu task; khi người xử lý bấm Gửi; khi chuyển sang node kế; định kỳ khi task còn mở; khi quá SLA; khi ticket kết thúc tại node | **Tab Thông báo** của node ở bước 5 (mục 12.6), và bảng Hook ở bước 4. Hai nơi cùng một dữ liệu |
| Subscription | Khi có tag (pub/sub) | Bước 4 |
| Sensor | Khi đạt điều kiện thời gian hoặc dữ liệu | Bước 4 |

**Người nhận có thể là:**

| Loại | Ví dụ | Ghi chú |
|---|---|---|
| Actor trong ticket | `requester`, `approver_l1` | Xem theo quyền của actor ở task hiện tại |
| Quan hệ với người trong ticket | Quản lý của requester; người nhận bàn giao (`form.handover_to`) | Giải quyết thành người khi gửi |
| Role | `payroll`, `hr_ops` | Mọi người đang giữ role trong phạm vi pháp nhân của ticket |
| Người cụ thể | Vũ Thị Hạnh · HR Ops | Có thể không tham gia ticket |
| Kênh nhóm | Teams #hr-leave, Slack #ops-leave | Gửi một tin vào kênh |

**Quyền xem của người nhận:**
- Người nhận **không phải actor** (quan hệ, role, người cụ thể, kênh nhóm) xem nội dung theo quyền **"Người theo dõi"** của form chung (bước 3).
- Tham số trỏ vào trường bị ẩn với một người nhận thì bản gửi người đó hiện "—"; tệp bị ẩn thì không gửi tệp đó.
- Màn cấu hình cảnh báo ngay khi chọn người nhận ngoài actor và mẫu có tham số có thể bị ẩn.

**Kênh gửi lần này:** chọn trong các kênh mẫu hỗ trợ (kênh mẫu không hỗ trợ bị khoá).

**Lưu dạng JSON:**

```json
{
  "template": {
    "id": "tpl_approved", "name": "Báo đơn đã duyệt",
    "sender": { "kind": "user", "actor": "approver_l1" },
    "channels": ["teams", "email"],
    "subject": "Đơn nghỉ {{ticket.id}} đã được duyệt",
    "body": "Chào {{recipient.Name}}, {{sender.Name}} đã duyệt đơn nghỉ {{context.form.days}} ngày từ {{context.form.period.start | date}}.",
    "attachments": ["form.handover_doc"]
  },
  "hook": {
    "node": "T2", "event": "submit", "condition": "tasks.T2.decision = \"approve\"",
    "template": "tpl_approved", "channels": ["teams"],
    "recipients": [
      { "kind": "actor", "ref": "requester" },
      { "kind": "relation", "ref": "form.handover_to" },
      { "kind": "role", "ref": "payroll" },
      { "kind": "user", "ref": "u_311" }
    ]
  }
}
```

### 11.5 Màn cấu hình (bước 4)

Mỗi khu là một bảng; **Thêm** và **Sửa** đều mở **drawer** bên phải.

| Khu | Drawer gồm |
|---|---|
| **Mẫu thông báo** | Tên, mã; người gửi; kênh; tiêu đề, nội dung, bảng chèn tham số; đính kèm; kiểm tra; **xem trước với người nhận mẫu** (actor, người ngoài ticket) theo từng kênh. Không có ô người nhận |
| **Kênh** | Tên, loại (Email, Teams, Slack, Trong hệ thống, SMS, Webhook), kết nối (bí mật lưu ở kho bí mật), giờ yên lặng, giới hạn tần suất, bật/tắt, **Gửi thử** |
| **Hook thông báo** | Gắn ở node/task, khi nào, chu kỳ (nếu định kỳ), điều kiện, mẫu, kênh gửi lần này, **người nhận** |
| **Subscription** | Tag (có wildcard), bộ lọc, chế độ ACT (có SLA) hoặc INFORM (gom tin), mẫu, người nhận |
| **Sensor** | Loại, gắn ở, kích hoạt khi, hành động, **giới hạn lặp** (bắt buộc), mẫu, người nhận |

Drawer báo lỗi ngay và khoá nút Lưu khi: chưa có người nhận, chưa chọn kênh, tham số không tồn tại hoặc dùng context riêng, sensor lặp không giới hạn.

---

## 12. Bước 5 — Cấu hình luồng xử lý

### 12.1 Bố cục màn hình

| Vùng | Nội dung |
|---|---|
| Lần đầu vào | **Hộp chọn kiểu đồ thị**: Task Flow hoặc Actor Graph (mục 6.3). Chưa chọn thì chưa hiện canvas |
| Thanh trên | Kiểu đồ thị đã chọn và nút **Đổi kiểu đồ thị** (xác nhận, xoá đồ thị); nút **Nối cạnh**; nút **Thiết lập Actor Graph** (chỉ với Actor Graph) |
| Cột trái | Actor từ bước 2 và node đặc biệt (Start, End), kéo vào canvas |
| Canvas | Đồ thị; bấm node để mở thuộc tính node; bấm cạnh để mở thuộc tính cạnh (mục 6.5). Dưới canvas là bảng danh sách cạnh |
| **Cột thuộc tính** | Chia **tab** theo loại node (mục 12.2). Mỗi tab chỉ chứa một nhóm việc, có tiêu đề mục rõ ràng |

**Thao tác canvas** giữ như 3.2: kéo thả actor tạo node; nối cạnh có tên; Task Flow từ chối cạnh tạo chu trình; Actor Graph cho phép nhưng yêu cầu điều kiện tiếp tục; tự sắp xếp, thu phóng, hoàn tác.

### 12.2 Cột thuộc tính: tab theo loại node

Đầu cột luôn hiện: loại node, tên, **alias**. Tab "Rẽ nhánh" có số đếm lỗi hoặc cảnh báo để người cấu hình thấy ngay.

| Loại node | Tab |
|---|---|
| User Actor / Task của người | **Tổng quan** · **Form làm việc** · **Rẽ nhánh** · **Thông báo** |
| Agent Actor | Tổng quan · Form làm việc (điền từ kết quả agent, chỉ xem) · Thông báo |
| Rule Actor | Tổng quan · Rẽ nhánh (nguồn cố định: kết quả Rule) · Thông báo |
| System | Tổng quan · Rẽ nhánh (nguồn: kết quả Action API của System) · Thông báo |
| Start, End | Một trang, không chia tab |
| Cạnh | Một trang: tên, từ, đến, hướng, điều kiện, ưu tiên |

**Tab Tổng quan**

| Mục | Nội dung |
|---|---|
| Định danh | Tên hiển thị, Id (chỉ đọc), **Alias** (chữ thường, số, `_`; duy nhất trong đồ thị) |
| Actor và task | Actor thực hiện; cạnh vào (task tương ứng); hội tụ nhánh song song |
| Action API của phiên | Danh sách Hook khi gửi và Nút hành động (mục 10.6). Kết quả của chúng dùng được ở tab Rẽ nhánh |
| SLA và thông báo | Nhắc, chuyển cấp; hook thông báo |
| Rule / System | Loại rule, kiểu trả về, nơi ghi kết quả; Action API của System, danh tính, idempotency, thử lại |

### 12.3 Tab Form làm việc

**Form làm việc** là form riêng của người xử lý ở task này (mục 8.4). Cách dựng giống Form chung (bước 3).

| Vùng | Nội dung |
|---|---|
| Tab (bên ngoài) | **Chỉ xem trước** form như người xử lý sẽ thấy, kèm nút Gửi; số trường; nơi lưu `tasks.<id>.*`; nút **Chỉnh sửa form làm việc**. Dưới đó là tóm tắt quyền Form chung ở task này, có liên kết sang bước 3 |
| **Drawer chỉnh sửa** (rộng) | 3 cột: **Loại trường** (bấm hoặc kéo vào) · **Trường của form** (kéo đổi thứ tự, bấm để sửa, xoá) và **Thuộc tính** của trường đang chọn · **Xem trước** trực tiếp |
| Lưu | "Lưu form làm việc" thì cập nhật tab và danh sách trường dùng được ở tab Rẽ nhánh. "Huỷ" thì bỏ thay đổi |

Thuộc tính trường: tên, khoá, loại, bắt buộc, gợi ý; lựa chọn (giá trị lưu, nhãn) cho radio, dropdown, multi-select, nhóm nút, chọn actor kế; nhỏ nhất, lớn nhất, số thập phân cho trường số.

Loại trường dùng được làm **giá trị rẽ nhánh bằng giao diện** (đánh dấu ⑂ trong bảng loại trường):

| Loại trường | Kiểu giá trị khi rẽ nhánh |
|---|---|
| Nhóm nút, Radio, Dropdown, Chọn actor kế | `enum` (các giá trị lưu của lựa chọn) |
| Số | `int` hoặc `decimal` |
| Checkbox xác nhận | `bool` |
| Văn bản | `string` |
| Đoạn văn, Ngày, Multi-select, File, Text tĩnh | Không dùng bằng giao diện; dùng được trong Code C# |

Xoá hoặc đổi khoá một trường đang được dùng để rẽ nhánh thì tab Rẽ nhánh báo lỗi "trường quyết định không còn tồn tại".

### 12.4 Tab Rẽ nhánh — cấu hình bằng giao diện

**Bước 1 · Chọn giá trị quyết định.** Chỉ **một trường**, chọn qua hai dropdown **Nguồn** và **Trường**:

| Nguồn | Ví dụ trường | Thời điểm lấy giá trị |
|---|---|---|
| Form làm việc | `decision`, `approved_days` | Lúc người dùng bấm **Gửi** (kết thúc phiên) |
| Form chung | `days`, `leave_type`, `remaining_after` | Giá trị mới nhất tại lúc Gửi |
| Context | `rules.balance_rule.result`, `agent.risk_checker.score`, `ctx.step` | Giá trị mới nhất tại lúc Gửi |
| Kết quả Action API của phiên | `pm.reassign_tasks.status`, `pm.reassign_tasks.moved`, `teams.post_absence.ok` | Kết quả Hook và Nút hành động của phiên vừa kết thúc |
| Kết quả Rule (node Rule) | `rules.<id>.result` | Khi Rule chạy xong |

Sau khi chọn, màn hiện **kiểu giá trị** (`enum`, `bool`, `int`, `decimal`, `string`) và miền giá trị (với số). Cần kết hợp nhiều trường thì dùng Code C# (mục 12.5).

**Bước 2 · Tạo nhánh, đi từ node đích.** Mỗi nhánh:
1. Chọn **node đích** trước (hiện `alias · tên`). Mỗi node đích chỉ có một nhánh.
2. Đặt **tên cạnh**.
3. Chọn **giá trị** đi tới node đó, theo kiểu:

| Kiểu | Cách chọn | Quy tắc loại trừ |
|---|---|---|
| `enum` | Chọn **một hoặc nhiều** giá trị (chip) | Giá trị đã dùng ở nhánh khác bị **khoá**, ghi rõ "nhánh N" |
| `bool` | Đúng / Sai | Như enum |
| `int`, `decimal` | Thêm nhiều dòng, mỗi dòng là **Khoảng** `[a, b]`, `[a, b)`, `(a, b]`, `(a, b)` hoặc **Giá trị** `= v` | Không có giá trị nào đi được hai nhánh |
| `string` | Danh sách chuỗi bằng | Một chuỗi chỉ ở một nhánh |

**Kiểm tra trực tiếp ở giao diện (trước khi lưu):**

| Tình huống | Hiển thị | Xử lý |
|---|---|---|
| Giá trị hoặc khoảng **xung đột giữa hai nhánh** | Lỗi đỏ ở **cả hai** nhánh, ghi phần giao nhau, ví dụ "Xung đột với nhánh 2 ở [4, 5]" | Phải sửa mới lưu được (C20) |
| **Trùng lặp trong cùng một nhánh** | Cảnh báo vàng | Nút **"Gộp các khoảng trùng"** chuẩn hoá về các khoảng rời nhau |
| Khoảng rỗng (`a > b`, hoặc `(a, a)`) | Lỗi | Sửa giá trị |
| Ngoài miền giá trị | Cảnh báo | — |
| Số thập phân ở trường số nguyên | Lỗi | — |
| Nhánh chưa có giá trị | Cảnh báo | — |
| Hai nhánh cùng node đích | Lỗi: gộp giá trị vào một nhánh | — |

**Bước 3 · Nhánh Khác và Khi lỗi.** **Khác** bắt buộc, hiện danh sách **giá trị chưa ánh xạ** (enum còn lại, hoặc các khoảng số còn trống trong miền). Node Rule và System có thêm **Khi lỗi**.

**Bước 4 · Thử.** Nhập một giá trị, màn hiện node sẽ đi tới (nhánh nào, hay Khác).

**Lưu dạng JSON:**

```json
{
  "node": "MGR", "alias": "manager_review",
  "route": {
    "mode": "ui",
    "source": "task", "field": "approved_days", "type": "int", "domain": [0, 30],
    "branches": [
      { "to": "apply_leave", "edge": "Duyệt thường",
        "match": [ { "range": [1, 5], "incl": [true, true] } ] },
      { "to": "head_review", "edge": "Cần Trưởng BP",
        "match": [ { "range": [6, 30], "incl": [true, true] } ] },
      { "to": "rejected", "edge": "Không duyệt ngày nào", "match": [ { "eq": 0 } ] }
    ],
    "otherwise": "rejected"
  }
}
```

### 12.5 Tab Rẽ nhánh — cấu hình bằng Code C#

Dùng khi quyết định cần **nhiều trường**, tính toán trung gian, hoặc biến đổi dữ liệu trước khi quyết định. Hàm nhận **đủ dữ liệu của phiên** và trả về **alias hoặc id** của node kế.

```csharp
public RouteResult Route(RouteInput input)
// input.TaskForm : form làm việc của task này
// input.Form     : form chung (giá trị mới nhất)
// input.Actions  : kết quả Action API của phiên (Hook, Nút): Status, Http, Body
// input.Ctx      : context chỉ đọc · Get, History, At · input.Step
{
    var decision = input.TaskForm.Get<string>("decision");
    var days     = input.TaskForm.Get<int?>("approved_days") ?? input.Form.Get<int>("days");
    var reassign = input.Actions["pm.reassign_tasks"];

    if (decision == "reject")    return Route.To("rejected");
    if (decision == "need_info") return Route.To("requester_fill");

    if (days > 5 || reassign.Status != "success")
        return Route.To("head_review").With("reason", $"days={days}, reassign={reassign.Status}");

    return Route.To("apply_leave").With("approved_days", days);
}
```

| Hạng mục | Quy định |
|---|### 12.6 Tab Thông báo

Có ở mọi node (User, Agent, Rule, System). Liệt kê các thông báo gắn với node: khi nào gửi, mẫu, người nhận, kênh, điều kiện. **Thêm thông báo** và **Sửa** mở cùng drawer Hook như ở bước 4 (mục 11.5), node được điền sẵn. Sensor gắn ở node hiện ở cuối tab, sửa ở bước 4.

---|
| Đầu vào | `TaskForm`, `Form`, `Actions`, `Ctx`, `Step` — chỉ đọc |
| Đầu ra | `Route.To(alias hoặc id)`; tuỳ chọn `.With(key, value)` ghi giá trị đã tính vào `tasks.<id>.route` (theo step) |
| Kiểm tra khi lưu | Biên dịch; mọi `Route.To(...)` phải trỏ tới alias/id **có cạnh ra** từ node này; không dùng API bị cấm (như Method Rule, ADR-02); không gọi Action API trong hàm quyết định |
| Khi chạy lỗi | Trả alias không tồn tại, ném lỗi, quá 200 ms: đi nhánh **Khi lỗi** (mặc định End "Lỗi hệ thống") |
| Hỗ trợ | Danh sách alias có thể trả về; nút "Khôi phục mẫu"; ca kiểm thử như Method Rule |

**Chọn cách nào:** giao diện cho phần lớn trường hợp (một trường, dễ đọc, kiểm tra xung đột tự động); Code C# khi cần kết hợp điều kiện. Chuyển từ giao diện sang code giữ cấu hình cũ cho tới khi lưu.

## 13. Bước 6 — Mô phỏng

| Vùng | Nội dung |
|---|---|
| Đồ thị | Đúng kiểu đã chọn; node đang xử lý được tô sáng; node đã qua có dấu kiểm |
| Stepper | Task Flow: thứ tự topo. Actor Graph: dòng thời gian theo step-counter |
| Trường tác vụ | Nhập như người dùng thật, bấm Gửi; bấm thử nút hành động và xem kết quả |
| Form chung | Theo quyền của actor đang được "đóng vai" |
| Context | Hai chế độ: **giá trị mới nhất** (góc nhìn actor) và **lịch sử theo step** (nhật ký nội bộ của từng khoá) |
| Điều khiển | Chọn "đóng vai" actor; chọn quyết định; giả lập phản hồi API (2xx, 4xx, 5xx, hết giờ); tua thời gian để kích hoạt sensor |
| Nhật ký | Sự kiện, tag, thông báo đã gửi, lời gọi API giả lập |

## 14. Bước 7 — Tổng kết và phát hành

- Hiển thị toàn bộ cấu hình theo từng bước, có liên kết quay lại sửa.
- Chạy **kiểm tra bắt buộc**:

| # | Quy tắc |
|---|---|
| C1 | Task Flow là DAG (sắp xếp topo thành công). Actor Graph có vòng thì phải có điều kiện tiếp tục, giới hạn step, và mỗi vòng có cạnh ra tới End |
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
| C15 | Mọi node rẽ nhánh có nhánh **Khác**; Rule có nhánh **Khi lỗi** |
| C16 | Bảng ánh xạ khớp kiểu trả về: mọi giá trị enum được ánh xạ hoặc rơi vào Khác; khoảng số không chồng lấn |
| C17 | Method Rule biên dịch được, không dùng API bị cấm, qua đủ ca kiểm thử (tối thiểu 3) |
| C18 | Mọi cạnh có tên; mọi Nút hành động có hộp xác nhận |
| C19 | Hai nhánh song song không ghi cùng một khoá context |
| C20 | Rẽ nhánh bằng giao diện: không giá trị nào đi được hai nhánh; không khoảng rỗng; trường quyết định còn tồn tại và đúng kiểu |
| C21 | Alias duy nhất trong đồ thị; Code C# chỉ trả về alias/id có cạnh ra từ node, biên dịch được, không dùng API bị cấm |
| C22 | Mỗi node đích chỉ có một nhánh; mọi nhánh có ít nhất một giá trị |
| C23 | Mọi mẫu thông báo có người gửi và ít nhất một kênh; mọi tham số tồn tại; không tham số nào trỏ vào `private` |
| C24 | Mọi hook, subscription, sensor có mẫu và ít nhất một người nhận; tham số bị ẩn với người nhận được báo rõ (bản gửi thay bằng "—"); kênh gửi nằm trong kênh mẫu hỗ trợ; sensor lặp có giới hạn |
| C25 | Kho riêng của actor có giới hạn loại tệp và dung lượng; Input API nhập vào kho riêng thuộc quyền của actor đó |
| C26 | Loại ticket có đúng một kiểu đồ thị đã chọn; đồ thị khớp kiểu (Task Flow không có vòng) |

- Chọn ngày hiệu lực và chính sách cho ticket đang chạy (giữ version cũ hoặc chuyển sang).
- Nút **Phát hành**. Thay đổi cấu hình cũng phải được duyệt (người soạn khác người phát hành).

---

## 15. Câu hỏi mở

- [ ] Engine dùng chung máy trạng thái có step-counter cho cả hai kiểu đồ thị (mục 6.3) được chấp nhận chưa?
- [ ] Giới hạn step mặc định của Actor Graph là bao nhiêu (đề xuất 30)?
- [ ] Hạ tầng sandbox C# (Roslyn trong tiến trình riêng hay dịch vụ riêng)? Ai review code Method Rule trước khi phát hành?
- [ ] Lịch sử context giữ bao lâu sau khi ticket kết thúc?
- [ ] "Sửa lại" có phải là cách duy nhất để quay lại, hay vẫn cần cạnh quay ngược trong một số trường hợp đặc biệt?
- [ ] Thông tin riêng của người nghỉ việc: xoá hay chuyển cho người kế nhiệm?
- [ ] Context của ticket chứa dữ liệu từ hệ thống ngoài được lưu bao lâu? Có lưu bản sao không, hay chỉ lưu tham chiếu?
- [ ] Ai được đăng ký kết nối API và MCP: chỉ quản trị IT, hay cả HR?
- [ ] Một loại ticket có cho nhiều version Đang chạy song song cho các pháp nhân khác nhau không?

---

## 16. Ghi chú cho màn Ticket running (chưa làm, dùng khi thiết kế màn xử lý ticket)

| Vùng | Nội dung |
|---|---|
| Thanh tiến trình | Task Flow: stepper theo thứ tự topo. Actor Graph: **dòng thời gian theo step-counter**, mỗi step ghi actor, tên cạnh đã đi |
| Form chung | Theo quyền của người đang xem; nút Lưu tạo form version (9.7); nút "Lịch sử form" |
| **Trường tác vụ** | Các trường của task hiện tại; nhóm nút quyết định; chọn actor kế |
| **Khu Hành động** | Các nút hành động (10.6), mỗi nút có trạng thái: chưa bấm, đang chạy, thành công kèm văn bản, thất bại kèm lỗi và nút thử lại |
| **Nút Gửi** | Dòng thông báo các Hook sẽ chạy khi gửi; bấm Gửi thì chạy quy trình 5 bước ở 8.4 |
| Lịch sử context | Cho quản trị và người có quyền: xem nhật ký của từng khoá theo step (ai, task nào, giá trị gì) |
| **Kho riêng** | Danh sách mục của context riêng (ghi chú, tệp, dữ liệu nhập); nút **Tải lên**, **Nhập từ Input API**, **Ghi chú**; mỗi mục có nút **Chia sẻ vào ticket**; xem trước ảnh, PDF, nghe audio |
| Tệp trong form | Xem trước ảnh, PDF; phát video, audio; lịch sử các bản theo step |
| Nhật ký | Lời gọi Action API (người thực hiện, chủ sở hữu, kết quả), chuyển tiếp, **thông báo đã gửi (mẫu, người gửi, người nhận, kênh)** |

