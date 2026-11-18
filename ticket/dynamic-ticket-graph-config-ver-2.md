# Thiết kế cấu hình ticket dạng đồ thị (Dynamic Ticket Graph Config)

> Phiên bản tài liệu: 1.0 · 17/11/2026 · Trạng thái: Draft
> Thay thế luồng duyệt tuyến tính (Steps) trong `03-dynamic-ticket-brainstorm.md` bằng **đồ thị có hướng**.

## 0. Tóm tắt

| # | Yêu cầu | Giải pháp |
|---|---|---|
| 1 | Có gate và điều kiện mới sang bước sau | Node **Gate** + **điều kiện trên cạnh** (edge guard) |
| 2 | Cấu hình dạng đồ thị, người duyệt chọn đi tiếp hoặc trả lại | **Đồ thị có hướng**. Mỗi quyết định của node Human gắn với một cạnh: **forward** (đi tiếp) hoặc **backward** (trả về node đã qua) |
| 3 | Cấu hình thời gian và đánh version ticket | **Config version** (template) + **Ticket revision** (ticket thật). Ticket ghim version config tại lúc gửi |
| 4 | Node cho AI-Agent theo role, instruction, tool riêng | Node **Agent**: role, instruction, danh sách tool được gọi, kiểu kết quả, quyền quyết định giới hạn |
| 5 | Tag kiểu pub/sub (Kafka) | Mỗi sự kiện **publish** lên **topic** theo tag. **Subscription** chọn consumer và chế độ: **xử lý** hoặc **chỉ nhận thông báo** |
| 6 | Sensor gửi thông báo sau một khoảng thời gian | Node/hook **Sensor**: theo dõi thời gian hoặc điều kiện, khi đạt thì báo, chuyển người, hoặc publish tag |
| 7 | Gửi thông báo trong luồng duyệt | **Notification hook** trên node và cạnh: khi vào, khi ra, khi có quyết định |

---

## 1. Mô hình khái niệm

```mermaid
classDiagram
    class TicketType {
        code, tên
    }
    class ConfigVersion {
        version (2.1.0)
        trạng thái: Draft / Published / Deprecated
        hiệu lực từ - đến
        chính sách cho ticket đang chạy
    }
    class Graph {
        start node
        end nodes
    }
    class Node {
        id, loại
        role / người xử lý
        SLA, field ACL
        hooks: on_enter, on_exit
    }
    class Edge {
        from, to
        hướng: forward / backward
        quyết định kích hoạt
        điều kiện (guard)
        tags publish
    }
    class Topic {
        tag (leave.approved)
    }
    class Subscription {
        consumer: role / người / nhóm / kênh
        chế độ: ACT / INFORM
        kênh: Teams, email, app
    }
    class Sensor {
        loại: thời gian / điều kiện / lịch
        hành động
    }
    class Ticket {
        số ticket
        config version (ghim)
        revision
        token: node hiện tại
    }
    class Event {
        ai, làm gì, lúc nào
        tags
    }
    TicketType "1" --> "*" ConfigVersion
    ConfigVersion "1" --> "1" Graph
    Graph "1" --> "*" Node
    Graph "1" --> "*" Edge
    Node "1" --> "*" Sensor
    Edge "*" --> "*" Topic : publish
    Node "*" --> "*" Topic : publish
    Topic "1" --> "*" Subscription
    Ticket "*" --> "1" ConfigVersion
    Ticket "1" --> "*" Event
    Event "*" --> "*" Topic
```

**Nguyên lý chạy:** mỗi ticket có một **token**, tức vị trí hiện tại trên đồ thị. Khi một node hoàn tất, engine xét các cạnh đi ra theo thứ tự ưu tiên, chọn cạnh có quyết định và điều kiện khớp, rồi chuyển token sang node đích. Mọi bước chuyển sinh ra một **Event**. Event được publish lên các **topic** theo tag, và các consumer đã đăng ký sẽ nhận.

---

## 2. Các loại node

