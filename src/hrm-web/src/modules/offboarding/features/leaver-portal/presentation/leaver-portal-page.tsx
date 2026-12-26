import * as React from "react"
import { AlertTriangle, Box, CalendarDays, Check, ChevronLeft, ChevronRight, Circle, Clock, FileText, Info, Pencil, Plus, RefreshCw, RotateCcw, Send, Shield, Sparkles, User, Users, type LucideIcon } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { AssistantChat, type AssistantReply } from "@/shared/components/assistant-chat"
import { AiSuggestion, Avatar, KeyValue, MessageBar, Page, PageHeader, Panel, ProgressBar, Segmented } from "@/shared/components/primitives"
import { StatusBadge, Tag, type BadgeTone } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { ACCOUNTS, ASSETS, CLEARANCE, HANDOVER_ITEMS, HANDOVER_SUGGEST, LAST_DAY, LEAVER_CONTACTS, PAPERS, PREP_ITEMS, RECEIVERS, type HoItem, type HoState } from "@/modules/offboarding/mocks/leaver.data"
import { normalize } from "@/shared/lib/dates"

type View = "home" | "handover" | "assets" | "clear" | "exit" | "lastday" | "papers" | "settle" | "contacts"
const HST: Record<HoState, [BadgeTone, LucideIcon, string]> = {
  draft: ["draft", Pencil, "Draft, not sent"],
  sent: ["pending", Clock, "Waiting for recipient"],
  accepted: ["approved", Check, "Accepted"],
  returned: ["returned", RotateCcw, "Returned"],
  ask: ["new", Info, "Recipient asked a question"],
}
const ICON: Record<string, LucideIcon> = { clock: Clock, dot: Circle, check: Check }

/**
 * P-OFB-06 Leaver portal (UC-OFB-03/05/06/07): tasks before the LWD, handover, assets and accounts, clearance,
 * exit interview (optional, BR-OFB-09), last-day schedule, documents, final settlement (figures calculated by C&B, BR-OFB-10, 13).
 */
