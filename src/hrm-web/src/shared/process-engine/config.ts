import type { AssistantReply } from "@/shared/components/assistant-chat"
import type { Member, Person, Process, Step, TicketTemplate, VariantDef } from "@/shared/process-engine/types"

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
  intakeSources: string[]
  peopleStepTitle: string
  /** Kiểm tra thêm khi phát hành (ngoài quy tắc chung). */
  extraPublishChecks?: (p: Process) => string[]
  personFields?: { key: string; label: string; options?: string[] }[]
  assistant: (p: Process, q: string) => AssistantReply
  /** Mô tả ngắn đầu danh sách người (ví dụ thời hạn báo trước). */
  personSummary?: (person: Person, process: Process) => string | null
}
