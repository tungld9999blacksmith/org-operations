import * as React from "react"
import { AlertTriangle, Check, Search, Sparkles, User } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { EmptyState, Page, PageHeader, Panel, Segmented, TabBar } from "@/shared/components/primitives"
import { StatusBadge, Tag } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { roleStore } from "@/config/roles.config"
import { CASES } from "@/modules/onboarding/mocks/case.data"
import { AUTO_FILL_THRESHOLD as TH, FLAGS, REVIEW } from "@/modules/onboarding/mocks/review.data"
import { fmtDate } from "@/shared/lib/dates"

type DocState = { vals: Record<string, string>; conf: Record<string, boolean>; accepted: boolean; originalOk?: boolean }

/**
 * P-ONB-05/06 Kiểm tra giấy tờ (HR Admin): trường tin cậy ≥ ngưỡng được điền sẵn, dưới ngưỡng để trống kèm gợi ý,
 * trường định danh luôn cần xác nhận (BR-DOC-02, 03); còn cờ bất nhất thì không chấp nhận (BR-DOC-04).
 */
export function DocumentReviewPage() {
  const toast = useToast()
  const role = roleStore.useStore((r) => r.onboarding)
  const readOnly = role !== "ad"
  const caseIds = Object.keys(REVIEW)
  const [caseId, setCaseId] = React.useState(caseIds[0])
  const [mode, setMode] = React.useState<"soft" | "hard">("soft")
  const [docIdx, setDocIdx] = React.useState(0)
  const [active, setActive] = React.useState<string | null>(null)
  const [state, setState] = React.useState<Record<string, DocState>>({})
  const [resolved, setResolved] = React.useState<Record<string, { value: string; note: string }>>({})
  const [flagOpen, setFlagOpen] = React.useState<string | null>(null)
  const [supp, setSupp] = React.useState(false)

  const docs = REVIEW[caseId]
  const d = docs[Math.min(docIdx, docs.length - 1)]
  const c = CASES.find((x) => x.id === caseId)!
  const key = (code: string) => `${caseId}|${code}`
  const S: DocState = state[key(d.code)] ?? { vals: Object.fromEntries(d.fields.map((f) => [f.key, f.confidence >= TH ? f.value : ""])), conf: {}, accepted: false }
  const setS = (patch: Partial<DocState>) => setState((x) => ({ ...x, [key(d.code)]: { ...S, ...patch } }))
  const flags = (FLAGS[caseId] ?? []).filter((f) => f.docs.includes(d.code))
  const ids = d.fields.filter((f) => f.kind === 1)
  const low = d.fields.filter((f) => f.kind !== 2 && f.confidence < TH)
  const okId = ids.every((f) => S.conf[f.key])
  const okLow = low.every((f) => S.vals[f.key]?.trim())
  const okFlag = flags.every((f) => resolved[f.id])
  const canAccept = okId && okLow && okFlag && !S.accepted && !readOnly
  const box = d.fields.find((f) => f.key === active)?.box

  return (
    <Page>
      <PageHeader
        breadcrumb="Onboarding › Kiểm tra giấy tờ"
        title="Kiểm tra giấy tờ"
        description={`Trường có độ tin cậy từ ${TH}% được điền sẵn; dưới ngưỡng để trống kèm gợi ý. Trường định danh luôn cần bạn xác nhận (BR-DOC-02, 03).`}
        actions={
          <Field label="Hồ sơ" htmlFor="rv-case" className="w-[380px]">
            <NativeSelect
              id="rv-case"
              value={caseId}
              onChange={(e) => {
                setCaseId(e.target.value)
                setDocIdx(0)
                setActive(null)
              }}
            >
              {caseIds.map((id) => {
                const cc = CASES.find((x) => x.id === id)!
                const n = REVIEW[id].filter((x) => !state[`${id}|${x.code}`]?.accepted).length
                return (
                  <option key={id} value={id}>
                    {cc.name} · {n} giấy tờ chờ · D0 {fmtDate(cc.d0)}
                  </option>
                )
              })}
            </NativeSelect>
          </Field>
        }
      />
      {readOnly && <StatusBadge tone="new" icon={User}>Chỉ xem: chỉ HR Admin xác nhận và chấp nhận giấy tờ (BR-DOC-05)</StatusBadge>}
      <Segmented
        label="Chế độ kiểm tra"
        value={mode}
        onChange={setMode}
        options={[
          { value: "soft", label: "Bản mềm (OCR)" },
          { value: "hard", label: "Đối chiếu bản gốc ngày đầu" },
        ]}
      />
      <TabBar
        label="Giấy tờ"
        value={String(docIdx)}
        onChange={(v) => {
          setDocIdx(Number(v))
          setActive(null)
        }}
        tabs={docs.map((x, i) => ({ value: String(i), label: `${x.name}${state[key(x.code)]?.accepted ? " ✓" : ""}` }))}
      />

      {mode === "soft" ? (
        <>
          {flags.length > 0 && (
            <Panel title="Cờ cần xử lý">
              {flags.map((f) => (
                <div key={f.id} className="flex items-start gap-3">
                  <AlertTriangle className="mt-0.5 size-5 text-err-fg" aria-hidden />
                  <div className="min-w-0 flex-1">
                    <div className="font-semibold">{f.title}</div>
                    <div>{f.detail}</div>
                    <div className="mt-1 flex items-start gap-1 text-[12px] text-sapphire-fg">
                      <Sparkles className="mt-0.5 size-3.5 shrink-0" aria-hidden />
                      Gợi ý của AI: {f.ai}
                    </div>
                    {resolved[f.id] && (
                      <div className="hrm-caption mt-1">
                        Đã xử lý: dùng {resolved[f.id].value}. Ghi chú: {resolved[f.id].note}
                      </div>
                    )}
                  </div>
                  {resolved[f.id] ? (
                    <StatusBadge tone="done" icon={Check}>
                      Đã xử lý
                    </StatusBadge>
                  ) : (
                    <Button variant="outline" disabled={readOnly} onClick={() => setFlagOpen(f.id)}>
                      Xử lý
                    </Button>
                  )}
                </div>
              ))}
            </Panel>
          )}
          <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.2fr)]">
            <div className="flex flex-col gap-2">
              <div role="img" aria-label={`Ảnh ${d.name} (minh hoạ)`} className="relative aspect-[1.58] overflow-hidden rounded-xl border border-stroke2 bg-bg1">
                <div className="absolute top-[12%] left-[5%] flex h-[60%] w-[28%] items-center justify-center rounded bg-bg4">
                  <User className="size-6 text-fg3" aria-hidden />
                </div>
                <div className="absolute top-[14%] left-[40%] flex w-[55%] flex-col gap-3">
                  {[70, 55, 40, 80, 60, 85].map((w, i) => (
                    <i key={i} className="block h-2.5 rounded bg-bg4" style={{ width: `${w}%` }} />
                  ))}
                </div>
                {box && (
                  <div
                    className="absolute rounded border-2 border-sapphire bg-sapphire/10"
                    style={{ left: `${box.l}%`, top: `${box.t}%`, width: `${box.w}%`, height: `${box.h}%` }}
                    aria-hidden
                  />
                )}
                <span className="hrm-caption absolute bottom-2 left-3">Ảnh giấy tờ (minh hoạ) · nộp 13/11/2026 21:14</span>
              </div>
              <div className="flex items-center gap-2">
                <Button variant="outline" onClick={() => toast("Prototype: xem ảnh gốc độ phân giải đầy đủ.", "info")}>
                  <Search />
                  Phóng to ảnh
                </Button>
                <span className="hrm-caption">Bấm vào một trường để thấy vùng tương ứng trên ảnh.</span>
              </div>
            </div>
            <Panel title={d.name} actions={<span className="hrm-caption">Ngưỡng tự điền {TH}%</span>}>
              <div className="flex flex-col divide-y divide-stroke2">
                {d.fields.map((f) => {
                  if (f.kind === 2)
                    return (
                      <div key={f.key} className="py-2">
                        <div className="font-semibold">{f.label}</div>
                        <div className="hrm-caption">Văn bản tự do: không tự điền, lưu kèm ảnh để tra cứu.</div>
                      </div>
                    )
                  const isLow = f.confidence < TH
                  const v = S.vals[f.key] ?? ""
                  return (
                    <div
                      key={f.key}
                      className={cn("grid grid-cols-[140px_minmax(0,1fr)_auto] items-center gap-x-3 gap-y-1 py-2", active === f.key && "-mx-2 rounded-lg bg-sapphire-tint px-2")}
                      onFocus={() => setActive(f.key)}
                      onClick={() => setActive(f.key)}
                    >
                      <label htmlFor={`fv-${f.key}`} className="font-semibold">
                        {f.label}
                      </label>
                      <Input
                        id={`fv-${f.key}`}
                        value={v}
                        disabled={S.accepted || readOnly}
                        placeholder={isLow ? "Chưa điền: độ tin cậy thấp" : ""}
                        onChange={(e) => setS({ vals: { ...S.vals, [f.key]: e.target.value }, conf: { ...S.conf, [f.key]: false } })}
                      />
                      <div className="min-w-[96px]">
                        {f.kind === 1 &&
                          (S.conf[f.key] ? (
                            <StatusBadge tone="done" icon={Check}>
                              Đã xác nhận
                            </StatusBadge>
                          ) : (
                            <Button
                              variant="outline"
                              size="sm"
                              disabled={S.accepted || readOnly}
                              onClick={(e) => {
                                e.stopPropagation()
                                if (!v.trim()) return toast("Điền giá trị trước khi xác nhận.", "error")
                                setS({ conf: { ...S.conf, [f.key]: true } })
                              }}
                            >
                              Xác nhận
                            </Button>
                          ))}
                      </div>
                      <div className="col-start-2 flex flex-wrap items-center gap-2 text-[12px]">
                        <span className={isLow ? "font-semibold text-warn-fg" : "text-fg3"}>Tin cậy {f.confidence}%</span>
                        {f.kind === 1 && <Tag>Định danh · luôn xác nhận</Tag>}
                        {isLow && !v && (
                          <>
                            <span className="flex items-center gap-1 text-sapphire-fg">
                              <Sparkles className="size-3" aria-hidden />
                              Gợi ý: {f.value}
                            </span>
                            <button
                              type="button"
                              className="text-sapphire-fg underline"
                              disabled={readOnly}
                              onClick={(e) => {
                                e.stopPropagation()
                                setS({ vals: { ...S.vals, [f.key]: f.value } })
                                toast("Đã dùng gợi ý. Kiểm tra lại với ảnh.", "info")
                              }}
                            >
                              Dùng gợi ý
                            </button>
                          </>
                        )}
                        {!isLow && v && v !== f.value && <span className="text-fg3">Đã sửa so với OCR (lưu cả hai giá trị, BR-DOC-11)</span>}
                      </div>
                    </div>
                  )
                })}
              </div>
              <div className="mt-3 flex flex-wrap items-center gap-2">
                <span className="hrm-caption flex-1">
                  {S.accepted
                    ? "Đã chấp nhận giấy tờ này."
                    : [
                        !okId && `Còn ${ids.filter((f) => !S.conf[f.key]).length} trường định danh chưa xác nhận`,
                        !okLow && `${low.filter((f) => !S.vals[f.key]?.trim()).length} trường dưới ngưỡng chưa điền`,
                        !okFlag && "còn cờ chưa xử lý",
                      ]
                        .filter(Boolean)
                        .join(" · ")}
                </span>
                <Button variant="outline" disabled={S.accepted || readOnly} onClick={() => setSupp(true)}>
                  Yêu cầu bổ sung
                </Button>
                <Button
                  disabled={!canAccept}
                  onClick={() => {
                    setS({ accepted: true })
                    toast(`Đã chấp nhận ${d.name} của ${c.name}.`)
                  }}
                >
                  <Check />
                  Chấp nhận giấy tờ
                </Button>
              </div>
            </Panel>
          </div>
        </>
      ) : (
        <Panel title={`Đối chiếu bản gốc · ${c.name} · ngày ${fmtDate(c.d0)}`}>
          <ul className="divide-y divide-stroke2">
            {docs.map((x) => {
              const st = state[key(x.code)]
              return (
                <li key={x.code} className="flex flex-wrap items-center gap-3 py-2">
                  <span className="flex-1 font-semibold">{x.name}</span>
                  {st?.originalOk ? (
                    <StatusBadge tone="done" icon={Check}>
                      Đã đối chiếu, đã trả bản gốc
                    </StatusBadge>
                  ) : (
                    <>
                      <label className="flex items-center gap-2">
                        <Checkbox id={`ret-${x.code}`} disabled={!st?.accepted || readOnly} />
                        Đã trả bản gốc (BR-DOC-06)
                      </label>
                      <Button
                        variant="outline"
                        disabled={!st?.accepted || readOnly}
                        title={!st?.accepted ? "Chấp nhận bản mềm trước" : undefined}
                        onClick={() => {
                          const cb = document.getElementById(`ret-${x.code}`) as HTMLInputElement | null
                          if (!cb?.checked) return toast("Đánh dấu đã trả bản gốc trước khi xác nhận.", "error")
                          setState((all) => ({ ...all, [key(x.code)]: { ...all[key(x.code)], originalOk: true } }))
                          toast(`Đã đối chiếu bản gốc ${x.name}.`)
                        }}
                      >
                        Đã đối chiếu bản gốc
                      </Button>
                    </>
                  )}
                </li>
              )
            })}
          </ul>
          {docs.every((x) => !state[key(x.code)]?.accepted) && <EmptyState icon={Check} title="Chưa có giấy tờ được chấp nhận">Chấp nhận bản mềm trước khi đối chiếu bản gốc.</EmptyState>}
        </Panel>
      )}

      <FlagDialog
        flag={flagOpen ? (FLAGS[caseId] ?? []).find((f) => f.id === flagOpen) ?? null : null}
        onClose={() => setFlagOpen(null)}
        onSave={(id, value, note) => {
          setResolved((r) => ({ ...r, [id]: { value, note } }))
          setFlagOpen(null)
          toast("Đã xử lý cờ, lưu cách giải quyết vào hồ sơ.")
        }}
      />
      <SupplementDialog
        open={supp}
        title={`${d.name} của ${c.name}`}
        onClose={() => setSupp(false)}
        onSend={() => {
          setSupp(false)
          toast(`Đã yêu cầu ${c.name} bổ sung ${d.name}.`, "info")
        }}
      />
    </Page>
  )
}

