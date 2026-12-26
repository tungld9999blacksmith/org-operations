import * as React from "react"
import { Plus } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { TimeStatusBadge } from "@/shared/components/time-status-badge"
import type { IntakeKind, ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, lateSteps, outcomeDone, ownerLevel, sortedSteps, stepTime, ticketStats, type OwnerLevel } from "@/shared/process-engine/engine"
import { addStep, type Update } from "@/shared/process-engine/mutations"
import type { Process, Step } from "@/shared/process-engine/types"
import { StepDetails } from "@/shared/process-engine/components/step-details"
import { dayLabel, fmtDate, fmtTime } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

const LEVEL: Record<OwnerLevel, { ring: string; dot: string; text: string }> = {
  ok: { ring: "border-ok-fg", dot: "bg-ok-fg", text: "accepted by recipient" },
  wait: { ring: "border-sapphire-fg", dot: "bg-sapphire-fg", text: "waiting for response" },
  warn: { ring: "border-warn-fg", dot: "bg-warn-fg", text: "need action" },
}

type Props = {
  cfg: ProcessConfig
  process: Process
  update: Update
  onOpenPerson: (id: string) => void
  onCreateTicket: (step: Step, person: string | null) => void
  onViewTicket: (step: Step) => void
  onIntake: (kind: IntakeKind) => void
}

