import * as React from "react"
import { Check, Clock, FileText, Info, Lock, Plus, RotateCcw, Sparkles, type LucideIcon } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { AssistantChat, type AssistantReply } from "@/shared/components/assistant-chat"
import { AiSuggestion, Avatar, EmptyState, MessageBar, Page, PageHeader, Panel, ProgressBar, Segmented } from "@/shared/components/primitives"
import { StatusBadge, Tag, type BadgeTone } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { normalize } from "@/shared/lib/dates"

type ItemState = "sent" | "ask" | "accepted" | "returned"
type Msg = { who: string; t: string; txt: string }
type Item = { k: string; type: string; name: string; desc: string; links: string[]; right: string | null; sess?: string; st: ItemState; at?: string; reason?: string; th: Msg[] }

const ST: Record<ItemState, [BadgeTone, LucideIcon, string]> = {
  sent: ["pending", Clock, "Waiting for your confirmation"],
  ask: ["new", Info, "Question sent"],
  accepted: ["approved", Check, "Accepted"],
  returned: ["returned", RotateCcw, "Returned by you"],
}
const ITEMS: Item[] = [
  { k: "h1", type: "Project", name: "Payment gateway v2 (payment-api)", desc: "Sprint 14, release 20/12 (after Đức’s last day). 3 open tickets: PAY-412, PAY-418, PAY-421. The API for PAY-421 (partial refund) is done; integration testing with VNPay remains.", links: ["Jira PAY", 'Confluence "Payment v2 – architecture"'], right: null, sess: "s1", st: "sent", th: [] },
  { k: "h2", type: "Project", name: "Customer data synchronization (CRM sync)", desc: "In maintenance. The job runs at 02:00 daily; common errors and fixes are in the runbook.", links: ["Runbook CRM-sync"], right: null, sess: "s2", st: "accepted", at: "17/11/2026 16:20", th: [] },
  { k: "h4", type: "Repository", name: "Repository payment-api", desc: "Maintainer access is transferred to you. Đức keeps access until 17:30 on 15/12.", links: ["gitlab/payment/payment-api"], right: "r1", st: "sent", th: [] },
  { k: "h5", type: "Repository", name: "Repository crm-sync", desc: "Repository of the CRM sync job. Main branch: main; deployed through the CI pipeline on merge. CRM connection settings are in Vault team-dev/crm.", links: ["gitlab/data/crm-sync"], right: "r2", st: "ask", th: [{ who: "Lê Minh Châu", t: "17/11/2026 17:05", txt: "Hi Đức, does the crm-sync CI pipeline use its own runner or the team’s shared runner?" }] },
  { k: "h6", type: "Shared account", name: "CI service account (ci-bot)", desc: "Handed over through the password vault. After 15/12, change the password and update the pipelines that use it.", links: ["Vault team-dev/ci-bot"], right: "r3", st: "sent", th: [] },
  { k: "h7", type: "Contact point", name: "Contact point with the partner VNPay", desc: "Mr. Hoàng (VNPay). Meets every two weeks, Thursday afternoon.", links: ["Outlook · VNPay sync"], right: null, st: "sent", th: [] },
]
const OTHERS = [
  { n: "Internal Q4 report", to: "Nguyễn Tuấn Anh" },
  { n: "OneDrive working folder", to: "Trần Thị Bình" },
]
const RIGHTS: Record<string, { n: string; when: string; st: string }> = {
  r1: { n: "GitLab · maintainer payment-api", when: "15/12/2026 17:30", st: "Waiting for the last day" },
  r2: { n: "GitLab · maintainer crm-sync", when: "15/12/2026 17:30", st: "Waiting for the last day" },
  r3: { n: "Vault · team-dev/ci-bot", when: "14/12/2026", st: "IT is working on it" },
}
const SESS0 = [
  { k: "s1", t: "24/11 14:00", n: "Walkthrough of Payment v2 and PAY-421", where: "Teams · 60 minutes", st: "Scheduled" },
  { k: "s2", t: "17/11 15:00", n: "Runbook CRM sync", where: "Mai Room, floor 5 · 45 minutes", st: "Completed" },
]
const CT = [
  ["Lê Văn Đức", "Handover giver · until 15/12", "0912 004 118"],
  ["Trần Thị Bình", "Direct manager", "0903 118 552"],
  ["Vũ Thị Hằng", "IT · access transfer", "Extension 1900"],
]
const AIQ: Record<string, string[]> = {
  h1: ["Which integration tests remain for PAY-421, and who grants the VNPay sandbox environment?", "Who must approve the 20/12 release, and where is the release checklist?", "What are the risks if PAY-412 and PAY-418 are late?"],
  h4: ["Which branches are protected, and who can merge?", "Where are the secret environment variables stored?"],
  h5: ["Is the CI runner shared or dedicated?", "Which channel receives job failure alerts?"],
  h6: ["Which pipelines use ci-bot?", "What needs updating after the password change?"],
  h7: ["Does Mr. Hoàng know about the change of contact point?", "Where are the VNPay contract and the latest appendix?"],
  h2: ["Are there any open alerts?"],
}
const SUMMARY: Record<string, string> = {
  h1: "Active project with 3 open tickets; the 20/12 release is after Đức’s last day. Main risk: PAY-421 has not been integration tested.",
  h4: "Main repository of Payment v2. Maintainer access is only available after 17:30 on 15/12; until then, Đức has to merge for you.",
  h5: "Repository of the CRM sync job, deployed automatically on merge. The question about the CI runner is waiting for an answer.",
  h6: "Service account used by pipelines. After 15/12, change the password and update every place that uses it.",
  h7: "Partner contact point with regular meetings. Meetings organized by Đức lose their organizer when the account is locked.",
  h2: "Accepted. The job is stable and the runbook is complete.",
}
type Filter = "all" | "wait" | "ask" | "acc"
type Modal = { kind: "acc" | "ask" | "ret"; k: string } | { kind: "sess" } | null

