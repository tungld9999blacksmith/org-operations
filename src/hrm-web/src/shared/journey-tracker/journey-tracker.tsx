import * as React from "react"
import { Link } from "react-router-dom"
import { AlertTriangle, Bell, Check, Circle, Clock, FileUp, Inbox, Info, Lock, Pencil, RefreshCw, Ticket, Users, X, type LucideIcon } from "lucide-react"
import { cn } from "cn"

import { Button, buttonVariants } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { AiSuggestion, EmptyState, KeyValue, MessageBar, Page, PageHeader, Panel, ProgressBar, TabBar } from "@/shared/components/primitives"
import { StatusBadge, Tag, type BadgeTone } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import type { Channel, Pin, ResultInput, TrackerConfig, TrackMsg, TrackState, TrackTask } from "@/shared/journey-tracker/types"

const TS: Record<TrackState, [BadgeTone, LucideIcon, string]> = {
  chua: ["draft", Circle, "Not started"],
  danglam: ["processing", RefreshCw, "In progress"],
  cho: ["pending", Clock, "Waiting for confirmation"],
  xong: ["done", Check, "Complete"],
  ton: ["returned", AlertTriangle, "Record outstanding item"],
  na: ["new", X, "Not applicable"],
}
const isDone = (t: TrackTask) => t.st === "xong" || t.st === "na" || t.st === "ton"
const dueOf = (t: TrackTask) => {
  const [d, m, y] = t.due.split("/").map(Number)
  return new Date(y || 2026, m - 1, d, 17, 30)
}
const fullDue = (t: TrackTask) => (t.due.length === 5 ? `${t.due}/2026` : t.due)

/** Shows "@name" in bold when the name belongs to someone on this tracker. */
function MessageText({ text, names }: { text: string; names: string[] }) {
  // Longest name first, so a short name never cuts a longer one.
  const known = [...names].sort((a, b) => b.length - a.length).map((n) => n.replace(/[.*+?^${}()|[\]\\]/g, "\\$&"))
  if (!known.length) return text
  return text.split(new RegExp(`(@(?:${known.join("|")}))`)).map((part, i) => (i % 2 ? <b key={i}>{part}</b> : part))
}

type Modal = { kind: "done"; t: TrackTask; r: ResultInput } | { kind: "update"; t: TrackTask } | { kind: "pin" } | null

/**
 * Shared tracking screen (P-ONB-11 / P-OFB-08): stages, tasks by party, versioned Key information,
 * Shared and Internal channels. Visibility is filtered by role; sensitive data is only for roles with `priv` (BR-OFB-12).
 * Deadlines and lateness are calculated by the system (17:30 on the date of the task), never set by hand.
 */
