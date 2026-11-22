import * as React from "react"
import { AlertTriangle, CalendarDays, ChevronDown, FileText, Pencil, Sparkles } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { Sheet } from "@/shared/components/ui/sheet"
import { AiSuggestion, ProgressBar } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { nowText, prepTime } from "@/shared/process-engine/engine"
import { patchPrep, type Update } from "@/shared/process-engine/mutations"
import type { Process } from "@/shared/process-engine/types"
import { WhoSelect, WhoTag } from "@/shared/process-engine/components/who-select"
import { dayLabel, fmtDate } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

/** Checklist chuẩn bị dạng dropdown (F-ONB-03): giao người thực hiện, hạn theo mốc, ghi chú, tài liệu, agent. */
export function PrepChecklist({ cfg, process: p, update }: { cfg: ProcessConfig; process: Process; update: Update }) {
  const [open, setOpen] = React.useState(false)
  const [text, setText] = React.useState("")
  const [who, setWho] = React.useState(cfg.hrName)
  const [openId, setOpenId] = React.useState<string | null>(null)
  const done = p.prep.filter((c) => c.done).length
  const next = p.prep.find((c) => !c.done)
  const nLate = p.prep.filter((c) => prepTime(p, c.offset, c.done, cfg).status === "OVERDUE").length

  return (
    <section className="rounded-xl border border-stroke2 bg-bg1">
      <button
        type="button"
        aria-expanded={open}
        aria-controls="prep-body"
        onClick={() => setOpen(!open)}
        className="flex w-full flex-wrap items-center gap-x-3 gap-y-1 px-4 py-3 text-left"
      >
        <span className="hrm-subtitle2">Checklist chuẩn bị</span>
        <span className="hrm-caption min-w-0 flex-1 truncate">
          {nLate > 0 && <span className="font-semibold text-err-fg">{nLate} việc quá hạn · </span>}
          {next ? `Tiếp theo: ${next.text}` : "Đã xong mọi việc"}
        </span>
        <ProgressBar value={p.prep.length ? (done / p.prep.length) * 100 : 0} label={`${done} trên ${p.prep.length} việc`} className="w-36" />
        <span className="hrm-caption tabular-nums">
          {done}/{p.prep.length}
        </span>
        <ChevronDown className={cn("size-4 transition-transform", open && "rotate-180")} aria-hidden />
      </button>
      {open && (
        <div id="prep-body" className="border-t border-stroke2 px-4 py-3">
          <ul className="flex max-h-[300px] flex-col divide-y divide-stroke2 overflow-y-auto">
            {p.prep.map((c) => {
              const t = prepTime(p, c.offset, c.done, cfg)
              return (
                <li key={c.id} className="flex items-start gap-2 py-2">
                  <Checkbox
                    className="mt-0.5"
                    checked={c.done}
                    aria-label={`Đánh dấu xong: ${c.text}`}
                    onChange={(e) => update(patchPrep(c.id, (x) => ({ ...x, done: e.target.checked })))}
                  />
                  <div className="min-w-0 flex-1">
                    <button type="button" className={cn("text-left hover:text-brand-fg hover:underline", c.done && "text-fg3 line-through")} onClick={() => setOpenId(c.id)}>
                      {c.text}
                    </button>
                    <div className="mt-0.5 flex flex-wrap items-center gap-2 text-[12px] text-fg3">
                      <WhoTag who={c.who} cfg={cfg} />
                      <span className={cn("flex items-center gap-1", t.status === "OVERDUE" && "font-semibold text-err-fg", t.status === "DUE_SOON" && "font-semibold text-warn-fg")}>
                        {t.status === "OVERDUE" ? <AlertTriangle className="size-3" /> : <CalendarDays className="size-3" />}
                        {t.status === "OVERDUE" ? "Quá hạn · " : t.status === "DUE_SOON" ? "Sắp đến hạn · " : ""}hạn {fmtDate(t.dueAt)}
                      </span>
                      {c.notes.length > 0 && (
                        <span className="flex items-center gap-1">
                          <Pencil className="size-3" />
                          {c.notes.length}
                        </span>
                      )}
                      {c.docs.length > 0 && (
                        <span className="flex items-center gap-1">
                          <FileText className="size-3" />
                          {c.docs.length}
                        </span>
                      )}
                    </div>
                  </div>
                </li>
              )
            })}
          </ul>
          <form
            className="mt-2 flex flex-wrap gap-2"
            onSubmit={(e) => {
              e.preventDefault()
              if (!text.trim()) return
              update((x) => ({ ...x, prep: [...x.prep, { id: uid("c"), text: text.trim(), done: false, who, offset: -3, stepId: null, notes: [], docs: [] }] }))
              setText("")
            }}
          >
            <label htmlFor="ck-new" className="sr-only">
              Thêm việc chuẩn bị
            </label>
            <Input id="ck-new" value={text} onChange={(e) => setText(e.target.value)} placeholder="+ Thêm việc cần chuẩn bị" className="min-w-[220px] flex-1" />
            <WhoSelect cfg={cfg} process={p} id="ck-who" label="Người thực hiện" value={who} onChange={setWho} className="h-9" />
            <Button type="submit" variant="outline">
              Thêm
            </Button>
          </form>
        </div>
      )}
      <PrepTaskDrawer key={openId ?? "none"} cfg={cfg} process={p} taskId={openId} update={update} onClose={() => setOpenId(null)} />
    </section>
  )
}

