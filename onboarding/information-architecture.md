# M1 — Onboarding: Information architecture

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Về README](../README.md) · [Scope](scope.md) · [PRD](onboarding-prd.md) · [User stories](user-stories.md) · [INVEST](invest-requirements.md) · [Design system](../design-system/README.md)

Tài liệu mô tả cấu trúc thông tin, màn hình, quyền và trạng thái giao diện. Chưa gồm data model chi tiết, API, kiến trúc C4.

## 1. Nguyên tắc tổ chức thông tin

1. **Process là trục chính, người là trục phụ.** HR làm việc trên process (một đợt, một D0); mỗi người mới có hồ sơ riêng nhưng chỉ khác ở các chặng bật "khác nhau theo người".
2. **Thời gian trước, bộ phận sau.** Chặng xếp theo thời gian (Trước ngày đầu → Ngày đầu → Tuần đầu), không xếp theo phòng ban. Bộ phận là thuộc tính "phụ trách" của chặng.
3. **Mỗi việc có chủ.** Mọi chặng, việc chuẩn bị, kết quả cần đạt đều hiện người hoặc phòng ban được giao; không có việc vô chủ.
4. **Trạng thái nhìn được ở mọi tầng.** Process → chặng (màu stepper) → kết quả (x/y) → từng người. Trạng thái luôn có chữ, không chỉ màu (NFR-UX-04).
5. **Chi tiết mở tại chỗ.** Chi tiết người mới, việc chuẩn bị, tạo ticket mở bằng drawer trên màn soạn; không rời màn đang làm.
6. **AI là lớp gợi ý.** Mọi nội dung AI có nhãn, nút Áp dụng / Bỏ qua; không gửi, không duyệt thay người (AI-1).
7. **Mỗi bên một không gian.** HR (web), back-office (hộp ticket), quản lý (người mới của team), người mới (cổng), tất cả gặp nhau ở màn theo dõi chung.

## 2. Sitemap

Mã: `P` trang · `D` drawer · `M` modal. Route là đề xuất cho frontend.

```text
HR Onboarding / HR Admin (web)
├── /onboarding ..................................... P-ONB-01 Tổng quan (bảng theo dõi, sẵn sàng D-1)
├── /onboarding/processes?status= ................... P-ONB-02 Danh sách process
│   └── modal ....................................... M-ONB-01 Tạo process (một người / nhiều người)
├── /onboarding/processes/:id?step= ................. P-ONB-03 Soạn process
│   ├── drawer ...................................... D-ONB-01 Việc chuẩn bị (ghi chú, tài liệu, agent)
│   ├── drawer ...................................... D-ONB-02 Người mới (xem, sửa chi tiết)
│   ├── drawer ...................................... D-ONB-03 Tạo ticket (mẫu, AI, email)
│   ├── modal ....................................... M-ONB-02 Xem như người mới
│   ├── modal ....................................... M-ONB-03 Phát hành / danh sách lỗi
│   ├── modal ....................................... M-ONB-04 Xác nhận chọn người đang bận
│   └── modal ....................................... M-ONB-05 Xem tài liệu đã export
├── /onboarding/cases/:id?tab=checklist|docs|mail|log  P-ONB-04 Hồ sơ một người mới
├── /onboarding/review .............................. P-ONB-05 Hàng đợi kiểm tra giấy tờ        (HR Admin)
├── /onboarding/review/:caseId ...................... P-ONB-06 Kiểm tra giấy tờ, OCR, đối chiếu  (HR Admin)
├── /onboarding/sessions ............................ P-ONB-07 Định hướng, đào tạo               (HR, L&D)
└── /onboarding/templates, /:id ..................... P-ONB-08 Mẫu onboarding

Back-office, người hỗ trợ (dùng nền tảng ticket M3)
├── /tickets?box=mine|dept .......................... P-ONB-09 Hộp ticket của tôi / của phòng
└── /tickets/:id .................................... P-ONB-10 Chi tiết ticket thực hiện

Chung nhiều bên
└── /onboarding/track/:caseId?channel=common|internal  P-ONB-11 Màn theo dõi chung

Người mới (cổng, tài khoản tạm)
├── /portal ......................................... P-ONB-12 Trang chủ cổng (việc cần làm, thẻ điều hướng)
├── /portal/documents ............................... P-ONB-13 Nộp hồ sơ
├── /portal/profile ................................. P-ONB-14 Thông tin cá nhân
├── /portal/policies ................................ P-ONB-15 Policy cần đọc
├── /portal/schedule ................................ P-ONB-16 Lịch, hành trình
├── /portal/contracts ............................... P-ONB-17 Hợp đồng, giấy tờ ký
└── /portal/assessments ............................. P-ONB-18 Bài thu hoạch

Quản lý trực tiếp
├── /team/onboarding ................................ P-ONB-20 Người mới của team
└── /team/onboarding/:caseId/plan ................... P-ONB-19 Kế hoạch hội nhập

Hệ thống: /403 Không có quyền · /404 Không tìm thấy
```

