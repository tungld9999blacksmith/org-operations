import * as React from "react"
import { Plus } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { AiSuggestion, Page, PageHeader } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"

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
  const toast = useToast()
  const [rows, setRows] = React.useState(TPL0)
  const [ai, setAi] = React.useState(true)
  const soon = () => toast("Prototype: màn hình soạn mẫu chưa dựng.", "info")
  return (
    <Page>
      <PageHeader
        breadcrumb="Onboarding › Mẫu"
        title="Mẫu onboarding"
        description="Mẫu sinh chặng và việc cho process mới. Sửa mẫu tạo phiên bản mới; hồ sơ đang chạy giữ phiên bản cũ."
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
