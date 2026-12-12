# Dynamic ticket flow · UI prototype

Prototype HTML màn hình cấu hình một loại ticket động. Ví dụ: **Nghỉ phép năm**.

Mở `00-ticket-types.html` bằng trình duyệt, bấm tên "Nghỉ phép năm" để đi qua 6 bước.

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | List of ticket types, 3 ways to create a new one |
| `01-general-trigger.html` | General information, Trigger (creation source, channel, eligibility conditions) |
| `02-actors.html` | Participants and rules when no approver can be found |
| `03-time-resources.html` | Time, resources (leave balance quota), locations |
| `04-form-builder.html` | Form builder: fields, required conditions, sensitivity level, view permission per step |
| `05-workflow.html` | Approval flow, step properties, what AI may do, effects after approval |
| `06-simulate-publish.html` | Simulates the approver chain, checks before publishing, versions |
| `assets/hrm-ticket-config.css` | Tokens and components following the HRM `CLAUDE.md` (Fluent 2, violet, sapphire) |
| `assets/app.js` | Small interactions: light/dark switch, segmented buttons, simulation, field selection |

## Ghi chú thiết kế

- Token lấy theo giá trị trong `CLAUDE.md` của HRM và Fluent 2 bản web. Khi đối chiếu xong, thay khối `:root` trong `hrm-ticket-config.css` bằng `@import` tới `fluent2-tokens.css` và `hrm-tokens.css`.
- Icon là SVG nét đơn giản thay tạm cho Fluent System Icons.
- Sidebar thêm mục "Cấu hình loại ticket" trong nhóm "Quản trị", ngoài 6 module chuẩn.