## 3. Phân cấp màn hình và điều hướng

```mermaid
flowchart TB
    P01["P-ONB-01 Tổng quan"] --> P02["P-ONB-02 Danh sách process"]
    P01 --> P04["P-ONB-04 Hồ sơ người mới"]
    P02 -->|"Tạo"| M01["M-ONB-01 Tạo process"]
    M01 --> P03["P-ONB-03 Soạn process"]
    P02 -->|"mở dòng"| P03
    P03 --> D01["D-ONB-01 Việc chuẩn bị"]
    P03 --> D02["D-ONB-02 Người mới"]
    P03 --> D03["D-ONB-03 Tạo ticket"]
    P03 --> M02["M-ONB-02 Xem như người mới"]
    P03 --> M03["M-ONB-03 Phát hành"]
    M03 -->|"phát hành"| P04
    M03 -->|"phát hành"| P12["P-ONB-12 Cổng người mới"]
    D03 -->|"ticket"| P09["P-ONB-09 Hộp ticket"]
    P09 --> P10["P-ONB-10 Chi tiết ticket"]
    P04 --> P11["P-ONB-11 Theo dõi chung"]
    P05["P-ONB-05 Hàng đợi giấy tờ"] --> P06["P-ONB-06 Kiểm tra giấy tờ"]
    P04 -->|"tab Giấy tờ"| P06
    P12 --> P13["P-ONB-13 Nộp hồ sơ"] & P15["P-ONB-15 Policy"] & P16["P-ONB-16 Lịch"] & P17["P-ONB-17 Hợp đồng"] & P18["P-ONB-18 Bài thu hoạch"]
    P12 --> P11
    P20["P-ONB-20 Team"] --> P19["P-ONB-19 Kế hoạch hội nhập"]
    P20 --> P11
```

### 3.1 Khung ứng dụng HR

| Vùng | Nội dung | Ghi chú |
|---|---|---|
| Thanh trên | Logo HRM · tên phân hệ · ngày hôm nay · đổi sáng/tối · người dùng | Cao 48px |
| Sidebar | Nhóm Onboarding (Tổng quan, Process onboarding, Kiểm tra giấy tờ, Định hướng, Mẫu) · nhóm Phân hệ khác | Mở 3/12 chiều ngang; thu gọn chỉ icon 64px. Vào P-ONB-03 tự thu gọn, trừ khi người dùng đã tự chọn |
| Nội dung | Breadcrumb · tiêu đề · hành động trang · thân trang | |

### 3.2 Bố cục P-ONB-03 Soạn process

```text
┌ Header: breadcrumb · tên process · trạng thái · meta (loại, D0, số người, cập nhật) · [Xem như người mới] [Lưu nháp] [Phát hành]
├──────────────────────────── Giữa (phần còn lại) ────────────────────────────┬──── Phải (3/12) ────────┐
│ Checklist chuẩn bị (dropdown) — việc tiếp theo · tiến độ · x/y              │ Tài liệu (đóng mở, 1/3)  │
│   mở: danh sách việc + người thực hiện · thêm việc                          │   tab Đã import / export │
├─────────────────────────────────────────────────────────────────────────────┤──────────────────────────┤
│ Timeline các chặng — tổng chặng · ticket đã nhận · chú giải màu             │ Trợ lý onboarding (chat) │
│ Stepper ngang: [Bước đầu][Trước ngày đầu][Ngày đầu · T3 01/12][Tuần đầu] +  │   gợi ý nhanh            │
│ Nội dung một chặng (cuộn riêng): Kết quả cần đạt · thông tin chặng ·        │   ô nhập, tải tệp, link  │
│   khác nhau theo người · phụ trách · tài liệu · ‹ Trước  Sau ›              │                          │
└─────────────────────────────────────────────────────────────────────────────┴──────────────────────────┘
```

