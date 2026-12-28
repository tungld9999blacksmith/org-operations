import * as React from "react"
import { useNavigate } from "react-router-dom"
import { AlertTriangle, ChevronRight, User, Users } from "lucide-react"

import { Button } from "@/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/components/ui/dialog"
import { Field, Input } from "@/components/ui/field"
import { Avatar, EmptyState, MessageBar, Page, PageHeader, Segmented } from "@/components/hrm/primitives"
import { StatusBadge } from "@/components/hrm/status-badge"
import { lateSteps, ticketStats } from "@/features/process-engine/engine"
import { PROCESS_STATUS } from "@/features/process-engine/status"
import type { Process } from "@/features/process-engine/types"
import { onboardingConfig } from "@/features/onboarding/onboarding-config"
import { createOnbProcess, onbProcessStore } from "@/features/onboarding/onboarding-store"
import { addWorkingDays, fmtDate, fromIso, toIso, WEEKDAY_SHORT } from "@/lib/dates"

type Filter = "all" | Process["status"]

/** P-ONB-02 Onboarding process list + M-ONB-01 create process. */
export function ProcessListPage() {
  const nav = useNavigate()
  const procs = onbProcessStore.useStore()
  const [f, setF] = React.useState<Filter>("all")
  const [creating, setCreating] = React.useState<Process["type"] | null>(null)
  const rows = procs.filter((p) => f === "all" || p.status === f)

  return (
    <Page>
      <PageHeader
        breadcrumb="Onboarding › Process onboarding"
        title="Process onboarding"
        description="Each process is a timeline-based onboarding plan for one person or a batch of people with the same start date."
      />
      <MessageBar intent="info">
        <b>Rule:</b> everyone in a process goes through the same steps managed by HR. Differences per person exist only in department integration, issued devices and documents to submit.
      </MessageBar>
      <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
        {(
          [
            ["single", User, "Onboard one person", "One new employee with their own start date. Suitable for individual hires and management positions."],
            ["multi", Users, "Onboard several people", "A batch of people with the same start date, possibly in different departments. They share the orientation session."],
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
      <Segmented
        label="Filter processes"
        value={f}
        onChange={setF}
        options={[
          { value: "all", label: "All" },
          { value: "draft", label: "Draft" },
          { value: "running", label: "Running" },
          { value: "done", label: "Completed" },
        ]}
      />
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[1000px] text-left">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Process", "Type", "Start date", "New hire", "Steps", "Tickets accepted", "Overdue", "Status", "Update the"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.map((p) => {
              const st = PROCESS_STATUS[p.status]
              const t = ticketStats(p)
              const late = lateSteps(p, onboardingConfig).length
              const d = fromIso(p.anchorDate)
              return (
                <tr
                  key={p.id}
                  tabIndex={0}
                  className="cursor-pointer border-b border-stroke2 last:border-0 hover:bg-bg3"
                  onClick={() => nav(`/onboarding/processes/${p.id}`)}
                  onKeyDown={(e) => e.key === "Enter" && nav(`/onboarding/processes/${p.id}`)}
                >
                  <td className="px-3 py-2">
                    <div className="font-semibold">{p.name}</div>
                    <div className="hrm-caption">{p.id}</div>
                  </td>
                  <td className="px-3 py-2 whitespace-nowrap">
                    {p.type === "single" ? <User className="mr-1 inline size-4" /> : <Users className="mr-1 inline size-4" />}
                    {p.type === "single" ? "One person" : "Several people"}
                  </td>
                  <td className="px-3 py-2 whitespace-nowrap">
                    {WEEKDAY_SHORT[d.getDay()]}, {fmtDate(d)}
                  </td>
                  <td className="px-3 py-2">
                    <div className="flex items-center gap-1">
                      {p.people.slice(0, 3).map((x) => (
                        <Avatar key={x.id} name={x.name} size={28} />
                      ))}
                      <span className="hrm-caption">{p.people.length} people</span>
                    </div>
                    <div className="hrm-caption">{[...new Set(p.people.map((x) => x.dept.replace("Department ", "")))].join(", ")}</div>
                  </td>
                  <td className="px-3 py-2">{p.steps.length - 1}</td>
                  <td className="px-3 py-2">
                    {t.ok}/{t.total}
                  </td>
                  <td className="px-3 py-2">
                    {late ? (
                      <StatusBadge tone="overdue" icon={AlertTriangle}>
                        {late} step
                      </StatusBadge>
                    ) : (
                      <span className="hrm-caption">No</span>
                    )}
                  </td>
                  <td className="px-3 py-2">
                    <StatusBadge tone={st.tone} icon={st.icon}>
                      {st.label}
                    </StatusBadge>
                  </td>
                  <td className="hrm-caption px-3 py-2">{p.updatedAt}</td>
                </tr>
              )
            })}
          </tbody>
        </table>
        {rows.length === 0 && (
          <EmptyState icon={Users} title="No processes yet">
            Choose a type above to create one.
          </EmptyState>
        )}
      </div>
      <CreateProcessDialog
        key={creating ?? "none"}
        type={creating}
        onClose={() => setCreating(null)}
        onCreate={(name, date) => {
          const id = createOnbProcess(creating!, name, date)
          setCreating(null)
          nav(`/onboarding/processes/${id}`)
        }}
      />
    </Page>
  )
}

function CreateProcessDialog({ type, onClose, onCreate }: { type: Process["type"] | null; onClose: () => void; onCreate: (name: string, date: string) => void }) {
  const [name, setName] = React.useState(type === "multi" ? "New batch" : "")
  const [date, setDate] = React.useState(toIso(addWorkingDays(onboardingConfig.clock, 10)))
  const [err, setErr] = React.useState<Record<string, string>>({})
  return (
    <Dialog open={!!type} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{type === "multi" ? "Onboard several people" : "Onboard one person"}</DialogTitle>
          <DialogDescription>Steps are generated from the template in effect today (BR-ONB-02). You add new hires in the first step.</DialogDescription>
        </DialogHeader>
        <Field label={type === "multi" ? "Batch name" : "Process name"} htmlFor="np-name" required error={err.name}>
          <Input id="np-name" value={name} onChange={(e) => setName(e.target.value)} placeholder={type === "multi" ? "Batch 08/12/2026 · Office Division" : "Onboarding Nguyễn Văn A"} aria-invalid={!!err.name} />
        </Field>
        <Field label="Start date" htmlFor="np-d0" required error={err.date}>
          <Input id="np-d0" type="date" value={date} onChange={(e) => setDate(e.target.value)} aria-invalid={!!err.date} />
        </Field>
        <MessageBar intent="info">
          The start date must be after today; allow at least 5 working days so the back office can prepare.
        </MessageBar>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!name.trim()) e.name = "Enter a name."
              if (!date || fromIso(date) <= onboardingConfig.clock) e.date = "Select a date after today."
              setErr(e)
              if (!Object.keys(e).length) onCreate(name.trim(), date)
            }}
          >
            Create and open the editor
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
