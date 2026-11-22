import { AlertTriangle, Check, Pencil, RefreshCw, type LucideIcon } from "lucide-react"

import type { BadgeTone } from "@/shared/components/status-badge"
import type { ProcessStatus } from "@/shared/process-engine/types"

export const PROCESS_STATUS: Record<ProcessStatus, { tone: BadgeTone; icon: LucideIcon; label: string }> = {
  draft: { tone: "draft", icon: Pencil, label: "Nháp" },
  running: { tone: "processing", icon: RefreshCw, label: "Đang chạy" },
  done: { tone: "done", icon: Check, label: "Hoàn tất" },
  issue: { tone: "returned", icon: AlertTriangle, label: "Đóng có tồn đọng" },
}
