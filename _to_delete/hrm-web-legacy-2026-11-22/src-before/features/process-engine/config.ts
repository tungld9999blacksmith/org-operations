import type { AssistantReply } from "@/components/hrm/assistant-chat"
import type { Member, Person, Process, Step, TicketTemplate, VariantDef } from "@/features/process-engine/types"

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
  intakeSources: string[]
  peopleStepTitle: string
  /** Extra checks on publishing (beyond the shared rules). */
  extraPublishChecks?: (p: Process) => string[]
  personFields?: { key: string; label: string; options?: string[] }[]
  assistant: (p: Process, q: string) => AssistantReply
  /** Short description above the people list (for example the notice period). */
  personSummary?: (person: Person, process: Process) => string | null
}
