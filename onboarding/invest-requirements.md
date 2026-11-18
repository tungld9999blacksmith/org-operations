# M1 — Onboarding: User stories theo INVEST

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Về README](../README.md) · [Scope](scope.md) · [PRD](onboarding-prd.md) · [User stories](user-stories.md) · [Information architecture](information-architecture.md)

Backlog gồm **34 user story**: 17 kế thừa từ [01-requirements.md](01-requirements.md) và 17 bổ sung từ prototype v2. Mỗi story phải qua kiểm tra INVEST trước khi vào sprint; câu chuyện và tiêu chí chấp nhận ở [user-stories.md](user-stories.md).

## 1. Tiêu chí INVEST áp dụng cho M1

| Tiêu chí | Ý nghĩa trong onboarding |
|---|---|
| **I**ndependent | Giao được giá trị riêng. Phụ thuộc chỉ khi bắt buộc (cần process đã có, cần màn ticket M3, cần cổng người mới) và ghi ở cột Phụ thuộc |
| **N**egotiable | Bố cục, cách chọn người, mẫu ticket, mô hình AI đổi được, miễn giữ: người quyết định, AI chỉ soạn nháp (AI-1…AI-5), mọi thao tác có log |
| **V**aluable | Có giá trị cho HR (ít điều phối tay), cho bên phụ trách (đủ thông tin, rõ việc), cho người mới (biết trước, không chờ), hoặc cho kiểm soát (truy vết) |
| **E**stimable | Rõ vai trò, màn hình, trạng thái, rule, trường hợp lỗi, phân quyền. Story phụ thuộc câu hỏi mở mức **Chặn** thì đánh ⚠ |
| **S**mall | Một năng lực, tách được task UI / logic / test trong ≤ 1 sprint (2 tuần). Story 8 SP phải có phương án tách; 13 SP bắt buộc tách |
| **T**estable | Có tiêu chí Given–When–Then quan sát được, gồm trường hợp thiếu dữ liệu, bị từ chối, quá hạn, vượt quyền |

## 2. Backlog

MoSCoW: **Must** = cần cho P1 (lập kế hoạch, điều phối); **Should** = cần cho V1 nhưng sau lõi; **Could** = bổ trợ; **Won't (V1)** = chờ quyết định. SP theo Fibonacci. Giai đoạn theo [PRD tổng](../01-prd.md#6-lộ-trình-đề-xuất).

| ID | User story (rút gọn) | Ưu tiên | SP | Giai đoạn | Phụ thuộc |
|---|---|---|---|---|---|
| US-ONB-01 | HR: hồ sơ tạo từ mẫu theo vị trí | Must | 5 | P1 | — |
| US-ONB-02 | HR: ticket back-office tự sinh khi phát hành | Must | 5 | P1 | 18 |
| US-ONB-03 | IT: ghi mã tài sản khi hoàn thành | Must | 3 | P1 | 02 |
| US-ONB-04 | HR: mức sẵn sàng D-1 | Must | 5 | P1 | 02, 25 |
| US-ONB-05 | Người mới: thông tin ngày đầu trên cổng | Should | 3 | P2 | 29 |
| US-ONB-06 | Người mới: nộp bản mềm hồ sơ | Should | 8 | P2 | 05 |
| US-ONB-07 | HR Admin: điền sẵn từ OCR | Should | 8 | P2 | 06 |
| US-ONB-08 | HR Admin: cảnh báo bất nhất | Should | 5 | P2 | 07 |
| US-ONB-09 | HR Admin: đối chiếu bản gốc | Should | 3 | P2 | 06 |
| US-ONB-10 | HR: thư soạn sẵn, HR bấm gửi | Must | 5 | P1 | 01 |
| US-ONB-11 | Quản lý: mẫu kế hoạch hội nhập | Could | 5 | P3 | — |
| US-ONB-12 | Người mới: thấy lộ trình | Could | 3 | P3 | 11, 05 |
| US-ONB-13 | HR/L&D: điểm danh, gán bài thu hoạch | Could | 5 | P3 | — |
| US-ONB-14 | Người mới: làm bài thu hoạch | Could | 5 | P3 | 13 |
| US-ONB-15 | HR: nhắc, leo thang việc trễ | Must | 5 | P1 | 02 |
| US-ONB-16 | HR: gỡ người không nhận việc | Should | 5 | P3 | 02 |
| US-ONB-17 | Người mới: đọc, xác nhận policy | Should | 3 | P2 | 05 |
| US-ONB-18 | HR: process nhiều người | Must | 5 | P1 | — |
| US-ONB-19 | HR: nhập người mới từ nguồn | Should | 8 | P2 | 18 |
| US-ONB-20 | HR: chặng khác nhau theo người | Must | 5 | P1 | 18 |
| US-ONB-21 | HR: chỉ định người theo lịch rảnh | Must | 8 | P1 | 18 |
| US-ONB-22 | Người hỗ trợ: chấp nhận / từ chối ticket | Must | 5 | P1 | 21, M3 |
| US-ONB-23 | Trưởng bộ phận: nhận ticket phòng, phân công | Must | 3 | P1 | 18, M3 |
| US-ONB-24 | HR: tạo ticket tuỳ chỉnh (mẫu, AI, email) | Must | 8 | P1 | 21 hoặc 23 |
| US-ONB-25 | Bên được giao: đánh done kết quả cần đạt | Must | 5 | P1 | 18 |
| US-ONB-26 | Người mới: xác nhận phần của mình | Should | 3 | P2 | 25, 05 |
| US-ONB-27 | HR: giao việc checklist chuẩn bị | Must | 3 | P1 | 18 |
| US-ONB-28 | HR: tài liệu đã export, người tạo | Should | 3 | P2 | 24 |
| US-ONB-29 | HR: phát hành có kiểm tra | Must | 5 | P1 | 18, 21 |
| US-ONB-30 | HR: trợ lý kiểm tra xung đột, đề xuất | Could | 5 | P2 | 18, Q-27 |
| US-ONB-31 | Các bên: trao đổi trên màn theo dõi chung | Should | 5 | P2 | 29 |
| US-ONB-32 | Người mới: hỏi đáp trên cổng | Won't (V1) | 5 | — | 05, Q-27 |
| US-ONB-33 | HR: agent trong việc checklist | Should | 3 | P1 | 27 |
| US-ONB-34 | HR: đổi D0 của process | Must | 3 | P1 | 18 |

