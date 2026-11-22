# INVEST Requirements — HRM · Onboarding V1

> Design status: TARGET V1

Each requirement is small enough to implement and test independently. Cross-cutting authentication, authorization, validation, auditing, time-status calculation, and error handling are acceptance constraints, not hidden features.

Câu chuyện chi tiết (bối cảnh, Given/When/Then mức story `AC-ONB-xx.y`) giữ ở [user-stories.md](../user-stories.md). Tài liệu này là backlog chuẩn theo template; mỗi story trỏ tới đúng một `AC-UC-ONB-xx` ở [06-acceptance-criteria.md](06-acceptance-criteria.md).

## INVEST checklist

| Principle | Application in this backlog |
|---|---|
| Independent | Engine process (US-ONB-18) là nền; các story còn lại chỉ phụ thuộc engine hoặc một story khác, ghi rõ ở cột Dependencies. Ticket thực hiện dùng nền tảng M3 |
| Negotiable | Ngưỡng (Sắp đến hạn, nhắc 24/48 giờ, độ tin cậy OCR, hạn chấp nhận) là cấu hình; story chỉ cố định hành vi |
| Valuable | Mỗi story gắn một goal G1–G8 hoặc một rủi ro kiểm soát |
| Estimable | Story point Fibonacci; story 8 SP đã có cách tách |
| Small | Không story nào > 8 SP; story 8 SP tách khi đưa vào sprint |
| Testable | Mỗi story có AC quan sát được, kèm mã lỗi API |

## Product backlog

Value = MoSCoW · story point · phase.

