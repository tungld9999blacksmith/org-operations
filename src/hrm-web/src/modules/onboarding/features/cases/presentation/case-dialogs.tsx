import * as React from "react"
import { X } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { ReasonDialog } from "@/shared/components/reason-dialog"
import { useToast } from "@/shared/components/toast"
import { DEMO_TODAY } from "@/config/demo-clock.config"
import { caseTasks, DOC_TYPES, type OnbCase } from "@/modules/onboarding/mocks/case.data"
import { DOC_STATE } from "@/modules/onboarding/config/status.config"
import { updateCase } from "@/modules/onboarding/services/case.store"
import { addWorkingDays, fmtDate, fromIso, toIso } from "@/shared/lib/dates"

type Props = { c: OnbCase; onClose: () => void }
const isOpenTask = (t: { state: string }) => t.state !== "xong" && t.state !== "na"
const CANCEL_REASONS = ["Ứng viên không nhận việc", "Ứng viên không đến ngày đầu", "Công ty rút offer"]

/** M: change the start date; due dates of open tasks follow the new date (BR-ONB-03). */
export function ChangeDateDialog({ c, onClose }: Props) {
  const toast = useToast()
  const [date, setDate] = React.useState(toIso(addWorkingDays(c.d0, 2)))
  const [error, setError] = React.useState("")
  return (
    <ReasonDialog
      title="Đổi ngày đi làm"
      description="Hạn của mọi việc chưa hoàn thành sẽ dời theo ngày mới; các bên nhận thông báo (BR-ONB-03)."
      requiredMessage="Nhập lý do đổi ngày."
      confirmLabel="Đổi ngày"
      onClose={onClose}
      validate={() => {
        const ok = !!date && fromIso(date) > DEMO_TODAY
        setError(ok ? "" : "Chọn ngày sau hôm nay.")
        return ok
      }}
      onConfirm={(reason) => {
        const n = caseTasks(c).filter(isOpenTask).length
        const d0 = fromIso(date)
        updateCase(c.id, (x) => ({ ...x, d0 }), `đổi ngày đi làm từ ${fmtDate(c.d0)} sang ${fmtDate(d0)}: ${reason}`)
        toast(`Đã dời ngày đi làm sang ${fmtDate(d0)}. ${n} hạn chưa hoàn thành được tính lại.`)
        onClose()
      }}
    >
      <Field label="Ngày đi làm mới" htmlFor="cd-date" required error={error}>
        <Input id="cd-date" type="date" value={date} onChange={(e) => setDate(e.target.value)} aria-invalid={!!error} />
      </Field>
    </ReasonDialog>
  )
}

/** M: cancel onboarding; closes open tickets and creates recall tickets (BR-ONB-12). */
export function CancelCaseDialog({ c, onClose }: Props) {
  const toast = useToast()
  const [reason, setReason] = React.useState("")
  const [error, setError] = React.useState("")
  const tickets = caseTasks(c).filter((t) => t.ticket)
  const open = tickets.filter(isOpenTask).length
  const given = tickets.filter((t) => t.state === "xong" && /^(IT|HC)-/.test(t.code))
  return (
    <ReasonDialog
      title="Huỷ onboarding"
      description={`Huỷ hồ sơ của ${c.name}. Hệ thống đóng ${open} ticket đang mở và tạo ${given.length} ticket thu hồi cho thứ đã cấp${given.length ? ` (${given.map((t) => t.code).join(", ")})` : ""}. Hồ sơ chỉ chuyển "Đã huỷ" khi thu hồi xong (BR-ONB-12).`}
      label="Ghi chú"
      confirmLabel="Huỷ onboarding"
      destructive
      onClose={onClose}
      validate={() => {
        setError(reason ? "" : "Chọn lý do huỷ.")
        return !!reason
      }}
      onConfirm={(note) => {
        const cancel = note ? `${reason} (${note})` : reason
        updateCase(c.id, (x) => ({ ...x, state: "huy", cancel }), `huỷ onboarding: ${cancel}`)
        toast(`Đã huỷ hồ sơ ${c.id}. Đóng ${open} ticket, tạo ${given.length} ticket thu hồi.`, "info")
        onClose()
      }}
    >
      <Field label="Lý do" htmlFor="cc-reason" required error={error}>
        <NativeSelect id="cc-reason" value={reason} onChange={(e) => setReason(e.target.value)} aria-invalid={!!error}>
          <option value="">Chọn lý do</option>
          {CANCEL_REASONS.map((r) => (
            <option key={r}>{r}</option>
          ))}
        </NativeSelect>
      </Field>
    </ReasonDialog>
  )
}

/** M: close the case, or list what still blocks it (BR-ONB-14). */
export function CloseCaseDialog({ c, onClose }: Props) {
  const toast = useToast()
  const blockers = [
    ...caseTasks(c)
      .filter((t) => t.required && isOpenTask(t))
      .map((t) => ({ key: t.code, title: `${t.code} · ${t.name}`, detail: `Đang giữ: ${t.owner}` })),
    ...DOC_TYPES.filter((d) => d.required && !["ok", "goc"].includes(c.docs[d.code] ?? "chua")).map((d) => ({ key: d.code, title: d.name, detail: DOC_STATE[c.docs[d.code] ?? "chua"].label })),
  ]
  const blocked = blockers.length > 0
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{blocked ? "Chưa đóng được hồ sơ" : "Đóng hồ sơ onboarding"}</DialogTitle>
          <DialogDescription>
            {blocked
              ? "Hồ sơ chỉ đóng khi mọi việc bắt buộc xong và không còn giấy tờ bắt buộc bị thiếu (BR-ONB-14)."
              : `Hệ thống tạo nhắc đánh giá thử việc cho ${c.manager} trước hạn 10 ngày.`}
          </DialogDescription>
        </DialogHeader>
        {blocked && (
          <ul className="flex max-h-[50vh] flex-col gap-2 overflow-y-auto">
            {blockers.map((b) => (
              <li key={b.key} className="flex items-start gap-2">
                <X className="mt-0.5 size-4 shrink-0 text-err-fg" aria-hidden />
                <span>
                  {b.title}
                  <span className="hrm-caption block">{b.detail}</span>
                </span>
              </li>
            ))}
          </ul>
        )}
        <DialogFooter>
          {blocked ? (
            <Button variant="outline" onClick={onClose}>
              Đã hiểu
            </Button>
          ) : (
            <>
              <Button variant="ghost" onClick={onClose}>
                Huỷ
              </Button>
              <Button
                onClick={() => {
                  updateCase(c.id, (x) => ({ ...x, state: "dong" }), "đóng hồ sơ onboarding")
                  toast("Đã đóng hồ sơ và tạo nhắc đánh giá thử việc.")
                  onClose()
                }}
              >
                Đóng hồ sơ
              </Button>
            </>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
