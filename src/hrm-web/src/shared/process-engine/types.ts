/**
 * Mô hình dữ liệu của engine process dùng chung cho Onboarding và Offboarding (ADR-009).
 * Mốc thời gian (anchor) là D0 với onboarding, LWD với offboarding; mọi hạn tính theo ngày làm việc so với mốc.
 */

export type ProcessStatus = "draft" | "running" | "done" | "issue"
export type ProcessType = "single" | "multi"

export type Person = {
  id: string
  name: string
  title: string
  dept: string
  manager: string
  buddy?: string
  source: string
  phone?: string
  email?: string
  /** Thông tin riêng của module (ví dụ loại hợp đồng, ngày nộp đơn với offboarding). */
  extra?: Record<string, string>
}

export type OwnerState = "none" | "sent" | "deptAssigned" | "pending" | "accepted" | "declined"

export type Owner = {
  mode: "dept" | "person"
  dept: string
  person?: string
  state: OwnerState
  reason?: string
}

export type DoneMark = { by: string; role: string; at: string; onBehalf?: boolean }

export type Outcome = {
  id: string
  text: string
  /** Bên được giao: tên người, phòng ban, hoặc nhãn nhóm người (Người mới / Người nghỉ). */
  who: string
  done: DoneMark | null
  /** Xác nhận theo từng người khi `who` là nhóm người của process. */
  acks: Record<string, { by: string; at: string }>
}

export type TicketInfo = {
  id: string
  title: string
  description: string
  to: string
  withEmail: boolean
  by: string
}

export type Step = {
  id: string
  kind?: "people"
  title: string
  /** Số ngày làm việc so với mốc. */
  offset: number
  start: string
  end: string
  deadlineOnly: boolean
  place: string
  personAction: string
  owner: Owner | null
  docs: string[]
  variant: string | null
  values: Record<string, Record<string, string>>
  outcomes: Outcome[]
  ticket?: TicketInfo
}

export type PrepNote = {
  who: string
  at: string
  text: string
  /** Set on an agent draft: it only counts after a person applies it (`done`). */
  ai?: { cmd: string; subtasks?: string[]; done?: string }
}

export type PrepTask = {
  id: string
  text: string
  done: boolean
  who: string
  offset: number
  stepId: string | null
  notes: PrepNote[]
  docs: string[]
}

export type LibraryItem = { id: string; name: string; type: "PDF" | "PPT" | "DOC" | "XLS" | "IMG" | "LINK"; source: string }

export type ExportedItem = {
  id: string
  type: "TK" | "EML" | "AI"
  name: string
  by: string
  ai: boolean
  at: string
  stepId: string | null
  body: string
}

export type Process = {
  id: string
  name: string
  type: ProcessType
  /** yyyy-mm-dd: D0 (onboarding) hoặc LWD (offboarding). */
  anchorDate: string
  status: ProcessStatus
  updatedAt: string
  people: Person[]
  steps: Step[]
  prep: PrepTask[]
  library: LibraryItem[]
  exported: ExportedItem[]
  /** Lý do nghỉ (offboarding). */
  reason?: string
  selectedStepId?: string
}

export type Member = { name: string; dept: string; role: string }

export type VariantColumn = { key: string; label: string; kind: "select" | "text" | "readonly"; options?: string[] }
export type VariantDef = { label: string; columns: VariantColumn[]; defaultValue: (col: string, p: Person) => string }

export type TicketTemplate = { key: string; label: string; body: (stepTitle: string) => string }
