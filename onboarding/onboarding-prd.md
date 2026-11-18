# M1 — Onboarding: PRD

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026
>
> Chủ sở hữu: @Tùng · Người soạn: BA/HR (AI hỗ trợ soạn nháp)

[← Về README](../README.md) · [Scope](scope.md) · [User stories](user-stories.md) · [INVEST](invest-requirements.md) · [Information architecture](information-architecture.md) · [Requirements gốc](01-requirements.md) · [Business rules](../requirements/business-rules.md)

## 1. Tóm tắt

Onboarding được tổ chức theo **process**: một kế hoạch theo timeline cho một người, hoặc một đợt nhiều người cùng ngày đi làm (D0). Mọi người trong process đi qua cùng các **chặng** do HR quản lý; khác nhau theo người chỉ ở hội nhập phòng ban, thiết bị, hậu cần và giấy tờ. Mỗi chặng có người phụ trách (phòng ban hoặc người cụ thể) nhận qua **ticket** và có **kết quả cần đạt** giao cho từng bên. AI soạn nháp, gợi ý và cảnh báo; con người gửi, duyệt và xác nhận (AI-1…AI-5).

Problem, goals, non-goals và hiện trạng prototype ở [scope.md](scope.md).

## 2. Các lớp feature

```mermaid
flowchart TB
    subgraph L6["L6 · Kiểm soát và truy vết"]
      F13["F-ONB-13 Bảng theo dõi HR"]
      F22["F-ONB-22 Tài liệu import/export"]
      F15["F-ONB-15 Đóng hồ sơ"]
    end
    subgraph L5["L5 · AI hỗ trợ"]
      F23["F-ONB-23 Trợ lý nhập liệu, kế hoạch"]
      F26["F-ONB-26 Agent trong việc checklist"]
      F06["F-ONB-06 OCR, AI check"]
    end
    subgraph L4["L4 · Trải nghiệm các bên"]
      F05["F-ONB-05 Cổng người mới"]
      F24["F-ONB-24 Màn theo dõi chung"]
      F09["F-ONB-09…12 Định hướng, hội nhập, ký"]
    end
    subgraph L3["L3 · Hồ sơ và giấy tờ"]
      F07["F-ONB-07 Đối chiếu bản cứng"]
      F08["F-ONB-08 Thư, nhắc lịch"]
    end
    subgraph L2["L2 · Điều phối"]
      F18["F-ONB-18 Chỉ định, chấp nhận/từ chối"]
      F21["F-ONB-21 Tạo ticket tuỳ chỉnh"]
      F20["F-ONB-20 Kết quả cần đạt"]
      F04["F-ONB-04 Ticket back-office"]
    end
    subgraph L1["L1 · Lập kế hoạch (engine)"]
      F16["F-ONB-16 Process một / nhiều người"]
      F17["F-ONB-17 Timeline chặng"]
      F19["F-ONB-19 Khác nhau theo người"]
      F03["F-ONB-03 Checklist chuẩn bị đa bên"]
      F01["F-ONB-01 Mẫu onboarding"]
    end
    L1 --> L2 --> L3 --> L4
    L5 -. "hỗ trợ" .-> L1
    L5 -. "hỗ trợ" .-> L2
    L5 -. "hỗ trợ" .-> L3
    L2 --> L6
```

