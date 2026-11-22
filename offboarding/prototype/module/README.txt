HRM · Module Offboarding (prototype)
=====================================

Mở index.html bằng trình duyệt. Chọn vai trò ở góc phải; mỗi vai trò có các tab màn hình riêng.

Tệp
- index.html     Khung module: dropdown vai trò, tab màn hình theo vai trò.
- hr.html        HR: danh sách hồ sơ theo LWD, màn soạn (checklist chuẩn bị, stepper chặng, kết quả cần đạt, drawer tạo ticket, đóng hồ sơ).
- employee.html  Cổng nghỉ việc cho người nghỉ, có trợ lý nghỉ việc.
- handover.html  Màn nhận bàn giao cho người nhận, có trợ lý bàn giao.
- tracker.html   Tiến độ chung theo vai trò (HR, người nghỉ, người nhận, quản lý, IT, Hành chính, Kế toán, C&B).

Ghi chú
- Dữ liệu mẫu, không có backend. Đồng hồ demo: HR 17/11/2026 16:40, tiến độ chung 18/11/2026 10:00.
- Trạng thái thời gian (Đúng hạn, Sắp đến hạn, Quá hạn, Xong trễ) do code tính.
  Ngưỡng "Sắp đến hạn" là giá trị đề xuất, chờ chốt.
- Chưa áp dụng 7 quyết định thiết kế offboarding (ticket đề xuất nghỉ, bản cứng có chữ ký,
  bảo mật nội dung bàn giao, payroll API, bằng chứng hai bên, ...) vì còn 8 câu hỏi chờ chốt.
- Các tệp phải nằm cùng một thư mục.
