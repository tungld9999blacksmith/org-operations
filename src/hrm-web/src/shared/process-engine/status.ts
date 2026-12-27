import { AlertTriangle, Check, Pencil, RefreshCw, type LucideIcon } from "lucide-react"

import type { BadgeTone } from "@/shared/components/status-badge"
import type { ProcessStatus } from "@/shared/process-engine/types"

export const PROCESS_STATUS: Record<ProcessStatus, { tone: BadgeTone; icon: LucideIcon; label: string }> = {
  draft: { tone: "draft", icon: Pencil, label: "Draft" },
  running: { tone: "processing", icon: RefreshCw, label: "Running" },
  done: { tone: "done", icon: Check, label: "Completed" },
  issue: { tone: "returned", icon: AlertTriangle, label: "Closed with open items" },
}
