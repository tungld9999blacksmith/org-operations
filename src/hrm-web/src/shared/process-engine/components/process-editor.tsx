import * as React from "react"
import { Link } from "react-router-dom"
import { Check, Eye, User, Users } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Input } from "@/shared/components/ui/field"
import { StatusBadge } from "@/shared/components/status-badge"
import { AssistantChat } from "@/shared/components/assistant-chat"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, nowText, publishErrors, sortedSteps, stepDate } from "@/shared/process-engine/engine"
import { newLibraryItem, type Update } from "@/shared/process-engine/mutations"
import type { Process, Step } from "@/shared/process-engine/types"
import { LibraryPanel } from "@/shared/process-engine/components/library-panel"
import { PersonDrawer } from "@/shared/process-engine/components/person-drawer"
import { PrepChecklist } from "@/shared/process-engine/components/prep-checklist"
import { StepTimeline } from "@/shared/process-engine/components/step-timeline"
import { TicketDrawer } from "@/shared/process-engine/components/ticket-drawer"
import { PROCESS_STATUS } from "@/shared/process-engine/status"
import { fmtDate, fromIso, WEEKDAY_SHORT, workingDaysBetween } from "@/shared/lib/dates"

type Props = {
  cfg: ProcessConfig
  process: Process
  update: Update
  /** Thông tin thêm trên header (ví dụ hạn thanh toán với offboarding). */
  headerExtra?: React.ReactNode
  /** Nút thêm trên header (ví dụ Đóng hồ sơ). */
  headerActions?: React.ReactNode
}

/**
 * Màn soạn process (P-ONB-03 / P-OFB-02): checklist chuẩn bị ở trên, timeline chặng ở giữa,
 * cột phải gồm tài liệu import/export và trợ lý.
 */