export function LeaverPortalPage() {
  const toast = useToast()
  const [view, setView] = React.useState<View>("home")
  const [ho, setHo] = React.useState<HoItem[]>(HANDOVER_ITEMS)
  const [sugDone, setSugDone] = React.useState<Set<string>>(new Set())
  const [prep, setPrep] = React.useState(PREP_ITEMS)
  const [clr] = React.useState(CLEARANCE)
  const [refund, setRefund] = React.useState("")
  const [exitMode, setExitMode] = React.useState<"yes" | "other" | "no">("yes")
  const [exitDone, setExitDone] = React.useState("")
  const [ack, setAck] = React.useState("")
  const [email, setEmail] = React.useState("duc.levan@gmail.com")
  const [emailOk, setEmailOk] = React.useState(false)
  const [workCert, setWorkCert] = React.useState("")
  const [edit, setEdit] = React.useState<HoItem | null>(null)
  const [modal, setModal] = React.useState<"email" | "refund" | "dispute" | null>(null)
  const clock = React.useRef(10 * 60 + 5)
  const now = () => {
    clock.current += 1
    return `18/11/2026 ${String(Math.floor(clock.current / 60)).padStart(2, "0")}:${String(clock.current % 60).padStart(2, "0")}`
  }
  const go = (v: View) => {
    setView(v)
    window.scrollTo(0, 0)
  }
  const h = { n: ho.length, acc: ho.filter((x) => x.st === "accepted").length, dr: ho.filter((x) => x.st === "draft").length, rt: ho.filter((x) => x.st === "returned" || x.st === "ask").length }
  const debt = clr.find((c) => c.st === "debt")
  const todos: { t: string; done: boolean; when: string; go?: View; act?: "ack" | "email" }[] = [
    { t: "Confirm that you have read the last working day schedule", done: !!ack, when: "today", act: "ack" },
    { t: `Create and send the handover list (${h.n - h.dr}/${h.n} sent)`, done: h.dr === 0, when: "03/12", go: "handover" },
    { t: "Handle items that were returned or have a question", done: h.rt === 0, when: "11/12", go: "handover" },
    { t: "Respond to the exit interview invitation", done: !!exitDone, when: "04/12", go: "exit" },
    { t: "Repay the advance or submit its documents", done: !!refund || !debt, when: "10/12", go: "clear" },
    { t: "Update your personal email to receive documents after leaving", done: emailOk, when: "14/12", act: "email" },
    { t: `Prepare before returning the laptop (${prep.filter((p) => p.d).length}/${prep.length})`, done: prep.every((p) => p.d), when: "14/12", go: "assets" },
    { t: "Return devices at 10:00, badge and uniform at 11:00", done: false, when: "15/12", go: "lastday" },
    { t: "Sign the handover minutes and receive the decision at 15:00", done: false, when: "15/12", go: "papers" },
    { t: "Review the settlement statement and report any errors", done: false, when: "22/12", go: "settle" },
  ]
  const done = todos.filter((x) => x.done).length
  const first = todos.findIndex((x) => !x.done)
  const ret = ho.find((x) => x.st === "returned")
  const leftSug = HANDOVER_SUGGEST.filter((x) => !sugDone.has(x.name))
  const addSug = (name: string) => {
    const s = HANDOVER_SUGGEST.find((x) => x.name === name)!
    setHo((all) => [...all, { k: `h${all.length + 1}-${Date.now()}`, type: s.type, name: s.name, desc: s.desc, links: s.links, recv: "", st: "draft" }])
    setSugDone((x) => new Set(x).add(name))
    toast(`Added "${name}" to the list (draft).`, "info")
  }
  const act = (a: "ack" | "email") => {
    if (a === "ack") {
      setAck(now())
      toast("Recorded. Human Resources can see that you have read the last-day schedule.")
    } else setModal("email")
  }

  const respond = (q: string): AssistantReply => {
    const n = normalize(q)
    const link = (label: string, v: View) => ({ label, onClick: () => go(v) })
    if (["salary", "income", "severance", "how much money", "tax"].some((k) => n.includes(k)))
      return { text: "Salary and settlement figures are calculated by C&B from your records. I do not answer with figures on behalf of C&B. Payment is due 04/01/2027.", source: "BR-OFB-10, 13", actions: [link("Final settlement, annual leave", "settle"), { label: "Send a question to C&B · Hoàng Mỹ Linh", onClick: () => toast("Question sent to C&B.") }] }
    if (/handover|items|missing/.test(n))
      return {
        text: `Handover list: ${h.n} items, ${h.acc} accepted, ${h.dr} not sent${h.rt ? `, ${h.rt} returned` : ""}.${leftSug.length ? `\nI found ${leftSug.length} tasks you hold that are not in the list yet.` : ""}`,
        source: "Handover list · Jira, Teams, Outlook (data you can access)",
        actions: [...leftSug.map((s) => ({ label: `Add "${s.name}"`, onClick: () => addSug(s.name) })), link("Open work handover", "handover")],
      }
    if (/access|tuan anh|returned|q4 report/.test(n))
      return {
        text: 'Draft request to your manager:\n\nDear Trần Thị Bình,\nTo hand over "Internal Q4 report" (REP-77) to Nguyễn Tuấn Anh, I would like to ask you to approve read access to the revenue data warehouse for Tuấn Anh before 10/12/2026.\nThank you.\nĐức',
        source: "Returned item · 17/11/2026",
        actions: [{ label: "Send to manager · Trần Thị Bình", onClick: () => toast("Sent to Trần Thị Bình.") }],
      }
    if (/still have to do|to-?dos?\b|what should i do|next task/.test(n)) return { text: `You have ${todos.length - done} tasks left:\n${todos.filter((x) => !x.done).map((x) => `• ${x.t} · due ${x.when}`).join("\n")}`, source: "Your to-dos", actions: [link("Home", "home")] }
    if (/last day|lwd|what time|return (the |my )?(laptop|badge)|schedule/.test(n)) return { text: `Last working day: Tuesday 15/12/2026.\n${LAST_DAY.map(([t, w]) => `${t} ${w}`).join("\n")}`, source: "Offboarding plan", actions: [link("Last-day schedule", "lastday")] }
    if (/\bleave\b/.test(n)) return { text: "C&B estimates 4.5 unused leave days up to 15/12. The official figure is in the settlement statement.", source: "Settlement input · C&B", actions: [link("Final settlement, annual leave", "settle")] }
    if (/email|forward/.test(n)) return { text: "Your company email is locked at 17:30 on 15/12. The manager has requested forwarding to the manager’s mailbox for 30 days (BR-OFB-07, logged). You cannot keep the mailbox after your last day.", source: "Account lock ticket · IT", actions: [link("Assets, accounts", "assets")] }
    if (/farewell|goodbye/.test(n)) return { text: "Draft farewell message:\n\nHi everyone,\n15/12 is my last working day. I have handed my work over to Châu and Tuấn Anh. Thank you all for the years we worked together.\nĐức", source: "Draft · check it before sending" }
    return { text: "I do not have reliable information for this question in your offboarding case.", actions: [{ label: "Send a question to Human Resources · Mai Phương", onClick: () => toast("Question sent to Human Resources.") }] }
  }

  const back = (
    <button type="button" className="hrm-caption flex items-center gap-0.5 hover:underline" onClick={() => go("home")}>
      <ChevronLeft className="size-3.5" />
      Home
    </button>
  )
  const NAV: { go: View; icon: LucideIcon; t: string; d: string; s: React.ReactNode }[] = [
    { go: "handover", icon: Users, t: "Work handover", d: "List, recipients, confirmation of each item", s: h.rt ? <StatusBadge tone="returned" icon={RotateCcw}>{h.rt} items need action</StatusBadge> : h.dr ? <StatusBadge tone="draft" icon={Pencil}>{h.dr} items not sent</StatusBadge> : <StatusBadge tone="processing" icon={RefreshCw}>{h.acc}/{h.n} accepted</StatusBadge> },
    { go: "assets", icon: Box, t: "Assets, accounts", d: "Devices, badge, parking pass and accounts to return or lock", s: <StatusBadge tone="pending" icon={Clock}>Return on 15/12 · prepare {prep.filter((p) => p.d).length}/{prep.length}</StatusBadge> },
    { go: "clear", icon: Shield, t: "Debts, commitments", d: "Accounting, L&D, Administration and IT confirm", s: refund ? <StatusBadge tone="pending" icon={Clock}>Waiting for Accounting to confirm</StatusBadge> : debt ? <StatusBadge tone="returned" icon={AlertTriangle}>1 outstanding item</StatusBadge> : <StatusBadge tone="processing" icon={RefreshCw}>Being confirmed</StatusBadge> },
    { go: "exit", icon: Pencil, t: "Exit interview", d: "Optional · 11/12 14:00", s: exitDone ? <StatusBadge tone="done" icon={Check}>{exitMode === "no" ? "Declined" : "Responded"}</StatusBadge> : <StatusBadge tone="new" icon={Clock}>Waiting for your response</StatusBadge> },
    { go: "lastday", icon: CalendarDays, t: "Last-day schedule", d: "15/12: return laptop, return badge, sign documents, account lock", s: <StatusBadge tone="processing" icon={CalendarDays}>Tuesday 15/12</StatusBadge> },
    { go: "papers", icon: FileText, t: "Leaving documents", d: "Decision, minutes, social insurance book", s: <StatusBadge tone="pending" icon={Clock}>Sign on 15/12 at 15:00</StatusBadge> },
    { go: "settle", icon: Clock, t: "Final settlement, annual leave", d: "Settlement input, payment deadline", s: <StatusBadge tone="draft" icon={Circle}>After the last day</StatusBadge> },
    { go: "contacts", icon: User, t: "Contacts", d: "HR, manager, recipients, IT, Accounting, C&B", s: <span className="hrm-caption">{LEAVER_CONTACTS.length} people</span> },
  ]

  let body: React.ReactNode
  if (view === "home")
    body = (
      <>
        <PageHeader title="Hello Đức, 19 working days until your last day" description="Software Engineer · Software Development. Last working day Tuesday 15/12/2026." />
        <AiSuggestion
          label="AI suggestion · what to do next"
          applyLabel="Open handover"
          onApply={() => go("handover")}
        >
          {ret && `${ret.recv} returned the item "${ret.name}": ${ret.reason} `}
          {h.dr > 0 && `There are ${h.dr} handover items not sent. `}
          {`I found ${leftSug.length} tasks you hold in Jira, Teams and Outlook that are not in the list.`}
        </AiSuggestion>
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <Panel title="To-dos" actions={<span className="hrm-caption">Remaining: {todos.length - done} tasks</span>}>
            <div className="mb-3 flex items-center gap-3">
              <ProgressBar className="flex-1" value={Math.round((done / todos.length) * 100)} label={`${done} of ${todos.length} tasks done`} />
              <span className="hrm-caption">{done}/{todos.length} tasks done</span>
            </div>
            <ul className="divide-y divide-stroke2">
              {todos.map((x, i) => (
                <li key={x.t} className="flex items-center gap-3 py-2">
                  <span className={cn("flex size-5 items-center justify-center rounded-full border", x.done ? "border-ok-fg bg-ok-fg text-white" : "border-stroke1")}>{x.done && <Check className="size-3" />}</span>
                  <div className="min-w-0 flex-1">
                    <div className={x.done ? "text-fg3 line-through" : ""}>{x.t}</div>
                    <div className="hrm-caption">{x.done ? "Done" : `Due ${x.when}`}</div>
                  </div>
                  {!x.done &&
                    (x.act ? (
                      <Button variant={i === first ? "default" : "outline"} size="sm" onClick={() => act(x.act!)}>
                        {x.act === "ack" ? <Check /> : <Pencil />}
                        {x.act === "ack" ? "Confirm" : "Update"}
                      </Button>
                    ) : (
                      <Button variant="ghost" size="sm" onClick={() => go(x.go!)}>
                        Open
                        <ChevronRight />
                      </Button>
                    ))}
                </li>
              ))}
            </ul>
          </Panel>
          <div className="flex flex-col gap-4">
            <Panel title="Last day · 15/12/2026">
              <KeyValue items={LAST_DAY.map(([t, w, where]) => [<span key={t} className="tabular-nums">{t}</span>, `${w} · ${where.split(" · ")[0]}`])} />
              {ack && <MessageBar intent="success" className="mt-2">You confirmed reading it at {ack}.</MessageBar>}
            </Panel>
            <Panel title="People supporting you">
              <ul className="flex flex-col gap-2">
                {LEAVER_CONTACTS.slice(0, 3).map((c) => (
                  <li key={c.k} className="flex items-center gap-2">
                    <Avatar name={c.name} />
                    <span><b>{c.name}</b><span className="hrm-caption block">{c.role} · {c.phone}</span></span>
                  </li>
                ))}
              </ul>
            </Panel>
          </div>
        </div>
        <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
          {NAV.map((n) => (
            <button key={n.go} type="button" onClick={() => go(n.go)} className="flex items-center gap-3 rounded-xl border border-stroke2 bg-bg1 p-3 text-left hover:shadow-sh2">
              <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-brand-bg2 text-brand-fg"><n.icon className="size-5" aria-hidden /></span>
              <span className="min-w-0 flex-1">
                <span className="block font-semibold">{n.t}</span>
                <span className="hrm-caption block">{n.d}</span>
                <span className="mt-1 block">{n.s}</span>
              </span>
              <ChevronRight className="size-4 text-fg3" />
            </button>
          ))}
        </div>
      </>
    )
  else if (view === "handover")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Work handover" description="Create the list, choose a recipient for each item, then send it. Recipients confirm, ask back or return each item. Send by 03/12; all items must be accepted by 11/12." />
        <div className="flex items-center gap-3">
          <ProgressBar className="flex-1" value={(h.acc / h.n) * 100} label={`${h.acc} of ${h.n} items accepted`} />
          <span className="hrm-caption">{h.acc}/{h.n} accepted · {h.dr} draft · {h.rt} need action</span>
        </div>
        {leftSug.length > 0 && (
          <AiSuggestion label="AI suggestion · tasks you hold that are not in the list" meta="From Jira, Teams and Outlook data you can access. You decide whether to add them.">
            <ul className="flex flex-col gap-1.5">
              {leftSug.map((s) => (
                <li key={s.name} className="flex flex-wrap items-center gap-2">
                  <span className="flex-1"><b>{s.name}</b> · {s.desc} <span className="hrm-caption">({s.src})</span></span>
                  <Button variant="outline" size="sm" onClick={() => addSug(s.name)}><Plus />Add</Button>
                </li>
              ))}
            </ul>
          </AiSuggestion>
        )}
        <div className="flex flex-col gap-3">
          {ho.map((x) => {
            const st = HST[x.st]
            return (
              <article key={x.k} className="flex flex-col gap-2 rounded-xl border border-stroke2 bg-bg1 p-4">
                <div className="flex items-start gap-2">
                  <div className="flex-1">
                    <div className="hrm-caption">{x.type}</div>
                    <div className="hrm-subtitle2">{x.name}</div>
                  </div>
                  <StatusBadge tone={st[0]} icon={st[1]}>{st[2]}</StatusBadge>
                </div>
                {x.desc ? <div>{x.desc}</div> : <div className="hrm-caption">No description yet.</div>}
                <div className="flex flex-wrap items-center gap-1.5">
                  {x.links && <Tag icon={FileText}>{x.links}</Tag>}
                  <span className="hrm-caption">Recipient: {x.recv || "not selected"}</span>
                  {x.at && <span className="hrm-caption">· accepted at {x.at}</span>}
                </div>
                {x.st === "returned" && <MessageBar intent="warning">Reason for return: {x.reason}</MessageBar>}
                {x.st !== "accepted" && x.st !== "sent" && (
                  <div className="flex gap-2">
                    <Button variant="outline" onClick={() => setEdit(x)}><Pencil />{x.st === "draft" ? "Edit and send" : "Complete and resend"}</Button>
                  </div>
                )}
              </article>
            )
          })}
        </div>
      </>
    )
  else if (view === "assets")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Assets, accounts" description="Based on the asset ledger. Missing or damaged items are recorded and forwarded to Accounting; the system does not calculate compensation." />
        <Panel title="To return on 15/12" bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {ASSETS.map((a) => (
              <li key={a.n} className="flex flex-wrap items-center gap-3 px-4 py-2">
                <span className="flex-1"><b>{a.n}</b><span className="hrm-caption block">{a.code} · {a.where}</span></span>
                <span className="hrm-caption">Received by: {a.to}</span>
              </li>
            ))}
          </ul>
        </Panel>
        <Panel title="Accounts to be locked" bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {ACCOUNTS.map((a) => (
              <li key={a.n} className="px-4 py-2"><b>{a.n}</b><span className="hrm-caption block">{a.what}</span></li>
            ))}
          </ul>
        </Panel>
        <Panel title="Prepare before returning the laptop">
          <ul className="flex flex-col gap-2">
            {prep.map((p, i) => (
              <li key={p.t}>
                <label className="flex items-center gap-2">
                  <Checkbox checked={p.d} onChange={(e) => setPrep((x) => x.map((y, j) => (j === i ? { ...y, d: e.target.checked } : y)))} />
                  {p.t}
                </label>
              </li>
            ))}
          </ul>
        </Panel>
      </>
    )
  else if (view === "clear")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Debts, commitments (clearance)" description="Each department confirms there are no outstanding items, or records an item with evidence. You can view the item and its evidence (BR-OFB-08)." />
        <Panel bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {clr.map((c) => (
              <li key={c.dept} className="flex flex-wrap items-start gap-3 px-4 py-3">
                <div className="min-w-0 flex-1">
                  <b>{c.dept}</b> <span className="hrm-caption">· {c.who}</span>
                  <div>{c.txt}</div>
                  {c.basis && <div className="hrm-caption">Evidence: {c.basis}</div>}
                  {c.at && <div className="hrm-caption">Recorded at {c.at}</div>}
                </div>
                {c.st === "debt" ? (
                  refund ? <StatusBadge tone="pending" icon={Clock}>Documents submitted {refund}</StatusBadge> : (
                    <div className="flex items-center gap-2">
                      <StatusBadge tone="returned" icon={AlertTriangle}>Outstanding item</StatusBadge>
                      <Button size="sm" onClick={() => setModal("refund")}><Send />Repay the advance, submit documents</Button>
                    </div>
                  )
                ) : c.st === "ok" ? <StatusBadge tone="done" icon={Check}>Clear</StatusBadge> : <StatusBadge tone="draft" icon={Clock}>Waiting for confirmation</StatusBadge>}
              </li>
            ))}
          </ul>
        </Panel>
      </>
    )
  else if (view === "exit")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Exit interview" description="Optional. Declining does not affect your offboarding. Content is only aggregated anonymously (BR-OFB-09)." />
        <Panel>
          <form className="flex flex-col gap-3" onSubmit={(e) => { e.preventDefault(); setExitDone(now()); toast(exitMode === "no" ? "Your decision to decline the exit interview was recorded. Your offboarding is not affected." : exitMode === "other" ? "Your proposal for another time was sent to Mai Phương." : "Exit interview confirmed.") }}>
            <Segmented label="Respond to invitation" value={exitMode} onChange={setExitMode} options={[{ value: "yes", label: "Tham gia" }, { value: "other", label: "Propose another time" }, { value: "no", label: "Decline" }]} />
            {exitMode === "yes" && <p>14:00–14:45, Friday 11/12/2026 · Lan Room, floor 3, Building A.</p>}
            {exitMode === "other" && (
              <div className="grid grid-cols-2 gap-3">
                <Field label="Date" htmlFor="exD"><Input id="exD" type="date" defaultValue="2026-12-10" /></Field>
                <Field label="Time" htmlFor="exT"><Input id="exT" type="time" defaultValue="10:00" /></Field>
              </div>
            )}
            {exitMode === "no" && <p className="hrm-caption">You can still send the short survey below, or leave it empty.</p>}
            <Field label="Feedback for the company (optional)" htmlFor="exN"><Textarea id="exN" /></Field>
            {exitDone && <MessageBar intent="success">Sent at {exitDone}.</MessageBar>}
            <Button type="submit" className="self-end">Send feedback</Button>
          </form>
        </Panel>
      </>
    )
  else if (view === "lastday")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Last-day schedule" description="Tuesday 15/12/2026. If the LWD changes, the recovery schedule and account lock time change with it." />
        <Panel bodyClassName="p-0">
          <ol className="divide-y divide-stroke2">
            {LAST_DAY.map(([t, w, where]) => (
              <li key={t} className="grid grid-cols-[64px_1fr] gap-3 px-4 py-3">
                <span className="font-semibold tabular-nums">{t}</span>
                <span><b>{w}</b><span className="hrm-caption block">{where}</span></span>
              </li>
            ))}
          </ol>
        </Panel>
      </>
    )
  else if (view === "papers")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Leaving documents" description="Electronic copies are sent to your personal email once issued." />
        <Panel bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {PAPERS.map(([n, note, tone, icon, label]) => (
              <li key={n} className="flex flex-wrap items-center gap-3 px-4 py-2">
                <span className="flex-1"><b>{n}</b><span className="hrm-caption block">{note}</span></span>
                <StatusBadge tone={tone as BadgeTone} icon={ICON[icon] ?? Circle}>{label}</StatusBadge>
              </li>
            ))}
            <li className="flex flex-wrap items-center gap-3 px-4 py-2">
              <span className="flex-1"><b>Employment confirmation letter</b><span className="hrm-caption block">Issued on request</span></span>
              {workCert ? <StatusBadge tone="pending" icon={Clock}>Requested {workCert}</StatusBadge> : <Button variant="outline" size="sm" onClick={() => { setWorkCert(now().slice(0, 10)); toast("Request sent to C&B.", "info") }}>Request</Button>}
            </li>
          </ul>
        </Panel>
        <MessageBar intent="info">
          Email for documents: {email} · {emailOk ? "confirmed" : "not confirmed"}.{" "}
          <button type="button" className="text-sapphire-fg underline" onClick={() => setModal("email")}>Update</button>
        </MessageBar>
      </>
    )
  else if (view === "settle")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Final settlement, annual leave" description="Figures are calculated by C&B from your records; the assistant does not answer with figures on behalf of C&B. Payment due 04/01/2027 (LWD + 14 working days, BR-OFB-10)." />
        <Panel bodyClassName="p-0">
          <table className="w-full text-left">
            <tbody>
              {(
                [
                  ["Attendance up to the last working day", "Calculated after 15/12", "Attendance", "draft", Circle, "Not calculated"],
                  ["Unused annual leave", "4.5 days", "Calculated by C&B up to 15/12 under the leave policy", "processing", RefreshCw, "Estimate"],
                  ["Advance deduction", "3,000,000 VND", "Accounting · TU-1123", refund ? "pending" : "returned", refund ? Clock : AlertTriangle, refund ? "Waiting for Accounting to confirm the documents" : "Applies if the advance is not repaid"],
                  ["Payment due", "04/01/2027", "LWD + 14 working days", "draft", CalendarDays, "As required by law"],
                ] as [string, string, string, BadgeTone, LucideIcon, string][]
              ).map(([a, b, c, tone, ic, l]) => (
                <tr key={a} className="border-b border-stroke2 last:border-0">
                  <td className="px-4 py-2">{a}</td>
                  <td className="px-4 py-2 font-semibold tabular-nums">{b}</td>
                  <td className="hrm-caption px-4 py-2">{c}</td>
                  <td className="px-4 py-2"><StatusBadge tone={tone} icon={ic}>{l}</StatusBadge></td>
                </tr>
              ))}
            </tbody>
          </table>
        </Panel>
        <Button variant="outline" className="self-start" onClick={() => setModal("dispute")}>Report an error</Button>
      </>
    )
  else
    body = (
      <>
        <PageHeader breadcrumb={back} title="Contacts" description="Ask the right person for each topic." />
        <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
          {LEAVER_CONTACTS.map((c) => (
            <Panel key={c.k}>
              <div className="flex items-center gap-2"><Avatar name={c.name} /><span><b>{c.name}</b><span className="hrm-caption block">{c.role}</span></span></div>
              <div className="mt-2"><span className="hrm-caption">Ask about:</span> {c.when}</div>
              <KeyValue className="mt-2" items={[["Phone", c.phone], ["Email", c.mail]]} />
            </Panel>
          ))}
        </div>
      </>
    )

  return (
    <Page className="max-w-[1440px]">
      <div className="grid grid-cols-1 gap-6 xl:grid-cols-[minmax(0,1fr)_380px]">
        <div className="flex min-w-0 flex-col gap-6">{body}</div>
        <AssistantChat
          className="h-[640px] xl:sticky xl:top-4"
          title="Ask about leaving"
          subtitle="Answers come from your offboarding case"
          intro={`Hello Đức. 19 working days until 15/12. Next tasks: ${h.rt ? "handle 1 returned handover item, " : ""}send ${h.dr} draft items before 03/12 and submit the advance documents before 10/12. You can ask me questions or have me draft messages.`}
          suggestions={["Suggest handover items", "What do I still have to do?", "What time do I return the laptop on the last day?", "How much leave do I have left?", "Can I keep my email?", "Draft a farewell message to the team", "How much is my last salary?"]}
          respond={respond}
        />
      </div>
      <EditItemDialog
        key={`item-${edit?.k ?? "none"}`}
        item={edit}
        onClose={() => setEdit(null)}
        onSend={(x) => {
          setHo((all) => all.map((y) => (y.k === x.k ? { ...x, st: "sent", reason: undefined } : y)))
          setEdit(null)
          toast(`Sent "${x.name}" to ${x.recv}.`)
        }}
      />
      <SimpleDialog
        key={`modal-${modal ?? "none"}`}
        kind={modal}
        email={email}
        onClose={() => setModal(null)}
        onSubmit={(v) => {
          if (modal === "email") {
            setEmail(v)
            setEmailOk(true)
            toast("Personal email updated.")
          } else if (modal === "refund") {
            setRefund(now().slice(0, 10))
            toast("Documents sent to Accounting · Đỗ Thị Thanh.", "info")
          } else toast("Sent to C&B · Hoàng Mỹ Linh.", "info")
          setModal(null)
        }}
      />
    </Page>
  )
}

