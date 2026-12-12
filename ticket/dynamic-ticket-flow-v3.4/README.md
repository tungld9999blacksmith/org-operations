# Dynamic ticket flow · UI prototype v3.4

Theo đặc tả `dynamic-ticket-config-v3.4-spec.md`. Mở `index.html` (hoặc `00-ticket-types.html`).

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | Danh sách loại ticket |
| `01-versions.html` | Danh sách version: Nháp, Đang chạy, Cũ, Lưu trữ. Chỉ bản Nháp sửa được |
| `02-source.html` | Bước 1: Nguồn tạo ticket (Nhân viên tự tạo, tạo hộ, API, Webhook), ràng buộc tạo, thử tạo |
| `03-actors.html` | Bước 2: Actor; Rule Actor Lambda (cây biểu thức, chạy thử) hoặc Method C#; kiểu trả về; Action API theo chủ sở hữu |
| `04-form.html` | Bước 3: Thông tin cơ bản, Read API, Form chung kéo thả, drawer cấu hình field, JSON |
| `05-notify.html` | Bước 4: Mẫu thông báo (người gửi, kênh, người nhận, tham số, đính kèm, xem trước); kênh; hook, subscription, sensor chọn mẫu |
| `06-flow.html` | Bước 5: cột thuộc tính 3 tab (Tổng quan, Form làm việc với drawer dựng form, Rẽ nhánh bằng giao diện hoặc Code C#); alias node; cạnh có tên; điều kiện tiếp tục |
| `07-simulate.html` | Bước 6: Mô phỏng: form làm việc, nút hành động, step-counter, context (có tham chiếu tệp), kho riêng của actor, thông báo đã gửi |
| `08-review-publish.html` | Bước 7: Tổng kết, kiểm tra C1–C25, phát hành |
| `09-connectors.html` | Quản lý Input API, Action API (có chủ sở hữu: System, role, người), MCP, token gọi vào |
