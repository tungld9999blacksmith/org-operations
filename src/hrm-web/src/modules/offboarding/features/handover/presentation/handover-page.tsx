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
  sent: ["pending", Clock, "Chờ bạn xác nhận"],
  ask: ["new", Info, "Đang hỏi lại"],
  accepted: ["approved", Check, "Đã nhận"],
  returned: ["returned", RotateCcw, "Bạn đã trả lại"],
}
const ITEMS: Item[] = [
  { k: "h1", type: "Dự án", name: "Cổng thanh toán v2 (payment-api)", desc: "Sprint 14, release 20/12 (sau ngày cuối của Đức). Còn 3 ticket mở: PAY-412, PAY-418, PAY-421. PAY-421 (hoàn tiền một phần) đã xong API, còn kiểm thử tích hợp với VNPay.", links: ["Jira PAY", 'Confluence "Payment v2 – kiến trúc"'], right: null, sess: "s1", st: "sent", th: [] },
  { k: "h2", type: "Dự án", name: "Đồng bộ dữ liệu khách hàng (CRM sync)", desc: "Bảo trì. Job chạy 02:00 hằng ngày; lỗi thường gặp và cách xử lý ở runbook.", links: ["Runbook CRM-sync"], right: null, sess: "s2", st: "accepted", at: "17/11/2026 16:20", th: [] },
  { k: "h4", type: "Kho mã", name: "Kho mã payment-api", desc: "Quyền maintainer chuyển cho bạn. Đức giữ quyền đến 17:30 ngày 15/12.", links: ["gitlab/payment/payment-api"], right: "r1", st: "sent", th: [] },
  { k: "h5", type: "Kho mã", name: "Kho mã crm-sync", desc: "Kho mã job đồng bộ CRM. Nhánh chính main; triển khai qua pipeline CI khi merge. Cấu hình kết nối CRM ở Vault team-dev/crm.", links: ["gitlab/data/crm-sync"], right: "r2", st: "ask", th: [{ who: "Lê Minh Châu", t: "17/11/2026 17:05", txt: "Anh Đức ơi, pipeline CI của crm-sync dùng runner riêng hay runner chung của team ạ?" }] },
  { k: "h6", type: "Tài khoản dùng chung", name: "Tài khoản dịch vụ CI (ci-bot)", desc: "Giao qua kho mật khẩu. Sau 15/12 bạn đổi mật khẩu và cập nhật các pipeline đang dùng.", links: ["Vault team-dev/ci-bot"], right: "r3", st: "sent", th: [] },
  { k: "h7", type: "Đầu mối", name: "Đầu mối với đối tác VNPay", desc: "Anh Hoàng (VNPay). Họp hai tuần một lần, chiều thứ Năm.", links: ["Outlook · VNPay sync"], right: null, st: "sent", th: [] },
]
const OTHERS = [
  { n: "Báo cáo nội bộ Q4", to: "Nguyễn Tuấn Anh" },
  { n: "Thư mục làm việc trên OneDrive", to: "Trần Thị Bình" },
]
const RIGHTS: Record<string, { n: string; when: string; st: string }> = {
  r1: { n: "GitLab · maintainer payment-api", when: "15/12/2026 17:30", st: "Chờ đến ngày cuối" },
  r2: { n: "GitLab · maintainer crm-sync", when: "15/12/2026 17:30", st: "Chờ đến ngày cuối" },
  r3: { n: "Vault · team-dev/ci-bot", when: "14/12/2026", st: "IT đang xử lý" },
}
const SESS0 = [
  { k: "s1", t: "24/11 14:00", n: "Walkthrough Payment v2 và PAY-421", where: "Teams · 60 phút", st: "Đã đặt" },
  { k: "s2", t: "17/11 15:00", n: "Runbook CRM sync", where: "Phòng Mai, tầng 5 · 45 phút", st: "Đã diễn ra" },
]
const CT = [
  ["Lê Văn Đức", "Người bàn giao · đến 15/12", "0912 004 118"],
  ["Trần Thị Bình", "Quản lý trực tiếp", "0903 118 552"],
  ["Vũ Thị Hằng", "IT · chuyển quyền", "Máy lẻ 1900"],
]
const AIQ: Record<string, string[]> = {
  h1: ["PAY-421 còn kiểm thử tích hợp gì, môi trường sandbox VNPay ai cấp?", "Release 20/12 cần ai duyệt, checklist release ở đâu?", "PAY-412 và PAY-418 có rủi ro gì nếu trễ?"],
  h4: ["Nhánh nào đang được bảo vệ, ai được merge?", "Biến môi trường bí mật lưu ở đâu?"],
  h5: ["Runner CI dùng chung hay riêng?", "Cảnh báo lỗi job gửi tới kênh nào?"],
  h6: ["ci-bot đang dùng ở những pipeline nào?", "Sau khi đổi mật khẩu cần cập nhật ở đâu?"],
  h7: ["Anh Hoàng có biết việc đổi đầu mối chưa?", "Hợp đồng với VNPay, phụ lục mới nhất ở đâu?"],
  h2: ["Có cảnh báo nào đang mở không?"],
}
const SUMMARY: Record<string, string> = {
  h1: "Dự án đang chạy, 3 ticket mở; release 20/12 sau ngày cuối của Đức. Rủi ro chính: PAY-421 chưa kiểm thử tích hợp.",
  h4: "Kho mã chính của Payment v2. Quyền maintainer chỉ có sau 17:30 ngày 15/12; trước đó bạn cần Đức merge hộ.",
  h5: "Kho mã job CRM sync, triển khai tự động khi merge. Câu hỏi về runner CI đang chờ trả lời.",
  h6: "Tài khoản dịch vụ dùng cho pipeline. Sau 15/12 bạn đổi mật khẩu và cập nhật nơi dùng.",
  h7: "Đầu mối đối tác, họp định kỳ. Lịch họp do Đức tổ chức sẽ mất người tổ chức khi tài khoản bị khoá.",
  h2: "Đã nhận. Job ổn định, runbook đầy đủ.",
}
type Filter = "all" | "wait" | "ask" | "acc"
type Modal = { kind: "acc" | "ask" | "ret"; k: string } | { kind: "sess" } | null

