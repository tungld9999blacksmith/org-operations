# HRM Design System

> Phiên bản 0.1 · 17/11/2026 · Trạng thái: Draft
>
> Nền: Fluent 2 (`../../design/microsoft-design/design/microsoft/`) · Màu thương hiệu: violet và sapphire đậm
>
> Rule sử dụng: [`../../design/ui-ux/CLAUDE.md`](../../design/ui-ux/CLAUDE.md) · Quy trình dựng màn hình: [`../../design/ui-ux/skills/hrm-ui-design/SKILL.md`](../../design/ui-ux/skills/hrm-ui-design/SKILL.md)

[← Về README HRM](../README.md)

## 1. Components

| File | Dùng để làm gì |
|---|---|
| [index.html](index.html) | Showcase page: colours, type, spacing and all components, with light/dark mode. Open in a browser |
| [tokens.css](tokens.css) | **Source of truth** for tokens: colour, type, spacing, radius, border, shadow, motion, size. Includes dark mode |
| [components.css](components.css) | Component CSS, prefix `hrm-`. Load after `tokens.css` |
| [icons.svg](icons.svg) | Sprite 31 icon nét 1,5px, viewBox 20×20 |
| [tokens.json](tokens.json) | Same values as `tokens.css` in JSON form, used to generate tokens for Blazor/Angular or import into Figma. Includes a ticket status mapping table |

## 2. Cách dùng

```html
<html lang="vi" data-theme="light">            <!-- "dark" để bật chế độ tối -->
<link rel="stylesheet" href="design-system/tokens.css">
<link rel="stylesheet" href="design-system/components.css">
<body class="hrm">
  <button class="hrm-btn hrm-btn--primary">
    <svg class="hrm-icon hrm-icon--sm"><use href="design-system/icons.svg#i-check"/></svg>Gửi duyệt
  </button>
  <span class="hrm-badge hrm-badge--pending">
    <svg class="hrm-icon hrm-icon--sm"><use href="design-system/icons.svg#i-clock"/></svg>Chờ duyệt
  </span>
</body>
```

- Đặt `class="hrm"` trên `body` (hoặc vùng chứa) để nhận font, màu nền và focus.
- Không viết mã hex trong component. Luôn dùng `var(--…)` từ `tokens.css`.
- Icon dùng `<use href="icons.svg#…">` khi chạy qua web server. Khi mở file trực tiếp (`file://`), trình duyệt chặn tham chiếu sang file khác, nên phải nhúng sprite vào trang như `index.html`.

## 3. Token

### Màu

| Nhóm | Token | Sáng | Tối | Dùng cho |
|---|---|---|---|---|
| Violet | `--brand` | `#6A3FB5` | `#6A3FB5` | Primary button, selected item, current step, progress |
| | `--brand-hover` / `--brand-pressed` | `#582F9E` / `#3F1F78` | `#7B56C4` / `#582F9E` | Hover, pressed |
| | `--brand-fg` | `#6A3FB5` | `#B9A0F0` | Violet text and icons |
| | `--brand-bg2` / `--brand-stroke2` | `#F1ECFA` / `#CDBDEB` | `#2A1F40` / `#4A3570` | Background and border of selected items |
| Sapphire | `--hrm-sapphire` | `#0B3D91` | `#0B3D91` | Khối thông tin đậm |
| | `--hrm-sapphire-fg` | `#0B3D91` | `#7FA7EA` | Links, info text |
| | `--hrm-sapphire-tint` / `--hrm-sapphire-stroke` | `#E8EFFA` / `#A9C1E8` | `#14243F` / `#24457A` | AI panel, info MessageBar, In-progress badge |
| | `--hrm-focus` | `#0B3D91` | `#7FA7EA` | Focus border, focus line on inputs |
| Trung tính | `--bg1…4`, `--fg1…3`, `--fg-dis`, `--stroke1`, `--stroke2`, `--stroke-acc` | Fluent 2 | Fluent 2 | Nền, chữ, viền |
| Ngữ nghĩa | `--ok-*`, `--warn-*`, `--err-*` (fg, bg, bd) | Fluent 2 | Fluent 2 | Thành công, cảnh báo, lỗi |

Tương phản đã kiểm: chữ trắng trên violet 7,0:1, trên sapphire 10,0:1; mọi cặp chữ/nền trong bảng trên ≥ 4,5:1 ở cả hai chế độ.

### Chữ, khoảng cách, hình khối

| Nhóm | Token |
|---|---|
| Font | `--hrm-font` (Segoe UI Variable), `--hrm-mono` (Cascadia Mono) · độ đậm 400 và 600 |
| Cỡ chữ | `--hrm-caption` 12/16 · `--hrm-body` 14/20 · `--hrm-subtitle2` 16/22 · `--hrm-subtitle1` 20/28 · `--hrm-title3` 24/32 · `--hrm-title2` 28/36 |
| Khoảng cách | `--hrm-space-0-5` 2 · `-1` 4 · `-2` 8 · `-3` 12 · `-4` 16 · `-5` 20 · `-6` 24 · `-8` 32 |
| Bo góc | `--hrm-radius-sm` 4 (nút, ô nhập, badge) · `--hrm-radius-md` 8 (card, modal, drawer) |
| Border | 1px normal · 2px focus and emphasis · 3px selection indicator |
| Shadow | `--sh2` clickable card · `--sh8` popover · `--sh16` toast · `--sh28` drawer, modal · `--sh64` confirmation box |
| Motion | `--hrm-ease` · `--hrm-dur-fast` 100ms · `--hrm-dur-mid` 200ms · `--hrm-dur-slow` 300ms |
| Kích thước | control 36 (lg 40) · hàng bảng 40 · header 48 · sidebar 248 (thu gọn 64) · drawer 480 · modal 480 · icon 20/16 · nội dung tối đa 1240 |
| Breakpoint | sm 320 · md 480 · lg 640 (sidebar thu gọn) · xl 1024 · xxl 1366 · xxxl 1920 |

