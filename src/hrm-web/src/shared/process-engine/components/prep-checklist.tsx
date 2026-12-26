import * as React from "react"
import { AlertTriangle, CalendarDays, ChevronDown, FileText, Pencil } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Input } from "@/shared/components/ui/field"
import { ProgressBar } from "@/shared/components/primitives"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { prepTime } from "@/shared/process-engine/engine"
import { patchPrep, type Update } from "@/shared/process-engine/mutations"
import type { Process } from "@/shared/process-engine/types"
import { PrepTaskDrawer } from "@/shared/process-engine/components/prep-task-drawer"
import { WhoSelect, WhoTag } from "@/shared/process-engine/components/who-select"
import { fmtDate } from "@/shared/lib/dates"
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
      {openId && <PrepTaskDrawer key={openId} cfg={cfg} process={p} taskId={openId} update={update} onClose={() => setOpenId(null)} />}
    </section>
  )
}
