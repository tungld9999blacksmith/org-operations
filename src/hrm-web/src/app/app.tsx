import { RouterProvider } from "react-router-dom"

import { AppProviders } from "@/app/providers"
import { router } from "@/app/router"

/** HRM web. Structure: app (startup) · config · shared · layout · modules (matches Modules/ of the backend). */
export function App() {
  return (
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>
  )
}