| Loại | Ký hiệu | Ai xử lý | Đầu ra | Dùng cho |
|---|---|---|---|---|
| **Start** | ● | Người tạo | Ticket đã gửi | Điểm vào duy nhất |
| **Human** | ▭ | Một người theo role | **Quyết định** do config định nghĩa | Phê duyệt, xem xét, thực hiện |
| **Agent** | ⬡ | AI-Agent theo role | Kết quả có cấu trúc + đề xuất | Kiểm tra, tóm tắt, phân loại, soạn nháp |
| **Gate** | ◇ | Hệ thống | Mở hoặc đóng | Điều kiện để sang bước sau; hội tụ nhánh song song |
| **System** | ▣ | Hệ thống | Thành công / lỗi | Trừ số dư, ghi bảng công, gọi API |
| **Wait** | ⧗ | Hệ thống | Hết chờ / quá hạn | Chờ giấy tờ, chờ đến ngày hiệu lực |
| **Parallel** | ⫽ | Hệ thống | Tách thành nhiều token | Nhiều bên xử lý cùng lúc |
| **End** | ◉ | — | Kết quả cuối: Đã duyệt / Từ chối / Huỷ / Hết hạn | Điểm kết thúc |

Sensor và Notification **không phải node**. Chúng là **hook gắn vào node hoặc cạnh**, vì không làm thay đổi vị trí token. Ngoại lệ duy nhất: hành động "chuyển người" hoặc "hết hạn" của Sensor.

---

## 3. Node Human và quyết định (yêu cầu 2)

Mỗi node Human là **một người, với một vai trò**. Người đó chỉ chọn được những quyết định có trong config. **Mỗi quyết định phải gắn với đúng một cạnh đi ra.**

| Quyết định | Hướng | Cạnh tới | Ví dụ |
|---|---|---|---|
| Duyệt | forward | Node tiếp theo | Manager → Trưởng BP |
| Duyệt một phần | forward | Node tiếp theo, kèm dữ liệu đã sửa | Duyệt 2/3 ngày |
| Chuyển tiếp cho người khác | forward | Node "Xin ý kiến", rồi quay về | Hỏi Quản lý dự án |
| Yêu cầu bổ sung | **backward** | Một node **đã đi qua** do config chỉ định | Trả về Nhân viên |
| Trả về bước trước | **backward** | Node đứng ngay trước | Trưởng BP trả về Manager |
| Từ chối | forward | End (Từ chối) | Kết thúc |

**Quy tắc cho cạnh backward**

- Chỉ được trỏ tới node **đã nằm trên đường đi** của ticket (tổ tiên). Không trỏ tới nhánh chưa chạy.
- Phải có **giới hạn số lần quay lại** (ví dụ tối đa 3 lần cho mỗi cặp node). Vượt giới hạn thì chuyển HR Ops.
- Khi node nhận lại xử lý xong, config chọn **chạy lại từ đầu** hay **nhảy thẳng về node đã trả** (`resume: origin`).
- Mỗi lần quay lại sinh **revision** mới của ticket (mục 7).

**Cấu hình của một node Human**

| Trường | Ví dụ |
|---|---|
| Người xử lý | `line_manager_of(subject)`; dự phòng `manager_of(assignee)` |
| Quyết định cho phép | Duyệt, Duyệt một phần, Yêu cầu bổ sung, Từ chối |
| Bắt buộc lý do khi | Từ chối, Yêu cầu bổ sung |
| Quyền với từng trường | Lý do: xem · Giấy tờ y tế: ẩn · Số ngày: sửa (khi duyệt một phần) |
| SLA | Nhắc sau 24 giờ làm việc; chuyển cấp trên sau 48 giờ |
| Kênh xử lý | Web, Teams (thẻ duyệt), email |
| AI hỗ trợ tại node | Tóm tắt lịch team; gắn cờ rủi ro (chỉ gợi ý) |

---

## 4. Gate và điều kiện (yêu cầu 1)

Có **hai cách** đặt điều kiện. Dùng cả hai cho hai mục đích khác nhau:

| Cách | Đặt ở đâu | Dùng khi |
|---|---|---|
| **Guard trên cạnh** | Mỗi cạnh có một biểu thức điều kiện | Rẽ nhánh đơn giản: `so_ngay > 5` thì sang Trưởng BP |
| **Node Gate** | Một node riêng, gom nhiều điều kiện | Cần **chặn lại** đến khi đủ điều kiện: có giấy tờ **và** HR đã xác nhận **và** kỳ công chưa khoá |

