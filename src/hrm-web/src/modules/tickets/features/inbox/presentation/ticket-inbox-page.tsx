import * as React from "react"
import { AlertTriangle, CalendarDays, Check, Circle, Clock, Inbox, RefreshCw, Ticket, User, Users, X, type LucideIcon } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { AiSuggestion, EmptyState, KeyValue, MessageBar, Page, PageHeader, SectionLabel, Segmented, TabBar } from "@/shared/components/primitives"
import { StatusBadge, type BadgeTone } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { roleStore } from "@/config/roles.config"
import { ONB_CLOCK } from "@/config/demo-clock.config"
import { BO_ROLES, BO_TICKETS, NEW_HIRE_WHO, type BoState, type BoTicket } from "@/modules/tickets/mocks/backoffice.data"
import { durationText } from "@/shared/lib/time-status"

const ST: Record<BoState, [BadgeTone, LucideIcon, string]> = {
  sent: ["pending", Clock, "Waiting for assignment"],
  pending: ["pending", Clock, "Waiting for you to accept"],
  accepted: ["processing", RefreshCw, "Accepted"],
  deptAssigned: ["processing", RefreshCw, "Assigned"],
  declined: ["rejected", X, "Declined"],
  done: ["done", Check, "Complete"],
}
type TK = "late" | "soon" | "ok" | "done" | "closed"
const ORDER: Record<TK, number> = { late: 0, soon: 1, ok: 2, done: 3, closed: 4 }
const p2 = (n: number) => String(n).padStart(2, "0")
const fmtDT = (d: Date) => `${p2(d.getHours())}:${p2(d.getMinutes())} ${p2(d.getDate())}/${p2(d.getMonth() + 1)}`
const waiting = (t: BoTicket) => t.st === "sent" || t.st === "pending"

/** Time status (ADR-006): timed tasks are "due soon" when ≤ 2 hours remain; day-based tasks when ≤ 30 hours remain. */
function tStat(t: BoTicket): { k: TK; txt: string } {
  if (t.st === "declined") return { k: "closed", txt: "" }
  if (t.st === "done") return { k: "done", txt: "" }
  const w = waiting(t)
  const due = w ? t.acceptDue : t.due
  const ms = due.getTime() - ONB_CLOCK.getTime()
  const lab = w ? " to accept" : ""
  if (ms < 0) return { k: "late", txt: `Overdue${lab} · late by ${durationText(ms)}` }
  const timed = !/^Due/.test(t.when) && !w
  const soon = timed ? ms <= 2 * 36e5 : ms <= 30 * 36e5
  return { k: soon ? "soon" : "ok", txt: `${soon ? "Due soon" : "On time"}${lab} · ${durationText(ms)}` }
}
function TBadge({ s }: { s: { k: TK; txt: string } }) {
  if (s.k === "late") return <StatusBadge tone="overdue" icon={AlertTriangle}>{s.txt}</StatusBadge>
  if (s.k === "soon") return <StatusBadge tone="pending" icon={Clock}>{s.txt}</StatusBadge>
  if (s.k === "ok") return <StatusBadge tone="draft" icon={CalendarDays}>{s.txt}</StatusBadge>
  return null
}
const bucket = (t: BoTicket) => (waiting(t) ? "need" : t.st === "accepted" || t.st === "deptAssigned" ? "doing" : "done")
type Bucket = ReturnType<typeof bucket>

type Modal = { kind: "decline" | "update" | "asset"; t: BoTicket; oc?: number } | null

/** P-ONB-09 Onboarding ticket inbox for the back office (IT, Administration, C&B, L&D): accept/decline, assign, mark results as done. */
export function TicketInboxPage() {
  const roleKey = roleStore.useStore((r) => r.onboarding)
  return <TicketInbox key={roleKey} roleKey={roleKey} />
}

