# Câu hỏi mở và giả định

> Draft 0.1 · 17/11/2026

[← Back to README](README.md)

Mức: **Chặn** = phải trả lời trước khi chốt PRD · **Cần** = trả lời trước khi thiết kế chi tiết · **Sau** = có thể để sau.

## Câu hỏi mở

| ID | Câu hỏi | Hỏi ai | Mức | Giả định tạm |
|---|---|---|---|---|
| Q-01 | Baseline hiện tại và ngưỡng mục tiêu của G1…G6 là bao nhiêu? | HR | Cần | Dùng ngưỡng đề xuất trong PRD |
| Q-02 | Dữ liệu offer lấy từ đâu (eHiring hay nhập tay)? Có tích hợp được không? | HR, IT | Chặn | V1 nhập tay hoặc import file |
| Q-03 | Các mốc hạn trong danh mục đầu việc (D-7, D-5, D-2…) có đúng thực tế không? Số ngày chuẩn bị tối thiểu là bao nhiêu? | HR, back-office | Cần | Như danh mục đề xuất |
| Q-04 | Danh mục giấy tờ bắt buộc, giấy tờ được nợ và hạn nợ? Công ty hiện giữ bản gốc loại nào? | HR, Pháp chế | Chặn | Như bảng DOC-01…12 |
| Q-05 | Kiểm tra lý lịch trên mạng (hành vi thù địch, từng bị sa thải) có đưa vào phạm vi không? Cơ sở pháp lý và cách lấy đồng ý? | Pháp chế, lãnh đạo | Chặn | **Không** đưa vào V1 |
| Q-06 | Ngưỡng tin cậy OCR là bao nhiêu? Phần dưới ngưỡng do HR Admin hay nhân viên tự điền trước? | HR, kỹ thuật | Cần | Nhân viên xem và sửa trước, HR Admin xác nhận sau |
| Q-07 | Thời hạn lưu hồ sơ ứng viên không nhận việc và nhân viên đã nghỉ? | Pháp chế | Cần | Chưa có; không xoá tự động ở V1 |
| Q-08 | Ký giấy tờ: ký giấy rồi quét, hay dùng chữ ký số? Nhà cung cấp nào? | HR, Pháp chế, IT | Cần | V1 theo dõi trạng thái và lưu bản quét |
| Q-09 | Công ty đã có hệ thống quản lý tài sản, IAM chưa? Sổ cấp phát là nguồn chính hay bản sao? | IT, Hành chính | Chặn | Sổ cấp phát là nguồn chính ở V1 |
| Q-10 | Giữ hay bỏ US-04 (AI tạo đơn nghỉ từ câu nói) sau quyết định "tạo ticket bằng form"? | Anh Tùng | Cần | Bỏ nhập bằng câu nói, giữ AI gợi ý trong form |
| Q-11 | Chuyển pháp nhân trong tập đoàn: coi là offboarding + onboarding hay luồng điều chuyển riêng? | HR tập đoàn | Sau | Ngoài V1 |
| Q-12 | Có ghi nhận "đủ điều kiện tuyển lại" khi offboarding không? Ai quyết, ai xem? | HR, Pháp chế | Sau | Không có ở V1 |
| Q-13 | Người đã nghỉ việc phản ánh lên Thanh tra qua kênh nào? | Thanh tra | Sau | Qua HR tiếp nhận thay |
| Q-14 | Pháp chế xác nhận các căn cứ pháp lý trong business-rules.md, đặc biệt Luật 91/2025/QH15 áp dụng thế nào với ảnh CCCD, giấy khám sức khoẻ, xử lý bằng AI | Pháp chế | Chặn | — |
| Q-15 | Dịch vụ OCR / mô hình AI nào, dữ liệu xử lý ở đâu? | Kỹ thuật, An toàn thông tin | Chặn | Chưa chọn |
| Q-16 | Đào tạo hội nhập và bài test chạy trên LMS nào? Liên hệ thế nào với Training Course Studio? | L&D | Cần | Ghi nhận kết quả thủ công nếu chưa tích hợp |
| Q-17 | "Bỏ phòng ban" trong biên bản họp nghĩa là gì? Có ảnh hưởng tới sơ đồ tổ chức dùng cho phân công không? | Anh Tùng | Cần | Không ảnh hưởng |
| Q-18 | Back-office gồm những bộ phận nào ở từng công ty con, và mỗi bộ phận có hàng đợi riêng không? | HR, Hành chính | Cần | IT, Hành chính, An ninh/Lễ tân, C&B, Kế toán |
| Q-19 | Bộ phận nào tính và ghi nhận bồi thường tài sản thiếu/hỏng; quy chế hiện hành? | Kế toán, HR | Sau | Hệ thống chỉ ghi nhận |
| Q-20 | Phạm vi áp dụng: một công ty hay nhiều pháp nhân, nhiều địa điểm ngay từ V1? | Lãnh đạo | Chặn | Một pháp nhân, nhiều địa điểm |
| Q-21 | Tạo ticket trên Teams bằng card form có trái quyết định họp 15/11 "không tạo ticket qua chat" không? | Anh Tùng | Chặn | Không trái: Teams là kênh form, không có chat tự do (BR-TEAMS-10) |
| Q-22 | Mọi nhân viên đều có tài khoản Microsoft 365 và giấy phép Teams không? Công nhân, nhân viên công trường thì sao? | IT, HR | Chặn | Khối văn phòng có; người không có Teams dùng HR tạo thay + OTP |
| Q-23 | IT có cho cài app HRM tự động cho toàn bộ nhân viên và cấp quyền Microsoft Graph cho app không? | IT, An toàn thông tin | Chặn | Có, qua kho app của tổ chức |
| Q-24 | Có cho duyệt hàng loạt trên Teams không, hay chỉ trên web? | Anh Tùng, quản lý | Cần | Chỉ trên web; card có nút mở Hộp duyệt |
| Q-25 | V1 cho tạo những loại ticket nào trên Teams? | Anh Tùng | Cần | Nghỉ, OT, giải trình công trên card; tuyển dụng mở tab web |
| Q-26 | Dùng app Approvals có sẵn của Microsoft hay tự làm bot HRM? | Kỹ thuật | Cần | Tự làm bot: rule và luồng duyệt nằm ở HRM |
| Q-27 | Giữ chat trợ lý trong màn soạn process (HR) và hỏi đáp trên cổng người mới không, khi họp 15/11 và BR-COM-04 đã bỏ assistant chat? | Anh Tùng | Chặn | Giữ chat trợ lý nội bộ cho HR (chỉ đề xuất, HR bấm Áp dụng); cổng người mới dùng FAQ có tìm kiếm |
| Q-28 | Lịch rảnh của người hỗ trợ lấy từ đâu (Outlook/Teams hay nhập trong HRM)? | IT, HR | Cần | V1 nhập trong HRM; người nhận vẫn có quyền từ chối |
| Q-29 | Người mới có được đánh done kết quả giao cho bên khác (xác nhận đã nhận) không? Ai được mở lại kết quả đã done? | HR | Cần | Người mới chỉ "xác nhận đã nhận", không thay bên phụ trách; chỉ HR mở lại |

## Giả định đang dùng

1. Nền tảng ticket (luồng duyệt, SLA, audit log) có trước hoặc cùng lúc với P1.
2. Onboarding và Offboarding dùng chung một engine Hồ sơ – Mẫu – Đầu việc.
3. Không có assistant chat; AI nằm trong form và màn hình nghiệp vụ.
4. Tính lương, trợ cấp, nộp BHXH nằm ngoài hệ thống; ở đây chỉ gom đầu vào và theo dõi hạn.
5. Tài liệu viết tiếng Việt; tên file tiếng Anh.
