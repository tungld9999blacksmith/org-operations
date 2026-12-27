import { RefreshCw } from "lucide-react"

import { StatusBadge } from "@/shared/components/status-badge"
import type { TrackerConfig } from "@/shared/journey-tracker/types"
import { ONB_PEOPLE, onbTrackMessages, onbTrackTasks } from "@/modules/onboarding/mocks/tracker.data"

const all = { ch: ["chung", "noibo"] as const, priv: true }
const back = { ch: ["noibo", "chung"] as const, priv: true }

/** Configuration of the shared onboarding tracking screen (P-ONB-11) for case ONB-2611-014. */
export const onbTrackerConfig: TrackerConfig = {
  id: "Onboarding › Shared tracking · ONB-2611-014",
  subject: "nv",
  hr: "hr",
  clock: new Date(2026, 10, 17, 12, 10),
  logDay: "17/11/2026",
  logStartMinutes: 12 * 60 + 10,
  P: ONB_PEOPLE,
  ROLE: {
    hr: { ch: [...all.ch], priv: true },
    nv: { ch: ["chung"], priv: false },
    ql: { ch: [...all.ch], priv: true },
    ad: { ch: [...all.ch], priv: true },
    it: { ch: [...back.ch], priv: true },
    hc: { ch: [...back.ch], priv: true },
    cb: { ch: [...back.ch], priv: true },
    ld: { ch: [...back.ch], priv: true },
  },
  phases: [
    { k: 0, name: "Case setup", date: "06/11/2026" },
    { k: 1, name: "Preparation before day one", date: "06/11 – 17/11" },
    { k: 2, name: "Day one", date: "Wednesday 18/11" },
    { k: 3, name: "First week", date: "19/11 – 25/11" },
    { k: 4, name: "30-60-90 integration", date: "26/11 – 06/01/2027" },
    { k: 5, name: "Close case", date: "06/01/2027" },
  ],
  tasks: onbTrackTasks,
  messages: onbTrackMessages,
  seen: { chung: 6, noibo: 5 },
  pin: () => ({
    time: "08:30, Wednesday 18/11/2026",
    place: "Lobby, floor 1, Building A, Hanoi",
    meet: "Mai Phương (HR) · 0912 345 678",
    park: "Basement B1, motorbike area, east gate",
    bring: "Original citizen ID card and university degree",
    dress: "Smart, business attire",
    ver: "2",
    upd: "16/11/2026 15:10",
    ack: "",
  }),
  pinTitle: "Key information · day one",
  pinFields: [
    { key: "time", label: "Arrival time", strong: true, required: true },
    { key: "place", label: "Location", required: true },
    { key: "meet", label: "Welcomed by", required: true },
    { key: "park", label: "Parking" },
    { key: "bring", label: "Bring" },
    { key: "dress", label: "Dress code" },
  ],
  pinNote: "Everyone sees the same content.",
  pinPhase: 2,
  title: (me) => (me ? "Your onboarding journey" : "Onboarding journey · Phạm Thu Trang"),
  description: (me) =>
    me
      ? "Follow what you need to do and what the company is preparing for you. If you have questions, post them in Discussion."
      : "ONB-2611-014 · Recruitment Specialist · Human Resources · Hanoi · Manager Lê Hồng Nhung · Buddy Đỗ Thanh Hà",
  status: (
    <StatusBadge tone="processing" icon={RefreshCw}>
      Preparing
    </StatusBadge>
  ),
  tag: (pin) => `Starts ${pin.time.split(", ")[1] ?? pin.time}`,
  groupOf: (o) => (["it", "hc", "an"].includes(o) ? "Back-office" : ["hr", "ad", "cb"].includes(o) ? "Human Resources" : o === "nv" ? "New employee" : o === "ld" ? "L&D" : "Manager and buddy"),
  othersHeading: "The company is preparing for you",
  othersWho: () => "Company preparation",
  subjectDoingLabel: "Preparing",
  readyText: "ready",
  actions: (t) =>
    t.own === "it" || t.own === "hc"
      ? { update: true, doneLabel: "Complete" }
      : t.own === "nv"
        ? t.code === "NV-04" || t.code === "NV-05"
          ? { update: false, doneLabel: "", note: "To do on day one" }
          : { update: false, doneLabel: "Mark as done" }
        : { update: false, doneLabel: "Done" },
  results: {
    "IT-01": { kind: "txt", label: "Asset code" },
    "IT-02": { kind: "txt", label: "Account name" },
    "IT-04": { kind: "txt", label: "Handover note" },
    "HC-03": { kind: "txt", label: "Quantity, size" },
    "HC-04": { kind: "txt", label: "Parking pass number" },
  },
  updateDefault: { "IT-01": "Laptop received from the warehouse at 11:50; software is being installed. Expected handover at 08:30 on 18/11." },
  chNote: {
    chung: "Shared channel: visible to the new employee, HR, the manager, the buddy and the back office.",
    noibo: "Internal channel: only HR, the manager, the buddy and the back office. The new employee cannot see it.",
  },
  placeholder: {
    chung: "Enter a message. Everyone, including the new employee, will see it.",
    noibo: "Enter a message. Type @name to mention someone. The new employee cannot see this channel.",
  },
  aiTip: ({ role, pin, unansweredCount }) =>
    unansweredCount > 0 && (role === "hr" || role === "ql")
      ? {
          text: "The question Phạm Thu Trang asked at 09:05 has not been answered. The key information already includes parking; IT has prepared a laptop, so Trang does not need to bring one.",
          draft: `Hi Trang, please park your motorbike at ${pin.park}; show the day-one reminder email to the security guard to get a temporary pass. You do not need to bring your own laptop, IT has prepared one for you. See you ${pin.time.split(",")[0]} at ${pin.place.split(",")[0].toLowerCase()}.`,
          task: "HR-06",
          ch: "chung",
          label: "Insert draft reply",
        }
      : null,
  initialPhase: 1,
}
