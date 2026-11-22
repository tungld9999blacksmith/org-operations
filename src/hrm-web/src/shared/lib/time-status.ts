import { addWorkingDays } from "@/shared/lib/dates"

/**
 * Trạng thái thời gian (BR-ONB-20, BR-OFB-17). Ở mục tiêu V1 do backend tính và trả về `timeStatus`;
 * prototype tính ở client theo đồng hồ demo để mô phỏng.
 */
export type TimeStatus = "ON_TRACK" | "DUE_SOON" | "OVERDUE" | "DONE_ON_TIME" | "DONE_LATE"

export type TimeInfo = { status: TimeStatus; dueAt: Date; remainingMs: number }

/** Ngưỡng "Sắp đến hạn" đề xuất, chờ HR chốt: 1 ngày làm việc (việc có hạn) hoặc 2 giờ (việc có giờ). */
export const SOON_WORKING_DAYS = 1
export const SOON_HOURS = 2

const dayOnly = (d: Date) => new Date(d.getFullYear(), d.getMonth(), d.getDate())

export function computeTimeStatus(dueAt: Date, now: Date, opts: { done: boolean; doneAt?: Date | null; timed?: boolean }): TimeInfo {
  const remainingMs = dueAt.getTime() - now.getTime()
  if (opts.done) {
    const late = !!opts.doneAt && opts.doneAt > dueAt
    return { status: late ? "DONE_LATE" : "DONE_ON_TIME", dueAt, remainingMs }
  }
  if (remainingMs < 0) return { status: "OVERDUE", dueAt, remainingMs }
  const soon = opts.timed
    ? remainingMs <= SOON_HOURS * 36e5
    : dayOnly(dueAt) <= addWorkingDays(dayOnly(now), SOON_WORKING_DAYS)
  return { status: soon ? "DUE_SOON" : "ON_TRACK", dueAt, remainingMs }
}

/** "45 phút", "3 giờ", "2 ngày". */
export function durationText(ms: number): string {
  const h = Math.abs(ms) / 36e5
  if (h < 1) return `${Math.max(1, Math.round(h * 60))} phút`
  if (h < 20) return `${Math.round(h)} giờ`
  return `${Math.max(1, Math.round(h / 24))} ngày`
}

export const TIME_STATUS_LABEL: Record<TimeStatus, string> = {
  ON_TRACK: "Đúng hạn",
  DUE_SOON: "Sắp đến hạn",
  OVERDUE: "Quá hạn",
  DONE_ON_TIME: "Xong đúng hạn",
  DONE_LATE: "Xong trễ",
}
