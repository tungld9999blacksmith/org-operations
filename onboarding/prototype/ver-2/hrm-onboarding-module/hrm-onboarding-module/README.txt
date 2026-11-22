HRM · Module Onboarding (prototype)
====================================

Mở index.html bằng trình duyệt. Chọn vai trò ở góc phải; mỗi vai trò có các tab màn hình riêng.

Tệp
- index.html       Khung module: dropdown vai trò, tab màn hình theo vai trò.
- hr.html          HR: Process onboarding (danh sách, màn soạn), tổng quan, kiểm tra giấy tờ, định hướng, mẫu.
- tracker.html     Theo dõi chung nhiều bên (6 giai đoạn, kênh chung / nội bộ).
- portal.html      Cổng người mới (việc tiếp theo, việc cần làm, nộp hồ sơ, trợ lý).
- backoffice.html  Hộp ticket cho back-office và người hỗ trợ (IT, Hành chính, C&B, L&D).

Vai trò
- HR Onboarding, HR Admin, Người mới, Quản lý trực tiếp, IT, Hành chính, C&B, L&D.

Ghi chú
- Dữ liệu là mẫu, không có backend; đồng hồ demo đặt ở ngày 17/11/2026.
- Trạng thái thời gian (Đúng hạn, Sắp đến hạn, Quá hạn, Xong trễ) do code tính.
  Ngưỡng "Sắp đến hạn" đang dùng giá trị đề xuất: 1 ngày làm việc với việc có hạn,
  2 giờ với việc có giờ cụ thể (chờ chốt).
- Các tệp phải nằm cùng một thư mục để khung module nhúng được các màn.
- Có thể mở riêng từng tệp; thêm ?embed=1&role=<vai trò> để ẩn header như trong module.
