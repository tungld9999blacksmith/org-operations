import { stepDueAt } from "@/shared/process-engine/engine"
import type { Process, Step } from "@/shared/process-engine/types"
import { HR_NAME, LIBRARY, NEW_HIRE, PROCESS_SEEDS, prepTasks, templateSteps } from "@/modules/onboarding/mocks/process.data"
import { onboardingConfig } from "@/modules/onboarding/config/process.config"
import { fmtDate, fmtTime } from "@/shared/lib/dates"
import { createStore, uid } from "@/shared/lib/store"

/** Dựng process đầy đủ từ dữ liệu mẫu, đánh done các kết quả đã qua hạn (giữ vài việc trễ để minh hoạ quá hạn). */
function build(seed: (typeof PROCESS_SEEDS)[number]): Process {
  const { demo, ...rest } = seed
  let steps = templateSteps(!!demo)
  if (seed.status === "draft" && !demo)
    steps = steps.map((s): Step => (s.owner && s.owner.person !== HR_NAME ? { ...s, owner: { mode: "dept", dept: s.owner.dept, state: "none" } } : s))
  const p: Process = { ...rest, steps, prep: prepTasks(seed.status !== "draft"), library: LIBRARY(), exported: [] }
  if (seed.status !== "draft") {
    p.steps = p.steps.map((st) => {
      const due = stepDueAt(p, st)
      if (due >= onboardingConfig.clock) return st
      const keepLate = (p.id === "PRC-2611-014" && /^Chuẩn bị thiết bị/.test(st.title)) || (p.id === "PRC-2611-015" && /^Chuẩn bị hậu cần/.test(st.title))
      const at = `${fmtDate(due)} ${fmtTime(due)}`
      return {
        ...st,
        outcomes: st.outcomes.map((o, i) =>
          keepLate && i === 0
            ? o
            : o.who === NEW_HIRE
              ? { ...o, acks: Object.fromEntries(p.people.map((x) => [x.id, { by: `${x.name} (người mới)`, at }])) }
              : { ...o, done: { by: st.owner?.person || HR_NAME, role: o.who, at } },
        ),
      }
    })
  }
  if (demo) {
    const dh = p.steps.find((s) => s.title === "Định hướng hội nhập")!
    p.prep[2] = { ...p.prep[2], notes: [{ who: HR_NAME, at: "16/11/2026 10:20", text: "Slide 2025 còn sơ đồ tổ chức cũ. Cần cập nhật khối Công nghệ và trang giới thiệu Phòng Hạ tầng." }], docs: ["d-slide"], stepId: dh.id }
    const desc = `Onboarding đợt 01/12/2026 · 3 người mới\nChặng: ${dh.title}\nThời gian: 09:00–11:00 ngày 01/12/2026\nĐịa điểm: ${dh.place}\n\nĐề nghị phụ trách "${dh.title}" cho người mới dưới đây; chuẩn bị nội dung và phòng trước giờ bắt đầu.`
    dh.ticket = { id: "TK-4093", title: `[Onboarding 01/12/2026] ${dh.title}`, description: desc, to: "Trần Quốc Việt", withEmail: false, by: `${HR_NAME} · theo mẫu` }
    p.exported = [
      {
        id: uid("e"),
        type: "EML",
        name: "Email: Lịch ngày đầu gửi quản lý các phòng",
        by: `AI viết · ${HR_NAME} gửi`,
        ai: true,
        at: "16/11/2026 15:40",
        stepId: null,
        body: "Gửi: binh.tt@congty.vn, bao.pq@congty.vn, hung.nd@congty.vn\nTiêu đề: Lịch ngày đầu của người mới 01/12/2026\n\nChào anh/chị,\nNgày 01/12/2026 có 3 người mới: Nguyễn Hoàng Nam, Hồ Ngọc Ánh, Bùi Đức Mạnh.\n08:30 đón tại sảnh · 09:00 định hướng · 11:00 nhận thiết bị · 14:30 gặp quản lý và buddy.\nAnh/chị vui lòng xác nhận buddy trước 17:00 thứ Sáu.\n\nCảm ơn anh/chị.\nPhòng Nhân sự",
      },
      { id: uid("e"), type: "AI", name: "Tóm tắt slide định hướng 2025", by: `AI tóm tắt · ${HR_NAME} áp dụng`, ai: true, at: "16/11/2026 10:22", stepId: dh.id, body: "• 24 trang: lịch sử công ty, sơ đồ tổ chức, giá trị cốt lõi, các phòng hỗ trợ\n• Sơ đồ tổ chức trang 6 còn bản 2025, thiếu Phòng Hạ tầng\n• Trang 18 về giờ làm việc khớp nội quy 2026" },
      { id: uid("e"), type: "TK", name: "TK-4093 · Định hướng hội nhập", by: `${HR_NAME} · theo mẫu`, ai: false, at: "16/11/2026 10:05", stepId: dh.id, body: desc },
    ]
    p.selectedStepId = p.steps.find((s) => s.title.startsWith("Ký hợp đồng"))?.id
  }
  return p
}

export const onbProcessStore = createStore<Process[]>(PROCESS_SEEDS.map(build))

export const updateOnbProcess = (id: string, fn: (p: Process) => Process) => onbProcessStore.set((all) => all.map((p) => (p.id === id ? fn(p) : p)))

export function createOnbProcess(type: Process["type"], name: string, anchorDate: string, people: { name: string; title: string; dept: string }[] = []): string {
  const id = `PRC-${anchorDate.slice(2, 4)}${anchorDate.slice(5, 7)}-${String(100 + Math.floor(Math.random() * 800))}`
  const p = build({ id, name, type, anchorDate, status: "draft", updatedAt: `${fmtDate(onboardingConfig.clock)} ${fmtTime(new Date())}`, people: people.map((x) => ({ ...x, id: uid("p"), manager: "", source: "Nhập tay" })) })
  onbProcessStore.set((all) => [p, ...all])
  return id
}
