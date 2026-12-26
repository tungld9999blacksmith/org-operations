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
  draft: ["draft", Pencil, "Nháp, chưa gửi"],
  sent: ["pending", Clock, "Chờ người nhận"],
  accepted: ["approved", Check, "Đã nhận"],
  returned: ["returned", RotateCcw, "Bị trả lại"],
  ask: ["new", Info, "Người nhận hỏi lại"],
}
const ICON: Record<string, LucideIcon> = { clock: Clock, dot: Circle, check: Check }

/**
 * P-OFB-06 Cổng người nghỉ (UC-OFB-03/05/06/07): việc trước LWD, bàn giao, tài sản và tài khoản, clearance,
 * exit interview (không bắt buộc, BR-OFB-09), lịch ngày cuối, giấy tờ, quyết toán (số liệu do C&B tính, BR-OFB-10, 13).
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
    { t: "Xác nhận đã đọc lịch ngày làm việc cuối", done: !!ack, when: "hôm nay", act: "ack" },
    { t: `Lập và gửi danh mục bàn giao (${h.n - h.dr}/${h.n} đã gửi)`, done: h.dr === 0, when: "03/12", go: "handover" },
    { t: "Xử lý hạng mục bị trả lại hoặc được hỏi lại", done: h.rt === 0, when: "11/12", go: "handover" },
    { t: "Phản hồi lịch exit interview", done: !!exitDone, when: "04/12", go: "exit" },
    { t: "Hoàn ứng hoặc nộp chứng từ tạm ứng", done: !!refund || !debt, when: "10/12", go: "clear" },
    { t: "Cập nhật email cá nhân để nhận giấy tờ sau khi nghỉ", done: emailOk, when: "14/12", act: "email" },
    { t: `Chuẩn bị trước khi trả máy (${prep.filter((p) => p.d).length}/${prep.length})`, done: prep.every((p) => p.d), when: "14/12", go: "assets" },
    { t: "Trả thiết bị 10:00, thẻ và đồng phục 11:00", done: false, when: "15/12", go: "lastday" },
    { t: "Ký biên bản bàn giao, nhận quyết định 15:00", done: false, when: "15/12", go: "papers" },
    { t: "Xem bảng quyết toán, phản hồi nếu sai", done: false, when: "22/12", go: "settle" },
  ]
  const done = todos.filter((x) => x.done).length
  const first = todos.findIndex((x) => !x.done)
  const ret = ho.find((x) => x.st === "returned")
  const leftSug = HANDOVER_SUGGEST.filter((x) => !sugDone.has(x.name))
  const addSug = (name: string) => {
    const s = HANDOVER_SUGGEST.find((x) => x.name === name)!
    setHo((all) => [...all, { k: `h${all.length + 1}-${Date.now()}`, type: s.type, name: s.name, desc: s.desc, links: s.links, recv: "", st: "draft" }])
    setSugDone((x) => new Set(x).add(name))
    toast(`Đã thêm "${name}" vào danh mục (nháp).`, "info")
  }
  const act = (a: "ack" | "email") => {
    if (a === "ack") {
      setAck(now())
      toast("Đã ghi nhận. Phòng Nhân sự thấy bạn đã đọc lịch ngày cuối.")
    } else setModal("email")
  }

  const respond = (q: string): AssistantReply => {
    const n = normalize(q)
    const link = (label: string, v: View) => ({ label, onClick: () => go(v) })
    if (["luong", "thu nhap", "tro cap", "bao nhieu tien", "thue"].some((k) => n.includes(k)))
      return { text: "Con số lương và các khoản quyết toán do C&B tính theo hồ sơ của bạn. Mình không trả lời số thay C&B. Hạn thanh toán là 04/01/2027.", source: "BR-OFB-10, 13", actions: [link("Quyết toán, phép năm", "settle"), { label: "Gửi câu hỏi cho C&B · Hoàng Mỹ Linh", onClick: () => toast("Đã gửi câu hỏi cho C&B.") }] }
    if (/hang muc|danh muc|ban giao|con thieu/.test(n))
      return {
        text: `Danh mục bàn giao: ${h.n} hạng mục, ${h.acc} đã được nhận, ${h.dr} chưa gửi${h.rt ? `, ${h.rt} bị trả lại` : ""}.${leftSug.length ? `\nMình thấy ${leftSug.length} việc bạn đang giữ chưa có trong danh mục.` : ""}`,
        source: "Danh mục bàn giao · Jira, Teams, Outlook (dữ liệu bạn có quyền)",
        actions: [...leftSug.map((s) => ({ label: `Thêm "${s.name}"`, onClick: () => addSug(s.name) })), link("Mở bàn giao công việc", "handover")],
      }
    if (/cap quyen|tuan anh|tra lai|bao cao q4/.test(n))
      return {
        text: 'Nháp đề nghị gửi quản lý:\n\nGửi chị Trần Thị Bình,\nĐể bàn giao "Báo cáo nội bộ Q4" (REP-77) cho Nguyễn Tuấn Anh, em đề nghị chị duyệt cấp cho Tuấn Anh quyền đọc kho dữ liệu doanh thu trước 10/12/2026.\nEm cảm ơn chị.\nĐức',
        source: "Hạng mục bị trả lại · 17/11/2026",
        actions: [{ label: "Gửi cho quản lý · Trần Thị Bình", onClick: () => toast("Đã gửi cho Trần Thị Bình.") }],
      }
    if (/con phai lam|viec can lam|can lam gi|tiep theo/.test(n)) return { text: `Bạn còn ${todos.length - done} việc:\n${todos.filter((x) => !x.done).map((x) => `• ${x.t} · hạn ${x.when}`).join("\n")}`, source: "Việc cần làm của bạn", actions: [link("Trang chủ", "home")] }
    if (/ngay cuoi|lwd|may gio|tra may|tra the|lich/.test(n)) return { text: `Ngày làm việc cuối: Thứ Ba 15/12/2026.\n${LAST_DAY.map(([t, w]) => `${t} ${w}`).join("\n")}`, source: "Kế hoạch offboarding", actions: [link("Lịch ngày cuối", "lastday")] }
    if (/phep/.test(n)) return { text: "C&B tạm tính 4,5 ngày phép chưa nghỉ đến 15/12. Số chính thức có trong bảng quyết toán.", source: "Đầu vào quyết toán · C&B", actions: [link("Quyết toán, phép năm", "settle")] }
    if (/email|chuyen tiep/.test(n)) return { text: "Email công ty khoá 17:30 ngày 15/12. Quản lý đã đề nghị chuyển tiếp 30 ngày về hộp thư của quản lý (BR-OFB-07, có log). Bạn không giữ được hộp thư sau ngày cuối.", source: "Ticket khoá tài khoản · IT", actions: [link("Tài sản, tài khoản", "assets")] }
    if (/chia tay|thu/.test(n)) return { text: "Nháp thư chia tay team:\n\nChào cả nhà,\nNgày 15/12 là ngày làm việc cuối của mình. Các việc của mình đã bàn giao cho Châu và Tuấn Anh. Cảm ơn mọi người vì những năm làm việc cùng nhau.\nĐức", source: "Soạn nháp · bạn kiểm tra trước khi gửi" }
    return { text: "Mình chưa có thông tin chắc chắn cho câu hỏi này trong hồ sơ offboarding của bạn.", actions: [{ label: "Gửi câu hỏi cho Phòng Nhân sự · Mai Phương", onClick: () => toast("Đã gửi câu hỏi cho Phòng Nhân sự.") }] }
  }

  const back = (
    <button type="button" className="hrm-caption flex items-center gap-0.5 hover:underline" onClick={() => go("home")}>
      <ChevronLeft className="size-3.5" />
      Trang chủ
    </button>
  )
  const NAV: { go: View; icon: LucideIcon; t: string; d: string; s: React.ReactNode }[] = [
    { go: "handover", icon: Users, t: "Bàn giao công việc", d: "Danh mục, người nhận, xác nhận từng hạng mục", s: h.rt ? <StatusBadge tone="returned" icon={RotateCcw}>{h.rt} hạng mục cần xử lý</StatusBadge> : h.dr ? <StatusBadge tone="draft" icon={Pencil}>{h.dr} hạng mục chưa gửi</StatusBadge> : <StatusBadge tone="processing" icon={RefreshCw}>{h.acc}/{h.n} đã nhận</StatusBadge> },
    { go: "assets", icon: Box, t: "Tài sản, tài khoản", d: "Thiết bị, thẻ, vé xe, tài khoản cần trả hoặc khoá", s: <StatusBadge tone="pending" icon={Clock}>Trả 15/12 · chuẩn bị {prep.filter((p) => p.d).length}/{prep.length}</StatusBadge> },
    { go: "clear", icon: Shield, t: "Công nợ, cam kết", d: "Kế toán, L&D, Hành chính, IT xác nhận", s: refund ? <StatusBadge tone="pending" icon={Clock}>Chờ Kế toán xác nhận</StatusBadge> : debt ? <StatusBadge tone="returned" icon={AlertTriangle}>1 khoản tồn</StatusBadge> : <StatusBadge tone="processing" icon={RefreshCw}>Đang xác nhận</StatusBadge> },
    { go: "exit", icon: Pencil, t: "Exit interview", d: "Không bắt buộc · 11/12 14:00", s: exitDone ? <StatusBadge tone="done" icon={Check}>{exitMode === "no" ? "Đã từ chối" : "Đã phản hồi"}</StatusBadge> : <StatusBadge tone="new" icon={Clock}>Chờ bạn phản hồi</StatusBadge> },
    { go: "lastday", icon: CalendarDays, t: "Lịch ngày cuối", d: "15/12: trả máy, trả thẻ, ký giấy tờ, khoá tài khoản", s: <StatusBadge tone="processing" icon={CalendarDays}>Thứ Ba 15/12</StatusBadge> },
    { go: "papers", icon: FileText, t: "Giấy tờ nghỉ việc", d: "Quyết định, biên bản, sổ BHXH", s: <StatusBadge tone="pending" icon={Clock}>Ký 15/12 15:00</StatusBadge> },
    { go: "settle", icon: Clock, t: "Quyết toán, phép năm", d: "Đầu vào quyết toán, hạn thanh toán", s: <StatusBadge tone="draft" icon={Circle}>Sau ngày cuối</StatusBadge> },
    { go: "contacts", icon: User, t: "Người liên hệ", d: "HR, quản lý, người nhận, IT, Kế toán, C&B", s: <span className="hrm-caption">{LEAVER_CONTACTS.length} người</span> },
  ]

  let body: React.ReactNode
  if (view === "home")
    body = (
      <>
        <PageHeader title="Chào Đức, còn 19 ngày làm việc đến ngày cuối" description="Kỹ sư phần mềm · Phòng Phát triển phần mềm. Ngày làm việc cuối Thứ Ba 15/12/2026." />
        <AiSuggestion
          label="Gợi ý của AI · việc nên làm tiếp"
          applyLabel="Mở bàn giao"
          onApply={() => go("handover")}
        >
          {ret && `${ret.recv} trả lại hạng mục "${ret.name}": ${ret.reason} `}
          {h.dr > 0 && `Còn ${h.dr} hạng mục bàn giao chưa gửi. `}
          {`Mình tìm thấy ${leftSug.length} việc bạn đang giữ trên Jira, Teams, Outlook chưa có trong danh mục.`}
        </AiSuggestion>
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <Panel title="Việc cần làm" actions={<span className="hrm-caption">Còn {todos.length - done} việc</span>}>
            <div className="mb-3 flex items-center gap-3">
              <ProgressBar className="flex-1" value={Math.round((done / todos.length) * 100)} label={`${done} trên ${todos.length} việc xong`} />
              <span className="hrm-caption">{done}/{todos.length} việc xong</span>
            </div>
            <ul className="divide-y divide-stroke2">
              {todos.map((x, i) => (
                <li key={x.t} className="flex items-center gap-3 py-2">
                  <span className={cn("flex size-5 items-center justify-center rounded-full border", x.done ? "border-ok-fg bg-ok-fg text-white" : "border-stroke1")}>{x.done && <Check className="size-3" />}</span>
                  <div className="min-w-0 flex-1">
                    <div className={x.done ? "text-fg3 line-through" : ""}>{x.t}</div>
                    <div className="hrm-caption">{x.done ? "Đã xong" : `Hạn ${x.when}`}</div>
                  </div>
                  {!x.done &&
                    (x.act ? (
                      <Button variant={i === first ? "default" : "outline"} size="sm" onClick={() => act(x.act!)}>
                        {x.act === "ack" ? <Check /> : <Pencil />}
                        {x.act === "ack" ? "Xác nhận" : "Cập nhật"}
                      </Button>
                    ) : (
                      <Button variant="ghost" size="sm" onClick={() => go(x.go!)}>
                        Mở
                        <ChevronRight />
                      </Button>
                    ))}
                </li>
              ))}
            </ul>
          </Panel>
          <div className="flex flex-col gap-4">
            <Panel title="Ngày cuối · 15/12/2026">
              <KeyValue items={LAST_DAY.map(([t, w, where]) => [<span key={t} className="tabular-nums">{t}</span>, `${w} · ${where.split(" · ")[0]}`])} />
              {ack && <MessageBar intent="success" className="mt-2">Bạn đã xác nhận đã đọc lúc {ack}.</MessageBar>}
            </Panel>
            <Panel title="Người hỗ trợ bạn">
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
        <PageHeader breadcrumb={back} title="Bàn giao công việc" description="Lập danh mục, chọn người nhận cho từng hạng mục rồi gửi. Người nhận xác nhận, hỏi lại hoặc trả lại từng hạng mục. Hạn gửi 03/12, hạn nhận đủ 11/12." />
        <div className="flex items-center gap-3">
          <ProgressBar className="flex-1" value={(h.acc / h.n) * 100} label={`${h.acc} trên ${h.n} hạng mục đã nhận`} />
          <span className="hrm-caption">{h.acc}/{h.n} đã nhận · {h.dr} nháp · {h.rt} cần xử lý</span>
        </div>
        {leftSug.length > 0 && (
          <AiSuggestion label="Gợi ý của AI · việc bạn đang giữ chưa có trong danh mục" meta="Từ dữ liệu Jira, Teams, Outlook bạn có quyền xem. Bạn quyết định thêm hay không.">
            <ul className="flex flex-col gap-1.5">
              {leftSug.map((s) => (
                <li key={s.name} className="flex flex-wrap items-center gap-2">
                  <span className="flex-1"><b>{s.name}</b> · {s.desc} <span className="hrm-caption">({s.src})</span></span>
                  <Button variant="outline" size="sm" onClick={() => addSug(s.name)}><Plus />Thêm</Button>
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
                {x.desc ? <div>{x.desc}</div> : <div className="hrm-caption">Chưa có mô tả.</div>}
                <div className="flex flex-wrap items-center gap-1.5">
                  {x.links && <Tag icon={FileText}>{x.links}</Tag>}
                  <span className="hrm-caption">Người nhận: {x.recv || "chưa chọn"}</span>
                  {x.at && <span className="hrm-caption">· nhận lúc {x.at}</span>}
                </div>
                {x.st === "returned" && <MessageBar intent="warning">Lý do trả lại: {x.reason}</MessageBar>}
                {x.st !== "accepted" && x.st !== "sent" && (
                  <div className="flex gap-2">
                    <Button variant="outline" onClick={() => setEdit(x)}><Pencil />{x.st === "draft" ? "Sửa và gửi" : "Bổ sung và gửi lại"}</Button>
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
        <PageHeader breadcrumb={back} title="Tài sản, tài khoản" description="Theo Sổ cấp phát. Thiếu hoặc hỏng được ghi nhận và chuyển Kế toán; hệ thống không tự tính bồi thường." />
        <Panel title="Cần trả ngày 15/12" bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {ASSETS.map((a) => (
              <li key={a.n} className="flex flex-wrap items-center gap-3 px-4 py-2">
                <span className="flex-1"><b>{a.n}</b><span className="hrm-caption block">{a.code} · {a.where}</span></span>
                <span className="hrm-caption">Nhận: {a.to}</span>
              </li>
            ))}
          </ul>
        </Panel>
        <Panel title="Tài khoản sẽ khoá" bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {ACCOUNTS.map((a) => (
              <li key={a.n} className="px-4 py-2"><b>{a.n}</b><span className="hrm-caption block">{a.what}</span></li>
            ))}
          </ul>
        </Panel>
        <Panel title="Chuẩn bị trước khi trả máy">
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
        <PageHeader breadcrumb={back} title="Công nợ, cam kết (clearance)" description="Từng bộ phận xác nhận không còn khoản tồn, hoặc ghi khoản tồn kèm căn cứ. Bạn xem được khoản và căn cứ (BR-OFB-08)." />
        <Panel bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {clr.map((c) => (
              <li key={c.dept} className="flex flex-wrap items-start gap-3 px-4 py-3">
                <div className="min-w-0 flex-1">
                  <b>{c.dept}</b> <span className="hrm-caption">· {c.who}</span>
                  <div>{c.txt}</div>
                  {c.basis && <div className="hrm-caption">Căn cứ: {c.basis}</div>}
                  {c.at && <div className="hrm-caption">Ghi lúc {c.at}</div>}
                </div>
                {c.st === "debt" ? (
                  refund ? <StatusBadge tone="pending" icon={Clock}>Đã nộp chứng từ {refund}</StatusBadge> : (
                    <div className="flex items-center gap-2">
                      <StatusBadge tone="returned" icon={AlertTriangle}>Khoản tồn</StatusBadge>
                      <Button size="sm" onClick={() => setModal("refund")}><Send />Hoàn ứng, nộp chứng từ</Button>
                    </div>
                  )
                ) : c.st === "ok" ? <StatusBadge tone="done" icon={Check}>Không tồn</StatusBadge> : <StatusBadge tone="draft" icon={Clock}>Chờ xác nhận</StatusBadge>}
              </li>
            ))}
          </ul>
        </Panel>
      </>
    )
  else if (view === "exit")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Exit interview" description="Không bắt buộc. Từ chối không ảnh hưởng thủ tục nghỉ việc. Nội dung chỉ được tổng hợp ẩn danh (BR-OFB-09)." />
        <Panel>
          <form className="flex flex-col gap-3" onSubmit={(e) => { e.preventDefault(); setExitDone(now()); toast(exitMode === "no" ? "Đã ghi nhận bạn từ chối exit interview. Thủ tục không bị ảnh hưởng." : exitMode === "other" ? "Đã gửi đề xuất giờ khác cho Mai Phương." : "Đã xác nhận lịch exit interview.") }}>
            <Segmented label="Phản hồi lịch" value={exitMode} onChange={setExitMode} options={[{ value: "yes", label: "Tham gia" }, { value: "other", label: "Đề xuất giờ khác" }, { value: "no", label: "Từ chối" }]} />
            {exitMode === "yes" && <p>14:00–14:45, Thứ Sáu 11/12/2026 · Phòng Lan, tầng 3 Toà A.</p>}
            {exitMode === "other" && (
              <div className="grid grid-cols-2 gap-3">
                <Field label="Ngày" htmlFor="exD"><Input id="exD" type="date" defaultValue="2026-12-10" /></Field>
                <Field label="Giờ" htmlFor="exT"><Input id="exT" type="time" defaultValue="10:00" /></Field>
              </div>
            )}
            {exitMode === "no" && <p className="hrm-caption">Bạn vẫn có thể gửi khảo sát ngắn bên dưới nếu muốn, hoặc bỏ trống.</p>}
            <Field label="Góp ý cho công ty (không bắt buộc)" htmlFor="exN"><Textarea id="exN" /></Field>
            {exitDone && <MessageBar intent="success">Đã gửi lúc {exitDone}.</MessageBar>}
            <Button type="submit" className="self-end">Gửi phản hồi</Button>
          </form>
        </Panel>
      </>
    )
  else if (view === "lastday")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Lịch ngày cuối" description="Thứ Ba 15/12/2026. Đổi LWD thì lịch thu hồi và giờ khoá tài khoản đổi theo." />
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
        <PageHeader breadcrumb={back} title="Giấy tờ nghỉ việc" description="Bản điện tử gửi về email cá nhân của bạn sau khi phát hành." />
        <Panel bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {PAPERS.map(([n, note, tone, icon, label]) => (
              <li key={n} className="flex flex-wrap items-center gap-3 px-4 py-2">
                <span className="flex-1"><b>{n}</b><span className="hrm-caption block">{note}</span></span>
                <StatusBadge tone={tone as BadgeTone} icon={ICON[icon] ?? Circle}>{label}</StatusBadge>
              </li>
            ))}
            <li className="flex flex-wrap items-center gap-3 px-4 py-2">
              <span className="flex-1"><b>Giấy xác nhận quá trình công tác</b><span className="hrm-caption block">Cấp khi bạn yêu cầu</span></span>
              {workCert ? <StatusBadge tone="pending" icon={Clock}>Đã yêu cầu {workCert}</StatusBadge> : <Button variant="outline" size="sm" onClick={() => { setWorkCert(now().slice(0, 10)); toast("Đã gửi yêu cầu cho C&B.", "info") }}>Yêu cầu</Button>}
            </li>
          </ul>
        </Panel>
        <MessageBar intent="info">
          Email nhận giấy tờ: {email} · {emailOk ? "đã xác nhận" : "chưa xác nhận"}.{" "}
          <button type="button" className="text-sapphire-fg underline" onClick={() => setModal("email")}>Cập nhật</button>
        </MessageBar>
      </>
    )
  else if (view === "settle")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Quyết toán, phép năm" description="Số liệu do C&B tính theo hồ sơ của bạn; trợ lý không trả lời số thay C&B. Hạn thanh toán 04/01/2027 (LWD + 14 ngày làm việc, BR-OFB-10)." />
        <Panel bodyClassName="p-0">
          <table className="w-full text-left">
            <tbody>
              {(
                [
                  ["Công đến ngày làm việc cuối", "Tính sau 15/12", "Chấm công", "draft", Circle, "Chưa tính"],
                  ["Phép năm chưa nghỉ", "4,5 ngày", "C&B tính đến 15/12 theo quy chế nghỉ phép", "processing", RefreshCw, "Tạm tính"],
                  ["Khấu trừ tạm ứng", "3.000.000 đ", "Kế toán · TU-1123", refund ? "pending" : "returned", refund ? Clock : AlertTriangle, refund ? "Chờ Kế toán xác nhận chứng từ" : "Áp dụng nếu chưa hoàn ứng"],
                  ["Hạn thanh toán", "04/01/2027", "LWD + 14 ngày làm việc", "draft", CalendarDays, "Theo luật"],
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
        <Button variant="outline" className="self-start" onClick={() => setModal("dispute")}>Phản hồi sai lệch</Button>
      </>
    )
  else
    body = (
      <>
        <PageHeader breadcrumb={back} title="Người liên hệ" description="Hỏi đúng người cho từng loại việc." />
        <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
          {LEAVER_CONTACTS.map((c) => (
            <Panel key={c.k}>
              <div className="flex items-center gap-2"><Avatar name={c.name} /><span><b>{c.name}</b><span className="hrm-caption block">{c.role}</span></span></div>
              <div className="mt-2"><span className="hrm-caption">Hỏi khi cần:</span> {c.when}</div>
              <KeyValue className="mt-2" items={[["Điện thoại", c.phone], ["Email", c.mail]]} />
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
          title="Hỏi về nghỉ việc"
          subtitle="Trả lời từ hồ sơ offboarding của bạn"
          intro={`Chào Đức. Còn 19 ngày làm việc đến 15/12. Việc gần nhất: ${h.rt ? "xử lý 1 hạng mục bàn giao bị trả lại, " : ""}gửi ${h.dr} hạng mục còn nháp trước 03/12, nộp chứng từ tạm ứng trước 10/12. Bạn có thể hỏi hoặc nhờ mình soạn nháp.`}
          suggestions={["Gợi ý hạng mục bàn giao", "Tôi còn phải làm gì?", "Ngày cuối mấy giờ trả máy?", "Phép còn bao nhiêu?", "Có giữ email được không?", "Soạn thư chia tay team", "Lương tháng cuối bao nhiêu?"]}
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
          toast(`Đã gửi "${x.name}" cho ${x.recv}.`)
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
            toast("Đã cập nhật email cá nhân.")
          } else if (modal === "refund") {
            setRefund(now().slice(0, 10))
            toast("Đã gửi chứng từ cho Kế toán · Đỗ Thị Thanh.", "info")
          } else toast("Đã gửi C&B · Hoàng Mỹ Linh.", "info")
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
          <DialogDescription>Không ghi mật khẩu vào mô tả; dùng kho mật khẩu và ghi đường dẫn.</DialogDescription>
        </DialogHeader>
        <Field label="Mô tả, việc đang dở" htmlFor="ei-d" required error={err.desc}>
          <Textarea id="ei-d" value={x.desc} onChange={(e) => setX({ ...x, desc: e.target.value })} aria-invalid={!!err.desc} />
        </Field>
        <Field label="Liên kết, tài liệu" htmlFor="ei-l"><Input id="ei-l" value={x.links} onChange={(e) => setX({ ...x, links: e.target.value })} /></Field>
        <Field label="Người nhận" htmlFor="ei-r" required error={err.recv}>
          <NativeSelect id="ei-r" value={x.recv} onChange={(e) => setX({ ...x, recv: e.target.value })} aria-invalid={!!err.recv}>
            <option value="">Chọn người nhận</option>
            {RECEIVERS.map((r) => <option key={r}>{r}</option>)}
          </NativeSelect>
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Huỷ</Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!x.desc.trim()) e.desc = "Mô tả để người nhận hiểu việc."
              if (!x.recv) e.recv = "Chọn người nhận."
              setErr(e)
              if (!Object.keys(e).length) onSend(x)
            }}
          >
            <Send />
            Gửi người nhận
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

function SimpleDialog({ kind, email, onClose, onSubmit }: { kind: "email" | "refund" | "dispute" | null; email: string; onClose: () => void; onSubmit: (v: string) => void }) {
  const [v, setV] = React.useState(kind === "email" ? email : kind === "refund" ? "Chứng từ công tác Đà Nẵng 03–05/10/2026, tổng 2.850.000 đ; hoàn 150.000 đ chuyển khoản." : "")
  const [err, setErr] = React.useState("")
  if (!kind) return null
  const cfg = {
    email: { t: "Email cá nhân", d: "Nhận giấy tờ, bảng quyết toán sau khi nghỉ.", l: "Email", ok: "Lưu" },
    refund: { t: "Hoàn ứng, nộp chứng từ", d: "Kế toán xác nhận chứng từ rồi cập nhật khoản tồn.", l: "Nội dung, chứng từ", ok: "Gửi Kế toán" },
    dispute: { t: "Phản hồi sai lệch quyết toán", d: "C&B kiểm tra và trả lời trên cổng, qua email.", l: "Khoản và lý do", ok: "Gửi C&B" },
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
        {kind === "refund" && <div className="hrm-caption flex items-center gap-1"><Sparkles className="size-3" />Tải ảnh chứng từ ở bước tiếp theo (prototype bỏ qua).</div>}
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Huỷ</Button>
          <Button
            onClick={() => {
              if (kind === "email" ? !/^\S+@\S+\.\S+$/.test(v.trim()) : !v.trim()) return setErr(kind === "email" ? "Nhập email hợp lệ." : "Nhập nội dung.")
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
