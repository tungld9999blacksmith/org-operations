import * as React from "react"
import { useParams } from "react-router-dom"
import { FileX } from "lucide-react"

import { Button } from "@/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/components/ui/dialog"
import { Field, Textarea } from "@/components/ui/field"
import { EmptyState } from "@/components/hrm/primitives"
import { Tag } from "@/components/hrm/status-badge"
import { useToast } from "@/components/hrm/toast"
import { ProcessEditor } from "@/features/process-engine/components/process-editor"
import { nowText, outcomeDone } from "@/features/process-engine/engine"
import { offboardingConfig as cfg } from "@/features/offboarding/offboarding-config"
import { ofbProcessStore, updateOfbProcess } from "@/features/offboarding/offboarding-store"
import { addWorkingDays, fmtDate, fromIso } from "@/lib/dates"

/** P-OFB-02 Soạn hồ sơ offboarding. Đóng hồ sơ theo BR-OFB-15: còn kết quả chưa xong thì phải ghi lý do, trạng thái "Đóng có tồn đọng". */
export function OfbCaseEditorPage() {
  const { caseId } = useParams()
  const toast = useToast()
  const p = ofbProcessStore.useStore((all) => all.find((x) => x.id === caseId))
  const [closing, setClosing] = React.useState(false)
  const [reason, setReason] = React.useState("")
  const [err, setErr] = React.useState("")
  if (!p) return <EmptyState icon={FileX} title="Không tìm thấy hồ sơ" />
  const open = p.steps.flatMap((s) => s.outcomes.filter((o) => !outcomeDone(p, o, cfg)).map((o) => `${s.title}: ${o.text}`))
  return (
    <>
      <ProcessEditor
        cfg={cfg}
        process={p}
        update={(fn) => updateOfbProcess(p.id, fn)}
        headerExtra={
          <>
            {p.reason && <Tag>{p.reason}</Tag>}
            <Tag>Hạn thanh toán {fmtDate(addWorkingDays(fromIso(p.anchorDate), 14))}</Tag>
          </>
        }
        headerActions={
          p.status === "running" && (
            <Button variant="outline" onClick={() => setClosing(true)}>
              Đóng hồ sơ
            </Button>
          )
        }
      />
      <Dialog open={closing} onOpenChange={setClosing}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Đóng hồ sơ</DialogTitle>
            <DialogDescription>{open.length ? `Còn ${open.length} kết quả chưa xong. Đóng có tồn đọng cần ghi lý do (BR-OFB-15).` : "Mọi kết quả đã xong. Hồ sơ chuyển sang Hoàn tất."}</DialogDescription>
          </DialogHeader>
          {open.length > 0 && (
            <>
              <ul className="max-h-40 list-disc overflow-y-auto pl-5 text-[13px]">
                {open.slice(0, 12).map((o) => <li key={o}>{o}</li>)}
              </ul>
              <Field label="Lý do đóng khi còn tồn đọng" htmlFor="cl-r" required error={err}>
                <Textarea id="cl-r" value={reason} onChange={(e) => setReason(e.target.value)} aria-invalid={!!err} />
              </Field>
            </>
          )}
          <DialogFooter>
            <Button variant="ghost" onClick={() => setClosing(false)}>Huỷ</Button>
            <Button
              onClick={() => {
                if (open.length && !reason.trim()) return setErr("Nhập lý do.")
                updateOfbProcess(p.id, (x) => ({ ...x, status: open.length ? "issue" : "done", updatedAt: nowText(cfg) }))
                setClosing(false)
                toast(open.length ? "Đã đóng hồ sơ có tồn đọng; lý do được lưu." : "Đã đóng hồ sơ.")
              }}
            >
              {open.length ? "Đóng có tồn đọng" : "Đóng hồ sơ"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </>
  )
}
