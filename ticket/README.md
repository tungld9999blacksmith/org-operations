# M3 — Xử lý ticket: nối với cụm nghiệp vụ quản lý HR

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md)

Tài liệu này **không** viết lại spec ticket. Nguồn gốc: [02-spec-v2.md](../../Ai-Ticket-Agent/02-spec-v2.md) (bản chốt) và [01-brainstorm-v1.md](../../Ai-Ticket-Agent/01-brainstorm-v1.md).

## 1. Tóm tắt spec ticket v2.0

| Item | Content |
|---|---|
| Phạm vi | 3 use case: ticket nghỉ · OT và chấm công · yêu cầu tuyển dụng |
| Use case | UC-01…UC-07 |
| User story | US-01…US-14 |
| Business rule | BR-01…BR-08 |
| Nền tảng chung | Luồng duyệt cấu hình được · hộp duyệt chung · nhắc 24 giờ, chuyển cấp trên 48 giờ · uỷ quyền · audit log |
| Nguyên tắc AI | AI-1…AI-5: AI soạn nháp, không gửi, không duyệt; số do code tính; chạy với quyền người dùng; có nhãn và log; che dữ liệu nhạy cảm |

## 2. Phần Onboarding và Offboarding dùng lại

| Thành phần của nền tảng ticket | Dùng cho |
|---|---|
| Luồng duyệt cấu hình được | Duyệt đơn nghỉ việc (UC-OFB-01) |
| Hộp việc chung, phân công theo bộ phận | Ticket thực hiện của back-office |
| Nhắc 24 giờ, leo thang 48 giờ | Mọi đầu việc onboarding, offboarding (BR-ONB-07) |
| Delegation | Manager absent during onboarding |
| Audit log | Mọi thao tác trên hồ sơ |
| Nguyên tắc AI-1…AI-5 | Toàn cụm |

## 3. Cần bổ sung vào nền tảng ticket

Spec v2.0 chỉ có **ticket phê duyệt** (xin – duyệt). Onboarding/Offboarding cần thêm **ticket thực hiện** (giao – làm – xác nhận), tương ứng UC-34 "Nhận và hoàn thành việc sau duyệt" trong brainstorm v1 mục 13.3.

| # | Addition | Description |
|---|---|---|
| T-01 | Loại "ticket thực hiện" | Không có bước duyệt. Trạng thái: Mới → Đã nhận → Đang làm → Hoàn thành / Trả về. Giao cho **hàng đợi bộ phận**, một người nhận |
| T-02 | Ticket con thuộc một hồ sơ | Ticket gắn với hồ sơ onboarding/offboarding; hồ sơ huỷ thì ticket con đóng theo |
| T-03 | Hạn theo mốc | Hạn tính từ D0 hoặc LWD; mốc đổi thì hạn đổi |
| T-04 | Trường kết quả bắt buộc | Ví dụ mã tài sản, tên tài khoản, số thẻ; ghi vào Sổ cấp phát |
| T-05 | Thực hiện theo giờ hẹn | Ticket khoá tài khoản chỉ thực hiện vào thời điểm chỉ định |
| T-06 | Ticket phê duyệt mới | Đơn nghỉ việc; (về sau) đánh giá kết thúc thử việc, báo ứng viên không nhận việc — đã có trong brainstorm v1 mục 10.1, 10.2 |

Danh mục ticket thực hiện: xem [Danh mục đầu việc onboarding](../onboarding/02-checklist-catalog.md) (các dòng có "Ticket") và [Checklist offboarding](../offboarding/01-requirements.md#8-checklist-mẫu).

## 4. Điểm lệch cần chốt

| # | Điểm lệch | Giữa | Đề xuất |
|---|---|---|---|
| L-01 | Tạo ticket bằng câu nói (US-04, luồng 4.3) | Spec v2.0 (11/11) ↔ Họp 15/11: "tạo ticket qua chat chuyển sang làm bằng form" | Bỏ nhập bằng câu nói; giữ AI gợi ý **trong form** (gợi ý loại nghỉ, điền từ giấy tờ đính kèm). Cần anh Tùng xác nhận (Q-10) |
| L-02 | Tên trạng thái | CLAUDE.md có 6 trạng thái ticket; ticket thực hiện cần "Đã nhận", "Hoàn thành", "Trả về" | Bổ sung bảng trạng thái trước khi dựng UI |
| L-03 | Phạm vi "3 use case đã chốt" | Spec v2.0 ↔ cụm này thêm đơn nghỉ việc và ticket thực hiện | Ghi nhận là mở rộng phạm vi ở phiên bản sau của spec ticket |

## 5. Kênh Microsoft Teams

[teams-channel.md](teams-channel.md): tạo ticket, duyệt, đồng ý OT, xác nhận ticket HR tạo thay và nhận việc back-office ngay trên Teams. Gồm UC-TEAMS-01…07, US-TEAMS-01…16, BR-TEAMS-01…11. Teams là kênh form và thông báo, không phải chat AI; cần chốt Q-21.

## 6. Prototype

[prototype/ticket-management.html](prototype/ticket-management.html): mở trực tiếp bằng trình duyệt, không cần cài đặt. Dựng theo bộ design `design/ui-ux` (Fluent 2, violet và sapphire).

| Màn hình | Vai trò xem | Bám theo |
|---|---|---|
| Ticket của tôi | Mọi vai trò | Số dư phép, OT tháng/năm; lọc trạng thái; drawer chi tiết, huỷ ticket |
| Create ticket | Every role (recruitment: Manager only) | UC-01…04, US-01…03, 06, 09, 11…13; BR-01…05, 07, 08; AI suggestions in the form (L-01) |
| Hộp duyệt | Quản lý | UC-05, US-05, 10; duyệt hàng loạt, AI gắn cờ, từ chối bắt buộc lý do |
| Department task | IT | T-01…T-05: Accept → Start → Complete (result required) / Return |
| Chốt kỳ công | C&B | UC-07, BR-09, BR-10 |

Change the role with the "View as role" box in the header; the moon button switches light/dark mode. Data is sample data and is not saved when the page reloads.
