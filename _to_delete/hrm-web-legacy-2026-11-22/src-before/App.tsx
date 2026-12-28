import { RouterProvider } from "react-router-dom"

import { ToastProvider } from "@/components/hrm/toast"
import { router } from "@/app/router"

/** HRM web: Onboarding and Offboarding modules (sample data, matches prototype ver-2). */
export default function App() {
  return (
    <ToastProvider>
      <RouterProvider router={router} />
    </ToastProvider>
  )
}
