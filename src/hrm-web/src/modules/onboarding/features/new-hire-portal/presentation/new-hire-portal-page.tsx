import * as React from "react"
import {
  CalendarDays,
  Check,
  ChevronLeft,
  ChevronRight,
  Circle,
  Clock,
  Copy,
  FileText,
  Filter,
  Lock,
  Pencil,
  RefreshCw,
  RotateCcw,
  Shield,
  Sparkles,
  Upload,
  User,
  Users,
  X,
  type LucideIcon,
} from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle, DialogDescription } from "@/shared/components/ui/dialog"
import { Checkbox, Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { AssistantChat, type AssistantHandle, type AssistantReply } from "@/shared/components/assistant-chat"
import { Avatar, EmptyState, KeyValue, MessageBar, Page, PageHeader, Panel, ProgressBar } from "@/shared/components/primitives"
import { StatusBadge, type BadgeTone } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { PORTAL_CLOCK } from "@/config/demo-clock.config"
import { AGENDA, CONTACTS, DOCS, FIRST_WEEK, GOALS, JOURNEY, KEY_INFO, LUNCH, OCR, PERSONAL_INFO, POLICIES, SRC_KEY, SUGGESTIONS, type PersonalInfo, type PortalDoc, type PortalDocState } from "@/modules/onboarding/mocks/portal.data"
import { normalize, WEEKDAY_LONG } from "@/shared/lib/dates"

type View = "home" | "docs" | "info" | "policy" | "week" | "journey" | "contacts" | "contract" | "quiz"
const DST: Record<PortalDocState, [BadgeTone, LucideIcon, string]> = {
  chua: ["draft", Circle, "Not submitted"],
  nop: ["pending", Clock, "Under review"],
  doc: ["processing", RefreshCw, "Reading information"],
  xem: ["returned", Pencil, "Needs your check"],
  no: ["new", Clock, "Submit later"],
  ok: ["approved", Check, "Accepted"],
}
const p2 = (n: number) => String(n).padStart(2, "0")
const hm = (d: Date) => `${p2(d.getHours())}:${p2(d.getMinutes())}`
const NOW = PORTAL_CLOCK
const leftTxt = (d: Date) => {
  const m = Math.round((d.getTime() - NOW.getTime()) / 6e4)
  const h = Math.floor(m / 60)
  return h ? `${h} hours ${m % 60} minutes` : `${m} minutes`
}
const nextStep = () => AGENDA.find((a) => a.at > NOW)

/**
 * P-ONB-12…18 New hire portal (UC-ONB-04/05/06): next task (chosen by code from the HR schedule, AI only phrases it), to-dos,
 * document submission with OCR, policies, calendar, contacts, assistant answering from onboarding data (salary/social insurance go to C&B).
 */
export function NewHirePortalPage() {
  const toast = useToast()
  const [view, setView] = React.useState<View>("home")
  const [docs, setDocs] = React.useState<PortalDoc[]>(DOCS)
  const [pol, setPol] = React.useState(POLICIES.map((p) => ({ ...p, opened: false, ok: "" })))
  const [ack, setAck] = React.useState("")
  const [info, setInfo] = React.useState(PERSONAL_INFO)
  const [chatOpen, setChatOpen] = React.useState(false)
  const chat = React.useRef<AssistantHandle>(null)
  const chatBtn = React.useRef<HTMLButtonElement>(null)
  const openChat = (question?: string) => {
    setChatOpen(true)
    if (question) chat.current?.ask(question)
  }
  const closeChat = () => {
    setChatOpen(false)
    requestAnimationFrame(() => chatBtn.current?.focus())
  }
  const [openPol, setOpenPol] = React.useState<number | null>(null)
  const clock = React.useRef(20 * 60 + 40)
  const now = () => {
    clock.current += 1
    return `17/11/2026 ${p2(Math.floor(clock.current / 60))}:${p2(clock.current % 60)}`
  }
  const go = (v: View) => {
    setView(v)
    window.scrollTo(0, 0)
  }
  const polN = pol.filter((p) => p.ok).length
  const todos = [
    { t: "Consent to personal data processing", done: true, when: "11/11" },
    { t: "Submit digital copies of documents", done: true, when: "13/11", go: "docs" as View },
    { t: "Provide additional personal information", done: true, when: "13/11", go: "info" as View },
    { t: "Confirm that you have read the day-one information", done: !!ack, when: "today", act: "ack" },
    { t: "Bring the original citizen ID card and university degree for verification", done: false, when: "18/11", go: "week" as View },
    { t: "Sign the contract and confidentiality agreement", done: false, when: "18/11", go: "contract" as View },
    { t: `Read and confirm policies and regulations (${polN}/6)`, done: polN === 6, when: "23/11", go: "policy" as View },
    { t: "Take the orientation quiz", done: false, when: "25/11", go: "quiz" as View },
    { t: "Add the birth certificate", done: docs.find((d) => d.k === "ks")!.st !== "no", when: "18/12", go: "docs" as View },
  ]

  const contactLine = (k: string) => {
    const c = CONTACTS.find((x) => x.k === k)!
    return `${c.name} (${c.role}) · ${c.phone}`
  }
  const link = (label: string, v: View) => ({
    label,
    onClick: () => {
      go(v)
      // The chat covers the page on a phone, so close it to show the target view.
      if (window.innerWidth < 640) closeChat()
    },
  })
  const escAct = (k: "cb" | "hr") => ({ label: `Send a question to ${k === "cb" ? "C&B · Lê Thanh Mai" : "Human Resources · Mai Phương"}`, onClick: () => {
      toast(`Question sent to ${k === "cb" ? "C&B" : "Human Resources"}.`)
      return `Sent at ${now()}. You will receive the answer in Discussion and by email.`
    } })
  const respond = (q: string): AssistantReply => {
    const n = normalize(q)
    if (["salary", "income", "allowance", "bonus", "insurance", "tax"].some((k) => n.includes(k)))
      return { text: "Questions about salary, insurance and tax must be answered by C&B from your records. I do not answer them, to avoid mistakes.", actions: [link("Contacts (C&B)", "contacts"), escAct("cb")] }
    const ns = nextStep()
    const intents: { k: string[]; a: () => string; src: string; go: [string, View][]; esc?: "cb" }[] = [
      { k: ["what time", "arrive", "first day", "day one", "tomorrow", "location", "where do i go"], a: () => `Your first day is ${KEY_INFO.time}.\nArrive at ${KEY_INFO.place}. Welcomed by: ${KEY_INFO.meet}.\nThen the orientation session starts at 09:00 in Sen Room, floor 3.`, src: SRC_KEY, go: [["Day-one schedule and roadmap", "week"]] },
      { k: ["park", "where do i park", "parking", "motorbike", "car park"], a: () => `Parking: ${KEY_INFO.park}\nThe monthly pass is registered with the license plate you provided (${info.plate || "not provided"}).`, src: SRC_KEY, go: [["Personal information (license plate)", "info"]] },
      { k: ["bring", "what to bring", "documents", "original", "prepare"], a: () => `On 18/11, bring ${KEY_INFO.bring.toLowerCase()}. HR returns them right after verification; the company does not keep originals.\nYou chose to submit the birth certificate later, due 18/12/2026.`, src: `${SRC_KEY} · Document list`, go: [["Submit documents", "docs"]] },
      { k: ["laptop", "computer", "account", "email", "wifi", "password"], a: () => "You do not need to bring your own laptop. IT is preparing a laptop and a company email account, handed over at 11:00 on 18/11; you change the first-time password when you receive the laptop.\nNeed help: IT Helpdesk, extension 1900.", src: "Day-one schedule · Contacts", go: [["Contacts", "contacts"]] },
      { k: ["contact", "who do i ask", "phone number", "who do i call", "buddy", "manager"], a: () => `People you can contact:\n• Documents, day one: ${contactLine("hr")}\n• Work: ${contactLine("ql")}\n• Everyday matters: ${contactLine("bd")}\n• Laptop, accounts: IT Helpdesk · extension 1900`, src: "Contact list", go: [["View all contacts", "contacts"]] },
      { k: ["contract", "sign", "probation"], a: () => "You sign the 60-day probation contract (18/11/2026 – 16/01/2027) and the confidentiality agreement with Human Resources at 13:30 on 18/11. You read the full contract at the signing.", src: "Contract and documents to sign", go: [["Contract", "contract"]] },
      { k: ["still have to do", "to-do", "remaining tasks", "what should i do", "missing"], a: () => { const T = todos.filter((x) => !x.done); return `You have ${T.length} tasks left:\n${T.map((x) => `• ${x.t} · due ${x.when}`).join("\n")}` }, src: "Your to-dos", go: [["Home · to-dos", "home"]] },
      { k: ["policy", "policies", "regulation", "rules"], a: () => `You need to read and confirm 6 documents before 23/11/2026. Confirmed ${polN}/6.`, src: "Policies and regulations", go: [["Read policies and regulations", "policy"]] },
      { k: ["uniform", "dress", "wear", "shirt"], a: () => `Dress code on day one: ${KEY_INFO.dress.toLowerCase()}. Uniform size ${info.size} is handed out on 18/11 in the size you provided.`, src: SRC_KEY, go: [["Change uniform size", "info"]] },
      { k: ["quiz", "test"], a: () => "The quiz has 10 questions and opens at 11:30 on 18/11 after orientation. You need 80% to pass, can retake it up to 2 times, and must finish by 25/11/2026.", src: "Orientation quiz", go: [["Quiz", "quiz"]] },
      { k: ["lunch", "food", "canteen"], a: () => "On day one you have lunch with the team at 12:00 in the canteen, floor 2, Building A.", src: "Day-one schedule", go: [["Day-one schedule", "week"]] },
      { k: ["leave", "day off", "time off"], a: () => "General policy: 12 days of annual leave, requested through a ticket in the application and approved by the manager. C&B confirms your exact leave days during probation.", src: "Leave policy", go: [["Leave policy", "policy"]], esc: "cb" },
      {
        k: ["next", "next task", "who do i meet", "do first"],
        a: () => {
          if (!ns) return "You have finished the day-one schedule."
          const after = AGENDA[AGENDA.indexOf(ns) + 1]
          return `Next task: ${hm(ns.at)} ${WEEKDAY_LONG[ns.at.getDay()]} ${p2(ns.at.getDate())}/${p2(ns.at.getMonth() + 1)} (${leftTxt(ns.at)} left).\nWhere: ${ns.where}.\nMeet: ${ns.who}.\nWhat to do: ${ns.what}.\nBring: ${ns.bring}.${after ? `\nThen ${hm(after.at)}: ${after.what}.` : ""}`
        },
        src: "Onboarding schedule created by Human Resources",
        go: [["Day-one schedule", "week"]],
      },
    ]
    let best = 0
    let it: (typeof intents)[number] | null = null
    intents.forEach((x, i) => {
      const sc = x.k.filter((k) => n.includes(k)).reduce((a, k) => a + k.length, 0) - (i === 0 ? 3 : 0)
      if (sc > best) {
        best = sc
        it = x
      }
    })
    const hit = it as (typeof intents)[number] | null
    if (hit) return { text: hit.a(), source: hit.src, actions: [...hit.go.map(([l, v]) => link(l, v)), ...(hit.esc ? [escAct(hit.esc)] : [])] }
    return { text: "I do not have reliable information for this question in your onboarding data.", actions: [escAct("hr")] }
  }

  const back = (
    <button type="button" className="hrm-caption flex items-center gap-0.5 hover:underline" onClick={() => go("home")}>
      <ChevronLeft className="size-3.5" />
      Home
    </button>
  )
  const NAV: { go: View; icon: LucideIcon; t: string; d: string; locked?: boolean; s: React.ReactNode }[] = [
    { go: "docs", icon: FileText, t: "Submit documents", d: "Upload documents, check the information read by the system", s: docs.some((d) => d.st === "xem") ? <StatusBadge tone="returned" icon={Pencil}>Needs your check</StatusBadge> : <StatusBadge tone="processing" icon={RefreshCw}>{docs.filter((d) => d.st === "ok" || d.st === "nop").length}/{docs.length} submitted</StatusBadge> },
    { go: "info", icon: User, t: "Personal information", d: "Emergency contact, uniform size, license plate", s: <StatusBadge tone="done" icon={Check}>Provided</StatusBadge> },
    { go: "policy", icon: Shield, t: "Policies and regulations", d: "Read and confirm 6 documents", s: polN === 6 ? <StatusBadge tone="done" icon={Check}>All confirmed</StatusBadge> : <StatusBadge tone="pending" icon={Clock}>{polN}/6 · due 23/11</StatusBadge> },
    { go: "week", icon: CalendarDays, t: "Day-one schedule and roadmap", d: "Schedule for 18/11, first week, 30-60-90 goals", s: <StatusBadge tone="processing" icon={CalendarDays}>Day one 18/11</StatusBadge> },
    { go: "journey", icon: Filter, t: "Onboarding journey", d: "6 stages, see where you are", s: <StatusBadge tone="processing" icon={RefreshCw}>Stage 2/6</StatusBadge> },
    { go: "contacts", icon: Users, t: "Contacts", d: "HR, manager, buddy, IT, C&B, reception", s: <span className="hrm-caption">{CONTACTS.length} people</span> },
    { go: "contract", icon: Pencil, t: "Contract", d: "Documents to sign on 18/11", s: <StatusBadge tone="pending" icon={Clock}>Sign on 18/11</StatusBadge> },
    { go: "quiz", icon: Check, t: "Quiz", d: "After orientation", locked: true, s: <StatusBadge tone="new" icon={Lock}>Opens 18/11 11:30</StatusBadge> },
  ]
  const ns = nextStep()
  const after = ns ? AGENDA[AGENDA.indexOf(ns) + 1] : undefined
  const done = todos.filter((x) => x.done).length
  const todoTime = (x: (typeof todos)[number]) => {
    if (x.done) return "Done"
    if (x.when === "today") return <b className="text-warn-fg">Due today</b>
    const [d, m] = x.when.split("/").map(Number)
    return new Date(2026, m - 1, d, 23, 59) < NOW ? <b className="text-err-fg">Overdue · due {x.when}</b> : `Due ${x.when}`
  }

  let body: React.ReactNode
  if (view === "home")
    body = (
      <>
        <section className="flex flex-wrap items-center gap-4 rounded-xl border border-stroke2 bg-bg1 p-5" aria-labelledby="h-home">
          <div className="flex min-w-[260px] flex-1 flex-col gap-2">
            <h1 id="h-home" className="hrm-title2">
              Hello Trang, tomorrow is your first day
            </h1>
            <p className="text-fg2">Recruitment Specialist · Human Resources · Hanoi. Below are the things you need to do and all the information for day one.</p>
            <div className="flex items-center gap-3">
              <ProgressBar className="max-w-[360px] flex-1" value={Math.round((done / todos.length) * 100)} label={`${done} of ${todos.length} tasks done`} />
              <span className="hrm-caption tabular-nums">
                {done}/{todos.length} tasks done · {Math.round((done / todos.length) * 100)}%
              </span>
            </div>
          </div>
          <div className="flex flex-col items-center rounded-xl bg-bg2 px-6 py-3" aria-label="1 day until your first day">
            <b className="hrm-title2 tabular-nums">1</b>
            <span className="hrm-caption">more days · 18/11/2026</span>
          </div>
        </section>
        {ns && (
          <section className="grid grid-cols-1 gap-4 rounded-xl border border-brand-stroke2 bg-brand-bg2 p-4 md:grid-cols-[160px_minmax(0,1fr)_auto]" aria-labelledby="h-next">
            <div className="flex flex-col">
              <span className="hrm-caption">{ns.at.getDate() === NOW.getDate() ? "Today" : "Tomorrow"}</span>
              <b className="hrm-title2 tabular-nums">{hm(ns.at)}</b>
              <span className="hrm-caption">
                {WEEKDAY_LONG[ns.at.getDay()]} {p2(ns.at.getDate())}/{p2(ns.at.getMonth() + 1)} · in {leftTxt(ns.at)}
              </span>
            </div>
            <div className="min-w-0">
              <div className="flex items-center gap-1 text-[12px] font-semibold text-sapphire-fg">
                <Sparkles className="size-3.5" />
                Your next task
              </div>
              <h2 id="h-next" className="hrm-subtitle1 mb-1">
                {ns.what}
              </h2>
              <KeyValue items={[["Where", ns.where], ["Who to meet", ns.who], ["Bring", ns.bring], ["Until", ns.end]]} />
              {after && (
                <div className="hrm-caption mt-1">
                  Then: {hm(after.at)} · {after.what} · {after.where}
                </div>
              )}
              <div className="hrm-caption mt-1">Schedule created by Human Resources. You are reminded 1 hour before.</div>
            </div>
            <div className="flex flex-col gap-2">
              <Button onClick={() => go("week")}>
                <CalendarDays />
                Full day-one schedule
              </Button>
              <Button variant="outline" onClick={() => openChat("What is my next task?")}>
                <Sparkles className="text-sapphire-fg" />
                Ask the assistant
              </Button>
            </div>
          </section>
        )}
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <div className="flex min-w-0 flex-col gap-4">
          <Panel title="To-dos" actions={<span className="hrm-caption">Remaining: {todos.length - done} tasks</span>}>
            <ul className="divide-y divide-stroke2">
              {todos.map((x) => (
                <li key={x.t} className="flex items-center gap-3 py-2">
                  <span className={cn("flex size-5 items-center justify-center rounded-full border", x.done ? "border-ok-fg bg-ok-fg text-white" : "border-stroke1")}>{x.done && <Check className="size-3" />}</span>
                  <div className="min-w-0 flex-1">
                    <div className={x.done ? "text-fg3 line-through" : ""}>{x.t}</div>
                    <div className="hrm-caption">{todoTime(x)}</div>
                  </div>
                  {!x.done &&
                    (x.act === "ack" ? (
                      <Button
                        variant="outline"
                        onClick={() => {
                          setAck(now())
                          toast("Recorded. Human Resources will see that you have read the day-one information.")
                        }}
                      >
                        <Check />
                        Confirm
                      </Button>
                    ) : (
                      x.go && (
                        <Button variant="ghost" onClick={() => go(x.go!)}>
                          Open
                          <ChevronRight />
                        </Button>
                      )
                    ))}
                </li>
              ))}
            </ul>
          </Panel>
          <section aria-labelledby="h-nav" className="flex flex-col gap-2">
            <h2 id="h-nav" className="hrm-subtitle2">
              Go to
            </h2>
            <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
              {NAV.map((n) => (
                <button key={n.go} type="button" onClick={() => go(n.go)} className={cn("flex items-center gap-3 rounded-xl border border-stroke2 bg-bg1 p-3 text-left hover:shadow-sh2", n.locked && "opacity-70")}>
                  <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-brand-bg2 text-brand-fg">
                    <n.icon className="size-5" aria-hidden />
                  </span>
                  <span className="min-w-0 flex-1">
                    <span className="block font-semibold">{n.t}</span>
                    <span className="hrm-caption block">{n.d}</span>
                    <span className="mt-1 block">{n.s}</span>
                  </span>
                  <ChevronRight className="size-4 text-fg3" />
                </button>
              ))}
            </div>
          </section>
          </div>
          <div className="flex flex-col gap-4">
            <Panel title="Day-one information" className="border-l-4 border-l-brand">
              <KeyValue
                items={[
                  ["Arrive at", <b key="t">{KEY_INFO.time}</b>],
                  ["Location", KEY_INFO.place],
                  ["Welcomed by", KEY_INFO.meet],
                  ["Parking", KEY_INFO.park],
                  ["Bring", KEY_INFO.bring],
                  ["Dress code", KEY_INFO.dress],
                ]}
              />
              <div className="hrm-caption mt-2">Version 2 · updated by Human Resources 16/11/2026 15:10</div>
              {ack && <MessageBar intent="success" className="mt-2">You confirmed reading it at {ack}.</MessageBar>}
            </Panel>
            <Panel
              title="Contacts"
              actions={
                <button type="button" className="text-sapphire-fg hover:underline" onClick={() => go("contacts")}>
                  View all
                </button>
              }
            >
              <ul className="flex flex-col gap-2">
                {CONTACTS.slice(0, 3).map((c) => (
                  <li key={c.k} className="flex items-center gap-2">
                    <Avatar name={c.name} />
                    <div>
                      <b>{c.name}</b>
                      <div className="hrm-caption">
                        {c.role} · {c.phone}
                      </div>
                    </div>
                  </li>
                ))}
              </ul>
            </Panel>
          </div>
        </div>
      </>
    )
  else if (view === "docs") body = <DocsView docs={docs} setDocs={setDocs} now={now} back={back} />
  else if (view === "policy")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Read and confirm policies and regulations" description="Open and read each document, then confirm. Due 23/11/2026." />
        <div className="flex items-center gap-3">
          <ProgressBar className="flex-1" value={(polN / 6) * 100} label={`${polN} of 6 documents`} />
          <span className="hrm-caption">{polN}/6 documents confirmed</span>
        </div>
        <Panel bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {pol.map((p, i) => (
              <li key={p.name} className="flex items-center gap-3 px-4 py-2">
                <div className="flex-1">
                  <div className="font-semibold">{p.name}</div>
                  <div className="hrm-caption">{p.ok ? `Confirmed ${p.ok}` : p.opened ? "Opened, not confirmed" : "Not opened"}</div>
                </div>
                {p.ok ? (
                  <StatusBadge tone="done" icon={Check}>
                    Read and understood
                  </StatusBadge>
                ) : (
                  <Button
                    variant="outline"
                    onClick={() => {
                      setPol((x) => x.map((y, j) => (j === i ? { ...y, opened: true } : y)))
                      setOpenPol(i)
                    }}
                  >
                    <FileText />
                    Open document
                  </Button>
                )}
              </li>
            ))}
          </ul>
        </Panel>
      </>
    )
  else if (view === "week")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Day-one schedule and roadmap" description="Created by manager Lê Hồng Nhung on 16/11/2026." />
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <div className="flex min-w-0 flex-col gap-4">
            <Panel title="Day one · Wednesday 18/11/2026" bodyClassName="p-0">
              <ol className="divide-y divide-stroke2">
                {[...AGENDA, LUNCH]
                  .sort((x, y) => x.at.getTime() - y.at.getTime())
                  .map((a) => (
                    <li key={a.what} className={cn("grid grid-cols-[96px_minmax(0,1fr)] gap-3 px-4 py-3", a === ns && "bg-brand-bg2")}>
                      <time className="font-semibold tabular-nums">
                        {hm(a.at)}–{a.end}
                      </time>
                      <div>
                        <div className="font-semibold">
                          {a.what} {a === ns && <span className="hrm-caption">· next task</span>}
                        </div>
                        <div className="hrm-caption">
                          {a.where} · {a.who}
                          {a.bring !== "—" && ` · bring: ${a.bring}`}
                        </div>
                      </div>
                    </li>
                  ))}
              </ol>
            </Panel>
            <Panel title="First week" bodyClassName="p-0">
              <ol className="divide-y divide-stroke2">
                {FIRST_WEEK.map(([day, text]) => (
                  <li key={day} className="grid grid-cols-[96px_minmax(0,1fr)] gap-3 px-4 py-3">
                    <time className="font-semibold tabular-nums">{day}</time>
                    <span>{text}</span>
                  </li>
                ))}
              </ol>
            </Panel>
          </div>
          <div className="flex flex-col gap-4">
            <Panel title="30-60-90 day goals">
              <div className="flex flex-col gap-3">
                {GOALS.map(([k, v]) => (
                  <div key={k}>
                    <b>{k}</b>
                    <div className="hrm-caption">{v}</div>
                  </div>
                ))}
              </div>
            </Panel>
            <Panel>
              <div className="flex items-start gap-3">
                <Avatar name="Đỗ Thanh Hà" />
                <div>
                  <b>Đỗ Thanh Hà</b>
                  <div className="hrm-caption">Your buddy · Recruitment Specialist</div>
                  <p className="mt-1.5">Ask Hà about everyday matters: tools, ways of working, contacts.</p>
                </div>
              </div>
            </Panel>
          </div>
        </div>
      </>
    )
  else if (view === "journey")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Onboarding journey" description="6 stages from accepting the offer to completing integration." />
        <Panel>
          <ol className="flex flex-col gap-4">
            {JOURNEY.map(([name, date, desc, st]) => (
              <li key={name} className="flex gap-3">
                <span className={cn("mt-0.5 flex size-6 shrink-0 items-center justify-center rounded-full border", st === "done" ? "border-ok-fg bg-ok-fg text-white" : st === "cur" ? "border-brand bg-brand text-white" : "border-stroke1")}>
                  {st === "done" && <Check className="size-3.5" />}
                </span>
                <div>
                  <div className="font-semibold">
                    {name} {st === "cur" && <span className="hrm-caption">· you are here</span>}
                  </div>
                  <div className="hrm-caption">{date}</div>
                  <div>{desc}</div>
                </div>
              </li>
            ))}
          </ol>
        </Panel>
      </>
    )
  else if (view === "contacts")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Contacts" description="Choose the right person for what you want to ask." />
        <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
          {CONTACTS.map((c) => (
            <Panel key={c.k}>
              <div className="flex flex-col gap-2">
                <div className="flex items-center gap-2">
                  <Avatar name={c.name} />
                  <div>
                    <b>{c.name}</b>
                    <div className="hrm-caption">{c.role}</div>
                  </div>
                </div>
                <div>
                  <span className="hrm-caption">Ask about:</span> {c.when}
                </div>
                <KeyValue items={[["Phone", c.phone], ["Email", c.mail]]} />
                <Button
                  variant="outline"
                  className="self-start"
                  onClick={async () => {
                    try {
                      await navigator.clipboard.writeText(c.phone)
                      toast(`Copied ${c.phone}.`, "info")
                    } catch {
                      toast(`Could not copy. Number: ${c.phone}`, "info")
                    }
                  }}
                >
                  <Copy />
                  Copy number
                </Button>
              </div>
            </Panel>
          ))}
        </div>
      </>
    )
  else if (view === "info") body = <InfoView back={back} value={info} onCancel={() => go("home")} onSaved={(x) => { setInfo(x); toast("Information saved. Administration uses your shirt size and license plate to prepare for you."); go("home") }} />
  else if (view === "contract")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Contract and documents to sign" description="You sign in person with Human Resources at 13:30 on 18/11/2026." />
        <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <Panel title="Documents to sign" bodyClassName="p-0">
            <ul className="divide-y divide-stroke2">
              {(
                [
                  ["Probation contract", "60 days · 18/11/2026 – 16/01/2027 · Hanoi", false],
                  ["Confidentiality agreement", "Applies to candidate and HR data", false],
                  ["Confirmation of having read the labor regulations", "Read them in advance in the portal under Policies and regulations", true],
                ] as const
              ).map(([name, note, readFirst]) => (
                <li key={name} className="flex flex-wrap items-center gap-3 px-4 py-3">
                  <FileText className="size-4 text-fg3" aria-hidden />
                  <div className="min-w-0 flex-1">
                    <div className="font-semibold">{name}</div>
                    <div className="hrm-caption">{note}</div>
                  </div>
                  {readFirst ? (
                    <Button variant="outline" onClick={() => go("policy")}>
                      Read regulations
                    </Button>
                  ) : (
                    <StatusBadge tone="pending" icon={Clock}>
                      Sign on 18/11
                    </StatusBadge>
                  )}
                </li>
              ))}
            </ul>
          </Panel>
          <Panel title="Before signing">
            <div className="flex flex-col items-start gap-3">
              <p>You will read the full contract at the signing. Salary and allowances are stated in the paper contract and are not shown in the portal.</p>
              <p className="hrm-caption">Questions about salary, insurance and tax: contact C&B · Lê Thanh Mai.</p>
              <Button variant="outline" onClick={() => go("contacts")}>
                View contacts
              </Button>
            </div>
          </Panel>
        </div>
      </>
    )
  else
    body = (
      <>
        <PageHeader breadcrumb={back} title="Orientation quiz" />
        <Panel>
          <EmptyState icon={Lock} title="Opens after orientation">
            <p className="max-w-[52ch]">The quiz has 10 questions and opens at 11:30 on 18/11/2026 after orientation. You need 80% to pass and can retake it up to 2 times. Due 25/11/2026.</p>
            <Button disabled className="mt-3">
              Start quiz
            </Button>
          </EmptyState>
        </Panel>
      </>
    )

  return (
    <Page>
      <div className="flex min-w-0 flex-col gap-6 pb-16">{body}</div>
      {!chatOpen && (
        <Button ref={chatBtn} variant="outline" aria-haspopup="dialog" className="fixed right-6 bottom-6 z-40 h-11 rounded-full border-sapphire-stroke px-4 shadow-sh8" onClick={() => openChat()}>
          <Sparkles className="text-sapphire-fg" />
          Ask about onboarding
        </Button>
      )}
      {/* Kept mounted while closed so the conversation is not lost. */}
      <section
        role="dialog"
        aria-label="Ask about onboarding"
        hidden={!chatOpen}
        onKeyDown={(e) => e.key === "Escape" && closeChat()}
        className={cn(
          "fixed right-4 bottom-4 z-40 h-[min(620px,calc(100dvh-88px))] w-[min(400px,calc(100vw-2rem))] flex-col overflow-hidden rounded-xl border border-stroke2 bg-bg1 shadow-sh16",
          chatOpen && "flex",
        )}
      >
        <header className="flex items-start gap-2 border-b border-stroke2 py-3 pr-2 pl-4">
          <div className="min-w-0 flex-1">
            <div className="font-semibold">Ask about onboarding</div>
            <div className="hrm-caption">Answers come from your onboarding information. AI can be wrong; anything that needs a decision is forwarded to Human Resources.</div>
          </div>
          <Button variant="ghost" size="icon-lg" aria-label="Close chat window" onClick={closeChat}>
            <X />
          </Button>
        </header>
        <AssistantChat
          ref={chat}
          bare
          className="flex-1"
          title="Ask about onboarding"
          intro="Hello Trang. You can ask about day one, documents, parking, contacts or remaining tasks. I answer from your onboarding information and point you to the right screen."
          suggestions={SUGGESTIONS}
          respond={respond}
          placeholder="For example: where do I park tomorrow?"
        />
      </section>
      <Dialog open={openPol !== null} onOpenChange={(o) => !o && setOpenPol(null)}>
        {openPol !== null && <PolicyDialogBody p={pol[openPol]} onClose={() => setOpenPol(null)} onOk={() => { const at = now(); setPol((x) => x.map((y, j) => (j === openPol ? { ...y, ok: at } : y))); toast(`Confirmed "${pol[openPol].name}".`); setOpenPol(null) }} />}
      </Dialog>
    </Page>
  )
}

