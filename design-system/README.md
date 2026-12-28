# HRM Design System

> Version 0.1 · 17/11/2026 · Status: Draft
>
> Base: Fluent 2 (`../../design/microsoft-design/design/microsoft/`) · Brand colors: violet and deep sapphire
>
> Usage rules: [`../../design/ui-ux/CLAUDE.md`](../../design/ui-ux/CLAUDE.md) · Screen building process: [`../../design/ui-ux/skills/hrm-ui-design/SKILL.md`](../../design/ui-ux/skills/hrm-ui-design/SKILL.md)

[← Back to HRM README](../README.md)

## 1. Components

| File | Purpose |
|---|---|
| [index.html](index.html) | Showcase page: colours, type, spacing and all components, with light/dark mode. Open in a browser |
| [tokens.css](tokens.css) | **Source of truth** for tokens: colour, type, spacing, radius, border, shadow, motion, size. Includes dark mode |
| [components.css](components.css) | Component CSS, prefix `hrm-`. Load after `tokens.css` |
| [icons.svg](icons.svg) | Sprite of 31 line icons, 1.5px stroke, viewBox 20×20 |
| [tokens.json](tokens.json) | Same values as `tokens.css` in JSON form, used to generate tokens for Blazor/Angular or import into Figma. Includes a ticket status mapping table |

## 2. Usage

```html
<html lang="vi" data-theme="light">            <!-- "dark" to turn on dark mode -->
<link rel="stylesheet" href="design-system/tokens.css">
<link rel="stylesheet" href="design-system/components.css">
<body class="hrm">
  <button class="hrm-btn hrm-btn--primary">
    <svg class="hrm-icon hrm-icon--sm"><use href="design-system/icons.svg#i-check"/></svg>Submit for approval
  </button>
  <span class="hrm-badge hrm-badge--pending">
    <svg class="hrm-icon hrm-icon--sm"><use href="design-system/icons.svg#i-clock"/></svg>Pending approval
  </span>
</body>
```

- Put `class="hrm"` on `body` (or the container) to get the font, background color, and focus style.
- Do not write hex codes in components. Always use `var(--…)` from `tokens.css`.
- Icons use `<use href="icons.svg#…">` when served by a web server. When a file is opened directly (`file://`), the browser blocks references to other files, so the sprite must be embedded in the page as in `index.html`.

## 3. Token

### Colors

| Group | Token | Light | Dark | Use |
|---|---|---|---|---|
| Violet | `--brand` | `#6A3FB5` | `#6A3FB5` | Primary button, selected item, current step, progress |
| | `--brand-hover` / `--brand-pressed` | `#582F9E` / `#3F1F78` | `#7B56C4` / `#582F9E` | Hover, pressed |
| | `--brand-fg` | `#6A3FB5` | `#B9A0F0` | Violet text and icons |
| | `--brand-bg2` / `--brand-stroke2` | `#F1ECFA` / `#CDBDEB` | `#2A1F40` / `#4A3570` | Background and border of selected items |
| Sapphire | `--hrm-sapphire` | `#0B3D91` | `#0B3D91` | Solid information block |
| | `--hrm-sapphire-fg` | `#0B3D91` | `#7FA7EA` | Links, info text |
| | `--hrm-sapphire-tint` / `--hrm-sapphire-stroke` | `#E8EFFA` / `#A9C1E8` | `#14243F` / `#24457A` | AI panel, info MessageBar, In-progress badge |
| | `--hrm-focus` | `#0B3D91` | `#7FA7EA` | Focus border, focus line on inputs |
| Neutral | `--bg1…4`, `--fg1…3`, `--fg-dis`, `--stroke1`, `--stroke2`, `--stroke-acc` | Fluent 2 | Fluent 2 | Background, text, border |
| Semantic | `--ok-*`, `--warn-*`, `--err-*` (fg, bg, bd) | Fluent 2 | Fluent 2 | Success, warning, error |

Checked contrast: white text on violet 7.0:1, on sapphire 10.0:1; every text/background pair in the table above is ≥ 4.5:1 in both modes.

### Typography, spacing, shape

| Group | Token |
|---|---|
| Font | `--hrm-font` (Segoe UI Variable), `--hrm-mono` (Cascadia Mono) · weights 400 and 600 |
| Font size | `--hrm-caption` 12/16 · `--hrm-body` 14/20 · `--hrm-subtitle2` 16/22 · `--hrm-subtitle1` 20/28 · `--hrm-title3` 24/32 · `--hrm-title2` 28/36 |
| Spacing | `--hrm-space-0-5` 2 · `-1` 4 · `-2` 8 · `-3` 12 · `-4` 16 · `-5` 20 · `-6` 24 · `-8` 32 |
| Radius | `--hrm-radius-sm` 4 (buttons, inputs, badges) · `--hrm-radius-md` 8 (card, modal, drawer) |
| Border | 1px normal · 2px focus and emphasis · 3px selection indicator |
| Shadow | `--sh2` clickable card · `--sh8` popover · `--sh16` toast · `--sh28` drawer, modal · `--sh64` confirmation box |
| Motion | `--hrm-ease` · `--hrm-dur-fast` 100ms · `--hrm-dur-mid` 200ms · `--hrm-dur-slow` 300ms |
| Size | control 36 (lg 40) · table row 40 · header 48 · sidebar 248 (compact 64) · drawer 480 · modal 480 · icon 20/16 · content max 1240 |
| Breakpoint | sm 320 · md 480 · lg 640 (compact sidebar) · xl 1024 · xxl 1366 · xxxl 1920 |

