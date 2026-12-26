# CLAUDE.md — HRM UI Design Rules

These rules apply to every UI, prototype, mockup, HTML page, and component built in the HRM project.

The design system lives in `design-system/` (this folder's sibling):

- `design-system/tokens.css` — the single source of truth for tokens (color, type, spacing, radius, border, shadow, motion, size). Includes light and dark themes.
- `design-system/components.css` — component CSS, prefixed `hrm-`. Load after `tokens.css`.
- `design-system/icons.svg` — icon sprite (outline, 1.5px).
- `design-system/tokens.json` — the same values as JSON.
- `design-system/README.md` — usage, component list, open items.

The full rule set this file summarizes is `../design/ui-ux/CLAUDE.md` (Vietnamese). If this file and that one conflict, stop and ask the user.

Language: everything is in English — UI copy, API messages, documents, rules, code, and comments. People names keep their Vietnamese spelling, so fonts and search must still support diacritics.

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
| Draft | `--bg4` | `--fg1`, border `--stroke1` | Pencil |
| Pending approval | `--warn-bg` | `--warn-fg`, border `--warn-bd` | Clock |
| In progress | `--hrm-sapphire-tint` | `--hrm-sapphire-fg` | Spinner |
| Approved | `--ok-bg` | `--ok-fg`, border `--ok-bd` | Check |
| Rejected | `--err-bg` | `--err-fg`, border `--err-bd` | X |
| Violation (Inspection) | `--err-bg` | `--err-fg`, 2px border `--err-bd` | Warning triangle |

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

- Header 48px. Sidebar 248px (compact 64px), grouped by module: Overview · Leave and OT · Recruitment · Onboarding · Offboarding · Inspection.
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
| AI panel (`hrm-ai`) | Sapphire tint background, `--hrm-sapphire-stroke` border. Label "AI suggestion" plus icon. Apply (Secondary), Dismiss (Subtle). The AI never acts on the user's behalf. |
| Progress (`hrm-progress`) | `--brand` fill on `--stroke2` track, with percentage. |
| Attendance calendar (`hrm-cal`) | Missing hours: `--warn-bg`. Explained: `--brand-bg2`. Violation: `--err-bg` with `--err-bd`. Weekend: `--bg2`. Always show a legend (`hrm-legend`). |
| Empty state (`hrm-empty`) | Icon, title, one sentence, and a create button (primary). Every list has one. |
| Spinner, skeleton | `hrm-spinner`, `hrm-skeleton`. |

## 7a. Icons and logo

- Use `design-system/icons.svg` (outline, 1.5px). Size 16px or 20px, color follows the adjacent text. No emoji as icons.
- No official logo file exists. Show "HRM" as text (Subtitle 1, 600). Do not draw or imitate the Microsoft or VinSmart logos.

## 8. Content

- UI copy in English, sentence case, short, starting with a verb: "Submit for approval", "Reject", "Request more information".
- Error messages say what to do, e.g. "Select an end date after the start date."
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

## 11. Specification documents

These rules apply to every feature specification (ff, entity, api, fe, agent) in `onboarding/docs/specs/` and `offboarding/docs/specs/`. Sections 1–10 cover UI only. The skill `.claude/skills/hrm-spec-writing/SKILL.md` gives the step-by-step procedure.

### 11.1 Language

- Write specifications in English: headings, prose, tables, business rules, acceptance criteria, open questions.
- UI labels, screen names, status values, and sample data are also in English and must match the text in the product (for example "Publish", "Running", "Overdue").
- Keep the legal references in their original Vietnamese names (Bộ luật Lao động 2019, Luật 91/2025/QH15, Nghị định 356/2025) and add an English gloss on first use.

### 11.2 Structure

- One folder per feature, named in English kebab-case after the feature, for example `readiness-tracking-reminders-mail/`. Do not put feature files flat in `specs/`.
- Files inside the folder: `us-NNN.ff.md`, `us-NNN.entity.md`, `us-NNN.api.md`, `us-NNN.fe.md`; the AI agent uses `us-NNN.agent.md`. `NNN` is the feature number (`FEAT-ONB-NNN` or `FEAT-OFB-NNN`).
- Use the templates in `docs-templates/templates/specs/`. Keep every section number of the template. If a section does not apply, keep the heading and write "Not applicable — <reason>". Do not delete headings.
- Every file starts with a design-status line: `Design status: TARGET V1 · Implementation status: <NOT STARTED | PROTOTYPE ONLY | PARTIAL | IMPLEMENTED>`.
- Update the index table in the module's `specs/README.md` in the same change as any new or renamed feature.

### 11.3 Content quality

- Write each section completely. A short section must still state the rule. Do not leave placeholders (`[...]`, `TODO`, `XXX`) in a file marked `Draft`.
- Reference IDs, do not copy them: business rules `BR-ONB-NN` / `BR-OFB-NN` (defined in `requirements/business-rules.md`), acceptance criteria `AC-UC-ONB-NN` / `AC-UC-OFB-NN` (defined in `06-acceptance-criteria.md`), user stories `US-ONB-NN` / `US-OFB-NN`, error codes from `api/README.md` only.
- Each business rule has one owner file. Other files link to it; they do not restate it.
- Acceptance criteria use Given / When / Then and must be testable with a stated status code or observable result.
- Do not invent numbers, thresholds, or legal rules. If a value is proposed but not confirmed, mark it "proposed" or "configurable" and add an open question with an ID (`FF-…-Qn`, `API-…-Qn`, `ENT-…-Qn`, `FE-…-Qn`).
- Mark anything still waiting on a decision with its decision ID (D-OFB-nn, Q-nn, ADR-nnn).
- Dates in documents use ISO format `YYYY-MM-DD`; examples may use `dd/mm/yyyy` only inside UI copy.
- Personal data in examples must be fictional. Do not use real names, IDs, or account numbers from client material.

### 11.4 Links and moves

- Links between files are relative. After moving or renaming any file, update every link that points to it, across both modules, and check that each link resolves.
- Do not delete a file to "clean up" duplicates without asking the user first. Report the duplicates instead.

### 11.5 Review

- A spec changes `Status` from `Draft` to `Review` only when the author has completed every section. `Approved` requires the approval table to be filled in by the people named there.

## 12. API models and test data

Use the tool in `tools/api_sync` (see [tools/api_sync/README.md](tools/api_sync/README.md)) for two jobs:

1. Creating the API models the frontend needs.
2. Creating test data for the backend API.

Do not hand-write either one. Do not copy a backend DTO into a TypeScript interface, and do not write request payloads by hand when `mock` can generate them from the same schema.

### 12.1 API models for the frontend

- The backend DTOs are the only source. Run `check` to see what changed, then `sync` (or `sync --models <Name>` for a narrow change).
- Start the backend in Development first, because the tool reads `/openapi/v1.json` from it: `cd src && dotnet run --project Host/HRM.Api --launch-profile http`. To work offline, pass a saved OpenAPI JSON file with `--source`.
- Output goes to `src/hrm-web/src/shared/api/generated/api-models.ts`, with its state in `.api-sync/`. Never edit these files by hand. Commit them in the same change as the DTO change.
- Frontend code imports the generated types through the API layer in `modules/<module>/api/*.api.ts`, not directly in components.
- Before a commit that touches DTOs, run `check`. Exit code `1` means the generated TypeScript is out of date: run `sync` and commit the result.

### 12.2 Test data for the backend

- Generate sample JSON with `mock` from the schema, with a fixed `--seed` so tests are reproducible.
- Write backend test data to `src/Tests/HRM.IntegrationTests/TestData/`, not to the frontend mocks folder. The folder is created the first time it is needed. Run from `hrm/`, for example: `python tools/api_sync/api_sync.py mock <ModelName> -n 5 --seed 42 --mock-out src/Tests/HRM.IntegrationTests/TestData`.
- Business rules that the schema cannot express (date ranges, approval order, leave balance) must be set with `--set` or in the test code. Do not depend on random values for them.
- Use `--llm` only for long free-text fields, and only when the generated text is reviewed before it is committed.
- Sample data must be fictional. Never copy real employee data, IDs, or account numbers from production or client material into test data.
- Assertions in tests must not depend on the random values; regenerate the files with the same seed after a DTO change.
- Keep the `LLM_API_KEY` in `tools/api_sync/.env` only. Never commit it.
