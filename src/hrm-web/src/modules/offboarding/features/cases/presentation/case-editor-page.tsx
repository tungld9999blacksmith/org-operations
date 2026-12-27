import * as React from "react"
import { useParams } from "react-router-dom"
import { FileX } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Textarea } from "@/shared/components/ui/field"
import { EmptyState } from "@/shared/components/primitives"
import { Tag } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { ProcessEditor } from "@/shared/process-engine/components/process-editor"
import { nowText, outcomeDone } from "@/shared/process-engine/engine"
import { offboardingConfig as cfg } from "@/modules/offboarding/config/process.config"
import { ofbProcessStore, updateOfbProcess } from "@/modules/offboarding/services/process.store"
import { addWorkingDays, fmtDate, fromIso } from "@/shared/lib/dates"

/** P-OFB-02 Offboarding case editor. Closing follows BR-OFB-15: if results are unfinished, a reason is required and the status is "Closed with open items". */
export function OfbCaseEditorPage() {
  const { caseId } = useParams()
  const toast = useToast()
  const p = ofbProcessStore.useStore((all) => all.find((x) => x.id === caseId))
  const [closing, setClosing] = React.useState(false)
  const [reason, setReason] = React.useState("")
  const [err, setErr] = React.useState("")
  if (!p) return <EmptyState icon={FileX} title="Case not found" />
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
            <Tag>Payment due {fmtDate(addWorkingDays(fromIso(p.anchorDate), 14))}</Tag>
          </>
        }
        headerActions={
          p.status === "running" && (
            <Button variant="outline" onClick={() => setClosing(true)}>
              Close case
            </Button>
          )
        }
      />
      <Dialog open={closing} onOpenChange={setClosing}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Close case</DialogTitle>
            <DialogDescription>{open.length ? `There are ${open.length} unfinished results. Closing with open items requires a reason (BR-OFB-15).` : "All results are done. The case moves to Completed."}</DialogDescription>
          </DialogHeader>
          {open.length > 0 && (
            <>
              <ul className="max-h-40 list-disc overflow-y-auto pl-5 text-[13px]">
                {open.slice(0, 12).map((o) => <li key={o}>{o}</li>)}
              </ul>
              <Field label="Reason for closing with open items" htmlFor="cl-r" required error={err}>
                <Textarea id="cl-r" value={reason} onChange={(e) => setReason(e.target.value)} aria-invalid={!!err} />
              </Field>
            </>
          )}
          <DialogFooter>
            <Button variant="ghost" onClick={() => setClosing(false)}>Cancel</Button>
            <Button
              onClick={() => {
                if (open.length && !reason.trim()) return setErr("Enter a reason.")
                updateOfbProcess(p.id, (x) => ({ ...x, status: open.length ? "issue" : "done", updatedAt: nowText(cfg) }))
                setClosing(false)
                toast(open.length ? "Case closed with open items; the reason was saved." : "Case closed.")
              }}
            >
              {open.length ? "Closed with open items" : "Close case"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </>
  )
}
