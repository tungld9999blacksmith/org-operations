import * as React from "react"
import { AlertTriangle, Check, ChevronRight, FileText, Plus, ScanSearch, Users, X } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { Avatar } from "@/shared/components/primitives"
import { StatusBadge, Tag } from "@/shared/components/status-badge"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { ReasonDialog } from "@/shared/components/reason-dialog"
import { useToast } from "@/shared/components/toast"
import type { IntakeKind, ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, sortedSteps, stepDate } from "@/shared/process-engine/engine"
import { NEW_PERSON, patchStep, type Update } from "@/shared/process-engine/mutations"
import type { Process, Step } from "@/shared/process-engine/types"
import { OutcomeList } from "@/shared/process-engine/components/outcome-list"
import { OwnerBlock } from "@/shared/process-engine/components/owner-block"
import { addWorkingDays, dayLabel, fmtDate } from "@/shared/lib/dates"

type Props = {
  cfg: ProcessConfig
  process: Process
  step: Step
  update: Update
  onOpenPerson: (id: string) => void
  onCreateTicket: (person: string | null) => void
  onViewTicket: () => void
  onIntake: (kind: IntakeKind) => void
}

/** Content of a step: expected results, time, location, tasks of people in the process, person in charge, documents, per-person differences. */
export function StepDetails(props: Props) {
  return props.step.kind === "people" ? <PeopleStep {...props} /> : <ActivityStep {...props} />
}