## 4. Component

| Component | Class | Ghi chú |
|---|---|---|
| Khung ứng dụng | `hrm-app`, `hrm-header`, `hrm-shell`, `hrm-main`, `hrm-page`, `hrm-page-head` | Header 48px, sidebar trái, nội dung cuộn riêng |
| Sidebar | `hrm-sidebar`, `__group`, `__item`, `__label`, `__count` | Mục chọn: `aria-current="page"`, vạch trái 3px violet |
| Breadcrumb | `hrm-breadcrumb` | |
| Button | `hrm-btn` + `--primary` · `--subtle` · `--danger` · `--icon` · `--lg` · `--block` | Mỗi màn hình một primary |
| Field | `hrm-field`, `__label`, `__req`, `__hint`, `__error`, `__calc` | Nhãn trên ô; `__calc` hiện số ngày/giờ tính được |
| Input | `hrm-input` (input, select, textarea), `hrm-search`, `hrm-check`, `hrm-switch` | Lỗi: `aria-invalid="true"` |
| Bố cục form | `hrm-form-grid`, `--3`, `hrm-form-actions` | |
| Bộ lọc | `hrm-seg` | `aria-pressed` |
| Tabs | `hrm-tabs` | `role="tab"`, `aria-selected` |
| Badge | `hrm-badge` + `--draft` · `--pending` · `--processing` · `--approved` · `--rejected` · `--violation` · `--overdue` · `--new` · `--in-progress` · `--done` · `--returned` | Luôn có icon và chữ |
| Tag, avatar | `hrm-tag`, `hrm-avatar` | |
| Card, KPI | `hrm-card`, `--interactive`, `--selected`, `hrm-kpi__label`, `__value`, `__unit`, `hrm-grid-auto` | |
| Progress | `hrm-progress`, `--warn` | Kèm số liệu bằng chữ |
| Bảng | `hrm-table-wrap`, `hrm-table`, `hrm-col-check`, `hrm-table__sub`, `hrm-bulkbar` | Hàng chọn: `aria-selected="true"` |
| Trạng thái rỗng | `hrm-empty` | Icon, tiêu đề, một câu, nút tạo mới |
| MessageBar | `hrm-msg` + `--info` · `--success` · `--warning` · `--error` | |
| Toast | `hrm-toasts`, `hrm-toast`, `--info`, `--error` | Góc trên phải, tự ẩn 4 giây |
| Panel AI-Agent | `hrm-ai`, `__label`, `__body`, `__meta`, `__actions`, `hrm-ai-flag` | Nhãn "Gợi ý của AI"; Áp dụng / Bỏ qua |
| Stepper duyệt | `hrm-steps`, `__dot`, `__name`, `__who`; `is-done`, `is-current`, `is-rejected` | Hiện tên người duyệt mỗi bước |
| Timeline | `hrm-timeline` | Mới nhất ở trên |
| Danh sách mô tả | `hrm-dl` | |
| Drawer | `hrm-drawer`, `__head`, `__title`, `__meta`, `__body`, `__foot`, `hrm-scrim`; mở bằng `is-open` | Trạng thái, người giữ, hạn ở cùng vị trí |
| Modal | `hrm-modal`, `__foot`, `hrm-scrim--modal` | Bắt buộc cho Từ chối và xoá |
| Tooltip | `hrm-tip`, `__box` | |
| Lịch chấm công | `hrm-cal`, `__h`, `__d`, `--weekend` · `--missing` · `--explained` · `--violation`, `hrm-legend` | Luôn có chú giải |
| Loading | `hrm-spinner`, `hrm-skeleton` | |

## 5. Quan hệ với tài liệu khác

- **Rule** (khi nào dùng màu nào, mỗi màn hình mấy nút primary…) nằm ở `design/ui-ux/CLAUDE.md`. Design system này là phần hiện thực hoá bằng code của rule đó.
- `design/ui-ux/skills/hrm-ui-design/reference/hrm-tokens.css` chỉ chứa phần ghi đè màu lên Fluent 2. `tokens.css` ở đây là bản đầy đủ và là nguồn chính khi code. Đổi token thì sửa cả hai cùng lúc, kèm `tokens.json`.
- Prototype [ticket-management.html](../ticket/prototype/ticket-management.html) dựng trước khi có design system nên còn dùng class riêng. Khi làm tiếp, chuyển sang class `hrm-`.

## 6. Việc còn mở

| # | Việc | Ghi chú |
|---|---|---|
| DS-01 | Chốt màu 4 trạng thái của ticket thực hiện (Mới, Đang làm, Hoàn thành, Trả về) | Đang dùng lại màu trạng thái ticket duyệt (L-02) |
| DS-02 | Thay `icons.svg` bằng Fluent System Icons chính thức | Bộ hiện tại vẽ lại theo phong cách nét regular |
| DS-03 | Date picker riêng hiển thị `dd/mm/yyyy` | Ô `type="date"` theo ngôn ngữ trình duyệt |
| DS-04 | Đóng gói theo stack đã chọn (Blazor component hoặc Angular library) | Chờ chốt stack |
| DS-05 | Đối chiếu mã violet và sapphire với brand guideline của công ty | Mã hiện tại là đề xuất |