Tài liệu đóng thì chat chiếm chỗ. Màn hẹp hơn 1280px: hai cột thành một cột, chat cao tối thiểu 420px (prototype).

## 4. Đối tượng thông tin

Mức khái niệm, phục vụ tổ chức màn hình. Data model chi tiết làm ở bước thiết kế backend.

| Đối tượng | Gồm | Thuộc về | Hiện ở |
|---|---|---|---|
| **Process** | Mã, tên đợt, loại (một / nhiều người), D0, trạng thái, người tạo, cập nhật | — | P-ONB-02, 03 |
| **Người mới / Hồ sơ** | Họ tên, chức danh, phòng ban, quản lý, buddy, liên hệ, loại hợp đồng, nguồn, ghi chú | Process | D-ONB-02, P-ONB-04, cổng |
| **Chặng** | Tên, ngày tương đối D0, giờ hoặc hạn, địa điểm, việc người mới cần làm, tài liệu, khác nhau theo người | Process | Stepper, P-ONB-03 |
| **Giá trị theo người** | Giá trị của một chặng cho một người (thiết bị, size, giấy tờ, phòng ban) | Chặng × Người mới | Bảng trong chặng, D-ONB-02, ticket |
| **Phụ trách** | Kiểu (phòng ban / người), phòng ban, người, trạng thái nhận, lý do từ chối | Chặng | Khối Phụ trách, stepper |
| **Ticket** | Mã, tiêu đề, mô tả, người nhận, hạn chấp nhận, cách gửi, email, đính kèm, người soạn | Chặng | D-ONB-03, P-ONB-09, 10 |
| **Kết quả cần đạt** | Nội dung, bên được giao, trạng thái done (ai, vai trò, lúc nào), xác nhận theo từng người | Chặng | Khối Kết quả cần đạt, P-ONB-10, cổng |
| **Việc chuẩn bị** | Nội dung, người thực hiện, xong/chưa, chặng liên quan, ghi chú, tài liệu, việc con | Process | Checklist, D-ONB-01 |
| **Tài liệu import** | Tên, loại, nguồn, chặng dùng | Process | Tab Đã import |
| **Tài liệu export** | Loại (ticket, email, nội dung AI), tên, người tạo, cờ AI, thời điểm, chặng, nội dung | Process | Tab Đã export, M-ONB-05 |
| **Giấy tờ** | Loại, ảnh, kết quả OCR, độ tin cậy, cờ, trạng thái, đối chiếu bản gốc | Hồ sơ | P-ONB-06, 13 |
| **Tin trao đổi** | Kênh (chung / nội bộ), người gửi, nội dung, ghim | Hồ sơ | P-ONB-11 |

## 5. Ma trận phân quyền

✓ được làm · 👁 chỉ xem · Own chỉ của mình · — không có quyền. AI-Agent chạy với quyền của người đang dùng (NFR-AI-06).

