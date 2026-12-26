import * as React from "react"
import { FileText, Plus, Trash2 } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Checkbox, Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { AiSuggestion, EmptyState, MessageBar, Page, PageHeader } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"
import { ApiError } from "@/shared/api/problem-details"
import { fmtDate, fromIso } from "@/shared/lib/dates"
import type { StepPhase, TemplateResponse, TemplateWriteBody } from "@/modules/onboarding/api/templates.api"
import { isHttpMode } from "@/modules/onboarding/hooks/use-processes"
import { useSaveTemplateMutation, useTemplatesQuery } from "@/modules/onboarding/hooks/use-templates"

type Tpl = { name: string; scope: string; tasks: number; optional: number; version: string; from: string; inUse: number }
const TPL0: Tpl[] = [
  { name: "Technology Division · Hanoi", scope: "Development, Infrastructure, Quality Assurance · probation", tasks: 31, optional: 7, version: "v3", from: "01/10/2026", inUse: 3 },
  { name: "Office Division · Hanoi", scope: "Human Resources, Accounting, Administration", tasks: 27, optional: 6, version: "v2", from: "15/08/2026", inUse: 1 },
  { name: "Office Division · Ho Chi Minh City", scope: "Office departments in Ho Chi Minh City", tasks: 27, optional: 6, version: "v2", from: "15/08/2026", inUse: 1 },
  { name: "Operations · Hai Phong", scope: "Factory, shifts, personal protective equipment", tasks: 29, optional: 5, version: "v1", from: "01/06/2026", inUse: 1 },
  { name: "Intern", scope: "All divisions · 3-month internship", tasks: 14, optional: 3, version: "v1", from: "01/06/2026", inUse: 0 },
]

/** P-ONB-08 Onboarding templates (UC-ONB-01): editing a template creates a new version; running cases keep the old one (BR-ONB-02). */
export function TemplatesPage() {
  return isHttpMode ? <HttpTemplatesPage /> : <MockTemplatesPage />
}

const HEADER = {
  breadcrumb: "Onboarding › Onboarding templates",
  title: "Onboarding templates",
  description: "Standard task sets by division, location and contract type. Editing a template does not affect running cases (UC-ONB-01, BR-ONB-02).",
}

