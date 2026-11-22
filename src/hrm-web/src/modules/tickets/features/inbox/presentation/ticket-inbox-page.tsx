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
  sent: ["pending", Clock, "Chờ phân công"],
  pending: ["pending", Clock, "Chờ bạn chấp nhận"],
  accepted: ["processing", RefreshCw, "Đã nhận"],
  deptAssigned: ["processing", RefreshCw, "Đã phân công"],
  declined: ["rejected", X, "Đã từ chối"],
  done: ["done", Check, "Hoàn thành"],
}
type TK = "late" | "soon" | "ok" | "done" | "closed"
const ORDER: Record<TK, number> = { late: 0, soon: 1, ok: 2, done: 3, closed: 4 }
const p2 = (n: number) => String(n).padStart(2, "0")
const fmtDT = (d: Date) => `${p2(d.getHours())}:${p2(d.getMinutes())} ${p2(d.getDate())}/${p2(d.getMonth() + 1)}`
const waiting = (t: BoTicket) => t.st === "sent" || t.st === "pending"

/** Trạng thái thời gian (ADR-006): việc có giờ cụ thể "sắp đến hạn" khi còn ≤ 2 giờ; việc theo ngày khi còn ≤ 30 giờ. */
function tStat(t: BoTicket): { k: TK; txt: string } {
  if (t.st === "declined") return { k: "closed", txt: "" }
  if (t.st === "done") return { k: "done", txt: "" }
  const w = waiting(t)
  const due = w ? t.acceptDue : t.due
  const ms = due.getTime() - ONB_CLOCK.getTime()
  const lab = w ? " chấp nhận" : ""
  if (ms < 0) return { k: "late", txt: `Quá hạn${lab} · trễ ${durationText(ms)}` }
  const timed = !/^Hạn/.test(t.when) && !w
  const soon = timed ? ms <= 2 * 36e5 : ms <= 30 * 36e5
  return { k: soon ? "soon" : "ok", txt: `${soon ? "Sắp đến hạn" : "Đúng hạn"}${lab} · còn ${durationText(ms)}` }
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

/** P-ONB-09 Hộp ticket onboarding cho back-office (IT, Hành chính, C&B, L&D): nhận/từ chối, phân công, đánh done kết quả. */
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
    patch(tk.id, (x) => log({ ...x, oc: x.oc.map((o, j) => (j === i ? { ...o, done: { by: R.name, t: now(), res } } : o)) }, `đánh done: ${tk.oc[i].txt}${res ? " · " + res : ""}`))
    toast("Đã đánh done. HR thấy kết quả cập nhật.")
  }

  return (
    <Page>
      <PageHeader
        breadcrumb="Back-office › Hộp ticket"
        title="Hộp ticket onboarding"
        description={`${R.name} · ${R.title}. Ticket thực hiện từ các process onboarding: nhận hoặc từ chối, phân công trong phòng, đánh done kết quả cần đạt. Hạn và trạng thái do hệ thống tính.`}
        actions={
          roleKey === "hr" && (
            <Field label="Xem hộp của" htmlFor="bo-role" className="w-[220px]">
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
        <AiSuggestion label="Gợi ý của AI · cần xử lý trước" meta="Hạn do hệ thống tính từ kế hoạch onboarding. AI chỉ tóm tắt.">
          {late.length > 0 && `${late.length} ticket quá hạn: ${late.map((x) => `${x.step} (${x.proc.replace("Onboarding ", "")})`).join("; ")}. `}
          {soon.length > 0 && `${soon.length} ticket sắp đến hạn: ${soon.map((x) => x.step).join("; ")}.`}
        </AiSuggestion>
      )}
      <div className="flex flex-wrap items-center gap-3">
        <TabBar
          label="Hộp ticket"
          value={box}
          onChange={(v) => {
            setBox(v)
            setSel(null)
          }}
          tabs={[{ value: "mine" as const, label: "Của tôi" }, ...(R.lead ? [{ value: "dept" as const, label: `Của phòng ${R.dept}` }] : [])]}
        />
        <span className="flex-1" />
        <Segmented
          label="Lọc theo tình trạng"
          value={filt}
          onChange={(v) => {
            setFilt(v)
            setSel(null)
          }}
          options={(
            [
              ["need", "Cần phản hồi"],
              ["doing", "Đang làm"],
              ["done", "Đã xong"],
            ] as const
          ).map(([k, l]) => ({ value: k, label: `${l} · ${L.filter((x) => bucket(x) === k).length}` }))}
        />
      </div>
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-[380px_minmax(0,1fr)]">
        <div className="flex flex-col gap-2" role="list" aria-label="Danh sách ticket">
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
            <EmptyState icon={Inbox} title="Không có ticket">
              Không có ticket ở mục này.
            </EmptyState>
          )}
        </div>
        <section className="rounded-xl border border-stroke2 bg-bg1 p-4" aria-label="Chi tiết ticket">
          {!t ? (
            <EmptyState icon={Ticket} title="Chọn một ticket để xem chi tiết" />
          ) : (
            <TicketDetail
              t={t}
              R={R}
              asg={asg}
              setAsg={setAsg}
              onAccept={() => {
                patch(t.id, (x) => log({ ...x, st: "accepted", assignee: R.name }, "chấp nhận"))
                go("doing", t.id)
                toast('Đã chấp nhận. HR thấy chặng chuyển "Đã có người nhận".')
              }}
              onDecline={() => setModal({ kind: "decline", t })}
              onAssign={() => {
                patch(t.id, (x) => log({ ...x, st: "deptAssigned", assignee: asg }, `phân công ${asg}`))
                setBox(asg === R.name ? "mine" : "dept")
                go("doing", t.id)
                toast(`Đã phân công ${asg}. HR thấy "Đã phân công · ${asg}".`)
              }}
              onUpdate={() => setModal({ kind: "update", t })}
              onFinish={() => {
                patch(t.id, (x) => log({ ...x, st: "done" }, "hoàn thành ticket"))
                go("done", t.id)
                toast(`Đã hoàn thành ${t.id}.`)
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
            patch(tk.id, (x) => log({ ...x, st: "declined", assignee: R.name, reason: vals[0] }, `từ chối: ${vals[0]}`))
            go("done", tk.id)
            toast("Đã từ chối. HR được báo.", "info")
          } else if (modal.kind === "update") {
            patch(tk.id, (x) => log(x, `cập nhật: ${vals[0]}`))
            toast("Đã đăng cập nhật.", "info")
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
      {t.st === "declined" && <MessageBar intent="warning">Bạn đã từ chối: {t.reason}. HR đang chỉ định người khác.</MessageBar>}
      <KeyValue
        items={[
          ["Thời gian", t.when],
          ["Địa điểm", t.place],
          ["Gửi bởi", `${t.from} · ${t.created}`],
          [
            waiting(t) ? "Hạn chấp nhận" : "Hạn hoàn thành",
            <span key="d">
              {fmtDT(waiting(t) ? t.acceptDue : t.due)}
              {ts.k === "late" && <b className="text-err-fg"> · quá hạn</b>}
              {ts.k === "soon" && <b className="text-warn-fg"> · sắp đến hạn</b>}
            </span>,
          ],
          ["Người mới", `${t.people.length} người`],
        ]}
      />
      <div className="flex flex-wrap items-end gap-2">
        {t.st === "pending" && (
          <>
            <Button onClick={onAccept}>
              <Check />
              Chấp nhận
            </Button>
            <Button variant="outline" onClick={onDecline}>
              <X />
              Từ chối
            </Button>
          </>
        )}
        {t.st === "sent" && R.lead && (
          <>
            <Field label="Phân công cho" htmlFor="asg" className="w-[220px]">
              <NativeSelect id="asg" value={asg} onChange={(e) => setAsg(e.target.value)}>
                {R.members.map((m) => (
                  <option key={m}>{m}</option>
                ))}
              </NativeSelect>
            </Field>
            <Button onClick={onAssign}>
              <Users />
              Phân công
            </Button>
          </>
        )}
        {working && (mine || R.lead) && (
          <>
            <Button variant="outline" onClick={onUpdate}>
              <RefreshCw />
              Cập nhật tiến độ
            </Button>
            <Button onClick={onFinish} disabled={myOpen.length > 0} title={myOpen.length ? "Đánh done các kết quả của bạn trước" : undefined}>
              <Check />
              Hoàn thành ticket
            </Button>
          </>
        )}
      </div>
      {t.varLabel && (
        <AiSuggestion label="Gợi ý của AI · tóm tắt yêu cầu theo người">
          {Object.entries(groups)
            .map(([v, n]) => `${n} người: ${v}`)
            .join("; ")}
          . Hạn {fmtDT(t.due)}.
        </AiSuggestion>
      )}
      <div className="flex flex-col gap-1">
        <SectionLabel>Mô tả từ HR</SectionLabel>
        <div className="rounded-lg bg-bg2 p-3 whitespace-pre-line">{t.desc}</div>
      </div>
      {t.varLabel && (
        <div className="flex flex-col gap-1">
          <SectionLabel>{t.varLabel}</SectionLabel>
          <div className="overflow-x-auto rounded-lg border border-stroke2">
            <table className="w-full text-left" aria-label={t.varLabel}>
              <thead>
                <tr className="border-b border-stroke2 text-[12px] text-fg3">
                  <th className="h-9 px-3 font-semibold">Người mới</th>
                  <th className="h-9 px-3 font-semibold">Chức danh · phòng</th>
                  <th className="h-9 px-3 font-semibold">Yêu cầu</th>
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
            Kết quả cần đạt · {t.oc.filter((o) => o.done).length}/{t.oc.length}
          </SectionLabel>
          <span className="flex-1" />
          <span className="hrm-caption">Bên được giao, HR hoặc người mới đánh done; hệ thống ghi ai, lúc nào</span>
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
                      `Xong · ${o.done.by} · ${o.done.t}${o.done.res ? " · " + o.done.res : ""}`
                    ) : nh ? (
                      "Người mới tự xác nhận trên cổng"
                    ) : ts.k === "late" ? (
                      <b className="text-err-fg">Chưa xong · quá hạn</b>
                    ) : (
                      "Chưa xong"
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
        <SectionLabel>Lịch sử</SectionLabel>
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
    !modal ? [] : modal.kind === "asset" ? modal.t.people.map(() => "") : [modal.kind === "update" && modal.t.id === "TK-3988" ? "Đã nhận laptop từ kho lúc 11:50, đang cài phần mềm. Dự kiến bàn giao 08:30 sáng 18/11." : "", ""],
  )
  const [err, setErr] = React.useState<string[]>([])
  if (!modal) return null
  const t = modal.t
  const cfg = {
    decline: { title: "Từ chối ticket", desc: `${t.id} · ${t.step}. HR nhận thông báo ngay để chỉ định người khác.`, ok: "Từ chối", msg: "Nhập lý do từ chối." },
    update: { title: "Cập nhật tiến độ", desc: `${t.id} · ${t.step}. Cập nhật hiện cho HR và trên màn theo dõi chung.`, ok: "Đăng cập nhật", msg: "Nhập nội dung cập nhật." },
    asset: { title: "Ghi mã tài sản", desc: "Ticket cấp phát chỉ hoàn thành khi có đủ mã tài sản; kết quả ghi vào Sổ cấp phát của từng người.", ok: "Lưu và đánh done", msg: "Nhập mã tài sản." },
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
            <Field key={p.name} label={`${p.name} · mã tài sản`} htmlFor={`as${j}`} required error={err[j]}>
              <Input id={`as${j}`} placeholder="TS-xxxx" value={vals[j] ?? ""} onChange={(e) => set(j, e.target.value)} aria-invalid={!!err[j]} />
            </Field>
          ))
        ) : (
          <>
            <Field label={modal.kind === "decline" ? "Lý do" : "Nội dung"} htmlFor="tm-0" required error={err[0]}>
              <Textarea id="tm-0" value={vals[0] ?? ""} placeholder={modal.kind === "decline" ? "Ví dụ: nghỉ phép ngày 18/11" : ""} onChange={(e) => set(0, e.target.value)} aria-invalid={!!err[0]} />
            </Field>
            {modal.kind === "decline" && (
              <Field label="Gợi ý người thay (không bắt buộc)" htmlFor="tm-1">
                <Input id="tm-1" value={vals[1] ?? ""} onChange={(e) => set(1, e.target.value)} />
              </Field>
            )}
          </>
        )}
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Huỷ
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