**Node Gate có 3 chế độ**

| Chế độ | Ý nghĩa | Ví dụ |
|---|---|---|
| `ALL` | Mọi điều kiện đúng thì mở | Giấy tờ đã nộp **và** số dư đủ |
| `ANY` | Một điều kiện đúng là mở | Manager **hoặc** người được uỷ quyền đã duyệt |
| `JOIN` | Chờ đủ N/M nhánh song song về | 2/2 người cùng duyệt (IT và Security) |

**Khi Gate chưa mở:**
- Giữ nguyên và kiểm tra lại khi dữ liệu thay đổi (sự kiện `ticket.updated`).
- Quá hạn thì Sensor của Gate xử lý (mục 6).

**Ngôn ngữ điều kiện:** biểu thức đơn giản trên các trường của ticket và dữ liệu hệ thống, ví dụ `form.so_ngay > 5 && subject.contract_type != "CTV"`. Giao diện cho HR là bộ dựng điều kiện dạng hàng: *trường · phép so sánh · giá trị*.

**Thứ tự xét cạnh:** mỗi cạnh có `priority`. Engine lấy cạnh **đầu tiên** khớp. Bắt buộc có một cạnh `default` để không bao giờ bị kẹt.

---

## 5. Node Agent (yêu cầu 4)

Mỗi node Agent là một **AI-Agent với một vai trò riêng**: instruction riêng, tool riêng, kiểu kết quả riêng.

| Trường | Ý nghĩa | Ví dụ: "Agent kiểm tra đơn nghỉ" |
|---|---|---|
| Role | Vai trò của agent | `leave_checker` |
| Instruction | Hướng dẫn (prompt) | "Kiểm tra trùng lịch team, rủi ro dự án, tính hợp lệ của giấy tờ. Không quyết định duyệt." |
| Tools được phép gọi | Danh sách trắng | `get_team_calendar`, `get_project_deadlines`, `read_leave_balance`, `ocr_document` |
| Tools bị cấm | Danh sách đen, luôn áp dụng | `approve_ticket`, `update_balance`, `send_external_email` |
| Quyền dữ liệu | Chạy với quyền của ai | Quyền của node kế tiếp (Manager); che dữ liệu y tế |
| Kết quả (schema) | Dữ liệu có cấu trúc | `{risk: low/medium/high, reasons[], summary, suggested_decision}` |
| Quyền quyết định | Agent được làm gì với token | `ADVISORY`: chỉ gợi ý · `ROUTE`: được chọn cạnh **không phải phê duyệt** |
| Timeout, lỗi | Khi agent lỗi hoặc quá giờ | Bỏ qua, chuyển token sang node kế tiếp, gắn nhãn "AI không chạy được" |
| Model, phiên bản prompt | Để kiểm tra lại sau này | Ghi vào Event |

**Quy tắc an toàn (bắt buộc khi xuất bản)**

1. Agent **không được** có cạnh dẫn thẳng tới `End (Đã duyệt)`. Mọi đường tới phê duyệt phải qua ít nhất một node Human.
2. Agent ở chế độ `ROUTE` chỉ được rẽ giữa các nhánh **kiểm tra, phân loại**. Ví dụ rủi ro cao thì thêm bước HR; rủi ro thấp thì đi luồng thường.
3. Kết quả của agent hiện cho người duyệt ở node kế tiếp với nhãn **"Gợi ý của AI"**.
4. Mọi lần gọi tool được ghi log.

**Ví dụ các agent theo role**

| Role | Instruction (tóm tắt) | Tools |
|---|---|---|
| `leave_checker` | Kiểm tra trùng lịch, rủi ro dự án | `get_team_calendar`, `get_project_deadlines` |
| `doc_verifier` | Đọc giấy tờ, so ngày trên giấy với ngày nghỉ | `ocr_document` |
| `ot_anomaly` | Phát hiện OT bất thường so với lịch sử | `get_ot_history`, `get_timesheet` |
| `jd_writer` | Soạn JD cho yêu cầu tuyển dụng | `get_jd_templates`, `get_role_profile` |

---

## 6. Tag, topic và subscription (yêu cầu 5)

Cơ chế giống Kafka: **producer** (node, cạnh, sensor) publish **event** lên **topic** theo tag. **Consumer** đăng ký topic và chọn chế độ nhận.

