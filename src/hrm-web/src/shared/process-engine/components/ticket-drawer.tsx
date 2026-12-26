import * as React from "react"
import { Sparkles, Ticket } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { Sheet } from "@/shared/components/ui/sheet"
import { AiSuggestion, Segmented } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, nowText, stepDate } from "@/shared/process-engine/engine"
import { patchStep, type Update } from "@/shared/process-engine/mutations"
import type { Process, Step } from "@/shared/process-engine/types"
import { addWorkingDays, fmtDate, normalize, toIso } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

type Props = {
  cfg: ProcessConfig
  process: Process
  step: Step | null
  /** Specific recipient; if missing, the ticket goes to the department. */
  person: string | null
  update: Update
  onClose: () => void
}

const mailOf = (name: string) => {
  const w = normalize(name).split(" ").filter(Boolean)
  return w.length > 1 ? `${w[w.length - 1]}.${w.slice(0, -1).map((x) => x[0]).join("")}@congty.vn` : `${w[0] || "support"}@congty.vn`
}

/** Drawer for creating a custom ticket (F-ONB-21, UC-ONB-15): template or AI summary, ticket only or with email. */
export function TicketDrawer({ cfg, process: p, step, person, update, onClose }: Props) {
  const toast = useToast()
  const open = !!step
  const s = step
  const [mode, setMode] = React.useState<"ticket" | "email">("ticket")
  const [tpl, setTpl] = React.useState(cfg.ticketTemplates[0]?.key ?? "")
  const [title, setTitle] = React.useState("")
  const [desc, setDesc] = React.useState("")
  const [descAi, setDescAi] = React.useState<string | null>(null)
  const [usedAi, setUsedAi] = React.useState(false)
  const [incOut, setIncOut] = React.useState(true)
  const [incVar, setIncVar] = React.useState(true)
  const [due, setDue] = React.useState("")
  const [mail, setMail] = React.useState({ to: "", subject: "", body: "" })
  const [errors, setErrors] = React.useState<Record<string, string>>({})

  const when = s ? `${s.deadlineOnly ? "due " + s.start : s.start + (s.end ? "–" + s.end : "")} on ${fmtDate(stepDate(p, s))}` : ""
  const people = p.people.map((x) => `• ${x.name} · ${x.title || "no job title yet"} · ${x.dept || "no department yet"}`).join("\n")
  const recipient = person || s?.owner?.dept || ""

  const fromTemplate = React.useCallback(
    (key: string) => {
      if (!s) return ""
      const t = cfg.ticketTemplates.find((x) => x.key === key)
      return `${cfg.module === "onboarding" ? "Onboarding" : "Offboarding"} batch ${fmtDate(anchorOf(p))} · ${p.people.length} ${cfg.personNoun}\nStep: ${s.title}\nTime: ${when}\nLocation: ${s.place || "—"}\n\n${t ? t.body(s.title) : ""}\n\n${cfg.peopleLabel}:\n${people}\n\nPlease accept or decline the ticket before 17:00 ${fmtDate(addWorkingDays(cfg.clock, 1))}.`
    },
    [cfg, p, s, when, people],
  )

  /* Reinitialize when the drawer opens for another step (state is adjusted during render, no effect). */
  const initKey = s ? `${s.id}|${person ?? ""}` : ""
  const [initFor, setInitFor] = React.useState("")
  if (s && initFor !== initKey) {
    setInitFor(initKey)
    const key = cfg.ticketTemplates.find((t) => normalize(s.title).includes(normalize(t.label).split(":")[0].split(",")[0]))?.key ?? cfg.ticketTemplates[cfg.ticketTemplates.length - 1]?.key ?? ""
    setTpl(key)
    setTitle(`[${cfg.module === "onboarding" ? "Onboarding" : "Offboarding"} ${fmtDate(anchorOf(p))}] ${s.title}`)
    setDesc(fromTemplate(key))
    setDescAi(null)
    setUsedAi(false)
    setMode("ticket")
    setIncOut(true)
    setIncVar(!!s.variant)
    setDue(toIso(addWorkingDays(cfg.clock, 1)))
    setMail({ to: person ? mailOf(person) : "", subject: "", body: "" })
    setErrors({})
  }
  if (!s && initFor) setInitFor("")

  if (!s) return null

  const aiSummary = () => {
    const outs = s.outcomes.map((o) => `• ${o.text} · ${o.who}`).join("\n") || "• No"
    const variant = s.variant ? cfg.variants[s.variant] : null
    const per = variant
      ? `\n\nRequests per person:\n${p.people
          .map((x) => `• ${x.name}: ${variant.columns.filter((c) => c.kind !== "readonly").map((c) => `${c.label} ${s.values[x.id]?.[c.key] ?? variant.defaultValue(c.key, x)}`).join(", ")}`)
          .join("\n")}`
      : ""
    return `Request summary\n${s.title} for ${p.people.length} ${cfg.personNoun}, ${when}, at ${s.place || "has no location"}.${s.personAction ? `\nFor ${cfg.personNoun}: ${s.personAction}.` : ""}\n\n${cfg.peopleLabel}:\n${people}${per}\n\nExpected results (mark as done on the ticket):\n${outs}\n\nPlease accept or decline before 17:00 ${fmtDate(addWorkingDays(cfg.clock, 1))} so HR can reassign in time.`
  }

  const submit = () => {
    const e: Record<string, string> = {}
    if (!title.trim()) e.title = "Enter the ticket title."
    if (!desc.trim()) e.desc = "Enter a description, or choose a template / ask AI to summarize."
    if (mode === "email" && !/^[^@\s]+@[^@\s]+\.[^@\s]+(\s*,\s*[^@\s]+@[^@\s]+\.[^@\s]+)*$/.test(mail.to.trim())) e.to = "Enter valid recipient emails, separated by commas."
    setErrors(e)
    if (Object.keys(e).length) return
    const id = `TK-${4100 + Math.floor(Math.random() * 800)}`
    const by = `${cfg.hrName} · ${usedAi ? "Summarized by AI, edited by HR" : "from template"}`
    update((proc) => {
      const next = patchStep(s.id, (st) => ({
        ...st,
        owner: st.owner
          ? person
            ? { mode: "person", dept: cfg.members.find((m) => m.name === person)?.dept ?? st.owner.dept, person, state: "pending" }
            : { ...st.owner, mode: "dept", state: "sent", person: undefined }
          : st.owner,
        ticket: { id, title, description: desc, to: recipient, withEmail: mode === "email", by },
      }))(proc)
      const exp = [
        { id: uid("e"), type: "TK" as const, name: `${id} · ${s.title}`, by, ai: usedAi, at: nowText(cfg), stepId: s.id, body: desc },
        ...(mode === "email"
          ? [{ id: uid("e"), type: "EML" as const, name: `Email: ${mail.subject || title}`, by: `${cfg.hrName} sent`, ai: false, at: nowText(cfg), stepId: s.id, body: `To: ${mail.to}\nSubject: ${mail.subject || title}\n\n${mail.body || desc}` }]
          : []),
      ]
      return { ...next, exported: [...exp, ...next.exported] }
    })
    toast(`Created ${id} for ${recipient}${mode === "email" ? " and sent an email" : ""}. ${person ? "Waiting for acceptance before 17:00 " + fmtDate(addWorkingDays(cfg.clock, 1)) + "." : "Waiting for the department to assign someone."}`)
    onClose()
  }

  return (
    <Sheet
      open={open}
      onOpenChange={(o) => !o && onClose()}
      title={person ? `Create ticket for ${person}` : "Create ticket for the department"}
      description={`Step: ${s.title} · ${fmtDate(stepDate(p, s))}`}
      width={560}
      footer={
        <>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button onClick={submit}>
            <Ticket />
            {mode === "email" ? "Create ticket and send email" : "Create ticket"}
          </Button>
        </>
      }
    >
      <Field label="Recipient">
        <div className="flex h-9 items-center rounded-sm bg-bg3 px-3">{recipient}</div>
      </Field>
      <Field label="Delivery">
        <Segmented
          label="Delivery"
          value={mode}
          onChange={setMode}
          options={[
            { value: "ticket", label: "Create ticket only" },
            { value: "email", label: "Ticket and email" },
          ]}
        />
      </Field>
      <Field label="Title" htmlFor="tk-title" required error={errors.title}>
        <Input id="tk-title" value={title} onChange={(e) => setTitle(e.target.value)} aria-invalid={!!errors.title} />
      </Field>
      <div className="grid grid-cols-[1fr_auto] items-end gap-2">
        <Field label="Description template" htmlFor="tk-tpl">
          <NativeSelect
            id="tk-tpl"
            value={tpl}
            onChange={(e) => {
              setTpl(e.target.value)
              setDesc(fromTemplate(e.target.value))
              setUsedAi(false)
            }}
          >
            {cfg.ticketTemplates.map((t) => (
              <option key={t.key} value={t.key}>
                {t.label}
              </option>
            ))}
          </NativeSelect>
        </Field>
        <Button variant="outline" onClick={() => setDescAi(aiSummary())}>
          <Sparkles />
          Ask AI to summarize
        </Button>
      </div>
      {descAi && (
        <AiSuggestion
          meta="Summarizes the step, expected results and per-person table. HR checks it before creating the ticket."
          onApply={() => {
            setDesc(descAi)
            setUsedAi(true)
            setDescAi(null)
          }}
          onDismiss={() => setDescAi(null)}
        >
          {descAi}
        </AiSuggestion>
      )}
      <Field label="Description for the recipient" htmlFor="tk-desc" required error={errors.desc}>
        <Textarea id="tk-desc" value={desc} onChange={(e) => setDesc(e.target.value)} rows={10} aria-invalid={!!errors.desc} />
      </Field>
      <div className="flex flex-col gap-2">
        <label className="flex items-center gap-2">
          <Checkbox checked={incOut} onChange={(e) => setIncOut(e.target.checked)} />
          Attachments {s.outcomes.length} expected results (the recipient marks them as done on the ticket)
        </label>
        {s.variant && (
          <label className="flex items-center gap-2">
            <Checkbox checked={incVar} onChange={(e) => setIncVar(e.target.checked)} />
            Attach table "{cfg.variants[s.variant].label}"
          </label>
        )}
      </div>
      <Field label="Accept by" htmlFor="tk-due" hint="Default 17:00 on the next working day (BR-ONB-17).">
        <Input id="tk-due" type="date" value={due} onChange={(e) => setDue(e.target.value)} />
      </Field>
      {mode === "email" && (
        <div className="flex flex-col gap-3 rounded-xl border border-stroke2 p-3">
          <Field label="Send to" htmlFor="tk-to" required error={errors.to}>
            <Input id="tk-to" value={mail.to} onChange={(e) => setMail({ ...mail, to: e.target.value })} placeholder="ten.ho@congty.vn" aria-invalid={!!errors.to} />
          </Field>
          <Field label="Email subject" htmlFor="tk-subj">
            <Input id="tk-subj" value={mail.subject} onChange={(e) => setMail({ ...mail, subject: e.target.value })} placeholder={title} />
          </Field>
          <Field label="Email content" htmlFor="tk-body" hint="Leave empty to use the ticket description. The email is sent only when you select the send button (BR-ONB-10).">
            <Textarea id="tk-body" value={mail.body} onChange={(e) => setMail({ ...mail, body: e.target.value })} rows={5} />
          </Field>
        </div>
      )}
    </Sheet>
  )
}
