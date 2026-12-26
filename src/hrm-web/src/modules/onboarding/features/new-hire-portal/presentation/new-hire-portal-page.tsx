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
  chua: ["draft", Circle, "Chưa nộp"],
  nop: ["pending", Clock, "Đang kiểm tra"],
  doc: ["processing", RefreshCw, "Đang đọc thông tin"],
  xem: ["returned", Pencil, "Cần bạn kiểm tra"],
  no: ["new", Clock, "Bổ sung sau"],
  ok: ["approved", Check, "Đã chấp nhận"],
}
const p2 = (n: number) => String(n).padStart(2, "0")
const hm = (d: Date) => `${p2(d.getHours())}:${p2(d.getMinutes())}`
const NOW = PORTAL_CLOCK
const leftTxt = (d: Date) => {
  const m = Math.round((d.getTime() - NOW.getTime()) / 6e4)
  const h = Math.floor(m / 60)
  return h ? `${h} giờ ${m % 60} phút` : `${m} phút`
}
const nextStep = () => AGENDA.find((a) => a.at > NOW)

/**
 * P-ONB-12…18 Cổng người mới (UC-ONB-04/05/06): việc tiếp theo (code chọn từ lịch HR, AI chỉ diễn đạt), việc cần làm,
 * nộp hồ sơ có OCR, policy, lịch, người liên hệ, trợ lý trả lời từ dữ liệu onboarding (lương/BHXH chuyển C&B).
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
    { t: "Đồng ý xử lý dữ liệu cá nhân", done: true, when: "11/11" },
    { t: "Nộp bản mềm hồ sơ", done: true, when: "13/11", go: "docs" as View },
    { t: "Khai thông tin cá nhân bổ sung", done: true, when: "13/11", go: "info" as View },
    { t: "Xác nhận đã đọc thông tin ngày đầu", done: !!ack, when: "hôm nay", act: "ack" },
    { t: "Mang bản gốc CCCD, bằng đại học đến đối chiếu", done: false, when: "18/11", go: "week" as View },
    { t: "Ký hợp đồng và cam kết bảo mật", done: false, when: "18/11", go: "contract" as View },
    { t: `Đọc và xác nhận policy, nội quy (${polN}/6)`, done: polN === 6, when: "23/11", go: "policy" as View },
    { t: "Làm bài thu hoạch định hướng", done: false, when: "25/11", go: "quiz" as View },
    { t: "Bổ sung giấy khai sinh", done: docs.find((d) => d.k === "ks")!.st !== "no", when: "18/12", go: "docs" as View },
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
  const escAct = (k: "cb" | "hr") => ({ label: `Gửi câu hỏi cho ${k === "cb" ? "C&B · Lê Thanh Mai" : "Phòng Nhân sự · Mai Phương"}`, onClick: () => {
      toast(`Đã gửi câu hỏi cho ${k === "cb" ? "C&B" : "Phòng Nhân sự"}.`)
      return `Đã gửi lúc ${now()}. Bạn sẽ nhận trả lời trong mục Trao đổi và qua email.`
    } })
  const respond = (q: string): AssistantReply => {
    const n = normalize(q)
    if (["luong", "thu nhap", "phu cap", "thuong", "bao hiem", "bhxh", "thue"].some((k) => n.includes(k)))
      return { text: "Câu hỏi về lương, bảo hiểm, thuế cần C&B trả lời theo hồ sơ của bạn. Mình không trả lời thay để tránh sai.", actions: [link("Người liên hệ (C&B)", "contacts"), escAct("cb")] }
    const ns = nextStep()
    const intents: { k: string[]; a: () => string; src: string; go: [string, View][]; esc?: "cb" }[] = [
      { k: ["may gio", "gio nao", "co mat", "ngay dau", "ngay mai", "dia diem", "o dau den", "den dau"], a: () => `Ngày đầu của bạn là ${KEY_INFO.time}.\nCó mặt tại ${KEY_INFO.place}. Người đón: ${KEY_INFO.meet}.\nSau đó 09:00 là buổi định hướng ở Phòng Sen, tầng 3.`, src: SRC_KEY, go: [["Lịch ngày đầu và lộ trình", "week"]] },
      { k: ["gui xe", "xe may", "o to", "bai xe", "do xe", "ve xe"], a: () => `Gửi xe: ${KEY_INFO.park}\nVé tháng được đăng ký theo biển số bạn đã khai (${info.plate || "chưa khai"}).`, src: SRC_KEY, go: [["Thông tin cá nhân (biển số xe)", "info"]] },
      { k: ["mang gi", "mang theo", "giay to", "ban goc", "can chuan bi", "chuan bi gi"], a: () => `Ngày 18/11 bạn mang ${KEY_INFO.bring.toLowerCase()}. HR đối chiếu xong sẽ trả lại ngay; công ty không giữ bản gốc.\nGiấy khai sinh bạn đã chọn bổ sung sau, hạn 18/12/2026.`, src: `${SRC_KEY} · Danh mục hồ sơ`, go: [["Nộp hồ sơ", "docs"]] },
      { k: ["laptop", "may tinh", "tai khoan", "email", "wifi", "mat khau"], a: () => "Bạn không cần mang laptop cá nhân. IT đang chuẩn bị máy và tài khoản email công ty, bàn giao lúc 11:00 ngày 18/11; bạn đổi mật khẩu lần đầu khi nhận máy.\nCần hỗ trợ: IT Helpdesk, máy lẻ 1900.", src: "Lịch ngày đầu · Người liên hệ", go: [["Người liên hệ", "contacts"]] },
      { k: ["lien he", "hoi ai", "so dien thoai", "sdt", "goi ai", "buddy", "quan ly", "nguoi don"], a: () => `Người bạn có thể liên hệ:\n• Giấy tờ, ngày đầu: ${contactLine("hr")}\n• Công việc: ${contactLine("ql")}\n• Việc hằng ngày: ${contactLine("bd")}\n• Máy, tài khoản: IT Helpdesk · máy lẻ 1900`, src: "Danh sách người liên hệ", go: [["Xem tất cả người liên hệ", "contacts"]] },
      { k: ["hop dong", "ky", "thu viec"], a: () => "Bạn ký hợp đồng thử việc 60 ngày (18/11/2026 – 16/01/2027) và cam kết bảo mật lúc 13:30 ngày 18/11, cùng Phòng Nhân sự. Bạn đọc toàn văn hợp đồng tại buổi ký.", src: "Hợp đồng và giấy tờ cần ký", go: [["Hợp đồng", "contract"]] },
      { k: ["con phai lam", "viec can lam", "can lam gi", "lam gi tiep", "con thieu"], a: () => { const T = todos.filter((x) => !x.done); return `Bạn còn ${T.length} việc:\n${T.map((x) => `• ${x.t} · hạn ${x.when}`).join("\n")}` }, src: "Việc cần làm của bạn", go: [["Trang chủ · việc cần làm", "home"]] },
      { k: ["policy", "noi quy", "quy che", "van ban"], a: () => `Bạn cần đọc và xác nhận 6 văn bản trước 23/11/2026. Đã xác nhận ${polN}/6.`, src: "Policy, nội quy", go: [["Đọc policy, nội quy", "policy"]] },
      { k: ["dong phuc", "trang phuc", "mac gi", "ao"], a: () => `Trang phục ngày đầu: ${KEY_INFO.dress.toLowerCase()}. Đồng phục size ${info.size} được phát ngày 18/11 theo size bạn đã khai.`, src: SRC_KEY, go: [["Đổi size đồng phục", "info"]] },
      { k: ["bai thu hoach", "bai test", "kiem tra"], a: () => "Bài thu hoạch gồm 10 câu, mở lúc 11:30 ngày 18/11 sau buổi định hướng. Cần đạt 80%, được làm lại tối đa 2 lần, hạn 25/11/2026.", src: "Bài thu hoạch định hướng", go: [["Bài thu hoạch", "quiz"]] },
      { k: ["an trua", "an com", "can tin", "canteen"], a: () => "Ngày đầu bạn ăn trưa cùng team lúc 12:00 ở căng tin tầng 2, Toà A.", src: "Lịch ngày đầu", go: [["Lịch ngày đầu", "week"]] },
      { k: ["phep", "nghi phep", "xin nghi"], a: () => "Chính sách chung: 12 ngày phép năm, xin nghỉ qua ticket trên ứng dụng và quản lý duyệt. Số ngày phép cụ thể của bạn trong thời gian thử việc do C&B xác nhận.", src: "Chính sách nghỉ phép", go: [["Chính sách nghỉ phép", "policy"]], esc: "cb" },
      {
        k: ["tiep theo", "ke tiep", "gap ai", "di dau", "lam gi truoc"],
        a: () => {
          if (!ns) return "Bạn đã xong lịch ngày đầu."
          const after = AGENDA[AGENDA.indexOf(ns) + 1]
          return `Việc tiếp theo: ${hm(ns.at)} ${WEEKDAY_LONG[ns.at.getDay()]} ${p2(ns.at.getDate())}/${p2(ns.at.getMonth() + 1)} (còn ${leftTxt(ns.at)}).\nỞ đâu: ${ns.where}.\nGặp: ${ns.who}.\nLàm gì: ${ns.what}.\nMang theo: ${ns.bring}.${after ? `\nSau đó ${hm(after.at)}: ${after.what}.` : ""}`
        },
        src: "Lịch onboarding do Phòng Nhân sự lập",
        go: [["Lịch ngày đầu", "week"]],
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
    return { text: "Mình chưa có thông tin chắc chắn cho câu hỏi này trong dữ liệu onboarding của bạn.", actions: [escAct("hr")] }
  }

  const back = (
    <button type="button" className="hrm-caption flex items-center gap-0.5 hover:underline" onClick={() => go("home")}>
      <ChevronLeft className="size-3.5" />
      Trang chủ
    </button>
  )
  const NAV: { go: View; icon: LucideIcon; t: string; d: string; locked?: boolean; s: React.ReactNode }[] = [
    { go: "docs", icon: FileText, t: "Nộp hồ sơ", d: "Tải giấy tờ, kiểm tra thông tin hệ thống đọc được", s: docs.some((d) => d.st === "xem") ? <StatusBadge tone="returned" icon={Pencil}>Cần bạn kiểm tra</StatusBadge> : <StatusBadge tone="processing" icon={RefreshCw}>{docs.filter((d) => d.st === "ok" || d.st === "nop").length}/{docs.length} đã nộp</StatusBadge> },
    { go: "info", icon: User, t: "Thông tin cá nhân", d: "Liên hệ khẩn cấp, size đồng phục, biển số xe", s: <StatusBadge tone="done" icon={Check}>Đã khai</StatusBadge> },
    { go: "policy", icon: Shield, t: "Policy, nội quy", d: "Đọc và xác nhận 6 văn bản", s: polN === 6 ? <StatusBadge tone="done" icon={Check}>Đã xác nhận đủ</StatusBadge> : <StatusBadge tone="pending" icon={Clock}>{polN}/6 · hạn 23/11</StatusBadge> },
    { go: "week", icon: CalendarDays, t: "Lịch ngày đầu và lộ trình", d: "Lịch 18/11, tuần đầu, mục tiêu 30-60-90", s: <StatusBadge tone="processing" icon={CalendarDays}>Ngày đầu 18/11</StatusBadge> },
    { go: "journey", icon: Filter, t: "Hành trình onboarding", d: "6 giai đoạn, bạn đang ở đâu", s: <StatusBadge tone="processing" icon={RefreshCw}>Giai đoạn 2/6</StatusBadge> },
    { go: "contacts", icon: Users, t: "Người liên hệ", d: "HR, quản lý, buddy, IT, C&B, lễ tân", s: <span className="hrm-caption">{CONTACTS.length} người</span> },
    { go: "contract", icon: Pencil, t: "Hợp đồng", d: "Giấy tờ sẽ ký ngày 18/11", s: <StatusBadge tone="pending" icon={Clock}>Ký ngày 18/11</StatusBadge> },
    { go: "quiz", icon: Check, t: "Bài thu hoạch", d: "Sau buổi định hướng", locked: true, s: <StatusBadge tone="new" icon={Lock}>Mở 18/11 11:30</StatusBadge> },
  ]
  const ns = nextStep()
  const after = ns ? AGENDA[AGENDA.indexOf(ns) + 1] : undefined
  const done = todos.filter((x) => x.done).length
  const todoTime = (x: (typeof todos)[number]) => {
    if (x.done) return "Đã xong"
    if (x.when === "hôm nay") return <b className="text-warn-fg">Đến hạn hôm nay</b>
    const [d, m] = x.when.split("/").map(Number)
    return new Date(2026, m - 1, d, 23, 59) < NOW ? <b className="text-err-fg">Quá hạn · hạn {x.when}</b> : `Hạn ${x.when}`
  }

  let body: React.ReactNode
  if (view === "home")
    body = (
      <>
        <section className="flex flex-wrap items-center gap-4 rounded-xl border border-stroke2 bg-bg1 p-5" aria-labelledby="h-home">
          <div className="flex min-w-[260px] flex-1 flex-col gap-2">
            <h1 id="h-home" className="hrm-title2">
              Chào Trang, ngày mai là ngày đầu tiên của bạn
            </h1>
            <p className="text-fg2">Chuyên viên tuyển dụng · Phòng Nhân sự · Hà Nội. Dưới đây là những việc bạn cần làm và mọi thông tin cho ngày đầu.</p>
            <div className="flex items-center gap-3">
              <ProgressBar className="max-w-[360px] flex-1" value={Math.round((done / todos.length) * 100)} label={`${done} trên ${todos.length} việc xong`} />
              <span className="hrm-caption tabular-nums">
                {done}/{todos.length} việc xong · {Math.round((done / todos.length) * 100)}%
              </span>
            </div>
          </div>
          <div className="flex flex-col items-center rounded-xl bg-bg2 px-6 py-3" aria-label="Còn 1 ngày đến ngày đầu tiên">
            <b className="hrm-title2 tabular-nums">1</b>
            <span className="hrm-caption">ngày nữa · 18/11/2026</span>
          </div>
        </section>
        {ns && (
          <section className="grid grid-cols-1 gap-4 rounded-xl border border-brand-stroke2 bg-brand-bg2 p-4 md:grid-cols-[160px_minmax(0,1fr)_auto]" aria-labelledby="h-next">
            <div className="flex flex-col">
              <span className="hrm-caption">{ns.at.getDate() === NOW.getDate() ? "Hôm nay" : "Ngày mai"}</span>
              <b className="hrm-title2 tabular-nums">{hm(ns.at)}</b>
              <span className="hrm-caption">
                {WEEKDAY_LONG[ns.at.getDay()]} {p2(ns.at.getDate())}/{p2(ns.at.getMonth() + 1)} · còn {leftTxt(ns.at)}
              </span>
            </div>
            <div className="min-w-0">
              <div className="flex items-center gap-1 text-[12px] font-semibold text-sapphire-fg">
                <Sparkles className="size-3.5" />
                Việc tiếp theo của bạn
              </div>
              <h2 id="h-next" className="hrm-subtitle1 mb-1">
                {ns.what}
              </h2>
              <KeyValue items={[["Ở đâu", ns.where], ["Gặp ai", ns.who], ["Mang theo", ns.bring], ["Đến", ns.end]]} />
              {after && (
                <div className="hrm-caption mt-1">
                  Sau đó: {hm(after.at)} · {after.what} · {after.where}
                </div>
              )}
              <div className="hrm-caption mt-1">Lịch do Phòng Nhân sự lập. Bạn được nhắc trước 1 giờ.</div>
            </div>
            <div className="flex flex-col gap-2">
              <Button onClick={() => go("week")}>
                <CalendarDays />
                Cả lịch ngày đầu
              </Button>
              <Button variant="outline" onClick={() => openChat("Việc tiếp theo của tôi là gì?")}>
                <Sparkles className="text-sapphire-fg" />
                Hỏi trợ lý
              </Button>
            </div>
          </section>
        )}
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <div className="flex min-w-0 flex-col gap-4">
          <Panel title="Việc cần làm" actions={<span className="hrm-caption">Còn {todos.length - done} việc</span>}>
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
                          toast("Đã ghi nhận. Phòng Nhân sự sẽ thấy bạn đã đọc thông tin ngày đầu.")
                        }}
                      >
                        <Check />
                        Xác nhận
                      </Button>
                    ) : (
                      x.go && (
                        <Button variant="ghost" onClick={() => go(x.go!)}>
                          Mở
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
              Đi tới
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
            <Panel title="Thông tin ngày đầu" className="border-l-4 border-l-brand">
              <KeyValue
                items={[
                  ["Có mặt", <b key="t">{KEY_INFO.time}</b>],
                  ["Địa điểm", KEY_INFO.place],
                  ["Người đón", KEY_INFO.meet],
                  ["Gửi xe", KEY_INFO.park],
                  ["Mang theo", KEY_INFO.bring],
                  ["Trang phục", KEY_INFO.dress],
                ]}
              />
              <div className="hrm-caption mt-2">Phiên bản 2 · Phòng Nhân sự cập nhật 16/11/2026 15:10</div>
              {ack && <MessageBar intent="success" className="mt-2">Bạn đã xác nhận đã đọc lúc {ack}.</MessageBar>}
            </Panel>
            <Panel
              title="Người liên hệ"
              actions={
                <button type="button" className="text-sapphire-fg hover:underline" onClick={() => go("contacts")}>
                  Xem tất cả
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
        <PageHeader breadcrumb={back} title="Đọc và xác nhận policy, nội quy" description="Mở từng văn bản, đọc xong rồi xác nhận. Hạn 23/11/2026." />
        <div className="flex items-center gap-3">
          <ProgressBar className="flex-1" value={(polN / 6) * 100} label={`${polN} trên 6 văn bản`} />
          <span className="hrm-caption">{polN}/6 văn bản đã xác nhận</span>
        </div>
        <Panel bodyClassName="p-0">
          <ul className="divide-y divide-stroke2">
            {pol.map((p, i) => (
              <li key={p.name} className="flex items-center gap-3 px-4 py-2">
                <div className="flex-1">
                  <div className="font-semibold">{p.name}</div>
                  <div className="hrm-caption">{p.ok ? `Đã xác nhận ${p.ok}` : p.opened ? "Đã mở, chưa xác nhận" : "Chưa mở"}</div>
                </div>
                {p.ok ? (
                  <StatusBadge tone="done" icon={Check}>
                    Đã đọc và hiểu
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
                    Mở văn bản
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
        <PageHeader breadcrumb={back} title="Lịch ngày đầu và lộ trình" description="Do quản lý Lê Hồng Nhung lập ngày 16/11/2026." />
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <div className="flex min-w-0 flex-col gap-4">
            <Panel title="Ngày đầu · Thứ Tư 18/11/2026" bodyClassName="p-0">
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
                          {a.what} {a === ns && <span className="hrm-caption">· việc tiếp theo</span>}
                        </div>
                        <div className="hrm-caption">
                          {a.where} · {a.who}
                          {a.bring !== "—" && ` · mang theo: ${a.bring}`}
                        </div>
                      </div>
                    </li>
                  ))}
              </ol>
            </Panel>
            <Panel title="Tuần đầu" bodyClassName="p-0">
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
            <Panel title="Mục tiêu 30-60-90 ngày">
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
                  <div className="hrm-caption">Buddy của bạn · Chuyên viên tuyển dụng</div>
                  <p className="mt-1.5">Hỏi Hà mọi việc hằng ngày: công cụ, cách làm, đầu mối.</p>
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
        <PageHeader breadcrumb={back} title="Hành trình onboarding" description="6 giai đoạn từ khi nhận offer đến khi hoàn tất hội nhập." />
        <Panel>
          <ol className="flex flex-col gap-4">
            {JOURNEY.map(([name, date, desc, st]) => (
              <li key={name} className="flex gap-3">
                <span className={cn("mt-0.5 flex size-6 shrink-0 items-center justify-center rounded-full border", st === "done" ? "border-ok-fg bg-ok-fg text-white" : st === "cur" ? "border-brand bg-brand text-white" : "border-stroke1")}>
                  {st === "done" && <Check className="size-3.5" />}
                </span>
                <div>
                  <div className="font-semibold">
                    {name} {st === "cur" && <span className="hrm-caption">· bạn đang ở đây</span>}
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
        <PageHeader breadcrumb={back} title="Người liên hệ" description="Chọn đúng người theo việc bạn cần hỏi." />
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
                  <span className="hrm-caption">Hỏi khi cần:</span> {c.when}
                </div>
                <KeyValue items={[["Điện thoại", c.phone], ["Email", c.mail]]} />
                <Button
                  variant="outline"
                  className="self-start"
                  onClick={async () => {
                    try {
                      await navigator.clipboard.writeText(c.phone)
                      toast(`Đã sao chép ${c.phone}.`, "info")
                    } catch {
                      toast(`Không sao chép được. Số: ${c.phone}`, "info")
                    }
                  }}
                >
                  <Copy />
                  Sao chép số
                </Button>
              </div>
            </Panel>
          ))}
        </div>
      </>
    )
  else if (view === "info") body = <InfoView back={back} value={info} onCancel={() => go("home")} onSaved={(x) => { setInfo(x); toast("Đã lưu thông tin. Hành chính dùng size áo và biển số xe để chuẩn bị cho bạn."); go("home") }} />
  else if (view === "contract")
    body = (
      <>
        <PageHeader breadcrumb={back} title="Hợp đồng và giấy tờ cần ký" description="Bạn ký trực tiếp cùng Phòng Nhân sự lúc 13:30 ngày 18/11/2026." />
        <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <Panel title="Giấy tờ sẽ ký" bodyClassName="p-0">
            <ul className="divide-y divide-stroke2">
              {(
                [
                  ["Hợp đồng thử việc", "60 ngày · 18/11/2026 – 16/01/2027 · Hà Nội", false],
                  ["Cam kết bảo mật thông tin", "Áp dụng cho dữ liệu ứng viên và nhân sự", false],
                  ["Xác nhận đã đọc nội quy lao động", "Đọc trước trên cổng ở mục policy, nội quy", true],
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
                      Đọc nội quy
                    </Button>
                  ) : (
                    <StatusBadge tone="pending" icon={Clock}>
                      Ký ngày 18/11
                    </StatusBadge>
                  )}
                </li>
              ))}
            </ul>
          </Panel>
          <Panel title="Trước khi ký">
            <div className="flex flex-col items-start gap-3">
              <p>Bạn sẽ đọc toàn văn hợp đồng tại buổi ký. Mức lương và phụ cấp ghi trong hợp đồng giấy, không hiển thị trên cổng.</p>
              <p className="hrm-caption">Câu hỏi về lương, bảo hiểm, thuế: liên hệ C&B · Lê Thanh Mai.</p>
              <Button variant="outline" onClick={() => go("contacts")}>
                Xem người liên hệ
              </Button>
            </div>
          </Panel>
        </div>
      </>
    )
  else
    body = (
      <>
        <PageHeader breadcrumb={back} title="Bài thu hoạch định hướng" />
        <Panel>
          <EmptyState icon={Lock} title="Mở sau buổi định hướng">
            <p className="max-w-[52ch]">Bài gồm 10 câu, mở lúc 11:30 ngày 18/11/2026 sau buổi định hướng. Cần đạt 80%, được làm lại tối đa 2 lần. Hạn 25/11/2026.</p>
            <Button disabled className="mt-3">
              Làm bài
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
          Hỏi về onboarding
        </Button>
      )}
      {/* Kept mounted while closed so the conversation is not lost. */}
      <section
        role="dialog"
        aria-label="Hỏi về onboarding"
        hidden={!chatOpen}
        onKeyDown={(e) => e.key === "Escape" && closeChat()}
        className={cn(
          "fixed right-4 bottom-4 z-40 h-[min(620px,calc(100dvh-88px))] w-[min(400px,calc(100vw-2rem))] flex-col overflow-hidden rounded-xl border border-stroke2 bg-bg1 shadow-sh16",
          chatOpen && "flex",
        )}
      >
        <header className="flex items-start gap-2 border-b border-stroke2 py-3 pr-2 pl-4">
          <div className="min-w-0 flex-1">
            <div className="font-semibold">Hỏi về onboarding</div>
            <div className="hrm-caption">Trả lời từ thông tin onboarding của bạn. AI có thể sai; việc cần quyết định sẽ chuyển cho Phòng Nhân sự.</div>
          </div>
          <Button variant="ghost" size="icon-lg" aria-label="Đóng cửa sổ chat" onClick={closeChat}>
            <X />
          </Button>
        </header>
        <AssistantChat
          ref={chat}
          bare
          className="flex-1"
          title="Hỏi về onboarding"
          intro="Chào Trang. Bạn có thể hỏi về ngày đầu, giấy tờ, gửi xe, người liên hệ hoặc việc còn phải làm. Mình trả lời từ thông tin onboarding của bạn và dẫn tới đúng màn cần dùng."
          suggestions={SUGGESTIONS}
          respond={respond}
          placeholder="Ví dụ: ngày mai gửi xe ở đâu?"
        />
      </section>
      <Dialog open={openPol !== null} onOpenChange={(o) => !o && setOpenPol(null)}>
        {openPol !== null && <PolicyDialogBody p={pol[openPol]} onClose={() => setOpenPol(null)} onOk={() => { const at = now(); setPol((x) => x.map((y, j) => (j === openPol ? { ...y, ok: at } : y))); toast(`Đã xác nhận "${pol[openPol].name}".`); setOpenPol(null) }} />}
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
        <DialogDescription>Bản tóm tắt cho prototype · văn bản đầy đủ do Phòng Nhân sự cung cấp</DialogDescription>
      </DialogHeader>
      <ul className="flex list-disc flex-col gap-1.5 pl-5">
        {p.body.map((l) => (
          <li key={l}>{l}</li>
        ))}
      </ul>
      <label className="flex items-center gap-2">
        <Checkbox checked={read} onChange={(e) => setRead(e.target.checked)} />
        Tôi đã đọc và hiểu văn bản này
      </label>
      <DialogFooter>
        <Button variant="ghost" onClick={onClose}>
          Đóng
        </Button>
        <Button disabled={!read} onClick={onOk}>
          Xác nhận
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
      <PageHeader breadcrumb={back} title="Nộp hồ sơ" description="Chụp rõ, đủ 4 góc, không loá. Hệ thống đọc thông tin để bạn kiểm tra, không phải gõ lại. Phòng Nhân sự xác nhận sau." />
      <MessageBar intent="info">
        Bạn đã đồng ý xử lý dữ liệu cá nhân lúc 11/11/2026 20:14. Ảnh giấy tờ chỉ bạn, Phòng Nhân sự và C&B (khi cần) xem được. Công ty không giữ bản gốc giấy tờ của bạn.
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
                      {d.st === "no" || d.st === "chua" ? "Tải lên" : "Tải lại"}
                      <input
                        type="file"
                        accept="image/*,.pdf"
                        className="sr-only"
                        onChange={(e) => {
                          const f = e.target.files?.[0]
                          if (!f) return
                          patch(d.k, { st: "doc", note: `Tệp ${f.name} · đang đọc thông tin` })
                          window.setTimeout(() => {
                            if (OCR[d.k]) {
                              setVals(Object.fromEntries(OCR[d.k].map((o, i) => [`${d.k}-${i}`, o[1]])))
                              patch(d.k, { st: "xem", note: "Kiểm tra thông tin hệ thống đọc được rồi gửi" })
                            } else patch(d.k, { st: "nop", note: `Đã nộp ${now().slice(0, 10)} · đang kiểm tra` })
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
                      Thông tin hệ thống đọc được · kiểm tra và sửa nếu sai
                    </div>
                    {OCR[d.k].map((o, i) => {
                      const id = `${d.k}-${i}`
                      const low = o[2] < 85
                      return (
                        <Field key={id} label={o[0]} htmlFor={`o-${id}`} hint={low && o[3] && !vals[id] ? `Có thể là "${o[3]}"` : undefined} error={bad === id ? "Điền trường này trước khi gửi." : undefined}>
                          <div className="flex gap-2">
                            <Input id={`o-${id}`} value={vals[id] ?? ""} placeholder={low ? "Chưa đọc rõ, bạn điền giúp" : ""} aria-invalid={bad === id} onChange={(e) => setVals((v) => ({ ...v, [id]: e.target.value }))} />
                            {low && o[3] && !vals[id] && (
                              <Button variant="outline" onClick={() => setVals((v) => ({ ...v, [id]: o[3]! }))}>
                                Dùng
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
                          return toast("Điền các trường còn trống trước khi gửi.", "info")
                        }
                        setBad(null)
                        patch(d.k, { st: "nop", note: `Đã nộp ${now()} · Phòng Nhân sự đang kiểm tra` })
                        toast(`Đã gửi ${d.name.toLowerCase()} cho Phòng Nhân sự.`)
                      }}
                    >
                      <Check />
                      Gửi cho Phòng Nhân sự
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
      <PageHeader breadcrumb={back} title="Thông tin cá nhân bổ sung" description="Dùng để làm thẻ, cấp đồng phục, đăng ký gửi xe và liên hệ khi khẩn cấp." />
      <Panel>
        <form
          className="flex flex-col gap-4"
          noValidate
          onSubmit={(e) => {
            e.preventDefault()
            const x: Partial<PersonalInfo> = {}
            if (!f.eName.trim()) x.eName = "Nhập họ tên người liên hệ khẩn cấp."
            if (!/^0\d{9}$/.test(f.ePhone.replace(/\s/g, ""))) x.ePhone = "Nhập số điện thoại 10 chữ số, bắt đầu bằng 0."
            if (!f.addr.trim()) x.addr = "Nhập địa chỉ đang ở."
            setErr(x)
            if (Object.keys(x).length) document.getElementById(Object.keys(x)[0])?.focus()
            else onSaved(f)
          }}
        >
          <h2 className="hrm-subtitle2">Liên hệ khẩn cấp</h2>
          <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
            <Field label="Họ và tên" htmlFor="eName" required error={err.eName}>
              {text("eName")}
            </Field>
            <Field label="Quan hệ" htmlFor="eRel" required>
              {select("eRel", ["Bố", "Mẹ", "Vợ / chồng", "Anh / chị / em", "Khác"])}
            </Field>
            <Field label="Số điện thoại" htmlFor="ePhone" required error={err.ePhone}>
              {text("ePhone", { inputMode: "tel" })}
            </Field>
          </div>
          <h2 className="hrm-subtitle2">Đi lại và đồng phục</h2>
          <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
            <Field label="Phương tiện" htmlFor="vehicle">
              {select("vehicle", ["Xe máy", "Ô tô", "Xe đạp", "Phương tiện công cộng"])}
            </Field>
            <Field label="Biển số xe" htmlFor="plate" hint="Để đăng ký vé tháng. Bỏ trống nếu không gửi xe.">
              {text("plate")}
            </Field>
            <Field label="Size áo đồng phục" htmlFor="size" required>
              {select("size", ["S", "M", "L", "XL"])}
            </Field>
          </div>
          <h2 className="hrm-subtitle2">Địa chỉ hiện tại</h2>
          <Field label="Địa chỉ đang ở" htmlFor="addr" required error={err.addr}>
            {text("addr")}
          </Field>
          <div className="flex justify-end gap-2">
            <Button variant="ghost" onClick={onCancel}>
              Huỷ
            </Button>
            <Button type="submit">
              <Check />
              Lưu thông tin
            </Button>
          </div>
        </form>
      </Panel>
    </>
  )
}