function EditItemDialog({ item, onClose, onSend }: { item: HoItem | null; onClose: () => void; onSend: (x: HoItem) => void }) {
  const [x, setX] = React.useState<HoItem | null>(item)
  const [err, setErr] = React.useState<Record<string, string>>({})
  if (!x) return null
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-lg">
        <DialogHeader>
          <DialogTitle>{x.name}</DialogTitle>
          <DialogDescription>Do not write passwords in the description; use the password vault and record the path.</DialogDescription>
        </DialogHeader>
        <Field label="Description, unfinished work" htmlFor="ei-d" required error={err.desc}>
          <Textarea id="ei-d" value={x.desc} onChange={(e) => setX({ ...x, desc: e.target.value })} aria-invalid={!!err.desc} />
        </Field>
        <Field label="Links, documents" htmlFor="ei-l"><Input id="ei-l" value={x.links} onChange={(e) => setX({ ...x, links: e.target.value })} /></Field>
        <Field label="Recipient" htmlFor="ei-r" required error={err.recv}>
          <NativeSelect id="ei-r" value={x.recv} onChange={(e) => setX({ ...x, recv: e.target.value })} aria-invalid={!!err.recv}>
            <option value="">Select recipient</option>
            {RECEIVERS.map((r) => <option key={r}>{r}</option>)}
          </NativeSelect>
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Cancel</Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!x.desc.trim()) e.desc = "Add a description so the recipient understands the work."
              if (!x.recv) e.recv = "Select a recipient."
              setErr(e)
              if (!Object.keys(e).length) onSend(x)
            }}
          >
            <Send />
            Send to recipient
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

