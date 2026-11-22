import * as React from "react"
import { useNavigate } from "react-router-dom"
import { AlertTriangle, ChevronRight, User, Users } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input } from "@/shared/components/ui/field"
import { Avatar, EmptyState, MessageBar, Page, PageHeader, Segmented } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { lateSteps, ticketStats } from "@/shared/process-engine/engine"
import { PROCESS_STATUS } from "@/shared/process-engine/status"
import type { Process } from "@/shared/process-engine/types"
import { onboardingConfig } from "@/modules/onboarding/config/process.config"
import { createOnbProcess, onbProcessStore } from "@/modules/onboarding/services/process.store"
import { addWorkingDays, fmtDate, fromIso, toIso, WEEKDAY_SHORT } from "@/shared/lib/dates"

type Filter = "all" | Process["status"]

/** P-ONB-02 Danh sách process onboarding + M-ONB-01 tạo process. */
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
        description="Mỗi process là kế hoạch onboarding theo timeline cho một người hoặc một đợt nhiều người cùng ngày đi làm."
      />
      <MessageBar intent="info">
        <b>Quy tắc:</b> mọi người trong một process đi qua cùng các chặng do HR quản lý. Khác nhau theo người chỉ ở chặng hội nhập phòng ban, thiết bị cấp phát và giấy tờ cần nộp.
      </MessageBar>
      <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
        {(
          [
            ["single", User, "Onboarding một người", "Một nhân viên mới, ngày đi làm riêng. Phù hợp tuyển lẻ, vị trí quản lý."],
            ["multi", Users, "Onboarding nhiều người", "Một đợt nhiều người cùng ngày đi làm, có thể khác phòng ban. Dùng chung buổi định hướng."],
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
        label="Lọc process"
        value={f}
        onChange={setF}
        options={[
          { value: "all", label: "Tất cả" },
          { value: "draft", label: "Nháp" },
          { value: "running", label: "Đang chạy" },
          { value: "done", label: "Hoàn tất" },
        ]}
      />
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[1000px] text-left">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Process", "Loại", "Ngày đi làm", "Người mới", "Chặng", "Ticket đã nhận", "Quá hạn", "Trạng thái", "Cập nhật"].map((h) => (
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
                    {p.type === "single" ? "Một người" : "Nhiều người"}
                  </td>
                  <td className="px-3 py-2 whitespace-nowrap">
                    {WEEKDAY_SHORT[d.getDay()]}, {fmtDate(d)}
                  </td>
                  <td className="px-3 py-2">
                    <div className="flex items-center gap-1">
                      {p.people.slice(0, 3).map((x) => (
                        <Avatar key={x.id} name={x.name} size={28} />
                      ))}
                      <span className="hrm-caption">{p.people.length} người</span>
                    </div>
                    <div className="hrm-caption">{[...new Set(p.people.map((x) => x.dept.replace("Phòng ", "")))].join(", ")}</div>
                  </td>
                  <td className="px-3 py-2">{p.steps.length - 1}</td>
                  <td className="px-3 py-2">
                    {t.ok}/{t.total}
                  </td>
                  <td className="px-3 py-2">
                    {late ? (
                      <StatusBadge tone="overdue" icon={AlertTriangle}>
                        {late} chặng
                      </StatusBadge>
                    ) : (
                      <span className="hrm-caption">Không</span>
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
          <EmptyState icon={Users} title="Chưa có process">
            Chọn một kiểu ở trên để tạo.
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
  const [name, setName] = React.useState(type === "multi" ? "Đợt mới" : "")
  const [date, setDate] = React.useState(toIso(addWorkingDays(onboardingConfig.clock, 10)))
  const [err, setErr] = React.useState<Record<string, string>>({})
  return (
    <Dialog open={!!type} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{type === "multi" ? "Onboarding nhiều người" : "Onboarding một người"}</DialogTitle>
          <DialogDescription>Chặng sinh từ mẫu có hiệu lực hôm nay (BR-ONB-02). Bạn thêm người mới ở chặng đầu.</DialogDescription>
        </DialogHeader>
        <Field label={type === "multi" ? "Tên đợt" : "Tên process"} htmlFor="np-name" required error={err.name}>
          <Input id="np-name" value={name} onChange={(e) => setName(e.target.value)} placeholder={type === "multi" ? "Đợt 08/12/2026 · Khối văn phòng" : "Onboarding Nguyễn Văn A"} aria-invalid={!!err.name} />
        </Field>
        <Field label="Ngày đi làm" htmlFor="np-d0" required error={err.date}>
          <Input id="np-d0" type="date" value={date} onChange={(e) => setDate(e.target.value)} aria-invalid={!!err.date} />
        </Field>
        <MessageBar intent="info">
          Ngày đi làm cần sau hôm nay; nên cách ít nhất 5 ngày làm việc để back-office kịp chuẩn bị.
        </MessageBar>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Huỷ
          </Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!name.trim()) e.name = "Nhập tên."
              if (!date || fromIso(date) <= onboardingConfig.clock) e.date = "Chọn ngày sau hôm nay."
              setErr(e)
              if (!Object.keys(e).length) onCreate(name.trim(), date)
            }}
          >
            Tạo và mở màn soạn
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
