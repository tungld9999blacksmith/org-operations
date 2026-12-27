import * as React from "react"
import { useNavigate } from "react-router-dom"
import { AlertTriangle, ChevronRight, User, Users } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { AiSuggestion, Avatar, EmptyState, MessageBar, Page, PageHeader, Segmented } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { lateSteps, outcomeDone, ticketStats } from "@/shared/process-engine/engine"
import { PROCESS_STATUS } from "@/shared/process-engine/status"
import type { Process } from "@/shared/process-engine/types"
import { REASONS } from "@/modules/offboarding/mocks/process.data"
import { offboardingConfig as cfg } from "@/modules/offboarding/config/process.config"
import { createOfbProcess, ofbProcessStore } from "@/modules/offboarding/services/process.store"
import { DEMO_TODAY } from "@/config/demo-clock.config"
import { addWorkingDays, fmtDate, fromIso, WEEKDAY_SHORT, workingDaysBetween } from "@/shared/lib/dates"

type Filter = "all" | "draft" | "running" | "done"

/** P-OFB-01 Offboarding case list + case creation (UC-OFB-01). Payment due = LWD + 14 working days (BR-OFB-10). */
export function OfbCaseListPage() {
  const nav = useNavigate()
  const procs = ofbProcessStore.useStore()
  const [f, setF] = React.useState<Filter>("all")
  const [creating, setCreating] = React.useState<Process["type"] | null>(null)
  const rows = procs.filter((p) => f === "all" || p.status === f || (f === "done" && p.status === "issue"))
  const soon = procs.filter((p) => !["done", "issue"].includes(p.status) && fromIso(p.anchorDate) >= DEMO_TODAY && workingDaysBetween(DEMO_TODAY, fromIso(p.anchorDate)) <= 3)
  const noLock = soon.filter((p) => {
    const k = p.steps.find((s) => /^Lock accounts/.test(s.title))
    return k?.owner && !["accepted", "deptAssigned"].includes(k.owner.state)
  })
  return (
    <Page>
      <PageHeader breadcrumb="Offboarding" title="Offboarding cases" description="Each case is a plan based on the last working day (LWD) for one person or a batch of people. Steps are generated from the reason for leaving." />
      <MessageBar intent="info">
        <b>Rule:</b> lock accounts no later than the end of the LWD; for job abandonment, lock immediately (BR-OFB-06). Overdue clearance is escalated; it is not treated as clear by default.
      </MessageBar>
      {soon.length > 0 && (
        <AiSuggestion label="AI suggestion · LWD within the next 3 working days">
          {`${soon.length} cases with an LWD within the next 3 working days: ${soon.map((p) => `${p.people.map((x) => x.name).join(", ")} (${fmtDate(fromIso(p.anchorDate))})`).join("; ")}.`}
          {noLock.length > 0 && ` ${noLock.length} cases have nobody assigned to the account lock ticket; remind IT before 15:00 today.`}
        </AiSuggestion>
      )}
      <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
        {(
          [
            ["single", User, "Offboard one person", "Usually created from an approved resignation request."],
            ["multi", Users, "Offboard several people", "One batch with the same LWD: contract expiry, downsizing. Handover, assets and accounts differ per person."],
          ] as const
        ).map(([type, Icon, title, desc]) => (
          <button key={type} type="button" onClick={() => setCreating(type)} className="flex items-center gap-4 rounded-xl border border-stroke2 bg-bg1 p-4 text-left hover:shadow-sh2">
            <span className="flex size-12 shrink-0 items-center justify-center rounded-xl bg-brand-bg2 text-brand-fg">
              <Icon className="size-5" aria-hidden />
            </span>
            <span className="min-w-0 flex-1">
              <span className="hrm-subtitle2 block">{title}</span>
              <span className="hrm-caption block">{desc}</span>
            </span>
            <ChevronRight className="size-4 text-fg3" aria-hidden />
          </button>
        ))}
      </div>
      <Segmented label="Filter cases" value={f} onChange={setF} options={[{ value: "all", label: "All" }, { value: "draft", label: "Draft" }, { value: "running", label: "Running" }, { value: "done", label: "Closed" }]} />
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[1100px] text-left">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Case", "Reason", "LWD", "Leaver", "Results", "Tickets accepted", "Overdue", "Payment due", "Status"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">{h}</th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.map((p) => {
              const st = PROCESS_STATUS[p.status]
              const t = ticketStats(p)
              const d = fromIso(p.anchorDate)
              const all = p.steps.flatMap((s) => s.outcomes)
              const late = lateSteps(p, cfg).length
              const open = () => nav(`/offboarding/cases/${p.id}`)
              return (
                <tr key={p.id} tabIndex={0} className="cursor-pointer border-b border-stroke2 last:border-0 hover:bg-bg3" onClick={open} onKeyDown={(e) => e.key === "Enter" && open()}>
                  <td className="px-3 py-2">
                    <div className="font-semibold">{p.name}</div>
                    <div className="hrm-caption">{p.id} · {p.type === "single" ? "One person" : "Several people"}</div>
                  </td>
                  <td className="px-3 py-2">{p.reason}</td>
                  <td className="px-3 py-2 whitespace-nowrap tabular-nums">
                    {WEEKDAY_SHORT[d.getDay()]}, {fmtDate(d)}
                    <div className="hrm-caption">{d < DEMO_TODAY ? "Passed" : `There are ${workingDaysBetween(DEMO_TODAY, d)} working days`}</div>
                  </td>
                  <td className="px-3 py-2">
                    <div className="flex items-center gap-1">
                      {p.people.slice(0, 3).map((x) => <Avatar key={x.id} name={x.name} size={28} />)}
                      <span className="hrm-caption">{p.people.length} people</span>
                    </div>
                    <div className="hrm-caption">{[...new Set(p.people.map((x) => x.dept.replace("Department ", "")))].join(", ")}</div>
                  </td>
                  <td className="px-3 py-2 tabular-nums">{all.filter((o) => outcomeDone(p, o, cfg)).length}/{all.length}</td>
                  <td className="px-3 py-2 tabular-nums">{t.ok}/{t.total}</td>
                  <td className="px-3 py-2">{late ? <StatusBadge tone="overdue" icon={AlertTriangle}>{late} {late === 1 ? "step" : "steps"}</StatusBadge> : <span className="hrm-caption">No</span>}</td>
                  <td className="px-3 py-2 tabular-nums">
                    {fmtDate(addWorkingDays(d, 14))}
                    <div className="hrm-caption">LWD + 14 working days</div>
                  </td>
                  <td className="px-3 py-2"><StatusBadge tone={st.tone} icon={st.icon}>{st.label}</StatusBadge></td>
                </tr>
              )
            })}
          </tbody>
        </table>
        {rows.length === 0 && <EmptyState icon={Users} title="No cases yet">Choose a type above to create one.</EmptyState>}
      </div>
      <CreateDialog
        key={creating ?? "none"}
        type={creating}
        onClose={() => setCreating(null)}
        onCreate={(name, date, reason) => {
          const id = createOfbProcess(creating!, name, date, reason)
          setCreating(null)
          nav(`/offboarding/cases/${id}`)
        }}
      />
    </Page>
  )
}