```mermaid
flowchart LR
    subgraph Producers
        N1["Node Manager<br/>quyết định Duyệt"]
        S1["Sensor<br/>quá 48 giờ"]
        A1["Agent<br/>rủi ro cao"]
    end
    subgraph Topics
        T1(["leave.approved"])
        T2(["ticket.sla.breached"])
        T3(["leave.risk.high"])
    end
    subgraph Consumers
        C1["HR Ops<br/>ACT: ghi nhận"]
        C2["Người nhận bàn giao<br/>INFORM"]
        C3["Cấp trên Manager<br/>ACT: xử lý thay"]
        C4["Kênh Teams #hr-alerts<br/>INFORM"]
    end
    N1 --> T1
    S1 --> T2
    A1 --> T3
    T1 --> C1
    T1 --> C2
    T2 --> C3
    T2 --> C4
    T3 --> C4
```

**Đặt tên tag:** `<miền>.<đối tượng>.<sự kiện>`, ví dụ `leave.approved`, `ot.cap.near`, `ticket.returned`, `ticket.sla.breached`, `recruit.budget.over`. Có 2 loại:

- **Tag hệ thống:** tự sinh cho mọi ticket, như `ticket.created`, `ticket.state.changed`, `ticket.closed`.
- **Tag tuỳ chỉnh:** HR gắn vào node, cạnh hoặc quyết định, ví dụ `hr.timesheet.update`.

**Subscription**

| Trường | Giá trị |
|---|---|
| Topic | `leave.approved` (cho phép wildcard: `leave.*`) |
| Bộ lọc | `ticket.legal_entity == "VN01"` |
| Consumer | Role (`hr_ops`), người cụ thể, nhóm, hoặc kênh (Teams channel, webhook) |
| Chế độ | **ACT**: tạo việc trong hộp việc, phải xác nhận đã xử lý, có SLA riêng · **INFORM**: chỉ gửi thông báo |
| Kênh | Teams, email, in-app, webhook |
| Gom tin | Gửi ngay / gom theo giờ / tóm tắt cuối ngày |
| Tắt nhắc | Ngoài giờ làm việc, ngày lễ |

**Đảm bảo giao nhận**

- **Ít nhất một lần (at-least-once):** consumer phải idempotent theo `event_id`.
- **Consumer ACT không xác nhận trong SLA:** publish `subscription.task.overdue` để chuyển cấp trên.
- **Phạm vi subscription:** gắn với **config version** (định nghĩa trong template), hoặc **toàn cục** (HR đăng ký cho mọi loại ticket).

---

## 7. Sensor (yêu cầu 6) và Notification hook (yêu cầu 7)

### 7.1 Sensor

Sensor theo dõi một điều kiện, khi điều kiện đạt thì thực hiện hành động.

| Loại sensor | Kích hoạt khi | Ví dụ |
|---|---|---|
| **Thời gian trong node** | Token ở một node quá X giờ làm việc | Manager chưa duyệt sau 24 giờ |
| **Mốc thời gian của ticket** | Trước hoặc sau một mốc | 1 ngày trước ngày bắt đầu nghỉ mà chưa duyệt |
| **Điều kiện dữ liệu** | Biểu thức trở thành đúng | Giấy tờ chưa nộp sau 30 ngày |
| **Lịch định kỳ** | Theo cron | 17:00 mỗi thứ Sáu gửi danh sách ticket chờ |

| Hành động | Ví dụ |
|---|---|
| `notify(người, mẫu)` | Nhắc Manager |
| `publish(tag)` | Publish `ticket.sla.breached` để subscription xử lý |
| `reassign(người)` | Chuyển ticket cho cấp trên |
| `transition(cạnh)` | Đưa token sang End (Hết hạn) |
| `repeat(chu kỳ, tối đa n lần)` | Nhắc lại mỗi 24 giờ, tối đa 3 lần |

**Cấu hình chung cho mọi sensor:**
- Tính theo **giờ làm việc** hay **giờ lịch**.
- **Lịch làm việc** theo pháp nhân.
- **Múi giờ** theo người nhận.
- **Khung tắt nhắc.**

### 7.2 Notification hook

