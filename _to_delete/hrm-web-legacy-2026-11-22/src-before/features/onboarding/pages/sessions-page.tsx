import * as React from "react"
import { Bell, CalendarDays, Check, Clock, X } from "lucide-react"

import { Button } from "@/components/ui/button"
import { Checkbox } from "@/components/ui/field"
import { AiSuggestion, Page, PageHeader, Panel } from "@/components/hrm/primitives"
import { StatusBadge } from "@/components/hrm/status-badge"
import { useToast } from "@/components/hrm/toast"

const ATT0 = [
  { name: "Phạm Thu Trang", pos: "Recruitment Specialist", mode: "In person", on: true },
  { name: "Đặng Quốc Huy", pos: "Tax Accountant", mode: "Online · Ho Chi Minh City", on: true },
  { name: "Trương Gia Bảo", pos: "UI Design", mode: "In person (makes up for the 17/11 session)", on: false },
]
const RES0 = [
  { name: "Lý Minh Khang", score: 9, tries: 1, ok: true },
  { name: "Nguyễn Văn Phúc", score: 7, tries: 1, ok: false },
  { name: "Hoàng Thị Yến", score: 6, tries: 2, ok: false },
]
const SESSIONS = [
  ["Orientation", "18/11/2026 09:00 · 3 people"],
  ["Integration training: internal procedures", "20/11/2026 13:30 · 5 people"],
  ["Orientation (make-up)", "25/11/2026 09:00 · no attendees yet"],
]
const th = "h-10 px-3 font-semibold"

/** P-ONB-07 Orientation and integration training (UC-ONB-08): attendance, quiz, results (BR-ONB-13). */
export function SessionsPage() {
  const toast = useToast()
  const [att, setAtt] = React.useState(ATT0)
  const [saved, setSaved] = React.useState(false)
  const [res, setRes] = React.useState(RES0)
  const [ai, setAi] = React.useState(true)
  const n = att.filter((a) => a.on).length

  return (
    <Page>
      <PageHeader breadcrumb="Onboarding › Orientation, training" title="Orientation, integration training" description="Take attendance for the orientation session; attendees receive the quiz, absentees are booked on a make-up session. After 2 failed attempts, HR and the manager are notified (BR-ONB-13)." />
      {ai && (
        <AiSuggestion
          applyLabel="Create session 01/12/2026 09:00"
          onApply={() => {
            toast("Orientation session created for 01/12/2026 09:00 and 3 people invited.")
            setAi(false)
          }}
          onDismiss={() => setAi(false)}
        >
          The 01/12/2026 batch has 3 new hires without an orientation session. Meeting room A3 is still free on the morning of 01/12.
        </AiSuggestion>
      )}
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_320px]">
        <div className="flex flex-col gap-4">
          <Panel title="Attendance · Integration orientation · 18/11/2026 09:00" bodyClassName="p-0">
            <table className="w-full text-left">
              <thead>
                <tr className="border-b border-stroke2 text-[12px] text-fg3">
                  <th className={th}>Arrive at</th>
                  <th className={th}>New hire</th>
                  <th className={th}>Position</th>
                  <th className={th}>Format</th>
                  <th className={th}>Quiz</th>
                </tr>
              </thead>
              <tbody>
                {att.map((a, i) => (
                  <tr key={a.name} className="border-b border-stroke2 last:border-0">
                    <td className="px-3 py-2">
                      <Checkbox aria-label={`Present: ${a.name}`} checked={a.on} disabled={saved} onChange={(e) => setAtt((x) => x.map((y, j) => (j === i ? { ...y, on: e.target.checked } : y)))} />
                    </td>
                    <td className="px-3 py-2 font-semibold">{a.name}</td>
                    <td className="px-3 py-2">{a.pos}</td>
                    <td className="px-3 py-2">{a.mode}</td>
                    <td className="px-3 py-2">
                      {saved ? (
                        a.on ? (
                          <StatusBadge tone="processing" icon={Clock}>
                            Assigned · due 21/11/2026
                          </StatusBadge>
                        ) : (
                          <StatusBadge tone="pending" icon={CalendarDays}>
                            Schedule for the 25/11/2026 session
                          </StatusBadge>
                        )
                      ) : (
                        <span className="hrm-caption">Assigned when attendance is saved</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
            <div className="flex items-center gap-2 border-t border-stroke2 px-4 py-3">
              <span className="hrm-caption flex-1">{saved ? "Attendance saved." : `${n} present · ${att.length - n} absent`}</span>
              <Button
                disabled={saved}
                onClick={() => {
                  setSaved(true)
                  const off = att.filter((a) => !a.on)
                  toast(`Saved. ${n} people received the quiz due 21/11/2026${off.length ? `; ${off.map((a) => a.name).join(", ")} scheduled for the 25/11/2026 session` : ""}.`)
                }}
              >
                Save attendance
              </Button>
            </div>
          </Panel>
          <Panel title="Quiz results · pass from 80%, up to 3 attempts" bodyClassName="p-0">
            <table className="w-full text-left">
              <thead>
                <tr className="border-b border-stroke2 text-[12px] text-fg3">
                  <th className={th}>New hire</th>
                  <th className={th}>Score</th>
                  <th className={th}>Attempt</th>
                  <th className={th}>Result</th>
                  <th className={th}>
                    <span className="sr-only">Action</span>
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
                          Passed
                        </StatusBadge>
                      ) : (
                        <StatusBadge tone="rejected" icon={X}>
                          Not met
                        </StatusBadge>
                      )}
                    </td>
                    <td className="px-3 py-2 text-right">
                      {!r.ok &&
                        (r.tries >= 2 ? (
                          <Button variant="outline" size="sm" onClick={() => toast(`HR and the manager were notified: ${r.name} did not pass after 2 attempts (BR-ONB-13).`, "info")}>
                            <Bell />
                            Notify HR and the manager
                          </Button>
                        ) : (
                          <Button
                            variant="ghost"
                            size="sm"
                            onClick={() => {
                              setRes((x) => x.map((y, j) => (j === i ? { ...y, tries: y.tries + 1 } : y)))
                              toast(`Opened attempt ${r.tries + 1} cho ${r.name}.`, "info")
                            }}
                          >
                            Allow retake
                          </Button>
                        ))}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </Panel>
        </div>
        <Panel title="Upcoming sessions">
          <ul className="flex flex-col gap-3">
            {SESSIONS.map(([t, m]) => (
              <li key={t + m}>
                <div className="font-semibold">{t}</div>
                <div className="hrm-caption">{m}</div>
              </li>
            ))}
          </ul>
        </Panel>
      </div>
    </Page>
  )
}
