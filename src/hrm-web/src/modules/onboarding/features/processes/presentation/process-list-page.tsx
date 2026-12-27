import * as React from "react"
import { useNavigate } from "react-router-dom"
import { AlertTriangle, ChevronRight, Plus, User, Users, X } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { Avatar, EmptyState, MessageBar, Page, PageHeader, Segmented } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"
import { StatusBadge } from "@/shared/components/status-badge"
import { lateSteps, ticketStats } from "@/shared/process-engine/engine"
import { PROCESS_STATUS } from "@/shared/process-engine/status"
import type { Process } from "@/shared/process-engine/types"
import { ApiError } from "@/shared/api/problem-details"
import { onboardingConfig } from "@/modules/onboarding/config/process.config"
import { isHttpMode, useCreateProcessMutation, useProcessesQuery } from "@/modules/onboarding/hooks/use-processes"
import { useTemplatesQuery } from "@/modules/onboarding/hooks/use-templates"
import { fmtDateTime, STATUS_FROM_API, STATUS_TO_API, TYPE_FROM_API, TYPE_TO_API } from "@/modules/onboarding/services/process.mapper"
import { createOnbProcess, onbProcessStore } from "@/modules/onboarding/services/process.store"
import { addWorkingDays, fmtDate, fromIso, toIso, WEEKDAY_SHORT } from "@/shared/lib/dates"

type Filter = "all" | Process["status"]

/** One table row, built from the mock store or from listProcesses. */
type Row = {
  id: string
  code: string
  name: string
  type: Process["type"]
  anchorDate: string
  status: Process["status"]
  people: { id: string; name: string }[]
  peopleCount: number
  depts: string
  stepCount: number
  ticketsOk: number
  ticketsTotal: number
  late: number
  updatedAt: string
}

function useRows(f: Filter): { rows: Row[]; loading: boolean; error: string | null } {
  const procs = onbProcessStore.useStore()
  const query = useProcessesQuery(f === "all" || f === "issue" ? undefined : STATUS_TO_API[f])
  if (isHttpMode) {
    const rows = (query.data?.items ?? []).map(
      (p): Row => ({
        id: String(p.id),
        code: p.code,
        name: p.name,
        type: TYPE_FROM_API[p.type],
        anchorDate: p.startDate,
        status: STATUS_FROM_API[p.status],
        people: [],
        peopleCount: Number(p.peopleCount),
        depts: "",
        stepCount: Number(p.stepCount),
        ticketsOk: Number(p.acceptedTickets),
        ticketsTotal: Number(p.totalTickets),
        late: Number(p.overdueSteps),
        updatedAt: fmtDateTime(p.updatedAt),
      }),
    )
    const error = query.isError
      ? query.error instanceof ApiError && query.error.status === 403
        ? "You do not have permission to view the process list."
        : "Could not load the process list. Reload the page to try again."
      : null
    return { rows, loading: query.isPending, error }
  }
  const rows = procs
    .filter((p) => f === "all" || p.status === f)
    .map((p): Row => {
      const t = ticketStats(p)
      return {
        id: p.id,
        code: p.id,
        name: p.name,
        type: p.type,
        anchorDate: p.anchorDate,
        status: p.status,
        people: p.people.map((x) => ({ id: x.id, name: x.name })),
        peopleCount: p.people.length,
        depts: [...new Set(p.people.map((x) => x.dept.replace("Department ", "")))].join(", "),
        stepCount: p.steps.length - 1,
        ticketsOk: t.ok,
        ticketsTotal: t.total,
        late: lateSteps(p, onboardingConfig).length,
        updatedAt: p.updatedAt,
      }
    })
  return { rows, loading: false, error: null }
}

