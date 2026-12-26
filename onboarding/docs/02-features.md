# Feature Catalog

> Design status: TARGET V1 with CURRENT PROTOTYPE status recorded separately

The status column describes the current implementation as of 2026-12-26: the React prototype (`src/hrm-web`, mock data, not wired to the API) and the backend (`src/Modules/Onboarding`). Target V1 behavior is defined by the use cases, acceptance criteria, API contract, and architecture documents.

Status values: **Implemented Mock** = screen works on sample data only · **Partial** = part of the behavior exists · **Backend implemented** = API slices built and unit-tested, UI still on mock data · **Backend partial** = some API slices built · **Not Started**.

UI product: **HRM · Onboarding**.

Mã feature giữ theo hệ mã của dự án (`F-ONB-xx`) để khớp với tài liệu cũ và các module khác. Giai đoạn phát hành: P1 → P2 → P3 trong V1.

| ID | Name | V1 | Phase | Status |
|---|---|---|---|---|
| F-ONB-01 | Mẫu onboarding | Yes | P1 | Backend implemented (`listTemplates`, `createTemplate`, `updateTemplate`; `createProcess` sinh chặng từ phiên bản hiệu lực — FEAT-ONB-006) · UI nối API ở `VITE_API_MODE=http` |
| F-ONB-02 | Khởi tạo hồ sơ onboarding (qua process) | Yes | P1 | Backend partial (`publishProcess` mở một hồ sơ `PREPARING` cho mỗi người, chặn trùng theo BR-ONB-01; các trạng thái sau chưa có) · UI mock |
| F-ONB-03 | Checklist chuẩn bị đa bên | Yes | P1 | Backend implemented (`createPrepTask`, `updatePrepTask`) · UI mock |
| F-ONB-04 | Ticket back-office tự sinh | Yes | P1 | Partial (sinh khi phát hành, chỉ trên mock; backend `publishProcess` chưa sinh ticket — FEAT-ONB-002) |
| F-ONB-05 | Cổng người mới | Yes | P2 | Implemented Mock |
| F-ONB-06 | OCR và AI kiểm tra hồ sơ | Yes | P2 | Implemented Mock (kết quả giả lập) |
| F-ONB-07 | Đối chiếu bản cứng – bản mềm | Yes | P2 | Implemented Mock |
| F-ONB-08 | Thư và nhắc lịch | Yes | P1 | Partial (soạn thư, không gửi) |
| F-ONB-09 | Định hướng, đào tạo hội nhập | Yes | P3 | Implemented Mock |
| F-ONB-10 | Bài thu hoạch, bài test | Yes | P3 | Partial |
| F-ONB-11 | Kế hoạch hội nhập phòng ban | Yes | P3 | Not Started |
| F-ONB-12 | Theo dõi ký giấy tờ | Yes | P3 | Partial (danh sách trên cổng) |
| F-ONB-13 | Bảng theo dõi của HR | Yes | P1 | Implemented Mock |
| F-ONB-14 | Đổi ngày đi làm, no-show | Yes | P1 (đổi D0) · P3 (no-show) | Backend partial (`changeProcessStartDate` dời hạn theo ngày làm việc; `removeProcessPerson` chỉ khi process còn Nháp — gỡ sau phát hành theo BR-ONB-12 chưa hỗ trợ) · UI mock |
| F-ONB-15 | Đóng hồ sơ, chuyển thử việc | Yes | P3 | Not Started |
| F-ONB-16 | Process onboarding một / nhiều người | Yes | P1 | Backend implemented (FEAT-ONB-001: `createProcess`, `updateProcess`, `getProcess`, `listProcesses`, `publishProcess`, thêm/sửa người mới) · UI mock |
| F-ONB-17 | Timeline chặng (stepper) | Yes | P1 | Backend partial (`createStep`, `updateStep`, `deleteStep`; trạng thái phụ trách trên chặng chưa có) · UI mock |
| F-ONB-18 | Chỉ định phụ trách, chấp nhận/từ chối | Yes | P1 | Implemented Mock (lịch rảnh mẫu) |
| F-ONB-19 | Khác nhau theo người | Yes | P1 | Backend implemented (`setStepVariants`) · UI mock |
| F-ONB-20 | Kết quả cần đạt | Yes | P1 | Implemented Mock |
| F-ONB-21 | Tạo ticket tuỳ chỉnh | Yes | P1 | Implemented Mock |
| F-ONB-22 | Tài liệu import / export | Yes | P2 | Implemented Mock |
| F-ONB-23 | Trợ lý nhập liệu và kế hoạch | OPEN (Q-27) | P2 | Implemented Mock |
| F-ONB-24 | Màn theo dõi chung | Yes | P2 | Implemented Mock |
| F-ONB-25 | Hỏi đáp trên cổng người mới | No (Q-27) | — | Implemented Mock (sẽ gỡ nếu Q-27 giữ BR-COM-04) |
| F-ONB-26 | Agent trong việc checklist | Yes | P1 | Implemented Mock |
| F-ONB-27 | Trạng thái thời gian, quá hạn | Yes | P1 | Backend partial (`DueDateCalculator`, `TimeStatusCalculator`; trả trong `listProcesses`, `getProcess`; chưa có cho ticket, kết quả cần đạt) · UI mock |
| F-ONB-28 | Hộp ticket thực hiện (back-office, người hỗ trợ) | Yes | P1 | Implemented Mock |
| F-ONB-29 | Việc tiếp theo trên cổng người mới | OPEN | P2 | Implemented Mock |

