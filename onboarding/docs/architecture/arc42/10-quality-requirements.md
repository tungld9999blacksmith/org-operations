# 10. Quality Requirements

Mapped to [QG-1 … QG-5](01-introduction-and-goals.md) and the measurable [NFR baseline](../../requirements/non-functional-requirements.md).

Structure: ID, Quality Attribute, Scenario, Environment, Expected Response, Measurement.

## QR-01 Chặng quá hạn hiện đúng lúc

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-01   |
| **Quality Attribute** | Time correctness (QG-1) |
| **Scenario**          | Kết quả "Bàn giao laptop" hạn 17:00 chưa done; đồng hồ máy chủ qua 17:00 |
| **Environment**       | Vận hành bình thường |
| **Expected Response** | Trong ≤ 1 phút, API trả `timeStatus = OVERDUE` cho kết quả, chặng hiện "!", process tăng số chặng quá hạn; sau 24 giờ người giữ nhận nhắc |
| **Measurement**       | `TIME-ONB-001` với đồng hồ giả (NFR-TIME-01) |

## QR-02 Người ngoài phạm vi không xem được giấy tờ

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-02   |
| **Quality Attribute** | Security (QG-2) |
| **Scenario**          | Quản lý trực tiếp gọi API xem ảnh CCCD của người mới trong team |
| **Environment**       | Token hợp lệ của quản lý |
| **Expected Response** | `403`; lượt thử ghi log |
| **Measurement**       | `SEC-ONB-002` |

## QR-03 Truy vết tài liệu do AI soạn

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-03   |
| **Quality Attribute** | Auditability (QG-3) |
| **Scenario**          | HR nhờ AI tổng hợp mô tả ticket, sửa, bấm Tạo |
| **Environment**       | Vận hành bình thường |
| **Expected Response** | Mục Đã export có người tạo, cờ AI; log AI có model, đầu vào đã che, đầu ra; audit ghi tạo ticket |
| **Measurement**       | `AUD-ONB-002`, `AI-ONB-001` |

## QR-04 AI lỗi, HR vẫn làm việc

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-04   |
| **Quality Attribute** | AI safety, availability (QG-4) |
| **Scenario**          | Dịch vụ OCR không phản hồi khi người mới tải CCCD |
| **Environment**       | OCR lỗi |
| **Expected Response** | Tệp vẫn lưu; trả `202`, trường để trống cho nhập tay; HR Admin thấy "Chưa có kết quả OCR" |
| **Measurement**       | `AI-ONB-005` |

## QR-05 Người mới nộp hồ sơ trên điện thoại

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-05   |
| **Quality Attribute** | Usability (QG-5) |
| **Scenario**          | Người mới chụp và tải 4 giấy tờ trên điện thoại 360 px |
| **Environment**       | 4G |
| **Expected Response** | Hoàn thành không cần cuộn ngang; mỗi giấy tờ có kết quả OCR ≤ 15 giây hoặc thông báo xử lý nền |
| **Measurement**       | `A11Y-ONB-002`, `PERF-ONB-001` |
