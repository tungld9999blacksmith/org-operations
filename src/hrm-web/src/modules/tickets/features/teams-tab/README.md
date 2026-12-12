# teams-tab — Tab Microsoft Teams cho ticket (ADR-022)

Trang React chạy trong Teams (static tab trong `hrm/src/teams-app/appPackage/manifest.json`):

| Route | Màn | Gọi |
|---|---|---|
| `/teams/tickets` | My tickets (needs response, in progress, completed) | `listMyTickets` |
| `/teams/tickets/new` | Create ticket (form same as the bot's Adaptive Card) | `createTicket` (ticket module) |

Việc khi bắt đầu:

1. `npm i @microsoft/teams-js`; gọi `app.initialize()` rồi `authentication.getAuthToken()` (SSO) — backend đổi token on-behalf-of.
2. Thêm `routes` không dùng `AppShell` (Teams đã có khung), theme theo `app.getContext()` (light, dark, contrast).
3. Dùng lại `presentation/` của `features/inbox`; không viết lại logic ticket.
