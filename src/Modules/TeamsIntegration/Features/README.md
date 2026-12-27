# Features

Each Teams interaction is a slice that calls TicketManagement through Interfaces:

| Slice | Teams channel | Calls |
|---|---|---|
| `CreateTicketFromChat/` | Chat Bot: natural conversation → agent (Assistant) extracts fields → pre-filled Adaptive Card → the user confirms | `ITicketCommands.Create` |
| `SubmitTicketCard/` | Adaptive Card `Action.Execute` (Universal Actions): submit the form, accept / decline the ticket directly on the card | `Create`, `Accept`, `Decline` |
| `CreateTicketFromMessage/` | Message Extension (action): "Create a ticket from this message" | `ITicketCommands.Create` |
| `SearchTickets/` | Message Extension (search): finds tickets, inserts a card into the conversation | `ITicketQueries.Search` |
| `LinkUnfurl/` | Message Extension (link unfurling): paste an HRM link → shows the ticket card | `ITicketQueries.Get` |
| `NotifyTicketAssigned/` | Proactive message when an integration event occurs | `ITeamsNotifier` |

The Tab (personal page “My tickets”, ticket creation page) is a React page in `hrm-web` (`modules/tickets/features/teams-tab`), which calls `/api/v1` with the Teams SSO token.
