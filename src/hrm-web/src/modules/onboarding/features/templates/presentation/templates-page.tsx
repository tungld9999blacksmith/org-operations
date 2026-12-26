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
  { name: "Khối Công nghệ · Hà Nội", scope: "Phát triển, Hạ tầng, Kiểm thử · thử việc", tasks: 31, optional: 7, version: "v3", from: "01/10/2026", inUse: 3 },
  { name: "Khối văn phòng · Hà Nội", scope: "Nhân sự, Kế toán, Hành chính", tasks: 27, optional: 6, version: "v2", from: "15/08/2026", inUse: 1 },
  { name: "Khối văn phòng · TP.HCM", scope: "Các phòng văn phòng tại TP.HCM", tasks: 27, optional: 6, version: "v2", from: "15/08/2026", inUse: 1 },
  { name: "Vận hành · Hải Phòng", scope: "Nhà máy, ca kíp, bảo hộ lao động", tasks: 29, optional: 5, version: "v1", from: "01/06/2026", inUse: 1 },
  { name: "Thực tập sinh", scope: "Mọi khối · thực tập 3 tháng", tasks: 14, optional: 3, version: "v1", from: "01/06/2026", inUse: 0 },
]

/** P-ONB-08 Mẫu onboarding (UC-ONB-01): sửa mẫu tạo phiên bản mới, hồ sơ đang chạy giữ phiên bản cũ (BR-ONB-02). */
export function TemplatesPage() {
  return isHttpMode ? <HttpTemplatesPage /> : <MockTemplatesPage />
}

const HEADER = {
  breadcrumb: "Onboarding › Mẫu onboarding",
  title: "Mẫu onboarding",
  description: "Bộ đầu việc chuẩn theo khối, địa điểm, loại hợp đồng. Sửa mẫu không ảnh hưởng hồ sơ đang chạy (UC-ONB-01, BR-ONB-02).",
}

