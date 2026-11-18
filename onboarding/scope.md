# M1 — Onboarding: Scope

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Về README](../README.md) · [PRD onboarding](onboarding-prd.md) · [User stories](user-stories.md) · [INVEST](invest-requirements.md) · [Information architecture](information-architecture.md) · [Requirements gốc](01-requirements.md)

## 1. Problem

| Ai | Vấn đề hiện tại | Hệ quả |
|---|---|---|
| **HR Onboarding** | Điều phối 4–6 bộ phận cho mỗi người mới qua email, chat, Excel. Không có một kế hoạch chung theo giờ, theo chặng | Không biết việc nào trễ cho tới ngày đầu; phải nhắc thủ công |
| **HR Onboarding** (đợt nhiều người) | Mỗi người một file, dù cùng ngày đi làm và cùng buổi định hướng | Làm lặp, lệch lịch giữa các người trong cùng đợt |
| **Back-office** (IT, Hành chính, An ninh, C&B) | Nhận yêu cầu rời rạc, thiếu cấu hình máy, size đồng phục, ngày giờ; không có cách nhận hay từ chối chính thức | Làm sai, làm muộn; HR không biết ai đang giữ việc |
| **Người hỗ trợ cụ thể** (người dẫn buổi, C&B ký hợp đồng) | Được giao miệng, không ai kiểm tra lịch rảnh trước | Trùng lịch, phát hiện sát ngày |
| **Quản lý trực tiếp** | Không có khung hội nhập, không biết người mới đã nhận gì | Ngày đầu người mới ngồi chờ |
| **Người mới** | Không biết nộp gì, đến đâu, gặp ai, mang gì; không có nơi hỏi | Ngày đầu chưa có máy, tài khoản; trải nghiệm kém |
| **HR Admin** | Nhập tay từ giấy tờ, đối chiếu bằng mắt | Sai, sót thông tin định danh |
| **Kiểm soát** | Không có bằng chứng ai làm gì, lúc nào; tài liệu, thư do ai soạn | Khó truy vết khi có phản ánh (M4) |

## 2. Phân rã top-down

Đi từ **tầm nhìn → mục tiêu → năng lực → tính năng**; chức năng chi tiết ở [PRD](onboarding-prd.md), story ở [user-stories.md](user-stories.md). Thiết kế backend, data model, API, kiến trúc C4 **chưa thuộc** bộ tài liệu này.

**Tầng 0 — Tầm nhìn.** Mỗi người mới, dù vào một mình hay theo đợt, có một kế hoạch rõ ràng theo giờ; mọi bên biết mình phải làm gì, đã nhận hay chưa, xong hay chưa; HR chỉ can thiệp khi có rủi ro.

**Tầng 1 — Mục tiêu:** G1, G2, G3, G4, G7, G8 (bảng mục 3).

**Tầng 2 — Năng lực**

```text
M1 Onboarding
├── C1 Lập kế hoạch theo đợt (Plan)              → G8
├── C2 Điều phối và cam kết (Coordinate)        → G1, G4, G7
├── C3 Hồ sơ và giấy tờ (Document)              → G2, G3
├── C4 Trải nghiệm từng bên (Experience)        → G1
├── C5 AI hỗ trợ có kiểm soát (Assist)           → G3, G8
└── C6 Theo dõi và truy vết (Control)            → G4
```

**Tầng 3 — Tính năng**

| Năng lực | Tính năng | Phạm vi |
|---|---|---|
| C1 | F-ONB-01 Mẫu · F-ONB-03 Checklist chuẩn bị · F-ONB-16 Process · F-ONB-17 Timeline chặng · F-ONB-19 Khác nhau theo người | V1 · P1 |
| C2 | F-ONB-04 Ticket back-office · F-ONB-18 Chỉ định, chấp nhận/từ chối · F-ONB-20 Kết quả cần đạt · F-ONB-21 Tạo ticket tuỳ chỉnh | V1 · P1 |
| C2 | F-ONB-14 Đổi ngày, no-show | V1 · P3 |
| C3 | F-ONB-06 OCR, AI check · F-ONB-07 Đối chiếu bản cứng | V1 · P2 |
| C3 | F-ONB-08 Thư, nhắc lịch | V1 · P1 |
| C3 | F-ONB-12 Theo dõi ký | V1 · P3 |
| C4 | F-ONB-05 Cổng người mới · F-ONB-24 Màn theo dõi chung | V1 · P2 |
| C4 | F-ONB-09, 10, 11 Định hướng, bài thu hoạch, kế hoạch phòng ban | V1 · P3 |
| C4 | F-ONB-25 Hỏi đáp trên cổng | Đề xuất · chờ Q-27 |
| C5 | F-ONB-26 Agent trong việc checklist | V1 · P1 |
| C5 | F-ONB-23 Trợ lý nhập liệu, kế hoạch | V1 · P2 · chờ Q-27 |
| C6 | F-ONB-13 Bảng theo dõi · F-ONB-15 Đóng hồ sơ · F-ONB-22 Tài liệu import/export | V1 · P1–P3 |

