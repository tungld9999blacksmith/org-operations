import { addWorkingDays, atTime, fmtDate, fmtTime, fromIso } from "@/shared/lib/dates"
import { computeTimeStatus, type TimeInfo } from "@/shared/lib/time-status"
import type { ProcessConfig } from "@/shared/process-engine/config"
import type { Outcome, OwnerState, Process, Step } from "@/shared/process-engine/types"

export const anchorOf = (p: Process) => fromIso(p.anchorDate)
export const stepDate = (p: Process, s: Step) => addWorkingDays(anchorOf(p), s.offset)

/** Hạn của chặng: giờ kết thúc nếu có giờ, giờ hạn nếu là việc có hạn, 17:30 với chặng hồ sơ. */
export function stepDueAt(p: Process, s: Step): Date {
  const d = stepDate(p, s)
  if (s.kind === "people") return atTime(d, "17:30")
  return atTime(d, s.deadlineOnly ? s.start : s.end || s.start)
}

export const outcomeDone = (p: Process, o: Outcome, cfg: ProcessConfig) =>
  o.who === cfg.peopleLabel ? p.people.length > 0 && p.people.every((x) => o.acks[x.id]) : !!o.done

export const stepDone = (p: Process, s: Step, cfg: ProcessConfig) => s.outcomes.length > 0 && s.outcomes.every((o) => outcomeDone(p, o, cfg))

const parseAt = (t: string) => {
  const m = /(\d{2})\/(\d{2})\/(\d{4})(?: (\d{2}):(\d{2}))?/.exec(t)
  return m ? new Date(+m[3], +m[2] - 1, +m[1], +(m[4] || 0), +(m[5] || 0)) : null
}

export function stepTime(p: Process, s: Step, cfg: ProcessConfig): TimeInfo {
  const done = stepDone(p, s, cfg)
  let last: Date | null = null
  if (done)
    s.outcomes.forEach((o) =>
      [o.done?.at, ...Object.values(o.acks).map((a) => a.at)].forEach((t) => {
        const d = t ? parseAt(t) : null
        if (d && (!last || d > last)) last = d
      }),
    )
  return computeTimeStatus(stepDueAt(p, s), cfg.clock, { done, doneAt: last, timed: !(s.deadlineOnly || s.kind === "people") })
}

export const prepTime = (p: Process, offset: number, done: boolean, cfg: ProcessConfig) =>
  computeTimeStatus(atTime(addWorkingDays(anchorOf(p), offset), "17:30"), cfg.clock, { done })

export const lateSteps = (p: Process, cfg: ProcessConfig) => p.steps.filter((s) => stepTime(p, s, cfg).status === "OVERDUE")

export type OwnerLevel = "ok" | "wait" | "warn"
const OK: OwnerState[] = ["accepted", "deptAssigned"]
export function ownerLevel(p: Process, s: Step): OwnerLevel {
  if (s.kind === "people") return !p.people.length || p.people.some((x) => !x.title || !x.dept) ? "warn" : "ok"
  const o = s.owner
  if (!o) return "ok"
  return OK.includes(o.state) ? "ok" : o.state === "pending" || o.state === "sent" ? "wait" : "warn"
}

export function ticketStats(p: Process) {
  const owned = p.steps.filter((s) => s.owner)
  return { ok: owned.filter((s) => OK.includes(s.owner!.state)).length, total: owned.length }
}

export const sortedSteps = (p: Process) =>
  [...p.steps].sort((a, b) => (a.kind === "people" ? -1 : b.kind === "people" ? 1 : a.offset - b.offset || (a.start || "").localeCompare(b.start || "")))

/** Kiểm tra phát hành (BR-ONB-16, BR-OFB-19). */
export function publishErrors(p: Process, cfg: ProcessConfig): string[] {
  const e: string[] = []
  if (!p.people.length) e.push(`Chưa có ${cfg.personNoun} nào.`)
  p.people.forEach((x) => {
    const miss = [!x.name && "họ tên", !x.title && "chức danh", !x.dept && "phòng ban"].filter(Boolean)
    if (miss.length) e.push(`${x.name || "Một " + cfg.personNoun} thiếu ${miss.join(", ")}.`)
  })
  p.steps.forEach((s) => {
    if (s.kind === "people") return
    if (!s.place) e.push(`Chặng "${s.title}" chưa có địa điểm.`)
    if (s.owner?.state === "declined") e.push(`Chặng "${s.title}" đang bị ${s.owner.person} từ chối; chọn người khác.`)
  })
  return [...e, ...(cfg.extraPublishChecks?.(p) ?? [])]
}

export const nowText = (cfg: ProcessConfig) => `${fmtDate(cfg.clock)} ${fmtTime(new Date())}`

export const availability = (cfg: ProcessConfig, name: string) =>
  cfg.busy[name] ? { free: false, text: cfg.busy[name] } : { free: true, text: "Rảnh trong khung giờ của chặng" }