function TicketInbox({ roleKey }: { roleKey: string }) {
  const toast = useToast()
  const [picked, setPickedRaw] = React.useState<string>(BO_ROLES[roleKey] ? roleKey : "it")
  const R = BO_ROLES[picked]
  const [tks, setTks] = React.useState<BoTicket[]>(BO_TICKETS)
  const [box, setBox] = React.useState<"mine" | "dept">("mine")
  const [filt, setFilt] = React.useState<Bucket>("need")
  const [sel, setSel] = React.useState<string | null>(null)
  const [modal, setModal] = React.useState<Modal>(null)
  const [asg, setAsg] = React.useState(R.members[0])
  const setPicked = (k: string) => {
    setPickedRaw(k)
    setBox("mine")
    setSel(null)
    setAsg(BO_ROLES[k].members[0])
  }

  const clock = React.useRef(16 * 60 + 40)
  const now = () => {
    clock.current += 1
    return `17/11/2026 ${p2(Math.floor(clock.current / 60))}:${p2(clock.current % 60)}`
  }
  const inBox = (t: BoTicket) => t.dept === R.dept && (box === "dept" || t.assignee === R.name || t.st === "pending" || (t.st === "sent" && R.lead))
  const L = tks.filter(inBox)
  const S = L.filter((t) => bucket(t) === filt).sort((a, b) => ORDER[tStat(a).k] - ORDER[tStat(b).k])
  const t = S.find((x) => x.id === sel) ?? S[0]
  const late = L.filter((x) => tStat(x).k === "late")
  const soon = L.filter((x) => tStat(x).k === "soon")

  const patch = (id: string, fn: (t: BoTicket) => BoTicket) => setTks((all) => all.map((x) => (x.id === id ? fn(x) : x)))
  const log = (x: BoTicket, what: string): BoTicket => ({ ...x, log: [...x.log, [R.name, what, now()]] })
  const go = (f: Bucket, id: string) => {
    setFilt(f)
    setSel(id)
  }
  const doneOc = (tk: BoTicket, i: number, res?: string) => {
    patch(tk.id, (x) => log({ ...x, oc: x.oc.map((o, j) => (j === i ? { ...o, done: { by: R.name, t: now(), res } } : o)) }, `marked as done: ${tk.oc[i].txt}${res ? " · " + res : ""}`))
    toast("Marked as done. HR sees the updated result.")
  }

  return (
    <Page>
      <PageHeader
        breadcrumb="Back office › Ticket inbox"
        title="Onboarding ticket inbox"
        description={`${R.name} · ${R.title}. Work tickets from onboarding processes: accept or decline, assign within the department, mark expected results as done. Deadlines and status are calculated by the system.`}
        actions={
          roleKey === "hr" && (
            <Field label="View inbox of" htmlFor="bo-role" className="w-[220px]">
              <NativeSelect id="bo-role" value={picked} onChange={(e) => setPicked(e.target.value)}>
                {Object.entries(BO_ROLES).map(([k, r]) => (
                  <option key={k} value={k}>
                    {r.dept} · {r.name}
                  </option>
                ))}
              </NativeSelect>
            </Field>
          )
        }
      />
      {(late.length > 0 || soon.length > 0) && (
        <AiSuggestion label="AI suggestion · handle first" meta="Deadlines are calculated by the system from the onboarding plan. AI only summarizes.">
          {late.length > 0 && `${late.length} overdue tickets: ${late.map((x) => `${x.step} (${x.proc.replace("Onboarding ", "")})`).join("; ")}. `}
          {soon.length > 0 && `${soon.length} tickets due soon: ${soon.map((x) => x.step).join("; ")}.`}
        </AiSuggestion>
      )}
      <div className="flex flex-wrap items-center gap-3">
        <TabBar
          label="Ticket inbox"
          value={box}
          onChange={(v) => {
            setBox(v)
            setSel(null)
          }}
          tabs={[{ value: "mine" as const, label: "Mine" }, ...(R.lead ? [{ value: "dept" as const, label: `Department ${R.dept}` }] : [])]}
        />
        <span className="flex-1" />
        <Segmented
          label="Filter by status"
          value={filt}
          onChange={(v) => {
            setFilt(v)
            setSel(null)
          }}
          options={(
            [
              ["need", "Needs response"],
              ["doing", "In progress"],
              ["done", "Done"],
            ] as const
          ).map(([k, l]) => ({ value: k, label: `${l} · ${L.filter((x) => bucket(x) === k).length}` }))}
        />
      </div>
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-[380px_minmax(0,1fr)]">
        <div className="flex flex-col gap-2" role="list" aria-label="Ticket list">
          {S.map((x) => {
            const s = ST[x.st]
            return (
              <button
                key={x.id}
                type="button"
                role="listitem"
                aria-current={x.id === t?.id}
                onClick={() => setSel(x.id)}
                className={cn("flex flex-col gap-1 rounded-xl border border-stroke2 bg-bg1 p-3 text-left hover:shadow-sh2", x.id === t?.id && "border-brand shadow-[inset_3px_0_0_var(--brand)]")}
              >
                <span className="hrm-caption">
                  {x.id} · {x.proc}
                </span>
                <span className="font-semibold">{x.step}</span>
                <span className="hrm-caption">
                  {x.when}
                  {x.assignee && box === "dept" && ` · ${x.assignee}`}
                </span>
                <span className="flex flex-wrap gap-1.5">
                  <StatusBadge tone={s[0]} icon={s[1]}>
                    {s[2]}
                    {x.st === "deptAssigned" && ` · ${x.assignee}`}
                  </StatusBadge>
                  <TBadge s={tStat(x)} />
                </span>
              </button>
            )
          })}
          {S.length === 0 && (
            <EmptyState icon={Inbox} title="No tickets">
              There are no tickets in this section.
            </EmptyState>
          )}
        </div>
        <section className="rounded-xl border border-stroke2 bg-bg1 p-4" aria-label="Ticket details">
          {!t ? (
            <EmptyState icon={Ticket} title="Select a ticket to view its details" />
          ) : (
            <TicketDetail
              t={t}
              R={R}
              asg={asg}
              setAsg={setAsg}
              onAccept={() => {
                patch(t.id, (x) => log({ ...x, st: "accepted", assignee: R.name }, "accepted the ticket"))
                go("doing", t.id)
                toast('Accepted. HR sees the step change to "Accepted by recipient".')
              }}
              onDecline={() => setModal({ kind: "decline", t })}
              onAssign={() => {
                patch(t.id, (x) => log({ ...x, st: "deptAssigned", assignee: asg }, `assigned ${asg}`))
                setBox(asg === R.name ? "mine" : "dept")
                go("doing", t.id)
                toast(`Assigned to ${asg}. HR sees "Assigned · ${asg}".`)
              }}
              onUpdate={() => setModal({ kind: "update", t })}
              onFinish={() => {
                patch(t.id, (x) => log({ ...x, st: "done" }, "completed the ticket"))
                go("done", t.id)
                toast(`Completed ${t.id}.`)
              }}
              onDoneOc={(i) => (t.oc[i].asset ? setModal({ kind: "asset", t, oc: i }) : doneOc(t, i))}
            />
          )}
        </section>
      </div>
      <TicketModal
        key={modal ? `${modal.kind}|${modal.t.id}|${modal.oc ?? ""}` : "none"}
        modal={modal}
        onClose={() => setModal(null)}
        onSubmit={(vals) => {
          if (!modal) return
          const tk = modal.t
          if (modal.kind === "decline") {
            patch(tk.id, (x) => log({ ...x, st: "declined", assignee: R.name, reason: vals[0] }, `declined: ${vals[0]}`))
            go("done", tk.id)
            toast("Declined. HR has been notified.", "info")
          } else if (modal.kind === "update") {
            patch(tk.id, (x) => log(x, `updated: ${vals[0]}`))
            toast("Update posted.", "info")
          } else {
            doneOc(tk, modal.oc!, tk.people.map((p, j) => `${p.name.split(" ").pop()} ${vals[j]}`).join(", "))
          }
          setModal(null)
        }}
      />
    </Page>
  )
}