function PolicyDialogBody({ p, onClose, onOk }: { p: { name: string; body: string[] }; onClose: () => void; onOk: () => void }) {
  const [read, setRead] = React.useState(false)
  return (
    <DialogContent className="sm:max-w-lg">
      <DialogHeader>
        <DialogTitle>{p.name}</DialogTitle>
        <DialogDescription>Summary for the prototype · the full text is provided by Human Resources</DialogDescription>
      </DialogHeader>
      <ul className="flex list-disc flex-col gap-1.5 pl-5">
        {p.body.map((l) => (
          <li key={l}>{l}</li>
        ))}
      </ul>
      <label className="flex items-center gap-2">
        <Checkbox checked={read} onChange={(e) => setRead(e.target.checked)} />
        I have read and understood this document
      </label>
      <DialogFooter>
        <Button variant="ghost" onClick={onClose}>
          Close
        </Button>
        <Button disabled={!read} onClick={onOk}>
          Confirm
        </Button>
      </DialogFooter>
    </DialogContent>
  )
}

function DocsView({ docs, setDocs, now, back }: { docs: PortalDoc[]; setDocs: React.Dispatch<React.SetStateAction<PortalDoc[]>>; now: () => string; back: React.ReactNode }) {
  const toast = useToast()
  const [vals, setVals] = React.useState<Record<string, string>>({})
  const [bad, setBad] = React.useState<string | null>(null)
  const patch = (k: string, p: Partial<PortalDoc>) => setDocs((x) => x.map((d) => (d.k === k ? { ...d, ...p } : d)))
  return (
    <>
      <PageHeader breadcrumb={back} title="Submit documents" description="Take a clear photo with all 4 corners and no glare. The system reads the information for you to check, so you do not have to type it. Human Resources confirms it afterwards." />
      <MessageBar intent="info">
        You consented to personal data processing at 20:14 on 11/11/2026. Only you, Human Resources and C&B (when needed) can view document photos. The company does not keep your original documents.
      </MessageBar>
      <Panel bodyClassName="p-0">
        <ul className="divide-y divide-stroke2">
          {docs.map((d) => {
            const s = DST[d.st]
            return (
              <li key={d.k} className="flex flex-col gap-2 px-4 py-3">
                <div className="flex flex-wrap items-center gap-3">
                  <div className="min-w-0 flex-1">
                    <div className="font-semibold">{d.name}</div>
                    <div className="hrm-caption">{d.note}</div>
                  </div>
                  <StatusBadge tone={s[0]} icon={s[1]}>
                    {s[2]}
                  </StatusBadge>
                  {d.st !== "ok" && (
                    <label className="inline-flex h-[36px] cursor-pointer items-center gap-1.5 rounded border border-stroke1 bg-bg1 px-3 font-semibold hover:bg-bg3 focus-within:ring-2 focus-within:ring-ring">
                      {d.st === "no" || d.st === "chua" ? <Upload className="size-4" /> : <RotateCcw className="size-4" />}
                      {d.st === "no" || d.st === "chua" ? "Upload" : "Upload again"}
                      <input
                        type="file"
                        accept="image/*,.pdf"
                        className="sr-only"
                        onChange={(e) => {
                          const f = e.target.files?.[0]
                          if (!f) return
                          patch(d.k, { st: "doc", note: `File ${f.name} · reading information` })
                          window.setTimeout(() => {
                            if (OCR[d.k]) {
                              setVals(Object.fromEntries(OCR[d.k].map((o, i) => [`${d.k}-${i}`, o[1]])))
                              patch(d.k, { st: "xem", note: "Check the information read by the system, then send it" })
                            } else patch(d.k, { st: "nop", note: `Submitted ${now().slice(0, 10)} · under review` })
                          }, 1200)
                        }}
                      />
                    </label>
                  )}
                </div>
                {d.st === "xem" && (
                  <div className="flex flex-col gap-2 rounded-lg border border-sapphire-stroke bg-sapphire-tint p-3">
                    <div className="flex items-center gap-1 text-[12px] font-semibold text-sapphire-fg">
                      <Sparkles className="size-3.5" />
                      Information read by the system · check and correct it if needed
                    </div>
                    {OCR[d.k].map((o, i) => {
                      const id = `${d.k}-${i}`
                      const low = o[2] < 85
                      return (
                        <Field key={id} label={o[0]} htmlFor={`o-${id}`} hint={low && o[3] && !vals[id] ? `Possibly "${o[3]}"` : undefined} error={bad === id ? "Fill in this field before sending." : undefined}>
                          <div className="flex gap-2">
                            <Input id={`o-${id}`} value={vals[id] ?? ""} placeholder={low ? "Not read clearly, please fill it in" : ""} aria-invalid={bad === id} onChange={(e) => setVals((v) => ({ ...v, [id]: e.target.value }))} />
                            {low && o[3] && !vals[id] && (
                              <Button variant="outline" onClick={() => setVals((v) => ({ ...v, [id]: o[3]! }))}>
                                Use
                              </Button>
                            )}
                          </div>
                        </Field>
                      )
                    })}
                    <Button
                      className="self-end"
                      onClick={() => {
                        const empty = OCR[d.k].map((_, i) => `${d.k}-${i}`).find((id) => !vals[id]?.trim())
                        if (empty) {
                          setBad(empty)
                          document.getElementById(`o-${empty}`)?.focus()
                          return toast("Fill in the empty fields before sending.", "info")
                        }
                        setBad(null)
                        patch(d.k, { st: "nop", note: `Submitted ${now()} · Human Resources is reviewing it` })
                        toast(`Sent ${d.name.toLowerCase()} to Human Resources.`)
                      }}
                    >
                      <Check />
                      Send to Human Resources
                    </Button>
                  </div>
                )}
              </li>
            )
          })}
        </ul>
      </Panel>
    </>
  )
}