function ActivityStep(props: Props) {
  const { cfg, process: p, step: s, update } = props
  const toast = useToast()
  const [dialog, setDialog] = React.useState<"variant" | "delete" | null>(null)
  const [variantKey, setVariantKey] = React.useState(Object.keys(cfg.variants)[0])
  const set = (patch: Partial<Step>) => update(patchStep(s.id, (st) => ({ ...st, ...patch })))
  const variant = s.variant ? cfg.variants[s.variant] : null

  return (
    <div className="flex flex-col gap-4">
      <div>
        <div className="hrm-subtitle2">{s.title}</div>
        <div className="hrm-caption">
          {s.deadlineOnly ? `Due ${s.start}` : `${s.start}${s.end ? "–" + s.end : ""}`} · {fmtDate(stepDate(p, s))} · {s.place || "No location yet"}
        </div>
        <div className="mt-1 flex flex-wrap gap-1.5">
          {s.variant && <Tag icon={Users}>Different per person</Tag>}
          {s.docs.length > 0 && <Tag icon={FileText}>{s.docs.length} documents</Tag>}
        </div>
      </div>
      <OutcomeList cfg={cfg} process={p} step={s} update={update} />
      <Field label="Step name" htmlFor={`ti-${s.id}`}>
        <Input id={`ti-${s.id}`} value={s.title} onChange={(e) => set({ title: e.target.value })} />
      </Field>
      <div className="grid grid-cols-2 gap-3 md:grid-cols-4">
        <Field label="Date" htmlFor={`dy-${s.id}`}>
          <NativeSelect id={`dy-${s.id}`} value={s.offset} onChange={(e) => set({ offset: Number(e.target.value) })}>
            {cfg.dayOptions.map((d) => (
              <option key={d} value={d}>
                {dayLabel(d, cfg.anchorShort)} · {fmtDate(addWorkingDays(anchorOf(p), d))}
              </option>
            ))}
          </NativeSelect>
        </Field>
        <Field label={s.deadlineOnly ? "Due at" : "Start"} htmlFor={`sa-${s.id}`}>
          <Input id={`sa-${s.id}`} type="time" value={s.start} onChange={(e) => set({ start: e.target.value })} />
        </Field>
        <Field label="End" htmlFor={`en-${s.id}`}>
          <Input id={`en-${s.id}`} type="time" value={s.end} disabled={s.deadlineOnly} onChange={(e) => set({ end: e.target.value })} />
        </Field>
        <Field label="Type">
          <label className="flex min-h-[36px] items-center gap-2">
            <Checkbox checked={s.deadlineOnly} onChange={(e) => set({ deadlineOnly: e.target.checked, end: e.target.checked ? "" : s.end })} />
            Task with a deadline
          </label>
        </Field>
      </div>
      <Field label="Location" htmlFor={`pl-${s.id}`}>
        <Input id={`pl-${s.id}`} value={s.place} onChange={(e) => set({ place: e.target.value })} aria-invalid={!s.place} />
      </Field>
      <Field
        label={`${cfg.peopleLabel} needs to do or prepare`}
        htmlFor={`nv-${s.id}`}
        hint={`Shown in the portal for ${cfg.module === "onboarding" ? "new employees" : "leavers"} and on the shared tracking screen.`}
      >
        <Textarea id={`nv-${s.id}`} rows={2} value={s.personAction} onChange={(e) => set({ personAction: e.target.value })} />
      </Field>
      {s.owner && <OwnerBlock cfg={cfg} step={s} update={update} onCreateTicket={props.onCreateTicket} onViewTicket={props.onViewTicket} />}
      <Field label="Attached documents">
        <div className="flex flex-wrap items-center gap-1.5">
          {s.docs.map((d) => {
            const L = p.library.find((x) => x.id === d)
            return L ? (
              <span key={d} className="inline-flex min-h-[36px] items-center gap-1 rounded-sm border border-stroke2 bg-bg1 pr-0.5 pl-2 text-[12px]">
                <FileText className="size-3.5" aria-hidden />
                {L.name}
                <Button variant="ghost" size="icon-xs" aria-label={`Remove ${L.name}`} onClick={() => set({ docs: s.docs.filter((x) => x !== d) })}>
                  <X />
                </Button>
              </span>
            ) : null
          })}
          <label className="sr-only" htmlFor={`ad-${s.id}`}>
            Attach document
          </label>
          <NativeSelect
            id={`ad-${s.id}`}
            value=""
            className="w-auto text-[13px]"
            onChange={(e) => e.target.value && set({ docs: [...s.docs, e.target.value] })}
          >
            <option value="">+ Attach a document from the library</option>
            {p.library
              .filter((l) => !s.docs.includes(l.id))
              .map((l) => (
                <option key={l.id} value={l.id}>
                  {l.name}
                </option>
              ))}
          </NativeSelect>
        </div>
      </Field>
      {variant ? (
        <div className="flex flex-col gap-2">
          <div className="flex items-center">
            <span className="flex-1 text-[12px] font-semibold text-fg2">{variant.label}</span>
            <Button variant="ghost" size="sm" onClick={() => set({ variant: null })}>
              Turn off
            </Button>
          </div>
          <div className="overflow-x-auto rounded-xl border border-stroke2">
            <table className="w-full min-w-[560px] text-left">
              <thead className="bg-bg2">
                <tr>
                  <th className="px-3 py-2 text-[12px] font-semibold text-fg3">{cfg.peopleLabel}</th>
                  {variant.columns.map((c) => (
                    <th key={c.key} className="px-3 py-2 text-[12px] font-semibold text-fg3">
                      {c.label}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {p.people.length === 0 && (
                  <tr>
                    <td colSpan={variant.columns.length + 1} className="hrm-caption px-3 py-2">
                      Not available yet {cfg.personNoun}.
                    </td>
                  </tr>
                )}
                {p.people.map((x) => (
                  <tr key={x.id} className="border-t border-stroke2">
                    <td className="px-3 py-2">
                      <div className="text-[13px] font-semibold">{x.name}</div>
                      <div className="hrm-caption">{x.title || "No job title yet"}</div>
                    </td>
                    {variant.columns.map((c) => {
                      const v = s.values[x.id]?.[c.key] ?? variant.defaultValue(c.key, x)
                      const setV = (val: string) => set({ values: { ...s.values, [x.id]: { ...(s.values[x.id] ?? {}), [c.key]: val } } })
                      const lab = `${c.label} of ${x.name}`
                      return (
                        <td key={c.key} className="px-3 py-2">
                          {c.kind === "readonly" ? (
                            v
                          ) : c.kind === "select" ? (
                            <NativeSelect aria-label={lab} value={v} onChange={(e) => setV(e.target.value)}>
                              {c.options!.map((o) => (
                                <option key={o}>{o}</option>
                              ))}
                            </NativeSelect>
                          ) : (
                            <Input aria-label={lab} value={v} onChange={(e) => setV(e.target.value)} />
                          )}
                        </td>
                      )
                    })}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : (
        <Button variant="ghost" className="self-start" onClick={() => setDialog("variant")}>
          <Users />
          Turn on "Different per person"
        </Button>
      )}
      <div className="border-t border-stroke2 pt-3">
        <Button
          variant="destructive"
          onClick={() => setDialog("delete")}
        >
          <X />
          Delete step
        </Button>
      </div>
      <Dialog open={dialog === "variant"} onOpenChange={(o) => !o && setDialog(null)}>
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Different per person</DialogTitle>
            <DialogDescription>Select the type of information that differs between {cfg.personNoun} in this step. Steps managed by HR stay the same for everyone.</DialogDescription>
          </DialogHeader>
          <Field label="Type" htmlFor={`vk-${s.id}`}>
            <NativeSelect id={`vk-${s.id}`} value={variantKey} onChange={(e) => setVariantKey(e.target.value)}>
              {Object.entries(cfg.variants).map(([k, v]) => (
                <option key={k} value={k}>
                  {v.label}
                </option>
              ))}
            </NativeSelect>
          </Field>
          <DialogFooter>
            <Button variant="ghost" onClick={() => setDialog(null)}>
              Cancel
            </Button>
            <Button
              onClick={() => {
                set({ variant: variantKey })
                setDialog(null)
              }}
            >
              Turn on
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
      {dialog === "delete" && (
        <ReasonDialog
          title="Delete step"
          description={`Delete "${s.title}" from the plan of every ${cfg.personNoun} in the process.${s.owner && s.owner.state !== "none" ? " Tickets already sent are cancelled and the recipients are notified." : ""}`}
          requiredMessage="Enter the reason for removal."
          confirmLabel="Delete step"
          destructive
          onClose={() => setDialog(null)}
          onConfirm={() => {
            update((x) => {
              const all = sortedSteps(x)
              return { ...x, steps: x.steps.filter((y) => y.id !== s.id), selectedStepId: all[all.findIndex((y) => y.id === s.id) - 1]?.id }
            })
            toast("Step deleted.", "info")
          }}
        />
      )}
    </div>
  )
}

function PeopleStep({ cfg, process: p, step: s, update, onOpenPerson, onIntake }: Props) {
  const miss = p.people.filter((x) => !x.title || !x.dept).length
  const sources = [...new Set(p.people.map((x) => x.source))].join(", ") || "no source yet"
  return (
    <div className="flex flex-col gap-4">
      <div className="flex flex-wrap items-start gap-2">
        <div className="min-w-0 flex-1">
          <div className="hrm-subtitle2">{cfg.peopleStepTitle}</div>
          <div className="hrm-caption">
            {p.people.length} people · {sources}
          </div>
        </div>
        {miss ? (
          <StatusBadge tone="returned" icon={AlertTriangle}>
            {miss} people with missing information
          </StatusBadge>
        ) : p.people.length ? (
          <StatusBadge tone="done" icon={Check}>
            Information complete
          </StatusBadge>
        ) : (
          <StatusBadge tone="rejected" icon={AlertTriangle}>
            No people yet
          </StatusBadge>
        )}
      </div>
      <div className="flex flex-wrap gap-2">
        {cfg.intakeSources.map((src) => (
          <Button key={src.kind} variant={src.kind === "paste" ? "ghost" : "outline"} onClick={() => onIntake(src.kind)}>
            {src.kind === "system" ? <Users /> : src.kind === "excel" ? <FileText /> : src.kind === "ocr" ? <ScanSearch /> : null}
            {src.label}
          </Button>
        ))}
      </div>
      <div className="grid grid-cols-1 gap-2 lg:grid-cols-2">
        {p.people.map((x) => {
          const m = [!x.name && "full name", !x.title && "job title", !x.dept && "department"].filter(Boolean)
          return (
            <button
              key={x.id}
              type="button"
              onClick={() => onOpenPerson(x.id)}
              className="flex items-center gap-3 rounded-xl border border-stroke2 bg-bg1 p-3 text-left hover:shadow-sh2"
              aria-label={`View details of ${x.name}`}
            >
              <Avatar name={x.name} />
              <span className="min-w-0 flex-1">
                <span className="block truncate font-semibold">{x.name || "No full name yet"}</span>
                <span className="hrm-caption block truncate">
                  {x.title || "No job title yet"} · {x.dept || "No department yet"}
                </span>
                <span className="hrm-caption block truncate">
                  Manager: {x.manager || "not available"} · {x.source}
                </span>
                {cfg.personSummary?.(x, p) && <span className="hrm-caption block truncate">{cfg.personSummary(x, p)}</span>}
                {m.length > 0 && (
                  <span className="mt-0.5 flex items-center gap-1 text-[12px] font-semibold text-warn-fg">
                    <AlertTriangle className="size-3" aria-hidden />
                    Missing {m.join(", ")}
                  </span>
                )}
              </span>
              <ChevronRight className="size-4 text-fg3" aria-hidden />
            </button>
          )
        })}
      </div>
      <div className="flex flex-wrap items-center gap-2">
        <Button
          variant="ghost"
          disabled={p.type === "single" && p.people.length >= 1}
          onClick={() => onOpenPerson(NEW_PERSON)}
        >
          <Plus />
          Add person
        </Button>
        {p.type === "single" && p.people.length >= 1 && <span className="hrm-caption">Single-person process. Create a process for several people to add more.</span>}
      </div>
      <OutcomeList cfg={cfg} process={p} step={s} update={update} />
    </div>
  )
}