Gắn trực tiếp vào node hoặc cạnh trong luồng duyệt, không cần tạo topic.

| Hook | Khi nào | Ví dụ |
|---|---|---|
| `on_enter(node)` | Token vào node | Báo Manager có đơn mới |
| `on_exit(node)` | Token rời node | Báo nhân viên "Manager đã xử lý" |
| `on_decision(node, quyết định)` | Khi chọn một quyết định | Khi "Yêu cầu bổ sung": báo nhân viên kèm lý do |
| `on_edge(cạnh)` | Khi đi qua một cạnh | Khi đi cạnh "nghỉ > 5 ngày": báo Quản lý dự án |

**Khi nào dùng hook, khi nào dùng tag:** hook dành cho **người trong luồng** (người gửi, người duyệt). Tag và subscription dành cho **bên ngoài luồng**, những bên muốn theo dõi nhiều loại ticket (HR Ops, C&B, kênh báo cáo).

---

## 8. Thời gian và version (yêu cầu 3)

### 8.1 Version của config (template)

| Trường | Ý nghĩa |
|---|---|
| `version` | Dạng `MAJOR.MINOR.PATCH`. **MAJOR:** đổi cấu trúc đồ thị (thêm hoặc bớt node, cạnh) · **MINOR:** đổi điều kiện, SLA, subscription · **PATCH:** sửa chữ, mẫu thông báo |
| Trạng thái | Draft, Published, Deprecated, Retired |
| `effective_from`, `effective_to` | Khoảng thời gian version được dùng cho **ticket mới** |
| `in_flight_policy` | Ticket đang chạy: `KEEP` (giữ version cũ) hoặc `MIGRATE` (chuyển sang version mới, kèm bảng ánh xạ node cũ sang node mới) |
| Người tạo, người duyệt | Thay đổi config cũng phải được duyệt (HR soạn, HR Lead duyệt) |

### 8.2 Version của ticket thật

Mỗi ticket ghi lại:

| Trường | Ví dụ |
|---|---|
| Số ticket | `LEAVE-2026-000123` |
| Config version đã ghim | `LEAVE_ANNUAL@2.1.0` |
| **Revision** | Tăng mỗi lần nội dung bị sửa: gửi lại sau khi bị trả về, duyệt một phần, sửa sau duyệt |
| Đường đi | Danh sách các node đã qua, kể cả lần quay lại |

Hiển thị trên ticket: `LEAVE-2026-000123 · v2.1.0 · rev 3`. Mỗi revision lưu **ảnh chụp dữ liệu form**, để người duyệt so sánh được rev 2 với rev 3.

### 8.3 Thời gian trong config

| Cấp | Cấu hình |
|---|---|
| Ticket | Kiểu thời gian sự kiện (khoảng ngày, giờ…), thời hạn tổng của ticket, báo trước, cho gửi lùi ngày |
| Node | SLA xử lý, giờ làm việc hay giờ lịch |
| Sensor | Mốc kích hoạt, chu kỳ lặp |
| Subscription | Cách gom tin, khung tắt nhắc |
| Chung | Lịch làm việc, ngày lễ theo pháp nhân, múi giờ |

---

## 9. Ví dụ: Ticket nghỉ phép năm dạng đồ thị

```mermaid
flowchart TD
    S(("Start<br/>Nhân viên gửi")) --> AG{{"Agent leave_checker<br/>ADVISORY"}}
    AG --> G1{"Gate: ALL<br/>đủ số dư · không trùng · kỳ chưa khoá"}
    G1 -- "mở" --> M["Human: Manager"]
    G1 -- "đóng" --> S
    M -- "Duyệt, so_ngay ≤ 5" --> SYS["System: trừ phép, ghi bảng công"]
    M -- "Duyệt, so_ngay > 5" --> H["Human: Trưởng bộ phận"]
    M -. "Yêu cầu bổ sung (backward)" .-> S
    M -- "Từ chối" --> ER(("End: Từ chối"))
    H -- "Duyệt" --> SYS
    H -. "Trả về Manager (backward)" .-> M
    H -- "Từ chối" --> ER
    SYS -- "OK" --> EA(("End: Đã duyệt"))
    SYS -- "Lỗi" --> OPS["Human: HR Ops"]
    OPS --> EA
```