| Lớp | Mục đích | Feature | Phát hành |
|---|---|---|---|
| **L1 Lập kế hoạch** | Biến một đợt người mới thành kế hoạch có giờ, địa điểm, người phụ trách | F-ONB-01 Mẫu · F-ONB-02 Khởi tạo hồ sơ · F-ONB-03 Checklist chuẩn bị đa bên · **F-ONB-16** Process một / nhiều người · **F-ONB-17** Timeline chặng (stepper) · **F-ONB-19** Khác nhau theo người | P1 |
| **L2 Điều phối** | Giao đúng người, biết sớm ai nhận, ai từ chối | F-ONB-04 Ticket back-office · F-ONB-14 Đổi ngày, no-show · **F-ONB-18** Chỉ định phòng ban / người theo lịch rảnh, chấp nhận/từ chối · **F-ONB-20** Kết quả cần đạt theo chặng · **F-ONB-21** Tạo ticket tuỳ chỉnh | P1 (F-ONB-14: P3) |
| **L3 Hồ sơ, giấy tờ** | Hồ sơ đủ, đúng, có đối chiếu | F-ONB-07 Đối chiếu bản cứng · F-ONB-08 Thư, nhắc lịch · F-ONB-12 Theo dõi ký | P1–P3 |
| **L4 Trải nghiệm các bên** | Mỗi bên thấy đúng việc của mình | F-ONB-05 Cổng người mới · F-ONB-09 Định hướng · F-ONB-10 Bài thu hoạch · F-ONB-11 Kế hoạch phòng ban · **F-ONB-24** Màn theo dõi chung · **F-ONB-25** Hỏi đáp trên cổng | P2–P3 |
| **L5 AI hỗ trợ** | Giảm nhập tay, soạn nháp, chỉ ra rủi ro | F-ONB-06 OCR, AI check · **F-ONB-23** Trợ lý nhập liệu và kế hoạch · **F-ONB-26** Agent trong việc checklist | P1 (soạn nháp) · P2 |
| **L6 Kiểm soát, truy vết** | Biết ai làm gì, ai tạo tài liệu gì | F-ONB-13 Bảng theo dõi · F-ONB-15 Đóng hồ sơ · **F-ONB-22** Tài liệu import/export | P1–P3 |

### Feature mới (bổ sung từ prototype v2)