function SimpleDialog({ kind, email, onClose, onSubmit }: { kind: "email" | "refund" | "dispute" | null; email: string; onClose: () => void; onSubmit: (v: string) => void }) {
  const [v, setV] = React.useState(kind === "email" ? email : kind === "refund" ? "Documents for the Da Nang business trip 03–05/10/2026, total 2,850,000 VND; repaid 150,000 VND by bank transfer." : "")
  const [err, setErr] = React.useState("")
  if (!kind) return null
  const cfg = {
    email: { t: "Personal email", d: "Receive documents and the settlement statement after leaving.", l: "Email", ok: "Save" },
    refund: { t: "Repay the advance, submit documents", d: "Accounting confirms the documents, then updates the outstanding item.", l: "Details, documents", ok: "Send to Accounting" },
    dispute: { t: "Report a settlement error", d: "C&B checks it and replies in the portal and by email.", l: "Item and reason", ok: "Send to C&B" },
  }[kind]
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{cfg.t}</DialogTitle>
          <DialogDescription>{cfg.d}</DialogDescription>
        </DialogHeader>
        <Field label={cfg.l} htmlFor="sd-v" required error={err}>
          {kind === "email" ? <Input id="sd-v" type="email" value={v} onChange={(e) => setV(e.target.value)} aria-invalid={!!err} /> : <Textarea id="sd-v" value={v} onChange={(e) => setV(e.target.value)} aria-invalid={!!err} />}
        </Field>
        {kind === "refund" && <div className="hrm-caption flex items-center gap-1"><Sparkles className="size-3" />Upload photos of the documents in the next step (skipped in the prototype).</div>}
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Cancel</Button>
          <Button
            onClick={() => {
              if (kind === "email" ? !/^\S+@\S+\.\S+$/.test(v.trim()) : !v.trim()) return setErr(kind === "email" ? "Enter a valid email." : "Enter the details.")
              onSubmit(v.trim())
            }}
          >
            {cfg.ok}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