export function JourneyTracker({ cfg, role }: { cfg: TrackerConfig; role: string }) {
  const toast = useToast()
  const R = cfg.ROLE[role] ?? cfg.ROLE[cfg.hr]
  const isSubj = role === cfg.subject
  const [tasks, setTasks] = React.useState<TrackTask[]>(cfg.tasks)
  const [msgs, setMsgs] = React.useState<TrackMsg[]>(cfg.messages)
  const [pin, setPin] = React.useState<Pin>(cfg.pin)
  const [curPh, setCurPh] = React.useState(cfg.initialPhase)
  const [hl, setHl] = React.useState<string | null>(null)
  const [mineOnly, setMineOnly] = React.useState(false)
  const [chSel, setCh] = React.useState<Channel>("chung")
  const [onlyPhase, setOnlyPhase] = React.useState(false)
  const [seen, setSeen] = React.useState(cfg.seen)
  const [draft, setDraft] = React.useState("")
  const [draftTask, setDraftTask] = React.useState("")
  const [draftErr, setDraftErr] = React.useState(false)
  const [aiOff, setAiOff] = React.useState(false)
  const [modal, setModal] = React.useState<Modal>(null)
  const clock = React.useRef(cfg.logStartMinutes)
  const msgBox = React.useRef<HTMLDivElement>(null)
  const ch: Channel = R.ch.includes(chSel) ? chSel : R.ch[0]

  /* Role change: adjust state during render (no effect). */
  const [prevRole, setPrevRole] = React.useState(role)
  if (prevRole !== role) {
    setPrevRole(role)
    setMineOnly(false)
    setHl(null)
    setAiOff(false)
    const m = tasks.find((t) => t.own === role && !isDone(t))
    if (m) setCurPh(m.ph)
    else if (role === cfg.subject && curPh === 0) setCurPh(1)
  }

  const now = () => {
    clock.current += 2
    return `${cfg.logDay} ${String(Math.floor(clock.current / 60)).padStart(2, "0")}:${String(clock.current % 60).padStart(2, "0")}`
  }
  const isLate = (t: TrackTask) => !isDone(t) && dueOf(t) < cfg.clock
  const isSoon = (t: TrackTask) => !isDone(t) && !isLate(t) && dueOf(t).getTime() - cfg.clock.getTime() <= 30 * 36e5
  const canSee = (t: TrackTask) => (isSubj ? !!t.nv : !t.priv || R.priv || t.own === role)
  const visible = tasks.filter(canSee)
  const visMsg = (m: TrackMsg) => R.ch.includes(m.ch) && (!m.priv || R.priv || m.who === role)
  const chung = msgs.filter((m) => m.ch === "chung")
  const unanswered = chung.filter((q) => q.q && !chung.some((m) => m.who !== cfg.subject && m.who !== "sys" && m.t > q.t))
  const ctx = { role, tasks, msgs, pin, unansweredCount: unanswered.length, visible }
  const label = (t: TrackTask) => (isSubj ? (t.nv ?? t.name) : t.name)

  const phaseStat = (k: number) => {
    const ts = visible.filter((t) => t.ph === k)
    const done = ts.filter(isDone).length
    return { ts, done, total: ts.length, late: isSubj ? 0 : ts.filter(isLate).length, complete: ts.length > 0 && done === ts.length }
  }
  const curIdx = cfg.phases.find((p) => !phaseStat(p.k).complete)?.k ?? cfg.phases.length - 1

  const post = (c: Channel, who: string, txt: string, task: string | null, ph: number, q = false, priv = false) => {
    setMsgs((x) => [...x, { ch: c, who, t: now(), txt, task, ph, q, priv }])
  }
  /* The channel being viewed counts as fully read. */
  const seenNow = msgs.filter((m) => m.ch === ch && visMsg(m)).length
  if (seen[ch] !== seenNow) setSeen((s) => ({ ...s, [ch]: seenNow }))
  React.useEffect(() => {
    msgBox.current?.scrollTo({ top: msgBox.current.scrollHeight })
  }, [ch, msgs.length, role])
  React.useEffect(() => {
    if (hl) document.getElementById(`t-${hl}`)?.scrollIntoView({ block: "center", behavior: "smooth" })
  }, [hl, curPh])

  const finish = (t: TrackTask, res?: string, st: TrackState = "xong", resPriv = false) => {
    setTasks((all) => all.map((x) => (x.code === t.code ? { ...x, st, pct: 0, res: res || null, resPriv } : x)))
    const who = cfg.P[role]
    post("noibo", "sys", `${who.role} · ${who.name} ${st === "ton" ? "recorded an outstanding item in" : "completed"} ${t.code}${res && !resPriv ? ": " + res : ""}.`, t.code, t.ph, false, !!t.priv)
    if (t.nv && t.own !== cfg.subject && !t.priv) post("chung", "sys", `${t.nv}: ${cfg.readyText}.`, t.code, t.ph)
    if (t.own === cfg.subject) post("chung", "sys", `${cfg.P[cfg.subject].name} completed: ${t.nv}.`, t.code, t.ph, false, !!t.priv)
    toast(`Updated ${isSubj ? t.nv : t.code}.`)
  }
  const onDone = (t: TrackTask) => {
    const r = cfg.results[t.code]
    if (r) setModal({ kind: "done", t, r })
    else finish(t)
  }
  const tip = aiOff ? null : cfg.aiTip(ctx)
  const pct = (k: number) => {
    const s = phaseStat(k)
    return s.total ? Math.round((s.done / s.total) * 100) : 0
  }

  /* ---------- Task row ---------- */
  const taskRow = (t: TrackTask) => {
    const st = TS[t.st]
    const mine = t.own === role && !isDone(t)
    const a = cfg.actions(t)
    const who = isSubj ? (t.own === cfg.subject ? "Your tasks" : cfg.othersWho(cfg.P[t.own])) : `${cfg.P[t.own].role} · ${cfg.P[t.own].name}`
    return (
      <div key={t.code} id={`t-${t.code}`} className={cn("flex flex-wrap items-start gap-3 border-b border-stroke2 py-2 last:border-0", hl === t.code && "-mx-2 rounded-lg bg-sapphire-tint px-2")}>
        <div className="min-w-0 flex-1">
          <div className="hrm-caption">
            {!isSubj && `${t.code} · `}due {fullDue(t)}
          </div>
          <div>{label(t)}</div>
          <div className="hrm-caption">{who}</div>
          {t.st === "danglam" && !!t.pct && <ProgressBar className="mt-1 max-w-[240px]" value={t.pct} label={`${t.pct}%`} />}
          {t.res && (!isSubj || t.own === cfg.subject || !t.resPriv) && (
            <div className="mt-1 flex items-center gap-1 text-[12px] text-ok-fg">
              <Check className="size-3" aria-hidden />
              {t.res}
            </div>
          )}
        </div>
        <div className="flex flex-wrap items-center gap-1.5">
          <StatusBadge tone={st[0]} icon={st[1]}>
            {isSubj && t.own !== cfg.subject && t.st === "danglam" ? cfg.subjectDoingLabel : st[2]}
          </StatusBadge>
          {isLate(t) ? (
            isSubj && t.own !== cfg.subject ? (
              <StatusBadge tone="pending" icon={Clock}>
                Delayed
              </StatusBadge>
            ) : (
              <StatusBadge tone="overdue" icon={AlertTriangle}>
                Overdue
              </StatusBadge>
            )
          ) : (
            isSoon(t) && (
              <StatusBadge tone="pending" icon={Clock}>
                Due soon
              </StatusBadge>
            )
          )}
          {mine &&
            (a.note ? (
              <span className="hrm-caption">{a.note}</span>
            ) : (
              <>
                {a.update && (
                  <Button variant="outline" size="sm" onClick={() => setModal({ kind: "update", t })}>
                    <RefreshCw />
                    Update
                  </Button>
                )}
                <Button variant="outline" size="sm" onClick={() => onDone(t)}>
                  <Check />
                  {a.doneLabel}
                </Button>
              </>
            ))}
          {!mine && role === cfg.hr && !isDone(t) && t.own !== cfg.hr && (
            <Button
              variant="ghost"
              size="sm"
              onClick={() => {
                post("noibo", "sys", `${cfg.P[cfg.hr].name} reminded ${cfg.P[t.own].role} · ${cfg.P[t.own].name} about ${t.code}.`, t.code, t.ph, false, !!t.priv)
                toast(`Reminder sent to ${cfg.P[t.own].name}.`, "info")
              }}
            >
              <Bell />
              Remind
            </Button>
          )}
        </div>
      </div>
    )
  }

  const s = phaseStat(curPh)
  const mineTs = s.ts.filter((t) => t.own === role)
  const others = s.ts.filter((t) => t.own !== role)
  const groups = (mineOnly ? mineTs : s.ts).reduce<Record<string, TrackTask[]>>((g, t) => ((g[cfg.groupOf(t.own)] ??= []).push(t), g), {})
  const lateN = visible.filter(isLate).length
  const list = msgs.filter((m) => m.ch === ch && visMsg(m) && (!onlyPhase || m.ph === curPh))
  const vt = visible.filter((t) => isSubj || ch === "noibo" || t.nv)

  return (
    <Page>
      <PageHeader
        breadcrumb={cfg.id}
        title={cfg.title(isSubj)}
        description={cfg.description(isSubj)}
        actions={
          <>
            {cfg.status}
            <Tag>{cfg.tag(pin)}</Tag>
            {!isSubj && lateN > 0 && (
              <StatusBadge tone="overdue" icon={AlertTriangle}>
                {lateN} overdue tasks
              </StatusBadge>
            )}
          </>
        }
      />
      {cfg.countdown?.(ctx)}
      <ol className="grid grid-cols-2 gap-2 md:grid-cols-3 xl:grid-cols-6" aria-label="Phase">
        {cfg.phases.map((p) => {
          const ps = phaseStat(p.k)
          const cur = p.k === curIdx
          return (
            <li key={p.k}>
              <button
                type="button"
                aria-current={p.k === curPh ? "step" : undefined}
                aria-label={`Stage ${p.k + 1}: ${p.name}, ${ps.done} of ${ps.total} tasks done${ps.late ? `, ${ps.late} tasks late` : ""}`}
                onClick={() => {
                  setCurPh(p.k)
                  setHl(null)
                }}
                className={cn(
                  "flex h-full w-full flex-col items-start gap-0.5 rounded-xl border border-stroke2 bg-bg1 p-3 text-left hover:shadow-sh2",
                  p.k === curPh && "border-brand shadow-[inset_0_3px_0_var(--brand)]",
                )}
              >
                <span
                  className={cn(
                    "mb-1 flex size-6 items-center justify-center rounded-full border text-[12px] font-semibold",
                    ps.complete ? "border-ok-fg bg-ok-fg text-white" : cur ? "border-brand bg-brand text-white" : "border-stroke1 text-fg2",
                  )}
                >
                  {ps.complete ? <Check className="size-3.5" /> : p.k + 1}
                </span>
                <span className="font-semibold">{p.name}</span>
                <span className="hrm-caption">{p.date}</span>
                <span className="hrm-caption">{ps.complete ? "Complete" : cur ? `In progress · ${ps.done}/${ps.total}` : `${ps.done}/${ps.total} tasks`}</span>
                {ps.late > 0 && (
                  <span className="flex items-center gap-1 text-[12px] font-semibold text-err-fg">
                    <AlertTriangle className="size-3" />
                    {ps.late} tasks late
                  </span>
                )}
              </button>
            </li>
          )
        })}
      </ol>
      <div className="grid grid-cols-1 gap-4 xl:grid-cols-[minmax(0,1fr)_420px]">
        <Panel>
          <div className="flex flex-col gap-3">
            <div className="flex flex-wrap items-center gap-2">
              <div className="flex-1">
                <div className="hrm-caption">
                  Phase {curPh + 1}/{cfg.phases.length} · {cfg.phases[curPh].date}
                </div>
                <h2 className="hrm-subtitle1">{cfg.phases[curPh].name}</h2>
              </div>
              {!isSubj && (
                <label className="flex items-center gap-2">
                  <Checkbox role="switch" checked={mineOnly} onChange={(e) => setMineOnly(e.target.checked)} />
                  <span className="hrm-caption">My tasks only</span>
                </label>
              )}
            </div>
            <div className="flex items-center gap-3">
              <ProgressBar className="flex-1" value={pct(curPh)} label={`${s.done} of ${s.total} tasks done`} />
              <span className="hrm-caption tabular-nums">
                {s.done}/{s.total} tasks · {pct(curPh)}%
              </span>
            </div>
            {isSubj ? (
              <>
                {mineTs.length > 0 && (
                  <>
                    <div className="hrm-subtitle2 mt-2">Your tasks</div>
                    <div className="rounded-xl border border-brand-stroke2 bg-brand-bg2 px-4">{mineTs.map((t) => taskRow(t))}</div>
                  </>
                )}
                {others.length > 0 && (
                  <>
                    <div className="hrm-subtitle2 mt-2">{cfg.othersHeading}</div>
                    <div>{others.map((t) => taskRow(t))}</div>
                  </>
                )}
              </>
            ) : (
              <>
                {mineTs.length > 0 && !mineOnly && (
                  <MessageBar intent="info">
                    You have <b>{mineTs.filter((t) => !isDone(t)).length}</b> unfinished tasks in this stage.
                  </MessageBar>
                )}
                {Object.keys(groups).length ? (
                  Object.entries(groups).map(([g, l]) => (
                    <div key={g}>
                      <div className="hrm-subtitle2 mt-2">{g}</div>
                      {l.map((t) => taskRow(t))}
                    </div>
                  ))
                ) : (
                  <EmptyState icon={Check} title="No tasks for you">
                    No tasks are assigned to you in this stage.
                  </EmptyState>
                )}
                {cfg.privacyNote && !R.priv && tasks.some((t) => t.ph === curPh && t.priv && t.own !== role) && (
                  <p className="hrm-caption flex items-center gap-1">
                    <Lock className="size-3" aria-hidden />
                    {cfg.privacyNote}
                  </p>
                )}
              </>
            )}
          </div>
        </Panel>
        <div className="flex flex-col gap-4">
          <Panel
            title={
              <span className="flex items-center gap-1.5">
                <Info className="size-4 text-brand-fg" aria-hidden />
                {cfg.pinTitle}
              </span>
            }
            actions={
              role === cfg.hr && (
                <Button variant="ghost" size="sm" onClick={() => setModal({ kind: "pin" })}>
                  <Pencil />
                  Edit
                </Button>
              )
            }
          >
            <div className="flex flex-col gap-2">
              <KeyValue items={cfg.pinFields.map((f) => [f.label, f.strong ? <b key={f.key}>{pin[f.key]}</b> : pin[f.key]])} />
              <div className="hrm-caption">
                Version {pin.ver} · updated by Human Resources {pin.upd}. {cfg.pinNote}
              </div>
              {isSubj ? (
                pin.ack ? (
                  <MessageBar intent="success">You confirmed reading it at {pin.ack}.</MessageBar>
                ) : (
                  <Button
                    variant="outline"
                    className="self-start"
                    onClick={() => {
                      const at = now()
                      setPin((p) => ({ ...p, ack: at }))
                      post("chung", "sys", `${cfg.P[cfg.subject].name} confirmed reading Key information (version ${pin.ver}).`, null, cfg.pinPhase)
                      toast("Recorded. Human Resources will see that you have read it.")
                    }}
                  >
                    <Check />
                    I have read this information
                  </Button>
                )
              ) : (
                <div className="hrm-caption flex items-center gap-1">
                  {pin.ack ? <Check className="size-3.5 shrink-0 text-ok-fg" aria-hidden /> : <Clock className="size-3.5 shrink-0 text-warn-fg" aria-hidden />}
                  {pin.ack ? `${cfg.P[cfg.subject].name} confirmed reading it at ${pin.ack}` : `${cfg.P[cfg.subject].name} has not confirmed reading this version.`}
                </div>
              )}
            </div>
          </Panel>
          <Panel title="Discussion" bodyClassName="flex flex-col gap-3">
            <TabBar
              label="Discussion channel"
              value={ch}
              onChange={setCh}
              tabs={R.ch.map((k) => {
                const n = Math.max(0, msgs.filter((m) => m.ch === k && visMsg(m)).length - (seen[k] ?? 0))
                return {
                  value: k,
                  label: (
                    <span className="flex items-center gap-1">
                      {k === "chung" ? "Shared" : "Internal"}
                      {n > 0 && k !== ch && <span className="rounded-full bg-err-fg px-1.5 text-[12px] text-white">{n}</span>}
                    </span>
                  ),
                }
              })}
            />
            <div className="hrm-caption flex items-start gap-1">
              {ch === "chung" ? <Users className="mt-0.5 size-3.5" /> : <Lock className="mt-0.5 size-3.5" />}
              {cfg.chNote[ch]}
            </div>
            <label className="flex items-center gap-2">
              <Checkbox checked={onlyPhase} onChange={(e) => setOnlyPhase(e.target.checked)} />
              <span className="hrm-caption">Only messages from the current stage</span>
            </label>
            <div ref={msgBox} className="flex max-h-[420px] flex-col gap-2 overflow-y-auto" aria-live="polite">
              {list.length ? (
                list.map((m, i) => {
                  if (m.who === "sys")
                    return (
                      <div key={i} className="hrm-caption flex items-start gap-1 self-center rounded-lg bg-bg3 px-2 py-1">
                        <Info className="mt-0.5 size-3 shrink-0" />
                        {m.txt} · {m.t.slice(0, 16)}
                      </div>
                    )
                  const p = cfg.P[m.who]
                  const me = m.who === role
                  const t = m.task ? tasks.find((x) => x.code === m.task) : null
                  const open = m.q && unanswered.includes(m)
                  return (
                    <div key={i} className={cn("flex gap-2", me && "flex-row-reverse")}>
                      <span className="flex size-8 shrink-0 items-center justify-center rounded-full bg-brand-bg2 text-[12px] font-semibold text-brand-fg">{p.ini}</span>
                      <div className={cn("max-w-[85%] rounded-xl border border-stroke2 p-2", me ? "bg-brand-bg2" : "bg-bg2")}>
                        <div className="flex flex-wrap items-center gap-1.5 text-[12px]">
                          <b>{me ? "You" : p.name}</b>
                          <span className="text-fg3">
                            {p.role} · {m.t}
                          </span>
                          {open && (
                            <span className="flex items-center gap-0.5 font-semibold text-warn-fg">
                              <Clock className="size-3" />
                              Not answered
                            </span>
                          )}
                        </div>
                        <div>
                          <MessageText text={m.txt} names={Object.values(cfg.P).map((x) => x.name)} />
                        </div>
                        {t && canSee(t) && (
                          <button
                            type="button"
                            className="mt-1 inline-flex items-center gap-1 rounded bg-bg1 px-1.5 py-0.5 text-[12px] text-sapphire-fg hover:underline"
                            onClick={() => {
                              setCurPh(t.ph)
                              setHl(t.code)
                            }}
                          >
                            <Ticket className="size-3" />
                            {isSubj ? t.nv : `${t.code} · ${t.name}`}
                          </button>
                        )}
                      </div>
                    </div>
                  )
                })
              ) : (
                <EmptyState icon={Inbox} title={`No messages ${onlyPhase ? "in this stage yet" : "in this channel yet"}.`} />
              )}
            </div>
            {tip && (
              <AiSuggestion
                meta="AI only summarizes and drafts. Check the text, then select Send."
                onDismiss={() => setAiOff(true)}
                applyLabel={tip.label}
                onApply={
                  tip.draft
                    ? () => {
                        if (tip.ch && R.ch.includes(tip.ch)) setCh(tip.ch)
                        setDraft(tip.draft!)
                        setDraftTask(tip.task ?? "")
                        document.getElementById("msgIn")?.focus()
                      }
                    : undefined
                }
              >
                {tip.text}
                {tip.link && (
                  <div className="mt-2">
                    <Link to={tip.link} className={buttonVariants({ variant: "outline", size: "sm" })}>
                      {tip.label}
                    </Link>
                  </div>
                )}
              </AiSuggestion>
            )}
            <form
              className="flex flex-col gap-2"
              onSubmit={(e) => {
                e.preventDefault()
                const v = draft.trim()
                if (!v) return setDraftErr(true)
                const t = draftTask ? tasks.find((x) => x.code === draftTask) : null
                post(ch, role, v, draftTask || null, t ? t.ph : curPh, isSubj && /\?/.test(v), !!(t?.priv && ch === "noibo"))
                setDraft("")
                setDraftErr(false)
                toast(ch === "chung" ? "Sent to the shared channel." : "Sent to the internal channel.", "info")
              }}
            >
              <Field label="Link to task" htmlFor="msgTask">
                <NativeSelect id="msgTask" value={draftTask} onChange={(e) => setDraftTask(e.target.value)}>
                  <option value="">Not linked to a task</option>
                  {cfg.phases.map((p) => (
                    <optgroup key={p.k} label={`${p.k + 1}. ${p.name}`}>
                      {vt
                        .filter((t) => t.ph === p.k)
                        .map((t) => (
                          <option key={t.code} value={t.code}>
                            {isSubj ? t.nv : `${t.code} · ${t.name}`}
                          </option>
                        ))}
                    </optgroup>
                  ))}
                </NativeSelect>
              </Field>
              <Field label="Content" htmlFor="msgIn" error={draftErr ? "Enter a message before sending." : undefined}>
                <Textarea
                  id="msgIn"
                  value={draft}
                  placeholder={cfg.placeholder[ch]}
                  aria-invalid={draftErr}
                  onChange={(e) => {
                    setDraft(e.target.value)
                    setDraftErr(false)
                  }}
                />
              </Field>
              <div className="flex items-center justify-end gap-2">
                <Button variant="ghost" size="icon-lg" aria-label="Attach file" title="Attach file" onClick={() => toast("The trial version does not support attachments yet.", "info")}>
                  <FileUp />
                </Button>
                <Button type="submit">Send</Button>
              </div>
            </form>
          </Panel>
        </div>
      </div>
      <TrackerModal
        key={!modal ? "none" : modal.kind === "pin" ? "pin" : `${modal.kind}|${modal.t.code}`}
        cfg={cfg}
        modal={modal}
        pin={pin}
        onClose={() => setModal(null)}
        onDone={(t, res, st, priv) => {
          finish(t, res, st, priv)
          setModal(null)
        }}
        onUpdate={(t, txt) => {
          post("noibo", role, txt, t.code, t.ph, false, !!t.priv)
          if (R.ch.includes("noibo")) setCh("noibo")
          setModal(null)
          toast("Update posted to the internal channel.", "info")
        }}
        onPin={(vals) => {
          const changed = cfg.pinFields.some((f) => vals[f.key] !== pin[f.key])
          setModal(null)
          if (!changed) return toast("No changes.", "info")
          const ver = String(Number(pin.ver) + 1)
          setPin({ ...pin, ...vals, ver, upd: now(), ack: "" })
          post("chung", "sys", `Human Resources updated Key information (version ${ver}). ${cfg.P[cfg.subject].role} needs to confirm reading it again.`, null, cfg.pinPhase)
          toast("New version of Key information saved.")
        }}
      />
    </Page>
  )
}