| Màn hình / hành động | Người mới | Quản lý | Buddy | HR Onboarding | HR Admin | C&B | Người hỗ trợ / Back-office | Trưởng bộ phận BO | L&D | AI-Agent |
|---|---|---|---|---|---|---|---|---|---|---|
| P-ONB-01 Tổng quan | — | — | — | ✓ | 👁 | — | — | — | — | — |
| P-ONB-02 Danh sách process | — | — | — | ✓ | 👁 | — | — | — | 👁 | — |
| Tạo, sửa, phát hành, đổi D0 process | — | — | — | ✓ | — | — | — | — | — | Đề xuất |
| Thêm / sửa / xoá người mới (D-ONB-02) | — | — | — | ✓ | ✓ sửa liên hệ | — | — | — | — | Trích xuất |
| Bật khác nhau theo người, nhập giá trị | — | — | — | ✓ | — | — | — | — | — | Gợi ý |
| Chỉ định phòng ban / người, tạo ticket (D-ONB-03) | — | — | — | ✓ | — | — | — | — | — | Soạn nháp |
| Chấp nhận / từ chối ticket người cụ thể | — | ✓ Own | — | — | — | ✓ Own | ✓ Own | — | ✓ Own | **Không** |
| Phân công ticket phòng ban | — | — | — | — | — | ✓ phòng mình | — | ✓ phòng mình | — | **Không** |
| Đánh done kết quả cần đạt | Own (việc của người mới, xác nhận đã nhận) | ✓ được giao | ✓ được giao | ✓ mọi kết quả | ✓ được giao | ✓ được giao | ✓ được giao | ✓ phòng mình | ✓ được giao | **Không** |
| Mở lại kết quả đã done | — | — | — | ✓ | — | — | — | — | — | — |
| Checklist chuẩn bị: thêm, giao, đánh dấu | Own (việc được giao) | Own | — | ✓ | Own | Own | Own | — | Own | `/viecnho` đề xuất |
| Agent trong việc (`/soan /tomtat /viecnho /email`) | — | — | — | ✓ | — | — | — | — | — | Soạn nháp |
| Trợ lý onboarding (chat) | — | — | — | ✓ (chờ Q-27) | — | — | — | — | — | Đề xuất |
| Tài liệu đã import: thêm, gắn chặng | — | — | — | ✓ | ✓ | — | — | — | — | — |
| Tài liệu đã export: xem | — | — | — | ✓ | ✓ | — | Ticket của mình | — | — | — |
| M-ONB-02 Xem như người mới | — | — | — | ✓ | — | — | — | — | — | — |
| P-ONB-04 Hồ sơ người mới | — | Nhân viên của mình (không ảnh giấy tờ) | Người được kèm (hạn chế) | ✓ | ✓ | Phần C&B | — | — | — | Theo quyền |
| P-ONB-05, 06 Kiểm tra, xác nhận giấy tờ | — | — | — | 👁 | ✓ | Giấy tờ C&B cần | — | — | — | OCR, gợi ý; **không** xác nhận |
| P-ONB-09, 10 Hộp, chi tiết ticket | — | Ticket của mình | — | 👁 ticket process mình | — | Ticket C&B | Ticket của mình | Ticket phòng mình | Ticket của mình | — |
| P-ONB-11 Theo dõi chung: xem | Own | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | — |
| P-ONB-11 Kênh chung: gửi tin | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | Chờ chốt | Chờ chốt | ✓ | — |
| P-ONB-11 Kênh nội bộ | — | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | — |
| P-ONB-11 Ghim tin | — | — | — | ✓ | — | — | — | — | — | — |
| P-ONB-12…18 Cổng người mới | Own | — | — | Xem thay (log) | — | — | — | — | — | Hỏi đáp (chờ Q-27) |
| P-ONB-19, 20 Kế hoạch hội nhập | 👁 | ✓ | 👁 | 👁 | — | — | — | — | — | Soạn nháp |
| P-ONB-07 Định hướng, điểm danh | — | — | — | ✓ | — | — | — | — | ✓ | — |
| P-ONB-08 Mẫu onboarding | — | — | — | ✓ | — | — | — | — | — | Gợi ý |

Quản lý không xem ảnh giấy tờ cá nhân, giấy khám sức khoẻ, lý lịch. Mọi lần xem ảnh giấy tờ ghi log (NFR-SEC-03).

## 6. Luồng nhiệm vụ chính

