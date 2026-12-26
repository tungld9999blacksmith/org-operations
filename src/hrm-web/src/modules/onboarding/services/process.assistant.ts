import type { AssistantReply } from "@/shared/components/assistant-chat"
import type { AgentDraft, AssistantContext, ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, lateSteps, minutesBetween, planIssues, shiftTime, sortedSteps, stepDate, stepTime, ticketStats } from "@/shared/process-engine/engine"
import { addStep, patchStep } from "@/shared/process-engine/mutations"
import type { PrepTask, Process } from "@/shared/process-engine/types"
import { HR_NAME, outcomesFor } from "@/modules/onboarding/mocks/process.data"
import { addWorkingDays, fmtDate, normalize } from "@/shared/lib/dates"
import { TIME_STATUS_LABEL } from "@/shared/lib/time-status"

/** Sample answers of the onboarding assistant (prototype `assist` and `agentOut`). No AI service is called. */

const dayOneLines = (p: Process) =>
  sortedSteps(p)
    .filter((s) => s.offset === 0 && s.kind !== "people")
    .map((s) => `${s.start}${s.end ? "–" + s.end : ""} ${s.title} · ${s.place || "chưa có địa điểm"}`)

const skipped = () => "Đã bỏ qua."

function moveOrientation(p: Process, start: string, ctx: AssistantContext): AssistantReply {
  const day = sortedSteps(p).filter((s) => s.offset === 0 && s.kind !== "people" && s.start && !s.deadlineOnly)
  const step = p.steps.find((s) => /dinh huong/.test(normalize(s.title))) ?? day[0]
  if (!step) return { text: "Kế hoạch chưa có chặng nào trong ngày đầu để dời giờ." }
  const end = shiftTime(start, step.end ? minutesBetween(step.start, step.end) : 60)
  const next = day.find((s) => s.id !== step.id && s.start >= step.start)
  const clash = next && next.start < end ? next : null
  return {
    text: `Dời "${step.title}" từ ${step.start}–${step.end} sang ${start}–${end}.${
      clash ? `\nLưu ý: chặng "${clash.title}" bắt đầu ${clash.start}, sẽ bị trùng. Mình dời chặng đó sang ${end} luôn.` : ""
    }\nNgười phụ trách và người mới sẽ nhận thông báo đổi giờ khi bạn phát hành.`,
    actions: [
      {
        label: "Áp dụng",
        onClick: () => {
          ctx.update((x) => {
            const moved = patchStep(step.id, (s) => ({ ...s, start, end }))(x)
            return clash ? patchStep(clash.id, (s) => ({ ...s, start: end, end: s.end ? shiftTime(end, minutesBetween(s.start, s.end)) : "" }))(moved) : moved
          })
          return "Đã áp dụng."
        },
      },
      { label: "Bỏ qua", subtle: true, onClick: skipped },
    ],
  }
}

