# Feature Catalog

> Design status: TARGET V1 with CURRENT PROTOTYPE status recorded separately

The status column describes the current prototype. Target V1 behavior is defined by the use cases, acceptance criteria, API contract, and architecture documents.

UI product: **HRM · Offboarding**.

Mã giữ theo hệ mã dự án (`F-OFB-xx`). F-OFB-01…12 từ [01-requirements.md](../01-requirements.md#5-features); F-OFB-13…20 bổ sung từ prototype; F-OFB-21…23 thuộc quyết định đang chờ.

| ID | Name | V1 | Status |
|---|---|---|---|
| F-OFB-01 | Đơn nghỉ việc và duyệt (LWD sớm nhất, rút đơn) | Yes | Partial (tính thời hạn báo trước trong drawer người nghỉ) |
| F-OFB-02 | Hồ sơ offboarding sinh từ mẫu theo lý do, nạp Sổ cấp phát | Yes | Implemented Mock |
| F-OFB-03 | Bàn giao công việc | Yes (nội dung OPEN — D-OFB-04) | Implemented Mock |
| F-OFB-04 | Hoàn trả tài sản | Yes (bằng chứng OPEN — D-OFB-06) | Implemented Mock |
| F-OFB-05 | Thu hồi quyền truy cập theo LWD | Yes | Implemented Mock |
| F-OFB-06 | Clearance | Yes | Implemented Mock |
| F-OFB-07 | Đầu vào quyết toán | Yes | Partial (hạn thanh toán, bảng trên cổng) |
| F-OFB-08 | Bộ giấy tờ nghỉ việc | Yes (bản cứng OPEN — D-OFB-03) | Partial |
| F-OFB-09 | Exit interview | Yes | Implemented Mock (phía người nghỉ) |
| F-OFB-10 | Thông báo | Yes | Partial |
| F-OFB-11 | Bảng theo dõi | Yes | Implemented Mock |
| F-OFB-12 | AI hỗ trợ (tóm tắt, chỉ ra việc còn mở) | Yes | Implemented Mock |
| F-OFB-13 | Hồ sơ một / nhiều người theo LWD, timeline chặng | Yes | Implemented Mock |
| F-OFB-14 | Chỉ định phụ trách, ticket tuỳ chỉnh, kết quả cần đạt | Yes | Implemented Mock |
| F-OFB-15 | Checklist chuẩn bị | Yes | Implemented Mock |
| F-OFB-16 | Cổng nghỉ việc cho người nghỉ | Yes | Implemented Mock |
| F-OFB-17 | Màn nhận bàn giao cho người nhận | Yes | Implemented Mock |
| F-OFB-18 | Tiến độ chung theo vai trò | Yes | Implemented Mock |
| F-OFB-19 | Trạng thái thời gian, quá hạn | Yes | Implemented Mock |
| F-OFB-20 | Tài liệu import / export | Yes | Implemented Mock |
| F-OFB-21 | Đề xuất nghỉ việc do quản lý tạo | OPEN (D-OFB-01) | Not Started |
| F-OFB-22 | Form chính sách thanh toán phép, gọi Payroll API | OPEN (D-OFB-05) | Not Started |
| F-OFB-23 | Trợ lý hướng dẫn việc tiếp theo | OPEN (D-OFB-07, Q-27) | Implemented Mock (trợ lý trên cổng, nhận bàn giao) |

## Khởi tạo

### F-OFB-01 Đơn nghỉ việc và duyệt

**Current prototype:** drawer người nghỉ hiện loại hợp đồng, thời hạn báo trước, LWD sớm nhất.

**Target V1:** form lý do, ngày mong muốn; code tính thời hạn báo trước và LWD sớm nhất (BR-OFB-01, 02); duyệt theo cấp trên nền tảng ticket; không tự duyệt đơn của mình (BR-OFB-03); rút đơn trước LWD khi công ty đồng ý (BR-OFB-04).

### F-OFB-13 Hồ sơ theo LWD

**Current prototype:** danh sách hồ sơ (LWD, lý do, người nghỉ, kết quả, ticket đã nhận, quá hạn, hạn thanh toán, trạng thái); màn soạn giống onboarding với stepper theo LWD (Trước ngày cuối · LWD · Sau ngày cuối).

**Target V1:** một hồ sơ cho một người hoặc một đợt cùng LWD; chặng sinh từ mẫu theo lý do nghỉ (BR-OFB-05 nạp Sổ cấp phát); đổi LWD thì lịch thu hồi, ticket khoá tài khoản, hạn thanh toán tính lại.

### F-OFB-14, F-OFB-15 Điều phối và chuẩn bị

Cùng hành vi với Onboarding F-ONB-18, 20, 21, 03: chỉ định phòng ban / người, chấp nhận / từ chối, mẫu ticket thu hồi / khoá tài khoản / clearance, kết quả cần đạt có người đánh done, checklist chuẩn bị có người thực hiện.

## Thực hiện

- **F-OFB-03 Bàn giao:** người nghỉ lập danh mục (việc, tài liệu, đầu mối, quyền quản trị), gửi người nhận; người nhận xác nhận / hỏi lại / trả lại từng hạng mục; quản lý xác nhận hoàn tất. **OPEN (D-OFB-04):** nếu nội dung dự án là mật thì HRM chỉ lưu mã hạng mục và kết quả xác nhận, không lưu link, mô tả chi tiết.
- **F-OFB-04 Hoàn trả tài sản:** ticket theo từng tài sản từ Sổ cấp phát; ghi tình trạng; thiếu, hỏng chuyển Kế toán, hệ thống không tự tính bồi thường (BR-OFB-14). **OPEN (D-OFB-06):** bằng chứng của cả hai bên.
- **F-OFB-05 Thu hồi quyền:** ticket khoá có giờ thực hiện cuối ngày LWD (BR-OFB-06); nghỉ ngay thì thu hồi tức thì; chuyển tiếp email cần quản lý đề nghị, có thời hạn (BR-OFB-07).
- **F-OFB-06 Clearance:** Kế toán, L&D, Hành chính, IT xác nhận "không tồn" hoặc ghi khoản tồn kèm căn cứ; quá hạn leo thang, không mặc định "không tồn" (BR-OFB-08).

## Kết thúc

- **F-OFB-07 Đầu vào quyết toán:** gom công đến LWD, phép chưa nghỉ, khoản khấu trừ có căn cứ; số do code tính (BR-OFB-12, 13); chuyển C&B / Payroll bằng file (NFR-INT-01). Hạn thanh toán LWD + 14 ngày làm việc (BR-OFB-10).
- **F-OFB-08 Giấy tờ:** quyết định / thông báo chấm dứt, biên bản bàn giao, xác nhận công tác; AI soạn nháp từ mẫu, HR phát hành; theo dõi ký và trả giấy tờ gốc (BR-OFB-11).
- **F-OFB-09 Exit interview:** bộ câu hỏi, ghi nhận; báo cáo tổng hợp ẩn danh, nhóm < 5 người không hiện riêng; quản lý không xem bản của nhân viên mình (BR-OFB-16).
- **F-OFB-11 Bảng theo dõi, đóng hồ sơ:** đóng khi đủ điều kiện BR-OFB-15, nếu thiếu chỉ "Đóng có tồn đọng" kèm người theo dõi.

## Trải nghiệm các bên

- **F-OFB-16 Cổng nghỉ việc:** việc cần làm trước LWD, bàn giao, tài sản và tài khoản, clearance, exit interview, lịch ngày cuối, giấy tờ, quyết toán; trợ lý nghỉ việc (hỏi đáp, soạn nháp) — trợ lý chờ Q-27.
- **F-OFB-17 Nhận bàn giao:** từng hạng mục xác nhận / hỏi lại / trả lại, buổi chuyển giao có kiểm tra lịch, quyền sẽ chuyển, báo nhận đủ cho quản lý; AI tóm tắt và gợi ý câu hỏi.
- **F-OFB-18 Tiến độ chung:** 6 giai đoạn; mỗi bên cập nhật tiến độ, hoàn thành có kết quả; clearance ghi khoản tồn; kênh chung / nội bộ; ẩn công nợ, quyết toán, exit interview với người không có quyền.

## Thời gian, truy vết, AI

- **F-OFB-19 Trạng thái thời gian:** Đúng hạn, Sắp đến hạn, Quá hạn, Xong đúng hạn, Xong trễ cho chặng, kết quả, việc chuẩn bị, ticket; cuộn lên hồ sơ; người nghỉ thấy "Đang chậm" thay vì "Quá hạn" với việc của bên khác (BR-OFB-17).
- **F-OFB-20 Tài liệu import / export:** như F-ONB-22.
- **F-OFB-12 AI:** tóm tắt bàn giao, chỉ ra việc, tài sản, quyền còn mở; soạn nháp giấy tờ; giải thích con số quyết toán; không tính số, không xác nhận.
