import { addWorkingDays, atTime, fmtDate, fmtTime, fromIso } from "@/lib/dates"
import { computeTimeStatus, type TimeInfo } from "@/lib/time-status"
import type { ProcessConfig } from "@/features/process-engine/config"
import type { Outcome, OwnerState, Process, Step } from "@/features/process-engine/types"

export const anchorOf = (p: Process) => fromIso(p.anchorDate)
export const stepDate = (p: Process, s: Step) => addWorkingDays(anchorOf(p), s.offset)

/** Step deadline: the end time if set, the due time for deadline tasks, 17:30 for the profile step. */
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

/** Publish checks (BR-ONB-16, BR-OFB-19). */
export function publishErrors(p: Process, cfg: ProcessConfig): string[] {
  const e: string[] = []
  if (!p.people.length) e.push(`There are no ${cfg.personNoun} yet.`)
  p.people.forEach((x) => {
    const miss = [!x.name && "full name", !x.title && "job title", !x.dept && "department"].filter(Boolean)
    if (miss.length) e.push(`${x.name || "One " + cfg.personNoun} is missing ${miss.join(", ")}.`)
  })
  p.steps.forEach((s) => {
    if (s.kind === "people") return
    if (!s.place) e.push(`Steps "${s.title}" has no location.`)
    if (s.owner?.state === "declined") e.push(`Steps "${s.title}" was ${s.owner.person} declined; choose someone else.`)
  })
  return [...e, ...(cfg.extraPublishChecks?.(p) ?? [])]
}

export const nowText = (cfg: ProcessConfig) => `${fmtDate(cfg.clock)} ${fmtTime(new Date())}`

export const availability = (cfg: ProcessConfig, name: string) =>
  cfg.busy[name] ? { free: false, text: cfg.busy[name] } : { free: true, text: "Available in the step’s time slot" }