F-ONB-01…15 giữ nguyên định nghĩa ở [01-requirements.md](01-requirements.md#4-features).

| ID | Feature | Mô tả | Lớp | Phát hành | Prototype |
|---|---|---|---|---|---|
| F-ONB-16 | Process onboarding | Tạo kế hoạch cho một người hoặc một đợt nhiều người cùng D0; nhập tên đợt, chức danh, phòng ban từng người; trạng thái Nháp → Đang chạy → Hoàn tất | L1 | P1 | v2 · Process onboarding |
| F-ONB-17 | Timeline chặng | Chặng có giờ bắt đầu/kết thúc hoặc hạn, địa điểm, việc người mới cần làm, tài liệu; nhóm Trước ngày đầu / Ngày đầu / Tuần đầu; stepper ngang đánh số | L1 | P1 | v2 · stepper |
| F-ONB-18 | Chỉ định phụ trách | Gửi ticket tới phòng ban (phòng tự phân công) hoặc chọn người cụ thể theo lịch rảnh; người nhận chấp nhận hoặc từ chối kèm lý do | L2 | P1 | v2 · khối Phụ trách |
| F-ONB-19 | Khác nhau theo người | Chặng bật "khác nhau theo người" có bảng giá trị riêng: thiết bị, hậu cần, giấy tờ, phòng ban | L1 | P1 | v2 · bảng theo người |
| F-ONB-20 | Kết quả cần đạt | Mỗi chặng có danh sách kết quả, mỗi kết quả giao cho một bên; bên được giao, HR hoặc người mới đánh done; ghi ai, lúc nào; việc giao cho "Người mới" theo dõi từng người | L2 | P1 | v2 · khối Kết quả cần đạt |
| F-ONB-21 | Tạo ticket tuỳ chỉnh | Drawer: người nhận, hạn chấp nhận, cách gửi (chỉ ticket / ticket kèm email), mô tả theo mẫu hoặc AI tổng hợp, kèm kết quả cần đạt, bảng theo người, tài liệu | L2 | P1 | v2 · drawer ticket |
| F-ONB-22 | Tài liệu import/export | Tab Đã import (nguồn, dùng ở chặng nào) và Đã export (ticket, email, nội dung AI; ghi người tạo, có AI hay không) | L6 | P2 | v2 · cột phải |
| F-ONB-23 | Trợ lý nhập liệu và kế hoạch | Nhập người mới từ eHiring, Excel, OCR, dán danh sách; liên kết nguồn; kiểm tra xung đột lịch, dời giờ, thêm chặng, tóm tắt; mọi thay đổi chờ HR bấm Áp dụng | L5 | P2 · chờ Q-27 | v2 · chat phải |
| F-ONB-24 | Màn theo dõi chung | HR, người mới, back-office, quản lý cùng xem tiến độ theo giai đoạn, thông tin chính được ghim, kênh trao đổi | L4 | P2 | tracker |
| F-ONB-25 | Hỏi đáp trên cổng người mới | Người mới hỏi về lịch, địa điểm, người liên hệ; trả lời từ dữ liệu process | L4 | Đề xuất · chờ Q-27 | newhire |
| F-ONB-26 | Agent trong việc checklist | Trong drawer việc: `/soan`, `/tomtat`, `/viecnho`, `/email` hoặc nút "Nhờ agent"; kết quả có nút Áp dụng | L5 | P1 | v2 · drawer checklist |

## 3. User stories theo lớp

Chi tiết câu chuyện và acceptance criteria ở [user-stories.md](user-stories.md); đánh giá INVEST ở [invest-requirements.md](invest-requirements.md).

| Lớp | User stories |
|---|---|
| L1 Lập kế hoạch | US-ONB-01, 18, 20, 27, 34 |
| L2 Điều phối | US-ONB-02, 03, 15, 16, 21, 22, 23, 24, 25, 26, 29 |
| L3 Hồ sơ, giấy tờ | US-ONB-07, 08, 09, 10 |
| L4 Trải nghiệm các bên | US-ONB-04, 05, 06, 11, 12, 13, 14, 17, 31, 32 |
| L5 AI hỗ trợ | US-ONB-19, 30, 33 (và phần AI của US-ONB-24) |
| L6 Kiểm soát, truy vết | US-ONB-04, 28 |

## 4. Use cases

UC-ONB-01…12 giữ nguyên ở [01-requirements.md](01-requirements.md#5-use-cases). UC-ONB-02 (khởi tạo hồ sơ) được thực hiện qua UC-ONB-13: process tạo ra một hồ sơ cho mỗi người (BR-ONB-01).

| ID | Use case | Actor chính | Luồng chính | Ngoại lệ | Vai trò AI |
|---|---|---|---|---|---|
| UC-ONB-13 | Lập và phát hành process onboarding | HR | Chọn một người / nhiều người → nhập tên đợt, D0, danh sách → hệ thống sinh chặng từ mẫu → HR chỉnh chặng, chỉ định, khác nhau theo người → Phát hành: kiểm tra → gửi ticket còn lại → mở cổng người mới → tạo hồ sơ từng người | Thiếu chức danh, phòng ban, địa điểm; chặng bị từ chối: không cho phát hành, liệt kê lỗi | Kiểm tra xung đột, tóm tắt kế hoạch |
| UC-ONB-14 | Chỉ định phụ trách chặng | HR, người hỗ trợ, trưởng bộ phận | Chọn phòng ban → ticket tới hàng đợi → trưởng bộ phận phân công; **hoặc** tìm người → xem lịch rảnh → gửi ticket → người nhận chấp nhận / từ chối | Người bận: cảnh báo trước khi gửi · Từ chối: chặng chuyển "Cần xử lý", HR chọn người khác · Quá hạn chấp nhận: nhắc, leo thang | Gợi ý người rảnh |
| UC-ONB-15 | Tạo ticket tuỳ chỉnh | HR | Bấm tạo ticket → drawer điền sẵn → chọn cách gửi → mô tả theo mẫu hoặc nhờ AI tổng hợp → chọn đính kèm → (email) điền người nhận, tiêu đề, nội dung → Tạo | Thiếu tiêu đề, mô tả, email không hợp lệ: chặn, chỉ ô lỗi | Soạn mô tả, soạn email; có nhãn, HR sửa trước khi gửi |
| UC-ONB-16 | Theo dõi và xác nhận kết quả cần đạt | Bên được giao, HR, người mới | Bên được giao đánh done → ghi người, vai trò, thời điểm; việc của người mới: từng người tự xác nhận | HR đánh thay: ghi "đánh thay" · Bỏ done: HR mở lại, ghi log · Đổi người được giao: trạng thái done bị xoá nếu đổi giữa "Người mới" và bên khác | — |
| UC-ONB-17 | Nhập người mới từ nguồn | HR | Chọn nguồn (eHiring, Excel, OCR, dán danh sách) → hệ thống trích xuất → HR tích chọn → Thêm vào process | Trường tin cậy thấp: để trống, đánh dấu (BR-DOC-02) · Trùng người đã có: bỏ qua, báo | OCR, trích xuất, đánh dấu độ tin cậy |
| UC-ONB-18 | Trao đổi trên màn theo dõi chung | HR, người mới, back-office, quản lý | Mở màn theo dõi → xem giai đoạn, việc theo bên → gửi tin ở kênh chung hoặc nội bộ → ghim thông tin chính | Người mới không thấy kênh nội bộ | Tóm tắt luồng trao đổi |

## 5. User flow

### 5.1 Vòng đời onboarding

```mermaid
flowchart LR
    A["Ứng viên nhận offer"] --> B["UC-ONB-13<br/>HR lập process"]
    B --> C["Phát hành"]
    C --> D["Ticket tới phòng ban<br/>hoặc người cụ thể"]
    C --> E["Mở cổng người mới"]
    C --> F["Hồ sơ từng người"]
    D --> G{"Chấp nhận?"}
    G -- "Từ chối" --> H["HR chỉ định lại"] --> D
    G -- "Chấp nhận" --> I["Thực hiện,<br/>đánh done kết quả"]
    E --> J["Nộp hồ sơ, OCR"]
    I --> K{"D-1: sẵn sàng?"}
    J --> K
    K -- "Chưa" --> L["Cảnh báo, leo thang"] --> K
    K -- "Rồi" --> M["D0: ngày đầu theo timeline"]
    M --> N["Tuần đầu, hội nhập"] --> O["Đóng hồ sơ →<br/>đánh giá thử việc"]
```

### 5.2 HR lập và phát hành process (UC-ONB-13)

```mermaid
flowchart TD
    S["Process onboarding"] --> T{"Một người<br/>hay nhiều người?"}
    T --> U["Nhập tên đợt, D0,<br/>người mới"]
    U --> V["Màn soạn: chặng sinh từ mẫu"]
    V --> W["Nhập thêm người<br/>(eHiring, Excel, OCR)"]
    V --> X["Chỉnh chặng: giờ, địa điểm,<br/>việc người mới, tài liệu"]
    V --> Y["Bật khác nhau theo người"]
    V --> Z["Chỉ định phụ trách,<br/>tạo ticket"]
    V --> AA["Checklist chuẩn bị:<br/>giao việc, ghi chú, agent"]
    W & X & Y & Z & AA --> AB["Xem như người mới"]
    AB --> AC{"Phát hành:<br/>còn lỗi?"}
    AC -- "Có" --> AD["Danh sách lỗi"] --> V
    AC -- "Không" --> AE["Gửi ticket còn lại,<br/>mở cổng, tạo hồ sơ"]
```

### 5.3 Chỉ định người cụ thể và phản hồi (UC-ONB-14, UC-ONB-15)

```mermaid
sequenceDiagram
    actor HR
    participant H as HRM
    actor P as Người hỗ trợ
    HR->>H: Tìm người, xem lịch rảnh
    H-->>HR: Danh sách người, trạng thái rảnh/bận
    HR->>H: Chọn người → mở drawer ticket
    HR->>H: Mô tả theo mẫu hoặc "Nhờ AI tổng hợp"
    H-->>HR: Nháp có nhãn AI
    HR->>H: Sửa, bấm Tạo ticket (kèm email nếu chọn)
    H->>P: Ticket + thông báo
    alt Chấp nhận
        P->>H: Chấp nhận
        H-->>HR: Chặng "Đã có người nhận"
    else Từ chối
        P->>H: Từ chối, lý do
        H-->>HR: Chặng "Cần xử lý", gợi ý người khác
    else Quá hạn
        H->>P: Nhắc
        H-->>HR: Leo thang
    end
```

### 5.4 Kết quả cần đạt (UC-ONB-16)

```mermaid
stateDiagram-v2
    [*] --> ChuaXong: Kết quả được tạo, giao cho một bên
    ChuaXong --> Xong: Bên được giao đánh done
    ChuaXong --> Xong: HR đánh done (ghi "HR")
    ChuaXong --> Xong: Người mới xác nhận đã nhận
    Xong --> ChuaXong: HR mở lại (ghi log)
    state "Giao cho Người mới" as NM {
      [*] --> TungNguoi: Mỗi người tự xác nhận
      TungNguoi --> DuNguoi: Tất cả đã xác nhận
    }
    ChuaXong --> NM: who = Người mới
    NM --> Xong: Đủ người
```

### 5.5 Người mới nộp hồ sơ (UC-ONB-04, 05)

```mermaid
flowchart LR
    A["Nhận thư mời<br/>(HR bấm gửi)"] --> B["Đăng nhập cổng"]
    B --> C["Đồng ý xử lý dữ liệu<br/>BR-DOC-01"]
    C --> D["Tải từng giấy tờ"]
    D --> E["OCR + AI check"]
    E --> F["Người mới xem, sửa"]
    F --> G["Gửi"]
    G --> H["HR Admin rà trường<br/>tin cậy thấp, định danh"]
    H --> I{"Còn cờ bất nhất?"}
    I -- "Có" --> J["Yêu cầu bổ sung"] --> D
    I -- "Không" --> K["Đã chấp nhận"] --> L["D0: đối chiếu bản gốc"]
```

### 5.6 Đổi ngày đi làm, không nhận việc (UC-ONB-11)

```mermaid
flowchart TD
    A["HR đổi D0 của process"] --> B["Mọi chặng, hạn chưa xong<br/>dời theo (BR-ONB-03)"]
    B --> C["Người phụ trách được báo;<br/>người bận ở lịch mới: cảnh báo"]
    D["Người mới không nhận việc"] --> E["Gỡ người khỏi process<br/>(ghi lý do)"]
    E --> F["Đóng ticket đang mở;<br/>ticket thu hồi thứ đã cấp (BR-ONB-12)"]
```

## 6. Business rules bổ sung (đề xuất)

Đưa vào [business-rules.md](../requirements/business-rules.md) khi chốt.

| ID | Rule | Nguồn |
|---|---|---|
| BR-ONB-15 | Kết quả cần đạt được đánh done bởi bên được giao, HR, hoặc người mới (với việc người mới đã nhận). Luôn ghi người, vai trò, thời điểm; HR đánh thay ghi rõ | Q-29 |
| BR-ONB-16 | Process chỉ phát hành khi: có ít nhất một người mới đủ họ tên, chức danh, phòng ban; mọi chặng có địa điểm; không chặng nào ở trạng thái từ chối | UC-ONB-13 |
| BR-ONB-17 | Ticket tới người cụ thể phải được chấp nhận trước hạn (mặc định 17:00 ngày làm việc kế tiếp, cấu hình). Quá hạn thì nhắc, sau đó báo HR | UC-ONB-14 |
| BR-ONB-18 | Giá trị "khác nhau theo người" do HR nhập hoặc lấy từ mẫu theo vị trí; ticket của chặng đó luôn kèm bảng giá trị theo người | F-ONB-19 |
| BR-ONB-19 | Tài liệu đã export ghi người tạo và cờ "có AI"; nội dung AI chỉ vào đã export khi HR gửi hoặc bấm Áp dụng | BR-COM-02 |

## 7. Chỉ số và đo lường

| Goal | Cách đo trong hệ thống |
|---|---|
| G1 | Thời điểm done của kết quả "Bàn giao laptop", "Tạo tài khoản" so với 09:00 D0 |
| G4 | Kết quả cần đạt done trước hạn chặng / tổng kết quả |
| G7 | Chặng có người phụ trách ở trạng thái Đã nhận tại D-3 / tổng chặng |
| G8 | Thời gian từ tạo process tới phát hành (log) |
| G3 | Trường OCR giữ nguyên / tổng trường OCR (BR-DOC-11) |

## 8. Phụ thuộc và rủi ro riêng của M1

| # | Phụ thuộc / rủi ro | Ảnh hưởng | Giảm thiểu |
|---|---|---|---|
| R-ONB-01 | Lịch rảnh không có nguồn tin cậy (Q-28) | Chỉ định sai người | V1 nhập lịch trong HRM; người nhận vẫn có quyền từ chối |
| R-ONB-02 | Back-office không phản hồi ticket | Không biết chặng có người nhận | BR-ONB-17 nhắc, leo thang; báo cáo theo bộ phận |
| R-ONB-03 | Chat trợ lý trái quyết định họp 15/11 (Q-27) | Phải bỏ F-ONB-23, 25 | Mọi tính năng của trợ lý đều có đường thay bằng nút, form |
| R-ONB-04 | Người mới đánh done thay bên phụ trách | Done sai | Chỉ cho "xác nhận đã nhận"; bên phụ trách vẫn phải done phần của mình (Q-29) |
