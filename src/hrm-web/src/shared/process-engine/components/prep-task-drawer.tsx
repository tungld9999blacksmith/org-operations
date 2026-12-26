import * as React from "react"
import { Check, FileText, Send, Sparkles, X } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { Sheet } from "@/shared/components/ui/sheet"
import { AiSuggestion } from "@/shared/components/primitives"
import { ReasonDialog } from "@/shared/components/reason-dialog"
import { useToast } from "@/shared/components/toast"
import type { AgentDraft, ProcessConfig } from "@/shared/process-engine/config"
import { nowText, prepTime, sortedSteps } from "@/shared/process-engine/engine"
import { patchPrep, type Update } from "@/shared/process-engine/mutations"
import type { PrepNote, PrepTask, Process } from "@/shared/process-engine/types"
import { WhoSelect } from "@/shared/process-engine/components/who-select"
import { dayLabel, fmtDate } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

const COMMANDS: [string, string][] = [
  ["/draft", "Draft the content for this task"],
  ["/summarize", "Summarize the attached documents"],
  ["/subtasks", "Split into smaller tasks"],
  ["/email", "Draft an email to the people involved"],
]

/** Draft used when the module has no draft of its own. */
function commonDraft(cfg: ProcessConfig, p: Process, c: PrepTask, cmd: string, prompt: string): AgentDraft {
  const docs = c.docs.map((d) => p.library.find((l) => l.id === d)?.name).filter(Boolean)
  const due = fmtDate(prepTime(p, c.offset, false, cfg).dueAt)
  if (cmd === "/subtasks") {
    const subtasks = [`Check the existing content of "${c.text}"`, `Ask ${c.who} to confirm the parts to update`, "Save the new version to the document library"]
    return { text: `Split "${c.text}" into ${subtasks.length} tasks left:\n${subtasks.map((s) => `• ${s}`).join("\n")}`, subtasks }
  }
  if (cmd === "/summarize")
    return { text: docs.length ? `Attached documents: ${docs.join(", ")}.\nThe summary will be available once the AI service is connected.` : "This task has no attached documents. Attach one from Imported documents, then run /summarize again." }
  if (cmd === "/email") return { text: `Hello ${c.who},\nHuman Resources asks you to complete "${c.text}" before ${due}.\nThank you.\n${cfg.hrName}` }
  return { text: `${prompt ? `As requested "${prompt}":\n` : ""}Proposal for "${c.text}":\n• Assignee: ${c.who}\n• Complete before ${due}\n• Report the result in the checklist and attach related documents` }
}

