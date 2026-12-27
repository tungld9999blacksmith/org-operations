import type { Process } from "@/shared/process-engine/types"
import { navBadgeStore } from "@/config/nav-badges.config"
import { DEMO_TODAY } from "@/config/demo-clock.config"
import { CASES, type OnbCase, type TaskState } from "@/modules/onboarding/mocks/case.data"
import { HR_NAME } from "@/modules/onboarding/mocks/process.data"
import { fmtDate, fmtTime, fromIso } from "@/shared/lib/dates"
import { createStore } from "@/shared/lib/store"

/** Sample onboarding cases shared by the dashboard, case detail, document review and process publishing. */
export const caseStore = createStore<OnbCase[]>(CASES)

export const isOpenCase = (c: OnbCase) => c.state !== "dong" && c.state !== "huy"
/** The case still has at least one submitted document waiting for review. */
export const hasPendingDocs = (c: OnbCase) => isOpenCase(c) && Object.values(c.docs).includes("nop")

/** Demo day with the real time of day, "dd/mm/yyyy HH:mm". */
export const demoStamp = () => `${fmtDate(DEMO_TODAY)} ${fmtTime(new Date())}`

const publishBadge = () => navBadgeStore.set((b) => ({ ...b, "/onboarding/review": caseStore.get().filter(hasPendingDocs).length }))
publishBadge()

/** Applies a change to one case; `what` also adds a history entry. */
export function updateCase(id: string, fn: (c: OnbCase) => OnbCase, what?: string, who = HR_NAME) {
  caseStore.set((all) =>
    all.map((c) => {
      if (c.id !== id) return c
      const next = fn(c)
      return what ? { ...next, history: [{ who, what, at: demoStamp() }, ...(next.history ?? [])] } : next
    }),
  )
  publishBadge()
}

export const setCaseTask = (id: string, code: string, state: TaskState, what?: string, who?: string) =>
  updateCase(id, (c) => ({ ...c, st: { ...c.st, [code]: state } }), what, who)

/** Publishing a process opens one case for each person who does not have one yet. */
export function openCasesFromProcess(p: Process) {
  const prefix = `ONB-${p.anchorDate.slice(2, 4)}${p.anchorDate.slice(5, 7)}-`
  caseStore.set((all) => {
    const added = p.people
      .filter((x) => !all.some((c) => c.name === x.name && isOpenCase(c)))
      .map(
        (x, i): OnbCase => ({
          id: `${prefix}${String(30 + all.length + i).padStart(3, "0")}`,
          processId: p.id,
          name: x.name,
          position: x.title,
          dept: x.dept,
          location: "Hanoi · Building A",
          manager: x.manager || "Not available yet",
          buddy: x.buddy ?? "",
          contract: x.extra?.contract || "60-day probation",
          d0: fromIso(p.anchorDate),
          state: "chuanbi",
          template: p.name,
          st: {},
          docs: {},
          mail: {},
          history: [{ who: HR_NAME, what: `published process ${p.id} · ${p.name}`, at: demoStamp() }],
        }),
      )
    return added.length ? [...all, ...added] : all
  })
  publishBadge()
}
