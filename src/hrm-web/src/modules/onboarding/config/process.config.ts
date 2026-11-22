import type { ProcessConfig } from "@/shared/process-engine/config"
import { lateSteps, stepDate, stepTime } from "@/shared/process-engine/engine"
import { BUSY, HR_NAME, MEMBERS, NEW_HIRE, OWNER_DEPTS, VARIANTS } from "@/modules/onboarding/mocks/process.data"
import { ONB_CLOCK } from "@/config/demo-clock.config"
import { fmtDate, normalize, WEEKDAY_SHORT } from "@/shared/lib/dates"
import { TIME_STATUS_LABEL } from "@/shared/lib/time-status"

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
  intakeSources: ["Nhập từ eHiring", "Tải Excel, CSV", "Quét PDF, ảnh (OCR)", "Dán văn bản"],
  peopleStepTitle: "Hồ sơ người mới",
  assistant: (p, q) => {
    const t = normalize(q)
    if (/xung dot|kiem tra/.test(t)) {
      const declined = p.steps.filter((s) => s.owner?.state === "declined")
      const none = p.steps.filter((s) => s.owner?.state === "none")
      const busy = p.steps.filter((s) => s.owner?.person && BUSY[s.owner.person])
      return {
        text:
          [
            ...declined.map((s) => `• "${s.title}": ${s.owner!.person} từ chối (${s.owner!.reason}).`),
            ...none.map((s) => `• "${s.title}": chưa gửi ticket.`),
            ...busy.map((s) => `• "${s.title}": ${s.owner!.person} — ${BUSY[s.owner!.person!]}.`),
          ].join("\n") || "Không thấy xung đột lịch hay chặng chưa có người nhận.",
        source: "Timeline các chặng, lịch rảnh nhập trong HRM",
      }
    }
    if (/qua han|tre|cham/.test(t)) {
      const late = lateSteps(p, onboardingConfig)
      return {
        text: late.length ? late.map((s) => `• ${s.title} · ${TIME_STATUS_LABEL[stepTime(p, s, onboardingConfig).status]} · ${fmtDate(stepDate(p, s))}`).join("\n") : "Chưa có chặng nào quá hạn.",
        source: "Hạn và trạng thái thời gian do hệ thống tính",
      }
    }
    if (/tom tat|ke hoach/.test(t))
      return {
        text: `${p.name}: ${p.people.length} người mới, ${p.steps.length - 1} chặng, ngày đi làm ${fmtDate(new Date(p.anchorDate))}.\n${p.steps.filter((s) => s.offset === 0).map((s) => `• ${s.start} ${s.title}`).join("\n")}`,
        source: "Timeline các chặng",
      }
    return {
      text: "Mình chưa xử lý được yêu cầu này trong prototype. Thử: \"kiểm tra xung đột\", \"chặng nào quá hạn\", \"tóm tắt kế hoạch\".",
    }
  },
}
