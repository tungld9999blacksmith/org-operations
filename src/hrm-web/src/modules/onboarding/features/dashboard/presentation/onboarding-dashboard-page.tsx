import * as React from "react"
import { Link, useNavigate } from "react-router-dom"
import { AlertTriangle, CalendarDays, Check, Clock, FileText, Plus, Search, Users, X, type LucideIcon } from "lucide-react"
import { cn } from "cn"

import { Button, buttonVariants } from "@/shared/components/ui/button"
import { Input } from "@/shared/components/ui/field"
import { AiSuggestion, Avatar, EmptyState, MessageBar, Page, PageHeader, ProgressBar, Segmented } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { caseStats, READY_CODES, type OnbCase } from "@/modules/onboarding/mocks/case.data"
import { CASE_STATE } from "@/modules/onboarding/config/status.config"
import { caseStore, hasPendingDocs, isOpenCase } from "@/modules/onboarding/services/case.store"
import { relativeStart } from "@/modules/onboarding/services/case.format"
import { DEMO_TODAY } from "@/config/demo-clock.config"
import { addWorkingDays, fmtDate, normalize, WEEKDAY_SHORT } from "@/shared/lib/dates"

type Filter = "open" | "soon" | "notready" | "late" | "all"
type Row = { c: OnbCase; s: ReturnType<typeof caseStats> }

const NEXT_WORKDAY = addWorkingDays(DEMO_TODAY, 1)
/** Starts today or within the next 7 calendar days. */
const startsSoon = (c: OnbCase) => c.d0 >= DEMO_TODAY && (c.d0.getTime() - DEMO_TODAY.getTime()) / 864e5 <= 7

function ReadyCell({ c, s }: Row) {
  if (c.state === "huy") return <span className="hrm-caption">—</span>
  if (c.state === "hoinhap" || c.state === "dong") return <span className="hrm-caption">Has started work</span>
  if (s.ready)
    return (
      <StatusBadge tone="approved" icon={Check}>
        Ready
      </StatusBadge>
    )
  /* Readiness is only judged on D-1; before that, show the count without a warning colour. */
  if (c.d0 > NEXT_WORKDAY)
    return (
      <span className="hrm-caption tabular-nums">
        {READY_CODES.length - s.missing.length}/{READY_CODES.length} conditions · checked at D-1
      </span>
    )
  return (
    <StatusBadge tone="rejected" icon={X}>
      Missing {s.missing.length} tasks
    </StatusBadge>
  )
}