/** Step timeline: numbered horizontal stepper (role=tablist); selecting a number opens the step content, which scrolls separately. */
export function StepTimeline({ cfg, process: p, update, onOpenPerson, onCreateTicket, onViewTicket, onIntake }: Props) {
  const steps = sortedSteps(p)
  const selId = steps.some((s) => s.id === p.selectedStepId) ? p.selectedStepId! : steps[0]?.id
  const idx = steps.findIndex((s) => s.id === selId)
  const cur = steps[idx]
  const tabRefs = React.useRef<Record<string, HTMLButtonElement | null>>({})
  const select = (id: string, focus = false) => {
    update((x) => ({ ...x, selectedStepId: id }))
    if (focus) requestAnimationFrame(() => tabRefs.current[id]?.focus())
  }

  const groups: { label: string; items: [Step, number][] }[] = []
  steps.forEach((s, i) => {
    const g = cfg.groupOf(s, anchorOf(p))
    if (!groups.length || groups[groups.length - 1].label !== g) groups.push({ label: g, items: [] })
    groups[groups.length - 1].items.push([s, i])
  })
  const t = ticketStats(p)
  const nLate = lateSteps(p, cfg).length

  const onKey = (e: React.KeyboardEvent) => {
    const k = { ArrowRight: 1, ArrowLeft: -1 }[e.key as "ArrowRight" | "ArrowLeft"]
    let j: number | null = null
    if (k) j = Math.min(steps.length - 1, Math.max(0, idx + k))
    if (e.key === "Home") j = 0
    if (e.key === "End") j = steps.length - 1
    if (j !== null) {
      e.preventDefault()
      select(steps[j].id, true)
    }
  }

  return (
    <section className="flex min-h-0 flex-1 flex-col rounded-xl border border-stroke2 bg-bg1" aria-label="Step timeline">
      <header className="flex flex-wrap items-center gap-x-3 gap-y-1 border-b border-stroke2 px-4 py-3">
        <h2 className="hrm-subtitle2">Step timeline</h2>
        <span className="hrm-caption">
          · {steps.length - 1} steps · {t.ok}/{t.total} tickets accepted
          {nLate > 0 && <span className="font-semibold text-err-fg"> · {nLate} steps overdue</span>}
        </span>
        <span className="flex-1" />
        <span className="hrm-caption flex flex-wrap gap-3" aria-hidden>
          <span className="flex items-center gap-1"><i className="size-2 rounded-full bg-ok-fg" />Accepted by recipient</span>
          <span className="flex items-center gap-1"><i className="size-2 rounded-full bg-sapphire-fg" />Waiting for response</span>
          <span className="flex items-center gap-1"><i className="size-2 rounded-full bg-warn-fg" />Needs action</span>
          <span className="flex items-center gap-1"><i className="size-2 rounded-full bg-err-fg" />! Overdue</span>
        </span>
      </header>

      <div className="flex items-end gap-2 overflow-x-auto border-b border-stroke2 px-4 pt-2 pb-3" role="tablist" aria-label="Steps" onKeyDown={onKey}>
        {groups.map((g) => (
          <div key={g.label} className="flex flex-col gap-1" style={{ flex: `${g.items.length} 0 auto` }}>
            <div className="hrm-caption border-l-2 border-stroke1 pl-1.5 whitespace-nowrap">{g.label}</div>
            <div className="flex">
              {g.items.map(([s, i]) => {
                const lv = LEVEL[ownerLevel(p, s)]
                const ts = stepTime(p, s, cfg)
                const sel = s.id === selId
                const cap =
                  s.kind === "people" ? "Case" : s.deadlineOnly ? `due ${dayLabel(s.offset, cfg.anchorShort)}` : s.offset === 0 ? s.start : dayLabel(s.offset, cfg.anchorShort)
                return (
                  <button
                    key={s.id}
                    ref={(el) => {
                      tabRefs.current[s.id] = el
                    }}
                    type="button"
                    role="tab"
                    aria-selected={sel}
                    aria-controls="step-pane"
                    tabIndex={sel ? 0 : -1}
                    title={s.kind === "people" ? cfg.peopleStepTitle : s.title}
                    aria-label={`Step ${i + 1}: ${s.title}, ${lv.text}, ${ts.status === "OVERDUE" ? "overdue" : ""}`}
                    onClick={() => select(s.id, true)}
                    className="group relative flex min-w-[72px] flex-1 flex-col items-center gap-1 px-1"
                  >
                    <span className="absolute top-[15px] right-1/2 left-[-50%] h-0.5 bg-stroke2 group-first:hidden" aria-hidden />
                    <span
                      className={cn(
                        "relative z-[1] flex size-8 items-center justify-center rounded-full border-2 bg-bg1 font-semibold tabular-nums",
                        lv.ring,
                        sel && "border-brand bg-brand text-white",
                      )}
                    >
                      {i + 1}
                      <span className={cn("absolute -top-0.5 -right-0.5 size-2.5 rounded-full border-2 border-bg1", lv.dot)} aria-hidden />
                      {ts.status === "OVERDUE" && (
                        <span className="absolute -bottom-1 -left-1 flex size-4 items-center justify-center rounded-full border-2 border-bg1 bg-err-fg text-[10px] font-bold text-white" aria-hidden>
                          !
                        </span>
                      )}
                    </span>
                    <span
                      className={cn(
                        "text-[12px] whitespace-nowrap",
                        ts.status === "OVERDUE" ? "font-semibold text-err-fg" : ts.status === "DUE_SOON" ? "font-semibold text-warn-fg" : sel ? "font-semibold text-brand-fg" : "text-fg3",
                      )}
                    >
                      {ts.status === "OVERDUE" ? "Overdue" : ts.status === "DUE_SOON" ? "Due soon" : cap}
                    </span>
                  </button>
                )
              })}
            </div>
          </div>
        ))}
        <Button
          variant="ghost"
          size="icon"
          aria-label="Add step"
          title="Add step"
          className="mb-5 shrink-0 rounded-full border border-dashed border-stroke1"
          onClick={() => {
            const outcome = (text: string, who: string) => ({ id: uid("o"), text, who, done: null, acks: {} })
            update(
              addStep({
                title: "New step",
                offset: 0,
                start: "16:00",
                end: "16:30",
                deadlineOnly: false,
                place: "",
                personAction: "",
                owner: { mode: "dept", dept: cfg.ownerDepts[0], state: "none" },
                docs: [],
                variant: null,
                outcomes: [outcome("Complete step", cfg.ownerDepts[0]), outcome("Confirm attendance or receipt", cfg.peopleLabel)],
              }),
            )
          }}
        >
          <Plus />
        </Button>
      </div>

      {cur && (
        <div id="step-pane" role="tabpanel" aria-label={cur.title} className="flex min-h-0 flex-1 flex-col">
          <div className="flex flex-wrap items-center gap-2 px-4 pt-3">
            <span className="hrm-caption">
              Steps {idx + 1}/{steps.length} · {cfg.groupOf(cur, anchorOf(p))} · Results {cur.outcomes.filter((o) => outcomeDone(p, o, cfg)).length}/{cur.outcomes.length}
            </span>
            {(() => {
              const ts = stepTime(p, cur, cfg)
              return (
                <>
                  <TimeStatusBadge info={ts} />
                  <span className="hrm-caption">
                    due {fmtDate(ts.dueAt)} {fmtTime(ts.dueAt)}
                  </span>
                </>
              )
            })()}
            <span className="flex-1" />
            <Button variant="ghost" size="sm" disabled={idx === 0} onClick={() => select(steps[idx - 1].id)}>
              ‹ Previous
            </Button>
            <Button variant="ghost" size="sm" disabled={idx === steps.length - 1} onClick={() => select(steps[idx + 1].id)}>
              Sau ›
            </Button>
          </div>
          <div className="min-h-0 flex-1 overflow-y-auto p-4">
            <StepDetails
              key={cur.id}
              onIntake={onIntake}
              cfg={cfg}
              process={p}
              step={cur}
              update={update}
              onOpenPerson={onOpenPerson}
              onCreateTicket={(person) => onCreateTicket(cur, person)}
              onViewTicket={() => onViewTicket(cur)}
            />
          </div>
        </div>
      )}
    </section>
  )
}