## 4. Component

| Component | Class | Notes |
|---|---|---|
| App shell | `hrm-app`, `hrm-header`, `hrm-shell`, `hrm-main`, `hrm-page`, `hrm-page-head` | Header 48px, sidebar on the left, content scrolls separately |
| Sidebar | `hrm-sidebar`, `__group`, `__item`, `__label`, `__count` | Selected item: `aria-current="page"`, 3px violet left bar |
| Breadcrumb | `hrm-breadcrumb` | |
| Button | `hrm-btn` + `--primary` · `--subtle` · `--danger` · `--icon` · `--lg` · `--block` | One primary per screen |
| Field | `hrm-field`, `__label`, `__req`, `__hint`, `__error`, `__calc` | Label above the field; `__calc` shows the calculated days/hours |
| Input | `hrm-input` (input, select, textarea), `hrm-search`, `hrm-check`, `hrm-switch` | Error: `aria-invalid="true"` |
| Form layout | `hrm-form-grid`, `--3`, `hrm-form-actions` | |
| Filters | `hrm-seg` | `aria-pressed` |
| Tabs | `hrm-tabs` | `role="tab"`, `aria-selected` |
| Badge | `hrm-badge` + `--draft` · `--pending` · `--processing` · `--approved` · `--rejected` · `--violation` · `--overdue` · `--new` · `--in-progress` · `--done` · `--returned` | Always with icon and text |
| Tag, avatar | `hrm-tag`, `hrm-avatar` | |
| Card, KPI | `hrm-card`, `--interactive`, `--selected`, `hrm-kpi__label`, `__value`, `__unit`, `hrm-grid-auto` | |
| Progress | `hrm-progress`, `--warn` | With the figure as text |
| Table | `hrm-table-wrap`, `hrm-table`, `hrm-col-check`, `hrm-table__sub`, `hrm-bulkbar` | Selected row: `aria-selected="true"` |
| Empty state | `hrm-empty` | Icon, title, one sentence, create button |
| MessageBar | `hrm-msg` + `--info` · `--success` · `--warning` · `--error` | |
| Toast | `hrm-toasts`, `hrm-toast`, `--info`, `--error` | Top right, auto-hides after 4 seconds |
| Panel AI-Agent | `hrm-ai`, `__label`, `__body`, `__meta`, `__actions`, `hrm-ai-flag` | Label "AI suggestion"; Apply / Dismiss |
| Approval stepper | `hrm-steps`, `__dot`, `__name`, `__who`; `is-done`, `is-current`, `is-rejected` | Shows the approver name at each step |
| Timeline | `hrm-timeline` | Newest first |
| Description list | `hrm-dl` | |
| Drawer | `hrm-drawer`, `__head`, `__title`, `__meta`, `__body`, `__foot`, `hrm-scrim`; opened with `is-open` | Status, holder, and due date in the same position |
| Modal | `hrm-modal`, `__foot`, `hrm-scrim--modal` | Required for Reject and Delete |
| Tooltip | `hrm-tip`, `__box` | |
| Attendance calendar | `hrm-cal`, `__h`, `__d`, `--weekend` · `--missing` · `--explained` · `--violation`, `hrm-legend` | Always with a legend |
| Loading | `hrm-spinner`, `hrm-skeleton` | |

## 5. Relationship with other documents

- **Rules** (when to use which color, how many primary buttons per screen…) are in `design/ui-ux/CLAUDE.md`. This design system is the code implementation of those rules.
- `design/ui-ux/skills/hrm-ui-design/reference/hrm-tokens.css` only contains the color overrides on top of Fluent 2. `tokens.css` here is the complete version and the main source for code. When a token changes, update both at the same time, together with `tokens.json`.
- The prototype [ticket-management.html](../ticket/prototype/ticket-management.html) was built before the design system existed, so it still uses its own classes. When work continues, switch to the classes `hrm-`.

## 6. Open items

| # | Item | Notes |
|---|---|---|
| DS-01 | Settle the colors of the 4 execution ticket statuses (New, In progress, Completed, Returned) | Currently reuses the approval ticket status colors (L-02) |
| DS-02 | Replace `icons.svg` with the official Fluent System Icons | The current set is redrawn in the regular line style |
| DS-03 | A custom date picker that shows `dd/mm/yyyy` | The input `type="date"` follows the browser language |
| DS-04 | Package for the chosen stack (Blazor components or Angular library) | Waiting for the stack decision |
| DS-05 | Check the violet and sapphire codes against the company brand guideline | The current codes are proposals |
