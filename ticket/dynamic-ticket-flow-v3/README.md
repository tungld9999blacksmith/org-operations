# Dynamic ticket flow · UI prototype v3

Theo đặc tả `dynamic-ticket-config-v3-spec.md`. Mở `00-ticket-types.html`.

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | Danh sách loại ticket |
| `01-versions.html` | Danh sách version: Nháp, Đang chạy, Cũ, Lưu trữ. Chỉ bản Nháp sửa được |
| `02-basic-form.html` | Bước 1: Thông tin cơ bản và Form chung (box, biến {{role.Name}}, trường tính toán, ràng buộc) |
| `03-actors.html` | Bước 2: Actor User, Agent, Rule, System; drawer cấu hình; nguồn dữ liệu vào; API token |
| `04-notify.html` | Bước 3: Kênh, hook, subscription, sensor |
| `05-flow.html` | Bước 4: Chọn Task Flow hoặc Actor Graph; kéo actor vào canvas; bấm node để cấu hình |
| `06-simulate.html` | Bước 5: Mô phỏng: stepper theo thứ tự topo, đồ thị, form chung theo quyền, context JSON, giả lập API |
| `07-review-publish.html` | Bước 6: Tổng kết, kiểm tra C1–C10, phát hành |
| `08-connectors.html` | Quản lý Input API, Action API, MCP, token gọi vào |
