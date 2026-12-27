import { http } from "@/shared/api/http-client"
import type { CreateProcessBody, ProcessDetailResponse, ProcessPageResponse, ProcessStatus } from "@/shared/api/generated/api-models"

/** listProcesses: paged list, optionally filtered by status. */
export const listProcesses = (status?: ProcessStatus, page = 1, pageSize = 50) => {
  const query = new URLSearchParams({ page: String(page), pageSize: String(pageSize) })
  if (status) query.set("status", status)
  return http<ProcessPageResponse>(`/onboarding/processes?${query}`)
}

/** getProcess: the full Draft/Running process with people, steps and preparation tasks. */
export const getProcess = (processId: string) => http<ProcessDetailResponse>(`/onboarding/processes/${encodeURIComponent(processId)}`)

/** createProcess: with templateId, steps come from the template version in force today (BR-ONB-02). */
export const createProcess = (body: CreateProcessBody) =>
  http<ProcessDetailResponse>("/onboarding/processes", { method: "POST", body })

export type {
  CreateProcessBody,
  PrepAssigneeType,
  ProcessDetailResponse,
  ProcessStatus,
  ProcessSummaryResponse,
  ProcessType,
} from "@/shared/api/generated/api-models"
