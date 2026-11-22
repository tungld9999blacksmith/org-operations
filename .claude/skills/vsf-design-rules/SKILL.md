---
name: vsf-design-rules
description: Design rules for VSF HRM UI work (tokens, colors, ticket statuses, typography, layout, components, icons, Vietnamese content, accessibility). Use whenever building or reviewing any UI, prototype, mockup, or HTML page in the Human-Resource / hrm project.
---

# VSF HRM Design Rules

Apply these rules to every UI, prototype, mockup, or HTML page in the project. The source of truth for token values is `../design-system-ui-ux/README.md` (relative to the `hrm/` folder). Read it before building new UI, and reuse the components in section 6 before inventing new ones.

## 1. Tokens

- Use only colors, font sizes, spacing, and radii defined in the design system README. Do not add new color codes or font sizes.
- Declare tokens as CSS variables on `:root` and reference them with `var(--…)`. Do not write hex codes inside components.
- If a needed value is not in the token set, stop and ask the user before adding it.
- Light theme only. Do not build a dark theme.

Token block (`:root`):

```css
:root {
  --brand-red: #d92119;
  --brand-brick: #9e2b1f;
  --brand-terracotta: #b4541f;
  --brand-tint: #fbe9e6;
  --accent-yellow: #f2b01e;
  --accent-blue: #1f5fa8;
  --success-green: #1e7a46;
  --surface: #fbf7f4;
  --surface-raised: #ffffff;
  --ink: #2a1a16;
  --ink-muted: #6e5a53;
  --border: #e4d8d1;
  --border-strong: #a08c83;
  --space-1: 4px; --space-2: 8px; --space-4: 16px; --space-6: 24px;
  --radius-sm: 4px; --radius-md: 8px; --radius-lg: 12px;
  --font-sans: "Be Vietnam Pro", system-ui, -apple-system, "Segoe UI", sans-serif;
}
```

## 2. Color

- Per screen: about 70% background (`surface`, `surface-raised`), 20% text (`ink`, `ink-muted`), 10% brand.
- `brand-red`: primary button, links, selected item only. One `brand-red` button per screen.
- Never fill large areas (sidebar, header, page background) with `brand-red`.
- Errors and rejections: `brand-brick`, never `brand-red`. Always add an icon and text.
- On `accent-yellow`: `ink` text only. Never white text.
- On `brand-tint`: `brand-brick` or `ink` text. Never `brand-red` text.
- Never put `brand-red` next to `brand-terracotta` to show two different states.
- `border` is for separation only. Input borders, checkboxes, and outline buttons use `border-strong`.
- Never convey state by color alone. Always include text.
- Text contrast: at least 4.5:1. Text 24px and larger, control borders, and icons: at least 3:1.

## 3. Ticket status

Use exactly this mapping. Do not rename or recolor.

| Status | Background | Text |
|---|---|---|
| Draft (Nháp) | `border` | `ink` |
| Pending approval (Chờ duyệt) | `accent-yellow` | `ink` |
| In progress (Đang xử lý) | `accent-blue` | White |
| Approved (Đã duyệt) | `success-green` | White |
| Rejected (Từ chối) | `brand-brick` | White |
| Violation (Vi phạm, Inspection) | `brand-terracotta` | White |

## 4. Typography

- One family: Be Vietnam Pro, with the fallback in `--font-sans`.
- Only seven styles: `display` (32/40, 700), `h1` (24/32, 700), `h2` (18/26, 600), `body` (14/22, 400), `body-strong` (14/22, 600), `caption` (12/18, 400), `label` (12/16, 600).
- Body size is 14px. Never go below 12px.
- Numeric table data: `font-variant-numeric: tabular-nums`.
- All strings must render Vietnamese diacritics correctly.

## 5. Layout

