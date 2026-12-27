import { AlertTriangle, CalendarDays, Check, Clock } from "lucide-react"

import { StatusBadge, type BadgeTone } from "@/shared/components/status-badge"
import { durationText, TIME_STATUS_LABEL, type TimeInfo, type TimeStatus } from "@/shared/lib/time-status"

const MAP: Record<TimeStatus, [BadgeTone, typeof Check]> = {
  ON_TRACK: ["draft", CalendarDays],
  DUE_SOON: ["pending", Clock],
  OVERDUE: ["overdue", AlertTriangle],
  DONE_ON_TIME: ["done", Check],
  DONE_LATE: ["returned", Check],
}

type Props = {
  info: TimeInfo
  /** Shows "3 hours left" / "1 day late" after the label. */
  showRemaining?: boolean
  /** Replacement label for people who cannot view details (for example "Delayed" for the leaver). */
  overdueLabel?: string
}

export function TimeStatusBadge({ info, showRemaining = false, overdueLabel }: Props) {
  const [tone, Icon] = MAP[info.status]
  const label = info.status === "OVERDUE" && overdueLabel ? overdueLabel : TIME_STATUS_LABEL[info.status]
  const extra =
    showRemaining && !info.status.startsWith("DONE")
      ? ` · ${info.remainingMs < 0 ? "late by" : "left:"} ${durationText(info.remainingMs)}`
      : ""
  return (
    <StatusBadge tone={overdueLabel && info.status === "OVERDUE" ? "pending" : tone} icon={Icon}>
      {label}
      {extra}
    </StatusBadge>
  )
}
