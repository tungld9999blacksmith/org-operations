import type * as React from "react"

/** Trạng thái việc trên màn theo dõi chung. "ton" = ghi khoản tồn (chỉ offboarding, clearance). */
export type TrackState = "chua" | "danglam" | "cho" | "xong" | "na" | "ton"
export type Channel = "chung" | "noibo"

export type TrackTask = {
  code: string
  ph: number
  name: string
  own: string
  /** "dd/mm" (năm mặc định 2026) hoặc "dd/mm/yyyy"; hạn 17:30 ngày đó. */
  due: string
  st: TrackState
  pct?: number
  /** Nhãn hiển thị cho người được onboard/offboard; null = ẩn với họ. */
  nv: string | null
  /** Việc nhạy cảm (công nợ, quyết toán, exit interview): chỉ vai trò priv và bên phụ trách. */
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
  /** Khoá vai trò của người được onboard/offboard ("nv"). */
  subject: string
  hr: string
  clock: Date
  /** Đồng hồ demo cho thời điểm ghi log: ngày và phút bắt đầu. */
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
  /** Tiêu đề nhóm "việc của bên khác" khi người được onboard/offboard xem. */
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
