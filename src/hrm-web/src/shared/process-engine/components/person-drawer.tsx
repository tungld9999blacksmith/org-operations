import * as React from "react"
import { FileText } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Checkbox, Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { Sheet } from "@/shared/components/ui/sheet"
import { ReasonDialog } from "@/shared/components/reason-dialog"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { nowText, sortedSteps } from "@/shared/process-engine/engine"
import { NEW_PERSON, type Update } from "@/shared/process-engine/mutations"
import type { Person, Process } from "@/shared/process-engine/types"
import { uid } from "@/shared/lib/store"

type Props = { cfg: ProcessConfig; process: Process; personId: string; update: Update; onClose: () => void }

const Section = ({ title, hint, children }: { title: string; hint?: string; children: React.ReactNode }) => (
  <section className="flex flex-col gap-3">
    <div>
      <h3 className="hrm-subtitle2">{title}</h3>
      {hint && <span className="hrm-caption">{hint}</span>}
    </div>
    {children}
  </section>
)

/** Drawer xem và sửa chi tiết một người trong process (D-ONB-02). Nothing is written to the process before "Lưu". */
export function PersonDrawer({ cfg, process: p, personId, update, onClose }: Props) {
  const toast = useToast()
  const isNew = personId === NEW_PERSON
  const [draft, setDraft] = React.useState<Person | null>(() =>
    isNew ? { id: uid("p"), name: "", title: "", dept: "", manager: "", source: "Nhập tay" } : (p.people.find((x) => x.id === personId) ?? null),
  )
  const [vals, setVals] = React.useState<Record<string, Record<string, string>>>({})
  const [acks, setAcks] = React.useState<Record<string, boolean>>({})
  const [err, setErr] = React.useState<Record<string, string>>({})
  const [removing, setRemoving] = React.useState(false)
  if (!draft) return null

  const set = (k: "name" | "title" | "dept" | "manager" | "buddy" | "email" | "phone", v: string) => setDraft({ ...draft, [k]: v })
  const setExtra = (k: string, v: string) => setDraft({ ...draft, extra: { ...(draft.extra ?? {}), [k]: v } })
  const depts = [...new Set([...cfg.peopleDepts, draft.dept].filter(Boolean))]
  // The department variant repeats the basic fields above, so it is left out.
  const variantSteps = sortedSteps(p).filter((s) => s.variant && s.variant !== "dept" && cfg.variants[s.variant])
  const confirmations = isNew ? [] : p.steps.flatMap((step) => step.outcomes.filter((o) => o.who === cfg.peopleLabel).map((outcome) => ({ step, outcome })))
  const hrOnBehalf = `${cfg.hrName} (HR, đánh thay)`

  const extraFields = (section: "basic" | "contact") =>
    cfg.personFields
      ?.filter((f) => (f.section ?? "contact") === section)
      .map((f) => (
        <Field key={f.key} label={f.label} htmlFor={`pd-${f.key}`}>
          {f.options ? (
            <NativeSelect id={`pd-${f.key}`} value={draft.extra?.[f.key] ?? f.options[0]} onChange={(e) => setExtra(f.key, e.target.value)}>
              {f.options.map((o) => (
                <option key={o}>{o}</option>
              ))}
            </NativeSelect>
          ) : (
            <Input id={`pd-${f.key}`} value={draft.extra?.[f.key] ?? ""} placeholder={f.placeholder} onChange={(e) => setExtra(f.key, e.target.value)} />
          )}
        </Field>
      ))

  const save = () => {
    const e: Record<string, string> = {}
    if (!draft.name.trim()) e.name = "Nhập họ và tên."
    if (!draft.title.trim()) e.title = "Nhập chức danh."
    if (!draft.dept) e.dept = "Chọn phòng ban."
    if (draft.email?.trim() && !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(draft.email.trim())) e.email = "Nhập email đúng dạng ten@congty.vn."
    setErr(e)
    const first = Object.keys(e)[0]
    if (first) {
      document.getElementById(`pd-${first}`)?.focus()
      return
    }
    const person: Person = { ...draft, name: draft.name.trim(), title: draft.title.trim(), manager: draft.manager.trim(), email: draft.email?.trim() }
    const at = nowText(cfg)
    update((x) => ({
      ...x,
      people: isNew ? [...x.people, person] : x.people.map((y) => (y.id === person.id ? person : y)),
      steps: x.steps.map((s) => ({
        ...s,
        values: vals[s.id] ? { ...s.values, [person.id]: { ...(s.values[person.id] ?? {}), ...vals[s.id] } } : s.values,
        outcomes: s.outcomes.map((o) => {
          const on = acks[o.id]
          if (on === undefined || on === !!o.acks[person.id]) return o
          const next = { ...o.acks }
          if (on) next[person.id] = { by: hrOnBehalf, at }
          else delete next[person.id]
          return { ...o, acks: next }
        }),
      })),
    }))
    toast(isNew ? `Đã thêm ${person.name}.` : `Đã lưu hồ sơ ${person.name}.`)
    onClose()
  }

  return (
    <>
      <Sheet
        open
        width={600}
        onOpenChange={(o) => !o && onClose()}
        title={isNew ? `Thêm ${cfg.personNoun}` : draft.name || `${cfg.peopleLabel} chưa có tên`}
        description={isNew ? p.name : [draft.title, draft.dept].filter(Boolean).join(" · ") || "Chưa có chức danh, phòng ban"}
        footer={
          <>
            {!isNew && (
              <Button variant="destructive" onClick={() => setRemoving(true)}>
                Xoá khỏi process
              </Button>
            )}
            <span className="flex-1" />
            <Button variant="ghost" onClick={onClose}>
              Huỷ
            </Button>
            <Button onClick={save}>{isNew ? "Thêm người" : "Lưu"}</Button>
          </>
        }
      >
        <Section title="Thông tin cơ bản">
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <Field label="Họ và tên" htmlFor="pd-name" required error={err.name}>
              <Input id="pd-name" value={draft.name} onChange={(e) => set("name", e.target.value)} aria-invalid={!!err.name} />
            </Field>
            <Field label="Chức danh" htmlFor="pd-title" required error={err.title}>
              <Input id="pd-title" value={draft.title} onChange={(e) => set("title", e.target.value)} aria-invalid={!!err.title} />
            </Field>
            <Field label="Phòng ban" htmlFor="pd-dept" required error={err.dept}>
              <NativeSelect id="pd-dept" value={draft.dept} onChange={(e) => set("dept", e.target.value)} aria-invalid={!!err.dept}>
                <option value="">Chọn phòng ban</option>
                {depts.map((d) => (
                  <option key={d}>{d}</option>
                ))}
              </NativeSelect>
            </Field>
            <Field label="Quản lý trực tiếp" htmlFor="pd-mgr">
              <Input id="pd-mgr" value={draft.manager} placeholder="Chưa có" onChange={(e) => set("manager", e.target.value)} />
            </Field>
            {cfg.module === "onboarding" && (
              <Field label="Buddy" htmlFor="pd-buddy">
                <Input id="pd-buddy" value={draft.buddy ?? ""} placeholder="Chưa có" onChange={(e) => set("buddy", e.target.value)} />
              </Field>
            )}
            {extraFields("basic")}
          </div>
        </Section>
        <Section title={cfg.module === "onboarding" ? "Liên hệ" : "Liên hệ và nghỉ việc"}>
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <Field label="Email cá nhân" htmlFor="pd-email" error={err.email} hint={cfg.module === "onboarding" ? "Dùng để gửi thư chào mừng, mời vào cổng." : undefined}>
              <Input id="pd-email" type="email" value={draft.email ?? ""} placeholder="ten@gmail.com" onChange={(e) => set("email", e.target.value)} aria-invalid={!!err.email} />
            </Field>
            <Field label="Điện thoại" htmlFor="pd-phone">
              <Input id="pd-phone" type="tel" value={draft.phone ?? ""} placeholder="09xx xxx xxx" onChange={(e) => set("phone", e.target.value)} />
            </Field>
            {extraFields("contact")}
          </div>
          {cfg.personSummary?.(draft, p) && <div className="rounded-xl bg-sapphire-tint p-3 text-fg1">{cfg.personSummary(draft, p)}</div>}
        </Section>
        {variantSteps.length > 0 && (
          <Section title="Thông tin riêng theo chặng" hint='Các chặng đang bật "Khác nhau theo người". Sửa ở đây hoặc trong chặng đều như nhau.'>
            {variantSteps.map((s) => {
              const def = cfg.variants[s.variant!]
              return (
                <div key={s.id} className="flex flex-col gap-2 rounded-xl border border-stroke2 bg-bg2 p-3">
                  <div className="font-semibold">{s.title}</div>
                  <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                    {def.columns.map((c) => {
                      const id = `pv-${s.id}-${c.key}`
                      const v = vals[s.id]?.[c.key] ?? s.values[draft.id]?.[c.key] ?? def.defaultValue(c.key, draft)
                      const change = (val: string) => setVals((all) => ({ ...all, [s.id]: { ...(all[s.id] ?? {}), [c.key]: val } }))
                      return (
                        <Field key={c.key} label={c.label} htmlFor={id}>
                          {c.kind === "select" ? (
                            <NativeSelect id={id} value={v} onChange={(e) => change(e.target.value)}>
                              {c.options!.map((o) => (
                                <option key={o}>{o}</option>
                              ))}
                            </NativeSelect>
                          ) : (
                            <Input id={id} value={v} disabled={c.kind === "readonly"} onChange={(e) => change(e.target.value)} />
                          )}
                        </Field>
                      )
                    })}
                  </div>
                </div>
              )
            })}
          </Section>
        )}
        {confirmations.length > 0 && (
          <Section title="Việc người này cần xác nhận">
            <div className="flex flex-col">
              {confirmations.map(({ step, outcome: o }) => {
                const done = o.acks[draft.id]
                return (
                  <label key={o.id} className="flex min-h-[36px] items-start gap-2 py-1.5">
                    <Checkbox className="mt-0.5" checked={acks[o.id] ?? !!done} onChange={(e) => setAcks((a) => ({ ...a, [o.id]: e.target.checked }))} />
                    <span>
                      {o.text}{" "}
                      <span className="hrm-caption">
                        · {step.title}
                        {done ? ` · ${done.by} ${done.at}` : ""}
                      </span>
                    </span>
                  </label>
                )
              })}
            </div>
          </Section>
        )}
        <Section title="Nguồn và hồ sơ">
          <div className="hrm-caption flex items-center gap-1.5">
            <FileText className="size-3.5 shrink-0" aria-hidden />
            Nguồn: {draft.source}
            {draft.source === "OCR" && " · CV lưu trong hồ sơ cá nhân, không vào thư viện chung"}
            {draft.source === "eHiring" && " · đồng bộ từ ứng viên đã nhận offer"}
          </div>
          <Field label="Ghi chú của HR" htmlFor="pd-note">
            <Input id="pd-note" value={draft.extra?.note ?? ""} onChange={(e) => setExtra("note", e.target.value)} placeholder="Ví dụ: cần bàn giao máy sớm vì làm việc từ xa tuần đầu" />
          </Field>
        </Section>
      </Sheet>
      {removing && (
        <ReasonDialog
          title="Xoá khỏi process"
          description={`Xoá ${draft.name || "người này"} khỏi process này. Ticket và lịch đã gửi sẽ được cập nhật lại khi bạn phát hành.`}
          requiredMessage="Nhập lý do xoá."
          confirmLabel="Xoá"
          destructive
          onClose={() => setRemoving(false)}
          onConfirm={() => {
            update((x) => ({ ...x, people: x.people.filter((y) => y.id !== draft.id) }))
            toast(`Đã xoá ${draft.name || "người này"} khỏi process.`, "info")
            onClose()
          }}
        />
      )}
    </>
  )
}
