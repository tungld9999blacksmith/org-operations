import * as React from "react"

import { Button } from "@/shared/components/ui/button"
import { Checkbox } from "@/shared/components/ui/field"
import { MessageBar } from "@/shared/components/primitives"
import { ReasonDialog } from "@/shared/components/reason-dialog"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { DEMO_TODAY } from "@/config/demo-clock.config"
import type { OnbCase } from "@/modules/onboarding/mocks/case.data"
import { DOC_STATE } from "@/modules/onboarding/config/status.config"
import { updateCase } from "@/modules/onboarding/services/case.store"
import { reviewKey, reviewStore, type OriginalCheck } from "@/modules/onboarding/services/review.store"
import { fmtDate } from "@/shared/lib/dates"

const ORIGINALS = [
  { code: "DOC-01", name: "Citizen ID card" },
  { code: "DOC-03", name: "University degree" },
  { code: "DOC-05", name: "Birth certificate" },
]

/** P-ONB-06: compare originals on the first day and record that they were returned (BR-DOC-06). */
export function OriginalCheckPanel({ c, readOnly, reviewer }: { c: OnbCase; readOnly: boolean; reviewer: string }) {
  const toast = useToast()
  const originals = reviewStore.useStore((s) => s.originals)
  const [diffFor, setDiffFor] = React.useState<(typeof ORIGINALS)[number] | null>(null)
  const started = c.d0 <= DEMO_TODAY
  const disabled = !started || readOnly

  const patch = (item: (typeof ORIGINALS)[number], change: OriginalCheck) => {
    const key = reviewKey(c.id, item.code)
    const next = { ...originals[key], ...change }
    reviewStore.set((s) => ({ ...s, originals: { ...s.originals, [key]: next } }))
    if (next.matched && next.returned && c.docs[item.code] !== "goc") {
      updateCase(c.id, (x) => ({ ...x, docs: { ...x.docs, [item.code]: "goc" } }), `verified and returned the original ${item.name}`, reviewer)
      toast(`Verified and returned the original ${item.name}.`)
    }
  }

  return (
    <>
      <MessageBar intent="info">
        Verify originals on the start date ({fmtDate(c.d0)}). The company does not keep originals of identity documents or degrees; record "Original returned" right after verification (BR-DOC-06).
        {!started && (
          <>
            {" "}
            <b>The start date has not arrived</b>: this screen is a preview only.
          </>
        )}
      </MessageBar>
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[760px] text-left" aria-label={`Verify the originals of ${c.name}`}>
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Documents", "Digital copy", "Verified", "Original returned", "Difference"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {ORIGINALS.map((item) => {
              const state = c.docs[item.code] ?? "chua"
              const st = DOC_STATE[state]
              const done = state === "goc"
              const h = originals[reviewKey(c.id, item.code)] ?? {}
              const matched = done || !!h.matched
              return (
                <tr key={item.code} className="border-b border-stroke2 last:border-0">
                  <td className="px-3 py-2">
                    {item.name}
                    <div className="hrm-caption">{item.code}</div>
                  </td>
                  <td className="px-3 py-2">
                    <StatusBadge tone={st.tone} icon={st.icon}>
                      {st.label}
                    </StatusBadge>
                  </td>
                  <td className="px-3 py-2">
                    <label className="flex min-h-[36px] items-center gap-2">
                      <Checkbox checked={matched} disabled={disabled || done} onChange={(e) => patch(item, { matched: e.target.checked, returned: e.target.checked && h.returned })} />
                      Matches the digital copy
                    </label>
                  </td>
                  <td className="px-3 py-2">
                    <label className="flex min-h-[36px] items-center gap-2">
                      <Checkbox checked={done || !!h.returned} disabled={disabled || done || !matched} onChange={(e) => patch(item, { returned: e.target.checked })} />
                      Returned
                    </label>
                  </td>
                  <td className="px-3 py-2">
                    {h.diff ? (
                      <span className="hrm-caption">{h.diff}</span>
                    ) : (
                      <Button variant="ghost" disabled={disabled || done} onClick={() => setDiffFor(item)}>
                        Record difference
                      </Button>
                    )}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      {diffFor && (
        <ReasonDialog
          title="Record difference in the original"
          description={`${diffFor.name}: rescan the original and run OCR again; HR decides the final value.`}
          label="Difference"
          requiredMessage="Describe the difference."
          confirmLabel="Save"
          onClose={() => setDiffFor(null)}
          onConfirm={(diff) => {
            patch(diffFor, { diff })
            setDiffFor(null)
            toast("Difference saved.")
          }}
        />
      )}
    </>
  )
}
