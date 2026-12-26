import * as React from "react"
import { Bell, CalendarDays, Check, Clock, X } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Checkbox } from "@/shared/components/ui/field"
import { AiSuggestion, Page, PageHeader, Panel } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"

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
const SESSIONS: [string, string][] = [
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
  const [sessions, setSessions] = React.useState(SESSIONS)
  const n = att.filter((a) => a.on).length

  return (
    <Page>
      <PageHeader breadcrumb="Onboarding › Orientation, training" title="Orientation and integration training" description="Take attendance, assign quizzes and track results (UC-ONB-08). Pass mark 80%, up to 2 retakes (BR-ONB-13)." />
      <div className="grid grid-cols-1 items-start gap-4 xl:grid-cols-[minmax(0,1fr)_320px]">
        <div className="flex flex-col gap-4">
          <Panel
            title={
              <>
                Orientation · 18/11/2026 09:00 – 11:30
                <span className="hrm-caption block font-normal">Sen Room, floor 3, Building A · online for Ho Chi Minh City · host: Mai Phương</span>
              </>
            }
            actions={
              <StatusBadge tone="processing" icon={Clock}>
                Tomorrow
              </StatusBadge>
            }
            bodyClassName="relative overflow-x-auto p-0"
          >
            <table className="w-full min-w-[680px] text-left" aria-label="Attendee list">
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
            <div className="flex flex-wrap items-center gap-2 border-t border-stroke2 px-4 py-3">
              <span className="hrm-caption flex-1">{saved ? "Attendance saved." : `${n} present · ${att.length - n} absent`}</span>
              <Button
                disabled={saved}
                onClick={() => {
                  setSaved(true)
                  const off = att.filter((a) => !a.on)
                  toast(`Saved. ${n} people received the quiz due 21/11/2026${off.length ? `; ${off.map((a) => a.name).join(", ")} scheduled for the 25/11/2026 session` : ""}.`)
                }}
              >
                <Check />
                Save attendance and assign quiz
              </Button>
            </div>
          </Panel>
          <Panel title="Quiz results · session 03/11/2026" bodyClassName="relative overflow-x-auto p-0">
            <table className="w-full min-w-[640px] text-left" aria-label="Quiz results">
              <thead>
                <tr className="border-b border-stroke2 text-[12px] text-fg3">
                  <th className={th}>New hire</th>
                  <th className={th}>Score</th>
                  <th className={th}>Attempt</th>
                  <th className={th}>Results</th>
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
                          Met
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
                              toast(`Opened attempt ${r.tries + 1} for ${r.name}.`, "info")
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
        <aside className="flex flex-col gap-4">
          {ai && (
            <AiSuggestion
              applyLabel="Create session 01/12/2026"
              onApply={() => {
                toast("Orientation session created for 01/12/2026 09:00 and 3 people invited.")
                setSessions((x) => [...x, ["Orientation", "01/12/2026 09:00 · 3 people"]])
                setAi(false)
              }}
              onDismiss={() => setAi(false)}
            >
              In the week of 30/11, 3 people start in Hanoi (Nguyễn Hoàng Nam, Hồ Ngọc Ánh and a new case). Consider one orientation session on 01/12/2026 at 09:00 instead of separate sessions.
            </AiSuggestion>
          )}
          <Panel title="Upcoming sessions">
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