/** P-ONB-01 Onboarding overview (UC-ONB-10): day-one readiness, overdue tasks by party. */
export function OnboardingDashboardPage() {
  const nav = useNavigate()
  const toast = useToast()
  const cases = caseStore.useStore()
  const [f, setF] = React.useState<Filter>("open")
  const [q, setQ] = React.useState("")
  const [showAi, setShowAi] = React.useState(true)
  const rows: Row[] = cases.map((c) => ({ c, s: caseStats(c) }))
  const open = rows.filter((r) => isOpenCase(r.c))
  const atRisk = open.filter((r) => r.c.d0.getTime() === NEXT_WORKDAY.getTime() && r.c.state !== "hoinhap" && !r.s.ready)
  const late = open.reduce((n, r) => n + r.s.late, 0)
  const kpis: [string, number, LucideIcon, string?][] = [
    ["Open cases", open.length, Users],
    ["Starting within 7 days", open.filter((r) => startsSoon(r.c)).length, CalendarDays],
    ["Not ready at D-1", atRisk.length, AlertTriangle, "text-err-fg"],
    ["Overdue tasks", late, Clock, "text-warn-fg"],
    ["Cases waiting for document review", cases.filter(hasPendingDocs).length, FileText],
  ]
  const match: Record<Filter, (r: Row) => boolean> = {
    all: () => true,
    open: (r) => isOpenCase(r.c),
    soon: (r) => isOpenCase(r.c) && startsSoon(r.c),
    notready: (r) => isOpenCase(r.c) && r.c.state !== "hoinhap" && !r.s.ready,
    late: (r) => r.s.late > 0,
  }
  const shown = rows
    .filter(match[f])
    .filter((r) => !q || normalize(`${r.c.name} ${r.c.position} ${r.c.dept}`).includes(normalize(q)))
    .sort((a, b) => a.c.d0.getTime() - b.c.d0.getTime())

  return (
    <Page>
      <PageHeader
        breadcrumb="Onboarding"
        title="Onboarding overview"
        description="Track cases by start date, day-one readiness and overdue tasks of each party (UC-ONB-10)."
        actions={
          <Button onClick={() => nav("/onboarding/processes")}>
            <Plus />
            Create case
          </Button>
        }
      />
      {atRisk.map(({ c, s }) => (
        <MessageBar key={c.id} intent="error">
          <div className="flex flex-wrap items-center gap-3">
            <span className="min-w-[240px] flex-1">
              <b>{c.name}</b> starts tomorrow ({WEEKDAY_SHORT[c.d0.getDay()]}, {fmtDate(c.d0)}) but is <b>not ready</b>: {s.missing.length} required tasks are not done (
              {s.missing.map((t) => t.code).join(", ")}).
            </span>
            <Link to={`/onboarding/cases/${c.id}`} className={buttonVariants({ variant: "outline" })}>
              Open case
            </Link>
          </div>
        </MessageBar>
      ))}
      <div className="grid grid-cols-2 gap-3 lg:grid-cols-5">
        {kpis.map(([label, n, Icon, tone]) => (
          <div key={label} className="rounded-xl border border-stroke2 bg-bg1 p-4">
            <div className="hrm-caption flex items-center gap-1.5">
              <Icon className="size-4 shrink-0" aria-hidden />
              {label}
            </div>
            <div className={cn("hrm-title2 mt-1 tabular-nums", n > 0 && tone)}>{n}</div>
          </div>
        ))}
      </div>
      {showAi && (
        <AiSuggestion
          label="AI suggestion · risks this week"
          meta="Figures are calculated by the system from work tickets. AI only suggests; it does not send reminders for you."
          applyLabel="Remind the head of IT"
          onApply={() => {
            toast("Reminder sent to the head of IT with 4 tickets due soon.")
            setShowAi(false)
          }}
          onDismiss={() => setShowAi(false)}
        >
          IT holds 4 provisioning tickets due within the next 3 working days, and 1 is already late (the laptop of Phạm Thu Trang). Notify the head of IT before 15:00 today to be ready for the 18/11 start date.
        </AiSuggestion>
      )}
      <div className="flex flex-wrap items-center gap-3">
        <Segmented
          label="Filter cases"
          value={f}
          onChange={setF}
          options={[
            { value: "open", label: "Open" },
            { value: "soon", label: "Starting within 7 days" },
            { value: "notready", label: "Not ready" },
            { value: "late", label: "Has overdue tasks" },
            { value: "all", label: "All" },
          ]}
        />
        <span className="flex-1" />
        <div className="relative w-[280px]">
          <Search className="pointer-events-none absolute top-2.5 left-2.5 size-4 text-fg3" aria-hidden />
          <label htmlFor="dash-q" className="sr-only">
            Search cases
          </label>
          <Input id="dash-q" className="pl-8" placeholder="Search by name, position, department" value={q} onChange={(e) => setQ(e.target.value)} />
        </div>
      </div>
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[1120px] text-left" aria-label="Onboarding cases">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["New employee", "Department · location", "Start date", "Case status", "Progress", "Ready for day one", "Overdue tasks"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {shown.map(({ c, s }) => {
              const st = CASE_STATE[c.state]
              return (
                <tr key={c.id} className="cursor-pointer border-b border-stroke2 last:border-0 hover:bg-bg3" onClick={() => nav(`/onboarding/cases/${c.id}`)}>
                  <td className="px-3 py-2">
                    <div className="flex items-center gap-2">
                      <Avatar name={c.name} />
                      <div>
                        {/* The link gives keyboard users the same action as clicking the row. */}
                        <Link to={`/onboarding/cases/${c.id}`} className="font-semibold hover:underline" onClick={(e) => e.stopPropagation()}>
                          {c.name}
                        </Link>
                        <div className="hrm-caption">
                          {c.position} · {c.id}
                        </div>
                      </div>
                    </div>
                  </td>
                  <td className="px-3 py-2">
                    {c.dept}
                    <div className="hrm-caption">
                      {c.location} · Manager {c.manager}
                    </div>
                  </td>
                  <td className="px-3 py-2 whitespace-nowrap tabular-nums">
                    {WEEKDAY_SHORT[c.d0.getDay()]}, {fmtDate(c.d0)}
                    <div className="hrm-caption">{relativeStart(c)}</div>
                  </td>
                  <td className="px-3 py-2">
                    <StatusBadge tone={st.tone} icon={st.icon}>
                      {st.label}
                    </StatusBadge>
                  </td>
                  <td className="px-3 py-2">
                    {c.state === "huy" ? (
                      <span className="hrm-caption">—</span>
                    ) : (
                      <div className="flex min-w-[110px] items-center gap-2">
                        <ProgressBar value={s.pct} label={`Required task progress of ${c.name}`} />
                        <span className="hrm-caption tabular-nums">{s.pct}%</span>
                      </div>
                    )}
                  </td>
                  <td className="px-3 py-2">
                    <ReadyCell c={c} s={s} />
                  </td>
                  <td className="px-3 py-2">
                    {s.late ? (
                      <StatusBadge tone="overdue" icon={AlertTriangle}>
                        {s.late} tasks
                      </StatusBadge>
                    ) : (
                      <span className="hrm-caption">0</span>
                    )}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
        {shown.length === 0 && (
          <EmptyState icon={Users} title="No cases">
            <p>No cases match the filter.</p>
            <Button variant="outline" className="mt-3" onClick={() => nav("/onboarding/processes")}>
              <Plus />
              Create case
            </Button>
          </EmptyState>
        )}
      </div>
    </Page>
  )
}