function CreateDialog({ type, onClose, onCreate }: { type: Process["type"] | null; onClose: () => void; onCreate: (name: string, date: string, reason: string) => void }) {
  const [name, setName] = React.useState(type === "multi" ? "Contract expiry 31/12/2026 · " : "Resignation · ")
  const [reason, setReason] = React.useState(type === "multi" ? REASONS[1] : REASONS[0])
  const [date, setDate] = React.useState("2026-12-31")
  const [err, setErr] = React.useState<Record<string, string>>({})
  return (
    <Dialog open={!!type} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{type === "multi" ? "Offboard several people" : "Offboard one person"}</DialogTitle>
          <DialogDescription>Steps are generated from the reason for leaving. Add the leavers, contract type and request date in the Leaver profiles step.</DialogDescription>
        </DialogHeader>
        <Field label="Case name" htmlFor="nc-name" required error={err.name}>
          <Input id="nc-name" value={name} onChange={(e) => setName(e.target.value)} aria-invalid={!!err.name} />
        </Field>
        <Field label="Reason for leaving" htmlFor="nc-reason" required>
          <NativeSelect id="nc-reason" value={reason} onChange={(e) => setReason(e.target.value)}>
            {REASONS.map((r) => <option key={r}>{r}</option>)}
          </NativeSelect>
        </Field>
        <Field label="Last working day (LWD)" htmlFor="nc-lwd" required error={err.date}>
          <Input id="nc-lwd" type="date" value={date} onChange={(e) => setDate(e.target.value)} aria-invalid={!!err.date} />
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Cancel</Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!name.trim() || /·\s*$/.test(name.trim())) e.name = "Enter the full case name."
              if (!date || (reason !== "Job abandonment" && fromIso(date) <= cfg.clock)) e.date = "Select an LWD after today."
              setErr(e)
              if (!Object.keys(e).length) onCreate(name.trim(), date, reason)
            }}
          >
            Create and open the editor
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
