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
            <span className="min-w-[240px] flex-1">{pending} giấy tờ chờ kiểm tra. Hồ sơ chỉ được chấp nhận khi không còn cờ Bất nhất (BR-DOC-04).</span>
            <Link to={`/onboarding/review?case=${c.id}`} className={buttonVariants({ variant: "outline" })}>
              <FileCheck2 />
              Kiểm tra giấy tờ
            </Link>
          </div>
        </MessageBar>
      )}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[760px] text-left" aria-label="Giấy tờ của hồ sơ">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Giấy tờ", "Bắt buộc", "Trạng thái", "Cờ của hệ thống", "Bản gốc"].map((h) => (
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
                    {d.required ? "Có" : "Nếu đã có"}
                    {d.deferrable && <div className="hrm-caption">Được nợ</div>}
                  </td>
                  <td className="px-3 py-2">
                    <StatusBadge tone={st.tone} icon={st.icon}>
                      {st.label}
                    </StatusBadge>
                    {state === "no" && c.deferredDue?.[d.code] && <div className="hrm-caption mt-1">Hạn bổ sung {c.deferredDue[d.code]}</div>}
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
                    {state === "goc" ? "Đã đối chiếu, đã trả bản gốc" : <span className="hrm-caption">{CHECK_ORIGINAL.includes(d.code) ? "Đối chiếu ngày D0" : "Không cần"}</span>}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <p className="hrm-caption">
        Công ty không giữ bản chính giấy tờ tuỳ thân, văn bằng (BR-DOC-06). Giấy khám sức khoẻ chỉ lưu kết luận đủ hoặc không đủ sức khoẻ (BR-DOC-09).
      </p>
    </>
  )
}