/** P-OFB-07 Nhận bàn giao (UC-OFB-04): xác nhận, hỏi lại, trả lại từng hạng mục; buổi chuyển giao; quyền sẽ chuyển (BR-OFB-04). */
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
    toast("Đã gửi câu hỏi cho Đức.", "info")
  }
  const s = { n: items.length, a: items.filter((x) => x.st === "accepted").length, q: items.filter((x) => x.st === "ask").length, r: items.filter((x) => x.st === "returned").length }
  const L = items.filter((x) => filt === "all" || (filt === "wait" && x.st === "sent") || (filt === "ask" && x.st === "ask") || (filt === "acc" && x.st === "accepted"))

  const respond = (q: string): AssistantReply => {
    const n = normalize(q)
    const askActs = (pairs: [string, string][]) => pairs.filter(([k, qq]) => !items.find((x) => x.k === k)!.th.some((t) => t.txt === qq)).map(([k, qq]) => ({ label: `Hỏi Đức: ${qq}`, onClick: () => sendQ(k, qq) }))
    const intents: { k: string[]; a: () => AssistantReply }[] = [
      { k: ["tom tat", "tong quan", "tinh hinh"], a: () => ({ text: `Đức bàn giao cho bạn ${s.n} hạng mục: ${s.a} đã nhận, ${s.n - s.a - s.q - s.r} chờ bạn xác nhận, ${s.q} đang hỏi lại.\n${items.map((x) => `• ${x.name}: ${ST[x.st][2].toLowerCase()}`).join("\n")}`, source: "Danh mục bàn giao OFB-2612-001" }) },
      {
        k: ["rui ro", "con thieu", "nguy co", "truoc khi duc nghi", "can lam gi"],
        a: () => ({
          text: 'Rủi ro trước khi Đức nghỉ 15/12:\n• PAY-421 và release 20/12 rơi vào sau ngày cuối; chưa kiểm thử tích hợp VNPay.\n• Quyền maintainer GitLab chỉ có sau 17:30 ngày 15/12; trước đó merge phải nhờ Đức.\n• ci-bot cần đổi mật khẩu sau 15/12; chưa rõ đang dùng ở những pipeline nào.\n• Lịch họp "VNPay sync" do Đức tổ chức sẽ mất người tổ chức khi tài khoản bị khoá.',
          source: "Mô tả hạng mục, lịch chuyển quyền",
          actions: askActs([["h1", AIQ.h1[0]], ["h6", AIQ.h6[0]], ["h7", AIQ.h7[0]]]),
        }),
      },
      { k: ["cau hoi", "nen hoi", "hoi gi"], a: () => ({ text: "Câu hỏi nên hỏi Đức trước 15/12, theo hạng mục chưa nhận:", source: "Gợi ý từ mô tả hạng mục", actions: askActs(items.filter((x) => x.st !== "accepted").flatMap((x) => (AIQ[x.k] ?? []).slice(0, 1).map((qq): [string, string] => [x.k, qq]))) }) },
      {
        k: ["ke hoach", "30 ngay", "tiep nhan"],
        a: () => ({
          text: 'Nháp kế hoạch tiếp nhận 30 ngày (bạn sửa rồi gửi quản lý):\n\nTuần 1 (đến 24/11): đọc tài liệu Payment v2, dự walkthrough 24/11; chốt câu hỏi về PAY-421.\nTuần 2–3 (đến 11/12): cùng Đức kiểm thử tích hợp PAY-421; nắm runner CI crm-sync; danh sách nơi dùng ci-bot.\nTuần 4 (14–15/12): thử quyền GitLab, Vault cùng IT ngay khi chuyển; chuyển người tổ chức lịch "VNPay sync".\nSau 15/12: đổi mật khẩu ci-bot; chủ trì release 20/12; báo cáo quản lý tuần đầu.',
          source: "Danh mục bàn giao, lịch chuyển quyền, buổi chuyển giao",
          actions: [{ label: "Gửi cho quản lý · Trần Thị Bình", onClick: () => toast("Đã gửi kế hoạch cho Trần Thị Bình.") }],
        }),
      },
      { k: ["lich", "buoi chuyen giao", "walkthrough", "hop"], a: () => ({ text: `Buổi chuyển giao:\n${sess.map((x) => `• ${x.t} · ${x.n} · ${x.st}`).join("\n")}\nBạn đặt thêm buổi ở khung bên phải; hệ thống kiểm tra lịch của Đức.`, source: "Lịch chuyển giao" }) },
      { k: ["quyen", "gitlab", "vault", "maintainer", "ci-bot", "ci bot"], a: () => ({ text: `Quyền sẽ chuyển cho bạn:\n${Object.values(RIGHTS).map((r) => `• ${r.n} · ${r.when} · ${r.st}`).join("\n")}\nIT thực hiện theo ticket thu hồi gắn với ngày cuối của Đức.`, source: "Ticket thu hồi quyền · IT" }) },
      { k: ["payment", "pay-421", "pay 421", "vnpay", "hoan tien"], a: () => ({ text: "Cổng thanh toán v2: sprint 14, release 20/12. Còn PAY-412, PAY-418, PAY-421. PAY-421 (hoàn tiền một phần) đã xong API, còn kiểm thử tích hợp với VNPay; cấu hình sandbox ở Vault team-dev/vnpay.", source: 'Hạng mục "Cổng thanh toán v2" · Jira PAY' }) },
      { k: ["crm", "runner"], a: () => ({ text: "crm-sync: job đồng bộ chạy 02:00 hằng ngày, triển khai khi merge vào main. Bạn đã hỏi Đức về runner CI lúc 17:05 ngày 17/11, chưa có trả lời.", source: 'Hạng mục "Kho mã crm-sync"' }) },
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
    return hit ? hit.a() : { text: "Mình chưa có thông tin cho câu hỏi này trong các hạng mục Đức đã bàn giao. Bạn có thể hỏi trực tiếp Đức ở hạng mục liên quan." }
  }

  return (
    <Page className="max-w-[1440px]">
      <PageHeader breadcrumb="Offboarding › Nhận bàn giao · OFB-2612-001" title="Nhận bàn giao từ Lê Văn Đức" description="Kỹ sư phần mềm · LWD Thứ Ba 15/12/2026. Hạn xác nhận từng hạng mục 11/12/2026. Bạn chỉ thấy hạng mục giao cho bạn." />
      <div className="grid grid-cols-1 gap-6 xl:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex min-w-0 flex-col gap-4">
          <div className="flex items-center gap-3">
            <ProgressBar className="flex-1" value={(s.a / s.n) * 100} label={`${s.a} trên ${s.n} hạng mục đã nhận`} />
            <span className="hrm-caption">
              {s.a}/{s.n} hạng mục đã nhận · {s.q} đang hỏi lại
            </span>
          </div>
          <AiSuggestion label="Gợi ý của AI · cần làm trước khi Đức nghỉ">
            PAY-421 và release 20/12 rơi vào sau ngày cuối của Đức: nên hỏi rõ trong buổi walkthrough 24/11. Quyền GitLab chỉ chuyển lúc 17:30 ngày 15/12, nên thử quyền cùng IT ngay trong ngày. Câu hỏi về runner CI của crm-sync chưa có trả lời.
          </AiSuggestion>
          <div className="flex flex-wrap items-center gap-3">
            <Segmented label="Lọc hạng mục" value={filt} onChange={setFilt} options={[{ value: "all", label: "Tất cả" }, { value: "wait", label: "Chờ xác nhận" }, { value: "ask", label: "Đang hỏi lại" }, { value: "acc", label: "Đã nhận" }]} />
            <span className="hrm-caption">{OTHERS.length} hạng mục khác giao cho người khác</span>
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
                  {ss && <Tag icon={Clock}>Buổi chuyển giao {ss.t}</Tag>}
                </div>
                {r && (
                  <div className="hrm-caption flex items-center gap-1">
                    <Lock className="size-3" />
                    {r.n} · chuyển {r.when}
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
                          patch(x.k, (y) => ({ st: "sent", th: [...y.th, { who: "Lê Văn Đức", t: now(), txt: x.k === "h5" ? 'Runner riêng "crm-runner" trên máy build-02. Cấu hình ở .gitlab-ci.yml, mục tags.' : "Anh đã bổ sung tài liệu vào liên kết của hạng mục." }] }))
                          toast("Đức đã trả lời. Hạng mục quay lại chờ bạn xác nhận.", "info")
                        }}
                      >
                        Giả lập: Đức trả lời
                      </button>
                    )}
                  </div>
                )}
                {x.st === "returned" && <div className="hrm-caption">Lý do trả lại: {x.reason}</div>}
                {x.at && <div className="hrm-caption">✓ Bạn đã nhận lúc {x.at}</div>}
                {aiOpen.has(x.k) && (
                  <div className="rounded-lg border border-sapphire-stroke bg-sapphire-tint p-3">
                    <div className="mb-1 flex items-center gap-1 text-[12px] font-semibold text-sapphire-fg">
                      <Sparkles className="size-3.5" />
                      Gợi ý của AI
                    </div>
                    <div>{SUMMARY[x.k] ?? x.desc}</div>
                    {(AIQ[x.k] ?? []).length > 0 && (
                      <>
                        <div className="hrm-caption mt-2">Câu hỏi nên hỏi Đức trước 15/12:</div>
                        <ul className="list-disc pl-5">
                          {AIQ[x.k].map((q) => (
                            <li key={q}>
                              {q}{" "}
                              {x.th.some((m) => m.txt === q) ? (
                                <span className="hrm-caption">· đã hỏi</span>
                              ) : (
                                <button type="button" className="text-[12px] text-sapphire-fg underline" onClick={() => sendQ(x.k, q)}>
                                  Gửi câu hỏi
                                </button>
                              )}
                            </li>
                          ))}
                        </ul>
                      </>
                    )}
                    <div className="hrm-caption mt-1">AI tóm tắt từ mô tả, liên kết Đức gửi. Bạn tự quyết xác nhận.</div>
                  </div>
                )}
                {x.st !== "accepted" && (
                  <div className="flex flex-wrap items-center gap-2">
                    <Button onClick={() => setModal({ kind: "acc", k: x.k })}><Check />Xác nhận đã nhận</Button>
                    <Button variant="outline" onClick={() => setModal({ kind: "ask", k: x.k })}><Info />Hỏi lại</Button>
                    <Button variant="ghost" onClick={() => setModal({ kind: "ret", k: x.k })}><RotateCcw />Trả lại</Button>
                    <span className="flex-1" />
                    <Button variant="ghost" aria-expanded={aiOpen.has(x.k)} onClick={() => setAiOpen((o) => { const n = new Set(o); if (n.has(x.k)) n.delete(x.k); else n.add(x.k); return n })}>
                      <Sparkles />
                      Tóm tắt, câu hỏi nên hỏi
                    </Button>
                  </div>
                )}
              </article>
            )
          })}
          {L.length === 0 && <EmptyState icon={Check} title="Không có hạng mục">Không có hạng mục nào ở trạng thái này.</EmptyState>}
          <Panel>
            {finished ? (
              <MessageBar intent="success">Bạn đã báo nhận đủ bàn giao lúc {finished}. Quản lý Trần Thị Bình xác nhận hoàn tất.</MessageBar>
            ) : (
              <div className="flex items-center gap-3">
                <div className="flex-1">
                  <b>Báo nhận đủ bàn giao cho quản lý</b>
                  <div className="hrm-caption">{s.a === s.n ? "Bạn đã nhận đủ các hạng mục." : `Còn ${s.n - s.a} hạng mục chưa nhận. Nút mở khi bạn đã nhận đủ.`}</div>
                </div>
                <Button disabled={s.a !== s.n} onClick={() => { setFinished(now()); toast("Đã báo quản lý. Trần Thị Bình xác nhận bàn giao hoàn tất trên Tiến độ chung.") }}>
                  <Check />
                  Báo nhận đủ
                </Button>
              </div>
            )}
          </Panel>
        </div>
        <aside className="flex flex-col gap-4">
          <Panel title="Buổi chuyển giao" actions={<Button variant="ghost" size="sm" onClick={() => setModal({ kind: "sess" })}><Plus />Đặt buổi</Button>}>
            <ul className="flex flex-col gap-2">
              {sess.map((x) => (
                <li key={x.k} className="grid grid-cols-[80px_1fr] gap-2">
                  <span className="font-semibold tabular-nums">{x.t}</span>
                  <span><b>{x.n}</b><span className="hrm-caption block">{x.where} · {x.st}</span></span>
                </li>
              ))}
            </ul>
          </Panel>
          <Panel title="Quyền sẽ chuyển cho bạn">
            <ul className="flex flex-col gap-2">
              {Object.values(RIGHTS).map((r) => (
                <li key={r.n}><b>{r.n}</b><span className="hrm-caption block">{r.when} · {r.st}</span></li>
              ))}
            </ul>
          </Panel>
          <Panel title="Liên hệ">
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
            title="Trợ lý bàn giao"
            intro={`Chào Châu. Bạn đang nhận ${items.length} hạng mục từ Đức, hạn xác nhận 11/12. Mình tóm tắt, chỉ ra rủi ro, gợi ý câu hỏi và soạn kế hoạch tiếp nhận. Việc xác nhận là của bạn.`}
            suggestions={["Tóm tắt các hạng mục", "Còn rủi ro gì trước khi Đức nghỉ?", "Câu hỏi nên hỏi Đức", "Soạn kế hoạch tiếp nhận 30 ngày", "Khi nào tôi có quyền GitLab?"]}
            respond={respond}
          />
        </aside>
      </div>
      <HandoverModal
        key={modal ? JSON.stringify(modal) : "none"}
        modal={modal}
        items={items}
        onClose={() => setModal(null)}
        onAccept={(k) => { patch(k, { st: "accepted", at: now() }); toast(`Đã nhận "${items.find((x) => x.k === k)!.name}". Đức và quản lý thấy cập nhật.`) }}
        onAsk={sendQ}
        onReturn={(k, v) => { patch(k, { st: "returned", reason: v }); toast("Đã trả lại. Đức và quản lý nhận thông báo.", "info") }}
        onSess={(k, d, t) => {
          const name = items.find((x) => x.k === k)!.name
          const sk = `s${sess.length + 1}`
          setSess((x) => [...x, { k: sk, t: `${d.slice(8, 10)}/${d.slice(5, 7)} ${t}`, n: name, where: "Teams · 45 phút", st: "Đã gửi lời mời" }])
          patch(k, (x) => ({ sess: x.sess ?? sk }))
          toast("Đã gửi lời mời cho Đức.")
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
            <DialogTitle>Đặt buổi chuyển giao</DialogTitle>
            <DialogDescription>Hệ thống kiểm tra lịch của Đức trước khi gửi lời mời.</DialogDescription>
          </DialogHeader>
          <Field label="Hạng mục" htmlFor="sI">
            <NativeSelect id="sI" value={si} onChange={(e) => setSi(e.target.value)}>
              {items.filter((x) => x.st !== "accepted").map((x) => <option key={x.k} value={x.k}>{x.name}</option>)}
            </NativeSelect>
          </Field>
          <div className="grid grid-cols-2 gap-3">
            <Field label="Ngày" htmlFor="sD"><Input id="sD" type="date" value={d} onChange={(e) => setD(e.target.value)} /></Field>
            <Field label="Giờ" htmlFor="sT"><Input id="sT" type="time" value={t} onChange={(e) => setT(e.target.value)} /></Field>
          </div>
          <MessageBar intent={late || busy ? "warning" : "info"}>{late ? "Sau ngày làm việc cuối của Đức (15/12). Chọn ngày sớm hơn." : busy ? "Đức bận: exit interview 14:00–14:45." : "Lịch của Đức: rảnh trong khung giờ này."}</MessageBar>
          <DialogFooter>
            <Button variant="ghost" onClick={onClose}>Huỷ</Button>
            <Button disabled={late || !si} onClick={() => done(() => onSess(si, d, t))}>Gửi lời mời</Button>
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
          <DialogTitle>{modal.kind === "acc" ? "Xác nhận đã nhận" : modal.kind === "ask" ? "Hỏi lại người bàn giao" : "Trả lại hạng mục"}</DialogTitle>
          <DialogDescription>
            {modal.kind === "acc" ? x.name : modal.kind === "ask" ? `Câu hỏi về "${x.name}" gửi cho Lê Văn Đức. Hạng mục chuyển "Đang hỏi lại" tới khi Đức trả lời.` : `Trả lại "${x.name}" cho Đức. Hạng mục quay về phía Đức xử lý; quản lý được báo.`}
          </DialogDescription>
        </DialogHeader>
        {modal.kind === "acc" ? (
          <>
            {r && <MessageBar intent="info">Quyền "{r.n}" chuyển cho bạn lúc {r.when}. Bạn vẫn xác nhận được nhận phần hiểu biết, tài liệu từ bây giờ.</MessageBar>}
            <label className="flex items-center gap-2">
              <Checkbox checked={ok} onChange={(e) => setOk(e.target.checked)} />
              Tôi đã có đủ tài liệu, thông tin để tiếp nhận hạng mục này
            </label>
            <Field label="Ghi chú (không bắt buộc)" htmlFor="cfN"><Textarea id="cfN" value={v} onChange={(e) => setV(e.target.value)} /></Field>
          </>
        ) : (
          <Field label={modal.kind === "ask" ? "Câu hỏi" : "Lý do"} htmlFor="hm-v" required error={err}>
            <Textarea id="hm-v" value={v} placeholder={modal.kind === "ret" ? "Ví dụ: thiếu tài liệu kiến trúc, chưa có quyền truy cập" : ""} onChange={(e) => setV(e.target.value)} aria-invalid={!!err} />
          </Field>
        )}
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>Huỷ</Button>
          {modal.kind === "acc" ? (
            <Button disabled={!ok} onClick={() => done(() => onAccept(x.k))}><Check />Xác nhận</Button>
          ) : (
            <Button
              variant={modal.kind === "ret" ? "destructive" : "default"}
              onClick={() => {
                if (!v.trim()) return setErr(modal.kind === "ask" ? "Nhập câu hỏi." : "Nhập lý do trả lại.")
                done(() => (modal.kind === "ask" ? onAsk(x.k, v.trim()) : onReturn(x.k, v.trim())))
              }}
            >
              {modal.kind === "ask" ? "Gửi" : "Trả lại"}
            </Button>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
