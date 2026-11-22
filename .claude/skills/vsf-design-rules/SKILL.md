---
name: vsf-design-rules
description: Design rules for HRM UI work in the violet and sapphire Fluent 2 style. Use whenever building or reviewing HRM screens, prototypes, components, or HTML pages (tokens, color roles, ticket statuses, typography, layout, components, accessibility, Vietnamese content).
---

# HRM UI Design Rules

Apply to every HRM screen, prototype, component, or HTML page. Read `../../../CLAUDE.md` (the project rules) first. Token values live in `../../../design-system/tokens.css`; component classes live in `../../../design-system/components.css`.

## 1. Build setup

1. Load `design-system/tokens.css`, then `design-system/components.css`.
2. Put `class="hrm"` on `body` or the container. Set `<html lang="vi">`.
3. Use `var(--…)` only. No hex values, no new sizes or radii.
4. Need a value that is not in tokens: stop and ask.
5. Icons: `design-system/icons.svg#…` (served over HTTP; for `file://`, inline the sprite as `index.html` does).
6. Reuse existing `hrm-*` components before inventing new ones.

## 2. Color roles

- **Violet** `--brand` (`#6A3FB5`): primary action, selected item, current step, progress.
- **Sapphire** `--hrm-sapphire` (`#0B3D91`): information, links, In progress, AI panel, focus.
- **Neutrals and semantics** from Fluent 2 tokens (`--bg1…4`, `--fg1…3`, `--stroke1/2`, `--ok-*`, `--warn-*`, `--err-*`).

Rules:
- About 70% neutral, 20% text, 10% brand per screen.
- One violet primary button per screen.
- Never put violet next to sapphire to show two different states.
- Never fill sidebar, header, or page background with brand colors.
- Errors and rejections: error palette, with icon and text. Never violet or sapphire.
- State is never color-only. Always icon plus text.
- Contrast: text 4.5:1; large text, control borders, icons 3:1.
- Dark mode: `data-theme="dark"` swaps tokens. Do not hand-code dark colors.

## 3. Ticket status

| Status | Background | Text and border |
|---|---|---|
| Draft (Nháp) | `--bg4` | `--fg1`, border `--stroke1` |
| Pending approval (Chờ duyệt) | `--warn-bg` | `--warn-fg`, border `--warn-bd` |
| In progress (Đang xử lý) | `--hrm-sapphire-tint` | `--hrm-sapphire-fg` |
| Approved (Đã duyệt) | `--ok-bg` | `--ok-fg`, border `--ok-bd` |
| Rejected (Từ chối) | `--err-bg` | `--err-fg`, border `--err-bd` |
| Violation (Vi phạm, Inspection) | `--err-bg` | `--err-fg`, 2px border `--err-bd` |

Status, current holder, and due date stay in the same place on every ticket screen.

## 4. Typography

- Font: `--hrm-font`. Vietnamese diacritics must render.
- Weights 400 and 600 only.
- Styles: Caption 1 12/16 · Body 1 14/20 · Body 1 Strong 14/20 (600) · Subtitle 2 16/22 · Subtitle 1 20/28 · Title 3 24/32 · Title 2 28/36.
- Nothing below 12px. Sentence case. Tables and calendars use `tabular-nums`.

## 5. Spacing, radius, shadow, motion

- 4px grid: tokens `--hrm-space-0-5` (2), `-1` (4), `-2` (8), `-3` (12), `-4` (16), `-5` (20), `-6` (24), `-8` (32).
- Radius: `--hrm-radius-sm` (4) for buttons, inputs, badges. `--hrm-radius-md` (8) for cards, modals, drawers.
- Shadows: `--sh2` card hover, `--sh8` popover, `--sh16` toast, `--sh28` drawer and modal, `--sh64` confirmation only.
- Motion: `--hrm-dur-fast` 100ms hover, `--hrm-dur-mid` 200ms open/close, `--hrm-dur-slow` 300ms page. Easing `--hrm-ease`. No gradients.

## 6. Layout

- Header 48px. Sidebar 248px (compact 64px). Content max 1240px.
- Breakpoints: sm 320 · md 480 · lg 640 · xl 1024 · xxl 1366 · xxxl 1920.
- Sidebar groups: Tổng quan · Nghỉ và OT · Tuyển dụng · Onboarding · Offboarding · Thanh tra.
- Wide tables scroll in their own container. Page body never scrolls horizontally.

## 7. Components (class names)

| Need | Use |
|---|---|
| Button | `hrm-btn` + `--primary` / default (secondary) / `--subtle` / `--danger` / `--icon` / `--lg` / `--block` |
| Field | `hrm-field` (`__label`, `__req`, `__hint`, `__error`, `__calc`) with `hrm-input`; error sets `aria-invalid="true"` |
| Status | `hrm-badge` + `--draft` / `--pending` / `--processing` / `--approved` / `--rejected` / `--violation` |
| Table | `hrm-table-wrap` > `hrm-table`; selected row `aria-selected="true"`; bulk bar `hrm-bulkbar` |
| Sidebar item | `hrm-sidebar__item` with `aria-current="page"` |
| Approval steps | `hrm-steps` with `is-done` / `is-current` / `is-rejected`; show approver names |
| History | `hrm-timeline`, newest first |
| Drawer | `hrm-drawer` (480px), actions in `__foot`, opened with `is-open` |
| Confirmation | `hrm-modal`; required for Reject and Delete, with a reason input |
| Toast | `hrm-toast` top-right, 4 seconds |
| Message | `hrm-msg` + `--info` / `--success` / `--warning` / `--error` |
| AI panel | `hrm-ai`, label "Gợi ý của AI", actions Áp dụng / Bỏ qua |
| Calendar | `hrm-cal` with `--weekend` / `--missing` / `--explained` / `--violation`, plus `hrm-legend` |
| Empty state | `hrm-empty` with a create button |
| Loading | `hrm-spinner`, `hrm-skeleton`, `hrm-progress` |

## 8. Content

- Vietnamese, short, verb first: "Gửi duyệt", "Từ chối", "Yêu cầu bổ sung".
- Errors say what to do: "Chọn ngày kết thúc sau ngày bắt đầu."
- Dates `dd/mm/yyyy`, times 24h. Sample data from real HR workflows. No lorem ipsum.
- Date range and time picker show computed days or hours beside the field.

## 9. Accessibility

- Visible focus on every interactive element.
- Each input has a `label` linked by `id`.
- Targets at least 36px high. Keyboard reachable in reading order.

## Checklist before handing off

- [ ] Tokens only from `design-system/tokens.css`; no raw hex or new sizes
- [ ] `hrm` class set; `tokens.css` then `components.css` loaded
- [ ] One violet primary per screen; violet and sapphire not used to contrast two states
- [ ] Every state has icon and text; errors use the error palette
- [ ] Contrast and focus checked; targets ≥ 36px
- [ ] Empty states with create button; Reject/Delete behind a confirmation modal with reason
- [ ] Dates `dd/mm/yyyy`, times 24h, real sample data, Vietnamese diacritics correct
- [ ] Light and dark both tested with `data-theme`
