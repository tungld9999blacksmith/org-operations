# teams-tab — Tab Microsoft Teams cho ticket (ADR-022)

React page that runs in Teams (static tab in `hrm/src/teams-app/appPackage/manifest.json`):

| Route | Screen | Calls |
|---|---|---|
| `/teams/tickets` | My tickets (needs response, in progress, completed) | `listMyTickets` |
| `/teams/tickets/new` | Create ticket (form same as the bot's Adaptive Card) | `createTicket` (ticket module) |

To do when starting:

1. `npm i @microsoft/teams-js`; calls `app.initialize()` then `authentication.getAuthToken()` (SSO) — the backend exchanges the token on behalf of the user.
2. Add `routes` that does not use `AppShell` (Teams already provides the frame), theme follows `app.getContext()` (light, dark, contrast).
3. Reuse `presentation/` of `features/inbox`; do not rewrite ticket logic.
