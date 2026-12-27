import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import { API_CONFIG } from "@/config/api.config"
import type { CreateProcessBody, ProcessStatus } from "@/modules/onboarding/api/processes.api"
import { createProcess, getProcess, listProcesses } from "@/modules/onboarding/api/processes.api"

const KEY = ["onboarding", "processes"] as const

export const isHttpMode = API_CONFIG.mode === "http"

export function useProcessesQuery(status?: ProcessStatus) {
  return useQuery({ queryKey: [...KEY, "list", status ?? "all"], queryFn: () => listProcesses(status), enabled: isHttpMode })
}

export function useProcessQuery(processId: string | undefined) {
  return useQuery({
    queryKey: [...KEY, "detail", processId],
    queryFn: () => getProcess(processId!),
    enabled: isHttpMode && !!processId,
  })
}

export function useCreateProcessMutation() {
  const client = useQueryClient()
  return useMutation({
    mutationFn: (body: CreateProcessBody) => createProcess(body),
    onSuccess: () => client.invalidateQueries({ queryKey: KEY }),
  })
}