/** P-OFB-07 Receive handover (UC-OFB-04): confirm, ask back or return each item; transfer sessions; access to be transferred (BR-OFB-04). */
export function HandoverPage() {
  const toast = useToast()
  const [items, setItems] = React.useState(ITEMS)
  const [sess, setSess] = React.useState(SESS0)
  const [filt, setFilt] = React.useState<Filter>("all")
  const [aiOpen, setAiOpen] = React.useState<Set<string>>(new Set())
  const [finished, setFinished] = React.useState("")
  const [modal, setModal] = React.useState<Modal>(null)
  const clock = React.useRef(10 * 60 + 5)
  const now = () => {
    clock.current += 1
    return `18/11/2026 ${String(Math.floor(clock.current / 60)).padStart(2, "0")}:${String(clock.current % 60).padStart(2, "0")}`
  }
  const patch = (k: string, p: Partial<Item> | ((x: Item) => Partial<Item>)) => setItems((all) => all.map((x) => (x.k === k ? { ...x, ...(typeof p === "function" ? p(x) : p) } : x)))
  const sendQ = (k: string, q: string) => {
    patch(k, (x) => ({ st: "ask", th: [...x.th, { who: "Lê Minh Châu", t: now(), txt: q }] }))
    toast("Question sent to Đức.", "info")
  }
  const s = { n: items.length, a: items.filter((x) => x.st === "accepted").length, q: items.filter((x) => x.st === "ask").length, r: items.filter((x) => x.st === "returned").length }
  const L = items.filter((x) => filt === "all" || (filt === "wait" && x.st === "sent") || (filt === "ask" && x.st === "ask") || (filt === "acc" && x.st === "accepted"))

  const respond = (q: string): AssistantReply => {
    const n = normalize(q)
    const askActs = (pairs: [string, string][]) => pairs.filter(([k, qq]) => !items.find((x) => x.k === k)!.th.some((t) => t.txt === qq)).map(([k, qq]) => ({ label: `Ask Đức: ${qq}`, onClick: () => sendQ(k, qq) }))
    const intents: { k: string[]; a: () => AssistantReply }[] = [
      { k: ["summar", "overview", "status"], a: () => ({ text: `Đức is handing over to you ${s.n} items: ${s.a} accepted, ${s.n - s.a - s.q - s.r} waiting for your confirmation, ${s.q} with a question sent.\n${items.map((x) => `• ${x.name}: ${ST[x.st][2].toLowerCase()}`).join("\n")}`, source: "Handover list OFB-2612-001" }) },
      {
        k: ["risk", "missing", "before duc leaves", "what should i do"],
        a: () => ({
          text: 'Risks before Đức leaves on 15/12:\n• PAY-421 and the 20/12 release fall after the last day; VNPay integration has not been tested.\n• GitLab maintainer access is only available after 17:30 on 15/12; until then, Đức has to merge.\n• The ci-bot password must be changed after 15/12; it is unclear which pipelines use it.\n• The meeting "VNPay sync" organized by Đức loses its organizer when the account is locked.',
          source: "Item descriptions, access transfer schedule",
          actions: askActs([["h1", AIQ.h1[0]], ["h6", AIQ.h6[0]], ["h7", AIQ.h7[0]]]),
        }),
      },
      { k: ["question", "ask duc", "what to ask"], a: () => ({ text: "Questions to ask Đức before 15/12, for items not accepted yet:", source: "Suggested from item descriptions", actions: askActs(items.filter((x) => x.st !== "accepted").flatMap((x) => (AIQ[x.k] ?? []).slice(0, 1).map((qq): [string, string] => [x.k, qq]))) }) },
      {
        k: ["plan", "30-day", "30 day", "takeover"],
        a: () => ({
          text: 'Draft 30-day takeover plan (edit it, then send it to your manager):\n\nWeek 1 (until 24/11): read the Payment v2 documents, attend the 24/11 walkthrough; settle the questions about PAY-421.\nWeeks 2–3 (until 11/12): integration test PAY-421 with Đức; learn the crm-sync CI runner; list where ci-bot is used.\nWeek 4 (14–15/12): test GitLab and Vault access with IT right after the transfer; change the organizer of the meeting "VNPay sync".\nAfter 15/12: change the ci-bot password; lead the 20/12 release; report to your manager for the first week.',
          source: "Handover list, access transfer schedule, transfer sessions",
          actions: [{ label: "Send to manager · Trần Thị Bình", onClick: () => toast("Plan sent to Trần Thị Bình.") }],
        }),
      },
      { k: ["schedule", "session", "walkthrough", "meeting"], a: () => ({ text: `Transfer sessions:\n${sess.map((x) => `• ${x.t} · ${x.n} · ${x.st}`).join("\n")}\nSchedule more sessions in the panel on the right; the system checks Đức’s calendar.`, source: "Transfer schedule" }) },
      { k: ["access", "permission", "gitlab", "vault", "maintainer", "ci-bot", "ci bot"], a: () => ({ text: `Access to be transferred to you:\n${Object.values(RIGHTS).map((r) => `• ${r.n} · ${r.when} · ${r.st}`).join("\n")}\nIT does this through the recovery ticket linked to Đức’s last day.`, source: "Access recovery ticket · IT" }) },
      { k: ["payment", "pay-421", "pay 421", "vnpay", "refund"], a: () => ({ text: "Payment gateway v2: sprint 14, release 20/12. PAY-412, PAY-418 and PAY-421 remain. The API for PAY-421 (partial refund) is done; integration testing with VNPay remains; the sandbox configuration is in Vault team-dev/vnpay.", source: 'Item "Payment gateway v2" · Jira PAY' }) },
      { k: ["crm", "runner"], a: () => ({ text: "crm-sync: the sync job runs at 02:00 daily and is deployed on merge to main. You asked Đức about the CI runner at 17:05 on 17/11; there is no answer yet.", source: 'Item "Repository crm-sync"' }) },
    ]
    let best = 0
    let hit: (typeof intents)[number] | undefined
    intents.forEach((x) => {
      const sc = x.k.filter((k) => n.includes(k)).reduce((a, k) => a + k.length, 0)
      if (sc > best) {
        best = sc
        hit = x
      }
    })
    return hit ? hit.a() : { text: "I do not have information for this question in the items Đức has handed over. You can ask Đức directly on the related item." }
  }

  return (
    <Page className="max-w-[1440px]">
      <PageHeader breadcrumb="Offboarding › Receive handover · OFB-2612-001" title="Handover from Lê Văn Đức" description="Software Engineer · LWD Tuesday 15/12/2026. Each item must be confirmed by 11/12/2026. You only see items assigned to you." />
      <div className="grid grid-cols-1 gap-6 xl:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex min-w-0 flex-col gap-4">
          <div className="flex items-center gap-3">
            <ProgressBar className="flex-1" value={(s.a / s.n) * 100} label={`${s.a} of ${s.n} items accepted`} />
            <span className="hrm-caption">
              {s.a}/{s.n} items accepted · {s.q} with a question sent
            </span>
          </div>
          <AiSuggestion label="AI suggestion · do before Đức leaves">
            PAY-421 and the 20/12 release fall after Đức’s last day: clarify them in the 24/11 walkthrough. GitLab access is only transferred at 17:30 on 15/12, so test it with IT the same day. The question about the crm-sync CI runner has no answer yet.
          </AiSuggestion>
          <div className="flex flex-wrap items-center gap-3">
            <Segmented label="Filter items" value={filt} onChange={setFilt} options={[{ value: "all", label: "All" }, { value: "wait", label: "Waiting for confirmation" }, { value: "ask", label: "Question sent" }, { value: "acc", label: "Accepted" }]} />
            <span className="hrm-caption">{OTHERS.length} other items are assigned to other people</span>
          </div>
          {L.map((x) => {
            const st = ST[x.st]
            const r = x.right ? RIGHTS[x.right] : null
            const ss = x.sess ? sess.find((z) => z.k === x.sess) : null
            return (
              <article key={x.k} aria-labelledby={`n-${x.k}`} className={cn("flex flex-col gap-2 rounded-xl border border-stroke2 bg-bg1 p-4", x.st === "accepted" && "bg-bg2")}>
                <div className="flex items-start gap-2">
                  <div className="flex-1">
                    <div className="hrm-caption">{x.type}</div>
                    <div id={`n-${x.k}`} className="hrm-subtitle2">{x.name}</div>
                  </div>
                  <StatusBadge tone={st[0]} icon={st[1]}>{st[2]}</StatusBadge>
                </div>
                <div>{x.desc}</div>
                <div className="flex flex-wrap gap-1.5">
                  {x.links.map((l) => <Tag key={l} icon={FileText}>{l}</Tag>)}
                  {ss && <Tag icon={Clock}>Transfer sessions {ss.t}</Tag>}
                </div>
                {r && (
                  <div className="hrm-caption flex items-center gap-1">
                    <Lock className="size-3" />
                    {r.n} · transferred {r.when}
                  </div>
                )}
                {x.th.length > 0 && (
                  <div className="flex flex-col gap-1 rounded-lg bg-bg3 p-2">
                    {x.th.map((m, i) => (
                      <div key={i} className="text-[13px]">
                        <b>{m.who}</b> <span className="text-fg3">· {m.t}</span>
                        <div>{m.txt}</div>
                      </div>
                    ))}
                    {x.st === "ask" && (
                      <button
                        type="button"
                        className="self-start text-[12px] text-sapphire-fg underline"
                        onClick={() => {
                          patch(x.k, (y) => ({ st: "sent", th: [...y.th, { who: "Lê Văn Đức", t: now(), txt: x.k === "h5" ? 'A dedicated runner "crm-runner" on machine build-02. It is configured in .gitlab-ci.yml, under tags.' : "I have added the documents to the item’s link." }] }))
                          toast("Đức has replied. The item is waiting for your confirmation again.", "info")
                        }}
                      >
                        Simulate: Đức replies
                      </button>
                    )}
                  </div>
                )}
                {x.st === "returned" && <div className="hrm-caption">Reason for return: {x.reason}</div>}
                {x.at && <div className="hrm-caption">✓ You accepted at {x.at}</div>}
                {aiOpen.has(x.k) && (
                  <div className="rounded-lg border border-sapphire-stroke bg-sapphire-tint p-3">
                    <div className="mb-1 flex items-center gap-1 text-[12px] font-semibold text-sapphire-fg">
                      <Sparkles className="size-3.5" />
                      AI suggestion
                    </div>
                    <div>{SUMMARY[x.k] ?? x.desc}</div>
                    {(AIQ[x.k] ?? []).length > 0 && (
                      <>
                        <div className="hrm-caption mt-2">Questions to ask Đức before 15/12:</div>
                        <ul className="list-disc pl-5">
                          {AIQ[x.k].map((q) => (
                            <li key={q}>
                              {q}{" "}
                              {x.th.some((m) => m.txt === q) ? (
                                <span className="hrm-caption">· asked</span>
                              ) : (
                                <button type="button" className="text-[12px] text-sapphire-fg underline" onClick={() => sendQ(x.k, q)}>
                                  Send question
                                </button>
                              )}
                            </li>
                          ))}
                        </ul>
                      </>
                    )}
                    <div className="hrm-caption mt-1">Summarized by AI from the description and links Đức sent. You decide whether to confirm.</div>
                  </div>
                )}
                {x.st !== "accepted" && (
                  <div className="flex flex-wrap items-center gap-2">
                    <Button onClick={() => setModal({ kind: "acc", k: x.k })}><Check />Confirm receipt</Button>
                    <Button variant="outline" onClick={() => setModal({ kind: "ask", k: x.k })}><Info />Ask back</Button>
                    <Button variant="ghost" onClick={() => setModal({ kind: "ret", k: x.k })}><RotateCcw />Return</Button>
                    <span className="flex-1" />
                    <Button variant="ghost" aria-expanded={aiOpen.has(x.k)} onClick={() => setAiOpen((o) => { const n = new Set(o); if (n.has(x.k)) n.delete(x.k); else n.add(x.k); return n })}>
                      <Sparkles />
                      Summary, suggested questions
                    </Button>
                  </div>
                )}
              </article>
            )
          })}
          {L.length === 0 && <EmptyState icon={Check} title="No items">No items have this status.</EmptyState>}
          <Panel>
            {finished ? (
              <MessageBar intent="success">You reported the handover as fully received at {finished}. Manager Trần Thị Bình confirms completion.</MessageBar>
            ) : (
              <div className="flex items-center gap-3">
                <div className="flex-1">
                  <b>Report the full handover to the manager</b>
                  <div className="hrm-caption">{s.a === s.n ? "You have accepted every item." : `There are ${s.n - s.a} items not accepted yet. The button is enabled once you accept all of them.`}</div>
                </div>
                <Button disabled={s.a !== s.n} onClick={() => { setFinished(now()); toast("The manager has been notified. Trần Thị Bình confirms the completed handover on Shared progress.") }}>
                  <Check />
                  Report all received
                </Button>
              </div>
            )}
          </Panel>
        </div>
        <aside className="flex flex-col gap-4">
          <Panel title="Transfer sessions" actions={<Button variant="ghost" size="sm" onClick={() => setModal({ kind: "sess" })}><Plus />Schedule session</Button>}>
            <ul className="flex flex-col gap-2">
              {sess.map((x) => (
                <li key={x.k} className="grid grid-cols-[80px_1fr] gap-2">
                  <span className="font-semibold tabular-nums">{x.t}</span>
                  <span><b>{x.n}</b><span className="hrm-caption block">{x.where} · {x.st}</span></span>
                </li>
              ))}
            </ul>
          </Panel>
          <Panel title="Access to be transferred to you">
            <ul className="flex flex-col gap-2">
              {Object.values(RIGHTS).map((r) => (
                <li key={r.n}><b>{r.n}</b><span className="hrm-caption block">{r.when} · {r.st}</span></li>
              ))}
            </ul>
          </Panel>
          <Panel title="Contact">
            <ul className="flex flex-col gap-2">
              {CT.map(([n, role, ph]) => (
                <li key={n} className="flex items-center gap-2">
                  <Avatar name={n} />
                  <span><b>{n}</b><span className="hrm-caption block">{role} · {ph}</span></span>
                </li>
              ))}
            </ul>
          </Panel>
          <AssistantChat
            className="h-[520px]"
            title="Handover assistant"
            intro={`Hello Châu. You are receiving ${items.length} items from Đức, to be confirmed by 11/12. I can summarize them, point out risks, suggest questions and draft a takeover plan. Confirming is up to you.`}
            suggestions={["Summarize the items", "What risks remain before Đức leaves?", "Questions to ask Đức", "Draft a 30-day takeover plan", "When do I get GitLab access?"]}
            respond={respond}
          />
        </aside>
      </div>
      <HandoverModal
        key={modal ? JSON.stringify(modal) : "none"}
        modal={modal}
        items={items}
        onClose={() => setModal(null)}
        onAccept={(k) => { patch(k, { st: "accepted", at: now() }); toast(`Accepted "${items.find((x) => x.k === k)!.name}". Đức and the manager can see the update.`) }}
        onAsk={sendQ}
        onReturn={(k, v) => { patch(k, { st: "returned", reason: v }); toast("Returned. Đức and the manager have been notified.", "info") }}
        onSess={(k, d, t) => {
          const name = items.find((x) => x.k === k)!.name
          const sk = `s${sess.length + 1}`
          setSess((x) => [...x, { k: sk, t: `${d.slice(8, 10)}/${d.slice(5, 7)} ${t}`, n: name, where: "Teams · 45 minutes", st: "Invitation sent" }])
          patch(k, (x) => ({ sess: x.sess ?? sk }))
          toast("Invitation sent to Đức.")
        }}
      />
    </Page>
  )
}

