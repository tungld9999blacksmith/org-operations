# Dynamic ticket flow · UI prototype v3.5

Theo đặc tả `dynamic-ticket-config-v3.5-spec.md`. Mở `index.html` (hoặc `00-ticket-types.html`).

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | Danh sách loại ticket |
| `01-versions.html` | Danh sách version: Nháp, Đang chạy, Cũ, Lưu trữ. Chỉ bản Nháp sửa được |
| `02-source.html` | Bước 1: Nguồn tạo ticket (Nhân viên tự tạo, tạo hộ, API, Webhook), ràng buộc tạo, thử tạo |
| `03-actors.html` | Bước 2: Actor; Rule Actor Lambda (cây biểu thức, chạy thử) hoặc Method C#; kiểu trả về; Action API theo chủ sở hữu |
| `04-form.html` | Bước 3: Thông tin cơ bản, Read API, Form chung kéo thả, drawer cấu hình field, JSON |
| `05-notify.html` | Bước 4: Mẫu thông báo (nội dung, tham số, người gửi, kênh); Kênh, Hook, Subscription, Sensor sửa bằng drawer, có chọn người nhận |
| `06-flow.html` | Bước 5: chọn một kiểu đồ thị khi vào lần đầu; cột thuộc tính 4 tab (Tổng quan, Form làm việc, Rẽ nhánh, Thông báo) |
| `07-simulate.html` | Bước 6: Mô phỏng: form làm việc, nút hành động, step-counter, context (có tham chiếu tệp), kho riêng của actor, thông báo đã gửi |
| `08-review-publish.html` | Bước 7: Tổng kết, kiểm tra C1–C26, phát hành |
| `09-connectors.html` | Quản lý Input API, Action API (có chủ sở hữu: System, role, người), MCP, token gọi vào |
