/**
 * Data model of the process engine shared by Onboarding and Offboarding (ADR-009).
 * The time anchor is D0 for onboarding and LWD for offboarding; every deadline is in working days relative to the anchor.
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
  /** Module-specific information (for example contract type and request date in offboarding). */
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
  /** Assigned party: a person name, a department, or the people group label (New hire / Leaver). */
  who: string
  done: DoneMark | null
  /** Confirmation per person when `who` is the process people group. */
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
  /** Number of working days relative to the anchor. */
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
  /** yyyy-mm-dd: D0 (onboarding) or LWD (offboarding). */
  anchorDate: string
  status: ProcessStatus
  updatedAt: string
  people: Person[]
  steps: Step[]
  prep: PrepTask[]
  library: LibraryItem[]
  exported: ExportedItem[]
  /** Reason for leaving (offboarding). */
  reason?: string
  selectedStepId?: string
}

export type Member = { name: string; dept: string; role: string }

export type VariantColumn = { key: string; label: string; kind: "select" | "text" | "readonly"; options?: string[] }
export type VariantDef = { label: string; columns: VariantColumn[]; defaultValue: (col: string, p: Person) => string }

export type TicketTemplate = { key: string; label: string; body: (stepTitle: string) => string }