function MockTemplatesPage() {
  const toast = useToast()
  const [rows, setRows] = React.useState(TPL0)
  const [ai, setAi] = React.useState(true)
  const soon = () => toast("Prototype: the template editor has not been built yet.", "info")
  return (
    <Page>
      <PageHeader
        {...HEADER}
        actions={
          <Button onClick={soon}>
            <Plus />
            Create template
          </Button>
        }
      />
      {ai && (
        <AiSuggestion
          applyLabel="Add to template (creates version 4)"
          onApply={() => {
            setRows((r) => r.map((t, i) => (i === 0 ? { ...t, tasks: t.tasks + 1, version: "v4 (from 18/11/2026)" } : t)))
            setAi(false)
            toast("Created version 4 of the template Technology Division · Hanoi. Running cases keep the old version.")
          }}
          onDismiss={() => setAi(false)}
        >
          In 8 of the last 10 cases using the template "Technology Division · Hanoi" , HR manually added the task "Grant source repository access". Consider adding this task to the template, assigned to IT, due D-1.
        </AiSuggestion>
      )}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[860px] text-left" aria-label="Onboarding templates">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Template", "Applies to", "Tasks", "Version", "Effective from", "Cases using it"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.map((t) => (
              <tr key={t.name} tabIndex={0} className="cursor-pointer border-b border-stroke2 last:border-0 hover:bg-bg3" onClick={soon} onKeyDown={(e) => e.key === "Enter" && soon()}>
                <td className="px-3 py-2 font-semibold">{t.name}</td>
                <td className="px-3 py-2">{t.scope}</td>
                <td className="px-3 py-2 tabular-nums">
                  {t.tasks} tasks
                  <div className="hrm-caption">
                    {t.tasks - t.optional} required · {t.optional} optional
                  </div>
                </td>
                <td className="px-3 py-2">{t.version}</td>
                <td className="px-3 py-2 tabular-nums">{t.from}</td>
                <td className="px-3 py-2 tabular-nums">{t.inUse}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </Page>
  )
}

/** Editing target: null = closed, "new" = createTemplate, a row = updateTemplate (new version). */
type Editing = null | "new" | TemplateResponse

function HttpTemplatesPage() {
  const query = useTemplatesQuery()
  const [editing, setEditing] = React.useState<Editing>(null)
  const rows = query.data?.items ?? []

  return (
    <Page>
      <PageHeader
        {...HEADER}
        actions={
          <Button onClick={() => setEditing("new")}>
            <Plus />
            Create template
          </Button>
        }
      />
      {query.isError && (
        <MessageBar intent="error">
          {query.error instanceof ApiError && query.error.status === 403 ? "Only HR Onboarding can view templates." : "Could not load the template list. Reload the page to try again."}
        </MessageBar>
      )}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[640px] text-left" aria-label="Onboarding templates">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Template", "Steps", "Version", "Effective from"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.map((t) => (
              <tr
                key={t.id}
                tabIndex={0}
                className="cursor-pointer border-b border-stroke2 last:border-0 hover:bg-bg3"
                onClick={() => setEditing(t)}
                onKeyDown={(e) => e.key === "Enter" && setEditing(t)}
              >
                <td className="px-3 py-2 font-semibold">{t.name}</td>
                <td className="px-3 py-2 tabular-nums">{t.stepCount} step</td>
                <td className="px-3 py-2 tabular-nums">v{t.versionNo}</td>
                <td className="px-3 py-2 tabular-nums">{fmtDate(fromIso(t.effectiveFrom))}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {query.isPending && <EmptyState icon={FileText} title="Loading templates…" />}
        {query.isSuccess && rows.length === 0 && (
          <EmptyState icon={FileText} title="No templates yet">
            <p>Create the first template so new processes generate steps automatically.</p>
            <Button variant="outline" className="mt-3" onClick={() => setEditing("new")}>
              <Plus />
              Create template
            </Button>
          </EmptyState>
        )}
      </div>
      {editing && <TemplateDialog target={editing} onClose={() => setEditing(null)} />}
    </Page>
  )
}

type StepRow = { key: number; title: string; phase: StepPhase; dayOffset: string; start: string; end: string; departmentId: string; createsTicket: boolean; outcomes: string }

const PHASES: [StepPhase, string][] = [
  ["BEFORE", "Before the start date"],
  ["DAY1", "Day one"],
  ["WEEK1", "First week"],
]

let rowKey = 0
const emptyStep = (): StepRow => ({ key: ++rowKey, title: "", phase: "BEFORE", dayOffset: "0", start: "", end: "", departmentId: "", createsTicket: true, outcomes: "" })

/**
 * Create a template or save a new version. getTemplate does not exist in the contract yet, so a new version
 * starts with the name and date of the latest one but with empty steps (FE-ONB-006-Q1).
 */
function TemplateDialog({ target, onClose }: { target: Exclude<Editing, null>; onClose: () => void }) {
  const toast = useToast()
  const save = useSaveTemplateMutation()
  const existing = target === "new" ? null : target
  const [name, setName] = React.useState(existing?.name ?? "")
  const [positionGroup, setPositionGroup] = React.useState("")
  const [effectiveFrom, setEffectiveFrom] = React.useState("")
  const [steps, setSteps] = React.useState<StepRow[]>([emptyStep()])
  const [errors, setErrors] = React.useState<Record<string, string>>({})

  const setStep = (key: number, patch: Partial<StepRow>) => setSteps((all) => all.map((s) => (s.key === key ? { ...s, ...patch } : s)))

  const submit = () => {
    const e: Record<string, string> = {}
    if (!name.trim()) e.name = "Enter the template name."
    if (!effectiveFrom) e.effectiveFrom = "Select the effective date."
    steps.forEach((s, i) => {
      if (!s.title.trim()) e[`steps[${i}].title`] = "Enter the step name."
      if (!/^\d+$/.test(s.departmentId)) e[`steps[${i}].defaultDepartmentId`] = "Enter the ID of the responsible department (number)."
      if (!/^-?\d+$/.test(s.dayOffset)) e[`steps[${i}].dayOffset`] = "Enter the number of working days relative to D0, for example -2."
      if (s.start && s.end && s.end <= s.start) e[`steps[${i}].endTime`] = "The end time must be after the start time."
    })
    setErrors(e)
    if (Object.keys(e).length) return

    const body: TemplateWriteBody = {
      name: name.trim(),
      positionGroup: positionGroup.trim() || null,
      departmentId: null,
      location: null,
      contractType: null,
      effectiveFrom,
      steps: steps.map((s) => ({
        title: s.title.trim(),
        phase: s.phase,
        dayOffset: Number(s.dayOffset),
        startTime: s.start || null,
        endTime: s.end || null,
        defaultDepartmentId: Number(s.departmentId),
        required: true,
        createsTicket: s.createsTicket,
        outcomes: s.outcomes.split("\n").map((o) => o.trim()).filter(Boolean),
      })),
    }

    save.mutate(
      { templateId: existing ? Number(existing.id) : undefined, body },
      {
        onSuccess: (t) => {
          toast(existing ? `Saved version ${t.versionNo} of template "${t.name}". Running cases keep the old version.` : `Created template "${t.name}".`)
          onClose()
        },
        onError: (err) => {
          if (err instanceof ApiError) {
            const fieldErrors = Object.fromEntries(Object.entries(err.problem.errors ?? {}).map(([k, v]) => [k, v[0]]))
            setErrors({ ...fieldErrors, form: err.problem.detail ?? err.problem.title })
          } else {
            setErrors({ form: "Could not save the template. Check the connection and try again." })
          }
        },
      },
    )
  }

  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-3xl">
        <DialogHeader>
          <DialogTitle>{existing ? `Create version ${Number(existing.versionNo) + 1} · ${existing.name}` : "Create onboarding template"}</DialogTitle>
          <DialogDescription>Processes created from today use the version effective on the creation date. Existing processes keep the old version (BR-ONB-02).</DialogDescription>
        </DialogHeader>
        {existing && <MessageBar intent="info">Enter the step list again for the new version; this screen cannot load the steps of the current version yet.</MessageBar>}
        {errors.form && <MessageBar intent="error">{errors.form}</MessageBar>}
        <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
          <Field label="Template name" htmlFor="tpl-name" required error={errors.name}>
            <Input id="tpl-name" value={name} onChange={(e) => setName(e.target.value)} placeholder="Technology Division · Hanoi" aria-invalid={!!errors.name} />
          </Field>
          <Field label="Position group" htmlFor="tpl-group" error={errors.positionGroup}>
            <Input id="tpl-group" value={positionGroup} onChange={(e) => setPositionGroup(e.target.value)} placeholder="Engineering" />
          </Field>
          <Field label="Effective from" htmlFor="tpl-from" required error={errors.effectiveFrom}>
            <Input id="tpl-from" type="date" value={effectiveFrom} onChange={(e) => setEffectiveFrom(e.target.value)} aria-invalid={!!errors.effectiveFrom} />
          </Field>
        </div>
        <div className="flex flex-col gap-3">
          {steps.map((s, i) => (
            <fieldset key={s.key} className="rounded-lg border border-stroke2 p-3">
              <legend className="px-1 text-[12px] font-semibold text-fg2">Steps {i + 1}</legend>
              <div className="grid grid-cols-1 gap-3 md:grid-cols-4">
                <Field label="Step name" htmlFor={`st-title-${s.key}`} required error={errors[`steps[${i}].title`]} className="md:col-span-2">
                  <Input id={`st-title-${s.key}`} value={s.title} onChange={(e) => setStep(s.key, { title: e.target.value })} placeholder="Sign probation contract" />
                </Field>
                <Field label="Phase" htmlFor={`st-phase-${s.key}`}>
                  <NativeSelect id={`st-phase-${s.key}`} value={s.phase} onChange={(e) => setStep(s.key, { phase: e.target.value as StepPhase })}>
                    {PHASES.map(([v, l]) => (
                      <option key={v} value={v}>
                        {l}
                      </option>
                    ))}
                  </NativeSelect>
                </Field>
                <Field label="Days from D0" htmlFor={`st-off-${s.key}`} required error={errors[`steps[${i}].dayOffset`]}>
                  <Input id={`st-off-${s.key}`} inputMode="numeric" value={s.dayOffset} onChange={(e) => setStep(s.key, { dayOffset: e.target.value })} />
                </Field>
                <Field label="Start" htmlFor={`st-start-${s.key}`}>
                  <Input id={`st-start-${s.key}`} type="time" value={s.start} onChange={(e) => setStep(s.key, { start: e.target.value })} />
                </Field>
                <Field label="End" htmlFor={`st-end-${s.key}`} error={errors[`steps[${i}].endTime`]}>
                  <Input id={`st-end-${s.key}`} type="time" value={s.end} onChange={(e) => setStep(s.key, { end: e.target.value })} />
                </Field>
                <Field label="Responsible department ID" htmlFor={`st-dept-${s.key}`} required error={errors[`steps[${i}].defaultDepartmentId`]}>
                  <Input id={`st-dept-${s.key}`} inputMode="numeric" value={s.departmentId} onChange={(e) => setStep(s.key, { departmentId: e.target.value })} placeholder="31" />
                </Field>
                <label className="flex min-h-[36px] items-center gap-2 self-end text-[14px]">
                  <Checkbox checked={s.createsTicket} onChange={(e) => setStep(s.key, { createsTicket: e.target.checked })} />
                  Create ticket
                </label>
                <Field label="Expected results (one per line)" htmlFor={`st-out-${s.key}`} className="md:col-span-3">
                  <textarea id={`st-out-${s.key}`} className="hrm-field-input min-h-16" value={s.outcomes} onChange={(e) => setStep(s.key, { outcomes: e.target.value })} placeholder="Signed contract" />
                </Field>
                <Button
                  variant="destructive"
                  className="self-end"
                  disabled={steps.length === 1}
                  onClick={() => setSteps((all) => all.filter((x) => x.key !== s.key))}
                >
                  <Trash2 />
                  Delete step
                </Button>
              </div>
            </fieldset>
          ))}
          <Button variant="outline" className="self-start" onClick={() => setSteps((all) => [...all, emptyStep()])}>
            <Plus />
            Add step
          </Button>
        </div>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button onClick={submit} disabled={save.isPending}>
            {existing ? "Save new version" : "Create template"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
