import * as React from "react"

import { Button } from "@/shared/components/ui/button"
import { Field, Input, NativeSelect } from "@/shared/components/ui/field"
import { Sheet } from "@/shared/components/ui/sheet"
import { useToast } from "@/shared/components/toast"
import type { ProcessConfig } from "@/shared/process-engine/config"
import { patchPerson, type Update } from "@/shared/process-engine/mutations"
import type { Person, Process } from "@/shared/process-engine/types"

/** Drawer xem và sửa chi tiết một người trong process (D-ONB-02). Thẻ ở chặng hồ sơ chỉ hiện thông tin cơ bản. */
export function PersonDrawer({ cfg, process: p, personId, update, onClose }: { cfg: ProcessConfig; process: Process; personId: string | null; update: Update; onClose: () => void }) {
  const toast = useToast()
  const person = p.people.find((x) => x.id === personId) ?? null
  const [draft, setDraft] = React.useState<Person | null>(person)
  const [err, setErr] = React.useState<string | null>(null)
  if (!person || !draft) return null
  const set = (k: keyof Person, v: string) => setDraft({ ...draft, [k]: v })
  const setExtra = (k: string, v: string) => setDraft({ ...draft, extra: { ...(draft.extra ?? {}), [k]: v } })
  const depts = [...new Set([...cfg.members.map((m) => m.dept), "Phòng Phát triển phần mềm", "Phòng Kiểm thử", "Phòng Hạ tầng", "Phòng Kế toán", "Phòng Thiết kế", "Phòng Kinh doanh", draft.dept].filter(Boolean))]

  return (
    <Sheet
      open
      onOpenChange={(o) => !o && onClose()}
      title={draft.name || `${cfg.peopleLabel} chưa có tên`}
      description={`Nguồn: ${draft.source}`}
      footer={
        <>
          <Button
            variant="destructive"
            disabled={p.type === "single"}
            onClick={() => {
              update((x) => ({ ...x, people: x.people.filter((y) => y.id !== person.id) }))
              toast(`Đã gỡ ${person.name} khỏi process.`, "info")
              onClose()
            }}
          >
            Gỡ khỏi process
          </Button>
          <span className="flex-1" />
          <Button variant="ghost" onClick={onClose}>
            Huỷ
          </Button>
          <Button
            onClick={() => {
              if (!draft.name.trim()) {
                setErr("Nhập họ tên.")
                return
              }
              update(patchPerson(person.id, () => draft))
              toast("Đã lưu thông tin.")
              onClose()
            }}
          >
            Lưu
          </Button>
        </>
      }
    >
      <Field label="Họ và tên" htmlFor="pd-name" required error={err}>
        <Input id="pd-name" value={draft.name} onChange={(e) => set("name", e.target.value)} aria-invalid={!!err} />
      </Field>
      <div className="grid grid-cols-2 gap-3">
        <Field label="Chức danh" htmlFor="pd-title">
          <Input id="pd-title" value={draft.title} onChange={(e) => set("title", e.target.value)} />
        </Field>
        <Field label="Phòng ban" htmlFor="pd-dept">
          <NativeSelect id="pd-dept" value={draft.dept} onChange={(e) => set("dept", e.target.value)}>
            <option value="">Chọn phòng ban</option>
            {depts.map((d) => (
              <option key={d}>{d}</option>
            ))}
          </NativeSelect>
        </Field>
        <Field label="Quản lý trực tiếp" htmlFor="pd-mgr">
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
        <Field label="Điện thoại" htmlFor="pd-phone">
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