export function onboardingAssistant(cfg: ProcessConfig, p: Process, q: string, ctx: AssistantContext): AssistantReply {
  const t = normalize(q)
  if (/xung dot|kiem tra/.test(t)) {
    const issues = planIssues(p, cfg)
    const open = p.steps.filter((s) => s.owner && ["declined", "none"].includes(s.owner.state)).slice(0, 3)
    return {
      text: issues.length ? `Tìm thấy ${issues.length} vấn đề:\n${issues.map((x) => `• ${x}`).join("\n")}` : "Không thấy xung đột. Mọi chặng đã có người phụ trách.",
      source: "Timeline các chặng, lịch rảnh nhập trong HRM",
      actions: open.map((s) => ({ label: `Mở "${s.title.length > 22 ? s.title.slice(0, 22) + "…" : s.title}"`, onClick: () => ctx.openStep(s.id) })),
    }
  }
  const time = /\b([01]?\d|2[0-3])[:h]([0-5]\d)\b/.exec(t)
  if (/doi|chuyen/.test(t) && time) return moveOrientation(p, `${time[1].padStart(2, "0")}:${time[2]}`, ctx)
  if (/them (chang|buoc)|ve xe/.test(t))
    return {
      text: 'Thêm chặng "Nhận vé xe tháng" lúc 12:00–12:15 ngày đầu tại quầy lễ tân Toà A, ticket tới Hành chính, khác nhau theo người (loại xe).',
      actions: [
        {
          label: "Áp dụng",
          onClick: () => {
            ctx.update(
              addStep({
                title: "Nhận vé xe tháng",
                offset: 0,
                start: "12:00",
                end: "12:15",
                deadlineOnly: false,
                place: "Quầy lễ tân, tầng 1 Toà A",
                personAction: "Mang đăng ký xe để đối chiếu biển số",
                owner: { mode: "dept", dept: "Hành chính", state: "none" },
                docs: ["d-parking"],
                variant: "hc",
                outcomes: outcomesFor("Nhận vé xe tháng", "Hành chính"),
              }),
            )
            return "Đã áp dụng."
          },
        },
        { label: "Bỏ qua", subtle: true, onClick: skipped },
      ],
    }
  if (/qua han|tre|cham/.test(t)) {
    const late = lateSteps(p, cfg)
    return {
      text: late.length ? late.map((s) => `• ${s.title} · ${TIME_STATUS_LABEL[stepTime(p, s, cfg).status]} · ${fmtDate(stepDate(p, s))}`).join("\n") : "Chưa có chặng nào quá hạn.",
      source: "Hạn và trạng thái thời gian do hệ thống tính",
    }
  }
  if (/tom tat|ke hoach/.test(t)) {
    const n = ticketStats(p)
    const plain = `Kế hoạch onboarding "${p.name}"\nNgày đi làm: ${fmtDate(anchorOf(p))} · ${p.people.length} người${
      p.people.length ? `: ${p.people.map((x) => `${x.name} (${x.dept.replace("Phòng ", "") || "chưa có phòng ban"})`).join(", ")}` : ""
    }\nNgày đầu:\n${dayOneLines(p).map((l) => `• ${l}`).join("\n")}\nTicket: ${n.ok}/${n.total} đã nhận.`
    return {
      text: plain,
      source: "Timeline các chặng",
      actions: [
        { label: "Sao chép", onClick: () => ctx.copy(plain) },
        {
          label: "Lưu vào đã export",
          subtle: true,
          onClick: () => {
            ctx.saveExport("Tóm tắt kế hoạch gửi quản lý", plain)
            return "Đã lưu vào Tài liệu đã export."
          },
        },
      ],
    }
  }
  return {
    text: 'Mình chưa hiểu yêu cầu. Bạn có thể dán danh sách người mới (mỗi dòng: Họ tên - Chức danh - Phòng ban), tải tệp, dán đường dẫn tài liệu, hoặc gõ: "kiểm tra xung đột", "dời định hướng sang 09:30", "thêm chặng nhận vé xe", "tóm tắt kế hoạch".',
  }
}

const OWNER_TEXT = (person = "") => ({
  none: "chưa gửi",
  sent: "đã gửi, chờ phân công",
  deptAssigned: `đã phân công ${person}`,
  pending: `chờ ${person} chấp nhận`,
  accepted: `${person} đã nhận`,
  declined: `${person} từ chối`,
})

