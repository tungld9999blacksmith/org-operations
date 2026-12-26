import * as React from "react"

import { AssistantChat, type AssistantHandle, type AssistantReply } from "@/shared/components/assistant-chat"
import { useToast } from "@/shared/components/toast"
import type { AssistantContext, IntakeKind, IntakeRow, ProcessConfig } from "@/shared/process-engine/config"
import { nowText, planIssues, sortedSteps } from "@/shared/process-engine/engine"
import { attachDoc, newLibraryItem, type Update } from "@/shared/process-engine/mutations"
import type { Person, Process } from "@/shared/process-engine/types"
import { fmtDate, normalize } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

const SAMPLE_SOURCE = "prototype sample data, real content is not read yet"
const SPREADSHEET = /\.(xlsx|xls|csv)$/i
const PERSONAL_FILE = /cv|ho.?so|cccd|scan|don.?nghi/i
/** Requests that contain dashes but are not a pasted list. */
const REQUEST = /conflict|check|^move |^change |add .*step|summar|parking pass/

export type ProcessAssistantHandle = { intake: (kind: IntakeKind) => void }

type Props = { cfg: ProcessConfig; process: Process; update: Update; className?: string; ref?: React.Ref<ProcessAssistantHandle> }

/** Assistant of the process editor: data intake and plan changes. Every change waits for the user's click. */
export function ProcessAssistant({ cfg, process: p, update, className, ref }: Props) {
  const toast = useToast()
  const chat = React.useRef<AssistantHandle>(null)
  // Buttons of older answers run later, so they must read the current process.
  const latest = React.useRef(p)
  React.useEffect(() => {
    latest.current = p
  }, [p])

  const candidates = (text: string, rows: IntakeRow[], source?: string): AssistantReply => ({
    text,
    source,
    pick: {
      columns: ["Full name", "Job title", "Department"],
      rows: rows.map((r) => ({ cells: [r.name, r.title, r.dept], hint: r.hint, warn: "Unclear, complete later" })),
      addLabel: `Add to ${cfg.peopleStepTitle.toLowerCase()}`,
      onAdd: (idx) => {
        const now = latest.current
        if (now.type === "single" && now.people.length + idx.length > 1) {
          toast(`A single-person process can only have 1 ${cfg.personNoun}. Create a process for several people to add more.`, "error")
          return
        }
        const people = idx.map((i): Person => {
          const r = rows[i]
          return { id: uid("p"), name: r.name, title: r.title, dept: r.dept, manager: r.manager ?? "", source: r.source, extra: r.extra }
        })
        update((x) => ({ ...x, people: [...x.people, ...people], selectedStepId: x.steps.find((s) => s.kind === "people")?.id ?? x.selectedStepId }))
        toast(`Added ${people.length} people.`)
        return `Added ${people.length} people to step ${cfg.peopleStepTitle}.`
      },
    },
  })

  const samples = cfg.intakeSamples
  const scan = (file: string) => candidates(`Scanned ${file} (OCR). Extracted information:\n${samples.ocr.text}`, samples.ocr.rows, SAMPLE_SOURCE)

  const onFile = (file: File): AssistantReply => {
    if (SPREADSHEET.test(file.name)) return candidates(`Read ${samples.excel.length} rows from ${file.name} (columns: Full name, Job title, Department):`, samples.excel, SAMPLE_SOURCE)
    if (PERSONAL_FILE.test(file.name)) return scan(file.name)
    const item = { ...newLibraryItem(file.name), source: `Upload ${fmtDate(cfg.clock)}` }
    update((x) => ({ ...x, library: [item, ...x.library] }))
    return {
      text: `Added ${file.name} to Imported documents. Which step should it be attached to?`,
      choice: {
        label: "Select step",
        options: sortedSteps(p)
          .filter((s) => s.kind !== "people")
          .map((s) => ({ value: s.id, label: s.title })),
        onSelect: (id) => {
          update(attachDoc(id, item.id))
          return `Attached to "${latest.current.steps.find((s) => s.id === id)?.title ?? "the selected step"}".`
        },
      },
    }
  }

  const onLink = (url: string): AssistantReply => {
    const u = new URL(url)
    const from = /sharepoint/.test(u.host) ? "SharePoint" : /google/.test(u.host) ? "Google Drive" : /atlassian|confluence/.test(u.host) ? "Confluence" : u.host
    const last = u.pathname.split("/").filter(Boolean).pop() ?? u.host
    let name = last
    try {
      name = decodeURIComponent(last)
    } catch {
      // Keep the raw text when the address is not valid percent-encoding.
    }
    update((x) => ({ ...x, library: [{ id: uid("d"), name: name.replace(/-/g, " "), type: "LINK", source: from }, ...x.library] }))
    return { text: `Linked the source ${from}. New documents in this folder will appear in Imported documents.` }
  }

  const ctx: AssistantContext = {
    update,
    openStep: (id) => update((x) => ({ ...x, selectedStepId: id })),
    copy: (text) => {
      const failed = () => toast("Could not copy. Select the content, then press Ctrl+C.", "error")
      if (!navigator.clipboard) failed()
      else navigator.clipboard.writeText(text).then(() => toast("Copied.", "info"), failed)
    },
    saveExport: (name, body) =>
      update((x) => ({ ...x, exported: [{ id: uid("e"), type: "AI", name, by: `Summarized by AI · ${cfg.hrName} saved`, ai: true, at: nowText(cfg), stepId: null, body }, ...x.exported] })),
  }

  const respond = (q: string): AssistantReply => {
    const rows = q
      .split("\n")
      .map((l) => l.split(/\s+[-–|]\s+|\t/).map((c) => c.trim()).filter(Boolean))
      .filter((c) => c.length >= 2)
    if (!rows.length || REQUEST.test(normalize(q))) return cfg.assistant(p, q, ctx)
    const findDept = (raw = "") => {
      const key = normalize(raw).replace(" department", "").trim()
      return key ? (cfg.peopleDepts.find((d) => normalize(d).includes(key)) ?? "") : ""
    }
    return candidates(
      `Recognized ${rows.length} people from the text:`,
      rows.map(([name, title, dept]) => ({ name, title, dept: findDept(dept), source: "Paste text" })),
    )
  }

  const intake = (kind: IntakeKind) => {
    const label = cfg.intakeSources.find((s) => s.kind === kind)!.label
    if (kind === "system") chat.current?.say(label, candidates(samples.system.text, samples.system.rows, SAMPLE_SOURCE))
    if (kind === "excel") chat.current?.pickFile(".xlsx,.xls,.csv")
    if (kind === "ocr") chat.current?.say(`Upload ${samples.ocr.file}`, scan(samples.ocr.file))
    if (kind === "paste") chat.current?.prefill(samples.paste)
  }
  React.useImperativeHandle(ref, () => ({ intake }))

  const [issues] = React.useState(() => planIssues(p, cfg).length)
  return (
    <AssistantChat
      ref={chat}
      className={className}
      title={`Assistant ${cfg.module}`}
      subtitle="Import profiles, documents and source links, and adjust the plan. You select Add or Apply."
      intro={`Send a file, or paste a list of ${cfg.personNoun} or a document link to import data. I can also check schedule conflicts, move times, add steps and summarize the plan.${
        issues ? `\n\nThe plan currently has ${issues} points to review. Type "check conflicts" to see the details.` : ""
      }`}
      suggestions={[
        { label: cfg.intakeSources[0].label, onClick: () => intake("system") },
        { label: "Scan sample PDF", onClick: () => intake("ocr") },
        { label: "Paste sample list", onClick: () => intake("paste") },
        { label: "Link SharePoint", onClick: () => chat.current?.openLink() },
        ...cfg.assistantSuggestions,
      ]}
      respond={respond}
      onFile={onFile}
      onLink={onLink}
      linkSample={`https://congty.sharepoint.com/sites/HR/${cfg.module === "onboarding" ? "Onboarding/Tuan-dau" : "Offboarding/Mau-bien-ban"}`}
      placeholder={`Paste a list of ${cfg.personNoun}, a document link or a request`}
    />
  )
}
