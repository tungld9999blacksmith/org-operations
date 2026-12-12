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

Một use case là một transaction (ADR-029). Phát hành process (hồ sơ + ticket + trạng thái), hoàn thành ticket cấp phát (ticket + Sổ cấp phát), đổi D0 (mọi `dueAt`) là các ví dụ; trường hợp xuyên module chạy trong cùng transaction. Thông báo và tệp gửi qua outbox ghi cùng transaction (ADR-026).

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

## 8.14 Outbox

Việc phụ gắn với một thay đổi nghiệp vụ (email, thông báo, tệp, đồng bộ sang hệ thống khác) đi qua `shared_outbox_message` ghi cùng transaction với dữ liệu (ADR-026). Dispatcher là `BackgroundService` claim bằng `SKIP LOCKED` kèm lease; handler idempotent (at-least-once); event `DEAD` giữ để điều tra và có thao tác requeue. Payload chỉ chứa id và dữ liệu tối thiểu; `last_error_type` chỉ lưu tên lớp lỗi, không lưu message. Tham khảo thiết kế dự án P-146 ([ev-care-p146](../technology-reference/ev-care-p146.md)).

## 8.15 Background jobs

Mọi job là `BackgroundService` trong `hrm-api` (ADR-027). Thân job chỉ gửi command qua `ISender`. Mỗi lần chạy có khoá Redis; job idempotent nhờ khoá nghiệp vụ. Lịch bên dưới là **đề xuất**, cấu hình được; giá trị lấy từ các spec và business rule.

| Job | Lịch (đề xuất) | Module sở hữu | Khoá idempotent | Nguồn |
|---|---|---|---|---|
| Nhắc việc quá hạn 24 giờ, leo thang trưởng bộ phận sau 48 giờ | Mỗi 15 phút | Onboarding | `(item, mốc)` trong `shared_reminder_log` | BR-ONB-07, AC-UC-ONB-10 |
| Cảnh báo HR khi còn dưới 2 ngày làm việc trước D0 | Mỗi 15 phút | Onboarding | `(item, HR_D1)` | BR-ONB-07 |
| Leo thang ticket quá hạn chấp nhận | Mỗi 15 phút | TicketManagement | `(ticket, mốc)` | BR-ONB-17, BR-OFB-20 |
| Cảnh báo tài khoản còn mở sau giờ khoá (LWD) | Mỗi 5 phút | Offboarding | `(revocation, mốc)` | BR-OFB-06, AC-UC-OFB-05 |
| Chuyển hồ sơ sang `AWAITING_SETTLEMENT` sau LWD | Hằng ngày | Offboarding | `(case)` | ENT-OFB-001 mục 8 |
| Cảnh báo hạn thanh toán còn 3 ngày làm việc | Hằng ngày | Offboarding | `(case, mốc)` | BR-OFB-10, AC-UC-OFB-14 |
| Leo thang clearance `NO_RESPONSE` (24 giờ, 48 giờ) | Mỗi 15 phút | Offboarding | `(clearance, mốc)` | BR-OFB-08, AC-UC-OFB-14 |
| `OutboxDispatcher` | Quét mỗi 10 giây và khi có tín hiệu sau commit | Platform | `SKIP LOCKED`, `dedup_key` | ADR-026 |
| Dọn outbox `SUCCEEDED` quá hạn lưu | Hằng ngày 03:30 | Platform | — | ADR-026 |
| Xoá dữ liệu ứng viên không nhận việc khi hết hạn lưu | Hằng ngày | Onboarding | theo bản ghi | NFR-PDP-02, BR-DOC-12 |
| OCR nền cho ảnh giấy tờ | Theo sự kiện (outbox) | Onboarding | `ctx.event_id` | US-ONB-06, NFR-AI-05 |

Không phải job định kỳ: xuất file quyết toán cho Payroll chạy khi C&B chốt (`sendSettlementInput`), không theo lịch (NFR-INT-01).
