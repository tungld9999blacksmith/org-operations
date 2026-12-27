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

/** Configuration that lets one engine serve both Onboarding (D0 anchor) and Offboarding (LWD anchor). */
export type ProcessConfig = {
  module: "onboarding" | "offboarding"
  /** "Start date" / "Last working day" */
  anchorLabel: string
  /** "D" / "LWD" */
  anchorShort: string
  /** Label of the people group in the process, also the value of `who` for results assigned to them. */
  peopleLabel: string
  /** "new hire" / "leavers" (lower case, used inside sentences). */
  personNoun: string
  hrName: string
  /** Demo clock of the prototype; the V1 target uses server time. */
  clock: Date
  members: Member[]
  ownerDepts: string[]
  busy: Record<string, string>
  variants: Record<string, VariantDef>
  ticketTemplates: TicketTemplate[]
  dayOptions: number[]
  /** Step groups on the stepper. */
  groupOf: (step: Step, anchor: Date) => string
  listPath: string
  /** Departments of the people in the process (not the owner departments). */
  peopleDepts: string[]
  intakeSources: { kind: IntakeKind; label: string }[]
  intakeSamples: IntakeSamples
  assistantSuggestions: string[]
  peopleStepTitle: string
  /** Extra checks on publishing (beyond the shared rules). */
  extraPublishChecks?: (p: Process) => string[]
  personFields?: { key: string; label: string; options?: string[]; section?: "basic" | "contact"; placeholder?: string }[]
  assistant: (p: Process, q: string, ctx: AssistantContext) => AssistantReply
  /** Module specific agent drafts for preparation tasks; return null to use the common draft. */
  agentDraft?: (p: Process, task: PrepTask, cmd: string, prompt: string) => AgentDraft | null
  /** Short description above the people list (for example the notice period). */
  personSummary?: (person: Person, process: Process) => string | null
}
