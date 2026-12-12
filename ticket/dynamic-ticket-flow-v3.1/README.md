# Dynamic ticket flow · UI prototype v3.1

Theo đặc tả `dynamic-ticket-config-v3.1-spec.md`. Mở `index.html` (hoặc `00-ticket-types.html`).

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | Danh sách loại ticket |
| `01-versions.html` | Danh sách version: Nháp, Đang chạy, Cũ, Lưu trữ. Chỉ bản Nháp sửa được |
| `02-source.html` | Bước 1: Nguồn tạo ticket (Nhân viên tự tạo, tạo hộ, API, Webhook), ràng buộc tạo, thử tạo |
| `03-actors.html` | Bước 2: Actor User (theo role hoặc người cụ thể), Agent, Rule, System mặc định; Action API theo chủ sở hữu; API token |
| `04-form.html` | Bước 3: Thông tin cơ bản, Read API, Form chung kéo thả, drawer cấu hình field, JSON |
| `05-notify.html` | Bước 4: Kênh, hook, subscription, sensor |
| `06-flow.html` | Bước 5: Task Flow hoặc Actor Graph; kéo actor vào canvas; bấm node để cấu hình |
| `07-simulate.html` | Bước 6: Mô phỏng: chọn nguồn tạo, stepper, đồ thị, form theo quyền, context JSON |
| `08-review-publish.html` | Bước 7: Tổng kết, kiểm tra C1–C14, phát hành |
| `09-connectors.html` | Quản lý Input API, Action API (có chủ sở hữu: System, role, người), MCP, token gọi vào |
