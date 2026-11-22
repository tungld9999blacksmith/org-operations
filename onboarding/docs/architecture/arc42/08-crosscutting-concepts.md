# 8. Cross-cutting Concepts

## 8.1 Authentication

Nhân viên đăng nhập SSO công ty (OIDC). Người mới dùng tài khoản tạm gắn một hồ sơ, hết hạn khi có tài khoản chính thức hoặc hồ sơ huỷ (NFR-SEC-04). API nhận Bearer token.

## 8.2 Authorization

Vai trò (`ONB_HR`, `ONB_HR_ADMIN`, `NEW_HIRE`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD`) kết hợp phạm vi dữ liệu Own / Team / Dept / All / Assigned, kiểm ở backend cho mọi operation (`x-roles`, `x-scope` trong OpenAPI). Hồ sơ ngoài phạm vi trả `404`. AI chạy với quyền người dùng (NFR-AI-06).

## 8.3 Validation

Hai tầng: định dạng ở HTTP API (`400`), quy tắc nghiệp vụ ở component (`409` xung đột trạng thái, `422` vi phạm quy tắc có danh sách lỗi).

## 8.4 Error Handling

| Situation | Handling |
| --------- | -------- |
| Unauthenticated | 401 |
| Forbidden | 403 |
| Invalid input | 400 |
| Not found / ngoài phạm vi | 404 |
| Conflict | 409 |
| Business rule violation | 422 với `errors[]` |
| Unexpected | 500 with trace ID |

## 8.5 Logging vs Audit

Log kỹ thuật (không chứa dữ liệu cá nhân) phục vụ vận hành. Audit log nghiệp vụ chỉ thêm: ai, vai trò, hành động, đối tượng, trước/sau (đã che), thời điểm; phục vụ Thanh tra (NFR-AUD-01, BR-COM-03).

## 8.6 Database Transactions

Phát hành process (hồ sơ + ticket + trạng thái), hoàn thành ticket cấp phát (ticket + Sổ cấp phát), đổi D0 (mọi `dueAt`) mỗi việc là một transaction. Thông báo gửi sau commit qua outbox.

## 8.7 Soft Delete

Không xoá cứng process, hồ sơ, ticket, giấy tờ; dùng trạng thái (`CANCELLED`) và `deleted_at` cho dữ liệu nháp. Xoá theo thời hạn lưu là job riêng (NFR-PDP-02).

## 8.8 Lịch làm việc và trạng thái thời gian

Một lịch làm việc (ngày nghỉ, giờ làm) cấu hình theo công ty. `dueAt` tính khi lập chặng và khi đổi D0; `timeStatus` tính khi đọc: `OVERDUE` nếu chưa xong và quá `dueAt`; `DUE_SOON` theo ngưỡng cấu hình; `DONE_ON_TIME` / `DONE_LATE` theo `completedAt`. Cuộn lên: chặng quá hạn nếu có kết quả quá hạn; process đếm số chặng quá hạn (BR-ONB-20).

## 8.9 Time / Timezone

Lưu UTC; nghiệp vụ theo `Asia/Ho_Chi_Minh`; giờ chặng là giờ địa phương của địa điểm. Hiển thị `dd/mm/yyyy`, 24h.

## 8.10 Security

Tệp mã hoá khi lưu, TLS khi truyền; URL tải ký ngắn hạn; log mỗi lượt xem ảnh giấy tờ; link trong thư không chứa dữ liệu cá nhân.

## 8.11 File Handling

Nhận PDF, JPG, PNG ≤ 10 MB; quét virus trước khi lưu; đặt tên theo mã nội bộ; ảnh giấy tờ không gửi ra ngoài trừ OCR qua gateway.

## 8.12 Data Integrity

Một hồ sơ mở cho mỗi người (ràng buộc duy nhất); optimistic concurrency (`version`) trên process, chặng, kết quả; lưu giá trị OCR gốc và cuối (BR-DOC-11).

## 8.13 AI

Mọi gọi AI qua AI Gateway: che dữ liệu, ghi log model/phiên bản/đầu vào đã che/đầu ra; lưu gợi ý với trạng thái `PENDING → APPLIED | DISMISSED`; chỉ `applyAiSuggestion` mới ghi dữ liệu nghiệp vụ (BR-COM-02).
