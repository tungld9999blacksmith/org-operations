import type { ProcessConfig } from "@/shared/process-engine/config"
import { BUSY, HR_NAME, MEMBERS, NEW_HIRE, OWNER_DEPTS, VARIANTS } from "@/modules/onboarding/mocks/process.data"
import { INTAKE_SAMPLES, PEOPLE_DEPTS } from "@/modules/onboarding/mocks/intake.data"
import { onboardingAgentDraft, onboardingAssistant } from "@/modules/onboarding/services/process.assistant"
import { ONB_CLOCK } from "@/config/demo-clock.config"
import { fmtDate, WEEKDAY_SHORT } from "@/shared/lib/dates"

/** Cấu hình engine process cho Onboarding (mốc D0). */
export const onboardingConfig: ProcessConfig = {
  module: "onboarding",
  anchorLabel: "Ngày đi làm",
  anchorShort: "D",
  peopleLabel: NEW_HIRE,
  personNoun: "người mới",
  hrName: HR_NAME,
  clock: ONB_CLOCK,
  members: MEMBERS,
  ownerDepts: OWNER_DEPTS,
  busy: BUSY,
  variants: VARIANTS,
  ticketTemplates: [
    { key: "thietbi", label: "Cấp phát thiết bị, tài khoản", body: () => "Đề nghị chuẩn bị thiết bị và tài khoản cho người mới dưới đây theo cấu hình của từng người." },
    { key: "haucan", label: "Hậu cần: thẻ, vé xe, đồng phục", body: () => "Đề nghị chuẩn bị thẻ nhân viên, vé xe tháng, đồng phục và chỗ ngồi cho người mới dưới đây." },
    { key: "buoi", label: "Phụ trách buổi, hoạt động", body: (t) => `Đề nghị phụ trách "${t}" cho người mới dưới đây; chuẩn bị nội dung và phòng trước giờ bắt đầu.` },
    { key: "chung", label: "Yêu cầu chung", body: (t) => `Đề nghị phối hợp thực hiện "${t}" cho người mới dưới đây.` },
  ],
  dayOptions: [-10, -7, -5, -3, -2, -1, 0, 1, 2, 3, 4, 5],
  groupOf: (s, anchor) =>
    s.kind === "people" ? "Bước đầu" : s.offset < 0 ? "Trước ngày đầu" : s.offset === 0 ? `Ngày đầu · ${WEEKDAY_SHORT[anchor.getDay()]} ${fmtDate(anchor)}` : "Tuần đầu",
  listPath: "/onboarding/processes",
  peopleDepts: PEOPLE_DEPTS,
  intakeSources: [
    { kind: "system", label: "Nhập từ eHiring" },
    { kind: "excel", label: "Tải Excel, CSV" },
    { kind: "ocr", label: "Quét PDF, ảnh (OCR)" },
    { kind: "paste", label: "Dán văn bản" },
  ],
  intakeSamples: INTAKE_SAMPLES,
  assistantSuggestions: ["Kiểm tra xung đột", "Dời định hướng sang 09:30", "Thêm chặng nhận vé xe tháng", "Tóm tắt kế hoạch gửi quản lý"],
  peopleStepTitle: "Hồ sơ người mới",
  personFields: [
    { key: "level", label: "Cấp bậc", section: "basic", placeholder: "Ví dụ: Junior, Senior" },
    { key: "workEmail", label: "Email công ty", section: "contact", placeholder: "IT cấp ở chặng thiết bị và tài khoản" },
    { key: "contract", label: "Loại hợp đồng", section: "contact", options: ["Thử việc 2 tháng", "Thử việc 1 tháng", "Chính thức", "Cộng tác viên"] },
  ],
  assistant: (p, q, ctx) => onboardingAssistant(onboardingConfig, p, q, ctx),
  agentDraft: onboardingAgentDraft,
}