/** Details of one preparation task: notes, documents and agent drafts. Drafts wait for Apply or Skip. */
export function PrepTaskDrawer({ cfg, process: p, taskId, update, onClose }: { cfg: ProcessConfig; process: Process; taskId: string; update: Update; onClose: () => void }) {
  const toast = useToast()
  const c = p.prep.find((x) => x.id === taskId)
  const [text, setText] = React.useState("")
  const [prompt, setPrompt] = React.useState<string | null>(null)
  const [active, setActive] = React.useState(0)
  const [menuClosed, setMenuClosed] = React.useState(false)
  const [removing, setRemoving] = React.useState(false)
  const inputRef = React.useRef<HTMLTextAreaElement>(null)
  if (!c) return null

  const slash = /^\/(\w*)$/.exec(text)
  const options = slash && !menuClosed ? COMMANDS.filter(([cmd]) => cmd.startsWith(`/${slash[1]}`)) : []
  const patch = (fn: (t: PrepTask) => PrepTask) => update(patchPrep(c.id, fn))
  const addNote = (n: Omit<PrepNote, "at">) => patch((x) => ({ ...x, notes: [...x.notes, { ...n, at: nowText(cfg) }] }))
  const draft = (cmd: string, ask: string, label = cmd) => {
    const out = cfg.agentDraft?.(p, c, cmd, ask) ?? commonDraft(cfg, p, c, cmd, ask)
    addNote({ who: "AI", text: out.text, ai: { cmd: label, subtasks: out.subtasks } })
  }
  const choose = (cmd: string) => {
    setText(`${cmd} `)
    inputRef.current?.focus()
  }
  const send = () => {
    const v = text.trim()
    if (!v) {
      toast("Enter a note, or type / to call the agent.", "info")
      return
    }
    const m = /^(\/\w+)\s*([\s\S]*)$/.exec(v)
    if (m && COMMANDS.some(([cmd]) => cmd === m[1])) draft(m[1], m[2])
    else addNote({ who: cfg.hrName, text: v })
    setText("")
  }
  const askAgent = () => {
    if (prompt === null) {
      setPrompt("")
      return
    }
    draft("/draft", prompt.trim(), "Ask the agent")
    setPrompt(null)
  }
  const apply = (index: number, note: PrepNote) => {
    const sub = note.ai?.subtasks
    const done = sub ? `Added ${sub.length} tasks to the checklist.` : "Saved as the content of this task. View it in Exported documents."
    update((x) => {
      const at = x.prep.findIndex((t) => t.id === c.id)
      const prep = x.prep.map((t) => (t.id === c.id ? { ...t, notes: t.notes.map((n, i) => (i === index ? { ...n, ai: { ...n.ai!, done } } : n)) } : t))
      if (sub) prep.splice(at + 1, 0, ...sub.map((s) => ({ id: uid("c"), text: s, done: false, who: c.who, offset: c.offset, stepId: c.stepId, notes: [], docs: [] })))
      return {
        ...x,
        prep,
        exported: sub
          ? x.exported
          : [{ id: uid("e"), type: "AI" as const, name: `${c.text} · drafted by AI`, by: `Drafted by AI · ${cfg.hrName} applied`, ai: true, at: nowText(cfg), stepId: c.stepId, body: note.text }, ...x.exported],
      }
    })
    toast(done)
  }

  return (
    <>
      <Sheet
        open
        onOpenChange={(o) => !o && onClose()}
        title={c.text}
        description={`Prep task · due ${dayLabel(c.offset, cfg.anchorShort)} · ${fmtDate(prepTime(p, c.offset, c.done, cfg).dueAt)}`}
        footer={
          <div className="flex w-full flex-col gap-2">
            {prompt !== null && (
              <Field label="What do you want the agent to do?" htmlFor="pt-prompt">
                <Input
                  id="pt-prompt"
                  autoFocus
                  value={prompt}
                  onChange={(e) => setPrompt(e.target.value)}
                  onKeyDown={(e) => {
                    if (e.key === "Enter" && !e.nativeEvent.isComposing) askAgent()
                  }}
                  placeholder="For example: draft an email reminding the manager to confirm the buddy before Friday"
                />
              </Field>
            )}
            {options.length > 0 && (
              <div id="pt-slash" role="listbox" aria-label="Agent command" className="flex flex-col rounded-lg border border-stroke2 bg-bg1 p-1 shadow-sh8">
                {options.map(([cmd, label], i) => (
                  <button
                    key={cmd}
                    id={`pt-slash-${i}`}
                    type="button"
                    role="option"
                    aria-selected={i === active}
                    onClick={() => choose(cmd)}
                    className={cn("flex min-h-[36px] items-center gap-3 rounded px-2 text-left hover:bg-bg3", i === active && "bg-brand-bg2")}
                  >
                    <code className="w-20 text-[13px] font-semibold">{cmd}</code>
                    <span>{label}</span>
                  </button>
                ))}
              </div>
            )}
            <label htmlFor="pt-note" className="sr-only">
              Note
            </label>
            <Textarea
              ref={inputRef}
              id="pt-note"
              rows={2}
              value={text}
              aria-controls={options.length ? "pt-slash" : undefined}
              aria-activedescendant={options.length ? `pt-slash-${active}` : undefined}
              onChange={(e) => {
                setText(e.target.value)
                setActive(0)
                setMenuClosed(false)
              }}
              onKeyDown={(e) => {
                if (e.nativeEvent.isComposing) return
                if (options.length) {
                  const move = { ArrowDown: 1, ArrowUp: -1 }[e.key]
                  if (move) setActive((active + move + options.length) % options.length)
                  else if (e.key === "Enter" || e.key === "Tab") choose(options[active][0])
                  else if (e.key === "Escape") setMenuClosed(true)
                  else return
                  e.preventDefault()
                  e.stopPropagation()
                } else if (e.key === "Enter" && (e.ctrlKey || e.metaKey)) {
                  e.preventDefault()
                  send()
                }
              }}
              placeholder="Add a note. Type / to call the agent: /draft, /summarize, /subtasks, /email"
            />
            <div className="flex flex-wrap items-center gap-2">
              <Button variant="destructive" onClick={() => setRemoving(true)}>
                Delete task
              </Button>
              <span className="flex-1" />
              <Button variant="outline" onClick={askAgent}>
                <Sparkles className="text-sapphire-fg" />
                Ask the agent
              </Button>
              <Button onClick={send}>
                <Send />
                Send
              </Button>
            </div>
          </div>
        }
      >
        <label className="flex min-h-[36px] items-center gap-2 self-start">
          <Checkbox checked={c.done} onChange={(e) => patch((x) => ({ ...x, done: e.target.checked }))} />
          This task is done
        </label>
        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
          <div className="flex min-w-0 flex-col gap-1">
            <span className="text-[12px] leading-4 font-semibold text-fg2" aria-hidden>
              Assignee
            </span>
            <WhoSelect
              cfg={cfg}
              process={p}
              id="pt-who"
              label="Assignee"
              value={c.who}
              onChange={(v) => {
                patch((x) => ({ ...x, who: v }))
                toast(`Assigned "${c.text}" to ${v}.`, "info")
              }}
              className="w-full max-w-none"
            />
          </div>
          <Field label="Link to step" htmlFor="pt-step">
            <NativeSelect id="pt-step" value={c.stepId ?? ""} onChange={(e) => patch((x) => ({ ...x, stepId: e.target.value || null }))}>
              <option value="">Not linked to a step</option>
              {sortedSteps(p)
                .filter((s) => s.kind !== "people")
                .map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.title}
                  </option>
                ))}
            </NativeSelect>
          </Field>
        </div>
        <Field label="Documents" htmlFor="pt-doc">
          {c.docs.length > 0 && (
            <div className="flex flex-wrap gap-1.5">
              {c.docs.map((d) => {
                const doc = p.library.find((l) => l.id === d)
                return doc ? (
                  <span key={d} className="inline-flex min-h-[36px] items-center gap-1 rounded-sm border border-stroke2 bg-bg1 pr-0.5 pl-2 text-[12px]">
                    <FileText className="size-3.5" aria-hidden />
                    {doc.name}
                    <Button variant="ghost" size="icon-xs" aria-label={`Remove ${doc.name}`} onClick={() => patch((x) => ({ ...x, docs: x.docs.filter((y) => y !== d) }))}>
                      <X />
                    </Button>
                  </span>
                ) : null
              })}
            </div>
          )}
          <NativeSelect id="pt-doc" value="" onChange={(e) => e.target.value && patch((x) => ({ ...x, docs: [...x.docs, e.target.value] }))}>
            <option value="">+ Attach from Imported documents</option>
            {p.library
              .filter((l) => !c.docs.includes(l.id))
              .map((l) => (
                <option key={l.id} value={l.id}>
                  {l.name}
                </option>
              ))}
          </NativeSelect>
        </Field>
        <section className="flex flex-col gap-2" aria-live="polite">
          <h3 className="text-[12px] font-semibold text-fg2">Notes and discussion</h3>
          {c.notes.length === 0 && <span className="hrm-caption">No notes yet.</span>}
          {c.notes.map((n, i) =>
            n.ai ? (
              <AiSuggestion
                key={i}
                label={`AI suggestion · ${n.ai.cmd} · ${n.at}`}
                meta={
                  n.ai.done && (
                    <span className="flex items-center gap-1">
                      <Check className="size-3.5" aria-hidden />
                      {n.ai.done}
                    </span>
                  )
                }
                onApply={n.ai.done ? undefined : () => apply(i, n)}
                onDismiss={n.ai.done ? undefined : () => patch((x) => ({ ...x, notes: x.notes.filter((_, j) => j !== i) }))}
              >
                {n.text}
              </AiSuggestion>
            ) : (
              <div key={i} className="rounded-lg bg-bg2 p-2">
                <div className="hrm-caption">
                  {n.who} · {n.at}
                </div>
                <div className="whitespace-pre-line">{n.text}</div>
              </div>
            ),
          )}
        </section>
      </Sheet>
      {removing && (
        <ReasonDialog
          title="Delete prep task"
          description={`Delete "${c.text}" and its notes from the checklist.`}
          requiredMessage="Enter the reason for removal."
          confirmLabel="Delete task"
          destructive
          onClose={() => setRemoving(false)}
          onConfirm={() => {
            update((x) => ({ ...x, prep: x.prep.filter((y) => y.id !== c.id) }))
            toast("Task deleted.", "info")
            onClose()
          }}
        />
      )}
    </>
  )
}
