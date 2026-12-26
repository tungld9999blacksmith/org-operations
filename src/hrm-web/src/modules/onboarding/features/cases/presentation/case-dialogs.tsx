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
const CANCEL_REASONS = ["Candidate declined the job", "Candidate did not show up on day one", "Company withdrew the offer"]

/** M: change the start date; due dates of open tasks follow the new date (BR-ONB-03). */
export function ChangeDateDialog({ c, onClose }: Props) {
  const toast = useToast()
  const [date, setDate] = React.useState(toIso(addWorkingDays(c.d0, 2)))
  const [error, setError] = React.useState("")
  return (
    <ReasonDialog
      title="Change start date"
      description="Deadlines of all unfinished tasks move with the new date; all parties are notified (BR-ONB-03)."
      requiredMessage="Enter the reason for changing the date."
      confirmLabel="Change date"
      onClose={onClose}
      validate={() => {
        const ok = !!date && fromIso(date) > DEMO_TODAY
        setError(ok ? "" : "Select a date after today.")
        return ok
      }}
      onConfirm={(reason) => {
        const n = caseTasks(c).filter(isOpenTask).length
        const d0 = fromIso(date)
        updateCase(c.id, (x) => ({ ...x, d0 }), `changed the start date from ${fmtDate(c.d0)} to ${fmtDate(d0)}: ${reason}`)
        toast(`Start date moved to ${fmtDate(d0)}. ${n} unfinished deadlines were recalculated.`)
        onClose()
      }}
    >
      <Field label="New start date" htmlFor="cd-date" required error={error}>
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
      title="Cancel onboarding"
      description={`Cancel the case of ${c.name}. The system closes ${open} open tickets and creates ${given.length} recovery tickets for items already issued${given.length ? ` (${given.map((t) => t.code).join(", ")})` : ""}. The case only becomes "Cancelled" when recovery is finished (BR-ONB-12).`}
      label="Note"
      confirmLabel="Cancel onboarding"
      destructive
      onClose={onClose}
      validate={() => {
        setError(reason ? "" : "Select a cancellation reason.")
        return !!reason
      }}
      onConfirm={(note) => {
        const cancel = note ? `${reason} (${note})` : reason
        updateCase(c.id, (x) => ({ ...x, state: "huy", cancel }), `cancelled onboarding: ${cancel}`)
        toast(`Cancelled case ${c.id}. Closed ${open} tickets, created ${given.length} recovery tickets.`, "info")
        onClose()
      }}
    >
      <Field label="Reason" htmlFor="cc-reason" required error={error}>
        <NativeSelect id="cc-reason" value={reason} onChange={(e) => setReason(e.target.value)} aria-invalid={!!error}>
          <option value="">Select a reason</option>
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
      .map((t) => ({ key: t.code, title: `${t.code} · ${t.name}`, detail: `Held by: ${t.owner}` })),
    ...DOC_TYPES.filter((d) => d.required && !["ok", "goc"].includes(c.docs[d.code] ?? "chua")).map((d) => ({ key: d.code, title: d.name, detail: DOC_STATE[c.docs[d.code] ?? "chua"].label })),
  ]
  const blocked = blockers.length > 0
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{blocked ? "The case cannot be closed yet" : "Close onboarding case"}</DialogTitle>
          <DialogDescription>
            {blocked
              ? "A case can only be closed when all required tasks are done and no required documents are missing (BR-ONB-14)."
              : `The system creates a probation review reminder for ${c.manager} 10 days before the deadline.`}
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
              Got it
            </Button>
          ) : (
            <>
              <Button variant="ghost" onClick={onClose}>
                Cancel
              </Button>
              <Button
                onClick={() => {
                  updateCase(c.id, (x) => ({ ...x, state: "dong" }), "closed the onboarding case")
                  toast("Case closed and probation review reminder created.")
                  onClose()
                }}
              >
                Close case
              </Button>
            </>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
