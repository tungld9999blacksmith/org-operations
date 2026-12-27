import { createBrowserRouter, Navigate } from "react-router-dom"

import { AppShell } from "@/layout/shell/app-shell"
import { offboardingRoutes } from "@/modules/offboarding/routes"
import { onboardingRoutes } from "@/modules/onboarding/routes"
import { ticketRoutes } from "@/modules/tickets/routes"

/**
 * Root routes. Each module declares its own routes in `modules/<module>/routes.ts` (lazy-load).
 * Screen codes (P-ONB-xx, P-OFB-xx) follow docs/04-information-architecture.md of each module.
 */
export const router = createBrowserRouter([
  {
    element: <AppShell />,
    children: [
      { index: true, element: <Navigate to="/onboarding" replace /> },
      ...onboardingRoutes,
      ...offboardingRoutes,
      ...ticketRoutes,
      { path: "*", element: <Navigate to="/onboarding" replace /> },
    ],
  },
])
