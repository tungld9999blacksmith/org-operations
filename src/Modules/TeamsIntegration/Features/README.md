# Features

Mỗi tương tác Teams là một slice, gọi TicketManagement qua Interfaces:

| Slice | Kênh Teams | Gọi |
|---|---|---|
| `CreateTicketFromChat/` | Chat Bot: hội thoại tự nhiên → agent (Assistant) trích trường → Adaptive Card điền sẵn → người dùng xác nhận | `ITicketCommands.Create` |
| `SubmitTicketCard/` | Adaptive Card `Action.Execute` (Universal Actions): gửi form, chấp nhận / từ chối ticket ngay trên card | `Create`, `Accept`, `Decline` |
| `CreateTicketFromMessage/` | Message Extension (action): “Tạo ticket từ tin nhắn này” | `ITicketCommands.Create` |
| `SearchTickets/` | Message Extension (search): tìm ticket, chèn card vào cuộc trò chuyện | `ITicketQueries.Search` |
| `LinkUnfurl/` | Message Extension (link unfurling): dán link HRM → hiện card ticket | `ITicketQueries.Get` |
| `NotifyTicketAssigned/` | Tin nhắn chủ động khi có integration event | `ITeamsNotifier` |

Tab (trang cá nhân “Ticket của tôi”, trang tạo ticket) là trang React trong `hrm-web` (`modules/tickets/features/teams-tab`), gọi `/api/v1` bằng token SSO của Teams.
