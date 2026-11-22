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

/** P-OFB-01 Danh sách hồ sơ offboarding + tạo hồ sơ (UC-OFB-01). Hạn thanh toán = LWD + 14 ngày làm việc (BR-OFB-10). */
export function OfbCaseListPage() {
  const nav = useNavigate()
  const procs = ofbProcessStore.useStore()
  const [f, setF] = React.useState<Filter>("all")
  const [creating, setCreating] = React.useState<Process["type"] | null>(null)
  const rows = procs.filter((p) => f === "all" || p.status === f || (f === "done" && p.status === "issue"))
  const soon = procs.filter((p) => !["done", "issue"].includes(p.status) && fromIso(p.anchorDate) >= DEMO_TODAY && workingDaysBetween(DEMO_TODAY, fromIso(p.anchorDate)) <= 3)
  const noLock = soon.filter((p) => {
    const k = p.steps.find((s) => /^Khoá tài khoản/.test(s.title))
    return k?.owner && !["accepted", "deptAssigned"].includes(k.owner.state)
  })
  return (
    <Page>
      <PageHeader breadcrumb="Offboarding" title="Hồ sơ offboarding" description="Mỗi hồ sơ là kế hoạch theo ngày làm việc cuối (LWD) cho một người hoặc một đợt nhiều người. Chặng sinh theo lý do nghỉ." />
      <MessageBar intent="info">
        <b>Quy tắc:</b> khoá tài khoản chậm nhất cuối ngày LWD; tự ý bỏ việc thì khoá ngay (BR-OFB-06). Clearance quá hạn được leo thang, không mặc định là không tồn.
      </MessageBar>
      {soon.length > 0 && (
        <AiSuggestion label="Gợi ý của AI · LWD trong 3 ngày làm việc tới">
          {`${soon.length} hồ sơ có LWD trong 3 ngày làm việc tới: ${soon.map((p) => `${p.people.map((x) => x.name).join(", ")} (${fmtDate(fromIso(p.anchorDate))})`).join("; ")}.`}
          {noLock.length > 0 && ` ${noLock.length} hồ sơ chưa có người nhận ticket khoá tài khoản; nên nhắc IT trước 15:00 hôm nay.`}
        </AiSuggestion>
      )}
      <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
        {(
          [
            ["single", User, "Offboarding một người", "Thường tạo từ đơn nghỉ việc đã duyệt."],
            ["multi", Users, "Offboarding nhiều người", "Một đợt cùng LWD: hết hạn hợp đồng, cắt giảm. Bàn giao, tài sản, tài khoản khác nhau theo người."],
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
      <Segmented label="Lọc hồ sơ" value={f} onChange={setF} options={[{ value: "all", label: "Tất cả" }, { value: "draft", label: "Nháp" }, { value: "running", label: "Đang chạy" }, { value: "done", label: "Đã đóng" }]} />
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[1100px] text-left">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Hồ sơ", "Lý do", "LWD", "Người nghỉ", "Kết quả", "Ticket đã nhận", "Quá hạn", "Hạn thanh toán", "Trạng thái"].map((h) => (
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
                    <div className="hrm-caption">{p.id} · {p.type === "single" ? "Một người" : "Nhiều người"}</div>
                  </td>
                  <td className="px-3 py-2">{p.reason}</td>
                  <td className="px-3 py-2 whitespace-nowrap tabular-nums">
                    {WEEKDAY_SHORT[d.getDay()]}, {fmtDate(d)}
                    <div className="hrm-caption">{d < DEMO_TODAY ? "Đã qua" : `Còn ${workingDaysBetween(DEMO_TODAY, d)} ngày làm việc`}</div>
                  </td>
                  <td className="px-3 py-2">
                    <div className="flex items-center gap-1">
                      {p.people.slice(0, 3).map((x) => <Avatar key={x.id} name={x.name} size={28} />)}
                      <span className="hrm-caption">{p.people.length} người</span>
                    </div>
                    <div className="hrm-caption">{[...new Set(p.people.map((x) => x.dept.replace("Phòng ", "")))].join(", ")}</div>
                  </td>
                  <td className="px-3 py-2 tabular-nums">{all.filter((o) => outcomeDone(p, o, cfg)).length}/{all.length}</td>
                  <td className="px-3 py-2 tabular-nums">{t.ok}/{t.total}</td>
                  <td className="px-3 py-2">{late ? <StatusBadge tone="overdue" icon={AlertTriangle}>{late} chặng</StatusBadge> : <span className="hrm-caption">Không</span>}</td>
                  <td className="px-3 py-2 tabular-nums">
                    {fmtDate(addWorkingDays(d, 14))}
                    <div className="hrm-caption">LWD + 14 ngày làm việc</div>
                  </td>
                  <td className="px-3 py-2"><StatusBadge tone={st.tone} icon={st.icon}>{st.label}</StatusBadge></td>
                </tr>
              )
            })}
          </tbody>
        </table>
        {rows.length === 0 && <EmptyState icon={Users} title="Chưa có hồ sơ">Chọn một kiểu ở trên để tạo.</EmptyState>}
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
  const [name, setName] = React.useState(type === "multi" ? "Hết hạn HĐ 31/12/2026 · " : "Nghỉ việc · ")
  const [reason, setReason] = React.useState(type === "multi" ? REASONS[1] : REASONS[0])
  const [date, setDate] = React.useState("2026-12-31")
  const [err, setErr] = React.useState<Record<string, string>>({})
  return (
    <Dialog open={!!type} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{type === "multi" ? "Offboarding nhiều người" : "Offboarding một người"}</DialogTitle>
          <DialogDescription>Chặng sinh theo lý do nghỉ. Bạn bổ sung người nghỉ, loại hợp đồng, ngày gửi đơn ở chặng Hồ sơ người nghỉ.</DialogDescription>
        </DialogHeader>
        <Field label="Tên hồ sơ" htmlFor="nc-name" required error={err.name}>
          <Input id="nc-name" value={name} onChange={(e) => setName(e.target.value)} aria-invalid={!!err.name} />
        </Field>
        <Field label="Lý do nghỉ" htmlFor="nc-reason" required>
          <NativeSelect id="nc-reason" value={reason} onChange={(e) => setReason(e.target.value)}>
            {REASONS.map((r) => <option key={r}>{r}</option>)}
          </NativeSelect>
        </Field>
        <Field label="Ngày làm việc cuối (LWD)" htmlFor="nc-lwd" required error={err.date}>
          <Input id="nc-lwd" type="date" value={date} onChange={(e) => setDate(e.target.value)} aria-invalid={!!err.date} />
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Huỷ</Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!name.trim() || /·\s*$/.test(name.trim())) e.name = "Nhập tên hồ sơ đầy đủ."
              if (!date || (reason !== "Tự ý bỏ việc" && fromIso(date) <= cfg.clock)) e.date = "Chọn LWD sau hôm nay."
              setErr(e)
              if (!Object.keys(e).length) onCreate(name.trim(), date, reason)
            }}
          >
            Tạo và mở màn soạn
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
