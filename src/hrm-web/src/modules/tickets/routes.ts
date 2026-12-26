import type { RouteObject } from "react-router-dom"

/** Tickets module routes (matching HRM.TicketManagement): back-office ticket inbox shared by Onboarding/Offboarding. */
export const ticketRoutes: RouteObject[] = [
  { path: "tickets", lazy: async () => ({ Component: (await import("./features/inbox/presentation/ticket-inbox-page")).TicketInboxPage }) },
]
