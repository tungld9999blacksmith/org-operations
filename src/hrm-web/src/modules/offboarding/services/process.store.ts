import { stepDueAt } from "@/shared/process-engine/engine"
import type { Process, Step } from "@/shared/process-engine/types"
import { HR_NAME, LEAVER, LIBRARY, PROCESS_SEEDS, prepTasks, templateSteps, type OfbProcessSeed } from "@/modules/offboarding/mocks/process.data"
import { offboardingConfig } from "@/modules/offboarding/config/process.config"
import { fmtDate, fmtTime } from "@/shared/lib/dates"
import { createStore } from "@/shared/lib/store"

/** Builds offboarding cases from the sample data; running cases have results past their deadline marked as done. */
function build(seed: OfbProcessSeed): Process {
  const { demo, ...rest } = seed
  let steps = templateSteps(!!demo, seed.reason ?? "")
  if (seed.status === "draft" && !demo) steps = steps.map((s): Step => (s.owner && s.owner.person !== HR_NAME ? { ...s, owner: { mode: "dept", dept: s.owner.dept, state: "none" } } : s))
  const p: Process = { ...rest, steps, prep: prepTasks(seed.status !== "draft"), library: LIBRARY(), exported: [] }
  if (seed.status !== "draft")
    p.steps = p.steps.map((st) => {
      const due = stepDueAt(p, st)
      if (due >= offboardingConfig.clock && seed.status !== "done") return st
      const at = `${fmtDate(due)} ${fmtTime(due)}`
      return {
        ...st,
        outcomes: st.outcomes.map((o) =>
          o.who === LEAVER ? { ...o, acks: Object.fromEntries(p.people.map((x) => [x.id, { by: `${x.name} (leaver)`, at }])) } : { ...o, done: { by: st.owner?.person || HR_NAME, role: o.who, at } },
        ),
      }
    })
  if (demo) p.selectedStepId = p.steps.find((s) => s.title.startsWith("Sign the minutes"))?.id
  return p
}

export const ofbProcessStore = createStore<Process[]>(PROCESS_SEEDS.map(build))
export const updateOfbProcess = (id: string, fn: (p: Process) => Process) => ofbProcessStore.set((all) => all.map((p) => (p.id === id ? fn(p) : p)))

export function createOfbProcess(type: Process["type"], name: string, anchorDate: string, reason: string): string {
  const id = `OFB-${anchorDate.slice(2, 4)}${anchorDate.slice(5, 7)}-${String(100 + Math.floor(Math.random() * 800))}`
  const p = build({ id, name, type, reason, anchorDate, status: "draft", updatedAt: `${fmtDate(offboardingConfig.clock)} ${fmtTime(new Date())}`, people: [] })
  ofbProcessStore.set((all) => [p, ...all])
  return id
}
