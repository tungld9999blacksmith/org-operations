import * as React from "react"
import { AlertTriangle, CalendarDays, ChevronDown, FileText, Pencil, Sparkles } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/components/ui/button"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/components/ui/field"
import { Sheet } from "@/components/ui/sheet"
import { AiSuggestion, ProgressBar } from "@/components/hrm/primitives"
import { useToast } from "@/components/hrm/toast"
import type { ProcessConfig } from "@/features/process-engine/config"
import { nowText, prepTime } from "@/features/process-engine/engine"
import { patchPrep, type Update } from "@/features/process-engine/mutations"
import type { Process } from "@/features/process-engine/types"
import { WhoSelect, WhoTag } from "@/features/process-engine/components/who-select"
import { dayLabel, fmtDate } from "@/lib/dates"
import { uid } from "@/lib/store"

/** Preparation checklist as a dropdown (F-ONB-03): assignee, deadline relative to the anchor, notes, documents, agent. */
export function PrepChecklist({ cfg, process: p, update }: { cfg: ProcessConfig; process: Process; update: Update }) {
  const [open, setOpen] = React.useState(false)
  const [text, setText] = React.useState("")
  const [who, setWho] = React.useState(cfg.hrName)
  const [openId, setOpenId] = React.useState<string | null>(null)
  const done = p.prep.filter((c) => c.done).length
  const next = p.prep.find((c) => !c.done)
  const nLate = p.prep.filter((c) => prepTime(p, c.offset, c.done, cfg).status === "OVERDUE").length

  return (
    <section className="rounded-xl border border-stroke2 bg-bg1">
      <button
        type="button"
        aria-expanded={open}
        aria-controls="prep-body"
        onClick={() => setOpen(!open)}
        className="flex w-full flex-wrap items-center gap-x-3 gap-y-1 px-4 py-3 text-left"
      >
        <span className="hrm-subtitle2">Preparation checklist</span>
        <span className="hrm-caption min-w-0 flex-1 truncate">
          {nLate > 0 && <span className="font-semibold text-err-fg">{nLate} tasks overdue · </span>}
          {next ? `Next: ${next.text}` : "All tasks done"}
        </span>
        <ProgressBar value={p.prep.length ? (done / p.prep.length) * 100 : 0} label={`${done} of ${p.prep.length} tasks`} className="w-36" />
        <span className="hrm-caption tabular-nums">
          {done}/{p.prep.length}
        </span>
        <ChevronDown className={cn("size-4 transition-transform", open && "rotate-180")} aria-hidden />
      </button>
      {open && (
        <div id="prep-body" className="border-t border-stroke2 px-4 py-3">
          <ul className="flex max-h-[300px] flex-col divide-y divide-stroke2 overflow-y-auto">
            {p.prep.map((c) => {
              const t = prepTime(p, c.offset, c.done, cfg)
              return (
                <li key={c.id} className="flex items-start gap-2 py-2">
                  <Checkbox
                    className="mt-0.5"
                    checked={c.done}
                    aria-label={`Mark as done: ${c.text}`}
                    onChange={(e) => update(patchPrep(c.id, (x) => ({ ...x, done: e.target.checked })))}
                  />
                  <div className="min-w-0 flex-1">
                    <button type="button" className={cn("text-left hover:text-brand-fg hover:underline", c.done && "text-fg3 line-through")} onClick={() => setOpenId(c.id)}>
                      {c.text}
                    </button>
                    <div className="mt-0.5 flex flex-wrap items-center gap-2 text-[12px] text-fg3">
                      <WhoTag who={c.who} cfg={cfg} />
                      <span className={cn("flex items-center gap-1", t.status === "OVERDUE" && "font-semibold text-err-fg", t.status === "DUE_SOON" && "font-semibold text-warn-fg")}>
                        {t.status === "OVERDUE" ? <AlertTriangle className="size-3" /> : <CalendarDays className="size-3" />}
                        {t.status === "OVERDUE" ? "Overdue · " : t.status === "DUE_SOON" ? "Due soon · " : ""}due {fmtDate(t.dueAt)}
                      </span>
                      {c.notes.length > 0 && (
                        <span className="flex items-center gap-1">
                          <Pencil className="size-3" />
                          {c.notes.length}
                        </span>
                      )}
                      {c.docs.length > 0 && (
                        <span className="flex items-center gap-1">
                          <FileText className="size-3" />
                          {c.docs.length}
                        </span>
                      )}
                    </div>
                  </div>
                </li>
              )
            })}
          </ul>
          <form
            className="mt-2 flex flex-wrap gap-2"
            onSubmit={(e) => {
              e.preventDefault()
              if (!text.trim()) return
              update((x) => ({ ...x, prep: [...x.prep, { id: uid("c"), text: text.trim(), done: false, who, offset: -3, stepId: null, notes: [], docs: [] }] }))
              setText("")
            }}
          >
            <label htmlFor="ck-new" className="sr-only">
              Add prep task
            </label>
            <Input id="ck-new" value={text} onChange={(e) => setText(e.target.value)} placeholder="+ Add a prep task" className="min-w-[220px] flex-1" />
            <WhoSelect cfg={cfg} process={p} id="ck-who" label="Assignee" value={who} onChange={setWho} className="h-9" />
            <Button type="submit" variant="outline">
              Add
            </Button>
          </form>
        </div>
      )}
      <PrepTaskDrawer key={openId ?? "none"} cfg={cfg} process={p} taskId={openId} update={update} onClose={() => setOpenId(null)} />
    </section>
  )
}

