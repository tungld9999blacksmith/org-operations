import * as React from "react"
import { AlertTriangle, Bell, Check, X } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { EmptyState, Segmented } from "@/shared/components/primitives"
import { ReasonDialog } from "@/shared/components/reason-dialog"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { SIDES, type CaseTask, type OnbCase, type Side } from "@/modules/onboarding/mocks/case.data"
import { TASK_STATE } from "@/modules/onboarding/config/status.config"
import { isOpenCase, setCaseTask } from "@/modules/onboarding/services/case.store"
import { dayLabel, fmtDate } from "@/shared/lib/dates"

type Filter = "all" | "open" | "late" | "ticket"
const isOpenTask = (t: CaseTask) => t.state !== "xong" && t.state !== "na"
const MATCH: Record<Filter, (t: CaseTask) => boolean> = { all: () => true, open: isOpenTask, late: (t) => t.late, ticket: (t) => t.ticket }
/** HR and HR Admin tick their own tasks here. AD-01 closes only from the document review page. */
const canFinish = (t: CaseTask) => /^(HR|AD)-/.test(t.code) && t.code !== "AD-01"

export function CaseTasksTab({ c, tasks }: { c: OnbCase; tasks: CaseTask[] }) {
  const toast = useToast()
  const [f, setF] = React.useState<Filter>("all")
  const [skip, setSkip] = React.useState<CaseTask | null>(null)
  const groups = (Object.keys(SIDES) as Side[]).map((side) => ({ side, ts: tasks.filter((t) => t.side === side && MATCH[f](t)) })).filter((g) => g.ts.length)

  return (
    <>
      <div className="flex flex-wrap items-center gap-3">
        <Segmented
          label="Filter tasks"
          value={f}
          onChange={setF}
          options={[
            { value: "all", label: "All" },
            { value: "open", label: "Not done" },
            { value: "late", label: "Overdue" },
            { value: "ticket", label: "Has ticket" },
          ]}
        />
        <span className="flex-1" />
        <span className="hrm-caption">{tasks.length} tasks · deadlines are in working days relative to D0</span>
      </div>
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        {groups.length ? (
          <table className="w-full min-w-[780px] table-fixed text-left" aria-label="Checklist onboarding">
            <colgroup>
              <col />
              <col className="w-[170px]" />
              <col className="w-[112px]" />
              <col className="w-[150px]" />
              <col className="w-[150px]" />
            </colgroup>
            <thead className="sr-only">
              <tr>
                {["Task", "Owner", "Due", "Status", "Actions"].map((h) => (
                  <th key={h}>{h}</th>
                ))}
              </tr>
            </thead>
            {groups.map(({ side, ts }) => (
              <tbody key={side}>
                <tr className="border-b border-stroke2 bg-bg2">
                  <th colSpan={5} scope="rowgroup" className="px-3 py-2 font-semibold">
                    {SIDES[side]}
                    <span className="hrm-caption ml-2 font-normal">
                      {ts.filter((t) => t.state === "xong").length}/{ts.length} done
                    </span>
                  </th>
                </tr>
                {ts.map((t) => {
                  const st = TASK_STATE[t.state]
                  return (
                    <tr key={t.code} className="border-b border-stroke2 last:border-0">
                      <td className="px-3 py-2">
                        <div className="hrm-caption">
                          {t.code}
                          {!t.required && " · optional"}
                        </div>
                        <div>{t.name}</div>
                        {t.ticket && (
                          <button type="button" className="text-[12px] text-sapphire-fg hover:underline" onClick={() => toast(`Open ticket ${t.ticketId} (prototype).`, "info")}>
                            {t.ticketId}
                          </button>
                        )}
                      </td>
                      <td className="px-3 py-2">{t.owner}</td>
                      <td className="px-3 py-2">
                        {fmtDate(t.due)}
                        <div className="hrm-caption">{dayLabel(t.offset)}</div>
                      </td>
                      <td className="px-3 py-2">
                        <div className="flex flex-col items-start gap-1">
                          <StatusBadge tone={st.tone} icon={st.icon}>
                            {st.label}
                          </StatusBadge>
                          {t.late && (
                            <StatusBadge tone="overdue" icon={AlertTriangle}>
                              Overdue
                            </StatusBadge>
                          )}
                        </div>
                      </td>
                      <td className="px-3 py-2">
                        {isOpenTask(t) && isOpenCase(c) && (
                          <div className="flex justify-end">
                            {canFinish(t) ? (
                              <Button
                                variant="ghost"
                                aria-label={`Mark as done ${t.code}`}
                                onClick={() => {
                                  setCaseTask(c.id, t.code, "xong", `completed ${t.code} · ${t.name}`)
                                  toast(`Completed ${t.code}.`)
                                }}
                              >
                                <Check />
                                Xong
                              </Button>
                            ) : (
                              <Button variant="ghost" aria-label={`reminded ${t.owner} about ${t.code}`} onClick={() => toast(`Reminder sent to ${t.owner} about ${t.code}.`, "info")}>
                                <Bell />
                                Remind
                              </Button>
                            )}
                            <Button variant="ghost" size="icon-lg" title="Not applicable" aria-label={`Not applicable ${t.code}`} onClick={() => setSkip(t)}>
                              <X />
                            </Button>
                          </div>
                        )}
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            ))}
          </table>
        ) : (
          <EmptyState icon={Check} title="No tasks">
            No tasks match the filter.
          </EmptyState>
        )}
      </div>
      {skip && (
        <ReasonDialog
          title="Mark as not applicable"
          description={`${skip.code} · ${skip.name}.${skip.required ? " This is a required task, so a reason is needed (BR-ONB-04)." : ""}${skip.ticket ? " The related ticket will be closed." : ""}`}
          requiredMessage="Enter a reason to save in the case history."
          confirmLabel="Not applicable"
          onClose={() => setSkip(null)}
          onConfirm={(reason) => {
            setCaseTask(c.id, skip.code, "na", `marked ${skip.code} as not applicable: ${reason}`)
            toast(`${skip.code} changed to Not applicable.`, "info")
            setSkip(null)
          }}
        />
      )}
    </>
  )
}