| Flow | Người dùng | Bước | Màn hình | Story |
|---|---|---|---|---|
| **TF-ONB-01** Lập đợt onboarding nhiều người | HR | Process onboarding → "Onboarding nhiều người" → nhập tên đợt, D0, danh sách → màn soạn → nhập thêm từ Excel qua trợ lý → bật khác nhau theo người ở chặng thiết bị, hậu cần → Xem như người mới → Phát hành | P-ONB-02 → M-ONB-01 → P-ONB-03 → M-ONB-02 → M-ONB-03 | 18, 19, 20, 29 |
| **TF-ONB-02** Chỉ định người theo lịch rảnh | HR | Chặng → Phụ trách → "Chọn người cụ thể" → tìm → thấy rảnh/bận → (bận: xác nhận) → drawer ticket → Tạo | P-ONB-03 → M-ONB-04 → D-ONB-03 | 21, 24 |
| **TF-ONB-03** Xử lý chặng bị từ chối | HR | Stepper có số màu cam → mở chặng → đọc lý do từ chối → "Chọn người khác" → TF-ONB-02 | P-ONB-03 | 21, 22 |
| **TF-ONB-04** Tạo ticket kèm email | HR | Drawer ticket → "Ticket và gửi email" → "Nhờ AI tổng hợp" → sửa → kiểm tra người nhận email → Tạo → ticket, email vào Đã export | D-ONB-03 → tab Đã export | 24, 28 |
| **TF-ONB-05** Nhận và hoàn thành ticket | Back-office | Hộp ticket → mở → Chấp nhận (người cụ thể) hoặc phân công (phòng) → làm → đánh done từng kết quả → nhập mã tài sản → Hoàn thành | P-ONB-09 → P-ONB-10 | 03, 22, 23, 25 |
| **TF-ONB-06** Người mới chuẩn bị trước ngày đầu | Người mới | Thư mời → cổng → đồng ý dữ liệu → nộp giấy tờ → đọc policy → xem lịch, "Riêng cho bạn" → xác nhận việc của mình | P-ONB-12 → 13 → 15 → 16 | 05, 06, 17, 26 |
| **TF-ONB-07** Rà sẵn sàng D-1 | HR | Tổng quan → lọc "Chưa sẵn sàng" → mở hồ sơ → thấy việc, kết quả còn mở, người giữ → nhắc hoặc giao lại | P-ONB-01 → P-ONB-04 → P-ONB-03 | 04, 15, 25 |
| **TF-ONB-08** Đổi ngày đi làm | HR | Màn soạn → đổi D0 trên header → chặng dời theo → cảnh báo người bận → chỉ định lại → Cập nhật kế hoạch | P-ONB-03 → M-ONB-03 | 34, 21 |
| **TF-ONB-09** Chuẩn bị việc bằng agent | HR | Checklist → mở việc → `/tomtat` tài liệu → `/viecnho` tách việc → giao người thực hiện | D-ONB-01 | 27, 33 |
| **TF-ONB-10** Kiểm tra giấy tờ | HR Admin | Hàng đợi → mở hồ sơ → xác nhận trường định danh → xử lý cờ bất nhất → chấp nhận → D0 đối chiếu bản gốc | P-ONB-05 → P-ONB-06 | 07, 08, 09 |

## 7. UI/UX state contract

Hợp đồng giữa thiết kế và phát triển: mọi màn, thành phần phải có đủ trạng thái dưới đây, dùng đúng nhãn và lớp badge của [design system](../design-system/README.md).

### 7.1 Trạng thái màn hình

| Trạng thái | Cách hiển thị | Áp dụng |
|---|---|---|
| Đang tải | Skeleton theo bố cục thật (nhịp mờ, không gradient); AI hiện "Đang soạn…" | Mọi trang, drawer, chat |
| Rỗng | Câu giải thích + hành động tiếp theo. Ví dụ P-ONB-02: "Chưa có process. Chọn một kiểu ở trên để tạo." Tài liệu đã export: "Ticket, email và nội dung AI soạn sẽ hiện ở đây sau khi gửi hoặc áp dụng." | Danh sách, tab, bảng |
| Một phần | Dữ liệu có nhưng thiếu: thẻ người mới hiện "Thiếu chức danh"; chặng chưa có địa điểm hiện "Chưa có địa điểm" | Thẻ, chặng |
| Lỗi nhập | Viền đỏ, thông báo dưới ô, focus vào ô lỗi đầu tiên; không đóng modal/drawer | Form, drawer, modal |
| Lỗi hệ thống | Thông báo ngắn, mã tham chiếu, nút thử lại; dữ liệu đã nhập giữ nguyên | Gửi ticket, phát hành, tải tệp |
| Chặn hành động | Danh sách lý do (M-ONB-03) thay vì nút bị vô hiệu không giải thích | Phát hành, đóng hồ sơ |
| Chỉ đọc | Process Hoàn tất: mọi ô khoá, ẩn Phát hành; vẫn xem được tài liệu, log | P-ONB-03 |
| Không có quyền | Trang 403; trong trang: khối bị ẩn, không hiện dạng khoá | Mọi trang |
| AI | Khối "Gợi ý của AI" màu sapphire, nhãn, nút Áp dụng / Bỏ qua; đã áp dụng thì đổi thành dòng xác nhận | Chat, drawer việc, drawer ticket |
| Giả lập (chỉ prototype) | Liên kết "Giả lập: …" | Phía bên kia của ticket, kết quả |

