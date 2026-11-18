# Dynamic ticket flow · UI prototype

Prototype HTML màn hình cấu hình một loại ticket động. Ví dụ: **Nghỉ phép năm**.

Mở `00-ticket-types.html` bằng trình duyệt, bấm tên "Nghỉ phép năm" để đi qua 6 bước.

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | Danh sách loại ticket, 3 cách tạo mới |
| `01-general-trigger.html` | Thông tin chung, Trigger (nguồn tạo, kênh, điều kiện đủ tư cách) |
| `02-actors.html` | Người tham gia và quy tắc khi không tìm được người duyệt |
| `03-time-resources.html` | Thời gian, Tài nguyên (hạn mức số dư phép), Nơi xảy ra |
| `04-form-builder.html` | Form builder: trường, điều kiện bắt buộc, mức nhạy cảm, quyền xem theo bước |
| `05-workflow.html` | Luồng duyệt, thuộc tính bước, phần AI được làm, tác động sau duyệt |
| `06-simulate-publish.html` | Mô phỏng chuỗi người duyệt, kiểm tra trước khi xuất bản, phiên bản |
| `assets/hrm-ticket-config.css` | Token và component theo `CLAUDE.md` của HRM (Fluent 2, violet, sapphire) |
| `assets/app.js` | Tương tác nhỏ: đổi sáng/tối, nút phân đoạn, mô phỏng, chọn trường |

## Ghi chú thiết kế

- Token lấy theo giá trị trong `CLAUDE.md` của HRM và Fluent 2 bản web. Khi đối chiếu xong, thay khối `:root` trong `hrm-ticket-config.css` bằng `@import` tới `fluent2-tokens.css` và `hrm-tokens.css`.
- Icon là SVG nét đơn giản thay tạm cho Fluent System Icons.
- Sidebar thêm mục "Cấu hình loại ticket" trong nhóm "Quản trị", ngoài 6 module chuẩn.
