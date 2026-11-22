import type { RouteObject } from "react-router-dom"

/** Route module Tickets (khớp HRM.TicketManagement): hộp ticket back-office dùng chung Onboarding/Offboarding. */
export const ticketRoutes: RouteObject[] = [
  { path: "tickets", lazy: async () => ({ Component: (await import("./features/inbox/presentation/ticket-inbox-page")).TicketInboxPage }) },
]
