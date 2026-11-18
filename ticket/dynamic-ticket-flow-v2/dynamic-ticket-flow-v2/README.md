# Dynamic ticket flow · UI prototype v2 (đồ thị)

Bản 2 theo tài liệu `dynamic-ticket-graph-config.md`: luồng duyệt dạng đồ thị có hướng, node AI-Agent, Gate, tag pub/sub, sensor, version.

Mở `00-ticket-types.html`, bấm "Nghỉ phép năm".

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | Danh sách loại ticket kèm version đang dùng và bản nháp |
| `01-general-time.html` | Thông tin, Trigger, thời gian ticket, lịch, múi giờ, tài nguyên |
| `02-form.html` | Form builder (giữ từ bản 1) |
| `03-graph.html` | Canvas đồ thị: bấm node Manager, Agent, Gate, Trưởng BP để xem thuộc tính. Cạnh trả về nét đứt |
| `04-tags-sensors.html` | Topic, subscription ACT/INFORM, sensor |
| `05-simulate.html` | Chạy token từng bước, chọn quyết định, xem tag và người nhận, revision tăng khi bị trả về |
| `06-versions-publish.html` | Version config (semver), chính sách ticket đang chạy, 10 quy tắc kiểm tra, revision của ticket thật |

Token và quy ước: `assets/hrm-ticket-config.css` theo `CLAUDE.md` của HRM.
