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
          label="Lọc việc"
          value={f}
          onChange={setF}
          options={[
            { value: "all", label: "Tất cả" },
            { value: "open", label: "Chưa xong" },
            { value: "late", label: "Trễ hạn" },
            { value: "ticket", label: "Có ticket" },
          ]}
        />
        <span className="flex-1" />
        <span className="hrm-caption">{tasks.length} việc · hạn tính theo ngày làm việc so với D0</span>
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
                {["Việc", "Người giữ", "Hạn", "Trạng thái", "Thao tác"].map((h) => (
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
                      {ts.filter((t) => t.state === "xong").length}/{ts.length} xong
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
                          {!t.required && " · tuỳ chọn"}
                        </div>
                        <div>{t.name}</div>
                        {t.ticket && (
                          <button type="button" className="text-[12px] text-sapphire-fg hover:underline" onClick={() => toast(`Mở ticket ${t.ticketId} (prototype).`, "info")}>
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
                              Trễ hạn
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
                                aria-label={`Đánh dấu xong ${t.code}`}
                                onClick={() => {
                                  setCaseTask(c.id, t.code, "xong", `hoàn thành ${t.code} · ${t.name}`)
                                  toast(`Đã hoàn thành ${t.code}.`)
                                }}
                              >
                                <Check />
                                Xong
                              </Button>
                            ) : (
                              <Button variant="ghost" aria-label={`Nhắc ${t.owner} về ${t.code}`} onClick={() => toast(`Đã nhắc ${t.owner} về ${t.code}.`, "info")}>
                                <Bell />
                                Nhắc
                              </Button>
                            )}
                            <Button variant="ghost" size="icon-lg" title="Không áp dụng" aria-label={`Không áp dụng ${t.code}`} onClick={() => setSkip(t)}>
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
          <EmptyState icon={Check} title="Không có việc nào">
            Không có việc khớp bộ lọc.
          </EmptyState>
        )}
      </div>
      {skip && (
        <ReasonDialog
          title="Đánh dấu không áp dụng"
          description={`${skip.code} · ${skip.name}.${skip.required ? " Đây là việc bắt buộc nên cần ghi lý do (BR-ONB-04)." : ""}${skip.ticket ? " Ticket liên quan sẽ được đóng." : ""}`}
          requiredMessage="Nhập lý do để lưu vào lịch sử hồ sơ."
          confirmLabel="Không áp dụng"
          onClose={() => setSkip(null)}
          onConfirm={(reason) => {
            setCaseTask(c.id, skip.code, "na", `đánh dấu ${skip.code} không áp dụng: ${reason}`)
            toast(`${skip.code} chuyển sang Không áp dụng.`, "info")
            setSkip(null)
          }}
        />
      )}
    </>
  )
}