Hook, sensor và tag gắn trên đồ thị này:

| Gắn ở | Loại | Cấu hình |
|---|---|---|
| Node Manager | Sensor | Sau 24 giờ làm việc: nhắc Manager · sau 48 giờ: `reassign(manager_of(Manager))` + publish `ticket.sla.breached` |
| Node Manager | Hook `on_decision(Yêu cầu bổ sung)` | Báo nhân viên kèm lý do |
| Cạnh Manager → Trưởng BP | Hook `on_edge` | Báo Quản lý dự án (INFORM) |
| Ticket | Sensor mốc thời gian | 1 ngày trước ngày nghỉ mà chưa tới End: báo Manager và nhân viên |
| End (Đã duyệt) | Tag | `leave.approved` → HR Ops (ACT: kiểm tra bảng công), người nhận bàn giao (INFORM), kênh Teams của team (INFORM) |
| Agent | Tag | `leave.risk.high` khi rủi ro cao → Trưởng BP (INFORM) |

Vòng đời token khi có một lần bị trả về:

```mermaid
sequenceDiagram
    participant NV as Nhân viên
    participant AG as Agent
    participant M as Manager
    participant H as Trưởng BP
    participant BUS as Topic bus
    NV->>AG: Gửi (rev 1, config 2.1.0)
    AG-->>M: Gợi ý của AI: rủi ro trung bình
    M->>H: Duyệt (so_ngay = 7)
    H-->>M: Trả về Manager: "Ai làm thay task X?"
    M-->>NV: Yêu cầu bổ sung người nhận bàn giao
    NV->>AG: Gửi lại (rev 2)
    AG-->>M: Gợi ý của AI: rủi ro thấp
    M->>H: Duyệt
    H->>BUS: Duyệt → publish leave.approved
    BUS-->>NV: INFORM: đơn đã duyệt
```

---

## 10. Cấu hình mẫu (YAML)

```yaml
ticket_type: LEAVE_ANNUAL
version: 2.1.0
status: draft
effective_from: 2027-01-01
in_flight_policy: KEEP
calendar: legal_entity_working_calendar
timezone: recipient

nodes:
  - { id: start, type: start }
  - id: checker
    type: agent
    role: leave_checker
    instruction: "Kiểm tra trùng lịch team và rủi ro dự án. Không quyết định duyệt."
    tools: [get_team_calendar, get_project_deadlines, read_leave_balance]
    deny_tools: [approve_ticket, update_balance]
    output_schema: { risk: enum[low, medium, high], reasons: list, summary: text }
    authority: ADVISORY
    timeout: 60s
    on_error: skip
  - id: gate_valid
    type: gate
    mode: ALL
    conditions: ["balance.enough", "!overlap", "!period.locked"]
  - id: manager
    type: human
    assignee: line_manager_of(subject)
    decisions: [approve, partial_approve, request_info, reject]
    require_reason: [request_info, reject]
    field_acl: { reason: view, medical_doc: hidden, days: edit }
    sla: { remind_after: 24h, escalate_after: 48h, basis: working_hours }
    sensors:
      - { after: 24h, do: notify(assignee, tpl.remind) }
      - { after: 48h, do: [reassign(manager_of(assignee)), publish(ticket.sla.breached)] }
    hooks:
      on_decision.request_info: notify(subject, tpl.need_info)
  - id: head
    type: human
    assignee: head_of_unit(subject)
    decisions: [approve, return_to_manager, reject]
    max_returns: 3
  - { id: apply, type: system, actions: [deduct_balance, write_timesheet] }
  - { id: hr_ops, type: human, assignee: pool(hr_ops), decisions: [done] }
  - { id: end_ok, type: end, outcome: approved, publish: [leave.approved] }
  - { id: end_rej, type: end, outcome: rejected, publish: [leave.rejected] }

edges:
  - { from: start, to: checker }
  - { from: checker, to: gate_valid }
  - { from: gate_valid, to: manager, when: open }
  - { from: gate_valid, to: start, when: closed, direction: backward }
  - { from: manager, to: head, on: approve, guard: "form.days > 5", priority: 1 }
  - { from: manager, to: apply, on: approve, default: true, priority: 2 }
  - { from: manager, to: start, on: request_info, direction: backward, resume: origin }
  - { from: manager, to: end_rej, on: reject }
  - { from: head, to: apply, on: approve }
  - { from: head, to: manager, on: return_to_manager, direction: backward }
  - { from: head, to: end_rej, on: reject }
  - { from: apply, to: end_ok, on: success }
  - { from: apply, to: hr_ops, on: error }
  - { from: hr_ops, to: end_ok, on: done }
  - from: manager
    to: head
    hooks: { on_edge: notify(project_manager_of(subject), tpl.fyi) }

ticket_sensors:
  - { before: form.start_date - 1d, if: "!state.closed", do: notify([assignee, subject], tpl.urgent) }

subscriptions:
  - { topic: leave.approved, consumer: role(hr_ops), mode: ACT, sla: 8h, channel: [inapp] }
  - { topic: leave.approved, consumer: field(handover_to), mode: INFORM, channel: [teams] }
  - { topic: ticket.sla.breached, consumer: channel(teams:#hr-alerts), mode: INFORM, digest: hourly }
  - { topic: leave.risk.high, consumer: role(head_of_unit), mode: INFORM }
```