/** P-ONB-02 Onboarding process list + M-ONB-01 create process. */
export function ProcessListPage() {
  const nav = useNavigate()
  const [f, setF] = React.useState<Filter>("all")
  const [creating, setCreating] = React.useState<Process["type"] | null>(null)
  const { rows, loading, error } = useRows(f)

  return (
    <Page>
      <PageHeader
        breadcrumb="Onboarding › Onboarding processes"
        title="Onboarding processes"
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
      {error && <MessageBar intent="error">{error}</MessageBar>}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[1000px] text-left">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Process", "Type", "Start date", "New hire", "Steps", "Tickets accepted", "Overdue", "Status", "Updated"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.map((p) => {
              const st = PROCESS_STATUS[p.status]
              const late = p.late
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
                    <div className="hrm-caption">{p.code}</div>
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
                      <span className="hrm-caption">{p.peopleCount} people</span>
                    </div>
                    {p.depts && <div className="hrm-caption">{p.depts}</div>}
                  </td>
                  <td className="px-3 py-2 tabular-nums">{p.stepCount}</td>
                  <td className="px-3 py-2 tabular-nums">
                    {p.ticketsOk}/{p.ticketsTotal}
                  </td>
                  <td className="px-3 py-2">
                    {late ? (
                      <StatusBadge tone="overdue" icon={AlertTriangle}>
                        {late} {late === 1 ? "step" : "steps"}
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
        {loading && <EmptyState icon={Users} title="Loading processes…" />}
        {!loading && !error && rows.length === 0 && (
          <EmptyState icon={Users} title="No processes yet">
            Choose a type above to create one.
          </EmptyState>
        )}
      </div>
      <CreateProcessDialog
        key={creating ?? "none"}
        type={creating}
        onClose={() => setCreating(null)}
        onCreated={(id) => {
          setCreating(null)
          nav(`/onboarding/processes/${id}`)
        }}
      />
    </Page>
  )
}

type PersonRow = { key: number; name: string; title: string; dept: string }
const emptyRow = (key: number): PersonRow => ({ key, name: "", title: "", dept: "" })
const batchPrefix = (date: string) => `Batch ${fmtDate(fromIso(date))} · `

function CreateProcessDialog({ type, onClose, onCreated }: { type: Process["type"] | null; onClose: () => void; onCreated: (id: string) => void }) {
  const [date, setDate] = React.useState(() => toIso(addWorkingDays(onboardingConfig.clock, 20)))
  const [name, setName] = React.useState(() => (type === "multi" ? batchPrefix(date) : ""))
  // The API path creates an empty process; people are added in the editor.
  const [rows, setRows] = React.useState<PersonRow[]>(() => (type === "multi" ? [emptyRow(0), emptyRow(1)] : [emptyRow(0)]))
  const setRow = (key: number, patch: Partial<PersonRow>) => setRows((all) => all.map((r) => (r.key === key ? { ...r, ...patch } : r)))
  const [templateId, setTemplateId] = React.useState("")
  const [err, setErr] = React.useState<Record<string, string>>({})
  const templates = useTemplatesQuery()
  const create = useCreateProcessMutation()
  const toast = useToast()

  const submit = (name: string, date: string) => {
    if (!isHttpMode) {
      const people = rows.filter((r) => r.name.trim()).map((r) => ({ name: r.name.trim(), title: r.title.trim(), dept: r.dept }))
      onCreated(createOnbProcess(type!, name, date, people))
      toast("Process created. Complete the steps, then select Publish.")
      return
    }
    create.mutate(
      { type: TYPE_TO_API[type!], name, startDate: date, people: [], templateId: templateId ? Number(templateId) : null },
      {
        onSuccess: (detail) => onCreated(String(detail.id)),
        onError: (e) => {
          if (e instanceof ApiError) {
            const f = e.problem.errors ?? {}
            setErr({ name: f.name?.[0] ?? "", date: f.startDate?.[0] ?? "", template: f.templateId?.[0] ?? "", form: Object.keys(f).length ? "" : (e.problem.detail ?? e.problem.title) })
          } else {
            setErr({ form: "Could not create the process. Check the connection and try again." })
          }
        },
      },
    )
  }
  return (
    <Dialog open={!!type} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-2xl">
        <DialogHeader>
          <DialogTitle>{type === "multi" ? "Onboard several people" : "Onboard one person"}</DialogTitle>
          <DialogDescription>Steps are generated from the template effective today (BR-ONB-02). Add people here, or later in the first step.</DialogDescription>
        </DialogHeader>
        <Field label={type === "multi" ? "Batch name" : "Process name"} htmlFor="np-name" required error={err.name}>
          <Input id="np-name" value={name} onChange={(e) => setName(e.target.value)} placeholder={type === "multi" ? "Batch 08/12/2026 · Office Division" : "Onboarding Nguyễn Văn A"} aria-invalid={!!err.name} />
        </Field>
        <Field label="Start date" htmlFor="np-d0" required error={err.date}>
          <Input id="np-d0" type="date" value={date} onChange={(e) => {
              // Keep the date inside the suggested batch name while the user has not rewritten it.
              const next = e.target.value
              if (next && date && name.startsWith(batchPrefix(date))) setName(batchPrefix(next) + name.slice(batchPrefix(date).length))
              setDate(next)
            }} aria-invalid={!!err.date} />
        </Field>
        {!isHttpMode && (
          <fieldset className="flex flex-col gap-2">
            <legend className="mb-1 text-[12px] font-semibold text-fg2">New hire</legend>
            <div className="flex max-h-[34vh] flex-col gap-2 overflow-y-auto">
              {rows.map((r, i) => (
                <div key={r.key} className="grid grid-cols-1 items-start gap-2 sm:grid-cols-[1fr_1fr_1fr_36px]">
                  <Input aria-label={`Full name of person ${i + 1}`} placeholder="Full name" value={r.name} onChange={(e) => setRow(r.key, { name: e.target.value })} />
                  <Input aria-label={`Job title of person ${i + 1}`} placeholder="Job title" value={r.title} onChange={(e) => setRow(r.key, { title: e.target.value })} />
                  <NativeSelect aria-label={`Department of person ${i + 1}`} value={r.dept} onChange={(e) => setRow(r.key, { dept: e.target.value })}>
                    <option value="">Department</option>
                    {onboardingConfig.peopleDepts.map((d) => (
                      <option key={d}>{d}</option>
                    ))}
                  </NativeSelect>
                  {type === "multi" && rows.length > 1 && (
                    <Button variant="ghost" size="icon-lg" aria-label={`Remove row ${i + 1}`} onClick={() => setRows((all) => all.filter((x) => x.key !== r.key))}>
                      <X />
                    </Button>
                  )}
                </div>
              ))}
            </div>
            {err.people && (
              <span role="alert" className="text-[12px] text-err-fg">
                {err.people}
              </span>
            )}
            {type === "multi" && (
              <Button variant="ghost" className="self-start" onClick={() => setRows((all) => [...all, emptyRow(Math.max(...all.map((x) => x.key)) + 1)])}>
                <Plus />
                Add person
              </Button>
            )}
            <span className="hrm-caption">You can leave the list empty and import people later from eHiring, Excel or a PDF scan.</span>
          </fieldset>
        )}
        {isHttpMode && (
          <Field label="Onboarding template" htmlFor="np-tpl" error={err.template} hint="Leave empty to add steps yourself.">
            <NativeSelect id="np-tpl" value={templateId} onChange={(e) => setTemplateId(e.target.value)} aria-invalid={!!err.template}>
              <option value="">No template</option>
              {(templates.data?.items ?? []).map((t) => (
                <option key={t.id} value={String(t.id)}>
                  {t.name} · v{t.versionNo} · {t.stepCount} steps
                </option>
              ))}
            </NativeSelect>
          </Field>
        )}
        {err.form && <MessageBar intent="error">{err.form}</MessageBar>}
        <MessageBar intent="info">
          The start date must be after today; allow at least 5 working days so the back office can prepare.
        </MessageBar>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button
            disabled={create.isPending}
            onClick={() => {
              const e: Record<string, string> = {}
              if (!name.trim() || (type === "multi" && /·\s*$/.test(name))) e.name = type === "multi" ? "Enter the batch name, for example: Batch 15/12/2026 · Office Division." : "Enter the process name."
              if (!isHttpMode && rows.some((r) => (r.name.trim() ? !r.title.trim() || !r.dept : r.title.trim() || r.dept))) e.people = "Enter the full name, job title and department for each person, or leave the whole row empty."
              if (!date || fromIso(date) <= onboardingConfig.clock) e.date = "Select a date after today."
              setErr(e)
              if (!Object.keys(e).length) submit(name.trim(), date)
            }}
          >
            Create and open the plan
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
