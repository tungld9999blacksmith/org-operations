import type { ProcessConfig } from "@/shared/process-engine/config"
import { lateSteps, stepDate, stepTime } from "@/shared/process-engine/engine"
import { BUSY, CONTRACTS, earliestLWD, HR_NAME, LEAVER, MEMBERS, NOTICE, OWNER_DEPTS, REASONS, VARIANTS } from "@/modules/offboarding/mocks/process.data"
import { INTAKE_SAMPLES, PEOPLE_DEPTS } from "@/modules/offboarding/mocks/intake.data"
import { OFB_CLOCK } from "@/config/demo-clock.config"
import { fmtDate, fromIso, normalize, WEEKDAY_SHORT } from "@/shared/lib/dates"
import { TIME_STATUS_LABEL } from "@/shared/lib/time-status"

/** Cấu hình engine process cho Offboarding (mốc LWD, ADR-009). */
export const offboardingConfig: ProcessConfig = {
  module: "offboarding",
  anchorLabel: "Ngày làm việc cuối (LWD)",
  anchorShort: "LWD",
  peopleLabel: LEAVER,
  personNoun: "người nghỉ",
  hrName: HR_NAME,
  clock: OFB_CLOCK,
  members: MEMBERS,
  ownerDepts: OWNER_DEPTS,
  busy: BUSY,
  variants: VARIANTS,
  ticketTemplates: [
    { key: "thuhoi", label: "Thu hồi thiết bị, tài sản", body: () => "Đề nghị nhận lại thiết bị, tài sản theo Sổ cấp phát của người nghỉ dưới đây, ghi tình trạng khi nhận và cập nhật Sổ cấp phát. Thiếu hoặc hỏng thì ghi nhận và chuyển Kế toán; hệ thống không tự tính bồi thường." },
    { key: "khoa", label: "Khoá tài khoản, quyền", body: () => "Đề nghị khoá email, tài khoản hệ thống và thu hồi license của người nghỉ dưới đây chậm nhất cuối ngày LWD (BR-OFB-06). Chuyển quyền sở hữu tài liệu, nhóm cho quản lý trực tiếp." },
    { key: "clear", label: "Xác nhận công nợ (clearance)", body: () => 'Đề nghị xác nhận "không còn công nợ", hoặc ghi khoản tồn kèm căn cứ, cho người nghỉ dưới đây. Quá hạn không trả lời sẽ được leo thang, không mặc định là không tồn (BR-OFB-08).' },
    { key: "chung", label: "Yêu cầu chung", body: (t) => `Đề nghị phối hợp thực hiện "${t}" cho người nghỉ dưới đây.` },
  ],
  dayOptions: [-15, -10, -8, -5, -3, -2, -1, 0, 1, 3, 5, 10, 14],
  groupOf: (s, anchor) => (s.kind === "people" ? "Bước đầu" : s.offset < 0 ? "Trước ngày cuối" : s.offset === 0 ? `LWD · ${WEEKDAY_SHORT[anchor.getDay()]} ${fmtDate(anchor)}` : "Sau ngày cuối"),
  listPath: "/offboarding",
  peopleDepts: PEOPLE_DEPTS,
  intakeSources: [
    { kind: "system", label: "Nhập từ đơn nghỉ việc đã duyệt" },
    { kind: "excel", label: "Tải Excel, CSV" },
    { kind: "ocr", label: "Quét PDF, ảnh (OCR)" },
    { kind: "paste", label: "Dán văn bản" },
  ],
  intakeSamples: INTAKE_SAMPLES,
  assistantSuggestions: ["Kiểm tra xung đột", "Tóm tắt kế hoạch", "Chặng nào quá hạn?"],
  peopleStepTitle: "Hồ sơ người nghỉ",
  personFields: [
    { key: "reason", label: "Lý do nghỉ", options: REASONS },
    { key: "contract", label: "Loại hợp đồng", options: CONTRACTS },
    { key: "submit", label: "Ngày gửi đơn (yyyy-mm-dd)" },
    { key: "recv", label: "Người nhận bàn giao" },
  ],
  personSummary: (x, p) => {
    const rs = x.extra?.reason || p.reason || REASONS[0]
    if (rs !== "Nhân viên xin nghỉ") return `Lý do "${rs}": không áp dụng thời hạn báo trước của người lao động.${rs === "Tự ý bỏ việc" ? " Thu hồi quyền truy cập ngay (BR-OFB-06)." : ""}`
    const ct = x.extra?.contract || CONTRACTS[0]
    const sub = x.extra?.submit ? fromIso(x.extra.submit) : new Date(2026, 10, 14)
    const e = earliestLWD(sub, ct)
    const lwd = fromIso(p.anchorDate)
    const [n, k] = NOTICE[ct]
    return `Báo trước ${n} ${k === "biz" ? "ngày làm việc" : "ngày"} theo ${ct} (BR-OFB-01). Gửi đơn ${fmtDate(sub)}, LWD sớm nhất ${fmtDate(e)}. ${lwd < e ? `LWD ${fmtDate(lwd)} sớm hơn, cần thoả thuận hai bên và ghi rõ.` : `LWD ${fmtDate(lwd)} hợp lệ.`}`
  },
  extraPublishChecks: (p) => {
    const k = p.steps.find((s) => /^Khoá tài khoản/.test(s.title))
    return k ? [] : ["Thiếu chặng khoá tài khoản (BR-OFB-06)."]
  },
  assistant: (p, q) => {
    const t = normalize(q)
    if (/xung dot|kiem tra/.test(t)) {
      const issues = [
        ...p.steps.filter((s) => s.owner?.state === "declined").map((s) => `• "${s.title}": ${s.owner!.person} từ chối (${s.owner!.reason}).`),
        ...p.steps.filter((s) => s.owner?.state === "none").map((s) => `• "${s.title}": chưa gửi ticket.`),
        ...p.steps.filter((s) => s.owner?.person && BUSY[s.owner.person]).map((s) => `• "${s.title}": ${s.owner!.person} — ${BUSY[s.owner!.person!]}.`),
      ]
      return { text: issues.join("\n") || "Không thấy xung đột. Mọi chặng đã có người phụ trách.", source: "Timeline các chặng, lịch rảnh nhập trong HRM" }
    }
    if (/qua han|tre|cham/.test(t)) {
      const late = lateSteps(p, offboardingConfig)
      return { text: late.length ? late.map((s) => `• ${s.title} · ${TIME_STATUS_LABEL[stepTime(p, s, offboardingConfig).status]} · ${fmtDate(stepDate(p, s))}`).join("\n") : "Chưa có chặng nào quá hạn.", source: "Hạn và trạng thái thời gian do hệ thống tính" }
    }
    if (/tom tat|ke hoach/.test(t))
      return {
        text: `${p.name}: LWD ${fmtDate(fromIso(p.anchorDate))} · ${p.people.length} người: ${p.people.map((x) => x.name).join(", ")}.\nNgày LWD:\n${p.steps.filter((s) => s.offset === 0).map((s) => `• ${s.start} ${s.title}`).join("\n")}`,
        source: "Timeline các chặng",
      }
    return { text: 'Mình chưa xử lý được yêu cầu này trong prototype. Thử: "kiểm tra xung đột", "chặng nào quá hạn", "tóm tắt kế hoạch".' }
  },
}
