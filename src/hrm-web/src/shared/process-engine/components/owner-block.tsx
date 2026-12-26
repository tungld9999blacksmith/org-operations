import * as React from "react"
import { Check, Clock, RefreshCw, Search, Ticket, XCircle } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { Avatar, MessageBar, Segmented } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { availability } from "@/shared/process-engine/engine"
import { patchStep, type Update } from "@/shared/process-engine/mutations"
import type { Step } from "@/shared/process-engine/types"
import { addWorkingDays, fmtDate, normalize } from "@/shared/lib/dates"

/** Khối "Phụ trách" của chặng (F-ONB-18): ticket tới phòng ban hoặc chọn người theo lịch rảnh. */
export function OwnerBlock({
  cfg,
  step: s,
  update,
  onCreateTicket,
  onViewTicket,
}: {
  cfg: ProcessConfig
  step: Step
  update: Update
  onCreateTicket: (person: string | null) => void
  onViewTicket: () => void
}) {
  const toast = useToast()
  const [q, setQ] = React.useState("")
  const [repick, setRepick] = React.useState(false)
  const [busyPick, setBusyPick] = React.useState<string | null>(null)
  const o = s.owner!
  const setOwner = (patch: Partial<typeof o>) => update(patchStep(s.id, (st) => ({ ...st, owner: { ...st.owner!, ...patch } })))

  const inDept = cfg.members.filter((m) => !o.dept || o.dept === "Phòng ban của người mới" || m.dept === o.dept)
  const list = (q ? cfg.members.filter((m) => normalize(m.name + m.dept + m.role).includes(normalize(q))) : inDept)
    .slice()
    .sort((a, b) => Number(availability(cfg, b.name).free) - Number(availability(cfg, a.name).free))
    .slice(0, 5)
  const picking = o.mode === "person" && (!o.person || o.state === "declined" || o.state === "none" || repick)

  return (
    <div className="flex flex-col gap-3 rounded-xl border border-stroke2 bg-bg2 p-3">
      <div className="flex flex-wrap items-center gap-2">
        <span className="flex-1 font-semibold">Phụ trách</span>
        <Segmented
          label="Cách chỉ định"
          value={o.mode}
          onChange={(v) => setOwner({ mode: v, state: "none", person: undefined })}
          options={[
            { value: "dept", label: "Ticket tới phòng ban" },
            { value: "person", label: "Chọn người cụ thể" },
          ]}
        />
      </div>
      <Field label="Phòng ban trách nhiệm" htmlFor={`od-${s.id}`}>
        <NativeSelect id={`od-${s.id}`} value={o.dept} onChange={(e) => {
            if (o.state !== "none") toast("Đổi phòng ban: ticket cũ sẽ bị huỷ, cần gửi lại.", "info")
            setOwner({ dept: e.target.value, state: "none", person: undefined })
          }}>
          {cfg.ownerDepts.map((d) => (
            <option key={d}>{d}</option>
          ))}
        </NativeSelect>
      </Field>

      {o.mode === "dept" &&
        (o.state === "none" ? (
          <div className="flex flex-wrap items-center gap-2">
            <span className="hrm-caption flex-1">Phòng ban nhận ticket và tự sắp xếp người hỗ trợ.</span>
            <Button variant="outline" onClick={() => onCreateTicket(null)}>
              <Ticket />
              Tạo ticket tới phòng ban
            </Button>
          </div>
        ) : o.state === "sent" ? (
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge tone="processing" icon={RefreshCw}>
              Đã gửi · chờ phòng ban phân công người
            </StatusBadge>
            <span className="flex-1" />
            <Button
              variant="ghost"
              onClick={() => {
                const m = cfg.members.find((x) => x.dept === o.dept)
                setOwner({ state: "deptAssigned", person: m?.name ?? "Quản lý từng phòng" })
                toast(`Giả lập: phòng ${o.dept} phân công ${m?.name ?? "quản lý từng phòng"}.`, "info")
              }}
            >
              Giả lập: phòng ban phân công
            </Button>
          </div>
        ) : (
          <StatusBadge tone="done" icon={Check}>
            Phòng ban đã phân công: {o.person}
          </StatusBadge>
        ))}

      {o.mode === "person" && (
        <>
          {o.state === "declined" && (
            <MessageBar intent="error">
              <b>{o.person}</b> từ chối: {o.reason}. Chọn người khác hoặc gửi ticket tới phòng ban.
            </MessageBar>
          )}
          {o.state === "pending" && !repick && (
            <div className="flex flex-wrap items-center gap-2">
              <StatusBadge tone="pending" icon={Clock}>
                Chờ {o.person} chấp nhận · trước 17:00 {fmtDate(addWorkingDays(cfg.clock, 1))}
              </StatusBadge>
              <span className="flex-1" />
              <Button variant="ghost" onClick={() => setOwner({ state: "accepted" })}>
                Giả lập: chấp nhận
              </Button>
              <Button variant="ghost" onClick={() => setOwner({ state: "declined", reason: "Bận lịch khác trong khung giờ này" })}>
                Giả lập: từ chối
              </Button>
            </div>
          )}
          {o.state === "accepted" && !repick && (
            <div className="flex items-center gap-2">
              <StatusBadge tone="done" icon={Check}>
                {o.person} đã nhận
              </StatusBadge>
              <span className="flex-1" />
              <Button variant="ghost" onClick={() => setRepick(true)}>
                Đổi người
              </Button>
            </div>
          )}
          {picking && (
            <div className="flex flex-col gap-2">
              <div className="relative">
                <Search className="pointer-events-none absolute top-2.5 left-2.5 size-4 text-fg3" aria-hidden />
                <label className="sr-only" htmlFor={`q-${s.id}`}>
                  Tìm người hỗ trợ
                </label>
                <Input id={`q-${s.id}`} className="pl-8" value={q} onChange={(e) => setQ(e.target.value)} placeholder="Tìm theo tên, phòng ban, vai trò" />
              </div>
              {list.length === 0 && <span className="hrm-caption">Không tìm thấy người phù hợp.</span>}
              {list.map((m) => {
                const a = availability(cfg, m.name)
                return (
                  <div key={m.name} className="flex items-center gap-2 rounded-lg bg-bg1 px-2 py-1.5">
                    <Avatar name={m.name} size={28} />
                    <div className="min-w-0 flex-1">
                      <div className="text-[13px] font-semibold">
                        {m.name} <span className="hrm-caption font-normal">· {m.role === m.dept ? m.dept : `${m.role}, ${m.dept}`}</span>
                      </div>
                      <div className={a.free ? "flex items-center gap-1 text-[12px] text-ok-fg" : "flex items-center gap-1 text-[12px] text-warn-fg"}>
                        {a.free ? <Check className="size-3" aria-hidden /> : <Clock className="size-3" aria-hidden />}
                        {a.text}
                      </div>
                    </div>
                    <Button
                      variant={a.free ? "outline" : "ghost"}
                      size="sm"
                      onClick={() => {
                        if (!a.free) {
                          setBusyPick(m.name)
                          return
                        }
                        setRepick(false)
                        onCreateTicket(m.name)
                      }}
                    >
                      Chọn, gửi ticket
                    </Button>
                  </div>
                )
              })}
            </div>
          )}
        </>
      )}
      {s.ticket && (
        <div className="hrm-caption flex flex-wrap items-center gap-1">
          <Ticket className="size-3.5" aria-hidden />
          {s.ticket.id} · {s.ticket.withEmail ? "ticket kèm email" : "chỉ ticket"} · {s.ticket.by}
          <button type="button" className="text-sapphire-fg hover:underline" onClick={onViewTicket}>
            Xem nội dung
          </button>
        </div>
      )}
      <span className="hrm-caption flex items-center gap-1">
        <XCircle className="size-3.5" aria-hidden />
        Người nhận cần chấp nhận hoặc từ chối sớm để HR kịp phân bổ lại.
      </span>
      <Dialog open={!!busyPick} onOpenChange={(v) => !v && setBusyPick(null)}>
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Người này đang bận</DialogTitle>
            <DialogDescription>
              {busyPick}: {busyPick && availability(cfg, busyPick).text}. Vẫn gửi ticket? Người nhận có thể từ chối.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button variant="ghost" onClick={() => setBusyPick(null)}>
              Chọn người khác
            </Button>
            <Button
              onClick={() => {
                const name = busyPick
                setBusyPick(null)
                setRepick(false)
                onCreateTicket(name)
              }}
            >
              Vẫn gửi ticket
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