- Spacing: `space-1`, `space-2`, `space-4`, `space-6` (4, 8, 16, 24px) or multiples of 4px.
- Radius: `radius-sm` for badges, checkboxes, tags; `radius-md` for buttons, inputs, menus; `radius-lg` for cards, modals, drawers.
- Hierarchy comes from `border` lines. No heavy shadows, no gradients.
- Status, current holder, and due date stay in the same position on every ticket screen.
- Wide tables scroll inside their own container. The page body never scrolls horizontally.

## 6. Components

| Component | Rule |
|---|---|
| Button | 36px high, `radius-md`, `body-strong`. Primary: `brand-red` fill, `brand-brick` on hover. Secondary: `border-strong` outline. Ghost: `brand-red` text. Reject/delete: `brand-brick` border and text. |
| Input, Select, Textarea | `surface-raised` fill, `border-strong` border, min height 36px. Focus: 2px `brand-red` border. Error: `brand-brick` border plus a `caption` message below. Label always above the field. |
| Date range, Time picker | Show the computed days or hours right next to the field. |
| Status badge | `radius-sm`, `label` text, colors from section 3. |
| Table | 44px rows, `border` dividers, headers 12px bold `ink-muted`, selected row `brand-tint`. Filter by status; support bulk approval. |
| Sidebar | `surface-raised` fill. Selected item: `brand-tint` fill, `brand-brick` text. |
| Confirmation modal | Required for Reject and Delete, with a reason input. |
| Toast | Top-right, auto-hides after 4 seconds. |
| Ticket card | Ticket type, creator, time, status badge, due date. `surface-raised`, `radius-lg`. |
| Approval stepper | Done: `success-green`. Current: `brand-red`. Not yet reached: `border-strong`. Show approver name at each step. |
| History timeline | Who, what, when, plus note. Newest first. |
| Detail drawer | 480px wide. Approve / Reject pinned in the footer. |
| Attendance calendar | Missing hours: `accent-yellow` fill. Explained: `brand-tint` fill. Violation: `brand-terracotta` marker. Weekend: `surface` fill. Always show a legend. |
| AI-Agent panel | `accent-blue` border. Clearly labeled "Gợi ý của AI". Has Apply / Dismiss buttons. The AI never acts on the user's behalf. |
| Progress bar | `brand-red` fill on a `border` track, with percentage. |
| Empty state | Every list has one, with a create-new button. |

## 7. Icons and logo

- Outline icons, 1.5px stroke, 16px or 20px, colored like the adjacent text. No emoji as icons.
- No official logo file exists yet. Do not draw or imitate the VinSmart Future or Vingroup logos. Render "VSF HRM" as text.

## 8. Content

- UI copy in Vietnamese, short, starting with action verbs: "Gửi duyệt", "Từ chối", "Yêu cầu bổ sung".
- Error messages say what to do, e.g. "Chọn ngày kết thúc sau ngày bắt đầu."
- Dates: `dd/mm/yyyy`. Times: 24-hour clock.
- Sample data must reflect real HR workflows (leave, overtime, attendance, recruitment, Inspection, training). No lorem ipsum.

## 9. Accessibility

- Every interactive element has a visible focus state.
- Every input has a `label` linked by `id`.
- Interactive targets are at least 36px high.

## 10. Process

- Before new UI: read the design system README, reuse section 6 components.
- When a token or rule changes, update both the design system README and the project `CLAUDE.md` in the same change.
- Color codes are proposals until checked against VinSmart Future's internal brand guideline. An official guideline takes precedence.

## Checklist before finishing a UI

- [ ] Only tokens from `:root`; no raw hex or new sizes
- [ ] One `brand-red` primary button per screen; no large `brand-red` areas
- [ ] Errors use `brand-brick` with icon and text
- [ ] Status colors match section 3 and carry text
- [ ] Text ≥ 14px body, ≥ 12px anywhere; Vietnamese diacritics correct
- [ ] Every input has a visible label; focus states visible
- [ ] Empty states with a create button; confirmation modal for Reject/Delete
- [ ] Dates `dd/mm/yyyy`, times 24h; no lorem ipsum
