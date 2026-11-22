# CLAUDE.md — VSF HRM Design Rules

These rules apply to every UI, prototype, mockup, and HTML page created in the Human-Resource project. The full token reference lives in `../design-system-ui-ux/README.md`. The detailed, reusable version of these rules is the skill at `.claude/skills/vsf-design-rules/SKILL.md`. Read it before building any new UI.

Language: UI copy is in Vietnamese (with full diacritics). These rules and code comments are in English.

## 1. Tokens

- Use only the colors, font sizes, spacing, and radii defined in `../design-system-ui-ux/README.md`. Do not invent new color codes or font sizes.
- Declare tokens as CSS variables in `:root` (the block provided in the README) and reference them with `var(--…)`. Do not write raw hex codes inside components.
- If a value is missing from the token set, stop and ask the user before adding it.
- Light theme only. Do not create a dark theme.

## 2. Color

- Target ratio per screen: about 70% background (`surface`, `surface-raised`), 20% text (`ink`, `ink-muted`), 10% brand color.
- `brand-red` is only for the primary button, links, and the selected item. Each screen has only one `brand-red` button.
- Never fill large areas with `brand-red` (no full sidebar, full header, or page background).
- Errors and rejections use `brand-brick`, not `brand-red`, and always include an icon and text.
- On an `accent-yellow` background, use `ink` text only. Never use white text.
- On a `brand-tint` background, use `brand-brick` or `ink` text. Never use `brand-red` text.
- Never place `brand-red` next to `brand-terracotta` to signal two different states.
- `border` is only for separating content. Input borders, checkboxes, and outline buttons use `border-strong`.
- A state is never conveyed by color alone. Always include text.
- Text contrast must be at least 4.5:1. Text at 24px and larger, control borders, and icons must be at least 3:1.

## 3. Ticket status

Use this table exactly. Do not rename statuses or change colors.

| Status | Background | Text |
|---|---|---|
| Draft (Nháp) | `border` | `ink` |
| Pending approval (Chờ duyệt) | `accent-yellow` | `ink` |
| In progress (Đang xử lý) | `accent-blue` | White |
| Approved (Đã duyệt) | `success-green` | White |
| Rejected (Từ chối) | `brand-brick` | White |
| Violation (Vi phạm, Inspection) | `brand-terracotta` | White |

## 4. Typography

- One font family only: Be Vietnam Pro, with the fallback defined in `--font-sans`.
- Use only 7 text styles: `display`, `h1`, `h2`, `body`, `body-strong`, `caption`, `label`.
- Body text is 14px. Never use text smaller than 12px.
- Numeric data in tables uses `font-variant-numeric: tabular-nums`.
- Every string must display Vietnamese diacritics correctly.

## 5. Layout

- Spacing uses only `space-1`, `space-2`, `space-4`, `space-6` (4, 8, 16, 24px) or multiples of 4px.
- Radius: `radius-sm` for badges, `radius-md` for buttons and inputs, `radius-lg` for cards and modals.
- Create hierarchy with `border` lines. No heavy shadows, no gradients.
- Status, the current ticket holder, and the due date sit in the same position on every ticket screen.
- Wide tables scroll horizontally inside their own container. The page body never scrolls horizontally.

## 6. Components

| Component | Rule |
|---|---|
| Button | 36px high, `radius-md`, `body-strong` text. Primary: `brand-red` background, `brand-brick` on hover. Secondary: `border-strong` outline. Ghost: `brand-red` text. Reject/delete: `brand-brick` border and text. |
| Input, Select, Textarea | `surface-raised` background, `border-strong` border, minimum height 36px. Focus: 2px `brand-red` border. Error: `brand-brick` border plus a `caption` error message below. The label always sits above the field. |
| Date range, Time picker | Show the computed number of days or hours right next to the field. |
| Status badge | `radius-sm`, `label` text, color from section 3. |
| Table | 44px rows, `border` dividers, column headers 12px bold in `ink-muted`, selected row background `brand-tint`. Filter by status and support bulk approval. |
| Sidebar | `surface-raised` background. Selected item: `brand-tint` background, `brand-brick` text. |
| Confirmation modal | Required for Reject and Delete. Must include a reason input. |
| Toast | Top-right corner, auto-hides after 4 seconds. |
| Ticket card | Ticket type, creator, time, status badge, due date. `surface-raised` background, `radius-lg`. |
| Approval stepper | Completed steps `success-green`, current step `brand-red`, upcoming steps `border-strong`. Show the approver's name at each step. |
| History timeline | Who, what, when, with a note. Newest entry on top. |
| Detail drawer | 480px wide. Approve / Reject buttons fixed in the footer. |
| Attendance calendar | Missing hours: `accent-yellow` background. Explained: `brand-tint` background. Violation: `brand-terracotta` dot. Weekend: `surface` background. Always include a legend. |
| AI-Agent panel | `accent-blue` border. Clearly labeled "Gợi ý của AI" (AI suggestion). Has Apply / Dismiss buttons. The AI never acts on the user's behalf. |
| Progress bar | `brand-red` fill on a `border` track, with the percentage shown. |
| Empty state | Every list has an empty state with a create-new button. |

## 7. Icons and logo

- Outline icons, 1.5px stroke, 16px or 20px, colored to match the adjacent text. No emoji as icons.
- There is no official logo file yet. Do not draw or imitate the VinSmart Future or Vingroup logos. Show the name "VSF HRM" as text.

## 8. Content

- UI copy is in Vietnamese, short, and uses action verbs: "Gửi duyệt", "Từ chối", "Yêu cầu bổ sung".
- Error messages state what to do, e.g. "Chọn ngày kết thúc sau ngày bắt đầu." (Choose an end date after the start date.)
- Dates use `dd/mm/yyyy`. Times use the 24-hour clock.
- Sample data must reflect real HR workflows (leave, overtime, attendance, recruitment, Inspection, training). No lorem ipsum.

## 9. Accessibility

- Every interactive element has a visible focus state.
- Every input has a `label` linked to it via `id`.
- Touch and click targets are at least 36px high.

## 10. Process

- Before building new UI, read `../design-system-ui-ux/README.md` and reuse the components in section 6.
- When a token or rule changes, update both `../design-system-ui-ux/README.md` and this file in the same change.
- The color codes are proposals, not yet checked against VinSmart Future's internal brand guideline. When an official guideline exists, it takes precedence.
