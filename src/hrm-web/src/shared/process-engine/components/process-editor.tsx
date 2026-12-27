import * as React from "react"
import { Link } from "react-router-dom"
import { Check, Eye, User, Users } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, nowText, publishErrors, sendRemainingTickets, sortedSteps, stepDate } from "@/shared/process-engine/engine"
import { attachDoc, newLibraryItem, type Update } from "@/shared/process-engine/mutations"
import type { Process, Step } from "@/shared/process-engine/types"
import { LibraryPanel } from "@/shared/process-engine/components/library-panel"
import { PersonDrawer } from "@/shared/process-engine/components/person-drawer"
import { ProcessAssistant, type ProcessAssistantHandle } from "@/shared/process-engine/components/process-assistant"
import { PrepChecklist } from "@/shared/process-engine/components/prep-checklist"
import { StepTimeline } from "@/shared/process-engine/components/step-timeline"
import { TicketDrawer } from "@/shared/process-engine/components/ticket-drawer"
import { PROCESS_STATUS } from "@/shared/process-engine/status"
import { fmtDate, fromIso, WEEKDAY_SHORT, workingDaysBetween } from "@/shared/lib/dates"

type Props = {
  cfg: ProcessConfig
  process: Process
  update: Update
  /** Extra information in the header (for example the payment deadline in offboarding). */
  headerExtra?: React.ReactNode
  /** Extra buttons in the header (for example Close case). */
  headerActions?: React.ReactNode
  /** Runs after the plan is published or updated, with the published process. */
  onPublished?: (p: Process) => void
}

/**
 * Process editor (P-ONB-03 / P-OFB-02): preparation checklist at the top, step timeline in the middle,
 * right column with imported/exported documents and the assistant.
 */
