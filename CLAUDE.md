# CLAUDE.md — HRM UI Design Rules

These rules apply to every UI, prototype, mockup, HTML page, and component built in the HRM project.

The design system lives in `design-system/` (this folder's sibling):

- `design-system/tokens.css` — the single source of truth for tokens (color, type, spacing, radius, border, shadow, motion, size). Includes light and dark themes.
- `design-system/components.css` — component CSS, prefixed `hrm-`. Load after `tokens.css`.
- `design-system/icons.svg` — icon sprite (outline, 1.5px).
- `design-system/tokens.json` — the same values as JSON.
- `design-system/README.md` — usage, component list, open items.

The full rule set this file summarizes is `../design/ui-ux/CLAUDE.md` (Vietnamese). If this file and that one conflict, stop and ask the user.

Language: UI copy is Vietnamese with full diacritics. Rules, code, and comments are in English.

## 1. Tokens and sources

- Use only tokens defined in `design-system/tokens.css`. Do not add new hex codes, font sizes, spacings, or radii.
- Never write hex values in components. Always reference `var(--…)`.
- Load order: `tokens.css`, then `components.css`. Put `class="hrm"` on `body` or the container.
- Need a value that is not in the token set: stop and ask the user before adding it.
- Fluent 2 is the base. Its values are already in `tokens.css`. Do not pull in other Fluent values by hand.
- Brand colors are violet and sapphire (not red). They are proposals until checked against the company brand guideline; an official guideline takes precedence.

## 2. Color

Two brand colors with fixed roles:

- **Violet** (`--brand`, `#6A3FB5`): primary action, selected item, current step, progress.
- **Sapphire** (`--hrm-sapphire`, `#0B3D91`): information, links, In-progress state, AI panel, focus ring.

Key tokens:

| Token | Light | Use |
|---|---|---|
| `--brand` | `#6A3FB5` | Primary button fill (white text, 7.0:1) |
| `--brand-hover` / `--brand-pressed` | `#582F9E` / `#3F1F78` | Hover / pressed primary |
| `--brand-fg` | `#6A3FB5` | Violet text and icons on light backgrounds |
| `--brand-bg2` / `--brand-stroke2` | `#F1ECFA` / `#CDBDEB` | Selected row, menu hover, badge background |
| `--hrm-sapphire` | `#0B3D91` | Solid info block, In-progress (white text, 10.0:1) |
| `--hrm-sapphire-fg` | `#0B3D91` | Links, info text |
| `--hrm-sapphire-tint` / `--hrm-sapphire-stroke` | `#E8EFFA` / `#A9C1E8` | AI panel, info MessageBar |
| `--hrm-focus` | `#0B3D91` | Focus outline |

Neutrals and semantic colors come from Fluent 2 (`--bg1…4`, `--fg1…3`, `--fg-dis`, `--stroke1`, `--stroke2`, `--ok-*`, `--warn-*`, `--err-*`). Use the tokens; do not hand-pick.

Rules:
- Per screen: about 70% neutral background, 20% text, 10% brand (violet and sapphire together).
- One violet primary button per screen. Other actions use Secondary (`--stroke1` border) or Subtle.
- Never place violet next to sapphire to signal two different states.
- Never fill large areas (sidebar, header, page background) with violet or sapphire.
- Errors and rejections use the error palette (`--err-*`) with icon and text, never violet or sapphire.
- Never convey state by color alone. Always include an icon and text.
- Text contrast: at least 4.5:1. Large text (24px+, or 18.66px bold) and control borders and icons: at least 3:1.
- Dark theme: `data-theme="dark"` swaps the tokens. Do not hand-code dark colors.

## 3. Ticket status

Keep the status names from the ticket spec. Colors map as follows; always show icon and text.

| Status | Background | Text and border | Suggested icon |
|---|---|---|---|
| Draft (Nháp) | `--bg4` | `--fg1`, border `--stroke1` | Pencil |
| Pending approval (Chờ duyệt) | `--warn-bg` | `--warn-fg`, border `--warn-bd` | Clock |
| In progress (Đang xử lý) | `--hrm-sapphire-tint` | `--hrm-sapphire-fg` | Spinner |
| Approved (Đã duyệt) | `--ok-bg` | `--ok-fg`, border `--ok-bd` | Check |
| Rejected (Từ chối) | `--err-bg` | `--err-fg`, border `--err-bd` | X |
| Violation (Vi phạm, Inspection) | `--err-bg` | `--err-fg`, 2px border `--err-bd` | Warning triangle |

Status, current holder, and due date sit in the same position on every ticket screen.

## 4. Typography

- Font: `--hrm-font` (Segoe UI Variable Text, falling back to Segoe UI and system fonts). Must render Vietnamese diacritics.
- Weights: 400 and 600 only.
- Styles: Caption 1 `12/16` (400) · Body 1 `14/20` (400) · Body 1 Strong `14/20` (600) · Subtitle 2 `16/22` (600) · Subtitle 1 `20/28` (600) · Title 3 `24/32` (600) · Title 2 `28/36` (600).
- No text below 12px (no Caption 2).
- Sentence case for titles and button labels. No all-caps.
- Numbers in tables and calendars: `font-variant-numeric: tabular-nums`.
- Code and logs: `--hrm-mono` (Cascadia Mono, Consolas).

## 5. Spacing, radius, shadow, motion, borders

- 4px grid. Tokens: 2 (fine adjustment), 4, 8, 12, 16, 20, 24, 32.
  - Inside a component: 4–12. Between components: 12–20. Between regions: 24–32.
- Radius: 4 for buttons, inputs, badges (`--hrm-radius-sm`). 8 for cards, modals, drawers (`--hrm-radius-md`). Never above 8.
- Shadows: `--sh2` light card hover, `--sh8` popover, `--sh16` toast, `--sh28` drawer and modal, `--sh64` only for confirmation dialogs. Prefer `--stroke2` borders for hierarchy.
- Motion: hover 100ms, open and close 150–200ms, page transition 300ms. Easing `--hrm-ease`. No gradients, no decorative animation.
- Borders: 1px normal, 2px on focus or emphasis, 3px indicator for selected sidebar item.

## 6. Layout

Breakpoints (from `tokens.css` comment): sm 320–479 · md 480–639 · lg 640–1023 (compact sidebar) · xl 1024–1365 · xxl 1366–1919 · xxxl ≥1920.

- Header 48px. Sidebar 248px (compact 64px), grouped by module: Tổng quan · Nghỉ và OT · Tuyển dụng · Onboarding · Offboarding · Thanh tra.
- Content max width 1240px.
- Wide tables scroll horizontally inside their own container. The page body never scrolls horizontally.
- Status, holder, and due date appear in the same place on every ticket screen.

## 7. Components

Use the classes in `design-system/components.css`. Do not rebuild a component that already exists.

| Component | Rule |
|---|---|
| Button (`hrm-btn`) | 36px high (`--hrm-control-h`), radius 4, Body 1 Strong. Modifiers: `--primary` (violet), Secondary (default, `--stroke1` border), `--subtle`, `--danger` (error text and border, not filled), `--icon`, `--lg` (40px), `--block`. Disabled: `--fg-dis`. |
| Field, input (`hrm-field`, `hrm-input`) | Label always above the field. Min height 36px. Focus: 2px sapphire underline. Error: `aria-invalid="true"`, error text in Caption 1 below that says how to fix. |
| Date range, time picker | Show the computed days or hours next to the field (`hrm-field__calc`). |
| Badge (`hrm-badge--*`) | Radius 4, icon and text per section 3. |
| Table (`hrm-table-wrap`, `hrm-table`) | 40px rows, horizontal `--stroke2` dividers. Headers Caption 1 600 in `--fg3`. Selected row `--brand-bg2` with `aria-selected="true"`. Filter by status; support bulk approval (`hrm-bulkbar`). |
| Sidebar (`hrm-sidebar`) | Background `--bg2`. Selected item: `aria-current="page"`, `--brand-fg` text, `--brand-bg2` background, 3px violet left bar. |
| Card (`hrm-card`) | `--bg1` background, `--stroke2` border, radius 8. Add `--sh2` on hover when interactive. |
| Approval stepper (`hrm-steps`) | Done: `--ok` with check icon. Current: `--brand`. Not reached: `--stroke1`. Show approver name at each step. |
| History timeline (`hrm-timeline`) | Who, what, when, note. Newest first. |
| Detail drawer (`hrm-drawer`) | 480px wide. Approve (primary) and Reject (danger) pinned in the footer. |
| Confirmation modal (`hrm-modal`) | Required for Reject and Delete, with a reason input. |
| Toast (`hrm-toast`) | Top-right, auto-hides after 4 seconds. |
| MessageBar (`hrm-msg--*`) | Inline messages. Info uses sapphire tint; warning and error use their palettes. |
| AI panel (`hrm-ai`) | Sapphire tint background, `--hrm-sapphire-stroke` border. Label "Gợi ý của AI" plus icon. Apply (Secondary), Dismiss (Subtle). The AI never acts on the user's behalf. |
| Progress (`hrm-progress`) | `--brand` fill on `--stroke2` track, with percentage. |
| Attendance calendar (`hrm-cal`) | Missing hours: `--warn-bg`. Explained: `--brand-bg2`. Violation: `--err-bg` with `--err-bd`. Weekend: `--bg2`. Always show a legend (`hrm-legend`). |
| Empty state (`hrm-empty`) | Icon, title, one sentence, and a create button (primary). Every list has one. |
| Spinner, skeleton | `hrm-spinner`, `hrm-skeleton`. |

## 7a. Icons and logo

- Use `design-system/icons.svg` (outline, 1.5px). Size 16px or 20px, color follows the adjacent text. No emoji as icons.
- No official logo file exists. Show "HRM" as text (Subtitle 1, 600). Do not draw or imitate the Microsoft or VinSmart logos.

## 8. Content

- UI copy in Vietnamese, short, starting with a verb: "Gửi duyệt", "Từ chối", "Yêu cầu bổ sung".
- Error messages say what to do, e.g. "Chọn ngày kết thúc sau ngày bắt đầu."
- Dates `dd/mm/yyyy`. Times 24-hour clock.
- Sample data must reflect real HR workflows (leave, overtime, attendance, recruitment, Onboarding, Offboarding, Inspection, training). No lorem ipsum.

## 9. Accessibility

- Every interactive element has a visible `:focus-visible` state (provided by the tokens).
- Every input has a `label` linked by `id`.
- Interactive targets at least 36px high.
- Fully keyboard-navigable in reading order.
- Light and dark modes via `data-theme`; default follows the OS, as Fluent 2 does.

## 10. Process

- Before building new UI: read this file and the Fluent-based skill at `.claude/skills/vsf-design-rules/SKILL.md`. Reuse existing `hrm-*` components.
- When a token or rule changes, update `design-system/tokens.css` (and `tokens.json`), this file, and the ui-ux rule file in the same change.
- Verify Fluent 2 values against the web reference before finalizing a formal spec.
