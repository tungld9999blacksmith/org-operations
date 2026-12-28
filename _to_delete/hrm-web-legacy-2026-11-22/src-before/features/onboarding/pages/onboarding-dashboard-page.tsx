import * as React from "react"
import { Link, useNavigate } from "react-router-dom"
import { AlertTriangle, Check, Plus, Search } from "lucide-react"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/field"
import { AiSuggestion, Avatar, EmptyState, Page, PageHeader, ProgressBar, Segmented } from "@/components/hrm/primitives"
import { StatusBadge } from "@/components/hrm/status-badge"
import { useToast } from "@/components/hrm/toast"
import { CASES, caseStats } from "@/features/onboarding/data/case-data"
import { CASE_STATE } from "@/features/onboarding/onboarding-status"
import { DEMO_TODAY } from "@/app/demo-clock"
import { fmtDate, normalize, WEEKDAY_SHORT, workingDaysBetween } from "@/lib/dates"

type Filter = "open" | "soon" | "notready" | "late" | "all"

/** P-ONB-01 Onboarding overview (UC-ONB-10): day-one readiness, overdue tasks by party. */
export function OnboardingDashboardPage() {
  const nav = useNavigate()
  const toast = useToast()
  const [f, setF] = React.useState<Filter>("open")
  const [q, setQ] = React.useState("")
  const [showAi, setShowAi] = React.useState(true)
  const rows = CASES.map((c) => ({ c, s: caseStats(c) }))
  const open = rows.filter((r) => !["dong", "huy"].includes(r.c.state))
  const soon = open.filter((r) => r.c.d0 >= DEMO_TODAY && workingDaysBetween(DEMO_TODAY, r.c.d0) <= 5)
  const kpis: [string, number, string][] = [
    ["Open cases", open.length, "Closed and cancelled cases are not counted"],
    ["Starting within 7 days", soon.length, "By start date"],
    ["Not ready for the first day", soon.filter((r) => !r.s.ready).length, "D-1 conditions still open"],
    ["Overdue tasks", open.reduce((n, r) => n + r.s.late, 0), "Calculated by the system from due dates"],
  ]
  const shown = rows
    .filter((r) =>
      f === "all" ? true : f === "open" ? open.includes(r) : f === "soon" ? soon.includes(r) : f === "notready" ? open.includes(r) && !r.s.ready && r.c.state === "chuanbi" : r.s.late > 0,
    )
    .filter((r) => !q || normalize(`${r.c.name} ${r.c.position} ${r.c.dept}`).includes(normalize(q)))

  return (
    <Page>
      <PageHeader
        breadcrumb="Onboarding"
        title="Onboarding overview"
        description="Track cases by start date, day-one readiness and overdue tasks of each party (UC-ONB-10)."
        actions={
          <Button onClick={() => nav("/onboarding/processes")}>
            <Plus />
            Create process
          </Button>
        }
      />
      <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
        {kpis.map(([label, n, hint]) => (
          <div key={label} className="rounded-xl border border-stroke2 bg-bg1 p-4">
            <div className="hrm-caption">{label}</div>
            <div className="hrm-title2 tabular-nums">{n}</div>
            <div className="hrm-caption">{hint}</div>
          </div>
        ))}
      </div>
      {showAi && (
        <AiSuggestion
          label="AI suggestion · risks this week"
          meta="Figures are calculated by the system from work tickets. AI only suggests; it does not send reminders for you."
          applyLabel="Remind the head of IT"
          onApply={() => {
            toast("Reminder sent to the IT department lead.")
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
        <table className="w-full min-w-[1040px] text-left">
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
                    <div className="hrm-caption">{c.location}</div>
                  </td>
                  <td className="px-3 py-2">
                    {WEEKDAY_SHORT[c.d0.getDay()]}, {fmtDate(c.d0)}
                    <div className="hrm-caption">
                      {c.d0 < DEMO_TODAY ? "Passed" : c.d0.getTime() === DEMO_TODAY.getTime() ? "Today" : `There are ${workingDaysBetween(DEMO_TODAY, c.d0)} working days`}
                    </div>
                  </td>
                  <td className="px-3 py-2">
                    <StatusBadge tone={st.tone} icon={st.icon}>
                      {st.label}
                    </StatusBadge>
                  </td>
                  <td className="px-3 py-2">
                    <ProgressBar value={s.pct} label={`Progress ${s.pct}%`} />
                    <div className="hrm-caption mt-1 tabular-nums">
                      {s.done}/{s.total} required tasks
                    </div>
                  </td>
                  <td className="px-3 py-2">
                    {c.state === "huy" ? (
                      <span className="hrm-caption">—</span>
                    ) : s.ready ? (
                      <StatusBadge tone="done" icon={Check}>
                        Ready
                      </StatusBadge>
                    ) : (
                      <span className="hrm-caption">Remaining: {s.missing.length} the conditions</span>
                    )}
                  </td>
                  <td className="px-3 py-2">
                    {s.late ? (
                      <StatusBadge tone="overdue" icon={AlertTriangle}>
                        {s.late} tasks
                      </StatusBadge>
                    ) : (
                      <span className="hrm-caption">No</span>
                    )}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
        {shown.length === 0 && <EmptyState icon={Search} title="No cases">Change the filter or the keyword.</EmptyState>}
      </div>
    </Page>
  )
}
