import type { AssistantReply } from "@/shared/components/assistant-chat"
import type { Update } from "@/shared/process-engine/mutations"
import type { Member, Person, PrepTask, Process, Step, TicketTemplate, VariantDef } from "@/shared/process-engine/types"

export type IntakeKind = "system" | "excel" | "ocr" | "paste"
export type IntakeRow = { name: string; title: string; dept: string; manager?: string; source: string; hint?: string; extra?: Record<string, string> }
/** Sample intake results; replace them with the intake API when it exists. */
export type IntakeSamples = {
  system: { text: string; rows: IntakeRow[] }
  excel: IntakeRow[]
  ocr: { file: string; text: string; rows: IntakeRow[] }
  paste: string
}

/** What an assistant answer may do to the plan, only after the user clicks. */
export type AssistantContext = {
  update: Update
  openStep: (id: string) => void
  copy: (text: string) => void
  saveExport: (name: string, body: string) => void
}
export type AgentDraft = { text: string; subtasks?: string[] }

/** Cấu hình để một engine phục vụ cả Onboarding (mốc D0) và Offboarding (mốc LWD). */
export type ProcessConfig = {
  module: "onboarding" | "offboarding"
  /** "Ngày đi làm" / "Ngày làm việc cuối" */
  anchorLabel: string
  /** "D" / "LWD" */
  anchorShort: string
  /** Nhãn nhóm người trong process, cũng là giá trị `who` của kết quả giao cho họ. */
  peopleLabel: string
  /** "người mới" / "người nghỉ" (viết thường, dùng trong câu). */
  personNoun: string
  hrName: string
  /** Đồng hồ demo của prototype; mục tiêu V1 dùng giờ máy chủ. */
  clock: Date
  members: Member[]
  ownerDepts: string[]
  busy: Record<string, string>
  variants: Record<string, VariantDef>
  ticketTemplates: TicketTemplate[]
  dayOptions: number[]
  /** Nhóm chặng trên stepper. */
  groupOf: (step: Step, anchor: Date) => string
  listPath: string
  /** Departments of the people in the process (not the owner departments). */
  peopleDepts: string[]
  intakeSources: { kind: IntakeKind; label: string }[]
  intakeSamples: IntakeSamples
  assistantSuggestions: string[]
  peopleStepTitle: string
  /** Kiểm tra thêm khi phát hành (ngoài quy tắc chung). */
  extraPublishChecks?: (p: Process) => string[]
  personFields?: { key: string; label: string; options?: string[]; section?: "basic" | "contact"; placeholder?: string }[]
  assistant: (p: Process, q: string, ctx: AssistantContext) => AssistantReply
  /** Module specific agent drafts for preparation tasks; return null to use the common draft. */
  agentDraft?: (p: Process, task: PrepTask, cmd: string, prompt: string) => AgentDraft | null
  /** Mô tả ngắn đầu danh sách người (ví dụ thời hạn báo trước). */
  personSummary?: (person: Person, process: Process) => string | null
}
