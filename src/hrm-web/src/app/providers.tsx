import * as React from "react"
import { QueryClient, QueryClientProvider } from "@tanstack/react-query"

import { ToastProvider } from "@/shared/components/toast"

/** App-wide providers in one place: TanStack Query (server data), toast. */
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
