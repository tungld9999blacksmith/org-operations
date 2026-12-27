# Teams application package — HRM Ticket

Teams installation package for the ticket channel (ADR-022). Variables `${{...}}` are replaced by the Microsoft 365 Agents Toolkit (formerly Teams Toolkit) when packaging.

| Component | Where in the system |
|---|---|
| Chat Bot | `hrm-api` endpoint `/api/messages` (module `TeamsIntegration`, Microsoft 365 Agents SDK), registered through Azure Bot Service |
| Message Extension (search, create from message, unfurl link) | Same bot, slice `SearchTickets`, `CreateTicketFromMessage`, `LinkUnfurl` |
| Adaptive Card (Universal Actions `Action.Execute`) | Templates in `TeamsIntegration/Common/Cards`, handled in slice `SubmitTicketCard` |
| Personal tab | React page `hrm-web` route `/teams/tickets`, SSO with `@microsoft/teams-js` + token on-behalf-of |

To prepare (owned by IT, together with the IdP decision ADR-016):

1. App registration Entra ID cho Tab SSO (`AAD_APP_CLIENT_ID`) and for the Bot (`BOT_ID`), in the same tenant as the HRM IdP.
2. Azure Bot resource pointing to `https://<host>/api/messages`, with the Microsoft Teams channel enabled.
3. Icon `color.png` (192×192) and `outline.png` (32×32, transparent) placed next to `manifest.json`.
4. Development: Dev Tunnels so Teams can call the local machine.
