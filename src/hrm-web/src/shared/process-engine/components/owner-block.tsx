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

/** The "In charge" block of a step (F-ONB-18): ticket to a department, or choose a person by availability. */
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

  const inDept = cfg.members.filter((m) => !o.dept || o.dept === "The new hire’s department" || m.dept === o.dept)
  const list = (q ? cfg.members.filter((m) => normalize(m.name + m.dept + m.role).includes(normalize(q))) : inDept)
    .slice()
    .sort((a, b) => Number(availability(cfg, b.name).free) - Number(availability(cfg, a.name).free))
    .slice(0, 5)
  const picking = o.mode === "person" && (!o.person || o.state === "declined" || o.state === "none" || repick)

  return (
    <div className="flex flex-col gap-3 rounded-xl border border-stroke2 bg-bg2 p-3">
      <div className="flex flex-wrap items-center gap-2">
        <span className="flex-1 font-semibold">In charge</span>
        <Segmented
          label="How to assign"
          value={o.mode}
          onChange={(v) => setOwner({ mode: v, state: "none", person: undefined })}
          options={[
            { value: "dept", label: "Ticket to a department" },
            { value: "person", label: "Choose a specific person" },
          ]}
        />
      </div>
      <Field label="Responsible department" htmlFor={`od-${s.id}`}>
        <NativeSelect id={`od-${s.id}`} value={o.dept} onChange={(e) => {
            if (o.state !== "none") toast("Changing the department cancels the old ticket; send it again.", "info")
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
            <span className="hrm-caption flex-1">The department receives the ticket and arranges the supporter.</span>
            <Button variant="outline" onClick={() => onCreateTicket(null)}>
              <Ticket />
              Create ticket for the department
            </Button>
          </div>
        ) : o.state === "sent" ? (
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge tone="processing" icon={RefreshCw}>
              Sent · waiting for the department to assign someone
            </StatusBadge>
            <span className="flex-1" />
            <Button
              variant="ghost"
              onClick={() => {
                const m = cfg.members.find((x) => x.dept === o.dept)
                setOwner({ state: "deptAssigned", person: m?.name ?? "Manager of each department" })
                toast(`Simulate: department ${o.dept} assigned ${m?.name ?? "manager of each department"}.`, "info")
              }}
            >
              Simulate: the department assigns someone
            </Button>
          </div>
        ) : (
          <StatusBadge tone="done" icon={Check}>
            The department assigned: {o.person}
          </StatusBadge>
        ))}

      {o.mode === "person" && (
        <>
          {o.state === "declined" && (
            <MessageBar intent="error">
              <b>{o.person}</b> declined: {o.reason}. Choose someone else or send the ticket to a department.
            </MessageBar>
          )}
          {o.state === "pending" && !repick && (
            <div className="flex flex-wrap items-center gap-2">
              <StatusBadge tone="pending" icon={Clock}>
                Waiting for {o.person} to accept · before 17:00 {fmtDate(addWorkingDays(cfg.clock, 1))}
              </StatusBadge>
              <span className="flex-1" />
              <Button variant="ghost" onClick={() => setOwner({ state: "accepted" })}>
                Simulate: accept
              </Button>
              <Button variant="ghost" onClick={() => setOwner({ state: "declined", reason: "Busy with something else in this time slot" })}>
                Simulate: decline
              </Button>
            </div>
          )}
          {o.state === "accepted" && !repick && (
            <div className="flex items-center gap-2">
              <StatusBadge tone="done" icon={Check}>
                {o.person} accepted
              </StatusBadge>
              <span className="flex-1" />
              <Button variant="ghost" onClick={() => setRepick(true)}>
                Change person
              </Button>
            </div>
          )}
          {picking && (
            <div className="flex flex-col gap-2">
              <div className="relative">
                <Search className="pointer-events-none absolute top-2.5 left-2.5 size-4 text-fg3" aria-hidden />
                <label className="sr-only" htmlFor={`q-${s.id}`}>
                  Find a supporter
                </label>
                <Input id={`q-${s.id}`} className="pl-8" value={q} onChange={(e) => setQ(e.target.value)} placeholder="Search by name, department, role" />
              </div>
              {list.length === 0 && <span className="hrm-caption">No matching people found.</span>}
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
                      Select and send ticket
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
          {s.ticket.id} · {s.ticket.withEmail ? "ticket with email" : "ticket only"} · {s.ticket.by}
          <button type="button" className="text-sapphire-fg hover:underline" onClick={onViewTicket}>
            View content
          </button>
        </div>
      )}
      <span className="hrm-caption flex items-center gap-1">
        <XCircle className="size-3.5" aria-hidden />
        The recipient should accept or decline early so HR can reassign in time.
      </span>
      <Dialog open={!!busyPick} onOpenChange={(v) => !v && setBusyPick(null)}>
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>This person is busy</DialogTitle>
            <DialogDescription>
              {busyPick}: {busyPick && availability(cfg, busyPick).text}. Send the ticket anyway? The recipient may decline.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button variant="ghost" onClick={() => setBusyPick(null)}>
              Choose someone else
            </Button>
            <Button
              onClick={() => {
                const name = busyPick
                setBusyPick(null)
                setRepick(false)
                onCreateTicket(name)
              }}
            >
              Send ticket anyway
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
