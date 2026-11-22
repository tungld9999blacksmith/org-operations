# 10. Quality Requirements

Mapped to [QG-1 … QG-5](01-introduction-and-goals.md) and the measurable [NFR baseline](../../requirements/non-functional-requirements.md).

Structure: ID, Quality Attribute, Scenario, Environment, Expected Response, Measurement.

## QR-01 Tài khoản còn mở sau LWD

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-01   |
| **Quality Attribute** | Time correctness, security (QG-1) |
| **Scenario**          | LWD 15/12; ticket khoá email chưa xong lúc 00:00 16/12 |
| **Environment**       | Vận hành bình thường |
| **Expected Response** | Trong ≤ 5 phút HR và trưởng bộ phận IT nhận cảnh báo; hồ sơ hiện chặng khoá tài khoản "Quá hạn" |
| **Measurement**       | `TIME-OFB-002` (NFR-OFB-01) |

## QR-02 Người nghỉ không thấy dữ liệu nội bộ

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-02   |
| **Quality Attribute** | Privacy (QG-2) |
| **Scenario**          | Người nghỉ mở tiến độ chung khi Kế toán vừa ghi khoản tồn và IT nhắn ở kênh nội bộ |
| **Environment**       | Token của người nghỉ |
| **Expected Response** | Không có tin nội bộ; khoản tồn chỉ hiện khi đã chốt và chỉ của chính mình; việc IT quá hạn hiện "Đang chậm" |
| **Measurement**       | `SEC-OFB-001` |

## QR-03 Clearance im lặng không thành "không tồn"

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-03   |
| **Quality Attribute** | Correctness (QG-4) |
| **Scenario**          | Kế toán không trả lời clearance tới hạn LWD-3 |
| **Environment**       | Vận hành bình thường |
| **Expected Response** | Clearance giữ `NO_RESPONSE`, leo thang; `sendSettlementInput` trả `422 CLEARANCE_INCOMPLETE` |
| **Measurement**       | Test BR-OFB-08 |

## QR-04 Đổi LWD đồng bộ mọi lịch

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-04   |
| **Quality Attribute** | Consistency (QG-1) |
| **Scenario**          | HR đổi LWD từ 15/12 sang 20/12 |
| **Environment**       | Hồ sơ đang chạy, 13 chặng, 6 ticket |
| **Expected Response** | Trong một transaction ≤ 3 s: mọi hạn chưa xong, giờ khoá, hạn thanh toán đổi; IT được báo |
| **Measurement**       | `PERF-OFB-002` (NFR-OFB-02) |

## QR-05 Truy vết bàn giao

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-05   |
| **Quality Attribute** | Auditability (QG-3) |
| **Scenario**          | Sau 6 tháng, Thanh tra hỏi ai nhận hạng mục "Kho mã payment-api" |
| **Environment**       | Hồ sơ đã đóng |
| **Expected Response** | Audit cho thấy người gửi, người nhận, thời điểm xác nhận, xác nhận hoàn tất của quản lý |
| **Measurement**       | `AUD-OFB-001` |
