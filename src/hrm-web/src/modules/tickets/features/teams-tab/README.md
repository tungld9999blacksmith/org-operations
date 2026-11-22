# teams-tab — Tab Microsoft Teams cho ticket (ADR-022)

Trang React chạy trong Teams (static tab trong `hrm/src/teams-app/appPackage/manifest.json`):

| Route | Màn | Gọi |
|---|---|---|
| `/teams/tickets` | Ticket của tôi (cần phản hồi, đang làm, đã xong) | `listMyTickets` |
| `/teams/tickets/new` | Tạo ticket (form giống Adaptive Card của bot) | `createTicket` (module ticket) |

Việc khi bắt đầu:

1. `npm i @microsoft/teams-js`; gọi `app.initialize()` rồi `authentication.getAuthToken()` (SSO) — backend đổi token on-behalf-of.
2. Thêm `routes` không dùng `AppShell` (Teams đã có khung), theme theo `app.getContext()` (light, dark, contrast).
3. Dùng lại `presentation/` của `features/inbox`; không viết lại logic ticket.
