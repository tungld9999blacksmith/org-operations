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
  /** Hiện "còn 3 giờ" / "trễ 1 ngày" sau nhãn. */
  showRemaining?: boolean
  /** Nhãn thay cho người không có quyền xem chi tiết (ví dụ "Đang chậm" với người nghỉ). */
  overdueLabel?: string
}

export function TimeStatusBadge({ info, showRemaining = false, overdueLabel }: Props) {
  const [tone, Icon] = MAP[info.status]
  const label = info.status === "OVERDUE" && overdueLabel ? overdueLabel : TIME_STATUS_LABEL[info.status]
  const extra =
    showRemaining && !info.status.startsWith("DONE")
      ? ` · ${info.remainingMs < 0 ? "trễ" : "còn"} ${durationText(info.remainingMs)}`
      : ""
  return (
    <StatusBadge tone={overdueLabel && info.status === "OVERDUE" ? "pending" : tone} icon={Icon}>
      {label}
      {extra}
    </StatusBadge>
  )
}