function HandoverModal({
  modal,
  items,
  onClose,
  onAccept,
  onAsk,
  onReturn,
  onSess,
}: {
  modal: Modal
  items: Item[]
  onClose: () => void
  onAccept: (k: string) => void
  onAsk: (k: string, q: string) => void
  onReturn: (k: string, v: string) => void
  onSess: (k: string, d: string, t: string) => void
}) {
  const [ok, setOk] = React.useState(false)
  const [v, setV] = React.useState("")
  const [err, setErr] = React.useState("")
  const [si, setSi] = React.useState(() => items.find((x) => x.st !== "accepted")?.k ?? "")
  const [d, setD] = React.useState("2026-11-26")
  const [t, setT] = React.useState("10:00")
  if (!modal) return null
  const done = (fn: () => void) => {
    fn()
    onClose()
  }
  if (modal.kind === "sess") {
    const late = d > "2026-12-15"
    const busy = d === "2026-12-11" && t >= "14:00" && t < "15:00"
    return (
      <Dialog open onOpenChange={(o) => !o && onClose()}>
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Schedule a transfer session</DialogTitle>
            <DialogDescription>The system checks Đức’s calendar before sending the invitation.</DialogDescription>
          </DialogHeader>
          <Field label="Item" htmlFor="sI">
            <NativeSelect id="sI" value={si} onChange={(e) => setSi(e.target.value)}>
              {items.filter((x) => x.st !== "accepted").map((x) => <option key={x.k} value={x.k}>{x.name}</option>)}
            </NativeSelect>
          </Field>
          <div className="grid grid-cols-2 gap-3">
            <Field label="Date" htmlFor="sD"><Input id="sD" type="date" value={d} onChange={(e) => setD(e.target.value)} /></Field>
            <Field label="Time" htmlFor="sT"><Input id="sT" type="time" value={t} onChange={(e) => setT(e.target.value)} /></Field>
          </div>
          <MessageBar intent={late || busy ? "warning" : "info"}>{late ? "After Đức’s last working day (15/12). Select an earlier date." : busy ? "Đức is busy: exit interview 14:00–14:45." : "Đức’s calendar: available in this time slot."}</MessageBar>
          <DialogFooter>
            <Button variant="ghost" onClick={onClose}>Cancel</Button>
            <Button disabled={late || !si} onClick={() => done(() => onSess(si, d, t))}>Send invitation</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    )
  }
  const x = items.find((i) => i.k === modal.k)!
  const r = x.right ? RIGHTS[x.right] : null
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{modal.kind === "acc" ? "Confirm receipt" : modal.kind === "ask" ? "Ask the handover giver" : "Return item"}</DialogTitle>
          <DialogDescription>
            {modal.kind === "acc" ? x.name : modal.kind === "ask" ? `The question about "${x.name}" is sent to Lê Văn Đức. The item moves to "Question sent" until Đức replies.` : `Return "${x.name}" to Đức. The item goes back to Đức; the manager is notified.`}
          </DialogDescription>
        </DialogHeader>
        {modal.kind === "acc" ? (
          <>
            {r && <MessageBar intent="info">Access "{r.n}" is transferred to you at {r.when}. You can already confirm receipt of the knowledge and documents.</MessageBar>}
            <label className="flex items-center gap-2">
              <Checkbox checked={ok} onChange={(e) => setOk(e.target.checked)} />
              I have the documents and information I need to take over this item
            </label>
            <Field label="Note (optional)" htmlFor="cfN"><Textarea id="cfN" value={v} onChange={(e) => setV(e.target.value)} /></Field>
          </>
        ) : (
          <Field label={modal.kind === "ask" ? "Question" : "Reason"} htmlFor="hm-v" required error={err}>
            <Textarea id="hm-v" value={v} placeholder={modal.kind === "ret" ? "For example: architecture document missing, no access yet" : ""} onChange={(e) => setV(e.target.value)} aria-invalid={!!err} />
          </Field>
        )}
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Cancel</Button>
          {modal.kind === "acc" ? (
            <Button disabled={!ok} onClick={() => done(() => onAccept(x.k))}><Check />Confirm</Button>
          ) : (
            <Button
              variant={modal.kind === "ret" ? "destructive" : "default"}
              onClick={() => {
                if (!v.trim()) return setErr(modal.kind === "ask" ? "Enter a question." : "Enter the reason for the return.")
                done(() => (modal.kind === "ask" ? onAsk(x.k, v.trim()) : onReturn(x.k, v.trim())))
              }}
            >
              {modal.kind === "ask" ? "Send" : "Return"}
            </Button>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