const COMMANDS: [string, string][] = [
  ["/soan", "Draft the content"],
  ["/tomtat", "Summarize the attached document"],
  ["/viecnho", "Split into subtasks"],
  ["/email", "Draft a reminder email to the assignee"],
]

function PrepTaskDrawer({ cfg, process: p, taskId, update, onClose }: { cfg: ProcessConfig; process: Process; taskId: string | null; update: Update; onClose: () => void }) {
  const toast = useToast()
  const c = p.prep.find((x) => x.id === taskId)
  const [note, setNote] = React.useState("")
  const [ai, setAi] = React.useState<{ cmd: string; text: string } | null>(null)
  if (!c) return null
  const docs = c.docs.map((d) => p.library.find((l) => l.id === d)?.name).filter(Boolean) as string[]

  const run = (cmd: string) => {
    const text =
      cmd === "/viecnho"
        ? `• Check the current content of "${c.text}"\n• List the parts to update, send them to ${c.who} for confirmation\n• Update and save the new version to the document library\n• Mark as done and notify HR`
        : cmd === "/tomtat"
          ? docs.length
            ? `Summary of ${docs.join(", ")}:\n• The main content is still usable\n• To update: organization chart, list of support offices\n• No change to the working hours policy`
            : "This task has no attached document to summarize."
          : cmd === "/email"
            ? `Hello ${c.who},\nHuman Resources asks you to complete "${c.text}" before ${fmtDate(prepTime(p, c.offset, false, cfg).dueAt)}.\nThank you.\n${cfg.hrName}`
            : `Draft for "${c.text}":\n${c.text} cho ${p.people.length} ${cfg.personNoun} of ${p.name}. Assignee: ${c.who}.`
    setAi({ cmd, text })
  }

  return (
    <Sheet
      open
      onOpenChange={(o) => !o && onClose()}
      title={c.text}
      description={`Prep task · due ${dayLabel(c.offset, cfg.anchorShort)} · ${fmtDate(prepTime(p, c.offset, c.done, cfg).dueAt)}`}
      footer={
        <Button
          variant="destructive"
          onClick={() => {
            update((x) => ({ ...x, prep: x.prep.filter((y) => y.id !== c.id) }))
            onClose()
          }}
        >
          Delete task
        </Button>
      }
    >
      <div className="grid grid-cols-2 gap-3">
        <Field label="Assignee" htmlFor="pt-who">
          <WhoSelect cfg={cfg} process={p} id="pt-who" label="Assignee" value={c.who} onChange={(v) => update(patchPrep(c.id, (x) => ({ ...x, who: v })))} className="h-9 max-w-none" />
        </Field>
        <Field label="Link to step" htmlFor="pt-step">
          <NativeSelect id="pt-step" value={c.stepId ?? ""} onChange={(e) => update(patchPrep(c.id, (x) => ({ ...x, stepId: e.target.value || null })))}>
            <option value="">Not linked to a step</option>
            {p.steps
              .filter((s) => s.kind !== "people")
              .map((s) => (
                <option key={s.id} value={s.id}>
                  {s.title}
                </option>
              ))}
          </NativeSelect>
        </Field>
      </div>
      <div className="flex flex-col gap-2">
        <div className="text-[12px] font-semibold text-fg2">Ask the agent</div>
        <div className="flex flex-wrap gap-2">
          {COMMANDS.map(([cmd, label]) => (
            <Button key={cmd} variant="outline" size="sm" onClick={() => run(cmd)} title={label}>
              <Sparkles />
              {cmd}
            </Button>
          ))}
        </div>
        {ai && (
          <AiSuggestion
            label={`AI suggestion · ${ai.cmd}`}
            onApply={() => {
              if (ai.cmd === "/viecnho")
                update((x) => ({
                  ...x,
                  prep: [
                    ...x.prep,
                    ...ai.text.split("\n").map((l) => ({ id: uid("c"), text: l.replace(/^•\s*/, ""), done: false, who: c.who, offset: c.offset, stepId: c.stepId, notes: [], docs: [] })),
                  ],
                }))
              else
                update(
                  patchPrep(c.id, (x) => ({ ...x, notes: [...x.notes, { who: `Drafted by AI · ${cfg.hrName} applied`, at: nowText(cfg), text: ai.text }] })),
                )
              update((x) => ({ ...x, exported: [{ id: uid("e"), type: "AI", name: `${ai.cmd} · ${c.text}`, by: `AI · ${cfg.hrName} applied`, ai: true, at: nowText(cfg), stepId: c.stepId, body: ai.text }, ...x.exported] }))
              toast("Applied. The content was added to the exported documents.")
              setAi(null)
            }}
            onDismiss={() => setAi(null)}
          >
            {ai.text}
          </AiSuggestion>
        )}
      </div>
      <div className="flex flex-col gap-2">
        <div className="text-[12px] font-semibold text-fg2">Note</div>
        {c.notes.length === 0 && <span className="hrm-caption">No notes yet.</span>}
        {c.notes.map((n, i) => (
          <div key={i} className="rounded-lg bg-bg2 p-2">
            <div className="hrm-caption">
              {n.who} · {n.at}
            </div>
            <div className="whitespace-pre-line">{n.text}</div>
          </div>
        ))}
        <form
          className="flex flex-col gap-2"
          onSubmit={(e) => {
            e.preventDefault()
            if (!note.trim()) return
            update(patchPrep(c.id, (x) => ({ ...x, notes: [...x.notes, { who: cfg.hrName, at: nowText(cfg), text: note.trim() }] })))
            setNote("")
          }}
        >
          <label htmlFor="pt-note" className="sr-only">
            Add a note
          </label>
          <Textarea id="pt-note" rows={2} value={note} onChange={(e) => setNote(e.target.value)} placeholder="Add a note" />
          <Button type="submit" variant="outline" className="self-start">
            Save note
          </Button>
        </form>
      </div>
      <Field label="Documents">
        <div className="flex flex-col gap-1">
          {docs.length === 0 && <span className="hrm-caption">No documents yet.</span>}
          {docs.map((d) => (
            <span key={d} className="flex items-center gap-1">
              <FileText className="size-3.5 text-fg3" aria-hidden />
              {d}
            </span>
          ))}
          <NativeSelect
            aria-label="Attach a document"
            value=""
            className="h-8"
            onChange={(e) => e.target.value && update(patchPrep(c.id, (x) => ({ ...x, docs: [...x.docs, e.target.value] })))}
          >
            <option value="">+ Attach from imported documents</option>
            {p.library
              .filter((l) => !c.docs.includes(l.id))
              .map((l) => (
                <option key={l.id} value={l.id}>
                  {l.name}
                </option>
              ))}
          </NativeSelect>
        </div>
      </Field>
    </Sheet>
  )
}
