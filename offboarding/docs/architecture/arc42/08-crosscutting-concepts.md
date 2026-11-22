# 8. Cross-cutting Concepts

Các khái niệm dùng chung (xác thực, validate, xử lý lỗi, log và audit, transaction, xoá mềm, múi giờ, bảo mật, tệp, AI) giống Onboarding — xem [Onboarding mục 8](../../../../onboarding/docs/architecture/arc42/08-crosscutting-concepts.md). Dưới đây chỉ ghi điểm riêng.

## 8.1 Authentication

Người nghỉ dùng SSO tới hết ngày LWD. Sau LWD tài khoản công ty bị khoá; truy cập cổng để nhận giấy tờ, quyết toán dùng tài khoản tạm qua email cá nhân — OPEN (NFR-SEC-06).

## 8.2 Authorization

Vai trò + phạm vi như Onboarding; thêm Privacy Filter cho dữ liệu nhạy cảm: công nợ, quyết toán (chỉ C&B, HR, người nghỉ sau khi chốt), exit interview (chỉ HR, chỉ tổng hợp), kênh nội bộ.

## 8.3 Validation

Thời hạn báo trước kiểm ở backend; ngày mong muốn sớm hơn cần `agreedEarlier` và bằng chứng thoả thuận.

## 8.4 Error Handling

| Situation | Handling |
| --------- | -------- |
| Unauthenticated | 401 |
| Forbidden | 403 |
| Invalid input | 400 |
| Not found / ngoài phạm vi | 404 |
| Conflict | 409 |
| Business rule violation | 422 với mã BR |
| Unexpected | 500 with trace ID |

## 8.5 Logging vs Audit

Audit ghi mọi xác nhận bàn giao, thu hồi, clearance, gửi quyết toán, phát hành giấy tờ. Log kỹ thuật không chứa số tiền, lý do nghỉ, câu trả lời exit interview.

## 8.6 Database Transactions

Đổi LWD: hạn, giờ khoá, hạn thanh toán trong một transaction. Trả tài sản: hạng mục thu hồi + Sổ cấp phát. Rút đơn: đơn + hồ sơ + ticket thu hồi.

## 8.7 Soft Delete

Không xoá cứng; hồ sơ rút đơn là `CANCELLED`.

## 8.8 LWD và lịch làm việc

LWD là mốc của mọi hạn: `dueAt = LWD ± n ngày làm việc` (giờ theo chặng, mặc định 17:30); khoá tài khoản cuối ngày LWD (23:59, cấu hình); hạn thanh toán LWD + 14 ngày làm việc. Trạng thái thời gian tính khi đọc như Onboarding (ADR-006, BR-OFB-17).

## 8.9 Time / Timezone

Lưu UTC; nghiệp vụ theo `Asia/Ho_Chi_Minh`.

## 8.10 Security

Bằng chứng (ảnh tài sản, bản đã ký) mã hoá khi lưu; xem có log. Nếu D-OFB-04 chốt, HRM không nhận link và mô tả chi tiết của hạng mục bàn giao dự án.

## 8.11 File Handling

Như Onboarding; thêm xuất file quyết toán (CSV/XLSX theo định dạng Payroll — OPEN).

## 8.12 Data Integrity

Một hồ sơ mở cho mỗi người nghỉ; một bản ghi trả cho mỗi hạng mục Sổ cấp phát; clearance mỗi bộ phận một bản ghi.

## 8.13 Số tiền

Lưu số nguyên VND; không làm tròn ở frontend; mỗi số trong đầu vào quyết toán có nguồn (bảng công, số phép, chứng từ).
