import * as React from "react"
import { Link, useParams } from "react-router-dom"
import { AlertTriangle, CalendarDays, Check, FileText, Mail } from "lucide-react"

import { Button, buttonVariants } from "@/components/ui/button"
import { AiSuggestion, EmptyState, KeyValue, MessageBar, Page, PageHeader, Panel, ProgressBar, TabBar } from "@/components/hrm/primitives"
import { StatusBadge } from "@/components/hrm/status-badge"
import { useToast } from "@/components/hrm/toast"
import { CASES, caseStats, DOC_TYPES, SIDES, type Side } from "@/features/onboarding/data/case-data"
import { CASE_STATE, DOC_STATE, TASK_STATE } from "@/features/onboarding/onboarding-status"
import { fmtDate, fmtDayMonth } from "@/lib/dates"

type Tab = "tasks" | "docs" | "mail" | "hist"

/** P-ONB-04 Case of one new hire: checklist by party, documents, letters, history; D-1 readiness card. */
export function CaseDetailPage() {
  const { caseId } = useParams()
  const toast = useToast()
  const [tab, setTab] = React.useState<Tab>("tasks")
  const c = CASES.find((x) => x.id === caseId)
  if (!c) return <EmptyState icon={FileText} title="Case not found" />
  const s = caseStats(c)
  const st = CASE_STATE[c.state]

  return (
    <Page>
      <PageHeader
        breadcrumb={
          <>
            <Link to="/onboarding" className="hover:underline">
              Onboarding
            </Link>
            <span>›</span>
            <span>{c.id}</span>
          </>
        }
        title={c.name}
        description={`${c.position} · ${c.dept} · ${c.location}`}
        actions={
          <>
            {c.processId && (
              <Link className={buttonVariants({ variant: "outline" })} to={`/onboarding/processes/${c.processId}`}>
                Open process
              </Link>
            )}
            <Link className={buttonVariants({ variant: "outline" })} to={`/onboarding/track/${c.id}`}>
              Shared tracking
            </Link>
            <Button disabled={!s.ready || c.state === "huy"} onClick={() => toast("Prototype: closing a case checks BR-ONB-14 first.", "info")}>
              Close case
            </Button>
          </>
        }
      />
      {c.cancel && <MessageBar intent="warning">Case cancelled: {c.cancel}. Recovery tickets for items already issued are created automatically (BR-ONB-12).</MessageBar>}
      <Panel>
        <KeyValue
          className="md:grid-cols-[auto_1fr_auto_1fr]"
          items={[
            ["Status", <StatusBadge key="s" tone={st.tone} icon={st.icon}>{st.label}</StatusBadge>],
            ["Start date", fmtDate(c.d0)],
            ["Manager", c.manager],
            ["Buddy", c.buddy || "Not assigned"],
            ["Contract", c.contract],
            ["Template", c.template],
          ]}
        />
      </Panel>
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex flex-col gap-3">
          <TabBar
            label="Case content"
            value={tab}
            onChange={setTab}
            tabs={[
              { value: "tasks", label: "Checklist" },
              { value: "docs", label: "Documents" },
              { value: "mail", label: "Letters, notifications" },
              { value: "hist", label: "History" },
            ]}
          />
          {tab === "tasks" &&
            (Object.keys(SIDES) as Side[]).map((side) => {
              const ts = s.tasks.filter((t) => t.side === side)
              return (
                <Panel key={side} title={SIDES[side]} actions={<span className="hrm-caption">{ts.filter((t) => t.state === "xong").length}/{ts.length}</span>} bodyClassName="p-0">
                  <ul className="divide-y divide-stroke2">
                    {ts.map((t) => {
                      const ts2 = TASK_STATE[t.state]
                      return (
                        <li key={t.code} className="grid grid-cols-[64px_minmax(0,1fr)_auto] items-center gap-3 px-4 py-2">
                          <span className="hrm-caption tabular-nums">{t.code}</span>
                          <div className="min-w-0">
                            <div className={t.state === "xong" ? "text-fg3 line-through" : ""}>{t.name}</div>
                            <div className="hrm-caption">
                              {t.owner} · due {fmtDayMonth(t.due)}
                              {!t.required && " · optional"}
                              {t.ticket && " · has tickets"}
                              {t.late && <span className="font-semibold text-err-fg"> · late</span>}
                            </div>
                          </div>
                          <StatusBadge tone={ts2.tone} icon={ts2.icon}>
                            {ts2.label}
                          </StatusBadge>
                        </li>
                      )
                    })}
                  </ul>
                </Panel>
              )
            })}
          {tab === "docs" && (
            <Panel bodyClassName="p-0">
              <ul className="divide-y divide-stroke2">
                {DOC_TYPES.map(([code, name]) => {
                  const d = DOC_STATE[c.docs[code] ?? "chua"]
                  return (
                    <li key={code} className="flex items-center gap-3 px-4 py-2">
                      <FileText className="size-4 text-fg3" aria-hidden />
                      <span className="flex-1">
                        {name}
                        {c.deferredDue?.[code] && <span className="hrm-caption"> · resubmission due {c.deferredDue[code]}</span>}
                      </span>
                      <StatusBadge tone={d.tone} icon={d.icon}>
                        {d.label}
                      </StatusBadge>
                    </li>
                  )
                })}
              </ul>
              {(c.flags ?? 0) > 0 && (
                <div className="border-t border-stroke2 p-4">
                  <MessageBar intent="warning">
                    {c.flags} flags need HR Admin attention.{" "}
                    <Link to="/onboarding/review" className="text-sapphire-fg underline">
                      Open document review
                    </Link>
                  </MessageBar>
                </div>
              )}
            </Panel>
          )}
          {tab === "mail" && (
            <Panel bodyClassName="p-0">
              <ul className="divide-y divide-stroke2">
                {(
                  [
                    ["welcome", "Welcome email, onboarding information"],
                    ["firstday", "First-day reminder email: parking, dress code, schedule"],
                  ] as const
                ).map(([k, name]) => (
                  <li key={k} className="flex items-center gap-3 px-4 py-2">
                    <Mail className="size-4 text-fg3" aria-hidden />
                    <span className="flex-1">{name}</span>
                    {c.mail[k] ? (
                      <StatusBadge tone="done" icon={Check}>
                        Sent {c.mail[k]}
                      </StatusBadge>
                    ) : (
                      <Button variant="outline" size="sm" onClick={() => toast("Draft email opened. The data is filled in from the case; you press send (BR-ONB-10).", "info")}>
                        Compose email
                      </Button>
                    )}
                  </li>
                ))}
              </ul>
            </Panel>
          )}
          {tab === "hist" && (
            <Panel>
              <ol className="flex flex-col gap-2">
                {[
                  ["17/11/2026 08:00", "System", "IT-01 is 1 day overdue. Reminder sent to IT · Phạm Minh Khoa."],
                  ["16/11/2026 15:10", "Mai Phương", "Updated Key information (version 2): arrival time 08:30."],
                  ["13/11/2026 21:20", c.name, "Submitted soft copies of the personal documents."],
                  ["06/11/2026 09:12", "Mai Phương", "Created the case from the process and issued 12 tickets."],
                ].map(([at, who, what]) => (
                  <li key={at} className="grid grid-cols-[140px_1fr] gap-3">
                    <span className="hrm-caption tabular-nums">{at}</span>
                    <span>
                      <b>{who}</b> {what}
                    </span>
                  </li>
                ))}
              </ol>
            </Panel>
          )}
        </div>
        <aside className="flex flex-col gap-3">
          <Panel title="Ready for day one">
            <div className="flex flex-col gap-2">
              <ProgressBar value={s.pct} label={`Progress ${s.pct}%`} />
              <div className="hrm-caption">
                {s.done}/{s.total} required tasks · {s.late} tasks late
              </div>
              {s.ready ? (
                <StatusBadge tone="done" icon={Check}>
                  D-1 conditions met
                </StatusBadge>
              ) : (
                <ul className="flex flex-col gap-1">
                  {s.missing.map((t) => (
                    <li key={t.code} className="flex items-start gap-1.5">
                      {t.late ? <AlertTriangle className="mt-0.5 size-3.5 text-err-fg" /> : <CalendarDays className="mt-0.5 size-3.5 text-fg3" />}
                      <span>
                        {t.name}
                        <span className="hrm-caption block">
                          {t.owner} · due {fmtDayMonth(t.due)}
                        </span>
                      </span>
                    </li>
                  ))}
                </ul>
              )}
            </div>
          </Panel>
          {s.late > 0 && (
            <AiSuggestion meta="AI summarizes the risks; due dates and late tasks are calculated by the system." applyLabel="Remind the task owner" onApply={() => toast("Reminder sent to the owners of late tasks.")}>
              {`${s.late} late tasks: ${s.tasks
                .filter((t) => t.late)
                .map((t) => `${t.code} (${t.owner})`)
                .join(", ")}. If the laptop is not available before 14:00 today, ask IT for a spare machine in time for the first day.`}
            </AiSuggestion>
          )}
        </aside>
      </div>
    </Page>
  )
}