function InfoView({ back, value, onCancel, onSaved }: { back: React.ReactNode; value: PersonalInfo; onCancel: () => void; onSaved: (x: PersonalInfo) => void }) {
  const [f, setF] = React.useState(value)
  const [err, setErr] = React.useState<Partial<PersonalInfo>>({})
  const set = (k: keyof PersonalInfo) => (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => setF((x) => ({ ...x, [k]: e.target.value }))
  const text = (k: keyof PersonalInfo, props?: React.ComponentProps<"input">) => <Input id={k} value={f[k]} onChange={set(k)} aria-invalid={!!err[k]} {...props} />
  const select = (k: keyof PersonalInfo, options: string[]) => (
    <NativeSelect id={k} value={f[k]} onChange={set(k)}>
      {options.map((o) => (
        <option key={o}>{o}</option>
      ))}
    </NativeSelect>
  )
  return (
    <>
      <PageHeader breadcrumb={back} title="Additional personal information" description="Used for your badge, uniform, parking registration and emergency contact." />
      <Panel>
        <form
          className="flex flex-col gap-4"
          noValidate
          onSubmit={(e) => {
            e.preventDefault()
            const x: Partial<PersonalInfo> = {}
            if (!f.eName.trim()) x.eName = "Enter the full name of the emergency contact."
            if (!/^0\d{9}$/.test(f.ePhone.replace(/\s/g, ""))) x.ePhone = "Enter a 10-digit phone number starting with 0."
            if (!f.addr.trim()) x.addr = "Enter your current address."
            setErr(x)
            if (Object.keys(x).length) document.getElementById(Object.keys(x)[0])?.focus()
            else onSaved(f)
          }}
        >
          <h2 className="hrm-subtitle2">Emergency contact</h2>
          <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
            <Field label="Full name" htmlFor="eName" required error={err.eName}>
              {text("eName")}
            </Field>
            <Field label="Relationship" htmlFor="eRel" required>
              {select("eRel", ["Father", "Mother", "Spouse", "Sibling", "Other"])}
            </Field>
            <Field label="Phone number" htmlFor="ePhone" required error={err.ePhone}>
              {text("ePhone", { inputMode: "tel" })}
            </Field>
          </div>
          <h2 className="hrm-subtitle2">Transport and uniform</h2>
          <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
            <Field label="Vehicle" htmlFor="vehicle">
              {select("vehicle", ["Motorbike", "Car", "Bicycle", "Public transport"])}
            </Field>
            <Field label="License plate" htmlFor="plate" hint="Used to register the monthly pass. Leave empty if you do not need parking.">
              {text("plate")}
            </Field>
            <Field label="Uniform shirt size" htmlFor="size" required>
              {select("size", ["S", "M", "L", "XL"])}
            </Field>
          </div>
          <h2 className="hrm-subtitle2">Current address</h2>
          <Field label="Where you live now" htmlFor="addr" required error={err.addr}>
            {text("addr")}
          </Field>
          <div className="flex justify-end gap-2">
            <Button variant="ghost" onClick={onCancel}>
              Cancel
            </Button>
            <Button type="submit">
              <Check />
              Save information
            </Button>
          </div>
        </form>
      </Panel>
    </>
  )
}
