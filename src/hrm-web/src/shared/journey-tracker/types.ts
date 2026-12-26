import type * as React from "react"

/** Task status on the shared tracking screen. "ton" = record an outstanding item (offboarding clearance only). */
export type TrackState = "chua" | "danglam" | "cho" | "xong" | "na" | "ton"
export type Channel = "chung" | "noibo"

export type TrackTask = {
  code: string
  ph: number
  name: string
  own: string
  /** "dd/mm" (default year 2026) or "dd/mm/yyyy"; due 17:30 that day. */
  due: string
  st: TrackState
  pct?: number
  /** Label shown to the person being onboarded/offboarded; null = hidden from them. */
  nv: string | null
  /** Sensitive task (debts, final settlement, exit interview): only priv roles and the party in charge. */
  priv?: boolean
  res?: string | null
  resPriv?: boolean
}
export type Participant = { name: string; role: string; ini: string }
export type TrackRole = { ch: Channel[]; priv: boolean }
export type TrackMsg = { ch: Channel; who: string; t: string; ph: number; task?: string | null; q?: boolean; priv?: boolean; txt: string }
export type Phase = { k: number; name: string; date: string }
export type PinField = { key: string; label: string; strong?: boolean; required?: boolean }
export type Pin = Record<string, string> & { ver: string; upd: string; ack: string }
export type ResultInput =
  | { kind: "txt"; label: string; value?: string }
  | { kind: "sel"; label: string; options: string[] }
  | { kind: "clearance"; label: string; value: string }
export type AiTip = { text: string; draft?: string; task?: string; ch?: Channel; label?: string; link?: string }

export type TrackerContext = { role: string; tasks: TrackTask[]; msgs: TrackMsg[]; pin: Pin; unansweredCount: number; visible: TrackTask[] }

export type TrackerConfig = {
  id: string
  /** Role key of the person being onboarded/offboarded ("nv"). */
  subject: string
  hr: string
  clock: Date
  /** Demo clock for log timestamps: date and starting minute. */
  logDay: string
  logStartMinutes: number
  P: Record<string, Participant>
  ROLE: Record<string, TrackRole>
  phases: Phase[]
  tasks: () => TrackTask[]
  messages: () => TrackMsg[]
  seen: Record<Channel, number>
  pin: () => Pin
  pinTitle: string
  pinFields: PinField[]
  pinNote: string
  pinPhase: number
  title: (subjectView: boolean) => string
  description: (subjectView: boolean) => string
  status: React.ReactNode
  tag: (pin: Pin) => string
  groupOf: (own: string) => string
  /** Title of the group "tasks of other parties" when viewed by the person being onboarded/offboarded. */
  othersHeading: string
  othersWho: (p: Participant) => string
  subjectDoingLabel: string
  readyText: string
  actions: (t: TrackTask) => { update: boolean; doneLabel: string; note?: string }
  results: Record<string, ResultInput>
  chNote: Record<Channel, string>
  placeholder: Record<Channel, string>
  privacyNote?: string
  aiTip: (ctx: TrackerContext) => AiTip | null
  countdown?: (ctx: TrackerContext) => React.ReactNode
  updateDefault?: Record<string, string>
  initialPhase: number
}
