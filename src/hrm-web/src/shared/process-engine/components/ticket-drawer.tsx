import * as React from "react"
import { Sparkles, Ticket } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { Sheet } from "@/shared/components/ui/sheet"
import { AiSuggestion, Segmented } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, nowText, stepDate } from "@/shared/process-engine/engine"
import { patchStep, type Update } from "@/shared/process-engine/mutations"
import type { Process, Step } from "@/shared/process-engine/types"
import { addWorkingDays, fmtDate, normalize, toIso } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

type Props = {
  cfg: ProcessConfig
  process: Process
  step: Step | null
  /** Người nhận cụ thể; không có thì gửi phòng ban. */
  person: string | null
  update: Update
  onClose: () => void
}

const mailOf = (name: string) => {
  const w = normalize(name).split(" ").filter(Boolean)
  return w.length > 1 ? `${w[w.length - 1]}.${w.slice(0, -1).map((x) => x[0]).join("")}@congty.vn` : `${w[0] || "hotro"}@congty.vn`
}

/** Drawer tạo ticket tuỳ chỉnh (F-ONB-21, UC-ONB-15): mẫu hoặc AI tổng hợp, chỉ ticket hoặc kèm email. */
export function TicketDrawer({ cfg, process: p, step, person, update, onClose }: Props) {
  const toast = useToast()
  const open = !!step
  const s = step
  const [mode, setMode] = React.useState<"ticket" | "email">("ticket")
  const [tpl, setTpl] = React.useState(cfg.ticketTemplates[0]?.key ?? "")
  const [title, setTitle] = React.useState("")
  const [desc, setDesc] = React.useState("")
  const [descAi, setDescAi] = React.useState<string | null>(null)
  const [usedAi, setUsedAi] = React.useState(false)
  const [incOut, setIncOut] = React.useState(true)
  const [incVar, setIncVar] = React.useState(true)
  const [due, setDue] = React.useState("")
  const [mail, setMail] = React.useState({ to: "", subject: "", body: "" })
  const [errors, setErrors] = React.useState<Record<string, string>>({})

  const when = s ? `${s.deadlineOnly ? "hạn " + s.start : s.start + (s.end ? "–" + s.end : "")} ngày ${fmtDate(stepDate(p, s))}` : ""
  const people = p.people.map((x) => `• ${x.name} · ${x.title || "chưa có chức danh"} · ${x.dept || "chưa có phòng ban"}`).join("\n")
  const recipient = person || s?.owner?.dept || ""

  const fromTemplate = React.useCallback(
    (key: string) => {
      if (!s) return ""
      const t = cfg.ticketTemplates.find((x) => x.key === key)
      return `${cfg.module === "onboarding" ? "Onboarding" : "Offboarding"} đợt ${fmtDate(anchorOf(p))} · ${p.people.length} ${cfg.personNoun}\nChặng: ${s.title}\nThời gian: ${when}\nĐịa điểm: ${s.place || "—"}\n\n${t ? t.body(s.title) : ""}\n\n${cfg.peopleLabel}:\n${people}\n\nVui lòng chấp nhận hoặc từ chối ticket trước 17:00 ${fmtDate(addWorkingDays(cfg.clock, 1))}.`
    },
    [cfg, p, s, when, people],
  )

  /* Khởi tạo lại khi mở drawer cho chặng khác (điều chỉnh state trong lúc render, không dùng effect). */
  const initKey = s ? `${s.id}|${person ?? ""}` : ""
  const [initFor, setInitFor] = React.useState("")
  if (s && initFor !== initKey) {
    setInitFor(initKey)
    const key = cfg.ticketTemplates.find((t) => normalize(s.title).includes(normalize(t.label).split(":")[0].split(",")[0]))?.key ?? cfg.ticketTemplates[cfg.ticketTemplates.length - 1]?.key ?? ""
    setTpl(key)
    setTitle(`[${cfg.module === "onboarding" ? "Onboarding" : "Offboarding"} ${fmtDate(anchorOf(p))}] ${s.title}`)
    setDesc(fromTemplate(key))
    setDescAi(null)
    setUsedAi(false)
    setMode("ticket")
    setIncOut(true)
    setIncVar(!!s.variant)
    setDue(toIso(addWorkingDays(cfg.clock, 1)))
    setMail({ to: person ? mailOf(person) : "", subject: "", body: "" })
    setErrors({})
  }
  if (!s && initFor) setInitFor("")

  if (!s) return null

  const aiSummary = () => {
    const outs = s.outcomes.map((o) => `• ${o.text} · ${o.who}`).join("\n") || "• Chưa có"
    const variant = s.variant ? cfg.variants[s.variant] : null
    const per = variant
      ? `\n\nYêu cầu riêng theo từng người:\n${p.people
          .map((x) => `• ${x.name}: ${variant.columns.filter((c) => c.kind !== "readonly").map((c) => `${c.label} ${s.values[x.id]?.[c.key] ?? variant.defaultValue(c.key, x)}`).join(", ")}`)
          .join("\n")}`
      : ""
    return `Tóm tắt yêu cầu\n${s.title} cho ${p.people.length} ${cfg.personNoun}, ${when}, tại ${s.place || "chưa có địa điểm"}.${s.personAction ? `\nPhía ${cfg.personNoun}: ${s.personAction}.` : ""}\n\n${cfg.peopleLabel}:\n${people}${per}\n\nKết quả cần đạt (đánh done trên ticket):\n${outs}\n\nVui lòng chấp nhận hoặc từ chối trước 17:00 ${fmtDate(addWorkingDays(cfg.clock, 1))} để HR kịp phân bổ lại.`
  }

  const submit = () => {
    const e: Record<string, string> = {}
    if (!title.trim()) e.title = "Nhập tiêu đề ticket."
    if (!desc.trim()) e.desc = "Nhập mô tả, hoặc chọn mẫu / nhờ AI tổng hợp."
    if (mode === "email" && !/^[^@\s]+@[^@\s]+\.[^@\s]+(\s*,\s*[^@\s]+@[^@\s]+\.[^@\s]+)*$/.test(mail.to.trim())) e.to = "Nhập email người nhận hợp lệ, cách nhau bằng dấu phẩy."
    setErrors(e)
    if (Object.keys(e).length) return
    const id = `TK-${4100 + Math.floor(Math.random() * 800)}`
    const by = `${cfg.hrName} · ${usedAi ? "AI tổng hợp, HR sửa" : "theo mẫu"}`
    update((proc) => {
      const next = patchStep(s.id, (st) => ({
        ...st,
        owner: st.owner
          ? person
            ? { mode: "person", dept: cfg.members.find((m) => m.name === person)?.dept ?? st.owner.dept, person, state: "pending" }
            : { ...st.owner, mode: "dept", state: "sent", person: undefined }
          : st.owner,
        ticket: { id, title, description: desc, to: recipient, withEmail: mode === "email", by },
      }))(proc)
      const exp = [
        { id: uid("e"), type: "TK" as const, name: `${id} · ${s.title}`, by, ai: usedAi, at: nowText(cfg), stepId: s.id, body: desc },
        ...(mode === "email"
          ? [{ id: uid("e"), type: "EML" as const, name: `Email: ${mail.subject || title}`, by: `${cfg.hrName} gửi`, ai: false, at: nowText(cfg), stepId: s.id, body: `Gửi: ${mail.to}\nTiêu đề: ${mail.subject || title}\n\n${mail.body || desc}` }]
          : []),
      ]
      return { ...next, exported: [...exp, ...next.exported] }
    })
    toast(`Đã tạo ${id} tới ${recipient}${mode === "email" ? " và gửi email" : ""}. ${person ? "Chờ chấp nhận trước 17:00 " + fmtDate(addWorkingDays(cfg.clock, 1)) + "." : "Chờ phòng ban phân công."}`)
    onClose()
  }

  return (
    <Sheet
      open={open}
      onOpenChange={(o) => !o && onClose()}
      title={person ? `Tạo ticket gửi ${person}` : "Tạo ticket tới phòng ban"}
      description={`Chặng: ${s.title} · ${fmtDate(stepDate(p, s))}`}
      width={560}
      footer={
        <>
          <Button variant="ghost" onClick={onClose}>
            Huỷ
          </Button>
          <Button onClick={submit}>
            <Ticket />
            {mode === "email" ? "Tạo ticket và gửi email" : "Tạo ticket"}
          </Button>
        </>
      }
    >
      <Field label="Người nhận">
        <div className="flex h-9 items-center rounded-sm bg-bg3 px-3">{recipient}</div>
      </Field>
      <Field label="Cách gửi">
        <Segmented
          label="Cách gửi"
          value={mode}
          onChange={setMode}
          options={[
            { value: "ticket", label: "Chỉ tạo ticket" },
            { value: "email", label: "Ticket và gửi email" },
          ]}
        />
      </Field>
      <Field label="Tiêu đề" htmlFor="tk-title" required error={errors.title}>
        <Input id="tk-title" value={title} onChange={(e) => setTitle(e.target.value)} aria-invalid={!!errors.title} />
      </Field>
      <div className="grid grid-cols-[1fr_auto] items-end gap-2">
        <Field label="Mẫu mô tả" htmlFor="tk-tpl">
          <NativeSelect
            id="tk-tpl"
            value={tpl}
            onChange={(e) => {
              setTpl(e.target.value)
              setDesc(fromTemplate(e.target.value))
              setUsedAi(false)
            }}
          >
            {cfg.ticketTemplates.map((t) => (
              <option key={t.key} value={t.key}>
                {t.label}
              </option>
            ))}
          </NativeSelect>
        </Field>
        <Button variant="outline" onClick={() => setDescAi(aiSummary())}>
          <Sparkles />
          Nhờ AI tổng hợp
        </Button>
      </div>
      {descAi && (
        <AiSuggestion
          meta="Tổng hợp từ chặng, kết quả cần đạt, bảng theo người. HR kiểm tra trước khi tạo."
          onApply={() => {
            setDesc(descAi)
            setUsedAi(true)
            setDescAi(null)
          }}
          onDismiss={() => setDescAi(null)}
        >
          {descAi}
        </AiSuggestion>
      )}
      <Field label="Mô tả gửi người nhận" htmlFor="tk-desc" required error={errors.desc}>
        <Textarea id="tk-desc" value={desc} onChange={(e) => setDesc(e.target.value)} rows={10} aria-invalid={!!errors.desc} />
      </Field>
      <div className="flex flex-col gap-2">
        <label className="flex items-center gap-2">
          <Checkbox checked={incOut} onChange={(e) => setIncOut(e.target.checked)} />
          Đính kèm {s.outcomes.length} kết quả cần đạt (người nhận đánh done trên ticket)
        </label>
        {s.variant && (
          <label className="flex items-center gap-2">
            <Checkbox checked={incVar} onChange={(e) => setIncVar(e.target.checked)} />
            Đính kèm bảng "{cfg.variants[s.variant].label}"
          </label>
        )}
      </div>
      <Field label="Hạn chấp nhận" htmlFor="tk-due" hint="Mặc định 17:00 ngày làm việc kế tiếp (BR-ONB-17).">
        <Input id="tk-due" type="date" value={due} onChange={(e) => setDue(e.target.value)} />
      </Field>
      {mode === "email" && (
        <div className="flex flex-col gap-3 rounded-xl border border-stroke2 p-3">
          <Field label="Gửi tới" htmlFor="tk-to" required error={errors.to}>
            <Input id="tk-to" value={mail.to} onChange={(e) => setMail({ ...mail, to: e.target.value })} placeholder="ten.ho@congty.vn" aria-invalid={!!errors.to} />
          </Field>
          <Field label="Tiêu đề email" htmlFor="tk-subj">
            <Input id="tk-subj" value={mail.subject} onChange={(e) => setMail({ ...mail, subject: e.target.value })} placeholder={title} />
          </Field>
          <Field label="Nội dung email" htmlFor="tk-body" hint="Để trống thì dùng mô tả ticket. Email chỉ gửi khi bạn bấm nút gửi (BR-ONB-10).">
            <Textarea id="tk-body" value={mail.body} onChange={(e) => setMail({ ...mail, body: e.target.value })} rows={5} />
          </Field>
        </div>
      )}
    </Sheet>
  )
}
