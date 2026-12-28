# Dynamic ticket flow · UI prototype

HTML prototype of the screens that configure one dynamic ticket type. Example: **Annual leave**.

Open `00-ticket-types.html` in a browser, click the name "Annual leave" to go through the 6 steps.

| File | Screen |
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

## Design notes

- Tokens follow the values in `CLAUDE.md` of HRM and Fluent 2 for the web. Once they are compared, replace the block `:root` in `hrm-ticket-config.css` with `@import` with `fluent2-tokens.css` and `hrm-tokens.css`.
- Icons are simple line SVGs that stand in for Fluent System Icons.
- The sidebar adds the item "Ticket type configuration" in the group "Administration", outside the 6 standard modules.