export function ProcessEditor({ cfg, process: p, update, headerExtra, headerActions, onPublished }: Props) {
  const toast = useToast()
  const [ticketFor, setTicketFor] = React.useState<{ step: Step; person: string | null } | null>(null)
  const [viewTicket, setViewTicket] = React.useState<Step | null>(null)
  const [personId, setPersonId] = React.useState<string | null>(null)
  const [preview, setPreview] = React.useState(false)
  const [previewId, setPreviewId] = React.useState("")
  const [errors, setErrors] = React.useState<string[] | null>(null)
  const [confirming, setConfirming] = React.useState(false)
  const assistant = React.useRef<ProcessAssistantHandle>(null)
  const portal = cfg.module === "onboarding" ? "new hire portal" : "leaver portal"
  const toSend = p.steps.filter((s) => s.owner?.state === "none").length
  const viewer = p.people.find((x) => x.id === previewId) ?? p.people[0]
  const anchor = anchorOf(p)
  const st = PROCESS_STATUS[p.status]
  const touch: Update = (fn) => update((x) => ({ ...fn(x), updatedAt: nowText(cfg) }))

  const publish = () => {
    const e = publishErrors(p, cfg)
    if (e.length) {
      setErrors(e)
      return
    }
    setConfirming(true)
  }

  const confirmPublish = () => {
    const next: Process = { ...p, status: p.status === "draft" ? "running" : p.status, steps: p.steps.map(sendRemainingTickets) }
    touch(() => next)
    setConfirming(false)
    onPublished?.(next)
    toast(
      p.status !== "draft"
        ? `Plan updated. Sent ${toSend} tickets; the people in charge are notified of the changes.`
        : cfg.module === "onboarding"
          ? `Published. Sent ${toSend} tickets; the cases of ${p.people.length} people are on the Overview.`
          : `Published. Sent ${toSend} tickets and opened the ${portal} for ${p.people.length} people.`,
    )
  }

  return (
    <div className="flex h-full min-h-0 flex-col gap-3 p-4">
      <div className="flex flex-wrap items-start gap-3">
        <div className="min-w-[280px] flex-1">
          <nav className="hrm-caption flex items-center gap-1" aria-label="Breadcrumb">
            <Link to={cfg.listPath} className="hover:underline">
              {cfg.module === "onboarding" ? "Onboarding processes" : "Offboarding cases"}
            </Link>
            <span>›</span>
            <span>{p.name}</span>
          </nav>
          <div className="flex items-center gap-2">
            <label htmlFor="ed-name" className="sr-only">
              Process name
            </label>
            <Input
              id="ed-name"
              value={p.name}
              onChange={(e) => touch((x) => ({ ...x, name: e.target.value }))}
              className="h-[36px] max-w-[520px] border-transparent bg-transparent px-1 text-[24px] font-semibold hover:border-stroke1"
            />
            <StatusBadge tone={st.tone} icon={st.icon}>
              {st.label}
            </StatusBadge>
          </div>
          <div className="hrm-caption mt-1 flex flex-wrap items-center gap-2">
            <span className="flex items-center gap-1">
              {p.type === "single" ? <User className="size-3.5" /> : <Users className="size-3.5" />}
              {cfg.module === "onboarding" ? "Onboarding" : "Offboarding"} {p.type === "single" ? "one person" : "several people"}
            </span>
            <span>·</span>
            <label htmlFor="ed-anchor">{cfg.anchorLabel}</label>
            <Input
              id="ed-anchor"
              type="date"
              value={p.anchorDate}
              className="w-auto"
              onChange={(e) => {
                if (!e.target.value) return
                if (fromIso(e.target.value) <= cfg.clock) {
                  toast(`${cfg.anchorLabel} must be after today.`, "error")
                  return
                }
                touch((x) => ({ ...x, anchorDate: e.target.value }))
                toast(`Changed ${cfg.anchorLabel.toLowerCase()}. Deadlines and schedules of all steps were recalculated for the new date.`, "info")
              }}
            />
            <span>{WEEKDAY_SHORT[anchor.getDay()]}</span>
            {anchor > cfg.clock && <span>· in {workingDaysBetween(cfg.clock, anchor)} working days</span>}
            <span>·</span>
            <span>
              {p.people.length} {cfg.personNoun}
            </span>
            {headerExtra}
            <span>·</span>
            <span>Updated {p.updatedAt}</span>
          </div>
        </div>
        <div className="flex flex-wrap gap-2">
          <Button variant="outline" onClick={() => (p.people.length ? setPreview(true) : toast(`There are no ${cfg.personNoun} to preview yet.`, "info"))}>
            <Eye />
            View as {cfg.personNoun}
          </Button>
          <Button variant="ghost" onClick={() => {
              touch((x) => x)
              toast("Draft saved.", "info")
            }}>
            Save draft
          </Button>
          {headerActions}
          <Button onClick={publish}>
            <Check />
            {p.status === "draft" ? "Publish" : "Update plan"}
          </Button>
        </div>
      </div>

      <div className="grid min-h-0 flex-1 grid-cols-1 gap-3 xl:grid-cols-[minmax(0,1fr)_360px]">
        <div className="flex min-h-[560px] flex-col gap-3">
          <PrepChecklist cfg={cfg} process={p} update={touch} />
          <StepTimeline
            cfg={cfg}
            process={p}
            update={touch}
            onOpenPerson={setPersonId}
            onCreateTicket={(step, person) => setTicketFor({ step, person })}
            onViewTicket={setViewTicket}
            onIntake={(kind) => assistant.current?.intake(kind)}
          />
        </div>
        <aside className="flex min-h-[560px] flex-col gap-3" aria-label="Documents and assistant">
          <LibraryPanel
            process={p}
            onImport={(name) => touch((x) => ({ ...x, library: [newLibraryItem(name), ...x.library] }))}
            onAttach={(stepId, docId) => touch(attachDoc(stepId, docId))}
          />
          <ProcessAssistant key={p.id} ref={assistant} className="min-h-[320px] flex-1" cfg={cfg} process={p} update={touch} />
        </aside>
      </div>

      <TicketDrawer cfg={cfg} process={p} step={ticketFor?.step ?? null} person={ticketFor?.person ?? null} update={touch} onClose={() => setTicketFor(null)} />
      {personId && <PersonDrawer key={personId} cfg={cfg} process={p} personId={personId} update={touch} onClose={() => setPersonId(null)} />}

      <Dialog open={!!viewTicket} onOpenChange={(o) => !o && setViewTicket(null)}>
        <DialogContent className="sm:max-w-xl">
          <DialogHeader>
            <DialogTitle>{viewTicket?.ticket?.id} · {viewTicket?.ticket?.title}</DialogTitle>
            <DialogDescription>
              Send {viewTicket?.ticket?.to} · {viewTicket?.ticket?.by}
            </DialogDescription>
          </DialogHeader>
          <pre className="max-h-[60vh] overflow-y-auto rounded-lg bg-bg2 p-3 font-sans whitespace-pre-wrap">{viewTicket?.ticket?.description}</pre>
        </DialogContent>
      </Dialog>

      <Dialog open={preview} onOpenChange={setPreview}>
        <DialogContent className="sm:max-w-2xl">
          <DialogHeader>
            <DialogTitle>View as {cfg.personNoun}</DialogTitle>
            <DialogDescription>
              Content shown in the {portal} and on the shared tracking screen. Steps are the same for everyone; the line "For you" differs per person.
            </DialogDescription>
          </DialogHeader>
          {p.people.length > 1 && (
            <Field label="View as" htmlFor="pv-person">
              <NativeSelect id="pv-person" value={viewer?.id ?? ""} onChange={(e) => setPreviewId(e.target.value)}>
                {p.people.map((x) => (
                  <option key={x.id} value={x.id}>
                    {x.name || "No full name yet"}
                  </option>
                ))}
              </NativeSelect>
            </Field>
          )}
          {viewer && <div className="hrm-caption">{[viewer.name, viewer.title, viewer.dept].filter(Boolean).join(" · ")}</div>}
          <ol className="flex max-h-[52vh] flex-col gap-2 overflow-y-auto">
            {sortedSteps(p)
              .filter((s) => s.kind !== "people")
              .map((s) => (
                <li key={s.id} className="grid grid-cols-[120px_1fr] gap-3 rounded-lg border border-stroke2 p-2">
                  <div className="tabular-nums">
                    <div className="font-semibold">{s.deadlineOnly ? `Due ${s.start}` : s.start}</div>
                    <div className="hrm-caption">{fmtDate(stepDate(p, s))}</div>
                  </div>
                  <div>
                    <div className="font-semibold">{s.title}</div>
                    <div className="hrm-caption">{s.place}</div>
                    {s.personAction && <div className="mt-0.5">{s.personAction}</div>}
                    {viewer && s.variant && cfg.variants[s.variant] && (
                      <div className="mt-0.5 text-[12px] text-brand-fg">
                        For you:{" "}
                        {cfg.variants[s.variant].columns
                          .filter((c) => c.kind !== "readonly")
                          .map((c) => `${c.label}: ${(s.values[viewer.id]?.[c.key] ?? cfg.variants[s.variant!].defaultValue(c.key, viewer)) || "not available"}`)
                          .join(" · ")}
                      </div>
                    )}
                  </div>
                </li>
              ))}
          </ol>
        </DialogContent>
      </Dialog>

      <Dialog open={confirming} onOpenChange={setConfirming}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>{p.status === "draft" ? `Publish ${cfg.module} plan` : "Update plan"}</DialogTitle>
            <DialogDescription>
              Send {toSend} remaining tickets, open the {portal} for {p.people.length} people, and create the shared tracking screen with exactly these steps. {cfg.peopleLabel} and the people in charge are notified.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button variant="ghost" onClick={() => setConfirming(false)}>
              Cancel
            </Button>
            <Button onClick={confirmPublish}>{p.status === "draft" ? "Publish" : "Update"}</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={!!errors} onOpenChange={(o) => !o && setErrors(null)}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Cannot publish yet</DialogTitle>
            <DialogDescription>Fix the {errors?.length} errors below, then publish again.</DialogDescription>
          </DialogHeader>
          <ul className="list-disc pl-5">
            {errors?.map((e) => (
              <li key={e}>{e}</li>
            ))}
          </ul>
          <DialogFooter>
            <Button onClick={() => setErrors(null)}>Got it</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