function TrackerModal({
  cfg,
  modal,
  pin,
  onClose,
  onDone,
  onUpdate,
  onPin,
}: {
  cfg: TrackerConfig
  modal: Modal
  pin: Pin
  onClose: () => void
  onDone: (t: TrackTask, res: string, st: TrackState, priv: boolean) => void
  onUpdate: (t: TrackTask, txt: string) => void
  onPin: (vals: Record<string, string>) => void
}) {
  const [vals, setVals] = React.useState<Record<string, string>>(() =>
    !modal
      ? {}
      : modal.kind === "pin"
        ? Object.fromEntries(cfg.pinFields.map((f) => [f.key, pin[f.key]]))
        : modal.kind === "update"
          ? { v: cfg.updateDefault?.[modal.t.code] ?? "" }
          : { v: modal.r.kind === "sel" ? modal.r.options[0] : (modal.r.value ?? ""), opt: "ton" },
  )
  const [err, setErr] = React.useState<Record<string, string>>({})
  if (!modal) return null
  const set = (k: string, v: string) => setVals((x) => ({ ...x, [k]: v }))
  const title = modal.kind === "pin" ? "Edit Key information" : modal.kind === "update" ? "Update progress" : modal.r.kind === "clearance" ? "Confirm debts (clearance)" : "Complete task"
  const desc =
    modal.kind === "pin"
      ? "Everyone sees the new version and must confirm reading it again; the shared channel is notified of the change."
      : modal.kind === "update"
        ? `${modal.t.code} · ${modal.t.name}. The update is posted to the internal channel and linked to this task.`
        : modal.r.kind === "clearance"
          ? 'Ghi "no outstanding items" or record an outstanding item with evidence. No reply by the deadline leads to escalation; it is not treated as clear.'
          : `${modal.t.code} · ${modal.t.name}. The result is written to the case and the asset ledger, and HR is notified.`
  const submit = () => {
    if (modal.kind === "pin") {
      const e: Record<string, string> = {}
      cfg.pinFields.forEach((f) => {
        if (f.required && !vals[f.key]?.trim()) e[f.key] = "This field cannot be empty."
      })
      setErr(e)
      if (!Object.keys(e).length) onPin(Object.fromEntries(Object.entries(vals).map(([k, v]) => [k, v.trim()])))
      return
    }
    const v = (vals.v ?? "").trim()
    if (modal.kind === "update") return v ? onUpdate(modal.t, v) : setErr({ v: "Enter the update." })
    if (modal.r.kind === "clearance") {
      if (vals.opt === "ok") return onDone(modal.t, "No outstanding items", "xong", true)
      return v ? onDone(modal.t, v, "ton", true) : setErr({ v: "Enter the item and evidence." })
    }
    return v ? onDone(modal.t, v, "xong", false) : setErr({ v: `Enter ${modal.r.label.toLowerCase()}.` })
  }
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>{desc}</DialogDescription>
        </DialogHeader>
        {modal.kind === "pin" &&
          cfg.pinFields.map((f) => (
            <Field key={f.key} label={f.label} htmlFor={`p-${f.key}`} required={f.required} error={err[f.key]}>
              <Input id={`p-${f.key}`} value={vals[f.key] ?? ""} onChange={(e) => set(f.key, e.target.value)} aria-invalid={!!err[f.key]} />
            </Field>
          ))}
        {modal.kind === "update" && (
          <Field label="Update" htmlFor="m-v" required error={err.v}>
            <Textarea id="m-v" value={vals.v ?? ""} onChange={(e) => set("v", e.target.value)} aria-invalid={!!err.v} />
          </Field>
        )}
        {modal.kind === "done" && (
          <>
            {modal.r.kind === "clearance" && (
              <div className="flex flex-col gap-1" role="radiogroup" aria-label="Clearance result">
                {(
                  [
                    ["ok", "No outstanding items"],
                    ["ton", "Outstanding items remain"],
                  ] as const
                ).map(([k, l]) => (
                  <label key={k} className="flex items-center gap-2">
                    <input type="radio" name="kt" className="accent-[var(--brand)]" checked={vals.opt === k} onChange={() => set("opt", k)} />
                    {l}
                  </label>
                ))}
              </div>
            )}
            {(modal.r.kind !== "clearance" || vals.opt === "ton") && (
              <Field label={modal.r.label} htmlFor="m-v" required error={err.v}>
                {modal.r.kind === "sel" ? (
                  <NativeSelect id="m-v" value={vals.v ?? ""} onChange={(e) => set("v", e.target.value)}>
                    {modal.r.options.map((o) => (
                      <option key={o}>{o}</option>
                    ))}
                  </NativeSelect>
                ) : (
                  <Input id="m-v" value={vals.v ?? ""} onChange={(e) => set("v", e.target.value)} aria-invalid={!!err.v} />
                )}
              </Field>
            )}
          </>
        )}
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button onClick={submit}>{modal.kind === "pin" ? "Save new version" : modal.kind === "update" ? "Post update" : modal.r.kind === "clearance" ? "Save confirmation" : "Complete"}</Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