**Tầng 4 — Màn hình và luồng:** [information-architecture.md](information-architecture.md).

## 3. Target V1 — Goals

Số liệu là **đề xuất**, chờ HR chốt baseline (Q-01).

| # | Goal | Chỉ số | Ngưỡng V1 | Tính năng đóng góp |
|---|---|---|---|---|
| G1 | Người mới sẵn sàng làm việc ngay ngày đầu | % người mới có đủ máy, tài khoản, thẻ trước 09:00 D0 | ≥ 95% | F-ONB-03, 04, 13, 17, 18, 20 |
| G2 | Hồ sơ đầy đủ, đúng | % hồ sơ đủ giấy tờ bắt buộc tại D+7 | ≥ 90% | F-ONB-05, 06, 07 |
| G3 | Giảm nhập tay | % trường điền từ OCR không phải sửa | ≥ 80% | F-ONB-06, 23 |
| G4 | Không việc nào bị quên | % đầu việc và kết quả cần đạt xong đúng hạn | ≥ 90% | F-ONB-03, 15, 20 |
| G7 | Biết sớm ai không nhận việc | % chặng có người phụ trách đã chấp nhận trước D-3 | ≥ 95% | F-ONB-18, 21 |
| G8 | Lập kế hoạch nhanh | Thời gian HR lập và phát hành một đợt 5 người | ≤ 30 phút | F-ONB-16, 17, 19, 23 |

G7 và G8 là goal mới từ prototype v2; cần đưa vào [PRD tổng](../01-prd.md) khi chốt.

## 4. Phạm vi V1

| Lát cắt | Nội dung | Giai đoạn |
|---|---|---|
| **Lập kế hoạch** | Process onboarding một người, nhiều người; timeline chặng theo D0; khác nhau theo người; checklist chuẩn bị có người thực hiện | P1 |
| **Điều phối** | Chỉ định phòng ban hoặc người theo lịch rảnh; ticket chấp nhận/từ chối; tạo ticket tuỳ chỉnh (mẫu, AI tổng hợp, kèm email); kết quả cần đạt theo chặng | P1 |
| **Theo dõi** | Bảng theo dõi HR; mức sẵn sàng D-1; nhắc, leo thang; màn theo dõi chung nhiều bên | P1 (bảng HR) · P2 (màn chung) |
| **Hồ sơ, giấy tờ** | Cổng người mới; OCR, AI check; đối chiếu bản cứng | P2 |
| **Hội nhập** | Định hướng, bài thu hoạch, kế hoạch phòng ban, ký giấy tờ | P3 |
| **AI hỗ trợ** | Soạn nháp thư, ticket, tóm tắt tài liệu, tách việc; trợ lý nhập liệu và kế hoạch | P1 (soạn nháp) · P2 (trợ lý, chờ Q-27) |

## 5. Non-goals V1

| Không làm | Lý do / thay thế |
|---|---|
| Offer, đàm phán lương, tuyển dụng | Cụm tuyển dụng; chỉ nhận dữ liệu offer (Q-02) |
| Cấp quyền tự động trên hệ thống IT, quản lý kho tài sản | V1 qua ticket và Sổ cấp phát (Q-09) |
| Đọc lịch rảnh trực tiếp từ Outlook/Teams | V1 dùng lịch nhập trong HRM; tích hợp sau (Q-28) |
| Tự động gửi thư, tự động duyệt, tự động xác nhận hồ sơ hợp lệ | AI-1: AI chỉ soạn nháp; người bấm gửi, bấm xác nhận |
| AI tính con số (ngày phép, lương, hạn) | AI-2: số do code tính |
| Kiểm tra lý lịch trên mạng | Chờ Pháp chế (Q-05) |
| Chữ ký số có giá trị pháp lý | V1 theo dõi trạng thái ký, lưu bản quét (Q-08) |
| Soạn nội dung khoá học hội nhập | LMS / Training Course Studio (Q-16) |
| Đánh giá thử việc | Ticket riêng; onboarding chỉ tạo nhắc |
| Ứng dụng di động riêng | Cổng người mới là web responsive (NFR-UX-02) |

