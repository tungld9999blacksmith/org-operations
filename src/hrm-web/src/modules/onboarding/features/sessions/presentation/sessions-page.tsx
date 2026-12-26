import * as React from "react"
import { Bell, CalendarDays, Check, Clock, X } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Checkbox } from "@/shared/components/ui/field"
import { AiSuggestion, Page, PageHeader, Panel } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"

const ATT0 = [
  { name: "Phạm Thu Trang", pos: "Chuyên viên tuyển dụng", mode: "Trực tiếp", on: true },
  { name: "Đặng Quốc Huy", pos: "Kế toán thuế", mode: "Trực tuyến · TP.HCM", on: true },
  { name: "Trương Gia Bảo", pos: "Thiết kế UI", mode: "Trực tiếp (bù buổi 17/11)", on: false },
]
const RES0 = [
  { name: "Lý Minh Khang", score: 9, tries: 1, ok: true },
  { name: "Nguyễn Văn Phúc", score: 7, tries: 1, ok: false },
  { name: "Hoàng Thị Yến", score: 6, tries: 2, ok: false },
]
const SESSIONS: [string, string][] = [
  ["Định hướng hội nhập", "18/11/2026 09:00 · 3 người"],
  ["Đào tạo hội nhập: quy trình nội bộ", "20/11/2026 13:30 · 5 người"],
  ["Định hướng hội nhập (bù)", "25/11/2026 09:00 · chưa có người"],
]
const th = "h-10 px-3 font-semibold"

