# Non-functional requirements — Cụm nghiệp vụ quản lý HR

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md)

Các ngưỡng số là **đề xuất**, cần đội kỹ thuật và HR chốt.

## Bảo mật và phân quyền

| ID | Requirement |
|---|---|
| NFR-SEC-01 | Ảnh giấy tờ và dữ liệu cá nhân được mã hoá khi lưu và khi truyền |
| NFR-SEC-02 | Phân quyền theo vai trò và theo phạm vi dữ liệu (Own / Team / Dept / All / Step) như spec ticket. Admin hệ thống không xem nội dung giấy tờ |
| NFR-SEC-03 | Mỗi lần xem ảnh giấy tờ đều ghi log (ai, lúc nào, giấy tờ nào) |
| NFR-SEC-04 | Cổng nhân viên mới dùng tài khoản tạm, chỉ thấy hồ sơ của chính mình, hết hạn sau khi có tài khoản chính thức hoặc khi hồ sơ huỷ |
| NFR-SEC-05 | Link trong thư onboarding không chứa dữ liệu cá nhân; phải đăng nhập mới xem được |

## Dữ liệu cá nhân

| ID | Requirement |
|---|---|
| NFR-PDP-01 | Lưu bản ghi đồng ý: nội dung đã đồng ý, phiên bản, thời điểm. Cho phép rút lại đồng ý và ghi nhận hệ quả |
| NFR-PDP-02 | Có thời hạn lưu trữ cho từng loại dữ liệu; hết hạn thì xoá hoặc ẩn danh. Áp dụng riêng cho ứng viên không nhận việc và nhân viên đã nghỉ |
| NFR-PDP-03 | Nhân viên xem được dữ liệu của mình và yêu cầu chỉnh sửa |
| NFR-PDP-04 | Dữ liệu nhạy cảm (sức khoẻ, lý lịch, số định danh) được gắn nhãn và có quyền truy cập riêng |
| NFR-PDP-05 | Xác định nơi lưu và nơi xử lý dữ liệu (trong nước / nước ngoài) cho dịch vụ OCR và AI trước khi triển khai (Q-15) |

## AI

| ID | Requirement |
|---|---|
| NFR-AI-01 | Mọi kết quả AI ghi log: model, phiên bản, thời điểm, người dùng, đầu vào đã che, đầu ra |
| NFR-AI-02 | Dữ liệu nhạy cảm được che trước khi gửi AI. Không che được thì không gửi |
| NFR-AI-03 | OCR trả độ tin cậy cho từng trường. Ngưỡng cấu hình theo nhóm trường, không sửa code |
| NFR-AI-04 | Đo độ chính xác OCR theo loại giấy tờ trên bộ mẫu thật trước khi bật tự điền; theo dõi tỷ lệ HR sửa sau khi vận hành |
| NFR-AI-05 | Dịch vụ AI lỗi hoặc chậm thì người dùng vẫn làm được việc bằng nhập tay |
| NFR-AI-06 | AI không có quyền riêng; chạy với quyền của người đang dùng |

## Hiệu năng và sẵn sàng

| ID | Requirement |
|---|---|
| NFR-PERF-01 | OCR một giấy tờ trả kết quả trong ≤ 15 giây; quá thời gian thì xử lý nền và báo khi xong |
| NFR-PERF-02 | Màn hình danh sách, bảng theo dõi tải trong ≤ 2 giây với 500 hồ sơ đang mở |
| NFR-PERF-03 | Tạo hồ sơ và phát ticket từ mẫu trong ≤ 5 giây |
| NFR-AVAIL-01 | Sẵn sàng ≥ 99,5% trong giờ làm việc |
| NFR-AVAIL-02 | Nhắc hạn và lịch thu hồi quyền không bị bỏ sót khi hệ thống khởi động lại |

## Audit và truy vết

| ID | Requirement |
|---|---|
| NFR-AUD-01 | Audit log không sửa, không xoá được; lưu tối thiểu theo thời hạn HR / Pháp chế quy định |
| NFR-AUD-02 | Từ một hồ sơ truy được: checklist, ticket con, giấy tờ, Sổ cấp phát, thư đã gửi, kết quả AI |
| NFR-AUD-03 | Thanh tra đọc được log và hồ sơ ở chế độ chỉ đọc theo vụ được giao |

## Khả dụng và giao diện

| ID | Requirement |
|---|---|
| NFR-UX-01 | Tuân thủ rule thiết kế VSF HRM tại [CLAUDE.md](../../CLAUDE.md) |
| NFR-UX-02 | Cổng nhân viên mới dùng tốt trên điện thoại (chụp và tải giấy tờ) |
| NFR-UX-03 | Giao diện tiếng Việt; ngày `dd/mm/yyyy`, giờ 24h |
| NFR-UX-04 | Trạng thái không chỉ thể hiện bằng màu; luôn có chữ |

## Tích hợp

| ID | Requirement |
|---|---|
| NFR-INT-01 | V1 nhận dữ liệu offer và xuất đầu vào quyết toán bằng file; thiết kế sẵn điểm nối API cho giai đoạn sau |
| NFR-INT-02 | Email và thông báo trong ứng dụng dùng chung dịch vụ với nền tảng ticket |
| NFR-INT-03 | Mẫu thư, mẫu văn bản, mẫu checklist cấu hình được, có phiên bản và ngày hiệu lực |
