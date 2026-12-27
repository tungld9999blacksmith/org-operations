# Dynamic ticket flow · UI prototype v3.3

Based on the specification `dynamic-ticket-config-v3.3-spec.md`. Open `index.html` (or `00-ticket-types.html`).

| File | Screen |
|---|---|
| `00-ticket-types.html` | Ticket type list |
| `01-versions.html` | Version list: Draft, Running, Old, Archived. Only a Draft can be edited |
| `02-source.html` | Step 1: Ticket sources (Employee creates their own, on behalf, API, Webhook), creation constraints, test creation |
| `03-actors.html` | Step 2: Actors; Lambda Rule Actor (expression tree, test run) or C# Method; return type; Action APIs by owner |
| `04-form.html` | Step 3: Basic information, Read API, drag-and-drop Shared form, field configuration drawer, JSON |
| `05-notify.html` | Step 4: Channels, hooks, subscriptions, sensors |
| `06-flow.html` | Step 5: properties column with 3 tabs (Overview, Work form with a form builder drawer, Branching in the UI or C# code); node aliases; named edges; continue condition |
| `07-simulate.html` | Step 6: Simulation: task fields and the Submit button, action buttons with confirmation, step counter, latest and historical context |
| `08-review-publish.html` | Step 7: Review, checks C1–C22, publish |
| `09-connectors.html` | Management of Input APIs, Action APIs (with owner: System, role, person), MCP, inbound tokens |