## L1 Lập kế hoạch

### F-ONB-01 Mẫu onboarding

**Current prototype:** màn mẫu ở bản HR v1, chưa chuyển sang bố cục v2.

**Target V1:** bộ chặng và đầu việc chuẩn theo vị trí, phòng ban, địa điểm, loại hợp đồng; có phiên bản và ngày hiệu lực; process mới sinh chặng từ mẫu có hiệu lực tại ngày tạo (BR-ONB-02).

### F-ONB-16 Process onboarding

**Current prototype:** danh sách process (Tất cả, Nháp, Đang chạy, Hoàn tất); tạo kiểu một người hoặc nhiều người; màn soạn.

**Target V1:** một process cho một người hoặc một đợt cùng D0. Trạng thái Nháp → Đang chạy → Hoàn tất. Phát hành chỉ khi qua kiểm tra BR-ONB-16; phát hành sinh một hồ sơ cho mỗi người (F-ONB-02), gửi ticket còn lại (F-ONB-04), mở cổng.

- F-ONB-16.1 Danh sách: cột process, loại, ngày đi làm, người mới, số chặng, ticket đã nhận, quá hạn, trạng thái, cập nhật.
- F-ONB-16.2 Màn soạn: checklist chuẩn bị (dropdown) trên timeline chặng; cột phải gồm tài liệu import/export và trợ lý.
- F-ONB-16.3 Xem như người mới; Lưu nháp; Phát hành / Cập nhật kế hoạch.

### F-ONB-17 Timeline chặng

**Target V1:** stepper ngang đánh số, nhóm Trước ngày đầu / Ngày đầu / Tuần đầu; bấm số mở nội dung chặng (cuộn riêng). Mỗi số thể hiện phụ trách (đã có người nhận, chờ phản hồi, cần xử lý) và trạng thái thời gian (dấu "!" khi quá hạn).

### F-ONB-19 Khác nhau theo người

**Target V1:** chặng bật "khác nhau theo người" có bảng giá trị riêng (thiết bị, hậu cần, giấy tờ, phòng ban); ticket của chặng luôn kèm bảng này (BR-ONB-18).

### F-ONB-03 Checklist chuẩn bị

**Target V1:** việc chuẩn bị của HR trước phát hành; mỗi việc có người thực hiện (HR, bên hỗ trợ hoặc người mới), hạn theo D0, ghi chú, tài liệu, gắn chặng. Đầu checklist hiện số việc quá hạn.

## L2 Điều phối

### F-ONB-18 Chỉ định phụ trách

**Target V1:** gửi ticket tới phòng ban (trưởng bộ phận phân công) hoặc người cụ thể theo lịch rảnh; cảnh báo khi người đang bận; người nhận chấp nhận hoặc từ chối kèm lý do; hạn chấp nhận mặc định 17:00 ngày làm việc kế tiếp (BR-ONB-17).

### F-ONB-21 Tạo ticket tuỳ chỉnh

**Target V1:** drawer gồm người nhận, hạn chấp nhận, cách gửi (chỉ ticket / ticket kèm email), mô tả theo mẫu hoặc AI tổng hợp (có nhãn, HR sửa), đính kèm kết quả cần đạt, bảng theo người, tài liệu. Email chỉ gửi khi HR bấm (BR-ONB-10).

### F-ONB-20 Kết quả cần đạt

**Target V1:** mỗi chặng có danh sách kết quả, mỗi kết quả giao cho một bên; bên được giao, HR hoặc người mới (việc đã nhận) đánh done; ghi người, vai trò, thời điểm; việc giao cho "Người mới" theo dõi từng người (BR-ONB-15).

