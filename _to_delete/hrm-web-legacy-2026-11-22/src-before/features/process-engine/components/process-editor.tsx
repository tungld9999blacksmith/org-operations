import * as React from "react"
import { Link } from "react-router-dom"
import { Check, Eye, User, Users } from "lucide-react"

import { Button } from "@/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/components/ui/dialog"
import { Input } from "@/components/ui/field"
import { StatusBadge } from "@/components/hrm/status-badge"
import { AssistantChat } from "@/components/hrm/assistant-chat"
import { useToast } from "@/components/hrm/toast"
import type { ProcessConfig } from "@/features/process-engine/config"
import { anchorOf, nowText, publishErrors, sortedSteps, stepDate } from "@/features/process-engine/engine"
import { newLibraryItem, type Update } from "@/features/process-engine/mutations"
import type { Process, Step } from "@/features/process-engine/types"
import { LibraryPanel } from "@/features/process-engine/components/library-panel"
import { PersonDrawer } from "@/features/process-engine/components/person-drawer"
import { PrepChecklist } from "@/features/process-engine/components/prep-checklist"
import { StepTimeline } from "@/features/process-engine/components/step-timeline"
import { TicketDrawer } from "@/features/process-engine/components/ticket-drawer"
import { PROCESS_STATUS } from "@/features/process-engine/status"
import { fmtDate, fromIso, WEEKDAY_SHORT, workingDaysBetween } from "@/lib/dates"

type Props = {
  cfg: ProcessConfig
  process: Process
  update: Update
  /** Extra information in the header (for example the payment deadline in offboarding). */
  headerExtra?: React.ReactNode
  /** Extra buttons in the header (for example Close case). */
  headerActions?: React.ReactNode
}

/**
 * Process editor (P-ONB-03 / P-OFB-02): preparation checklist at the top, step timeline in the middle,
 * right column with imported/exported documents and the assistant.
 */
export function ProcessEditor({ cfg, process: p, update, headerExtra, headerActions }: Props) {
  const toast = useToast()
  const [ticketFor, setTicketFor] = React.useState<{ step: Step; person: string | null } | null>(null)
  const [viewTicket, setViewTicket] = React.useState<Step | null>(null)
  const [personId, setPersonId] = React.useState<string | null>(null)
  const [preview, setPreview] = React.useState(false)
  const [errors, setErrors] = React.useState<string[] | null>(null)
  const anchor = anchorOf(p)
  const st = PROCESS_STATUS[p.status]
  const touch: Update = (fn) => update((x) => ({ ...fn(x), updatedAt: nowText(cfg) }))

  const publish = () => {
    const e = publishErrors(p, cfg)
    if (e.length) {
      setErrors(e)
      return
    }
    touch((x) => ({ ...x, status: x.status === "draft" ? "running" : x.status }))
    toast(p.status === "draft" ? "Published. The remaining tickets were sent and the portal is open for each person." : "Plan updated. The assignees are notified of the change.")
  }

  return (
    <div className="flex h-full min-h-0 flex-col gap-3 p-4">
      <div className="flex flex-wrap items-start gap-3">
        <div className="min-w-[280px] flex-1">
          <nav className="hrm-caption flex items-center gap-1" aria-label="Breadcrumb">
            <Link to={cfg.listPath} className="hover:underline">
              {cfg.module === "onboarding" ? "Process onboarding" : "Offboarding cases"}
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
              className="h-10 max-w-[520px] border-transparent bg-transparent px-1 text-[24px] font-semibold hover:border-stroke1"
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
              className="h-8 w-auto"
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
            <span>Update the {p.updatedAt}</span>
          </div>
        </div>
        <div className="flex flex-wrap gap-2">
          <Button variant="outline" onClick={() => setPreview(true)}>
            <Eye />
            View as {cfg.personNoun}
          </Button>
          <Button variant="ghost" onClick={() => toast("Draft saved.")}>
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
          />
        </div>
        <aside className="flex min-h-[560px] flex-col gap-3" aria-label="Documents and assistant">
          <LibraryPanel process={p} onImport={(name) => touch((x) => ({ ...x, library: [newLibraryItem(name), ...x.library] }))} />
          <AssistantChat
            className="min-h-[320px] flex-1"
            title={`Assistant ${cfg.module}`}
            subtitle="Import profiles, documents and source links, and adjust the plan. You select Add or Apply."
            intro={`Send a file, or paste a list of ${cfg.personNoun} or a document link to import data. I can also check schedule conflicts, move times, add steps, and summarize the plan.`}
            suggestions={["Check conflicts", "Summarize the plan", "Which steps are overdue?", ...cfg.intakeSources.slice(0, 2)]}
            respond={(q) => cfg.assistant(p, q)}
            placeholder={`Paste a list of ${cfg.personNoun}, a document link or a request`}
          />
        </aside>
      </div>

      <TicketDrawer cfg={cfg} process={p} step={ticketFor?.step ?? null} person={ticketFor?.person ?? null} update={touch} onClose={() => setTicketFor(null)} />
      {personId && <PersonDrawer key={personId} cfg={cfg} process={p} personId={personId} update={touch} onClose={() => setPersonId(null)} />}

      <Dialog open={!!viewTicket} onOpenChange={(o) => !o && setViewTicket(null)}>
        <DialogContent className="sm:max-w-xl">
          <DialogHeader>
            <DialogTitle>{viewTicket?.ticket?.id} · {viewTicket?.ticket?.title}</DialogTitle>
            <DialogDescription>
              Submit {viewTicket?.ticket?.to} · {viewTicket?.ticket?.by}
            </DialogDescription>
          </DialogHeader>
          <pre className="max-h-[60vh] overflow-y-auto rounded-lg bg-bg2 p-3 font-sans whitespace-pre-wrap">{viewTicket?.ticket?.description}</pre>
        </DialogContent>
      </Dialog>

      <Dialog open={preview} onOpenChange={setPreview}>
        <DialogContent className="sm:max-w-2xl">
          <DialogHeader>
            <DialogTitle>View as {cfg.personNoun}</DialogTitle>
            <DialogDescription>What {cfg.personNoun} sees on the portal: time, location, and the tasks in each step.</DialogDescription>
          </DialogHeader>
          <ol className="flex max-h-[60vh] flex-col gap-2 overflow-y-auto">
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
                  </div>
                </li>
              ))}
          </ol>
        </DialogContent>
      </Dialog>

      <Dialog open={!!errors} onOpenChange={(o) => !o && setErrors(null)}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Cannot publish yet</DialogTitle>
            <DialogDescription>Edit {errors?.length} errors below, then publish again.</DialogDescription>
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