---

## 11. Kiểm tra bắt buộc trước khi xuất bản config

| # | Quy tắc | Lý do |
|---|---|---|
| V1 | Có đúng một Start; mọi node đi tới được ít nhất một End | Không có ticket bị kẹt |
| V2 | Mỗi quyết định của node Human gắn với đúng một cạnh | Người duyệt không bấm vào "ngõ cụt" |
| V3 | Mỗi node có cạnh `default` hoặc các guard phủ kín mọi trường hợp | Không kẹt token |
| V4 | Cạnh backward chỉ trỏ về node tổ tiên, có `max_returns` | Tránh vòng lặp vô hạn |
| V5 | Không có đường tới `End (Đã duyệt)` mà không qua node Human | AI không tự duyệt |
| V6 | Agent không có tool nằm trong danh sách cấm của hệ thống | An toàn |
| V7 | Mỗi subscription ACT có consumer đang tồn tại và có SLA | Không ai bị giao việc mồ côi |
| V8 | Node Human có trường bắt buộc thì người đó được quyền xem trường ấy | Không duyệt "mù" |
| V9 | Sensor có giới hạn lặp | Tránh spam thông báo |
| V10 | Mô phỏng ít nhất 3 kịch bản (đi thẳng, bị trả về, quá hạn) chạy đến End | Kiểm thử trước khi dùng thật |

---

## 12. Ảnh hưởng tới giao diện cấu hình

| Màn hình | Thay đổi so với prototype hiện tại |
|---|---|
| Luồng duyệt | Đổi từ danh sách bước sang **canvas đồ thị**: kéo thả node, nối cạnh, cạnh backward nét đứt |
| Thuộc tính node | Các tab: Người xử lý · Quyết định và cạnh · Quyền trường · SLA và Sensor · Hook thông báo · Tag. Node Agent có thêm Instruction · Tools · Kết quả |
| Thuộc tính cạnh | Quyết định kích hoạt, guard, priority, hướng, hook `on_edge`, tag |
| Màn hình mới: Tag và Subscription | Danh mục tag, danh sách subscription theo topic, chế độ ACT/INFORM |
| Mô phỏng | Chạy token từng bước trên đồ thị; chọn quyết định tại từng node; xem event và các bên nhận |
| Phiên bản | So sánh 2 version trên đồ thị (node thêm, bớt, đổi) và chọn `in_flight_policy` |

---

## 13. Câu hỏi mở

- [ ] Agent có được chế độ `ROUTE` không, hay chỉ `ADVISORY` trong giai đoạn đầu?
- [ ] Khi `MIGRATE` ticket đang chạy sang version mới, ai duyệt bảng ánh xạ node?
- [ ] Topic bus dùng Kafka thật, hay bảng outbox trong database cho giai đoạn đầu?
- [ ] Người ngoài luồng (consumer INFORM) có được mở xem chi tiết ticket không, hay chỉ thấy nội dung thông báo?
- [ ] Giới hạn `max_returns` mặc định là bao nhiêu? Vượt giới hạn thì chuyển ai?
- [ ] HR công ty con có được tự tạo tag và subscription, hay chỉ HR tập đoàn?
