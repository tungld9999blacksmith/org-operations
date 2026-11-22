import { createBrowserRouter, Navigate } from "react-router-dom"

import { AppShell } from "@/layout/shell/app-shell"
import { offboardingRoutes } from "@/modules/offboarding/routes"
import { onboardingRoutes } from "@/modules/onboarding/routes"
import { ticketRoutes } from "@/modules/tickets/routes"

/**
 * Tuyến gốc. Mỗi module khai báo route của mình trong `modules/<module>/routes.ts` (lazy-load).
 * Mã màn (P-ONB-xx, P-OFB-xx) theo docs/04-information-architecture.md của từng module.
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
