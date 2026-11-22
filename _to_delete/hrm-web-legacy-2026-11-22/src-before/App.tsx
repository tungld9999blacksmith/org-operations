import { RouterProvider } from "react-router-dom"

import { ToastProvider } from "@/components/hrm/toast"
import { router } from "@/app/router"

/** HRM web: module Onboarding và Offboarding (dữ liệu mẫu, khớp prototype ver-2). */
export default function App() {
  return (
    <ToastProvider>
      <RouterProvider router={router} />
    </ToastProvider>
  )
}