/** P-ONB-07 Định hướng, đào tạo hội nhập (UC-ONB-08): điểm danh, bài thu hoạch, kết quả (BR-ONB-13). */
export function SessionsPage() {
  const toast = useToast()
  const [att, setAtt] = React.useState(ATT0)
  const [saved, setSaved] = React.useState(false)
  const [res, setRes] = React.useState(RES0)
  const [ai, setAi] = React.useState(true)
  const [sessions, setSessions] = React.useState(SESSIONS)
  const n = att.filter((a) => a.on).length

  return (
    <Page>
      <PageHeader breadcrumb="Onboarding › Định hướng, đào tạo" title="Định hướng và đào tạo hội nhập" description="Điểm danh, gán bài thu hoạch và theo dõi kết quả (UC-ONB-08). Ngưỡng đạt 80%, tối đa 2 lần làm lại (BR-ONB-13)." />
      <div className="grid grid-cols-1 items-start gap-4 xl:grid-cols-[minmax(0,1fr)_320px]">
        <div className="flex flex-col gap-4">
          <Panel
            title={
              <>
                Định hướng hội nhập · 18/11/2026 09:00 – 11:30
                <span className="hrm-caption block font-normal">Phòng Sen, tầng 3 Toà A · trực tuyến cho TP.HCM · chủ trì: Mai Phương</span>
              </>
            }
            actions={
              <StatusBadge tone="processing" icon={Clock}>
                Ngày mai
              </StatusBadge>
            }
            bodyClassName="relative overflow-x-auto p-0"
          >
            <table className="w-full min-w-[680px] text-left" aria-label="Danh sách tham dự">
              <thead>
                <tr className="border-b border-stroke2 text-[12px] text-fg3">
                  <th className={th}>Có mặt</th>
                  <th className={th}>Người mới</th>
                  <th className={th}>Vị trí</th>
                  <th className={th}>Hình thức</th>
                  <th className={th}>Bài thu hoạch</th>
                </tr>
              </thead>
              <tbody>
                {att.map((a, i) => (
                  <tr key={a.name} className="border-b border-stroke2 last:border-0">
                    <td className="px-3 py-2">
                      <Checkbox aria-label={`Có mặt: ${a.name}`} checked={a.on} disabled={saved} onChange={(e) => setAtt((x) => x.map((y, j) => (j === i ? { ...y, on: e.target.checked } : y)))} />
                    </td>
                    <td className="px-3 py-2 font-semibold">{a.name}</td>
                    <td className="px-3 py-2">{a.pos}</td>
                    <td className="px-3 py-2">{a.mode}</td>
                    <td className="px-3 py-2">
                      {saved ? (
                        a.on ? (
                          <StatusBadge tone="processing" icon={Clock}>
                            Đã gán · hạn 21/11/2026
                          </StatusBadge>
                        ) : (
                          <StatusBadge tone="pending" icon={CalendarDays}>
                            Xếp buổi 25/11/2026
                          </StatusBadge>
                        )
                      ) : (
                        <span className="hrm-caption">Gán khi lưu điểm danh</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
            <div className="flex flex-wrap items-center gap-2 border-t border-stroke2 px-4 py-3">
              <span className="hrm-caption flex-1">{saved ? "Đã lưu điểm danh." : `${n} có mặt · ${att.length - n} vắng`}</span>
              <Button
                disabled={saved}
                onClick={() => {
                  setSaved(true)
                  const off = att.filter((a) => !a.on)
                  toast(`Đã lưu. ${n} người nhận bài thu hoạch hạn 21/11/2026${off.length ? `; ${off.map((a) => a.name).join(", ")} được xếp buổi 25/11/2026` : ""}.`)
                }}
              >
                <Check />
                Lưu điểm danh và gán bài thu hoạch
              </Button>
            </div>
          </Panel>
          <Panel title="Kết quả bài thu hoạch · buổi 03/11/2026" bodyClassName="relative overflow-x-auto p-0">
            <table className="w-full min-w-[640px] text-left" aria-label="Kết quả bài thu hoạch">
              <thead>
                <tr className="border-b border-stroke2 text-[12px] text-fg3">
                  <th className={th}>Người mới</th>
                  <th className={th}>Điểm</th>
                  <th className={th}>Lần làm</th>
                  <th className={th}>Kết quả</th>
                  <th className={th}>
                    <span className="sr-only">Hành động</span>
                  </th>
                </tr>
              </thead>
              <tbody>
                {res.map((r, i) => (
                  <tr key={r.name} className="border-b border-stroke2 last:border-0">
                    <td className="px-3 py-2">{r.name}</td>
                    <td className="px-3 py-2 tabular-nums">
                      {r.score}/10 · {r.score * 10}%
                    </td>
                    <td className="px-3 py-2 tabular-nums">{r.tries}/3</td>
                    <td className="px-3 py-2">
                      {r.ok ? (
                        <StatusBadge tone="approved" icon={Check}>
                          Đạt
                        </StatusBadge>
                      ) : (
                        <StatusBadge tone="rejected" icon={X}>
                          Chưa đạt
                        </StatusBadge>
                      )}
                    </td>
                    <td className="px-3 py-2 text-right">
                      {!r.ok &&
                        (r.tries >= 2 ? (
                          <Button variant="outline" size="sm" onClick={() => toast(`Đã báo HR và quản lý: ${r.name} chưa đạt sau 2 lần (BR-ONB-13).`, "info")}>
                            <Bell />
                            Báo HR và quản lý
                          </Button>
                        ) : (
                          <Button
                            variant="ghost"
                            size="sm"
                            onClick={() => {
                              setRes((x) => x.map((y, j) => (j === i ? { ...y, tries: y.tries + 1 } : y)))
                              toast(`Đã mở lần làm thứ ${r.tries + 1} cho ${r.name}.`, "info")
                            }}
                          >
                            Cho làm lại
                          </Button>
                        ))}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </Panel>
        </div>
        <aside className="flex flex-col gap-4">
          {ai && (
            <AiSuggestion
              applyLabel="Tạo buổi 01/12/2026"
              onApply={() => {
                toast("Đã tạo buổi định hướng 01/12/2026 09:00 và mời 3 người.")
                setSessions((x) => [...x, ["Định hướng hội nhập", "01/12/2026 09:00 · 3 người"]])
                setAi(false)
              }}
              onDismiss={() => setAi(false)}
            >
              Tuần 30/11 có 3 người vào làm ở Hà Nội (Nguyễn Hoàng Nam, Hồ Ngọc Ánh và hồ sơ mới). Nên mở một buổi định hướng ngày 01/12/2026 lúc 09:00 thay vì tổ chức riêng từng người.
            </AiSuggestion>
          )}
          <Panel title="Buổi sắp tới">
            <ul className="flex flex-col gap-3">
              {sessions.map(([t, m]) => (
                <li key={t + m}>
                  <div className="font-semibold">{t}</div>
                  <div className="hrm-caption">{m}</div>
                </li>
              ))}
            </ul>
          </Panel>
        </aside>
      </div>
    </Page>
  )
}