| ID | User story | Value | Dependencies | Acceptance criteria |
|---|---|---|---|---|
| US-ONB-01 | Là HR, tôi muốn chặng và đầu việc sinh từ mẫu theo vị trí, để không phải lập lại từ đầu. | Must · 5 · P1 | None | AC-UC-ONB-01 |
| US-ONB-02 | Là HR, tôi muốn ticket back-office tự sinh khi phát hành, để các bộ phận nhận việc cùng lúc. | Must · 5 · P1 | US-ONB-18 | AC-UC-ONB-13 |
| US-ONB-03 | Là nhân viên IT, tôi muốn ghi mã tài sản khi hoàn thành ticket cấp phát, để offboarding thu hồi đúng. | Must · 3 · P1 | US-ONB-02 | AC-UC-ONB-03 |
| US-ONB-04 | Là HR, tôi muốn biết mức sẵn sàng D-1 của từng người, để xử lý trước ngày đầu. | Must · 5 · P1 | US-ONB-02, 25 | AC-UC-ONB-10 |
| US-ONB-05 | Là người mới, tôi muốn xem thông tin ngày đầu trên cổng, để biết đến đâu, gặp ai, mang gì. | Should · 3 · P2 | US-ONB-29 | AC-UC-ONB-07 |
| US-ONB-06 | Là người mới, tôi muốn nộp bản mềm hồ sơ, để không phải mang đủ giấy tờ ngày đầu. | Should · 8 · P2 | US-ONB-05 | AC-UC-ONB-04 |
| US-ONB-07 | Là HR Admin, tôi muốn trường được điền sẵn từ OCR, để giảm nhập tay. | Should · 8 · P2 | US-ONB-06 | AC-UC-ONB-05 |
| US-ONB-08 | Là HR Admin, tôi muốn được cảnh báo bất nhất giữa các giấy tờ, để không chấp nhận hồ sơ sai. | Should · 5 · P2 | US-ONB-07 | AC-UC-ONB-05 |
| US-ONB-09 | Là HR Admin, tôi muốn đánh dấu đã đối chiếu bản gốc, để có bằng chứng hồ sơ thật. | Should · 3 · P2 | US-ONB-06 | AC-UC-ONB-06 |
| US-ONB-10 | Là HR, tôi muốn thư soạn sẵn từ dữ liệu process và tôi bấm gửi, để gửi nhanh mà vẫn kiểm soát. | Must · 5 · P1 | US-ONB-01 | AC-UC-ONB-07 |
| US-ONB-11 | Là quản lý, tôi muốn mẫu kế hoạch hội nhập phòng ban, để người mới có lộ trình rõ. | Could · 5 · P3 | None | AC-UC-ONB-09 |
| US-ONB-12 | Là người mới, tôi muốn thấy lộ trình hội nhập, để biết mình cần đạt gì. | Could · 3 · P3 | US-ONB-11, 05 | AC-UC-ONB-09 |
| US-ONB-13 | Là HR/L&D, tôi muốn điểm danh định hướng và gán bài thu hoạch, để theo dõi hội nhập. | Could · 5 · P3 | None | AC-UC-ONB-08 |
| US-ONB-14 | Là người mới, tôi muốn làm bài thu hoạch trên cổng, để hoàn thành hội nhập. | Could · 5 · P3 | US-ONB-13 | AC-UC-ONB-08 |
| US-ONB-15 | Là HR, tôi muốn việc trễ được nhắc và leo thang tự động, để không phải nhắc tay. | Must · 5 · P1 | US-ONB-02 | AC-UC-ONB-10 |
| US-ONB-16 | Là HR, tôi muốn gỡ người không nhận việc và thu hồi thứ đã cấp, để không thất thoát tài sản, quyền. | Should · 5 · P3 | US-ONB-02 | AC-UC-ONB-11 |
| US-ONB-17 | Là người mới, tôi muốn đọc và xác nhận policy, để công ty có bằng chứng tôi đã đọc. | Should · 3 · P2 | US-ONB-05 | AC-UC-ONB-04 |
| US-ONB-18 | Là HR, tôi muốn tạo một process cho cả đợt người mới cùng D0, để không làm lặp từng người. | Must · 5 · P1 | None | AC-UC-ONB-13 |
| US-ONB-19 | Là HR, tôi muốn nhập người mới từ eHiring, Excel, OCR, để không gõ lại. | Should · 8 · P2 | US-ONB-18 | AC-UC-ONB-17 |
| US-ONB-20 | Là HR, tôi muốn chặng có giá trị khác nhau theo người, để ticket ghi đúng thiết bị, size, phòng ban từng người. | Must · 5 · P1 | US-ONB-18 | AC-UC-ONB-13 |
| US-ONB-21 | Là HR, tôi muốn chỉ định người cụ thể theo lịch rảnh, để tránh trùng lịch. | Must · 8 · P1 | US-ONB-18 | AC-UC-ONB-14 |
| US-ONB-22 | Là người hỗ trợ, tôi muốn chấp nhận hoặc từ chối ticket kèm lý do, để HR biết sớm. | Must · 5 · P1 | US-ONB-21, M3 | AC-UC-ONB-14 |
| US-ONB-23 | Là trưởng bộ phận, tôi muốn nhận ticket gửi phòng và phân công, để phòng tự sắp xếp người. | Must · 3 · P1 | US-ONB-18, M3 | AC-UC-ONB-14 |
| US-ONB-24 | Là HR, tôi muốn tạo ticket tuỳ chỉnh theo mẫu hoặc AI tổng hợp, kèm email nếu cần, để giao việc rõ ràng. | Must · 8 · P1 | US-ONB-21 hoặc 23 | AC-UC-ONB-15 |
| US-ONB-25 | Là bên được giao, tôi muốn đánh done từng kết quả cần đạt, để HR thấy tiến độ thật. | Must · 5 · P1 | US-ONB-18 | AC-UC-ONB-16 |
| US-ONB-26 | Là người mới, tôi muốn xác nhận phần của mình (đã nhận máy, đã tham gia), để kết quả được ghi đủ. | Should · 3 · P2 | US-ONB-25, 05 | AC-UC-ONB-16 |
| US-ONB-27 | Là HR, tôi muốn giao việc trong checklist chuẩn bị cho từng người, để biết ai làm việc gì. | Must · 3 · P1 | US-ONB-18 | AC-UC-ONB-13 |
| US-ONB-28 | Là HR, tôi muốn xem tài liệu đã export và ai tạo (người hay AI), để truy vết. | Should · 3 · P2 | US-ONB-24 | AC-UC-ONB-15 |
| US-ONB-29 | Là HR, tôi muốn phát hành process có kiểm tra lỗi, để không phát hành kế hoạch thiếu. | Must · 5 · P1 | US-ONB-18, 21 | AC-UC-ONB-13 |
| US-ONB-30 | Là HR, tôi muốn trợ lý kiểm tra xung đột và đề xuất, để phát hiện lỗi kế hoạch sớm. | Could · 5 · P2 | US-ONB-18, Q-27 | AC-UC-ONB-13 |
| US-ONB-31 | Là các bên, chúng tôi muốn trao đổi trên màn theo dõi chung, để không phải nhắn rời rạc. | Should · 5 · P2 | US-ONB-29 | AC-UC-ONB-18 |
| US-ONB-32 | Là người mới, tôi muốn hỏi đáp trên cổng. | Won't (V1) · 5 | US-ONB-05, Q-27 | AC-UC-ONB-18 |
| US-ONB-33 | Là HR, tôi muốn nhờ agent trong việc checklist (soạn, tóm tắt, tách việc, email), để chuẩn bị nhanh. | Should · 3 · P1 | US-ONB-27 | AC-UC-ONB-13 |
| US-ONB-34 | Là HR, tôi muốn đổi D0 của process và mọi hạn dời theo, để không sửa tay từng chặng. | Must · 3 · P1 | US-ONB-18 | AC-UC-ONB-11 |
| US-ONB-40 | Là HR, tôi muốn đóng hồ sơ khi đủ điều kiện và tạo nhắc đánh giá thử việc, để kết thúc onboarding đúng hạn. | Could · 3 · P3 | US-ONB-25 | AC-UC-ONB-12 |
| US-ONB-41 | Là HR và bên phụ trách, tôi muốn mỗi chặng, việc, ticket hiện trạng thái thời gian (Đúng hạn, Sắp đến hạn, Quá hạn, Xong trễ), để biết việc nào cần xử lý trước. | Must · 5 · P1 | US-ONB-18, 25 | AC-UC-ONB-10 |

