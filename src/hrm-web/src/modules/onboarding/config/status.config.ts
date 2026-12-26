import { Check, Circle, Clock, Pencil, RefreshCw, RotateCcw, Users, X, type LucideIcon } from "lucide-react"

import type { BadgeTone } from "@/shared/components/status-badge"
import type { CaseState, DocState, TaskState } from "@/modules/onboarding/mocks/case.data"

type S = { tone: BadgeTone; icon: LucideIcon; label: string }

export const CASE_STATE: Record<CaseState, S> = {
  nhap: { tone: "draft", icon: Pencil, label: "Draft" },
  chuanbi: { tone: "processing", icon: RefreshCw, label: "Preparing" },
  sansang: { tone: "approved", icon: Check, label: "Ready for day one" },
  hoinhap: { tone: "processing", icon: Users, label: "Integrating" },
  dong: { tone: "done", icon: Check, label: "Closed" },
  huy: { tone: "new", icon: X, label: "Cancelled" },
}

export const TASK_STATE: Record<TaskState, S> = {
  chua: { tone: "draft", icon: Circle, label: "Not started" },
  danglam: { tone: "processing", icon: RefreshCw, label: "In progress" },
  cho: { tone: "pending", icon: Clock, label: "Waiting for confirmation" },
  xong: { tone: "done", icon: Check, label: "Complete" },
  na: { tone: "new", icon: X, label: "Not applicable" },
}

export const DOC_STATE: Record<DocState, S> = {
  chua: { tone: "draft", icon: Circle, label: "Not submitted" },
  nop: { tone: "pending", icon: Clock, label: "Waiting for review" },
  bs: { tone: "returned", icon: RotateCcw, label: "More information needed" },
  no: { tone: "new", icon: Clock, label: "Submit later" },
  ok: { tone: "approved", icon: Check, label: "Accepted" },
  goc: { tone: "done", icon: Check, label: "Original verified" },
}