**Tổng:** Must 16 story / 78 SP · Should 12 / 57 SP · Could 5 / 23 SP · Won't 1 / 5 SP.

## 3. Kiểm tra INVEST chi tiết

| ID | I | N | V | E | S | T | Ghi chú, rủi ro, phương án tách |
|---|---|---|---|---|---|---|---|
| US-ONB-01 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | Mẫu có thể seed tay ở P1 |
| US-ONB-02 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Cần process (18) |
| US-ONB-03 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Cần ticket (02); Sổ cấp phát là nguồn chính (Q-09) |
| US-ONB-04 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Cần 02, 25; danh sách điều kiện D-1 ở [checklist mục 7](02-checklist-catalog.md#7-điều-kiện-sẵn-sàng-ngày-đầu-kiểm-tra-tại-d-1) |
| US-ONB-05 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Cần process đã phát hành; tài khoản tạm (NFR-SEC-04) |
| US-ONB-06 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Tách: (a) đồng ý xử lý dữ liệu + tải giấy tờ, (b) xem, sửa kết quả trích xuất. E ⚠ vì Q-04, Q-15 mức Chặn |
| US-ONB-07 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Tách: (a) điền trường tin cậy cao, (b) rà trường dưới ngưỡng kèm ảnh vùng. Ngưỡng chờ Q-06 |
| US-ONB-08 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Cần 07 |
| US-ONB-09 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-10 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-11 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-12 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Cần 11 |
| US-ONB-13 | ✅ | ✅ | ✅ | ⚠ | ✅ | ✅ | LMS chưa chốt (Q-16); có thể ghi nhận thủ công |
| US-ONB-14 | ⚠ | ✅ | ✅ | ⚠ | ✅ | ✅ | Như 13 |
| US-ONB-15 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Ngưỡng giờ là cấu hình |
| US-ONB-16 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-17 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-18 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | Đã có prototype v2 |
| US-ONB-19 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Tách: (a) dán danh sách, Excel; (b) eHiring (chờ Q-02); (c) OCR CV (chờ Q-15) |
| US-ONB-20 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Danh sách loại biến thể (thiết bị, hậu cần, giấy tờ, phòng ban) cần HR xác nhận |
| US-ONB-21 | ⚠ | ✅ | ✅ | ⚠ | ⚠ | ✅ | 8 SP. Tách: (a) gửi phòng ban, (b) tìm người + lịch rảnh + cảnh báo bận, (c) xử lý từ chối. Nguồn lịch rảnh chờ Q-28 |
| US-ONB-22 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Màn nhận ticket thuộc M3 ([ticket](../ticket/README.md)) |
| US-ONB-23 | ⚠ | ✅ | ✅ | ⚠ | ✅ | ✅ | Hàng đợi theo phòng ở từng công ty con chờ Q-18 |
| US-ONB-24 | ⚠ | ✅ | ✅ | ✅ | ⚠ | ✅ | 8 SP. Tách: (a) drawer + mẫu + chỉ ticket, (b) AI tổng hợp mô tả, (c) kèm email |
| US-ONB-25 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-26 | ⚠ | ⚠ | ✅ | ✅ | ✅ | ✅ | N ⚠: phạm vi người mới được xác nhận chờ Q-29 |
| US-ONB-27 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-28 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-29 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | Rule kiểm tra ở BR-ONB-16 (đề xuất) |
| US-ONB-30 | ⚠ | ⚠ | ✅ | ✅ | ✅ | ✅ | V, N phụ thuộc Q-27; nếu bỏ chat thì giữ nút "Kiểm tra kế hoạch" thay thế |
| US-ONB-31 | ⚠ | ⚠ | ✅ | ✅ | ✅ | ✅ | Quyền ghi của back-office vào kênh chung chưa chốt |
| US-ONB-32 | ⚠ | ⚠ | ⚠ | ⚠ | ✅ | ✅ | Trái BR-COM-04 nếu giữ quyết định họp 15/11; thay thế: FAQ có tìm kiếm |
| US-ONB-33 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |
| US-ONB-34 | ⚠ | ✅ | ✅ | ✅ | ✅ | ✅ | |

**Tổng hợp:** 5 story 8 SP đều có phương án tách (06, 07, 19, 21, 24). 4 story ⚠ ở N hoặc V (26, 30, 31, 32) do Q-27, Q-29 và quyền ghi kênh chung. Không story nào 13 SP.

## 4. Ma trận truy vết

Trang `P-ONB-*`, drawer `D-ONB-*`, modal `M-ONB-*` định nghĩa ở [information-architecture.md](information-architecture.md#2-sitemap).

| US | Feature | UC | AC | BR | Trang |
|---|---|---|---|---|---|
| US-ONB-01 | F-ONB-01, 02, 16 | UC-ONB-01, 13 | AC-ONB-01.1–3 | BR-ONB-01, 02 | P-ONB-02, 03 |
| US-ONB-02 | F-ONB-04 | UC-ONB-13 | AC-ONB-02.1–2 | BR-ONB-16 | P-ONB-03, 09 |
| US-ONB-03 | F-ONB-04 | UC-ONB-03 | AC-ONB-03.1–2 | BR-ONB-05 | P-ONB-10 |
| US-ONB-04 | F-ONB-13, 20 | UC-ONB-10 | AC-ONB-04.1–2 | BR-ONB-06 | P-ONB-01 |
| US-ONB-05 | F-ONB-05 | UC-ONB-07 | AC-ONB-05.1–2 | NFR-SEC-04 | P-ONB-12, 16 |
| US-ONB-06 | F-ONB-05, 06 | UC-ONB-04 | AC-ONB-06.1–3 | BR-DOC-01, 02 | P-ONB-13 |
| US-ONB-07 | F-ONB-06 | UC-ONB-05 | AC-ONB-07.1–2 | BR-DOC-02, 03, 11 | P-ONB-06 |
| US-ONB-08 | F-ONB-06 | UC-ONB-05 | AC-ONB-08.1–2 | BR-DOC-04, 08 | P-ONB-06 |
| US-ONB-09 | F-ONB-07 | UC-ONB-06 | AC-ONB-09.1–2 | BR-DOC-05, 06 | P-ONB-06 |
| US-ONB-10 | F-ONB-08 | UC-ONB-07 | AC-ONB-10.1–3 | BR-ONB-10 | P-ONB-04 |
| US-ONB-11 | F-ONB-11 | UC-ONB-09 | AC-ONB-11.1–2 | — | P-ONB-19 |
| US-ONB-12 | F-ONB-11 | UC-ONB-09 | AC-ONB-12.1 | — | P-ONB-16 |
| US-ONB-13 | F-ONB-09, 10 | UC-ONB-08 | AC-ONB-13.1 | BR-ONB-13 | P-ONB-07 |
| US-ONB-14 | F-ONB-10 | UC-ONB-08 | AC-ONB-14.1 | BR-ONB-13 | P-ONB-18 |
| US-ONB-15 | F-ONB-13 | UC-ONB-10 | AC-ONB-15.1–2 | BR-ONB-07 | P-ONB-01 |
| US-ONB-16 | F-ONB-14 | UC-ONB-11 | AC-ONB-16.1–2 | BR-ONB-12 | D-ONB-02 |
| US-ONB-17 | F-ONB-05 | UC-ONB-04 | AC-ONB-17.1 | — | P-ONB-15 |
| US-ONB-18 | F-ONB-16 | UC-ONB-13 | AC-ONB-18.1–4 | BR-ONB-01 | P-ONB-02, M-ONB-01 |
| US-ONB-19 | F-ONB-23 | UC-ONB-17 | AC-ONB-19.1–3 | BR-DOC-02 | P-ONB-03, D-ONB-02 |
| US-ONB-20 | F-ONB-19 | UC-ONB-13 | AC-ONB-20.1–3 | BR-ONB-18 | P-ONB-03, D-ONB-02 |
| US-ONB-21 | F-ONB-18 | UC-ONB-14 | AC-ONB-21.1–4 | BR-ONB-17 | P-ONB-03, M-ONB-04, D-ONB-03 |
| US-ONB-22 | F-ONB-18 | UC-ONB-14 | AC-ONB-22.1–3 | BR-ONB-17 | P-ONB-09, 10 |
| US-ONB-23 | F-ONB-18 | UC-ONB-14 | AC-ONB-23.1–2 | — | P-ONB-09 |
| US-ONB-24 | F-ONB-21 | UC-ONB-15 | AC-ONB-24.1–6 | BR-ONB-10, 19 | D-ONB-03 |
| US-ONB-25 | F-ONB-20 | UC-ONB-16 | AC-ONB-25.1–5 | BR-ONB-15 | P-ONB-03, 10 |
| US-ONB-26 | F-ONB-20 | UC-ONB-16 | AC-ONB-26.1–3 | BR-ONB-15 | P-ONB-12 |
| US-ONB-27 | F-ONB-03 | UC-ONB-13 | AC-ONB-27.1–3 | — | P-ONB-03, D-ONB-01 |
| US-ONB-28 | F-ONB-22 | UC-ONB-15 | AC-ONB-28.1–3 | BR-ONB-19, BR-COM-02 | P-ONB-03, M-ONB-05 |
| US-ONB-29 | F-ONB-16 | UC-ONB-13 | AC-ONB-29.1–3 | BR-ONB-16 | P-ONB-03, M-ONB-03 |
| US-ONB-30 | F-ONB-23 | UC-ONB-13 | AC-ONB-30.1–2 | BR-COM-02 | P-ONB-03 |
| US-ONB-31 | F-ONB-24 | UC-ONB-18 | AC-ONB-31.1–3 | BR-COM-03 | P-ONB-11 |
| US-ONB-32 | F-ONB-25 | UC-ONB-18 | AC-ONB-32.1–2 | BR-COM-04 | P-ONB-12 |
| US-ONB-33 | F-ONB-26 | UC-ONB-13 | AC-ONB-33.1–3 | BR-COM-02 | D-ONB-01 |
| US-ONB-34 | F-ONB-14, 17 | UC-ONB-11 | AC-ONB-34.1–3 | BR-ONB-03 | P-ONB-03 |

**Độ phủ:** F-ONB-01…26 đều có ít nhất một story, trừ F-ONB-12 (theo dõi ký, P3) và F-ONB-15 (đóng hồ sơ, P3), sẽ bổ sung story khi vào P3. UC-ONB-01…18 đều có story. BR-ONB-15…19 là đề xuất trong [PRD mục 6](onboarding-prd.md#6-business-rules-bổ-sung-đề-xuất).

## 5. Definition of Ready / Done

| | Điều kiện |
|---|---|
| **Ready** | INVEST không còn ⚠ ở E, S (hoặc đã tách) · câu hỏi mở mức Chặn liên quan đã trả lời · có AC Given–When–Then gồm trường hợp lỗi và quyền · có trang/drawer trong IA · trạng thái và màu badge đã có trong [state contract](information-architecture.md#7-uiux-state-contract) |
| **Done** | Đạt mọi AC · có log cho thao tác trên hồ sơ, ticket, tài liệu (BR-COM-03) · nội dung AI có nhãn và nút Áp dụng / Bỏ qua (BR-COM-02) · đủ trạng thái rỗng, đang tải, lỗi · bàn phím và trình đọc màn hình dùng được · HR xác nhận trên dữ liệu mẫu |

## 6. Icebox (sau V1)

| ID | Story |
|---|---|
| US-ONB-35 | Là HR, tôi muốn lịch rảnh lấy trực tiếp từ Outlook/Teams, để không phải cập nhật lịch trong HRM. |
| US-ONB-36 | Là trưởng bộ phận back-office, tôi muốn phân công và đánh done trên Teams, để không phải mở web. |
| US-ONB-37 | Là người mới, tôi muốn ký hợp đồng bằng chữ ký số trên cổng, để không cần ký giấy ngày đầu. |
| US-ONB-38 | Là trưởng phòng HR, tôi muốn xem xu hướng thời gian chuẩn bị theo bộ phận, để cải thiện quy trình. |
| US-ONB-39 | Là HR, tôi muốn process tự sinh từ danh sách offer đã ký theo tuần, để không phải tạo đợt thủ công. |
