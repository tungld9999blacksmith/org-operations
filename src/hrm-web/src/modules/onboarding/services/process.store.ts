import { stepDueAt } from "@/shared/process-engine/engine"
import type { Process, Step } from "@/shared/process-engine/types"
import { HR_NAME, LIBRARY, NEW_HIRE, PROCESS_SEEDS, prepTasks, templateSteps } from "@/modules/onboarding/mocks/process.data"
import { onboardingConfig } from "@/modules/onboarding/config/process.config"
import { fmtDate, fmtTime } from "@/shared/lib/dates"
import { createStore, uid } from "@/shared/lib/store"

/** Builds full processes from the sample data and marks results past their deadline as done (a few stay late to illustrate overdue items). */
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
      const keepLate = (p.id === "PRC-2611-014" && /^Prepare devices/.test(st.title)) || (p.id === "PRC-2611-015" && /^Prepare logistics/.test(st.title))
      const at = `${fmtDate(due)} ${fmtTime(due)}`
      return {
        ...st,
        outcomes: st.outcomes.map((o, i) =>
          keepLate && i === 0
            ? o
            : o.who === NEW_HIRE
              ? { ...o, acks: Object.fromEntries(p.people.map((x) => [x.id, { by: `${x.name} (new hire)`, at }])) }
              : { ...o, done: { by: st.owner?.person || HR_NAME, role: o.who, at } },
        ),
      }
    })
  }
  if (demo) {
    const dh = p.steps.find((s) => s.title === "Orientation")!
    p.prep[2] = { ...p.prep[2], notes: [{ who: HR_NAME, at: "16/11/2026 10:20", text: "The 2025 slides still have the old organization chart. Update the Technology Division and add a page introducing the Infrastructure department." }], docs: ["d-slide"], stepId: dh.id }
    const desc = `Onboarding batch 01/12/2026 · 3 new hires\nStep: ${dh.title}\nTime: 09:00–11:00 on 01/12/2026\nLocation: ${dh.place}\n\nPlease take charge of "${dh.title}" for the new hires below; prepare the content and the room before the start time.`
    dh.ticket = { id: "TK-4093", title: `[Onboarding 01/12/2026] ${dh.title}`, description: desc, to: "Trần Quốc Việt", withEmail: false, by: `${HR_NAME} · from template` }
    p.exported = [
      {
        id: uid("e"),
        type: "EML",
        name: "Email: Day-one schedule for department managers",
        by: `Written by AI · ${HR_NAME} sent`,
        ai: true,
        at: "16/11/2026 15:40",
        stepId: null,
        body: "To: binh.tt@congty.vn, bao.pq@congty.vn, hung.nd@congty.vn\nSubject: Day-one schedule for new hires 01/12/2026\n\nHello,\nOn 01/12/2026 there are 3 new hires: Nguyễn Hoàng Nam, Hồ Ngọc Ánh, Bùi Đức Mạnh.\n08:30 welcome in the lobby · 09:00 orientation · 11:00 receive devices · 14:30 meet the manager and buddy.\nPlease confirm the buddies before 17:00 on Friday.\n\nThank you.\nHuman Resources",
      },
      { id: uid("e"), type: "AI", name: "Summary of the 2025 orientation slides", by: `Summarized by AI · ${HR_NAME} applied`, ai: true, at: "16/11/2026 10:22", stepId: dh.id, body: "• 24 pages: company history, organization chart, core values, support departments\n• The organization chart on page 6 is still the 2025 version and lacks the Infrastructure department\n• Page 18 on working hours matches the 2026 regulations" },
      { id: uid("e"), type: "TK", name: "TK-4093 · Orientation", by: `${HR_NAME} · from template`, ai: false, at: "16/11/2026 10:05", stepId: dh.id, body: desc },
    ]
    p.selectedStepId = p.steps.find((s) => s.title.startsWith("Sign contract"))?.id
  }
  return p
}

export const onbProcessStore = createStore<Process[]>(PROCESS_SEEDS.map(build))

export const updateOnbProcess = (id: string, fn: (p: Process) => Process) => onbProcessStore.set((all) => all.map((p) => (p.id === id ? fn(p) : p)))

export function createOnbProcess(type: Process["type"], name: string, anchorDate: string, people: { name: string; title: string; dept: string }[] = []): string {
  const id = `PRC-${anchorDate.slice(2, 4)}${anchorDate.slice(5, 7)}-${String(100 + Math.floor(Math.random() * 800))}`
  const p = build({ id, name, type, anchorDate, status: "draft", updatedAt: `${fmtDate(onboardingConfig.clock)} ${fmtTime(new Date())}`, people: people.map((x) => ({ ...x, id: uid("p"), manager: "", source: "Manual entry" })) })
  onbProcessStore.set((all) => [p, ...all])
  return id
}
