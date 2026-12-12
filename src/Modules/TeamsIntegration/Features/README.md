# Features

Mỗi tương tác Teams là một slice, gọi TicketManagement qua Interfaces:

| Slice | Kênh Teams | Gọi |
|---|---|---|
| `CreateTicketFromChat/` | Chat Bot: natural conversation → agent (Assistant) extracts fields → pre-filled Adaptive Card → the user confirms | `ITicketCommands.Create` |
| `SubmitTicketCard/` | Adaptive Card `Action.Execute` (Universal Actions): submit the form, accept / decline the ticket directly on the card | `Create`, `Accept`, `Decline` |
| `CreateTicketFromMessage/` | Message Extension (action): "Create a ticket from this message" | `ITicketCommands.Create` |
| `SearchTickets/` | Message Extension (search): finds tickets, inserts a card into the conversation | `ITicketQueries.Search` |
| `LinkUnfurl/` | Message Extension (link unfurling): paste an HRM link → shows the ticket card | `ITicketQueries.Get` |
| `NotifyTicketAssigned/` | Proactive message when an integration event occurs | `ITeamsNotifier` |

Tab (trang cá nhân “Ticket của tôi”, trang tạo ticket) là trang React trong `hrm-web` (`modules/tickets/features/teams-tab`), gọi `/api/v1` bằng token SSO của Teams.
