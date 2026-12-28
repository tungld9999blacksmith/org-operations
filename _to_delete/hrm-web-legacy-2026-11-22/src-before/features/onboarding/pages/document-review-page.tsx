import * as React from "react"
import { AlertTriangle, Check, Search, Sparkles, User } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/components/ui/dialog"
import { Checkbox, Field, Input, NativeSelect, Textarea } from "@/components/ui/field"
import { EmptyState, Page, PageHeader, Panel, Segmented, TabBar } from "@/components/hrm/primitives"
import { StatusBadge, Tag } from "@/components/hrm/status-badge"
import { useToast } from "@/components/hrm/toast"
import { roleStore } from "@/app/roles"
import { CASES } from "@/features/onboarding/data/case-data"
import { AUTO_FILL_THRESHOLD as TH, FLAGS, REVIEW } from "@/features/onboarding/data/review-data"
import { fmtDate } from "@/lib/dates"

type DocState = { vals: Record<string, string>; conf: Record<string, boolean>; accepted: boolean; originalOk?: boolean }

/**
 * P-ONB-05/06 Document review (HR Admin): fields with confidence ≥ the threshold are prefilled; below it they stay empty with a suggestion,
 * identity fields always need confirmation (BR-DOC-02, 03); documents cannot be accepted while mismatch flags remain (BR-DOC-04).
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
        breadcrumb="Onboarding › Document review"
        title="Document review"
        description={`Fields with confidence from ${TH}% are prefilled; below the threshold they stay empty with a suggestion. Identity fields always need your confirmation (BR-DOC-02, 03).`}
        actions={
          <Field label="Case" htmlFor="rv-case" className="w-[380px]">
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
                    {cc.name} · {n} documents waiting · D0 {fmtDate(cc.d0)}
                  </option>
                )
              })}
            </NativeSelect>
          </Field>
        }
      />
      {readOnly && <StatusBadge tone="new" icon={User}>View only: only HR Admin can confirm and accept documents (BR-DOC-05)</StatusBadge>}
      <Segmented
        label="Review mode"
        value={mode}
        onChange={setMode}
        options={[
          { value: "soft", label: "Digital copy (OCR)" },
          { value: "hard", label: "Verify originals on day one" },
        ]}
      />
      <TabBar
        label="Documents"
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
            <Panel title="Flags to resolve">
              {flags.map((f) => (
                <div key={f.id} className="flex items-start gap-3">
                  <AlertTriangle className="mt-0.5 size-5 text-err-fg" aria-hidden />
                  <div className="min-w-0 flex-1">
                    <div className="font-semibold">{f.title}</div>
                    <div>{f.detail}</div>
                    <div className="mt-1 flex items-start gap-1 text-[12px] text-sapphire-fg">
                      <Sparkles className="mt-0.5 size-3.5 shrink-0" aria-hidden />
                      AI suggestion: {f.ai}
                    </div>
                    {resolved[f.id] && (
                      <div className="hrm-caption mt-1">
                        Resolved: used {resolved[f.id].value}. Note: {resolved[f.id].note}
                      </div>
                    )}
                  </div>
                  {resolved[f.id] ? (
                    <StatusBadge tone="done" icon={Check}>
                      Resolved
                    </StatusBadge>
                  ) : (
                    <Button variant="outline" disabled={readOnly} onClick={() => setFlagOpen(f.id)}>
                      Handling
                    </Button>
                  )}
                </div>
              ))}
            </Panel>
          )}
          <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.2fr)]">
            <div className="flex flex-col gap-2">
              <div role="img" aria-label={`Photo ${d.name} (illustration)`} className="relative aspect-[1.58] overflow-hidden rounded-xl border border-stroke2 bg-bg1">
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
                <span className="hrm-caption absolute bottom-2 left-3">Document photo (illustration) · submitted 13/11/2026 21:14</span>
              </div>
              <div className="flex items-center gap-2">
                <Button variant="outline" onClick={() => toast("Prototype: view the original photo in full resolution.", "info")}>
                  <Search />
                  Enlarge photo
                </Button>
                <span className="hrm-caption">Select a field to see its area on the photo.</span>
              </div>
            </div>
            <Panel title={d.name} actions={<span className="hrm-caption">Autofill threshold {TH}%</span>}>
              <div className="flex flex-col divide-y divide-stroke2">
                {d.fields.map((f) => {
                  if (f.kind === 2)
                    return (
                      <div key={f.key} className="py-2">
                        <div className="font-semibold">{f.label}</div>
                        <div className="hrm-caption">Free text: not filled in automatically; stored with the photo for lookup.</div>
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
                        placeholder={isLow ? "Not filled in: low confidence" : ""}
                        onChange={(e) => setS({ vals: { ...S.vals, [f.key]: e.target.value }, conf: { ...S.conf, [f.key]: false } })}
                      />
                      <div className="min-w-[96px]">
                        {f.kind === 1 &&
                          (S.conf[f.key] ? (
                            <StatusBadge tone="done" icon={Check}>
                              Confirmed
                            </StatusBadge>
                          ) : (
                            <Button
                              variant="outline"
                              size="sm"
                              disabled={S.accepted || readOnly}
                              onClick={(e) => {
                                e.stopPropagation()
                                if (!v.trim()) return toast("Enter a value before confirming.", "error")
                                setS({ conf: { ...S.conf, [f.key]: true } })
                              }}
                            >
                              Confirm
                            </Button>
                          ))}
                      </div>
                      <div className="col-start-2 flex flex-wrap items-center gap-2 text-[12px]">
                        <span className={isLow ? "font-semibold text-warn-fg" : "text-fg3"}>Confidence {f.confidence}%</span>
                        {f.kind === 1 && <Tag>Identity · always confirm</Tag>}
                        {isLow && !v && (
                          <>
                            <span className="flex items-center gap-1 text-sapphire-fg">
                              <Sparkles className="size-3" aria-hidden />
                              Suggestion: {f.value}
                            </span>
                            <button
                              type="button"
                              className="text-sapphire-fg underline"
                              disabled={readOnly}
                              onClick={(e) => {
                                e.stopPropagation()
                                setS({ vals: { ...S.vals, [f.key]: f.value } })
                                toast("Suggestion used. Check it against the photo.", "info")
                              }}
                            >
                              Use suggestion
                            </button>
                          </>
                        )}
                        {!isLow && v && v !== f.value && <span className="text-fg3">Changed from OCR (both values are stored, BR-DOC-11)</span>}
                      </div>
                    </div>
                  )
                })}
              </div>
              <div className="mt-3 flex flex-wrap items-center gap-2">
                <span className="hrm-caption flex-1">
                  {S.accepted
                    ? "This document has been accepted."
                    : [
                        !okId && `There are ${ids.filter((f) => !S.conf[f.key]).length} identity fields not confirmed`,
                        !okLow && `${low.filter((f) => !S.vals[f.key]?.trim()).length} fields below the threshold not filled in`,
                        !okFlag && "flags still unresolved",
                      ]
                        .filter(Boolean)
                        .join(" · ")}
                </span>
                <Button variant="outline" disabled={S.accepted || readOnly} onClick={() => setSupp(true)}>
                  Request more information
                </Button>
                <Button
                  disabled={!canAccept}
                  onClick={() => {
                    setS({ accepted: true })
                    toast(`Accepted ${d.name} of ${c.name}.`)
                  }}
                >
                  <Check />
                  Accept document
                </Button>
              </div>
            </Panel>
          </div>
        </>
      ) : (
        <Panel title={`Original check · ${c.name} · date ${fmtDate(c.d0)}`}>
          <ul className="divide-y divide-stroke2">
            {docs.map((x) => {
              const st = state[key(x.code)]
              return (
                <li key={x.code} className="flex flex-wrap items-center gap-3 py-2">
                  <span className="flex-1 font-semibold">{x.name}</span>
                  {st?.originalOk ? (
                    <StatusBadge tone="done" icon={Check}>
                      Verified, original returned
                    </StatusBadge>
                  ) : (
                    <>
                      <label className="flex items-center gap-2">
                        <Checkbox id={`ret-${x.code}`} disabled={!st?.accepted || readOnly} />
                        Originals returned (BR-DOC-06)
                      </label>
                      <Button
                        variant="outline"
                        disabled={!st?.accepted || readOnly}
                        title={!st?.accepted ? "Accept the soft copy first" : undefined}
                        onClick={() => {
                          const cb = document.getElementById(`ret-${x.code}`) as HTMLInputElement | null
                          if (!cb?.checked) return toast("Mark the originals as returned before you confirm.", "error")
                          setState((all) => ({ ...all, [key(x.code)]: { ...all[key(x.code)], originalOk: true } }))
                          toast(`Originals checked ${x.name}.`)
                        }}
                      >
                        Original verified
                      </Button>
                    </>
                  )}
                </li>
              )
            })}
          </ul>
          {docs.every((x) => !state[key(x.code)]?.accepted) && <EmptyState icon={Check} title="No accepted documents yet">Accept the soft copy before you check the original.</EmptyState>}
        </Panel>
      )}

      <FlagDialog
        flag={flagOpen ? (FLAGS[caseId] ?? []).find((f) => f.id === flagOpen) ?? null : null}
        onClose={() => setFlagOpen(null)}
        onSave={(id, value, note) => {
          setResolved((r) => ({ ...r, [id]: { value, note } }))
          setFlagOpen(null)
          toast("Flag resolved; the resolution was saved to the case.")
        }}
      />
      <SupplementDialog
        open={supp}
        title={`${d.name} of ${c.name}`}
        onClose={() => setSupp(false)}
        onSend={() => {
          setSupp(false)
          toast(`Asked ${c.name} to complete ${d.name}.`, "info")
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
          <DialogTitle>Resolve flag: {flag?.title}</DialogTitle>
          <DialogDescription>Select the correct value. The incorrect document gets a note for checking against the original.</DialogDescription>
        </DialogHeader>
        <Field label="Correct value" htmlFor="fl-v" required error={err.v}>
          <NativeSelect id="fl-v" value={v} onChange={(e) => setV(e.target.value)} aria-invalid={!!err.v}>
            <option value="">Select value</option>
            {flag?.options.map((o) => (
              <option key={o}>{o}</option>
            ))}
          </NativeSelect>
        </Field>
        <Field label="Resolution note" htmlFor="fl-n" required error={err.n}>
          <Textarea id="fl-n" value={n} onChange={(e) => setN(e.target.value)} aria-invalid={!!err.n} />
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button
            onClick={() => {
              const e: Record<string, string> = {}
              if (!v) e.v = "Select the correct value."
              if (!n.trim()) e.n = "Describe the resolution to save it to the case (BR-DOC-04)."
              setErr(e)
              if (!Object.keys(e).length && flag) onSave(flag.id, v.split(" (")[0], n.trim())
            }}
          >
            Save resolution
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
          <DialogTitle>Request more information</DialogTitle>
          <DialogDescription>{title} returned to the new hire. The new hire is notified on the portal and by email.</DialogDescription>
        </DialogHeader>
        <Field label="What is needed?" htmlFor="sp-n" required error={err}>
          <Textarea id="sp-n" value={n} onChange={(e) => setN(e.target.value)} aria-invalid={!!err} />
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button
            onClick={() => {
              if (!n.trim()) return setErr("State clearly what to retake or add.")
              setN("")
              setErr("")
              onSend()
            }}
          >
            Send request
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