### 7.2 Trạng thái nghiệp vụ và hiển thị

**Process**

| Mã | Nhãn | Badge | Chuyển sang | Ai |
|---|---|---|---|---|
| `draft` | Nháp | `hrm-badge--draft` | `running` (Phát hành) | HR |
| `running` | Đang chạy | `hrm-badge--processing` | `done` | HR, khi mọi hồ sơ đóng |
| `done` | Hoàn tất | `hrm-badge--done` | — | — |

**Phụ trách chặng** (stepper: viền và chấm màu)

| Mã | Nhãn trên chặng | Badge | Màu stepper | Chuyển sang | Ai |
|---|---|---|---|---|---|
| `none` | Chưa chỉ định | `draft` | Cam · Cần xử lý | `sent`, `pending` | HR |
| `sent` | Đã gửi phòng, chờ phân công | `pending` | Sapphire · Chờ phản hồi | `deptAssigned` | Trưởng bộ phận |
| `deptAssigned` | Đã phân công · tên | `approved` | Xanh lá · Đã có người nhận | — | — |
| `pending` | Chờ tên chấp nhận | `pending` | Sapphire · Chờ phản hồi | `accepted`, `declined` | Người nhận |
| `accepted` | tên đã nhận | `approved` | Xanh lá | — | — |
| `declined` | tên từ chối + lý do | `rejected` | Cam · Cần xử lý | `pending`, `sent` | HR chỉ định lại |

Chặng Hồ sơ người mới: xanh lá khi mọi người đủ họ tên, chức danh, phòng ban; cam khi thiếu.

**Kết quả cần đạt**

| Trạng thái | Hiển thị |
|---|---|
| Chưa xong (giao bên khác) | Ô tick trống · "Chờ {bên} đánh done" |
| Xong | Ô tick, chữ gạch · "Xong · {người} ({vai trò}) · {thời điểm}" |
| Giao cho Người mới | Icon người · dải tên từng người, người đã xác nhận có dấu ✓ và viền xanh |
| Mở lại | Về "Chưa xong", log ghi người mở lại |

**Việc chuẩn bị:** Chưa xong / Xong (tick, gạch). Nhãn người thực hiện: sapphire; "Người mới": violet.

**Ticket thực hiện** (M3): Đã gửi → Đã nhận / Đã phân công → Đang làm → Hoàn thành; nhánh: Từ chối, Trả về, Quá hạn (`hrm-badge--overdue`). Màu cho ticket thực hiện chờ chốt (DS-01).

**Giấy tờ:** Chưa nộp (`draft`) → Đã nộp (`new`) → Cần bổ sung (`returned`) / Đã chấp nhận (`approved`) → Đã đối chiếu bản gốc (`done`). Cờ "Bất nhất" (`violation`), "Cần kiểm tra bản gốc" (không dùng chữ "giả mạo", BR-DOC-08).

**Tài liệu export:** loại `TK` ticket · `EML` email · `AI` nội dung AI; dòng người tạo có icon AI khi có AI.

### 7.3 Hợp đồng thành phần