US-ONB-35…39 là icebox (lịch Outlook/Teams, thao tác trên Teams, chữ ký số, báo cáo xu hướng, process tự sinh từ offer) — xem [invest-requirements.md](../invest-requirements.md#6-icebox-sau-v1).

Tổng V1: Must 17 story / 83 SP · Should 12 / 57 · Could 6 / 26 · Won't 1 / 5.

## Per-story INVEST review

`PASS` means the current design provides enough information for planning and acceptance. It does not claim that implementation or tests already exist.

| Story | I | N | V | E | S | T | Notes |
|---|---|---|---|---|---|---|---|
| US-ONB-01 | PASS | PASS | PASS | PASS | PASS | PASS | Mẫu có thể seed tay ở P1 |
| US-ONB-02 | PASS | PASS | PASS | PASS | PASS | PASS | Cần engine (18) |
| US-ONB-03 | PASS | PASS | PASS | PASS | PASS | PASS | Sổ cấp phát là nguồn chính (Q-09) |
| US-ONB-04 | PASS | PASS | PASS | PASS | PASS | PASS | Điều kiện D-1 ở checklist catalog mục 7 |
| US-ONB-05 | PASS | PASS | PASS | PASS | PASS | PASS | Tài khoản tạm NFR-SEC-04 |
| US-ONB-06 | PASS | PASS | PASS | OPEN | OPEN | PASS | Tách (a) đồng ý + tải, (b) xem/sửa trích xuất. Chờ Q-04, Q-15 |
| US-ONB-07 | PASS | PASS | PASS | OPEN | OPEN | PASS | Tách (a) trường tin cậy cao, (b) rà dưới ngưỡng. Ngưỡng chờ Q-06 |
| US-ONB-08 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-09 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-10 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-11 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-12 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-13 | PASS | PASS | PASS | OPEN | PASS | PASS | LMS chưa chốt (Q-16); ghi nhận thủ công được |
| US-ONB-14 | PASS | PASS | PASS | OPEN | PASS | PASS | Như 13 |
| US-ONB-15 | PASS | PASS | PASS | PASS | PASS | PASS | Ngưỡng giờ là cấu hình |
| US-ONB-16 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-17 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-18 | PASS | PASS | PASS | PASS | PASS | PASS | Đã có prototype |
| US-ONB-19 | PASS | PASS | PASS | OPEN | OPEN | PASS | Tách: dán/Excel · eHiring (Q-02) · OCR CV (Q-15) |
| US-ONB-20 | PASS | PASS | PASS | PASS | PASS | PASS | Loại biến thể cần HR xác nhận |
| US-ONB-21 | PASS | PASS | PASS | OPEN | OPEN | PASS | Tách: phòng ban · người + lịch rảnh · xử lý từ chối. Nguồn lịch Q-28 |
| US-ONB-22 | PASS | PASS | PASS | PASS | PASS | PASS | Màn nhận ticket thuộc M3 |
| US-ONB-23 | PASS | PASS | PASS | OPEN | PASS | PASS | Hàng đợi theo công ty con (Q-18) |
| US-ONB-24 | PASS | PASS | PASS | PASS | OPEN | PASS | Tách: drawer + mẫu · AI tổng hợp · kèm email |
| US-ONB-25 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-26 | PASS | OPEN | PASS | PASS | PASS | PASS | Phạm vi người mới được xác nhận (Q-29) |
| US-ONB-27 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-28 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-29 | PASS | PASS | PASS | PASS | PASS | PASS | BR-ONB-16 |
| US-ONB-30 | PASS | OPEN | OPEN | PASS | PASS | PASS | Phụ thuộc Q-27; nếu bỏ chat thì dùng nút "Kiểm tra kế hoạch" |
| US-ONB-31 | PASS | OPEN | PASS | PASS | PASS | PASS | Quyền ghi kênh chung của back-office chưa chốt |
| US-ONB-32 | PASS | OPEN | FAIL | OPEN | PASS | PASS | Trái BR-COM-04 |
| US-ONB-33 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-34 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-ONB-40 | PASS | PASS | PASS | PASS | PASS | PASS | BR-ONB-14 |
| US-ONB-41 | PASS | OPEN | PASS | PASS | PASS | PASS | Ngưỡng "Sắp đến hạn" chờ chốt (BR-ONB-20) |

## Cross-cutting acceptance constraints

- Tập vai trò cố định: `ONB_HR`, `ONB_HR_ADMIN`, `NEW_HIRE`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`.
- Phân quyền theo vai trò và phạm vi dữ liệu do backend cưỡng chế; UI ẩn/hiện chỉ phục vụ trải nghiệm.
- Hạn, ngày làm việc, trạng thái thời gian, mức sẵn sàng do backend tính; AI không tính số (AI-2).
- Nội dung AI có nhãn, chỉ có hiệu lực khi người dùng Áp dụng / Gửi; ghi log (BR-COM-02, NFR-AI-01).
- Lỗi theo Problem Details (`application/problem+json`) với `errorCode` chuẩn.
- Tệp giấy tờ: mã hoá khi lưu, mỗi lần xem ghi log (NFR-SEC-01, 03); chỉ nhận PDF, JPG, PNG.

**Related:** [Use cases](03-use-cases.md) · [Acceptance criteria](06-acceptance-criteria.md) · [API contract](api/openapi.yaml)
