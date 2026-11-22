import * as React from "react"
import { QueryClient, QueryClientProvider } from "@tanstack/react-query"

import { ToastProvider } from "@/shared/components/toast"

/** Provider dùng chung toàn app đặt ở một chỗ: TanStack Query (dữ liệu server), toast. */
const queryClient = new QueryClient({
  defaultOptions: {
    queries: { retry: 2, staleTime: 30_000, refetchOnWindowFocus: false },
    mutations: { retry: false },
  },
})

export function AppProviders({ children }: { children: React.ReactNode }) {
  return (
    <QueryClientProvider client={queryClient}>
      <ToastProvider>{children}</ToastProvider>
    </QueryClientProvider>
  )
}