| Thành phần | Hợp đồng |
|---|---|
| **Stepper chặng** | Mỗi chặng một số; nhóm theo Bước đầu / Trước ngày đầu / Ngày đầu · thứ ngày / Tuần đầu; nhãn dưới số là giờ hoặc "hạn D-x". Chọn một chặng: số tô violet, nội dung hiện bên dưới, cuộn riêng. `role="tablist"`, phím ←/→/Home/End. Nút "+" ở cuối thêm chặng |
| **Checklist dropdown** | Thu gọn: việc tiếp theo, tiến độ, x/y. Mở: danh sách cuộn tối đa 220px, form thêm việc gồm nội dung + người thực hiện. `aria-expanded` trên nút |
| **Drawer** | Mở từ phải, rộng 560–640px, có scrim. Esc, nút đóng, bấm scrim đều đóng. Mở: focus ô đầu tiên; đóng: focus trả về nút đã mở. Thay đổi chỉ lưu khi bấm nút chính (Lưu, Tạo ticket) |
| **Modal** | Tiêu đề, mô tả, thân, nút. Hành động nguy hiểm dùng nút đỏ và bắt buộc lý do. Không đóng khi còn lỗi |
| **Khối tài liệu** | Tab Đã import / Đã export, đếm số. Mở chiếm 1/3 chiều cao cột phải, cuộn khi dài; đóng thì chat chiếm chỗ |
| **Chat trợ lý** | Một luồng cho nhập liệu và chỉnh kế hoạch. Gợi ý nhanh một dòng cuộn ngang. Enter gửi, Shift+Enter xuống dòng. Kết quả trích xuất là bảng có ô chọn + nút Thêm; đề xuất có Áp dụng / Bỏ qua |
| **Thẻ người mới** | Chỉ thông tin cơ bản: avatar, họ tên, chức danh · phòng ban, quản lý · nguồn, cảnh báo thiếu. Bấm mở D-ONB-02 |
| **Toast** | Kết quả thao tác một câu, có tên đối tượng ("Đã tạo TK-4101 tới IT."); lỗi dùng kiểu error; không chứa dữ liệu cá nhân nhạy cảm |
| **Badge** | Luôn có chữ; lớp theo bảng 7.2 |

### 7.4 Quy ước nội dung

| Mục | Quy ước |
|---|---|
| Ngày, giờ | `dd/mm/yyyy`, 24h; ngày tương đối D-x, D0, D+x; thứ viết tắt T2…CN |
| Thuật ngữ | Process (kế hoạch một đợt) · Chặng · Phụ trách · Kết quả cần đạt · Việc chuẩn bị · Khác nhau theo người · Đã import / Đã export · Người mới |
| Nhãn AI | "Gợi ý của AI", "AI tổng hợp, kiểm tra trước khi gửi", người tạo "AI soạn · {HR} gửi" |
| Lời nhắn lỗi | Nói việc cần làm: "Nhập chức danh.", "Chọn ngày đi làm sau hôm nay." |
| Tên riêng | Giữ tên người, phòng ban đúng như hồ sơ; không viết tắt phòng ban trừ IT, C&B, L&D |

### 7.5 Khả năng truy cập

- Mọi điều khiển dùng được bằng bàn phím; thứ tự focus theo bố cục đọc.
- Focus nhìn thấy (viền 2px); không tắt outline trừ tiêu đề nhận focus bằng lập trình.
- Nhãn cho mọi ô nhập (kể cả ô ẩn nhãn); nút chỉ có icon có `aria-label` và tooltip.
- Vùng tin nhắn chat `aria-live="polite"`; drawer, modal `role="dialog"` + `aria-modal`.
- Tương phản theo token của design system; trạng thái không chỉ bằng màu.

## 8. Ánh xạ trang ↔ prototype

| Trang | Prototype | Ghi chú |
|---|---|---|
| P-ONB-01, 04, 05, 06, 07, 08 | [onboarding-hr.html](prototype/onboarding-hr.html) (v1) | Chưa chuyển sang bố cục v2 |
| P-ONB-02, 03, D-ONB-01…03, M-ONB-01…05 | [onboarding-hr-v2.html](prototype/onboarding-hr-v2.html) | Bản đang dùng |
| P-ONB-11 | [onboarding-tracker.html](prototype/onboarding-tracker.html) | |
| P-ONB-12…18 | [onboarding-newhire.html](prototype/onboarding-newhire.html) | Gộp một trang, thẻ điều hướng |
| P-ONB-09, 10 | [ticket-management.html](../ticket/prototype/ticket-management.html) | Thuộc M3; chưa có loại ticket thực hiện |
| P-ONB-19, 20 | — | Chưa dựng |
