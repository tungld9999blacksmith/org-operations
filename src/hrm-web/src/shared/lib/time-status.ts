import { addWorkingDays } from "@/shared/lib/dates"

/**
 * Time status (BR-ONB-20, BR-OFB-17). In the V1 target the backend calculates and returns it; `timeStatus`;
 * the prototype calculates it on the client with the demo clock as a simulation.
 */
export type TimeStatus = "ON_TRACK" | "DUE_SOON" | "OVERDUE" | "DONE_ON_TIME" | "DONE_LATE"

export type TimeInfo = { status: TimeStatus; dueAt: Date; remainingMs: number }

/** Threshold for "Due soon" proposed, waiting for HR: 1 working day (deadline tasks) or 2 hours (timed tasks). */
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

/** "45 minutes", "3 hours", "2 days". */
export function durationText(ms: number): string {
  const h = Math.abs(ms) / 36e5
  if (h < 1) return `${Math.max(1, Math.round(h * 60))} minutes`
  if (h < 20) return `${Math.round(h)} hours`
  return `${Math.max(1, Math.round(h / 24))} days`
}

export const TIME_STATUS_LABEL: Record<TimeStatus, string> = {
  ON_TRACK: "On time",
  DUE_SOON: "Due soon",
  OVERDUE: "Overdue",
  DONE_ON_TIME: "Done on time",
  DONE_LATE: "Done late",
}
