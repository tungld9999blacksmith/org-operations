import * as React from "react"

import { Button } from "@/components/ui/button"
import { Field, Input, NativeSelect } from "@/components/ui/field"
import { Sheet } from "@/components/ui/sheet"
import { useToast } from "@/components/hrm/toast"
import type { ProcessConfig } from "@/features/process-engine/config"
import { patchPerson, type Update } from "@/features/process-engine/mutations"
import type { Person, Process } from "@/features/process-engine/types"

/** Drawer to view and edit the details of one person in a process (D-ONB-02). The card in the documents step shows only basic information. */
export function PersonDrawer({ cfg, process: p, personId, update, onClose }: { cfg: ProcessConfig; process: Process; personId: string | null; update: Update; onClose: () => void }) {
  const toast = useToast()
  const person = p.people.find((x) => x.id === personId) ?? null
  const [draft, setDraft] = React.useState<Person | null>(person)
  const [err, setErr] = React.useState<string | null>(null)
  if (!person || !draft) return null
  const set = (k: keyof Person, v: string) => setDraft({ ...draft, [k]: v })
  const setExtra = (k: string, v: string) => setDraft({ ...draft, extra: { ...(draft.extra ?? {}), [k]: v } })
  const depts = [...new Set([...cfg.members.map((m) => m.dept), "Software Development", "Quality Assurance", "Infrastructure", "Accounting", "Design", "Sales", draft.dept].filter(Boolean))]

  return (
    <Sheet
      open
      onOpenChange={(o) => !o && onClose()}
      title={draft.name || `${cfg.peopleLabel} no name yet`}
      description={`Source: ${draft.source}`}
      footer={
        <>
          <Button
            variant="destructive"
            disabled={p.type === "single"}
            onClick={() => {
              update((x) => ({ ...x, people: x.people.filter((y) => y.id !== person.id) }))
              toast(`Removed ${person.name} from the process.`, "info")
              onClose()
            }}
          >
            Remove from process
          </Button>
          <span className="flex-1" />
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button
            onClick={() => {
              if (!draft.name.trim()) {
                setErr("Enter the full name.")
                return
              }
              update(patchPerson(person.id, () => draft))
              toast("Information saved.")
              onClose()
            }}
          >
            Save
          </Button>
        </>
      }
    >
      <Field label="Full name" htmlFor="pd-name" required error={err}>
        <Input id="pd-name" value={draft.name} onChange={(e) => set("name", e.target.value)} aria-invalid={!!err} />
      </Field>
      <div className="grid grid-cols-2 gap-3">
        <Field label="Job title" htmlFor="pd-title">
          <Input id="pd-title" value={draft.title} onChange={(e) => set("title", e.target.value)} />
        </Field>
        <Field label="Department" htmlFor="pd-dept">
          <NativeSelect id="pd-dept" value={draft.dept} onChange={(e) => set("dept", e.target.value)}>
            <option value="">Select department</option>
            {depts.map((d) => (
              <option key={d}>{d}</option>
            ))}
          </NativeSelect>
        </Field>
        <Field label="Direct manager" htmlFor="pd-mgr">
          <Input id="pd-mgr" value={draft.manager} onChange={(e) => set("manager", e.target.value)} />
        </Field>
        {cfg.module === "onboarding" && (
          <Field label="Buddy" htmlFor="pd-buddy">
            <Input id="pd-buddy" value={draft.buddy ?? ""} onChange={(e) => set("buddy", e.target.value)} />
          </Field>
        )}
        <Field label="Email" htmlFor="pd-mail">
          <Input id="pd-mail" type="email" value={draft.email ?? ""} onChange={(e) => set("email", e.target.value)} />
        </Field>
        <Field label="Phone" htmlFor="pd-phone">
          <Input id="pd-phone" value={draft.phone ?? ""} onChange={(e) => set("phone", e.target.value)} />
        </Field>
        {cfg.personFields?.map((f) => (
          <Field key={f.key} label={f.label} htmlFor={`pd-${f.key}`}>
            {f.options ? (
              <NativeSelect id={`pd-${f.key}`} value={draft.extra?.[f.key] ?? ""} onChange={(e) => setExtra(f.key, e.target.value)}>
                {f.options.map((o) => (
                  <option key={o}>{o}</option>
                ))}
              </NativeSelect>
            ) : (
              <Input id={`pd-${f.key}`} value={draft.extra?.[f.key] ?? ""} onChange={(e) => setExtra(f.key, e.target.value)} />
            )}
          </Field>
        ))}
      </div>
      {cfg.personSummary?.(draft, p) && <div className="rounded-xl bg-sapphire-tint p-3 text-fg1">{cfg.personSummary(draft, p)}</div>}
    </Sheet>
  )
}
