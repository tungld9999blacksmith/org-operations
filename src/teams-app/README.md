# Gói ứng dụng Teams — HRM Ticket

Gói cài Teams cho kênh ticket (ADR-022). Biến `${{...}}` được Microsoft 365 Agents Toolkit (trước là Teams Toolkit) thay khi đóng gói.

| Thành phần | Ở đâu trong hệ thống |
|---|---|
| Chat Bot | `hrm-api` endpoint `/api/messages` (module `TeamsIntegration`, Microsoft 365 Agents SDK), đăng ký qua Azure Bot Service |
| Message Extension (tìm, tạo từ tin nhắn, unfurl link) | Cùng bot, slice `SearchTickets`, `CreateTicketFromMessage`, `LinkUnfurl` |
| Adaptive Card (Universal Actions `Action.Execute`) | Mẫu ở `TeamsIntegration/Common/Cards`, xử lý ở slice `SubmitTicketCard` |
| Tab cá nhân | Trang React `hrm-web` route `/teams/tickets`, SSO bằng `@microsoft/teams-js` + token on-behalf-of |

Cần chuẩn bị (thuộc IT, cùng quyết định IdP ADR-016):

1. App registration Entra ID cho Tab SSO (`AAD_APP_CLIENT_ID`) và cho Bot (`BOT_ID`), cùng tenant với IdP của HRM.
2. Azure Bot resource trỏ tới `https://<host>/api/messages`, bật kênh Microsoft Teams.
3. Icon `color.png` (192×192) và `outline.png` (32×32, trong suốt) đặt cạnh `manifest.json`.
4. Dev: Dev Tunnels để Teams gọi được máy cục bộ.
