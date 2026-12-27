import * as React from "react"
import { useSearchParams } from "react-router-dom"
import { AlertTriangle, Check, Search, Sparkles, User } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Input, NativeSelect, Textarea } from "@/shared/components/ui/field"
import { EmptyState, Page, PageHeader, Panel, Segmented, TabBar } from "@/shared/components/primitives"
import { ReasonDialog } from "@/shared/components/reason-dialog"
import { StatusBadge, Tag } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { roleStore } from "@/config/roles.config"
import { DOC_STATE } from "@/modules/onboarding/config/status.config"
import { OriginalCheckPanel } from "@/modules/onboarding/features/document-review/presentation/original-check-panel"
import { AUTO_FILL_THRESHOLD as TH, FLAGS, REVIEW } from "@/modules/onboarding/mocks/review.data"
import { caseStore, updateCase } from "@/modules/onboarding/services/case.store"
import { initialReview, reviewKey, reviewStore, type DocReview } from "@/modules/onboarding/services/review.store"
import { fmtDate } from "@/shared/lib/dates"

/** Only HR Admin reviews documents (BR-DOC-05), so history entries carry this name. */
const REVIEWER = "Đoàn Thu Hương"

/**
 * P-ONB-05/06 Document review (HR Admin): fields with confidence ≥ the threshold are prefilled; below it they stay empty with a suggestion,
 * identity fields always need confirmation (BR-DOC-02, 03); documents cannot be accepted while mismatch flags remain (BR-DOC-04).
 */
export function DocumentReviewPage() {
  const toast = useToast()
  const role = roleStore.useStore((r) => r.onboarding)
  const readOnly = role !== "ad"
  const cases = caseStore.useStore()
  const { docs: state, flags: resolved } = reviewStore.useStore()
  const [params, setParams] = useSearchParams()
  const options = Object.keys(REVIEW).flatMap((id) => cases.filter((x) => x.id === id && x.state !== "huy"))
  const c = options.find((x) => x.id === params.get("case")) ?? options[0]
  const [mode, setMode] = React.useState<"soft" | "hard">("soft")
  const [docIdx, setDocIdx] = React.useState(0)
  const [active, setActive] = React.useState<string | null>(null)
  const [flagOpen, setFlagOpen] = React.useState<string | null>(null)
  const [supp, setSupp] = React.useState(false)

  if (!c)
    return (
      <EmptyState icon={Check} title="No documents waiting for review">
        New cases appear here when new hires submit digital copies.
      </EmptyState>
    )

  const caseId = c.id
  const docs = REVIEW[caseId]
  const d = docs[Math.min(docIdx, docs.length - 1)]
  const key = (code: string) => reviewKey(caseId, code)
  const S = state[key(d.code)] ?? initialReview(caseId, d.code)
  const setS = (patch: Partial<DocReview>) => reviewStore.set((x) => ({ ...x, docs: { ...x.docs, [key(d.code)]: { ...S, ...patch } } }))
  const flagKey = (id: string) => reviewKey(caseId, id)
  const docState = DOC_STATE[c.docs[d.code] ?? "chua"]
  const flags = (FLAGS[caseId] ?? []).filter((f) => f.docs.includes(d.code))
  const ids = d.fields.filter((f) => f.kind === 1)
  const low = d.fields.filter((f) => f.kind !== 2 && f.confidence < TH)
  const okId = ids.every((f) => S.conf[f.key])
  const okLow = low.every((f) => S.vals[f.key]?.trim())
  const okFlag = flags.every((f) => resolved[flagKey(f.id)])
  const canAccept = okId && okLow && okFlag && !S.accepted && !readOnly
  const box = d.fields.find((f) => f.key === active)?.box

  const accept = () => {
    const next = docs.findIndex((x) => x.code !== d.code && !state[key(x.code)]?.accepted)
    const all = next < 0
    setS({ accepted: true })
    updateCase(
      caseId,
      (x) => ({ ...x, docs: { ...x.docs, [d.code]: "ok" }, st: all ? { ...x.st, "AD-01": "xong" } : x.st }),
      `accepted ${d.name}${all ? "; all digital copies are complete (AD-01)" : ""}`,
      REVIEWER,
    )
    toast(all ? `Accepted ${d.name}. The digital documents of ${c.name} are complete: AD-01 is done.` : `Accepted ${d.name}.`)
    if (!all) setDocIdx(next)
    setActive(null)
  }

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
                setParams({ case: e.target.value }, { replace: true })
                setDocIdx(0)
                setActive(null)
              }}
            >
              {options.map((cc) => {
                const n = REVIEW[cc.id].filter((x) => !state[reviewKey(cc.id, x.code)]?.accepted).length
                return (
                  <option key={cc.id} value={cc.id}>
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
      {mode === "soft" ? (
        <>
          <TabBar
            label="Documents"
            value={String(docIdx)}
            onChange={(v) => {
              setDocIdx(Number(v))
              setActive(null)
            }}
            tabs={docs.map((x, i) => ({ value: String(i), label: `${x.name}${state[key(x.code)]?.accepted ? " ✓" : ""}` }))}
          />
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
                    {resolved[flagKey(f.id)] && (
                      <div className="hrm-caption mt-1">
                        Resolved: used {resolved[flagKey(f.id)].value}. Note: {resolved[flagKey(f.id)].note}
                      </div>
                    )}
                  </div>
                  {resolved[flagKey(f.id)] ? (
                    <StatusBadge tone="done" icon={Check}>
                      Resolved
                    </StatusBadge>
                  ) : (
                    <Button variant="outline" disabled={readOnly} onClick={() => setFlagOpen(f.id)}>
                      Resolve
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
            <Panel
              title={d.name}
              actions={
                <>
                  <span className="hrm-caption">Autofill threshold {TH}%</span>
                  <StatusBadge tone={docState.tone} icon={docState.icon}>
                    {docState.label}
                  </StatusBadge>
                </>
              }
            >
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
                  onClick={accept}
                >
                  <Check />
                  Accept document
                </Button>
              </div>
            </Panel>
          </div>
        </>
      ) : (
        <OriginalCheckPanel c={c} readOnly={readOnly} reviewer={REVIEWER} />
      )}

      <FlagDialog
        flag={flagOpen ? (FLAGS[caseId] ?? []).find((f) => f.id === flagOpen) ?? null : null}
        onClose={() => setFlagOpen(null)}
        onSave={(id, value, note) => {
          reviewStore.set((x) => ({ ...x, flags: { ...x.flags, [flagKey(id)]: { value, note } } }))
          setFlagOpen(null)
          toast("Flag resolved; the resolution was saved to the case.")
        }}
      />
      {supp && (
        <ReasonDialog
          title="Request more information"
          description={`${d.name} of ${c.name} is returned to the employee, who is notified in the portal and by email.`}
          label="What is needed?"
          requiredMessage="State clearly what to retake or add."
          confirmLabel="Send request"
          onClose={() => setSupp(false)}
          onConfirm={(note) => {
            updateCase(caseId, (x) => ({ ...x, docs: { ...x.docs, [d.code]: "bs" } }), `requested more information for ${d.name}: ${note}`, REVIEWER)
            setSupp(false)
            toast(`Asked ${c.name} to complete ${d.name}.`, "info")
          }}
        />
      )}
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