## 6. Current prototype

Tất cả trong [`prototype/`](prototype/). Dữ liệu là mẫu, không có backend; thao tác của bên kia (IT nhận ticket, người mới xác nhận) là nút **Giả lập**.

| File | Vai trò | Đã thể hiện | Chưa có / giả lập |
|---|---|---|---|
| [onboarding-hr-v2.html](prototype/onboarding-hr-v2.html) | **HR · bản đang dùng** | Danh sách process (một người, nhiều người) · màn soạn: checklist chuẩn bị dạng dropdown có người thực hiện và drawer (ghi chú, tài liệu, lệnh `/soan /tomtat /viecnho /email`) · stepper chặng ngang · kết quả cần đạt giao cho từng bên, ai đánh done · chỉ định phòng ban hoặc người theo lịch rảnh · drawer tạo ticket (mẫu, AI tổng hợp, kèm email) · drawer người mới · khác nhau theo người · tài liệu đã import / đã export (ai tạo) · trợ lý nhập liệu và kế hoạch · xem như người mới · phát hành | Phía người nhận ticket, lịch rảnh thật, gửi email thật, lưu dữ liệu |
| [onboarding-hr.html](prototype/onboarding-hr.html) | HR · v1 (giữ để so sánh) | Tổng quan, chi tiết hồ sơ (checklist, giấy tờ, thư, lịch sử), kiểm tra giấy tờ OCR, định hướng, mẫu onboarding | Màn tạo hồ sơ đã được thay bởi v2 |
| [onboarding-tracker.html](prototype/onboarding-tracker.html) | Màn theo dõi chung | Stepper 6 giai đoạn, việc theo từng bên, thông tin chính được ghim, kênh trao đổi chung và nội bộ | Quyền ghi của back-office vào kênh chung chưa chốt |
| [onboarding-newhire.html](prototype/onboarding-newhire.html) | Cổng người mới | Việc cần làm, thẻ điều hướng (nộp hồ sơ, thông tin cá nhân, policy, lịch, người liên hệ, hợp đồng, bài thu hoạch), cửa sổ hỏi đáp | Nộp giấy tờ thật, OCR thật |

### Lệch so với requirements hiện có

| # | Prototype | Requirement | Xử lý |
|---|---|---|---|
| D-01 | Có chat trợ lý trong màn soạn process và chat hỏi đáp trên cổng người mới | BR-COM-04 / họp 15/11: không có assistant chat | Mở **Q-27**. Đề xuất: giữ chat trợ lý nội bộ cho HR (chỉ đề xuất, HR bấm Áp dụng); cổng người mới thay chat bằng FAQ có tìm kiếm nếu Q-27 giữ quyết định cũ |
| D-02 | Hồ sơ onboarding được tạo trong một **process** (có thể nhiều người) | UC-ONB-02 tạo hồ sơ từng người | Process là lớp kế hoạch; mỗi người vẫn có một hồ sơ (BR-ONB-01). Thêm UC-ONB-13 |
| D-03 | Người được giao, HR **hoặc người mới** đều có thể đánh done kết quả | Chưa có rule | Mở **Q-29**; đề xuất BR-ONB-15 |
| D-04 | Lịch rảnh của người hỗ trợ là dữ liệu mẫu | Chưa có nguồn | Mở **Q-28** |
| D-05 | Prototype dùng màu violet / sapphire (design system HRM) | NFR-UX-01 trỏ tới rule VSF ở CLAUDE.md gốc | Chốt bộ màu cuối trước khi dựng UI thật |

## 7. Giả định

| # | Giả định | Nếu sai |
|---|---|---|
| A-01 | Một process chỉ có một ngày đi làm (D0) | Tách process |
| A-02 | Các chặng HR quản lý giống nhau cho mọi người trong process; chỉ khác ở hội nhập phòng ban, thiết bị, hậu cần, giấy tờ | Thêm loại biến thể |
| A-03 | Mỗi phòng ban back-office có một hàng đợi ticket và một trưởng bộ phận phân công (Q-18) | Ticket phòng ban không có người phân công |
| A-04 | Một pháp nhân, nhiều địa điểm (Q-20) | Thêm chiều pháp nhân vào mẫu và phân quyền |

## 8. Câu hỏi mở liên quan

Q-01, Q-02, Q-04, Q-06, Q-09, Q-15, Q-18, Q-20 (đã có) và Q-27, Q-28, Q-29 (mới) trong [open-questions.md](../open-questions.md).
