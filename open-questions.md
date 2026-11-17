# Câu hỏi mở và giả định

> Draft 0.1 · 17/11/2026

[← Về README](README.md)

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

## Giả định đang dùng

1. Nền tảng ticket (luồng duyệt, SLA, audit log) có trước hoặc cùng lúc với P1.
2. Onboarding và Offboarding dùng chung một engine Hồ sơ – Mẫu – Đầu việc.
3. Không có assistant chat; AI nằm trong form và màn hình nghiệp vụ.
4. Tính lương, trợ cấp, nộp BHXH nằm ngoài hệ thống; ở đây chỉ gom đầu vào và theo dõi hạn.
5. Tài liệu viết tiếng Việt; tên file tiếng Anh.
