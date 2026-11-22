import { RouterProvider } from "react-router-dom"

import { AppProviders } from "@/app/providers"
import { router } from "@/app/router"

/** HRM web. Cấu trúc: app (khởi động) · config · shared · layout · modules (khớp Modules/ của backend). */
export function App() {
  return (
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>
  )
}
