import { Link } from "react-router-dom"
import { AlertTriangle, FileCheck2 } from "lucide-react"

import { buttonVariants } from "@/shared/components/ui/button"
import { MessageBar } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { DOC_TYPES, type OnbCase } from "@/modules/onboarding/mocks/case.data"
import { DOC_STATE } from "@/modules/onboarding/config/status.config"
import { isOpenCase } from "@/modules/onboarding/services/case.store"

/** Documents whose original is compared on the first day (BR-DOC-06). */
const CHECK_ORIGINAL = ["DOC-01", "DOC-03", "DOC-05"]

export function CaseDocsTab({ c }: { c: OnbCase }) {
  const pending = DOC_TYPES.filter((d) => c.docs[d.code] === "nop").length
  return (
    <>
      {pending > 0 && isOpenCase(c) && (
        <MessageBar intent="info">
          <div className="flex flex-wrap items-center gap-3">
            <span className="min-w-[240px] flex-1">{pending} documents waiting for review. A case can only be accepted when no Mismatch flags remain (BR-DOC-04).</span>
            <Link to={`/onboarding/review?case=${c.id}`} className={buttonVariants({ variant: "outline" })}>
              <FileCheck2 />
              Document review
            </Link>
          </div>
        </MessageBar>
      )}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[760px] text-left" aria-label="Case documents">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Documents", "Required", "Status", "System flags", "Original"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {DOC_TYPES.map((d) => {
              const state = c.docs[d.code] ?? "chua"
              const st = DOC_STATE[state]
              const flag = state === "nop" ? c.docFlags?.[d.code] : undefined
              return (
                <tr key={d.code} className="border-b border-stroke2 last:border-0">
                  <td className="px-3 py-2">
                    {d.name}
                    <div className="hrm-caption">{d.code}</div>
                  </td>
                  <td className="px-3 py-2">
                    {d.required ? "Yes" : "If available"}
                    {d.deferrable && <div className="hrm-caption">Can be deferred</div>}
                  </td>
                  <td className="px-3 py-2">
                    <StatusBadge tone={st.tone} icon={st.icon}>
                      {st.label}
                    </StatusBadge>
                    {state === "no" && c.deferredDue?.[d.code] && <div className="hrm-caption mt-1">Submission deadline {c.deferredDue[d.code]}</div>}
                  </td>
                  <td className="px-3 py-2">
                    {flag ? (
                      <span className="flex items-center gap-1 text-[12px] text-warn-fg">
                        <AlertTriangle className="size-3.5 shrink-0" aria-hidden />
                        {flag}
                      </span>
                    ) : (
                      <span className="hrm-caption">—</span>
                    )}
                  </td>
                  <td className="px-3 py-2">
                    {state === "goc" ? "Verified, original returned" : <span className="hrm-caption">{CHECK_ORIGINAL.includes(d.code) ? "Verify on D0" : "Not needed"}</span>}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <p className="hrm-caption">
        The company does not keep originals of identity documents or degrees (BR-DOC-06). For health certificates, only the fit or unfit conclusion is stored (BR-DOC-09).
      </p>
    </>
  )
}