function FlagDialog({ flag, onClose, onSave }: { flag: { id: string; title: string; options: string[] } | null; onClose: () => void; onSave: (id: string, value: string, note: string) => void }) {
  const [v, setV] = React.useState("")
  const [n, setN] = React.useState("")
  const [err, setErr] = React.useState<Record<string, string>>({})
  return (
    <Dialog open={!!flag} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>Xử lý cờ: {flag?.title}</DialogTitle>
          <DialogDescription>Chọn giá trị đúng. Giấy tờ sai được ghi chú để đối chiếu bản gốc.</DialogDescription>
        </DialogHeader>
        <Field label="Giá trị đúng" htmlFor="fl-v" required error={err.v}>
          <NativeSelect id="fl-v" value={v} onChange={(e) => setV(e.target.value)} aria-invalid={!!err.v}>
            <option value="">Chọn giá trị</option>
            {flag?.options.map((o) => (
              <option key={o}>{o}</option>
            ))}
          </NativeSelect>
        </Field>
        <Field label="Ghi chú cách giải quyết" htmlFor="fl-n" required error={err.n}>
          <Textarea id="fl-n" value={n} onChange={(e) => setN(e.target.value)} aria-invalid={!!err.n} />
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Huỷ
          </Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!v) e.v = "Chọn giá trị đúng."
              if (!n.trim()) e.n = "Ghi cách giải quyết để lưu vào hồ sơ (BR-DOC-04)."
              setErr(e)
              if (!Object.keys(e).length && flag) onSave(flag.id, v.split(" (")[0], n.trim())
            }}
          >
            Lưu cách xử lý
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

function SupplementDialog({ open, title, onClose, onSend }: { open: boolean; title: string; onClose: () => void; onSend: () => void }) {
  const [n, setN] = React.useState("")
  const [err, setErr] = React.useState("")
  return (
    <Dialog open={open} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>Yêu cầu bổ sung</DialogTitle>
          <DialogDescription>{title} trả về người mới. Người mới nhận thông báo trên cổng và email.</DialogDescription>
        </DialogHeader>
        <Field label="Cần bổ sung gì?" htmlFor="sp-n" required error={err}>
          <Textarea id="sp-n" value={n} onChange={(e) => setN(e.target.value)} aria-invalid={!!err} />
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Huỷ
          </Button>
          <Button
            onClick={() => {
              if (!n.trim()) return setErr("Nêu rõ cần chụp lại hoặc bổ sung gì.")
              setN("")
              setErr("")
              onSend()
            }}
          >
            Gửi yêu cầu
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