function TicketDetail({
  t,
  R,
  asg,
  setAsg,
  onAccept,
  onDecline,
  onAssign,
  onUpdate,
  onFinish,
  onDoneOc,
}: {
  t: BoTicket
  R: (typeof BO_ROLES)[string]
  asg: string
  setAsg: (v: string) => void
  onAccept: () => void
  onDecline: () => void
  onAssign: () => void
  onUpdate: () => void
  onFinish: () => void
  onDoneOc: (i: number) => void
}) {
  const s = ST[t.st]
  const ts = tStat(t)
  const mine = t.assignee === R.name
  const working = t.st === "accepted" || t.st === "deptAssigned"
  const myOc = (who: string) => who === R.dept || who === R.name
  const myOpen = t.oc.filter((o) => myOc(o.who) && !o.done)
  const groups = t.people.reduce<Record<string, number>>((g, p) => ((g[p.val] = (g[p.val] ?? 0) + 1), g), {})
  return (
    <div className="flex flex-col gap-4">
      <div>
        <div className="hrm-caption">
          {t.id} · {t.proc}
        </div>
        <h2 className="hrm-subtitle1 my-1">{t.step}</h2>
        <div className="flex flex-wrap gap-1.5">
          <StatusBadge tone={s[0]} icon={s[1]}>
            {s[2]}
            {t.st === "deptAssigned" && ` · ${t.assignee}`}
          </StatusBadge>
          <TBadge s={ts} />
        </div>
      </div>
      {t.st === "declined" && <MessageBar intent="warning">You declined: {t.reason}. HR is assigning someone else.</MessageBar>}
      <KeyValue
        items={[
          ["Time", t.when],
          ["Location", t.place],
          ["Sent by", `${t.from} · ${t.created}`],
          [
            waiting(t) ? "Accept by" : "Complete by",
            <span key="d">
              {fmtDT(waiting(t) ? t.acceptDue : t.due)}
              {ts.k === "late" && <b className="text-err-fg"> · overdue</b>}
              {ts.k === "soon" && <b className="text-warn-fg"> · due soon</b>}
            </span>,
          ],
          ["New hire", `${t.people.length} people`],
        ]}
      />
      <div className="flex flex-wrap items-end gap-2">
        {t.st === "pending" && (
          <>
            <Button onClick={onAccept}>
              <Check />
              Accept
            </Button>
            <Button variant="outline" onClick={onDecline}>
              <X />
              Decline
            </Button>
          </>
        )}
        {t.st === "sent" && R.lead && (
          <>
            <Field label="Assign to" htmlFor="asg" className="w-[220px]">
              <NativeSelect id="asg" value={asg} onChange={(e) => setAsg(e.target.value)}>
                {R.members.map((m) => (
                  <option key={m}>{m}</option>
                ))}
              </NativeSelect>
            </Field>
            <Button onClick={onAssign}>
              <Users />
              Assign
            </Button>
          </>
        )}
        {working && (mine || R.lead) && (
          <>
            <Button variant="outline" onClick={onUpdate}>
              <RefreshCw />
              Update progress
            </Button>
            <Button onClick={onFinish} disabled={myOpen.length > 0} title={myOpen.length ? "Mark your results as done first" : undefined}>
              <Check />
              Complete ticket
            </Button>
          </>
        )}
      </div>
      {t.varLabel && (
        <AiSuggestion label="AI suggestion · summary of requests per person">
          {Object.entries(groups)
            .map(([v, n]) => `${n} people: ${v}`)
            .join("; ")}
          . Due {fmtDT(t.due)}.
        </AiSuggestion>
      )}
      <div className="flex flex-col gap-1">
        <SectionLabel>Description from HR</SectionLabel>
        <div className="rounded-lg bg-bg2 p-3 whitespace-pre-line">{t.desc}</div>
      </div>
      {t.varLabel && (
        <div className="flex flex-col gap-1">
          <SectionLabel>{t.varLabel}</SectionLabel>
          <div className="overflow-x-auto rounded-lg border border-stroke2">
            <table className="w-full text-left" aria-label={t.varLabel}>
              <thead>
                <tr className="border-b border-stroke2 text-[12px] text-fg3">
                  <th className="h-9 px-3 font-semibold">New hire</th>
                  <th className="h-9 px-3 font-semibold">Job title · department</th>
                  <th className="h-9 px-3 font-semibold">Request</th>
                </tr>
              </thead>
              <tbody>
                {t.people.map((p) => (
                  <tr key={p.name} className="border-b border-stroke2 last:border-0">
                    <td className="px-3 py-2">{p.name}</td>
                    <td className="px-3 py-2">
                      {p.title} · {p.dept}
                    </td>
                    <td className="px-3 py-2">{p.val}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
      <div className="flex flex-col gap-1">
        <div className="flex flex-wrap items-center gap-2">
          <SectionLabel>
            Expected results · {t.oc.filter((o) => o.done).length}/{t.oc.length}
          </SectionLabel>
          <span className="flex-1" />
          <span className="hrm-caption">The assigned party, HR or the new hire marks results as done; the system records who and when</span>
        </div>
        <ul className="divide-y divide-stroke2 rounded-lg border border-stroke2">
          {t.oc.map((o, i) => {
            const can = myOc(o.who) && !o.done && working && (mine || R.lead)
            const nh = o.who === NEW_HIRE_WHO
            return (
              <li key={o.txt} className="flex items-start gap-2 px-3 py-2">
                {o.done ? <Check className="mt-0.5 size-4 text-ok-fg" aria-hidden /> : <Circle className="mt-0.5 size-4 text-fg3" aria-hidden />}
                <div className="min-w-0 flex-1">
                  <div className={o.done ? "text-fg3 line-through" : ""}>{o.txt}</div>
                  <div className="hrm-caption">
                    {o.done ? (
                      `Done · ${o.done.by} · ${o.done.t}${o.done.res ? " · " + o.done.res : ""}`
                    ) : nh ? (
                      "New hires confirm in the portal themselves"
                    ) : ts.k === "late" ? (
                      <b className="text-err-fg">Not done · overdue</b>
                    ) : (
                      "Not done"
                    )}
                  </div>
                </div>
                <span className={cn("inline-flex items-center gap-1 rounded px-1.5 text-[12px]", nh ? "bg-brand-bg2 text-brand-fg" : "bg-bg3 text-fg2")}>
                  {nh ? <User className="size-3" /> : <Users className="size-3" />}
                  {o.who}
                </span>
                {can && (
                  <Button variant="outline" size="sm" onClick={() => onDoneOc(i)}>
                    <Check />
                    Done
                  </Button>
                )}
              </li>
            )
          })}
        </ul>
      </div>
      <div className="flex flex-col gap-1">
        <SectionLabel>History</SectionLabel>
        <ol className="flex flex-col gap-1">
          {t.log.map((l, i) => (
            <li key={i}>
              <b>{l[0]}</b> {l[1]} · <span className="hrm-caption">{l[2]}</span>
            </li>
          ))}
        </ol>
      </div>
    </div>
  )
}

function TicketModal({ modal, onClose, onSubmit }: { modal: Modal; onClose: () => void; onSubmit: (vals: string[]) => void }) {
  const [vals, setVals] = React.useState<string[]>(() =>
    !modal ? [] : modal.kind === "asset" ? modal.t.people.map(() => "") : [modal.kind === "update" && modal.t.id === "TK-3988" ? "Laptop received from the warehouse at 11:50; software is being installed. Expected handover at 08:30 on 18/11." : "", ""],
  )
  const [err, setErr] = React.useState<string[]>([])
  if (!modal) return null
  const t = modal.t
  const cfg = {
    decline: { title: "Decline ticket", desc: `${t.id} · ${t.step}. HR is notified immediately so someone else can be assigned.`, ok: "Decline", msg: "Enter the reason for declining." },
    update: { title: "Update progress", desc: `${t.id} · ${t.step}. The update is shown to HR and on the shared tracking screen.`, ok: "Post update", msg: "Enter the update." },
    asset: { title: "Record asset codes", desc: "A provisioning ticket can only be completed when all asset codes are entered; the result is written to each person’s asset ledger.", ok: "Save and mark as done", msg: "Enter the asset code." },
  }[modal.kind]
  const set = (i: number, v: string) => setVals((x) => x.map((y, j) => (j === i ? v : y)))
  const required = modal.kind === "asset" ? vals.map((_, i) => i) : [0]
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{cfg.title}</DialogTitle>
          <DialogDescription>{cfg.desc}</DialogDescription>
        </DialogHeader>
        {modal.kind === "asset" ? (
          t.people.map((p, j) => (
            <Field key={p.name} label={`${p.name} · asset code`} htmlFor={`as${j}`} required error={err[j]}>
              <Input id={`as${j}`} placeholder="TS-xxxx" value={vals[j] ?? ""} onChange={(e) => set(j, e.target.value)} aria-invalid={!!err[j]} />
            </Field>
          ))
        ) : (
          <>
            <Field label={modal.kind === "decline" ? "Reason" : "Content"} htmlFor="tm-0" required error={err[0]}>
              <Textarea id="tm-0" value={vals[0] ?? ""} placeholder={modal.kind === "decline" ? "For example: on leave on 18/11" : ""} onChange={(e) => set(0, e.target.value)} aria-invalid={!!err[0]} />
            </Field>
            {modal.kind === "decline" && (
              <Field label="Suggest a replacement (optional)" htmlFor="tm-1">
                <Input id="tm-1" value={vals[1] ?? ""} onChange={(e) => set(1, e.target.value)} />
              </Field>
            )}
          </>
        )}
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button
            variant={modal.kind === "decline" ? "destructive" : "default"}
            onClick={() => {
              const e = vals.map((v, i) => (required.includes(i) && !v.trim() ? cfg.msg : ""))
              setErr(e)
              if (e.every((x) => !x)) onSubmit(vals.map((v) => v.trim()))
            }}
          >
            {cfg.ok}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
