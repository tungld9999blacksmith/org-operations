import type { PrepAssigneeType, ProcessDetailResponse, ProcessStatus as ApiProcessStatus, ProcessType as ApiProcessType } from "@/modules/onboarding/api/processes.api"
import type { Process, ProcessStatus, ProcessType } from "@/shared/process-engine/types"
import { fmtDate, fmtTime } from "@/shared/lib/dates"

// Maps API responses to the shared process-engine model used by the prototype screens.
// Fields the API does not have yet (owners, outcomes, tickets, library) stay empty.

export const STATUS_FROM_API: Record<ApiProcessStatus, ProcessStatus> = { DRAFT: "draft", RUNNING: "running", DONE: "done" }
export const STATUS_TO_API: Record<Exclude<ProcessStatus, "issue">, ApiProcessStatus> = { draft: "DRAFT", running: "RUNNING", done: "DONE" }
export const TYPE_FROM_API: Record<ApiProcessType, ProcessType> = { SINGLE: "single", BATCH: "multi" }
export const TYPE_TO_API: Record<ProcessType, ApiProcessType> = { single: "SINGLE", multi: "BATCH" }

const ASSIGNEE_LABEL: Record<PrepAssigneeType, string> = { HR: "Phòng Nhân sự", USER: "Người được giao", DEPT: "Phòng ban", NEW_HIRE: "Người mới" }

/** "dd/mm/yyyy HH:mm" in local time, as the prototype shows it. */
export const fmtDateTime = (iso: string) => {
  const d = new Date(iso)
  return `${fmtDate(d)} ${fmtTime(d)}`
}

export function toProcess(detail: ProcessDetailResponse): Process {
  return {
    id: String(detail.id),
    name: detail.name,
    type: TYPE_FROM_API[detail.type],
    anchorDate: detail.startDate,
    status: STATUS_FROM_API[detail.status],
    updatedAt: fmtDateTime(detail.updatedAt),
    people: detail.people
      .filter((p) => p.status === "ACTIVE")
      .map((p) => ({
        id: String(p.id),
        name: p.fullName,
        title: p.jobTitle ?? "",
        dept: p.departmentId != null ? `Phòng ban #${p.departmentId}` : "",
        manager: "",
        source: p.source,
        email: p.email ?? undefined,
      })),
    steps: [
      // The editor expects the new-hire list as the first pseudo-step, as in the mock data.
      { id: "s-people", kind: "people", title: "Hồ sơ người mới", offset: -10, start: "", end: "", deadlineOnly: false, place: "", personAction: "", owner: null, docs: [], variant: null, values: {}, outcomes: [] },
      ...detail.steps.map((s) => ({
        id: String(s.id),
        title: s.title,
        offset: Number(s.dayOffset),
        start: s.startTime ?? "",
        end: s.endTime ?? "",
        deadlineOnly: s.deadlineOnly,
        place: s.location ?? "",
        personAction: s.newHireAction ?? "",
        owner: null,
        docs: [],
        variant: null,
        values: {},
        outcomes: [],
      })),
    ],
    prep: detail.prepTasks.map((t) => ({
      id: String(t.id),
      text: t.text,
      done: t.done,
      who: t.assigneeRef ?? ASSIGNEE_LABEL[t.assigneeType],
      offset: 0,
      stepId: t.stepId != null ? String(t.stepId) : null,
      notes: [],
      docs: [],
    })),
    library: [],
    exported: [],
  }
}