const COMMANDS: [string, string][] = [
  ["/soan", "Soạn nháp nội dung"],
  ["/tomtat", "Tóm tắt tài liệu đính kèm"],
  ["/viecnho", "Tách thành việc nhỏ"],
  ["/email", "Soạn email nhắc người thực hiện"],
]

function PrepTaskDrawer({ cfg, process: p, taskId, update, onClose }: { cfg: ProcessConfig; process: Process; taskId: string | null; update: Update; onClose: () => void }) {
  const toast = useToast()
  const c = p.prep.find((x) => x.id === taskId)
  const [note, setNote] = React.useState("")
  const [ai, setAi] = React.useState<{ cmd: string; text: string } | null>(null)
  if (!c) return null
  const docs = c.docs.map((d) => p.library.find((l) => l.id === d)?.name).filter(Boolean) as string[]

  const run = (cmd: string) => {
    const text =
      cmd === "/viecnho"
        ? `• Kiểm tra nội dung hiện có của "${c.text}"\n• Liệt kê phần cần cập nhật, gửi ${c.who} xác nhận\n• Cập nhật, lưu bản mới vào thư viện tài liệu\n• Đánh dấu xong và báo HR`
        : cmd === "/tomtat"
          ? docs.length
            ? `Tóm tắt ${docs.join(", ")}:\n• Nội dung chính còn dùng được\n• Phần cần cập nhật: sơ đồ tổ chức, danh sách phòng hỗ trợ\n• Không có thay đổi về quy định giờ làm`
            : "Việc này chưa có tài liệu đính kèm để tóm tắt."
          : cmd === "/email"
            ? `Chào ${c.who},\nPhòng Nhân sự nhờ anh/chị hoàn thành "${c.text}" trước ${fmtDate(prepTime(p, c.offset, false, cfg).dueAt)}.\nCảm ơn anh/chị.\n${cfg.hrName}`
            : `Nháp cho "${c.text}":\n${c.text} cho ${p.people.length} ${cfg.personNoun} của ${p.name}. Người thực hiện: ${c.who}.`
    setAi({ cmd, text })
  }

  return (
    <Sheet
      open
      onOpenChange={(o) => !o && onClose()}
      title={c.text}
      description={`Việc chuẩn bị · hạn ${dayLabel(c.offset, cfg.anchorShort)} · ${fmtDate(prepTime(p, c.offset, c.done, cfg).dueAt)}`}
      footer={
        <Button
          variant="destructive"
          onClick={() => {
            update((x) => ({ ...x, prep: x.prep.filter((y) => y.id !== c.id) }))
            onClose()
          }}
        >
          Xoá việc
        </Button>
      }
    >
      <div className="grid grid-cols-2 gap-3">
        <Field label="Người thực hiện" htmlFor="pt-who">
          <WhoSelect cfg={cfg} process={p} id="pt-who" label="Người thực hiện" value={c.who} onChange={(v) => update(patchPrep(c.id, (x) => ({ ...x, who: v })))} className="h-9 max-w-none" />
        </Field>
        <Field label="Gắn với chặng" htmlFor="pt-step">
          <NativeSelect id="pt-step" value={c.stepId ?? ""} onChange={(e) => update(patchPrep(c.id, (x) => ({ ...x, stepId: e.target.value || null })))}>
            <option value="">Không gắn chặng</option>
            {p.steps
              .filter((s) => s.kind !== "people")
              .map((s) => (
                <option key={s.id} value={s.id}>
                  {s.title}
                </option>
              ))}
          </NativeSelect>
        </Field>
      </div>
      <div className="flex flex-col gap-2">
        <div className="text-[12px] font-semibold text-fg2">Nhờ agent</div>
        <div className="flex flex-wrap gap-2">
          {COMMANDS.map(([cmd, label]) => (
            <Button key={cmd} variant="outline" size="sm" onClick={() => run(cmd)} title={label}>
              <Sparkles />
              {cmd}
            </Button>
          ))}
        </div>
        {ai && (
          <AiSuggestion
            label={`Gợi ý của AI · ${ai.cmd}`}
            onApply={() => {
              if (ai.cmd === "/viecnho")
                update((x) => ({
                  ...x,
                  prep: [
                    ...x.prep,
                    ...ai.text.split("\n").map((l) => ({ id: uid("c"), text: l.replace(/^•\s*/, ""), done: false, who: c.who, offset: c.offset, stepId: c.stepId, notes: [], docs: [] })),
                  ],
                }))
              else
                update(
                  patchPrep(c.id, (x) => ({ ...x, notes: [...x.notes, { who: `AI soạn · ${cfg.hrName} áp dụng`, at: nowText(cfg), text: ai.text }] })),
                )
              update((x) => ({ ...x, exported: [{ id: uid("e"), type: "AI", name: `${ai.cmd} · ${c.text}`, by: `AI · ${cfg.hrName} áp dụng`, ai: true, at: nowText(cfg), stepId: c.stepId, body: ai.text }, ...x.exported] }))
              toast("Đã áp dụng. Nội dung vào tài liệu đã export.")
              setAi(null)
            }}
            onDismiss={() => setAi(null)}
          >
            {ai.text}
          </AiSuggestion>
        )}
      </div>
      <div className="flex flex-col gap-2">
        <div className="text-[12px] font-semibold text-fg2">Ghi chú</div>
        {c.notes.length === 0 && <span className="hrm-caption">Chưa có ghi chú.</span>}
        {c.notes.map((n, i) => (
          <div key={i} className="rounded-lg bg-bg2 p-2">
            <div className="hrm-caption">
              {n.who} · {n.at}
            </div>
            <div className="whitespace-pre-line">{n.text}</div>
          </div>
        ))}
        <form
          className="flex flex-col gap-2"
          onSubmit={(e) => {
            e.preventDefault()
            if (!note.trim()) return
            update(patchPrep(c.id, (x) => ({ ...x, notes: [...x.notes, { who: cfg.hrName, at: nowText(cfg), text: note.trim() }] })))
            setNote("")
          }}
        >
          <label htmlFor="pt-note" className="sr-only">
            Thêm ghi chú
          </label>
          <Textarea id="pt-note" rows={2} value={note} onChange={(e) => setNote(e.target.value)} placeholder="Thêm ghi chú" />
          <Button type="submit" variant="outline" className="self-start">
            Lưu ghi chú
          </Button>
        </form>
      </div>
      <Field label="Tài liệu">
        <div className="flex flex-col gap-1">
          {docs.length === 0 && <span className="hrm-caption">Chưa có tài liệu.</span>}
          {docs.map((d) => (
            <span key={d} className="flex items-center gap-1">
              <FileText className="size-3.5 text-fg3" aria-hidden />
              {d}
            </span>
          ))}
          <NativeSelect
            aria-label="Đính kèm tài liệu"
            value=""
            className="h-8"
            onChange={(e) => e.target.value && update(patchPrep(c.id, (x) => ({ ...x, docs: [...x.docs, e.target.value] })))}
          >
            <option value="">+ Đính kèm từ tài liệu đã import</option>
            {p.library
              .filter((l) => !c.docs.includes(l.id))
              .map((l) => (
                <option key={l.id} value={l.id}>
                  {l.name}
                </option>
              ))}
          </NativeSelect>
        </div>
      </Field>
    </Sheet>
  )
}