export function ProcessEditor({ cfg, process: p, update, headerExtra, headerActions }: Props) {
  const toast = useToast()
  const [ticketFor, setTicketFor] = React.useState<{ step: Step; person: string | null } | null>(null)
  const [viewTicket, setViewTicket] = React.useState<Step | null>(null)
  const [personId, setPersonId] = React.useState<string | null>(null)
  const [preview, setPreview] = React.useState(false)
  const [errors, setErrors] = React.useState<string[] | null>(null)
  const anchor = anchorOf(p)
  const st = PROCESS_STATUS[p.status]
  const touch: Update = (fn) => update((x) => ({ ...fn(x), updatedAt: nowText(cfg) }))

  const publish = () => {
    const e = publishErrors(p, cfg)
    if (e.length) {
      setErrors(e)
      return
    }
    touch((x) => ({ ...x, status: x.status === "draft" ? "running" : x.status }))
    toast(p.status === "draft" ? "Đã phát hành. Ticket còn lại đã gửi, cổng đã mở cho từng người." : "Đã cập nhật kế hoạch. Người phụ trách được báo thay đổi.")
  }

  return (
    <div className="flex h-full min-h-0 flex-col gap-3 p-4">
      <div className="flex flex-wrap items-start gap-3">
        <div className="min-w-[280px] flex-1">
          <nav className="hrm-caption flex items-center gap-1" aria-label="Breadcrumb">
            <Link to={cfg.listPath} className="hover:underline">
              {cfg.module === "onboarding" ? "Process onboarding" : "Hồ sơ offboarding"}
            </Link>
            <span>›</span>
            <span>{p.name}</span>
          </nav>
          <div className="flex items-center gap-2">
            <label htmlFor="ed-name" className="sr-only">
              Tên process
            </label>
            <Input
              id="ed-name"
              value={p.name}
              onChange={(e) => touch((x) => ({ ...x, name: e.target.value }))}
              className="h-10 max-w-[520px] border-transparent bg-transparent px-1 text-[24px] font-semibold hover:border-stroke1"
            />
            <StatusBadge tone={st.tone} icon={st.icon}>
              {st.label}
            </StatusBadge>
          </div>
          <div className="hrm-caption mt-1 flex flex-wrap items-center gap-2">
            <span className="flex items-center gap-1">
              {p.type === "single" ? <User className="size-3.5" /> : <Users className="size-3.5" />}
              {cfg.module === "onboarding" ? "Onboarding" : "Offboarding"} {p.type === "single" ? "một người" : "nhiều người"}
            </span>
            <span>·</span>
            <label htmlFor="ed-anchor">{cfg.anchorLabel}</label>
            <Input
              id="ed-anchor"
              type="date"
              value={p.anchorDate}
              className="h-8 w-auto"
              onChange={(e) => {
                if (!e.target.value) return
                if (fromIso(e.target.value) <= cfg.clock) {
                  toast(`${cfg.anchorLabel} phải sau hôm nay.`, "error")
                  return
                }
                touch((x) => ({ ...x, anchorDate: e.target.value }))
                toast(`Đã đổi ${cfg.anchorLabel.toLowerCase()}. Hạn và lịch của mọi chặng tính lại theo ngày mới.`, "info")
              }}
            />
            <span>{WEEKDAY_SHORT[anchor.getDay()]}</span>
            {anchor > cfg.clock && <span>· còn {workingDaysBetween(cfg.clock, anchor)} ngày làm việc</span>}
            <span>·</span>
            <span>
              {p.people.length} {cfg.personNoun}
            </span>
            {headerExtra}
            <span>·</span>
            <span>Cập nhật {p.updatedAt}</span>
          </div>
        </div>
        <div className="flex flex-wrap gap-2">
          <Button variant="outline" onClick={() => setPreview(true)}>
            <Eye />
            Xem như {cfg.personNoun}
          </Button>
          <Button variant="ghost" onClick={() => toast("Đã lưu nháp.")}>
            Lưu nháp
          </Button>
          {headerActions}
          <Button onClick={publish}>
            <Check />
            {p.status === "draft" ? "Phát hành" : "Cập nhật kế hoạch"}
          </Button>
        </div>
      </div>

      <div className="grid min-h-0 flex-1 grid-cols-1 gap-3 xl:grid-cols-[minmax(0,1fr)_360px]">
        <div className="flex min-h-[560px] flex-col gap-3">
          <PrepChecklist cfg={cfg} process={p} update={touch} />
          <StepTimeline
            cfg={cfg}
            process={p}
            update={touch}
            onOpenPerson={setPersonId}
            onCreateTicket={(step, person) => setTicketFor({ step, person })}
            onViewTicket={setViewTicket}
          />
        </div>
        <aside className="flex min-h-[560px] flex-col gap-3" aria-label="Tài liệu và trợ lý">
          <LibraryPanel process={p} onImport={(name) => touch((x) => ({ ...x, library: [newLibraryItem(name), ...x.library] }))} />
          <AssistantChat
            className="min-h-[320px] flex-1"
            title={`Trợ lý ${cfg.module}`}
            subtitle="Nhập hồ sơ, tài liệu, liên kết nguồn và chỉnh kế hoạch. Bạn bấm Thêm hoặc Áp dụng."
            intro={`Gửi tệp, dán danh sách ${cfg.personNoun} hoặc đường dẫn tài liệu để nhập liệu. Mình cũng kiểm tra xung đột lịch, dời giờ, thêm chặng và tóm tắt kế hoạch.`}
            suggestions={["Kiểm tra xung đột", "Tóm tắt kế hoạch", "Chặng nào quá hạn?", ...cfg.intakeSources.slice(0, 2)]}
            respond={(q) => cfg.assistant(p, q)}
            placeholder={`Dán danh sách ${cfg.personNoun}, đường dẫn tài liệu hoặc yêu cầu`}
          />
        </aside>
      </div>

      <TicketDrawer cfg={cfg} process={p} step={ticketFor?.step ?? null} person={ticketFor?.person ?? null} update={touch} onClose={() => setTicketFor(null)} />
      {personId && <PersonDrawer key={personId} cfg={cfg} process={p} personId={personId} update={touch} onClose={() => setPersonId(null)} />}

      <Dialog open={!!viewTicket} onOpenChange={(o) => !o && setViewTicket(null)}>
        <DialogContent className="sm:max-w-xl">
          <DialogHeader>
            <DialogTitle>{viewTicket?.ticket?.id} · {viewTicket?.ticket?.title}</DialogTitle>
            <DialogDescription>
              Gửi {viewTicket?.ticket?.to} · {viewTicket?.ticket?.by}
            </DialogDescription>
          </DialogHeader>
          <pre className="max-h-[60vh] overflow-y-auto rounded-lg bg-bg2 p-3 font-sans whitespace-pre-wrap">{viewTicket?.ticket?.description}</pre>
        </DialogContent>
      </Dialog>

      <Dialog open={preview} onOpenChange={setPreview}>
        <DialogContent className="sm:max-w-2xl">
          <DialogHeader>
            <DialogTitle>Xem như {cfg.personNoun}</DialogTitle>
            <DialogDescription>Những gì {cfg.personNoun} thấy trên cổng: thời gian, địa điểm và việc cần làm ở từng chặng.</DialogDescription>
          </DialogHeader>
          <ol className="flex max-h-[60vh] flex-col gap-2 overflow-y-auto">
            {sortedSteps(p)
              .filter((s) => s.kind !== "people")
              .map((s) => (
                <li key={s.id} className="grid grid-cols-[120px_1fr] gap-3 rounded-lg border border-stroke2 p-2">
                  <div className="tabular-nums">
                    <div className="font-semibold">{s.deadlineOnly ? `Hạn ${s.start}` : s.start}</div>
                    <div className="hrm-caption">{fmtDate(stepDate(p, s))}</div>
                  </div>
                  <div>
                    <div className="font-semibold">{s.title}</div>
                    <div className="hrm-caption">{s.place}</div>
                    {s.personAction && <div className="mt-0.5">{s.personAction}</div>}
                  </div>
                </li>
              ))}
          </ol>
        </DialogContent>
      </Dialog>

      <Dialog open={!!errors} onOpenChange={(o) => !o && setErrors(null)}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Chưa phát hành được</DialogTitle>
            <DialogDescription>Sửa {errors?.length} lỗi dưới đây rồi phát hành lại.</DialogDescription>
          </DialogHeader>
          <ul className="list-disc pl-5">
            {errors?.map((e) => (
              <li key={e}>{e}</li>
            ))}
          </ul>
          <DialogFooter>
            <Button onClick={() => setErrors(null)}>Đã hiểu</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