### F-ONB-04 Ticket back-office và F-ONB-28 Hộp ticket thực hiện

**Current prototype:** hộp ticket theo vai trò IT, Hành chính, C&B, L&D; tab Của tôi / Của phòng; lọc Cần phản hồi, Đang làm, Đã xong.

**Target V1:** ticket thực hiện chạy trên nền tảng ticket M3. Người nhận chấp nhận/từ chối; trưởng bộ phận phân công trong phòng; đánh done từng kết quả; ticket cấp phát bắt buộc mã tài sản trước khi hoàn thành (BR-ONB-05); kết quả ghi Sổ cấp phát.

### F-ONB-14 Đổi ngày đi làm, no-show

**Target V1:** đổi D0 thì mọi hạn chưa xong dời theo, người phụ trách được báo, người bận ở lịch mới được cảnh báo (BR-ONB-03). No-show: gỡ người, đóng ticket mở, sinh ticket thu hồi (BR-ONB-12).

### F-ONB-27 Trạng thái thời gian, quá hạn

**Current prototype:** badge trên stepper, chặng, kết quả, checklist, danh sách process, theo dõi chung, hộp ticket.

**Target V1:** hệ thống tính trạng thái cho chặng, kết quả cần đạt, việc chuẩn bị, ticket: Đúng hạn, Sắp đến hạn, Quá hạn, Xong đúng hạn, Xong trễ. Trạng thái cuộn lên chặng → process. Ngưỡng "Sắp đến hạn" là cấu hình (BR-ONB-20).

## L3 Hồ sơ, giấy tờ

- **F-ONB-06 OCR, AI kiểm tra:** trích xuất có độ tin cậy từng trường; dưới ngưỡng không tự điền; chỉ ra bất nhất, thiếu, hết hạn (BR-DOC-02…04).
- **F-ONB-07 Đối chiếu bản cứng:** HR Admin đánh dấu "Đã đối chiếu bản gốc", ghi "Đã trả bản gốc" (BR-DOC-05, 06).
- **F-ONB-08 Thư, nhắc lịch:** thư chào mừng, thông tin ngày đầu; AI soạn nháp, HR bấm gửi.
- **F-ONB-12 Theo dõi ký:** danh sách giấy tờ phải ký, trạng thái, bản quét.

## L4 Trải nghiệm các bên

- **F-ONB-05 Cổng người mới:** việc cần làm, nộp hồ sơ, thông tin cá nhân, policy, lịch, người liên hệ, hợp đồng, bài thu hoạch. Tài khoản tạm (NFR-SEC-04).
- **F-ONB-29 Việc tiếp theo:** thẻ cho biết giờ, nơi, gặp ai, mang gì, việc kế tiếp; lấy từ timeline, do code chọn. **Status:** OPEN — chưa được chốt là yêu cầu; prototype tự thêm.
- **F-ONB-24 Màn theo dõi chung:** 6 giai đoạn, việc theo bên, thông tin chính được ghim, kênh chung / nội bộ; người mới không thấy kênh nội bộ.
- **F-ONB-25 Hỏi đáp trên cổng:** trái BR-COM-04; chờ Q-27. Thay thế đề xuất: FAQ có tìm kiếm.
- **F-ONB-09, 10, 11:** định hướng (lịch buổi, điểm danh), bài thu hoạch (ngưỡng đạt), kế hoạch hội nhập phòng ban 30-60-90.

## L5 AI hỗ trợ

- **F-ONB-26 Agent trong việc checklist:** `/soan`, `/tomtat`, `/viecnho`, `/email`; kết quả có nút Áp dụng.
- **F-ONB-23 Trợ lý nhập liệu và kế hoạch:** nhập người mới từ eHiring, Excel, OCR, dán danh sách; kiểm tra xung đột lịch; mọi thay đổi chờ HR bấm Áp dụng. **Status:** OPEN (Q-27).

## L6 Kiểm soát, truy vết

- **F-ONB-13 Bảng theo dõi:** tiến độ theo hồ sơ, theo bên; việc trễ; mức sẵn sàng D-1.
- **F-ONB-22 Tài liệu import / export:** Đã import (nguồn, dùng ở chặng nào); Đã export (ticket, email, nội dung AI; người tạo, cờ có AI) (BR-ONB-19).
- **F-ONB-15 Đóng hồ sơ:** kiểm tra điều kiện, tạo nhắc đánh giá thử việc (BR-ONB-14).
