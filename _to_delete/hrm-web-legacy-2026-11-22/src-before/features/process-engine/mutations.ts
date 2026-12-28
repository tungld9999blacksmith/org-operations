import type { LibraryItem, Outcome, Person, PrepTask, Process, Step } from "@/features/process-engine/types"
import { uid } from "@/lib/store"

/** Immutable updates; components call `update(p => …)` with the functions below. */
export type Update = (fn: (p: Process) => Process) => void

export const patchStep = (id: string, fn: (s: Step) => Step) => (p: Process): Process => ({
  ...p,
  steps: p.steps.map((s) => (s.id === id ? fn(s) : s)),
})

export const patchOutcome = (stepId: string, outcomeId: string, fn: (o: Outcome) => Outcome) =>
  patchStep(stepId, (s) => ({ ...s, outcomes: s.outcomes.map((o) => (o.id === outcomeId ? fn(o) : o)) }))

export const patchPrep = (id: string, fn: (t: PrepTask) => PrepTask) => (p: Process): Process => ({
  ...p,
  prep: p.prep.map((t) => (t.id === id ? fn(t) : t)),
})

export const patchPerson = (id: string, fn: (x: Person) => Person) => (p: Process): Process => ({
  ...p,
  people: p.people.map((x) => (x.id === id ? fn(x) : x)),
})

export const newLibraryItem = (name: string): LibraryItem => {
  const ext = name.split(".").pop()?.toLowerCase() ?? ""
  const type = ext === "pdf" ? "PDF" : ext.startsWith("ppt") ? "PPT" : ext.startsWith("xls") ? "XLS" : ["png", "jpg", "jpeg"].includes(ext) ? "IMG" : "DOC"
  return { id: uid("d"), name, type, source: "Upload" }
}