function MockTemplatesPage() {
  const toast = useToast()
  const [rows, setRows] = React.useState(TPL0)
  const [ai, setAi] = React.useState(true)
  const soon = () => toast("Prototype: màn hình soạn mẫu chưa dựng.", "info")
  return (
    <Page>
      <PageHeader
        {...HEADER}
        actions={
          <Button onClick={soon}>
            <Plus />
            Tạo mẫu
          </Button>
        }
      />
      {ai && (
        <AiSuggestion
          applyLabel="Thêm vào mẫu (tạo phiên bản 4)"
          onApply={() => {
            setRows((r) => r.map((t, i) => (i === 0 ? { ...t, tasks: t.tasks + 1, version: "v4 (từ 18/11/2026)" } : t)))
            setAi(false)
            toast("Đã tạo phiên bản 4 của mẫu Khối Công nghệ · Hà Nội. Hồ sơ đang chạy giữ phiên bản cũ.")
          }}
          onDismiss={() => setAi(false)}
        >
          8 trên 10 hồ sơ gần nhất dùng mẫu "Khối Công nghệ · Hà Nội" được HR thêm tay việc "Cấp quyền kho mã nguồn". Nên đưa việc này vào mẫu, giao IT, hạn D-1.
        </AiSuggestion>
      )}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[860px] text-left" aria-label="Mẫu onboarding">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Mẫu", "Áp dụng cho", "Số việc", "Phiên bản", "Hiệu lực từ", "Hồ sơ đang dùng"].map((h) => (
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
                  {t.tasks} việc
                  <div className="hrm-caption">
                    {t.tasks - t.optional} bắt buộc · {t.optional} tuỳ chọn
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
            Tạo mẫu
          </Button>
        }
      />
      {query.isError && (
        <MessageBar intent="error">
          {query.error instanceof ApiError && query.error.status === 403 ? "Chỉ HR Onboarding được xem mẫu." : "Không tải được danh sách mẫu. Tải lại trang để thử lại."}
        </MessageBar>
      )}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[640px] text-left" aria-label="Mẫu onboarding">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Mẫu", "Số chặng", "Phiên bản", "Hiệu lực từ"].map((h) => (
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
                <td className="px-3 py-2 tabular-nums">{t.stepCount} chặng</td>
                <td className="px-3 py-2 tabular-nums">v{t.versionNo}</td>
                <td className="px-3 py-2 tabular-nums">{fmtDate(fromIso(t.effectiveFrom))}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {query.isPending && <EmptyState icon={FileText} title="Đang tải mẫu…" />}
        {query.isSuccess && rows.length === 0 && (
          <EmptyState icon={FileText} title="Chưa có mẫu">
            <p>Tạo mẫu đầu tiên để process mới sinh chặng tự động.</p>
            <Button variant="outline" className="mt-3" onClick={() => setEditing("new")}>
              <Plus />
              Tạo mẫu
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
  ["BEFORE", "Trước ngày đi làm"],
  ["DAY1", "Ngày đầu"],
  ["WEEK1", "Tuần đầu"],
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
    if (!name.trim()) e.name = "Nhập tên mẫu."
    if (!effectiveFrom) e.effectiveFrom = "Chọn ngày hiệu lực."
    steps.forEach((s, i) => {
      if (!s.title.trim()) e[`steps[${i}].title`] = "Nhập tên chặng."
      if (!/^\d+$/.test(s.departmentId)) e[`steps[${i}].defaultDepartmentId`] = "Nhập mã phòng ban phụ trách (số)."
      if (!/^-?\d+$/.test(s.dayOffset)) e[`steps[${i}].dayOffset`] = "Nhập số ngày làm việc so với D0, ví dụ -2."
      if (s.start && s.end && s.end <= s.start) e[`steps[${i}].endTime`] = "Giờ kết thúc phải sau giờ bắt đầu."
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
          toast(existing ? `Đã lưu phiên bản ${t.versionNo} của mẫu "${t.name}". Hồ sơ đang chạy giữ phiên bản cũ.` : `Đã tạo mẫu "${t.name}".`)
          onClose()
        },
        onError: (err) => {
          if (err instanceof ApiError) {
            const fieldErrors = Object.fromEntries(Object.entries(err.problem.errors ?? {}).map(([k, v]) => [k, v[0]]))
            setErrors({ ...fieldErrors, form: err.problem.detail ?? err.problem.title })
          } else {
            setErrors({ form: "Không lưu được mẫu. Kiểm tra kết nối rồi thử lại." })
          }
        },
      },
    )
  }

  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-3xl">
        <DialogHeader>
          <DialogTitle>{existing ? `Tạo phiên bản ${Number(existing.versionNo) + 1} · ${existing.name}` : "Tạo mẫu onboarding"}</DialogTitle>
          <DialogDescription>Process tạo từ hôm nay dùng phiên bản có hiệu lực tại ngày tạo. Process đã tạo giữ phiên bản cũ (BR-ONB-02).</DialogDescription>
        </DialogHeader>
        {existing && <MessageBar intent="info">Nhập lại danh sách chặng cho phiên bản mới; màn này chưa tải được chặng của phiên bản hiện tại.</MessageBar>}
        {errors.form && <MessageBar intent="error">{errors.form}</MessageBar>}
        <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
          <Field label="Tên mẫu" htmlFor="tpl-name" required error={errors.name}>
            <Input id="tpl-name" value={name} onChange={(e) => setName(e.target.value)} placeholder="Khối Công nghệ · Hà Nội" aria-invalid={!!errors.name} />
          </Field>
          <Field label="Nhóm vị trí" htmlFor="tpl-group" error={errors.positionGroup}>
            <Input id="tpl-group" value={positionGroup} onChange={(e) => setPositionGroup(e.target.value)} placeholder="Kỹ thuật" />
          </Field>
          <Field label="Hiệu lực từ" htmlFor="tpl-from" required error={errors.effectiveFrom}>
            <Input id="tpl-from" type="date" value={effectiveFrom} onChange={(e) => setEffectiveFrom(e.target.value)} aria-invalid={!!errors.effectiveFrom} />
          </Field>
        </div>
        <div className="flex flex-col gap-3">
          {steps.map((s, i) => (
            <fieldset key={s.key} className="rounded-lg border border-stroke2 p-3">
              <legend className="px-1 text-[12px] font-semibold text-fg2">Chặng {i + 1}</legend>
              <div className="grid grid-cols-1 gap-3 md:grid-cols-4">
                <Field label="Tên chặng" htmlFor={`st-title-${s.key}`} required error={errors[`steps[${i}].title`]} className="md:col-span-2">
                  <Input id={`st-title-${s.key}`} value={s.title} onChange={(e) => setStep(s.key, { title: e.target.value })} placeholder="Ký hợp đồng thử việc" />
                </Field>
                <Field label="Giai đoạn" htmlFor={`st-phase-${s.key}`}>
                  <NativeSelect id={`st-phase-${s.key}`} value={s.phase} onChange={(e) => setStep(s.key, { phase: e.target.value as StepPhase })}>
                    {PHASES.map(([v, l]) => (
                      <option key={v} value={v}>
                        {l}
                      </option>
                    ))}
                  </NativeSelect>
                </Field>
                <Field label="Ngày so với D0" htmlFor={`st-off-${s.key}`} required error={errors[`steps[${i}].dayOffset`]}>
                  <Input id={`st-off-${s.key}`} inputMode="numeric" value={s.dayOffset} onChange={(e) => setStep(s.key, { dayOffset: e.target.value })} />
                </Field>
                <Field label="Bắt đầu" htmlFor={`st-start-${s.key}`}>
                  <Input id={`st-start-${s.key}`} type="time" value={s.start} onChange={(e) => setStep(s.key, { start: e.target.value })} />
                </Field>
                <Field label="Kết thúc" htmlFor={`st-end-${s.key}`} error={errors[`steps[${i}].endTime`]}>
                  <Input id={`st-end-${s.key}`} type="time" value={s.end} onChange={(e) => setStep(s.key, { end: e.target.value })} />
                </Field>
                <Field label="Mã phòng ban phụ trách" htmlFor={`st-dept-${s.key}`} required error={errors[`steps[${i}].defaultDepartmentId`]}>
                  <Input id={`st-dept-${s.key}`} inputMode="numeric" value={s.departmentId} onChange={(e) => setStep(s.key, { departmentId: e.target.value })} placeholder="31" />
                </Field>
                <label className="flex min-h-[36px] items-center gap-2 self-end text-[14px]">
                  <Checkbox checked={s.createsTicket} onChange={(e) => setStep(s.key, { createsTicket: e.target.checked })} />
                  Tạo ticket
                </label>
                <Field label="Kết quả cần đạt (mỗi dòng một kết quả)" htmlFor={`st-out-${s.key}`} className="md:col-span-3">
                  <textarea id={`st-out-${s.key}`} className="hrm-field-input min-h-16" value={s.outcomes} onChange={(e) => setStep(s.key, { outcomes: e.target.value })} placeholder="Hợp đồng đã ký" />
                </Field>
                <Button
                  variant="destructive"
                  className="self-end"
                  disabled={steps.length === 1}
                  onClick={() => setSteps((all) => all.filter((x) => x.key !== s.key))}
                >
                  <Trash2 />
                  Xoá chặng
                </Button>
              </div>
            </fieldset>
          ))}
          <Button variant="outline" className="self-start" onClick={() => setSteps((all) => [...all, emptyStep()])}>
            <Plus />
            Thêm chặng
          </Button>
        </div>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Huỷ
          </Button>
          <Button onClick={submit} disabled={save.isPending}>
            {existing ? "Lưu phiên bản mới" : "Tạo mẫu"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