export function onboardingAgentDraft(p: Process, task: PrepTask, cmd: string, prompt: string): AgentDraft | null {
  const t = normalize(`${task.text} ${prompt}`)
  const d0 = fmtDate(anchorOf(p))
  const names = p.people.map((x) => x.name).join(", ")
  const schedule = dayOneLines(p).join("\n")
  const managers = [...new Set(p.people.map((x) => x.manager).filter(Boolean))].join(", ")

  if (cmd === "/viecnho") {
    const subtasks = /slide/.test(t)
      ? ["Cập nhật sơ đồ tổ chức khối Công nghệ", "Thêm trang giới thiệu Phòng Hạ tầng", "Gửi slide cho L&D duyệt trước D-2"]
      : /phong hop/.test(t)
        ? [`Kiểm tra lịch phòng Sen ngày ${d0}`, "Đặt máy chiếu và micro", "Gửi lịch phòng cho L&D"]
        : /quan ly|buddy/.test(t) && p.people.length
          ? p.people.map((x) => `Xác nhận buddy cho ${x.name} với ${x.manager || "quản lý"}`)
          : ["Chuẩn bị nội dung", "Gửi người liên quan xem trước", "Chốt trước D-2"]
    return { text: `Tách "${task.text}" thành ${subtasks.length} việc:\n${subtasks.map((s) => `• ${s}`).join("\n")}`, subtasks }
  }
  if (cmd === "/tomtat") {
    const docs = task.docs.map((d) => p.library.find((l) => l.id === d)?.name).filter(Boolean)
    if (!docs.length) return { text: "Việc này chưa có tài liệu đính kèm. Đính kèm từ Tài liệu đã import rồi gọi lại /tomtat." }
    return { text: `Tóm tắt ${docs.join(", ")}:\n• 24 trang: lịch sử công ty, sơ đồ tổ chức, giá trị cốt lõi, các phòng hỗ trợ\n• Sơ đồ tổ chức trang 6 còn bản 2025, thiếu Phòng Hạ tầng\n• Trang 18 về giờ làm việc khớp nội quy 2026` }
  }
  if (cmd === "/email" || (prompt && /email/.test(t))) {
    const buddy = /quan ly|buddy/.test(t)
    const to = buddy || /lich/.test(t) ? managers || "quản lý các phòng" : /ticket|hau can/.test(t) ? "IT, Hành chính" : names || "người mới"
    return {
      text: `Gửi: ${to}\nTiêu đề: ${buddy ? `Xác nhận buddy cho người mới ngày ${d0}` : /lich/.test(t) ? `Lịch ngày đầu của người mới ${d0}` : `Onboarding ngày ${d0}`}\n\nChào anh/chị,\nNgày ${d0} có ${p.people.length} người mới${names ? `: ${names}` : ""}. ${
        buddy ? "Anh/chị vui lòng xác nhận buddy cho người mới của phòng mình trước 17:00 thứ Sáu." : `Lịch ngày đầu:\n${schedule}`
      }\n\nCảm ơn anh/chị.\nPhòng Nhân sự`,
    }
  }
  if (/thu chao/.test(t))
    return { text: `Chào {Họ tên},\nChúc mừng bạn gia nhập {Phòng ban} ở vị trí {Chức danh}. Ngày đi làm: ${d0}.\nTrước ngày đi làm, vui lòng vào cổng nhân viên mới để đồng ý xử lý dữ liệu và nộp bản mềm hồ sơ trước ${fmtDate(addWorkingDays(anchorOf(p), -3))}.\nPhòng Nhân sự` }
  if (/slide/.test(t))
    return { text: "Dàn ý slide định hướng 2026 (12 trang):\n1. Chào mừng, lịch ngày đầu\n2. Công ty và giá trị cốt lõi\n3. Sơ đồ tổ chức (cập nhật khối Công nghệ)\n4. Các phòng hỗ trợ và cách liên hệ\n5. Policy chính: giờ làm, chấm công, nghỉ phép, bảo mật\n6. Công cụ: HRM, email, ticket\n7. Bài thu hoạch và lịch tuần đầu" }
  if (/lich/.test(t)) return { text: `Lịch ngày đầu ${d0}:\n${schedule}` }
  if (/ticket|hau can/.test(t))
    return {
      text: `Tình trạng ticket đến ngày đầu:\n${p.steps
        .filter((s) => s.owner && s.offset <= 0)
        .map((s) => `• ${s.title}: ${OWNER_TEXT(s.owner!.person)[s.owner!.state]}`)
        .join("\n")}`,
    }
  return {
    text: `${prompt ? `Theo yêu cầu "${prompt}":\n` : ""}Đề xuất cho "${task.text}":\n• Người phụ trách: ${task.who || HR_NAME}\n• Hoàn thành trước ${fmtDate(addWorkingDays(anchorOf(p), -2))}\n• Báo kết quả trong checklist và gắn tài liệu liên quan`,
  }
}
