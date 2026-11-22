import * as React from "react"
import { Check, User, X } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Input } from "@/shared/components/ui/field"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { nowText, outcomeDone, stepTime } from "@/shared/process-engine/engine"
import { patchOutcome, patchStep, type Update } from "@/shared/process-engine/mutations"
import type { Process, Step } from "@/shared/process-engine/types"
import { WhoSelect } from "@/shared/process-engine/components/who-select"
import { uid } from "@/shared/lib/store"

/**
 * Kết quả cần đạt của một chặng (F-ONB-20, BR-ONB-15).
 * HR đánh done mọi kết quả (ghi "đánh thay"); kết quả giao cho nhóm người theo dõi từng người.
 */
export function OutcomeList({ cfg, process: p, step: s, update }: { cfg: ProcessConfig; process: Process; step: Step; update: Update }) {
  const toast = useToast()
  const [text, setText] = React.useState("")
  const [who, setWho] = React.useState(s.owner?.person || s.owner?.dept || cfg.hrName)
  const done = s.outcomes.filter((o) => outcomeDone(p, o, cfg)).length
  const late = stepTime(p, s, cfg).status === "OVERDUE"

  return (
    <div className="flex flex-col gap-2 rounded-xl border border-l-4 border-stroke2 border-l-brand bg-bg1 p-3">
      <div className="flex items-center gap-2">
        <span className="flex-1 font-semibold">Kết quả cần đạt</span>
        <span className="hrm-caption tabular-nums">
          {done}/{s.outcomes.length} xong
        </span>
      </div>
      <p className="hrm-caption">
        Mỗi kết quả giao cho một người hoặc phòng ban. Người được giao, HR hoặc {cfg.personNoun} đều có thể đánh done; hệ thống ghi ai đánh và lúc nào.
      </p>
      <ul className="flex flex-col divide-y divide-stroke2">
        {s.outcomes.map((o) => {
          const isGroup = o.who === cfg.peopleLabel
          const d = outcomeDone(p, o, cfg)
          return (
            <li key={o.id} className="grid grid-cols-[20px_minmax(0,1fr)_auto] items-start gap-2 py-2">
              {isGroup ? (
                <span className={cn("mt-0.5", d ? "text-ok-fg" : "text-fg3")} aria-hidden>
                  {d ? <Check className="size-4" /> : <User className="size-4" />}
                </span>
              ) : (
                <Checkbox
                  className="mt-0.5"
                  checked={d}
                  aria-label={`HR đánh done: ${o.text}`}
                  onChange={(e) =>
                    update(
                      patchOutcome(s.id, o.id, (x) => ({
                        ...x,
                        done: e.target.checked ? { by: cfg.hrName, role: "HR", at: nowText(cfg), onBehalf: x.who !== cfg.hrName } : null,
                      })),
                    )
                  }
                />
              )}
              <div className="min-w-0">
                <div className={cn(d && "text-fg3 line-through")}>{o.text}</div>
                {isGroup ? (
                  <>
                    <div className="mt-1 flex flex-wrap gap-1">
                      {p.people.map((x) => {
                        const a = o.acks[x.id]
                        return (
                          <button
                            key={x.id}
                            type="button"
                            aria-pressed={!!a}
                            title={a ? `${a.by} · ${a.at}` : "Chưa xác nhận. Bấm để HR đánh done thay"}
                            onClick={() =>
                              update(
                                patchOutcome(s.id, o.id, (y) => {
                                  const acks = { ...y.acks }
                                  if (acks[x.id]) delete acks[x.id]
                                  else acks[x.id] = { by: `${cfg.hrName} (đánh thay)`, at: nowText(cfg) }
                                  return { ...y, acks }
                                }),
                              )
                            }
                            className={cn(
                              "inline-flex h-6 items-center gap-1 rounded-full border px-2 text-[12px]",
                              a ? "border-ok-bd bg-ok-bg text-ok-fg" : "border-stroke1 bg-bg1 text-fg2 hover:bg-bg3",
                            )}
                          >
                            {a && <Check className="size-3" aria-hidden />}
                            {x.name}
                          </button>
                        )
                      })}
                    </div>
                    <div className="hrm-caption mt-1">Từng {cfg.personNoun} tự xác nhận trên cổng; HR có thể bấm tên để đánh done thay.</div>
                  </>
                ) : (
                  <div className="hrm-caption">
                    {o.done ? (
                      <>
                        <Check className="mr-1 inline size-3 text-ok-fg" aria-hidden />
                        Xong · {o.done.by} ({o.done.role}) · {o.done.at}
                        {o.done.onBehalf ? " · đánh thay" : ""}
                      </>
                    ) : (
                      <>
                        Chờ {o.who} đánh done
                        {late && <span className="font-semibold text-err-fg"> · quá hạn</span>}
                      </>
                    )}
                  </div>
                )}
                {!d && (
                  <button
                    type="button"
                    className="mt-0.5 text-[12px] text-sapphire-fg underline-offset-2 hover:underline"
                    onClick={() => {
                      update(
                        patchOutcome(s.id, o.id, (y) =>
                          isGroup
                            ? { ...y, acks: Object.fromEntries(p.people.map((x) => [x.id, y.acks[x.id] ?? { by: `${x.name} (${cfg.personNoun})`, at: nowText(cfg) }])) }
                            : { ...y, done: { by: o.who, role: o.who, at: nowText(cfg) } },
                        ),
                      )
                      toast(`Giả lập: ${isGroup ? cfg.peopleLabel.toLowerCase() : o.who} đã đánh done "${o.text}".`, "info")
                    }}
                  >
                    Giả lập: {isGroup ? `${cfg.personNoun} xác nhận` : `${o.who} đánh done`}
                  </button>
                )}
              </div>
              <div className="flex items-center gap-1">
                <WhoSelect
                  cfg={cfg}
                  process={p}
                  id={`ow-${o.id}`}
                  label={`Giao "${o.text}" cho`}
                  value={o.who}
                  onChange={(v) => update(patchOutcome(s.id, o.id, (y) => ({ ...y, who: v, done: (y.who === cfg.peopleLabel) !== (v === cfg.peopleLabel) ? null : y.done, acks: v === cfg.peopleLabel ? y.acks : {} })))}
                />
                <Button
                  variant="ghost"
                  size="icon-sm"
                  aria-label={`Xoá kết quả: ${o.text}`}
                  onClick={() => update(patchStep(s.id, (st) => ({ ...st, outcomes: st.outcomes.filter((y) => y.id !== o.id) })))}
                >
                  <X />
                </Button>
              </div>
            </li>
          )
        })}
      </ul>
      <form
        className="flex flex-wrap gap-2"
        onSubmit={(e) => {
          e.preventDefault()
          if (!text.trim()) return
          update(patchStep(s.id, (st) => ({ ...st, outcomes: [...st.outcomes, { id: uid("o"), text: text.trim(), who, done: null, acks: {} }] })))
          setText("")
        }}
      >
        <label className="sr-only" htmlFor={`oa-${s.id}`}>
          Thêm kết quả cần đạt
        </label>
        <Input id={`oa-${s.id}`} value={text} onChange={(e) => setText(e.target.value)} placeholder="+ Thêm kết quả cần đạt" className="min-w-[220px] flex-1" />
        <WhoSelect cfg={cfg} process={p} id={`oaw-${s.id}`} label="Giao cho" value={who} onChange={setWho} className="h-9" />
        <Button type="submit" variant="outline">
          Thêm
        </Button>
      </form>
    </div>
  )
}
