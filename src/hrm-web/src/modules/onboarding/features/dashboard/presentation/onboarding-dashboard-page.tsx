import * as React from "react"
import { Link, useNavigate } from "react-router-dom"
import { AlertTriangle, Check, Plus, Search } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Input } from "@/shared/components/ui/field"
import { AiSuggestion, Avatar, EmptyState, Page, PageHeader, ProgressBar, Segmented } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { CASES, caseStats } from "@/modules/onboarding/mocks/case.data"
import { CASE_STATE } from "@/modules/onboarding/config/status.config"
import { DEMO_TODAY } from "@/config/demo-clock.config"
import { fmtDate, normalize, WEEKDAY_SHORT, workingDaysBetween } from "@/shared/lib/dates"

type Filter = "open" | "soon" | "notready" | "late" | "all"

/** P-ONB-01 Tổng quan onboarding (UC-ONB-10): sẵn sàng ngày đầu, việc trễ theo bên. */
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
    ["Hồ sơ đang mở", open.length, "Không tính hồ sơ đã đóng, đã huỷ"],
    ["Vào làm trong 7 ngày", soon.length, "Theo ngày đi làm"],
    ["Chưa sẵn sàng ngày đầu", soon.filter((r) => !r.s.ready).length, "Còn điều kiện D-1 chưa xong"],
    ["Việc trễ hạn", open.reduce((n, r) => n + r.s.late, 0), "Do hệ thống tính theo hạn"],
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
        title="Tổng quan onboarding"
        description="Theo dõi hồ sơ theo ngày đi làm, mức sẵn sàng ngày đầu và việc trễ hạn của từng bên (UC-ONB-10)."
        actions={
          <Button onClick={() => nav("/onboarding/processes")}>
            <Plus />
            Tạo process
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
          label="Gợi ý của AI · rủi ro tuần này"
          meta="Số liệu do hệ thống tính từ ticket thực hiện. AI chỉ gợi ý, không tự nhắc thay bạn."
          applyLabel="Nhắc trưởng bộ phận IT"
          onApply={() => {
            toast("Đã gửi nhắc tới trưởng bộ phận IT.")
            setShowAi(false)
          }}
          onDismiss={() => setShowAi(false)}
        >
          IT đang giữ 4 ticket cấp phát có hạn trong 3 ngày làm việc tới, 1 ticket đã trễ (laptop của Phạm Thu Trang). Nên báo trưởng bộ phận IT trước 15:00 hôm nay để kịp ngày đi làm 18/11.
        </AiSuggestion>
      )}
      <div className="flex flex-wrap items-center gap-3">
        <Segmented
          label="Lọc hồ sơ"
          value={f}
          onChange={setF}
          options={[
            { value: "open", label: "Đang mở" },
            { value: "soon", label: "Vào làm trong 7 ngày" },
            { value: "notready", label: "Chưa sẵn sàng" },
            { value: "late", label: "Có việc trễ" },
            { value: "all", label: "Tất cả" },
          ]}
        />
        <span className="flex-1" />
        <div className="relative w-[280px]">
          <Search className="pointer-events-none absolute top-2.5 left-2.5 size-4 text-fg3" aria-hidden />
          <label htmlFor="dash-q" className="sr-only">
            Tìm hồ sơ
          </label>
          <Input id="dash-q" className="pl-8" placeholder="Tìm theo tên, vị trí, phòng ban" value={q} onChange={(e) => setQ(e.target.value)} />
        </div>
      </div>
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[1040px] text-left">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Nhân viên mới", "Phòng ban · địa điểm", "Ngày đi làm", "Trạng thái hồ sơ", "Tiến độ", "Sẵn sàng ngày đầu", "Việc trễ"].map((h) => (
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
                      {c.d0 < DEMO_TODAY ? "Đã qua" : c.d0.getTime() === DEMO_TODAY.getTime() ? "Hôm nay" : `Còn ${workingDaysBetween(DEMO_TODAY, c.d0)} ngày làm việc`}
                    </div>
                  </td>
                  <td className="px-3 py-2">
                    <StatusBadge tone={st.tone} icon={st.icon}>
                      {st.label}
                    </StatusBadge>
                  </td>
                  <td className="px-3 py-2">
                    <ProgressBar value={s.pct} label={`Tiến độ ${s.pct}%`} />
                    <div className="hrm-caption mt-1 tabular-nums">
                      {s.done}/{s.total} việc bắt buộc
                    </div>
                  </td>
                  <td className="px-3 py-2">
                    {c.state === "huy" ? (
                      <span className="hrm-caption">—</span>
                    ) : s.ready ? (
                      <StatusBadge tone="done" icon={Check}>
                        Sẵn sàng
                      </StatusBadge>
                    ) : (
                      <span className="hrm-caption">Còn {s.missing.length} điều kiện</span>
                    )}
                  </td>
                  <td className="px-3 py-2">
                    {s.late ? (
                      <StatusBadge tone="overdue" icon={AlertTriangle}>
                        {s.late} việc
                      </StatusBadge>
                    ) : (
                      <span className="hrm-caption">Không</span>
                    )}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
        {shown.length === 0 && <EmptyState icon={Search} title="Không có hồ sơ">Đổi bộ lọc hoặc từ khoá.</EmptyState>}
      </div>
    </Page>
  )
}
